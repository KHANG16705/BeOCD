using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeOCD.WarmOak
{
    // Scope texture configuration strictly to this isolated demo. Shared Rooms catalogs stay untouched.
    public static class WarmOakScene
    {
        public const string Root = "Assets/_Game/Rooms/Bedroom/";
        public const string PathToScene = Root + "Scenes/Bedroom.unity";
        private const int PPU = 128;
        private static Vector2Int Pair(JToken xy) => new Vector2Int((int)xy[0], (int)xy[1]);
        private static Vector3 At(JToken xy) => new Vector3((int)xy[0] - 640, 610 - (int)xy[1], 0) / PPU;

        [MenuItem("Tools/BeOCD/Open Bedroom")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        private static JObject Layout()
        {
            var l = JObject.Parse(File.ReadAllText(Root + "Layout.json"));
            var g = l["grid"];
            if ((int)g["pixelsPerUnit"] != PPU || Pair(l["canvas"]) != new Vector2Int(1280,720) ||
                Pair(g["macroTilePx"]) != new Vector2Int(128,64) || Pair(g["subgridTilePx"]) != new Vector2Int(64,32) ||
                Pair(g["originFromTopLeftPx"]) != new Vector2Int(640,610) || (int)g["heightStepPx"] != 16 ||
                Pair(g["snapTilePx"])!=new Vector2Int(8,4) || l["items"].Count() != 50 || l["items"].Select(i => (string)i["instanceId"]).Distinct().Count() != 50 ||
                l["doors"].Count() != 3 || l["items"].Count(i => i["startPx"] != null) != 50 || l["drawers"].Count()!=6)
                throw new InvalidDataException("Invalid bedroom grid, inventory or demo bindings.");
            var rail=l["rail"];
            var ids=rail["initial"].Values<int>().OrderBy(n=>n);
            if(rail["shirts"].Count()!=8 || !ids.SequenceEqual(Enumerable.Range(0,8)) ||
                rail["shirts"].Select(s=>(string)s["id"]).Distinct().Count()!=8 ||
                Pair(rail["stepPx"])!=new Vector2Int(10,-5))
                throw new InvalidDataException("Expected eight separate shirts and a complete rail permutation.");
            return l;
        }

        private static Sprite Load(JToken spec, bool configure)
        {
            string path = Root + (string)spec["file"];
            var size = Pair(spec["sizePx"]);
            var pivot = Pair(spec["pivotPx"]);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer || !path.StartsWith(Root + "Sprites/", StringComparison.Ordinal))
                throw new InvalidDataException(path);
            if (configure)
            {
                var s = new TextureImporterSettings();
                importer.ReadTextureSettings(s);
                s.textureType = TextureImporterType.Sprite;
                s.spriteMode = (int)SpriteImportMode.Single;
                s.spriteMeshType = SpriteMeshType.FullRect;
                s.spriteGenerateFallbackPhysicsShape = false;
                s.spritePixelsPerUnit = PPU;
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                s.spritePivot = new Vector2((float)pivot.x / size.x, (float)pivot.y / size.y);
                s.filterMode = FilterMode.Point;
                s.wrapMode = TextureWrapMode.Clamp;
                s.mipmapEnabled = false;
                s.npotScale = TextureImporterNPOTScale.None;
                s.alphaIsTransparency = true;
                s.sRGBTexture = true;
                s.readable = spec["instanceId"]!=null || (string)spec["id"]=="FF_CHAIR" || spec.Parent==spec.Root["rail"]["shirts"];
                importer.SetTextureSettings(s);
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.crunchedCompression = false;
                importer.maxTextureSize = 2048;
                importer.ClearPlatformTextureSettings("Standalone");
                importer.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprite || sprite.pixelsPerUnit != PPU || sprite.rect.size != (Vector2)size ||
                Vector2.Distance(sprite.pivot, pivot) > .001f || importer.mipmapEnabled ||
                importer.filterMode != FilterMode.Point || importer.textureCompression != TextureImporterCompression.Uncompressed)
                throw new InvalidDataException("Incorrect import settings or pivot at " + path);
            return sprite;
        }

        [MenuItem("Tools/BeOCD/Validate Bedroom Warm Oak")]
        public static void Validate()
        {
            var l = Layout();
            var catalog = JArray.Parse(File.ReadAllText(Root + "ItemSizes.json"));
            var refById = catalog.ToDictionary(s => (string)s["id"]);
            foreach (var spec in l["room"].Concat(l["doors"]).Concat(l["items"]).Concat(l["rail"]["shirts"]))
            {
                Load(spec, false);

                if (spec["spriteId"] == null) continue;
                var reference = refById[(string)spec["spriteId"]];
                if (Pair(reference["pivotPx"]) != Pair(spec["pivotPx"]) || Pair(reference["sizePx"]) != Pair(spec["sizePx"]))
                    throw new InvalidDataException("Mismatched item " + spec["instanceId"]);
            }
            ValidatePlacements(l);
            Debug.Log("Warm Oak: validated 50 movable items and 8 hanging shirts, sizes, pivots, grid, room layers and three tracks.");
        }

        private static Rect Limits(JToken b) =>
            Rect.MinMaxRect((float)b[0],(float)b[2],(float)b[1],(float)b[3]);

        private static WarmOakGrid CreateGrid(JObject manifest)
        {
            var solids=manifest["solids"].Select(s=>{
                var box=s["box"];
                return new WarmOakGrid.Solid { footprint=Limits(box), bottom=(float)box[4],top=(float)box[5] };
            }).ToArray();
            var surfaces=((JObject)manifest["surfaces"]).Properties().Select(p=>
            {
                var s=p.Value;
                int drawer=(int?)s["drawer"]??-1;
                bool wardrobe=drawer>=0 ? (bool)manifest["drawers"][drawer]["inWardrobe"]
                    : p.Name=="UpperShelf" || p.Name=="LowerShelf";
                return new WarmOakGrid.Surface { id=p.Name,label=(string)s["name"],drawer=drawer,
                    elevation=(int)s["elevation"],wardrobe=wardrobe,limits=s["limits"]==null ? new Rect() : Limits(s["limits"]) };
            }).OrderBy(s=>s.id=="Floor" ? 0 : s.drawer<0 ? 1 : 2).ToArray();
            if (surfaces[0].id!="Floor" || surfaces.Select(s=>s.id).Distinct().Count()!=surfaces.Length)
                throw new InvalidDataException("Invalid or missing floor.");
            return new WarmOakGrid { surfaces=surfaces, furniture=solids };
        }

        private static int Index(WarmOakGrid grid,string id)
        {
            int zone=Array.FindIndex(grid.surfaces,s=>s.id==id);
            if (zone<0) throw new InvalidDataException("Unknown surface "+id);
            return zone;
        }

        private static WarmOakDemo.Drawer[] Drawers(JObject l) =>
            l["drawers"].Select(s=>new WarmOakDemo.Drawer {
                id=(string)s["id"], corner=Pair(s["positionPx"]), width=(int)s["width"],
                height=(int)s["height"], depth=(int)s["depth"], wardrobe=(bool)s["inWardrobe"]
            }).ToArray();

        private static WarmOakDemo.Drop Bind(JToken item, WarmOakGrid grid, SpriteRenderer renderer) =>
            new WarmOakDemo.Drop {
                item=renderer, start=At(item["startPx"]??item["positionPx"]), height=(int)item["heightPx"],chair=(string)item["id"]=="FF_CHAIR", label=(string)item["label"],
                suggestion=item["example"]!=null ? grid.surfaces[Index(grid,(string)item["example"]["surface"])].label : grid.surfaces[0].label,
                support=Limits(item["support"]), anchor=Pair(item["anchorPx"]),
                pack=item["pack"]==null ? WarmOakDemo.Pack.Free : (WarmOakDemo.Pack)Enum.Parse(typeof(WarmOakDemo.Pack),(string)item["pack"]),
                allowed=item["allowed"].Select(id=>Index(grid,(string)id)).ToArray()
            };

        // The sample arrangement is test data only. It is never bound to the scene as destinations.
        private static void ValidatePlacements(JObject manifest)
        {
            var grid=CreateGrid(manifest);
            var cases=new List<(WarmOakDemo.Drop item,Vector2Int point,int zone,string name)>();
            var dummy=new GameObject("Check sprite",typeof(SpriteRenderer)) { hideFlags=HideFlags.HideAndDontSave };
            try
            {
                var renderer=dummy.GetComponent<SpriteRenderer>();
                foreach(var item in manifest["items"].Concat(manifest["room"].Where(t=>(string)t["id"]=="FF_CHAIR")))
                {
                    string id=(string)(item["instanceId"]??item["id"]);
                    renderer.sprite=Load(item,false);
                    var d=Bind(item,grid,renderer);
                    d.Prepare();
                    if (d.height<=0 || d.opaque.Length==0 || d.support.width<=0 || d.support.height<=0 || !d.allowed.Contains(0))
                        throw new InvalidDataException("Invalid supports for "+id);
                    cases.Add((d,Pair(item["startPx"]??item["positionPx"]),0,id));
                    if(d.chair) continue;
                    var example=item["example"];
                    cases.Add((d,Pair(example["pivotPx"]),Index(grid,(string)example["surface"]),id));
                }
                // Scan all fine-grid anchors on every declared non-floor surface in an empty room.
                // A drawer or shelf that cannot take the item must not be offered by the demo.
                int pairs=0, positions=0;
                foreach (var sample in cases.Where(c=>c.zone==0).GroupBy(c=>c.item).Select(g=>g.First()))
                foreach (int index in sample.item.allowed)
                {
                    if (index==0) continue;
                    var surface=grid.surfaces[index];
                    var limits=surface.limits;
                    const int step=WarmOakGrid.Pitch;
                    var origin=WarmOakGrid.UV(WarmOakDemo.Pixel(Vector3.zero));
                    int firstU=(int)origin.x+step*Mathf.CeilToInt((limits.xMin-origin.x)/step);
                    int firstV=(int)origin.y+step*Mathf.CeilToInt((limits.yMin-origin.y)/step);
                    int count=0;
                    for(int u=firstU;u<limits.xMax;u+=step)
                    for(int v=firstV;v<limits.yMax;v+=step)
                    {
                        var p=new Vector2Int(u-v,(u+v)/2)-sample.item.anchor;
                        if (!grid.Fits(sample.item,p,index)) continue;
                        if (WarmOakGrid.Snap(sample.item,p)!=p)
                            throw new InvalidDataException($"Snap mismatch for {sample.name} at {p}");
                        count++;
                    }
                    if (count==0) throw new InvalidDataException($"No valid placement for {sample.name} on {surface.id}");
                    positions+=count;
                    pairs++;
                }
                Debug.Log($"WarmOak PASS {positions} usable anchors across {pairs} item/surface pairs above the floor");
                int checks=0;
                for(int i=0;i<cases.Count;i++)
                {
                    var a=cases[i];
                    if (!a.item.allowed.Contains(a.zone) || WarmOakGrid.Snap(a.item,a.point)!=a.point ||
                        !grid.Fits(a.item,a.point,a.zone))
                        throw new InvalidDataException($"Invalid {a.name} at {a.point} on {grid.surfaces[a.zone].id}");
                    for(int j=0;j<i;j++)
                    {
                        var b=cases[j];
                        if (a.item==b.item) continue;
                        if (a.zone!=b.zone && grid.surfaces[a.zone].drawer>=0 && grid.surfaces[b.zone].drawer>=0) continue;
                        if(grid.Intersects(a.item,a.point,a.zone,b.item,b.point,b.zone))
                            throw new InvalidDataException($"Collision between {a.name} and {b.name} at {a.point} / {b.point}");
                        checks++;
                    }
                }
                Debug.Log($"WarmOak PASS {checks} mixed layout checks, {cases.Count} on-grid footprints");
            }
            finally { UnityEngine.Object.DestroyImmediate(dummy); }
        }

        // Explicit rebuild only. Never runs automatically on project open or asset changes.
        public static void Build()
        {
            var l = Layout();
            var textures = new Dictionary<string, Sprite>();
            foreach (var s in l["room"].Concat(l["doors"]).Concat(l["items"]).Concat(l["rail"]["shirts"]))
            {
                string file = (string)s["file"];
                if (!textures.ContainsKey(file)) textures[file] = Load(s, true);
            }
            Validate();
            const string materialPath = Root + "WarmOakUnlit.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (!material)
            {
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (!shader) throw new InvalidDataException("Missing URP 2D unlit shader.");
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            var mode = Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, mode);
            try
            {
                SceneManager.SetActiveScene(scene);
                Transform Group(string name) => new GameObject(name).transform;
                var fixedRoom = Group("Room");
                var furniture = Group("Wardrobe tracks");
                var items = Group("Items (50)");

                var camera = new GameObject("Main Camera").AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.orthographic = true;
                camera.orthographicSize = 720f / (2 * PPU);
                camera.transform.position = new Vector3(0, 250f / PPU, -10);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(41,39,49,255);
                camera.allowHDR = false;
                camera.allowMSAA = false;
                camera.gameObject.AddComponent<RoomCamera>();
                var driver = new GameObject("Warm Oak Demo").AddComponent<WarmOakDemo>();
                foreach (var group in new[] { fixedRoom, furniture, items })
                    group.SetParent(driver.transform, false);
                driver.drawers=Drawers(l);
                driver.grid=CreateGrid(l);
                driver.roomCamera = camera;
                driver.preview = new GameObject("Drop preview").AddComponent<SpriteRenderer>();
                driver.preview.transform.SetParent(driver.transform, false);
                driver.preview.sharedMaterial = material;
                driver.preview.sortingOrder = 2999;
                driver.preview.enabled = false;
                var drag = new List<WarmOakDemo.Drop>();
                SpriteRenderer Make(JToken spec, Transform parent)
                {
                    var r = new GameObject((string)(spec["instanceId"] ?? spec["id"])).AddComponent<SpriteRenderer>();
                    r.transform.SetParent(parent, false);
                    r.sprite = textures[(string)spec["file"]];
                    r.sharedMaterial = material;
                    r.sortingOrder = (int?)spec["order"]??0;
                    r.transform.position = At(spec["startPx"] ?? spec["positionPx"]);
                    return r;
                }
                foreach (var s in l["room"])
                {
                    var r=Make(s,fixedRoom);
                    if ((string)s["id"]=="FF_CHAIR") driver.chair=Bind(s,driver.grid,r);
                }
                driver.panels = l["doors"].Select(s => Make(s, furniture)).ToArray();
                var rail=l["rail"];
                var rack=driver.rack=new WarmOakRail {
                    origin=Pair(rail["originPx"]), pitch=Pair(rail["stepPx"]),
                    lining=fixedRoom.Find("RailOak").GetComponent<SpriteRenderer>(),
                    initial=rail["initial"].Values<int>().ToArray(),
                    labels=rail["shirts"].Select(t=>(string)t["label"]).ToArray()
                };
                // Leave the original, complete wardrobe visible in Edit Mode.
                rack.lining.enabled=false;
                rack.shirts=rail["shirts"].Select((t,id)=>{
                    int slot=Array.IndexOf(rack.initial,id);
                    var point=rack.Hook(slot);
                    var spec=(JObject)t.DeepClone();
                    spec["positionPx"]=new JArray(point.x,point.y);
                    spec["order"]=WarmOakRail.Order(slot);
                    var shirt=Make(spec,furniture);
                    shirt.enabled=false;
                    return shirt;
                }).ToArray();
                foreach (var s in l["items"])
                {
                    var item = Make(s, items);
                    drag.Add(Bind(s,driver.grid,item));
                    item.sortingOrder=499+drag.Count;
                }
                driver.drops = drag.ToArray();
                if (!EditorSceneManager.SaveScene(scene, PathToScene))
                    throw new IOException("Could not save " + PathToScene);
                Debug.Log("Saved " + PathToScene);
            }
            finally
            {
                if (mode == NewSceneMode.Additive) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}

