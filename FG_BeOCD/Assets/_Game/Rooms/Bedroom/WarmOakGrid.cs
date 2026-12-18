// Tọa độ và bề mặt trong phòng ngủ. Đọc Resolve để xem cách tìm chỗ đặt.
using System;
using UnityEngine;
using Drop = BeOCD.WarmOak.WarmOakDemo.Drop;

namespace BeOCD.WarmOak
{
    // Coordinates are integer pixels, from the top left. U and V run along the two floor axes.
    [Serializable]
    public sealed partial class WarmOakGrid
    {
        public const int Pitch = 4; // one cell has diagonals 8 x 4, i.e. 1/16 of 128 x 64
        private const int Width = 1280, Height = 720;

        public enum Result
        {
            Ready, WrongSurface, Edge, Occupied, Locked
        }

        [Serializable]
        public sealed class Surface
        {
            public string id, label;
            public int elevation;
            public int drawer = -1;
            public bool wardrobe;
            public Rect limits;
        }

        public Surface[] surfaces;

        // A box is expressed in the two horizontal room axes and vertical height, in pixels.
        // Touching faces are legal. Neither the renderer, its shadow nor transparent borders
        // contribute any volume.
        [Serializable]
        public struct Solid
        {
            public Rect footprint;
            public float bottom, top;

            public bool Overlaps(Solid b) => bottom < b.top && b.bottom < top && footprint.Overlaps(b.footprint);
        }

        public Solid[] furniture;
        public static Vector2 UV(Vector2Int p) => new Vector2(p.y + p.x * .5f, p.y - p.x * .5f);

        public static Vector2Int Snap(Drop d, Vector2Int raw)
        {
            var origin = new Vector2Int(640, 610);
            Vector2 axes = UV(raw + d.anchor - origin);
            int u = Mathf.RoundToInt(axes.x / Pitch) * Pitch;
            int v = Mathf.RoundToInt(axes.y / Pitch) * Pitch;
            return origin + new Vector2Int(u - v, (u + v) / 2) - d.anchor;
        }

        public static Rect Foot(Drop d, Vector2Int pivot)
        {
            var box = d.support;
            box.position += UV(pivot);
            return box;
        }

        public Result Resolve(WarmOakDemo room, Drop d, Vector2Int snapped, out int zone)
        {
            zone = -1;
            var center = UV(snapped + d.anchor);
            // Prefer the visible tray over the scene behind it. Closed drawers are not surfaces.
            for (int i = surfaces.Length - 1; i >= 1; i--)
            {
                var s = surfaces[i];
                if (!s.limits.Contains(center))
                    continue;
                if (s.id == "Wall" && snapped.x + d.anchor.x < 790)
                    continue;
                if (s.drawer >= 0 && !room.DrawerReady(s.drawer))
                    continue;
                if (s.id == "Tray" && !room.TrayOpen)
                    continue;
                zone = i;
                break;
            }
            if (zone < 0)
                zone = 0;
            var area = surfaces[zone];
            if (area.wardrobe && !room.Open)
                return Result.Locked;
            if (Array.IndexOf(d.allowed, zone) < 0)
                return Result.WrongSurface;
            if (!Fits(d, snapped, zone))
                return Result.Edge;
            if (zone == 0)
            {
                if (InPath(d, snapped, TrayPath(room.TraySlide)))
                    return Result.Occupied;
                if (room.ActiveDrawer >= 0 && InPath(d, snapped, DrawerPath(room.ActiveDrawer)))
                    return Result.Occupied;
            }
            foreach (var other in room.Movable)
            {
                if (other.inBasket)
                    continue;
                if (Intersects(d, snapped, zone, other, other.location, other.zone, room.TraySlide))
                    return Result.Occupied;
            }
            return Result.Ready;
        }
    }
}
