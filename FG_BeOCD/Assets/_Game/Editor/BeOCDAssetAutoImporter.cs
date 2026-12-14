using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace BeOCD.Editor
{
    public sealed class BeOCDAssetAutoImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(BeOCDAssetManifest.SpritesRoot, StringComparison.Ordinal) ||
                !assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                return;

            string catalogPath = assetPath.StartsWith(BeOCDAssetManifest.Bedroom128Root, StringComparison.Ordinal)
                ? BeOCDAssetManifest.Bedroom128AssetPath
                : BeOCDAssetManifest.AssetPath;
            context.DependsOnSourceAsset(catalogPath);
            try
            {
                var manifest = LoadManifest(catalogPath);
                string relativePath = assetPath.Substring(BeOCDAssetManifest.SpritesRoot.Length);
                if (!manifest.TryGetSpriteByPath(relativePath, out var sprite) || sprite.RelativePath != relativePath)
                    throw new InvalidDataException($"Add '{relativePath}' to the manifest with the exact path and case.");
                CheckSourceSize(assetPath, sprite);
                ApplySettings((TextureImporter)assetImporter, sprite, manifest.Grid.PixelsPerUnit);
            }
            catch (Exception exception) when (exception is IOException || exception is JsonException ||
                exception is InvalidDataException)
            {
                context.LogImportError($"BeOCD {assetPath}: {exception.Message}");
            }
        }

        private static void ApplySettings(TextureImporter importer, SpriteDefinition sprite, int ppu)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = ppu;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = NormalizedPivot(sprite);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            settings.filterMode = FilterMode.Point;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.mipmapEnabled = false;
            settings.npotScale = TextureImporterNPOTScale.None;
            settings.alphaSource = TextureImporterAlphaSource.FromInput;
            settings.alphaIsTransparency = true;
            importer.SetTextureSettings(settings);

            var platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = BeOCDAssetManifest.MaxTextureSize;
            platform.format = TextureImporterFormat.Automatic;
            platform.textureCompression = TextureImporterCompression.Uncompressed;
            platform.crunchedCompression = false;
            importer.SetPlatformTextureSettings(platform);
            importer.ClearPlatformTextureSettings("Standalone");
        }

        private static Vector2 NormalizedPivot(SpriteDefinition sprite) =>
            new Vector2(sprite.PivotPx[0] / sprite.SizePx[0], sprite.PivotPx[1] / sprite.SizePx[1]);

        private static BeOCDAssetManifest LoadManifest(string path) =>
            BeOCDAssetManifest.Parse(File.ReadAllText(path));

        private static void CheckSourceSize(string path, SpriteDefinition sprite)
        {
            using var reader = new BinaryReader(File.OpenRead(path));
            byte[] header = reader.ReadBytes(24);
            if (header.Length != 24 || header[0] != 137 || header[1] != 80 || header[2] != 78 ||
                header[3] != 71 || header[4] != 13 || header[5] != 10 || header[6] != 26 || header[7] != 10 ||
                header[12] != 'I' || header[13] != 'H' || header[14] != 'D' || header[15] != 'R')
                throw new InvalidDataException($"'{path}' is missing a valid PNG header.");

            int width = ReadBigEndian(header, 16);
            int height = ReadBigEndian(header, 20);
            if (width != sprite.SizePx[0] || height != sprite.SizePx[1])
                throw new InvalidDataException(
                    $"{sprite.Id}: source is {width}x{height}, expected {sprite.SizePx[0]}x{sprite.SizePx[1]}.");
        }

        private static int ReadBigEndian(byte[] header, int offset) =>
            (header[offset] << 24) | (header[offset + 1] << 16) | (header[offset + 2] << 8) | header[offset + 3];

        [MenuItem("Tools/BeOCD/Validate Room Assets")]
        public static void ValidateAssets()
        {
            try
            {
                var catalogs = new List<BeOCDAssetManifest> { LoadManifest(BeOCDAssetManifest.AssetPath) };
                if (File.Exists(BeOCDAssetManifest.Bedroom128AssetPath))
                    catalogs.Add(LoadManifest(BeOCDAssetManifest.Bedroom128AssetPath));

                var sprites = catalogs.SelectMany(catalog => catalog.Sprites.Select(definition =>
                    (Definition: definition, PixelsPerUnit: catalog.Grid.PixelsPerUnit))).ToArray();
                var errors = new List<string>();
                var pngPaths = Directory.EnumerateFiles(BeOCDAssetManifest.SpritesRoot, "*", SearchOption.AllDirectories)
                    .Where(path => path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    .Select(path => path.Replace('\\', '/'));
                var registeredPaths = new HashSet<string>(sprites
                    .Select(sprite => BeOCDAssetManifest.SpritesRoot + sprite.Definition.RelativePath),
                    StringComparer.Ordinal);

                foreach (string path in pngPaths)
                {
                    if (!registeredPaths.Remove(path))
                        errors.Add($"Unregistered PNG or incorrect path case: {path}");
                }

                foreach (string path in registeredPaths)
                    errors.Add($"Missing PNG: {path}");

                foreach (var (definition, pixelsPerUnit) in sprites)
                {
                    string path = BeOCDAssetManifest.SpritesRoot + definition.RelativePath;
                    if (registeredPaths.Contains(path))
                        continue;
                    try
                    {
                        CheckSourceSize(path, definition);
                        CheckImportedSprite(path, definition, pixelsPerUnit);
                    }
                    catch (Exception exception) when (exception is IOException || exception is InvalidDataException)
                    {
                        errors.Add(exception.Message);
                    }
                }

                if (errors.Count == 0)
                    Debug.Log($"BeOCD room assets: {sprites.Length} sprites and {catalogs.Sum(c => c.Rooms.Length)} room definitions validated.");
                else
                    Debug.LogError("BeOCD room assets validation failed:\n" + string.Join("\n", errors));
            }
            catch (Exception exception) when (exception is IOException || exception is JsonException ||
                exception is InvalidDataException)
            {
                Debug.LogError($"BeOCD room assets: {exception.Message}");
            }
        }

        private static void CheckImportedSprite(string path, SpriteDefinition definition, int ppu)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (importer == null || sprite == null || importer.spriteImportMode != SpriteImportMode.Single ||
                importer.filterMode != FilterMode.Point || importer.mipmapEnabled ||
                importer.GetDefaultPlatformTextureSettings().textureCompression != TextureImporterCompression.Uncompressed ||
                importer.GetPlatformTextureSettings("Standalone").overridden || sprite.pixelsPerUnit != ppu ||
                sprite.rect.width != definition.SizePx[0] || sprite.rect.height != definition.SizePx[1] ||
                (sprite.pivot - new Vector2(definition.PivotPx[0], definition.PivotPx[1])).sqrMagnitude > 0.0001f)
                throw new InvalidDataException($"{definition.Id}: reimport '{path}' to apply its manifest settings.");
        }
    }
}
