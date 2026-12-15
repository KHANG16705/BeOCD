using System;
using System.IO;
using Newtonsoft.Json.Linq;
using BeOCD.BathV2;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeOCD.BathV3
{
    public static class BathroomV3Scene
    {
        public const string Root="Assets/_Game/Demos/BathroomV3/";
        public const string PathToScene=Root+"Scenes/Bathroom_V3_Demo.unity";

        [MenuItem("Tools/BeOCD/Open Bathroom V3")]
        static void Open()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        static Sprite RoomSprite(Sprite original,JToken spec)
        {
            if(spec==null)return original;
            string path=Root+"Room/"+original.name+".png";
            var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(!importer)throw new FileNotFoundException(path);
            var px=spec["artSizePx"];
            var p=spec["pivotPx"];
            int w=(int)px[0]+4,h=(int)px[1]+4;
            Vector2 pivot=new Vector2((int)p[0],(int)p[1]);
            var settings=new TextureImporterSettings();
            ((TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(original))).ReadTextureSettings(settings);
            settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=new Vector2(pivot.x/w,pivot.y/h);
            importer.SetTextureSettings(settings);
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!sprite||sprite.texture.width!=w||sprite.texture.height!=h||
                (sprite.pivot-pivot).sqrMagnitude>.00001f||sprite.pixelsPerUnit!=128||
                sprite.texture.filterMode!=FilterMode.Point||sprite.texture.mipmapCount!=1||!sprite.texture.isReadable)
                throw new InvalidDataException("Room scale import failed "+path);
            return sprite;
        }

        // Reuse imported assets by reference. The old demo remains a separate, untouched scene.
        public static void Build()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use a separate batch project.");
            var source=EditorSceneManager.OpenScene(BathroomV2Scene.PathToScene);
            var old=UnityEngine.Object.FindAnyObjectByType<BathroomV2>();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            var cam=UnityEngine.Object.Instantiate(old.roomCamera);
            cam.name="Main Camera";
            var demo=new GameObject("Bathroom V3").AddComponent<BathroomV3>();
            demo.roomCamera=cam;
            demo.setup=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"RoomSetup.json");
            demo.layout=old.layout;
            demo.ids=old.ids;
            demo.labels=old.labels;
            var scale=JObject.Parse(demo.setup.text)["roomScale"];
            demo.props=new Sprite[old.props.Length];
            for(int i=0;i<old.props.Length;i++)
                demo.props[i]=RoomSprite(old.props[i],scale[$"BTH_{i+1:D2}"]);
            demo.close=old.close;
            demo.back=old.back;
            demo.tub=old.tub;
            demo.mirror=old.mirror;
            demo.vanity=old.vanity;
            demo.wall=old.wall;
            EditorSceneManager.CloseScene(source,true);
            demo.editPreview=demo.BuildPreview();
            if(!EditorSceneManager.SaveScene(scene,PathToScene))throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("Saved "+PathToScene);
        }
    }
}
