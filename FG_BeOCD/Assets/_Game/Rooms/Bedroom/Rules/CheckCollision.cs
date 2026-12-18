// Kiểm tra kích thước, vật cản và khoảng trống khi mở ngăn kéo hoặc kéo kệ.
using System;
using UnityEngine;
using Drop = BeOCD.WarmOak.WarmOakDemo.Drop;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakGrid
    {
        private static bool Inside(Rect outer, Rect inner) =>
            inner.xMin >= outer.xMin && inner.xMax <= outer.xMax &&
            inner.yMin >= outer.yMin && inner.yMax <= outer.yMax;

        private Solid Volume(Drop d, Vector2Int p, int index, int slide = 0)
        {
            var s = surfaces[index];
            var b = Foot(d, p);
            float z = s.elevation;
            if (s.id == "Wall")
            {
                // A wall hanging occupies width along the wall and height above the skirting.
                z = -94 - b.yMax;
                b = Rect.MinMaxRect(p.x + d.ink.xMin - 94, -94, p.x + d.ink.xMax - 94, -91);
            }
            else
                b.position += new Vector2(z - slide, z);
            return new Solid { footprint = b, bottom = z, top = z + d.height };
        }

        private bool SupportedByFloor(Drop d, Vector2Int p, Rect b)
        {
            // Main floor plus entry strip. The furniture is checked at its base, not its projection.
            if (b.xMin < 546 || b.xMax > 930 || b.yMin < -94 || b.yMax > 418 ||
                (b.yMax > 290 && b.xMin < 674))
                return false;
            var box = Volume(d, p, 0);
            foreach (var part in furniture)
            {
                if (part.Overlaps(box))
                    return false;
            }
            return true;
        }

        // Kiểm tra phần đế của vật trên bề mặt. Bóng vẽ riêng nên không chiếm chỗ.
        public bool Fits(Drop item, Vector2Int pivot, int index)
        {
            var s = surfaces[index];
            var b = Foot(item, pivot);
            if (index == 0)
            {
                if (!SupportedByFloor(item, pivot, b))
                    return false;
            }
            else if (!Inside(s.limits, b))
                return false;

            var bounds = item.ink;
            bounds.position += pivot;
            if (bounds.xMin < 0 || bounds.xMax > Width || bounds.yMin < 0 || bounds.yMax > Height)
                return false;
            // Mask the parts hidden behind the wardrobe and the desk side panel.
            // For a projected box, screen x ranges from Umin-Vmax to Umax-Vmin.
            if (s.id == "Desk" && (b.xMin - b.yMax < 478 || b.xMax - b.yMin > 706 || bounds.xMin < 477))
                return false;
            if (s.id == "Nightstand" && (b.xMin - b.yMax < 711 || b.xMax - b.yMin > 816))
                return false;
            // The peg is an actual single hook. Headphones can also rest on flat surfaces.
            if (s.id == "Hook")
                return Mathf.Abs(pivot.x - 669) <= 3 && Mathf.Abs(pivot.y - 236) <= 3;
            if (s.id == "Hutch" && bounds.yMin < 31)
                return false;
            bool shelf = s.id == "UpperShelf" || s.id == "LowerShelf";
            bool wall = s.id == "Wall";
            if (index == 0)
                return true;
            if (!shelf && !wall && s.drawer < 0)
                return true;
            // Upright objects may extend up from the supporting plane. Inside a compartment
            // their silhouettes must also clear the sides, shelf above and front lip.
            foreach (var pixel in item.opaque)
            {
                int x = pivot.x + pixel.x, y = pivot.y + pixel.y;
                float u = y + x * .5f, v = y - x * .5f;
                if (shelf && (x < 380 || x > 468 || u < s.limits.xMax - 35 || u > s.limits.xMax))
                    return false;
                if (wall && (x < 790 || x > 1020 || v < -285 || v > (x < 954 ? -191 : -100)))
                    return false;
                if (s.drawer >= 0 && (u > s.limits.xMax || v > s.limits.yMax))
                    return false;
            }
            return true;
        }

        public bool Intersects(Drop a, Vector2Int ap, int ai, Drop b, Vector2Int bp, int bi, int slide = 0)
        {
            if (a == b)
                return false;
            // The wheels and seat can slide below an elevated object. The backrest is narrower.
            if (a.chair && bi != 0)
                return InPath(a, ap, Volume(b, bp, bi, surfaces[bi].id == "Tray" ? slide : 0));
            if (b.chair && ai != 0)
                return InPath(b, bp, Volume(a, ap, ai, surfaces[ai].id == "Tray" ? slide : 0));
            // Separate drawers are never extended together. Their fronts and travel are checked
            // against the floor when opening, not reserved on the ground while closed.
            if (ai != bi && (surfaces[ai].drawer >= 0 || surfaces[bi].drawer >= 0))
                return false;
            return Volume(a, ap, ai, surfaces[ai].id == "Tray" ? slide : 0)
                .Overlaps(Volume(b, bp, bi, surfaces[bi].id == "Tray" ? slide : 0));
        }

        private static bool InPath(Drop d, Vector2Int p, Solid path)
        {
            var b = Foot(d, p);
            if (d.height <= path.bottom || !path.footprint.Overlaps(b))
                return false;
            // At keyboard height only the backrest of the chair can touch the sliding board.
            if (d.chair && path.bottom >= 50)
                return Rect.MinMaxRect(b.xMax - 12, b.yMin + 5, b.xMax, b.yMax - 5).Overlaps(path.footprint);
            return true;
        }

        private Solid DrawerPath(int i)
        {
            var s = Array.Find(surfaces, t => t.drawer == i);
            var rect = s.limits;
            rect.position += Vector2.one * s.elevation;
            rect = Rect.MinMaxRect(rect.xMin - 2, rect.yMin - 2, rect.xMax + 2, rect.yMax + 2);
            // The wardrobe storage plane is recessed 8px below the sliding frame.
            int rim = s.elevation + (s.wardrobe ? 8 : 0);
            return new Solid { footprint = rect, bottom = rim - 14, top = rim + 18 };
        }

        private static Solid TrayPath(int slide) => new Solid
        {
            footprint = Rect.MinMaxRect(586, -38, 644 - slide, 30),
            bottom = 54,
            top = 75
        };

        public bool CanExtend(WarmOakDemo room, int drawer)
        {
            var path = drawer < 0 ? TrayPath(0) : DrawerPath(drawer);
            foreach (var d in room.Movable)
            {
                if (!d.inBasket && d.zone == 0 && InPath(d, d.location, path))
                    return false;
            }
            return true;
        }
    }
}
