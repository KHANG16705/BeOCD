using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeOCD.LivingRoom
{
    // Scope texture configuration strictly to this isolated demo. Shared Rooms catalogs stay untouched.
    public static class LivingScene
    {
        public const string Root = "Assets/_Game/Demos/LivingRoom55/";
        public const string PathToScene = Root + "Scenes/LivingRoom_55_Demo.unity";
        private const int PPU = 128;
        private static Vector2Int Pair(JToken xy) => new Vector2Int((int)xy[0], (int)xy[1]);

        [MenuItem("Tools/BeOCD/Open Living Room 55")]
        private static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        private static Sprite Load(string file,Vector2Int size,Vector2Int pivot)
        {
            string path = Root + "Sprites/" + file;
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
            var root=new GameObject("Living Room • Denim & Walnut");
            var d=root.AddComponent<LivingDemo>();
            d.roomCamera=cam;
            d.manifest=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Inventory.json");
            var data=JObject.Parse(d.manifest.text);
            var sprites=new List<Sprite>();
            foreach(var item in data["catalog"].Children<JProperty>())
            foreach(var pose in item.Value.Children<JProperty>())
            {
                var info=pose.Value;
                var dim=Pair(info["size"]);var p=Pair(info["pivot"]);
                sprites.Add(Load((string)info["file"],dim,new Vector2Int(p.x,dim.y-p.y)));
            }
            foreach(string name in new[]{"Room","Trim","Table","TableFront","Sofa","SofaFront","EndTable",
                "Drawer0","Drawer1","Drawer2","Drawer3","Lip0","Lip1","Lip2","Lip3"})
                sprites.Add(Load(name+".png",new Vector2Int(1280,720),new Vector2Int(640,360)));
            sprites.Add(Load("Rim.png",new Vector2Int(35,49),new Vector2Int(17,8)));
            d.sprites=sprites.ToArray();
            d.BuildPreview();
            d.preview=new GameObject("Editor preview");
            foreach(var r in root.GetComponentsInChildren<SpriteRenderer>())r.transform.SetParent(d.preview.transform);
            d.preview.tag="EditorOnly";
            if(!EditorSceneManager.SaveScene(scene,PathToScene))throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("Saved "+PathToScene);
        }
    }
}
