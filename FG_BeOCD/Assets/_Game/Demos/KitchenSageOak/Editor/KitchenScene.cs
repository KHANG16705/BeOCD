using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeOCD.Kitchen
{
    // Scope texture configuration strictly to this isolated demo. Shared Rooms catalogs stay untouched.
    public static class KitchenScene
    {
        public const string Root = "Assets/_Game/Demos/KitchenSageOak/";
        public const string PathToScene = Root + "Scenes/Kitchen_Demo.unity";
        private const int PPU = 128;
        private static Vector2Int Pair(JToken xy) => new Vector2Int((int)xy[0], (int)xy[1]);

        [MenuItem("Tools/BeOCD/Open Kitchen Demo")]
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
            if(!Application.isBatchMode)throw new InvalidOperationException("Batch only");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cam=new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=360f/128;
            cam.transform.position=new Vector3(0,0,-10);
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color32(41,39,49,255);
            cam.allowHDR=cam.allowMSAA=false;
            cam.gameObject.AddComponent<Bedroom128DemoView>();
            var d=new GameObject("Kitchen • Sage & Oak").AddComponent<KitchenDemo>();
            d.roomCamera=cam;
            d.manifest=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Manifest.json");
            var data=JObject.Parse(d.manifest.text);
            Sprite Import(string path,JToken size,JToken pivot)=>Load(new JObject {
                ["file"]=path, ["sizePx"]=size, ["pivotPx"]=pivot??new JArray(0,0) });
            d.props=new Sprite[48];d.close=new Sprite[48];
            for(int i=0;i<48;i++){
                var p=data["items"][i];
                d.props[i]=Import((string)p["sprite"],p["sizePx"],p["pivotPx"]);
                var q=p["close"];
                if(q!=null)d.close[i]=Import((string)q["sprite"],q["sizePx"],q["pivotPx"]);
            }
            d.tiles=data["tiles"].Select(t=>Import("Tiles/"+t["name"]+".png",t["sizePx"],null)).ToArray();
            d.shelf=Import("Dish_Empty.png",new JArray(560,324),null);
            d.tray=Import("Tray_Empty.png",new JArray(560,324),null);
            d.preview=d.BuildPreview();
            if(!EditorSceneManager.SaveScene(scene,PathToScene))throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("Saved "+PathToScene);
        }
    }
}
