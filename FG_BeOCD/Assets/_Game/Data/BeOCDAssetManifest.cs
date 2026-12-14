using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace BeOCD
{
    public sealed class BeOCDAssetManifest
    {
        public const string AssetPath = "Assets/_Game/Data/AssetCatalog.json";
        public const string SpritesRoot = "Assets/_Game/Rooms/";
        public const string Bedroom128Root = SpritesRoot + "Bedroom128/";
        public const string Bedroom128AssetPath = Bedroom128Root + "Data/AssetCatalog.json";
        public const int MaxTextureSize = 2048;

        [JsonProperty(Required = Required.Always)]
        public int SchemaVersion { get; set; }

        [JsonProperty(Required = Required.Always)]
        public GridDefinition Grid { get; set; }

        [JsonProperty(Required = Required.Always)]
        public SpriteDefinition[] Sprites { get; set; }

        [JsonProperty(Required = Required.Always)]
        public RoomDefinition[] Rooms { get; set; }

        private readonly Dictionary<string, SpriteDefinition> byId =
            new Dictionary<string, SpriteDefinition>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, SpriteDefinition> byPath =
            new Dictionary<string, SpriteDefinition>(StringComparer.OrdinalIgnoreCase);

        public static BeOCDAssetManifest Parse(string json)
        {
            var manifest = JsonConvert.DeserializeObject<BeOCDAssetManifest>(json);
            if (manifest == null || manifest.SchemaVersion != 1 || manifest.Grid == null)
                throw new InvalidDataException("Expected asset catalog schema 1 with a pixel grid.");
            var grid = manifest.Grid;
            int ppu = grid.PixelsPerUnit;
            if ((ppu != 64 && ppu != 128) || grid.HeightStepPx != ppu / 8 ||
                !EqualsPair(grid.MacroTilePx, ppu, ppu / 2) ||
                !EqualsPair(grid.SubGridPx, ppu / 2, ppu / 4))
                throw new InvalidDataException("Expected a 2:1 pixel grid at 64 or 128 pixels per unit.");

            foreach (var sprite in manifest.Sprites)
            {
                if (sprite == null || string.IsNullOrWhiteSpace(sprite.Id))
                    throw new InvalidDataException("A sprite is missing its ID.");
                if (!IsSpritePath(sprite.RelativePath))
                    throw new InvalidDataException($"{sprite.Id}: expected a relative PNG path under Sprites.");
                if (!IsPositive(sprite.SizePx, 2) || sprite.SizePx[0] > MaxTextureSize ||
                    sprite.SizePx[1] > MaxTextureSize || sprite.PivotPx?.Length != 2 ||
                    !IsInCanvas(sprite.PivotPx[0], sprite.SizePx[0]) ||
                    !IsInCanvas(sprite.PivotPx[1], sprite.SizePx[1]))
                    throw new InvalidDataException($"{sprite.Id}: invalid PNG size or pixel pivot.");
                if (sprite.BoxSubGrid != null && !IsPositive(sprite.BoxSubGrid, 3))
                    throw new InvalidDataException($"{sprite.Id}: boxSubGrid must contain positive W, D, H.");
                if (manifest.byId.ContainsKey(sprite.Id) || manifest.byPath.ContainsKey(sprite.RelativePath))
                    throw new InvalidDataException($"{sprite.Id}: duplicate sprite ID or path ({sprite.RelativePath}).");

                manifest.byId.Add(sprite.Id, sprite);
                manifest.byPath.Add(sprite.RelativePath, sprite);
            }

            var roomIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var room in manifest.Rooms)
            {
                if (room == null || string.IsNullOrWhiteSpace(room.Id) || !roomIds.Add(room.Id))
                    throw new InvalidDataException("A room has a missing or duplicate ID.");
                if (room.Architecture == null || room.Placements == null || room.CloseUps == null)
                    throw new InvalidDataException($"{room.Id}: architecture, placements and closeUps cannot be null.");
                foreach (var id in room.GetSpriteIds())
                {
                    if (id == null || !manifest.byId.ContainsKey(id))
                        throw new InvalidDataException($"{room.Id}: unknown sprite ID '{id}'.");
                }
            }

            return manifest;
        }

        public bool TryGetSprite(string id, out SpriteDefinition sprite) => byId.TryGetValue(id, out sprite);

        public bool TryGetSpriteByPath(string path, out SpriteDefinition sprite) => byPath.TryGetValue(path, out sprite);

        private static bool EqualsPair(int[] values, int x, int y) =>
            values?.Length == 2 && values[0] == x && values[1] == y;

        private static bool IsPositive(int[] values, int length)
        {
            if (values?.Length != length)
                return false;
            foreach (int value in values)
            {
                if (value <= 0)
                    return false;
            }
            return true;
        }

        private static bool IsInCanvas(float value, int size) => value >= 0 && value <= size;

        private static bool IsSpritePath(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".png", StringComparison.Ordinal) ||
                path.IndexOfAny(new[] { '\\', ':', '\0' }) >= 0)
                return false;
            foreach (var part in path.Split('/'))
            {
                if (string.IsNullOrWhiteSpace(part) || part == "." || part == "..")
                    return false;
            }
            return true;
        }
    }

    public sealed class GridDefinition
    {
        public int PixelsPerUnit { get; set; }
        public int[] MacroTilePx { get; set; }
        public int[] SubGridPx { get; set; }
        public int HeightStepPx { get; set; }
    }

    public sealed class SpriteDefinition
    {
        public string Id { get; set; }
        public string RelativePath { get; set; }
        public int[] SizePx { get; set; }
        public float[] PivotPx { get; set; }
        public int[] BoxSubGrid { get; set; }
    }

    public sealed class RoomDefinition
    {
        public string Id { get; set; }
        public int[] RoomRect { get; set; }
        public int[] HallRect { get; set; }
        public Dictionary<string, string> Architecture { get; set; } = new Dictionary<string, string>();
        public DoorDefinition Door { get; set; }
        public PlacementDefinition[] Placements { get; set; } = Array.Empty<PlacementDefinition>();
        public CloseUpDefinition[] CloseUps { get; set; } = Array.Empty<CloseUpDefinition>();

        internal IEnumerable<string> GetSpriteIds()
        {
            foreach (var id in Architecture.Values)
                yield return id;

            if (Door != null)
            {
                yield return Door.ClosedSpriteId;
                yield return Door.OpenSpriteId;
            }

            foreach (var placement in Placements)
            {
                if (placement?.Contents == null)
                    throw new InvalidDataException($"{Id}: a placement or contents list is null.");
                yield return placement.SpriteId;
                if (placement.AlternateSpriteId != null)
                    yield return placement.AlternateSpriteId;
                foreach (var id in placement.Contents)
                    yield return id;
            }

            foreach (var closeUp in CloseUps)
            {
                if (closeUp?.Pairs == null)
                    throw new InvalidDataException($"{Id}: a close-up or pairs list is null.");
                yield return closeUp.BackgroundSpriteId;
                foreach (var pair in closeUp.Pairs)
                {
                    if (pair?.Length != 2)
                        throw new InvalidDataException($"{Id}: each close-up pair must have two sprite IDs.");
                    foreach (var id in pair)
                        yield return id;
                }
            }
        }
    }

    public sealed class DoorDefinition
    {
        public string Edge { get; set; }
        public int[] ClearRect { get; set; }
        public string ClosedSpriteId { get; set; }
        public string OpenSpriteId { get; set; }
    }

    public sealed class PlacementDefinition
    {
        public string Id { get; set; }
        public string SpriteId { get; set; }
        public string AlternateSpriteId { get; set; }
        public int[] Footprint { get; set; }
        public SurfaceDefinition[] Surfaces { get; set; } = Array.Empty<SurfaceDefinition>();
        public string[] Contents { get; set; } = Array.Empty<string>();
    }

    public sealed class SurfaceDefinition
    {
        public string Tag { get; set; }
        public int[] Rect { get; set; }
        public int Height { get; set; }
    }

    public sealed class CloseUpDefinition
    {
        public string Id { get; set; }
        public string PlacementId { get; set; }
        public string BackgroundSpriteId { get; set; }
        public int[][] SlotsPx { get; set; }
        public string[][] Pairs { get; set; } = Array.Empty<string[]>();
    }
}
