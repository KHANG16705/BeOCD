using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeOCD.MintOak
{
    // Scope texture configuration strictly to this isolated demo. Shared Rooms catalogs stay untouched.
    public static class BathroomScene
    {
        public const string Root = "Assets/_Game/Demos/BathroomMintOak/";
        public const string PathToScene = Root + "Scenes/Bathroom_MintOak_Demo.unity";
        private const int PPU = 128;
        private static Vector2Int Pair(JToken xy) => new Vector2Int((int)xy[0], (int)xy[1]);

        [MenuItem("Tools/BeOCD/Open Bathroom Mint Oak")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        private static Sprite Load(JToken spec, bool configure)
        {
            string path = Root + "Sprites/" + (string)spec["file"];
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
                s.readable = true;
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

        public static void Build()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Rebuild only in an isolated batch project.");
            var manifest=JObject.Parse(File.ReadAllText(Root+"Manifest.json"));
            var list=manifest["items"].ToArray();
            if(list.Length!=40 || Pair(manifest["room"]["gridPx"])!=new Vector2Int(128,64) ||
                Pair(manifest["room"]["originTopLeftPx"])!=new Vector2Int(672,318))throw new InvalidDataException("Bathroom manifest");
            const string matPath=Root+"MintOakUnlit.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if(!material)
            {
                material=new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(material,matPath);
            }
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cam=new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag="MainCamera";
            cam.orthographic=true;
            cam.orthographicSize=360f/128;
            cam.transform.position=new Vector3(0,0,-10);
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color32(41,39,49,255);
            cam.allowHDR=cam.allowMSAA=false;
            cam.gameObject.AddComponent<Bedroom128DemoView>();
            var demo=new GameObject("Bathroom Mint Oak").AddComponent<BathroomDemo>();
            demo.roomCamera=cam;
            Transform Group(string name)
            {
                var group=new GameObject(name).transform;
                group.SetParent(demo.transform,false);
                return group;
            }
            var fixedRoom=Group("Bathroom");
            var props=Group("Movable (30)");
            var close=Group("Cabinet (10)");
            SpriteRenderer Make(Transform parent,string name,Sprite sprite,Vector2Int p,int order)
            {
                var r=new GameObject(name).AddComponent<SpriteRenderer>();
                r.transform.SetParent(parent,false);
                r.transform.position=BathroomDemo.World(p);
                r.sharedMaterial=material;
                r.sprite=sprite;
                r.sortingOrder=order;
                return r;
            }
            Sprite Layer(int i)=>Load(new JObject { ["file"]=(string)manifest["room"]["layers"][i],
                ["sizePx"]=new JArray(1280,720), ["pivotPx"]=new JArray(640,360) },true);
            var center=new Vector2Int(640,360);
            demo.room=Make(fixedRoom,"Room",Layer(0),center,0);
            demo.tub=Make(fixedRoom,"Bath",Layer(1),center,1400);
            demo.panel=Make(close,"Open cabinet",null,new Vector2Int(128,60),2800);
            demo.panel.enabled=false;
            demo.items=new SpriteRenderer[40];
            demo.labels=new string[40];
            for(int i=0;i<40;i++)
            {
                var spec=list[i];
                string id=(string)spec["id"];
                if(id!=(i<30?"BTH_"+(i+1).ToString("00"):"BT_"+(i-29).ToString("00")))
                    throw new InvalidDataException("Unexpected item index "+id);
                var spot=i<30?demo.grid.spots[i]:default;
                var pos=i<30?BathGrid.Pivot(i,spot):demo.cabinet.position[i-30];
                var r=Make(i<30?props:close,id,Load(spec,true),pos,i<30?BathroomDemo.Depth(i,spot):3000+i);
                r.enabled=i<30;
                demo.items[i]=r;
                demo.labels[i]=(string)spec["name"];
            }
            if(!EditorSceneManager.SaveScene(scene,PathToScene))throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("Saved "+PathToScene);
        }
    }
}
