using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BeOCD.BathV3
{
    public static class BathroomV3Scene
    {
        public const string Root = "Assets/_Game/Rooms/Bathroom/";
        public const string PathToScene = Root + "Scenes/Bathroom.unity";
        private const int PPU = 128;
        private static Vector2Int Pair(JToken xy) => new Vector2Int((int)xy[0], (int)xy[1]);

        [MenuItem("Tools/BeOCD/Open Bathroom")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        private static Sprite Load(JToken spec)
        {
            string path = Root + "Sprites/" + (string)spec["file"];
            var size = Pair(spec["sizePx"]);
            var pivot = Pair(spec["pivotPx"]);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer || !path.StartsWith(Root + "Sprites/", StringComparison.Ordinal))
                throw new InvalidDataException(path);
            if (!importer.isReadable || importer.textureType!=TextureImporterType.Sprite || importer.spritePixelsPerUnit!=128 || importer.filterMode!=FilterMode.Point || importer.textureCompression!=TextureImporterCompression.Uncompressed || importer.mipmapEnabled || Vector2.Distance(importer.spritePivot,new Vector2((float)pivot.x/size.x,(float)pivot.y/size.y))>.001f)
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
            if(list.Length!=93 || Pair(manifest["room"]["gridPx"])!=new Vector2Int(128,64))
                throw new InvalidDataException("Expected 93 sprites and 128x64 room grid");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cam=new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag="MainCamera";
            cam.orthographic=true;
            cam.orthographicSize=360f/128;
            cam.transform.position=new Vector3(0,0,-10);
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color32(40,39,52,255);
            cam.allowHDR=cam.allowMSAA=false;
            cam.gameObject.AddComponent<RoomCamera>();
            var d=new GameObject("Bathroom V3").AddComponent<BathroomV3>();
            d.roomCamera=cam;
            d.setup=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"RoomSetup.json");
            d.layout=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Layout.json");
            d.ids=new string[65];d.labels=new string[65];d.props=new Sprite[65];d.close=new Sprite[65];
            var entries=new Dictionary<string,int>();
            foreach(var item in list.OrderBy(i=>((string)i["id"]).StartsWith("BTH_")?0:1).ThenBy(i=>(string)i["id"],StringComparer.Ordinal))
            {
                var id=(string)item["entity"];
                if(!entries.TryGetValue(id,out int i))
                {
                    i=entries.Count;
                    entries.Add(id,i);
                    d.ids[i]=id;
                    d.labels[i]=(string)item["name"];
                }
                var sprite=Load(item);
                if(sprite.name.StartsWith("BTH_",StringComparison.Ordinal))
                {
                    if(!sprite.name.StartsWith($"BTH_{i+1:D2}_",StringComparison.Ordinal))
                        throw new InvalidDataException("Room model order mismatch for "+id);
                    d.props[i]=sprite;
                }
                else d.close[i]=sprite;
            }
            if(entries.Count!=65||d.close.Count(s=>s)!=28||d.props.Count(s=>s)!=65||d.close.Skip(40).Any(s=>!s))
                throw new InvalidDataException("Entity mapping changed");
            Sprite Full(string name)=>Load(new JObject {["file"]="Fixtures/"+name+".png",
                ["sizePx"]=new JArray(1280,720),["pivotPx"]=new JArray(640,360)});
            d.back=Full("Room_Back");
            d.tub=Full("Tub_Front");
            d.mirror=Full("Mirror_Open");
            d.vanity=Full("Vanity_Open");
            d.wall=Load(manifest["fixtures"][0]);
            d.wallOpen=Load(manifest["fixtures"][1]);

            d.editPreview=d.BuildPreview();
            if(!EditorSceneManager.SaveScene(scene,PathToScene))throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("Saved "+PathToScene);
        }
    }
}
