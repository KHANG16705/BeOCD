#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BeOCD.Editor
{
    /// <summary>
    /// Automatically applies BeOCD pixel-art import rules (PPU=64, Point, Compression=None, No MipMaps, exact Pivots)
    /// to every sprite placed under Assets/_Game/Sprites/.
    /// </summary>
    public class BeOCDAssetAutoImporter : AssetPostprocessor
    {
        private const string SpritesRoot = "Assets/_Game/Sprites/";
        private const float PixelsPerUnit = 64f;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SpritesRoot))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;

            // Default Single mode; sprite sheets use Multiple mode for 48x64 slicing in Sprite Editor
            bool isCharSheet = assetPath.Contains("/Characters/") && assetPath.EndsWith("_Sheet.png");
            importer.spriteImportMode = isCharSheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;

            if (assetPath.Contains("/Characters/"))
            {
                // Exact 48x64 feet baseline at y=60 (4px from bottom -> 4 / 64 = 0.0625)
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.5f, 0.0625f);
            }
            else if (assetPath.Contains("/Items_3D/"))
            {
                // Exact isometric bottom-center contact pivot (4px from bottom per Items_3D_Manifest.json)
                importer.GetSourceTextureWidthAndHeight(out _, out int texHeight);
                float pivotY = texHeight > 0 ? 4f / texHeight : 0.125f;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.5f, pivotY);
            }
            else if (assetPath.Contains("/CloseUp_OCD/01_Wardrobe_Shirts/") || assetPath.Contains("/Bedroom_HD/Closet_Hanging/"))
            {
                // Hanger hook pivot near top-center so clothes snap cleanly onto the wardrobe rod
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.5f, 0.92f);
            }
            else if (assetPath.Contains("/Bedroom_HD/Furniture/"))
            {
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.5f, 0.10f);
            }
            else if (assetPath.Contains("/Bedroom_HD/Closet_Folded_Socks_Shoes/")
                  || assetPath.Contains("/Bedroom_HD/Desk_And_Wall/")
                  || assetPath.Contains("/Bedroom_HD/Bookshelf_Sortable/"))
            {
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.5f, 0.14f);
            }
            else
            {
                settings.spriteAlignment = (int)SpriteAlignment.Center;
            }

            importer.SetTextureSettings(settings);
        }
    }
}
#endif
