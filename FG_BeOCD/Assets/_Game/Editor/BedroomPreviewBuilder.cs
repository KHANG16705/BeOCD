using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace BeOCD.Editor
{
    /// <summary>Builds the bedroom art fixtures and preview scenes from the room layout.</summary>
    public static class BedroomPreviewBuilder
    {
        private const string Root = "Assets/_Game/Rooms/Bedroom";
        private const string LayoutPath = Root + "/Data/BedroomPreview.json";
        private const string Prefabs = Root + "/Prefabs";
        private const string Scenes = Root + "/Scenes";
        private const string PreviewMaterialPath = Prefabs + "/Bedroom_SpriteUnlit.mat";
        private const int ReferenceWidth = 640;
        private const int ReferenceHeight = 360;

        [MenuItem("Tools/BeOCD/Rebuild Bedroom Asset Previews")]
        public static void Rebuild()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isDirty)
                    throw new InvalidOperationException("Save modified scenes before rebuilding the bedroom previews.");
            }

            var manifest = BeOCDAssetManifest.Parse(File.ReadAllText(BeOCDAssetManifest.AssetPath));
            var layout = JsonConvert.DeserializeObject<PreviewLayout>(File.ReadAllText(LayoutPath));
            if (layout == null || layout.CameraCenterPx?.Length != 2)
                throw new InvalidDataException("Bedroom preview needs a two-component camera center.");
            if (layout.SortedItems.Length != 36 || layout.UnpackedItems.Length != 36)
                throw new InvalidDataException("Expected 36 arranged objects, and 33 objects plus 3 trash in Unpacked.");

            var catalog = new Dictionary<string, Sprite>(StringComparer.Ordinal);
            foreach (var spec in manifest.Sprites)
            {
                string path = BeOCDAssetManifest.SpritesRoot + spec.RelativePath;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null || sprite.pixelsPerUnit != manifest.Grid.PixelsPerUnit ||
                    sprite.rect.width != spec.SizePx[0] || sprite.rect.height != spec.SizePx[1] ||
                    (sprite.pivot - new Vector2(spec.PivotPx[0], spec.PivotPx[1])).sqrMagnitude > 0.0001f)
                    throw new InvalidDataException($"Import settings or sprite missing for {spec.Id} at {path}.");

                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer.filterMode != FilterMode.Point || importer.mipmapEnabled ||
                    importer.spriteImportMode != SpriteImportMode.Single ||
                    importer.GetDefaultPlatformTextureSettings().textureCompression != TextureImporterCompression.Uncompressed)
                    throw new InvalidDataException($"Pixel-art texture settings differ for {spec.Id}.");

                catalog.Add(spec.Id, sprite);
            }

            Directory.CreateDirectory(Prefabs);
            Directory.CreateDirectory(Scenes);
            AssetDatabase.Refresh();
            var material = GetMaterial();
            var previousSetup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var closed = MakeRoom("Bedroom_Closed", null);
                var socks = MakeRoom("Bedroom_Socks", layout.WardrobeSocks);
                var briefs = MakeRoom("Bedroom_Briefs", layout.WardrobeBriefs);
                MakeScene("Bedroom_Unpacked", closed, layout.UnpackedItems);
                MakeScene("Bedroom_Sorted_Socks", socks, layout.SortedItems);
                MakeScene("Bedroom_Sorted_Briefs", briefs, layout.SortedItems);
            }
            finally
            {
                if (previousSetup.Length != 0 && previousSetup.All(s => !string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"BeOCD Bedroom: {catalog.Count} sprite inputs verified, 3 room prefabs and 3 preview scenes saved.");

            GameObject MakeRoom(string name, string alternate)
            {
                var root = new GameObject(name);
                try
                {
                    foreach (var entry in layout.Shell.GroupBy(p => p.Group, StringComparer.Ordinal))
                    {
                        var group = new GameObject(entry.Key);
                        group.transform.SetParent(root.transform, false);
                        foreach (var placement in entry)
                            Place(group.transform, placement, placement.Name == "WARDROBE" ? alternate : null);
                    }
                    return PrefabUtility.SaveAsPrefabAsset(root, $"{Prefabs}/{name}.prefab") ??
                        throw new IOException($"Could not save room prefab '{name}'.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
            }

            void MakeScene(string name, GameObject prefab, PreviewPlacement[] items)
            {
                string path = $"{Scenes}/{name}.unity";
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                PrefabUtility.InstantiatePrefab(prefab, scene);
                foreach (var entry in items.GroupBy(p => p.Group, StringComparer.Ordinal))
                {
                    var group = new GameObject(entry.Key);
                    foreach (var placement in entry)
                        Place(group.transform, placement, null);
                }

                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                var camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = ReferenceHeight / (2f * manifest.Grid.PixelsPerUnit);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(41, 39, 49, 255);
                camera.transform.position = new Vector3(
                    layout.CameraCenterPx[0] / (float)manifest.Grid.PixelsPerUnit,
                    layout.CameraCenterPx[1] / (float)manifest.Grid.PixelsPerUnit,
                    -10f);
                var pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
                pixelPerfect.assetsPPU = manifest.Grid.PixelsPerUnit;
                pixelPerfect.refResolutionX = ReferenceWidth;
                pixelPerfect.refResolutionY = ReferenceHeight;
                pixelPerfect.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;
                pixelPerfect.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;

                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new IOException($"Could not save preview scene '{name}'.");
            }

            void Place(Transform parent, PreviewPlacement placement, string alternate)
            {
                if (placement.PositionPx?.Length != 2 ||
                    !catalog.TryGetValue(alternate ?? placement.SpriteId, out var sprite))
                    throw new InvalidDataException($"Invalid placement '{placement.Name}' for '{placement.SpriteId}'.");

                var instance = new GameObject(placement.Name);
                instance.transform.SetParent(parent, false);
                instance.transform.localPosition = new Vector3(
                    placement.PositionPx[0] / (float)manifest.Grid.PixelsPerUnit,
                    placement.PositionPx[1] / (float)manifest.Grid.PixelsPerUnit,
                    0f);
                var renderer = instance.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = material;
                renderer.sortingOrder = placement.Order;
                instance.SetActive(placement.Enabled);
            }
        }

        private static Material GetMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(PreviewMaterialPath);
            if (material != null)
                return material;

            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null)
                throw new InvalidOperationException("URP's unlit 2D sprite shader is unavailable.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, PreviewMaterialPath);
            return material;
        }

        private sealed class PreviewLayout
        {
            public PreviewPlacement[] Shell { get; set; }
            public PreviewPlacement[] SortedItems { get; set; }
            public PreviewPlacement[] UnpackedItems { get; set; }
            public string WardrobeSocks { get; set; }
            public string WardrobeBriefs { get; set; }
            public int[] CameraCenterPx { get; set; }
        }

        private sealed class PreviewPlacement
        {
            public string Name { get; set; }
            public string SpriteId { get; set; }
            public string Group { get; set; }
            public int[] PositionPx { get; set; }
            public int Order { get; set; }
            public bool Enabled { get; set; }
        }
    }
}
