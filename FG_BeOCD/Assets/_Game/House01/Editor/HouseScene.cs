using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BeOCD.LivingRoom;
using BeOCD.BathV3;
using BeOCD.WarmOak;
using BeOCD.KitchenV3;

namespace BeOCD.House01
{
    public sealed class HouseTextures : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(HouseScene.Root + "Art/", StringComparison.Ordinal)) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            t.isReadable = true;
            t.npotScale = TextureImporterNPOTScale.None;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.filterMode = FilterMode.Point;
            t.wrapMode = TextureWrapMode.Clamp;
            t.mipmapEnabled = false;
            t.maxTextureSize = 2048;
        }
    }

    public static class HouseScene
    {
        public const string Root = "Assets/_Game/House01/";
        public const string PathToScene = Root + "Scenes/House01.unity";

        [MenuItem("Tools/BeOCD/Open House 01")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathToScene);
        }

        // Extract runtime references from each scene in memory. Never save the source scenes.
        static GameObject Extract<T>(string source, string id, Func<T,GameObject> preview = null) where T : MonoBehaviour
        {
            var scene = EditorSceneManager.OpenScene(source, OpenSceneMode.Additive);
            try
            {
                var root = new GameObject(id);
                SceneManager.MoveGameObjectToScene(root,scene);
                var demo = scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).Single();
                if (preview != null && preview(demo)) UnityEngine.Object.DestroyImmediate(preview(demo));
                foreach (var child in scene.GetRootGameObjects())
                    if (child != root) child.transform.SetParent(root.transform,false);
                return PrefabUtility.SaveAsPrefabAsset(root,Root+"Rooms/"+id+".prefab")
                    ?? throw new IOException(id);
            }
            finally { EditorSceneManager.CloseScene(scene,true); }
        }

        public static void Build()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use Unity batch mode");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var demo = new GameObject("Nhà 01 • Đơn hàng bí mật").AddComponent<HouseDemo>();
            var cam = new GameObject("Hall Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.orthographic = true;
            cam.orthographicSize = 360f/128;
            cam.transform.position = Vector3.back*10;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(41,39,49,255);
            cam.allowHDR = cam.allowMSAA = false;
            cam.gameObject.AddComponent<RoomCamera>();
            demo.hallCamera = cam;
            demo.rooms = new[] {
                Extract<LivingDemo>(LivingScene.PathToScene,"Living",x=>x.preview),
                Extract<KitchenDemo>(KitchenScene.PathToScene,"Kitchen",x=>x.preview),
                Extract<WarmOakDemo>(WarmOakScene.PathToScene,"Bedroom"),
                Extract<BathroomV3>(BathroomV3Scene.PathToScene,"Bath",x=>x.editPreview)
            };
            TextAsset Data(string name) => AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Data/"+name+".json");
            demo.hall = Data("hall");
            demo.story = AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Dialogue/Story.vi.json");
            demo.cast = Data("cast");
            demo.art = AssetDatabase.FindAssets("t:Texture2D",new[]{ Root+"Art" })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p,StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<Texture2D>).ToArray();
            if (demo.art.Length!=38 || demo.art.Any(t=>!t || !t.isReadable || t.filterMode!=FilterMode.Point ||
                t.mipmapCount!=1) || !demo.story || !demo.hall || !demo.cast)
                throw new InvalidDataException("House 01 import");
            if (!EditorSceneManager.SaveScene(scene,PathToScene)) throw new IOException(PathToScene);
            AssetDatabase.SaveAssets();
            Debug.Log("House01 saved " + PathToScene);
        }
    }
}
