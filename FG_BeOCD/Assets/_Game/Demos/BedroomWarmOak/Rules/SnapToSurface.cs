// Căn tranh, đồ trên kệ bàn phím và đồ trong tủ áo vào lưới.
using UnityEngine;
using Drop = BeOCD.WarmOak.WarmOakDemo.Drop;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakGrid
    {
        // Below the headboard line the right-hand wall has room for just one picture
        // column. Keep the same height and slide at most four steps to a valid column.
        public Vector2Int GuidePicture(Drop d, Vector2Int p)
        {
            if (p.x < 994 || p.x > 1030)
                return p;
            foreach (int i in d.allowed)
            {
                var wall = surfaces[i];
                if (wall.id != "Wall" || !wall.limits.Contains(UV(p + d.anchor)) || Fits(d, p, i))
                    continue;
                for (int delta = 4; delta <= 16; delta += 4)
                {
                    var step = new Vector2Int(delta, delta / 2);
                    if (Fits(d, p - step, i))
                        return p - step;
                    if (Fits(d, p + step, i))
                        return p + step;
                }
            }
            return p;
        }

        // A full keyboard only has a single row of valid anchors on this narrow shelf.
        // Clamp to the nearest complete grid cell on the board before testing occupancy.
        public Vector2Int GuideTray(Drop d, Vector2Int p)
        {
            var center = UV(p + d.anchor);
            foreach (int i in d.allowed)
            {
                var area = surfaces[i];
                if (area.id != "Tray" || !area.limits.Contains(center))
                    continue;
                var b = Foot(d, p);
                int du = Pitch * Mathf.Clamp(0, Mathf.CeilToInt((area.limits.xMin - b.xMin) / Pitch),
                    Mathf.FloorToInt((area.limits.xMax - b.xMax) / Pitch));
                int dv = Pitch * Mathf.Clamp(0, Mathf.CeilToInt((area.limits.yMin - b.yMin) / Pitch),
                    Mathf.FloorToInt((area.limits.yMax - b.yMax) / Pitch));
                return p + new Vector2Int(du - dv, (du + dv) / 2);
            }
            return p;
        }

        // Align the contact anchor, never the sprite rectangle. The usual Fit and
        // Intersects checks still decide whether the chosen position can be used.
        public Vector2Int GuideWardrobe(WarmOakDemo room, Drop d, Vector2Int p)
        {
            if (d.pack == WarmOakDemo.Pack.Free)
                return p;
            var center = UV(p + d.anchor);
            foreach (int index in d.allowed)
            {
                var s = surfaces[index];
                if (!s.limits.Contains(center))
                    continue;
                int u, v, pitch;
                if (d.pack == WarmOakDemo.Pack.Fold && (s.id == "UpperShelf" || s.id == "LowerShelf"))
                {
                    int offset = s.id == "UpperShelf" ? 0 : 36;
                    u = 514 + offset - (d.anchor.x == 0 ? 4 : 0);
                    v = 66 + offset - (d.anchor.x == 0 ? 4 : 0);
                    pitch = 24;
                }
                else if (d.pack == WarmOakDemo.Pack.Small && s.wardrobe && s.drawer >= 0 && room.DrawerReady(s.drawer))
                {
                    u = s.id == "WardrobeTop" ? 586 : 606;
                    if (center.x >= u + 12)
                        u += 24;
                    v = s.id == "WardrobeTop" ? 118 : 134;
                    pitch = 28;
                }
                else
                    continue;
                v += pitch * Mathf.Clamp(Mathf.RoundToInt((center.y - v) / pitch), 0, 2);
                if (Mathf.Abs(center.y - v) >= pitch / 2 + 1 || Mathf.Abs(center.x - u) > 16)
                    continue;
                var target = new Vector2Int(u - v, (u + v) / 2) - d.anchor;
                if (Fits(d, target, index))
                    return target;
            }
            return p;
        }
    }
}
