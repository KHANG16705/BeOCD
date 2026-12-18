// Kiểm tra kích thước, khoảng trống, ngăn kéo và vật cản.
using System;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingLayout
    {
        // Half extents along the two floor axes and full height. Sprite shadows never occupy space.
        public (int x, int y, int h) Size(int i, Spot p)
        {
            if (Book(i))
                return p.pose == "upright" ? (9, 4, 28) : (9, 14, 8);
            return ids[i] switch
            {
                "Tray" => (16, 25, 3),
                "Teapot" => (10, 10, 23),
                "Cup0" or "Cup1" => (5, 5, 12),
                "Basket" => (12, 15, 24),
                "Landscape" or "Photo" => (4, 12, 25),
                "Art0" or "Art1" => (31, 3, 48),
                "Clock" => (17, 3, 38),
                "Pothos" or "Plant" => (8, 8, 43),
                "Flowers" => (8, 8, 34),
                "Pencils" => (6, 6, 25),
                "Lamp" => (12, 12, 63),
                "DinoGreen" => (7, 14, 30),
                "DinoOrange" => (7, 14, 24),
                "Speaker" => (10, 16, 22),
                "Console" => (11, 21, 13),
                "Pillow0" or "Pillow1" or "Pillow2" => p.surface == Surface.Seat ? (9, 19, 35) : (16, 20, 17),
                "Throw" => p.pose == "drape" ? (7, 34, 48) : (17, 28, 14),
                "Umbrella0" or "Umbrella1" => p.pose == "up" ? (3, 3, 72) : (5, 32, 9),
                "Rattan" => (12, 12, 40),
                "Cookies" => (9, 10, 9),
                "Remote" => p.pose == "sideways" ? (13, 4, 4) : (5, 12, 4),
                "Game" or "Movie" or "Music" => (9, 7, 4),
                "Die" => (5, 5, 10),
                "Cards" => (9, 7, 6),
                "Charger" => (6, 7, 11),
                "Cable" => (6, 7, 6),
                "Headphones" => (9, 9, 13),
                _ => (8, 6, 10)
            };
        }

        public bool Child(int i, Surface s) => (i == tray && s == Surface.Tray) || (i == stand && s == Surface.Stand);

        public bool Overlap(int i, Spot p, int j, Spot q)
        {
            if (p.surface != q.surface || p.surface == Surface.Bag)
                return false;
            // The fold comes over the backrest onto the seat behind the cushions.
            if (p.surface == Surface.Seat && (p.pose == "drape" && ids[j].StartsWith("Pillow", StringComparison.Ordinal)
                || q.pose == "drape" && ids[i].StartsWith("Pillow", StringComparison.Ordinal)))
                return Math.Abs(p.v - q.v) < 50;
            var a = Size(i, p);
            var b = Size(j, q);
            return Math.Abs(p.u - q.u) < a.x + b.x && (p.surface == Surface.Wall || Math.Abs(p.v - q.v) < a.y + b.y) &&
                p.z < q.z + b.h && q.z < p.z + a.h;
        }

        bool Free(Spot[] a, int i, Spot p)
        {
            for (int j = 0; j < a.Length; j++)
            {
                if (i != j && Overlap(i, p, j, a[j]))
                    return false;
            }
            return true;
        }

        public static bool DrawerItem(string id) => id is "PadRed" or "PadBlue" or "Remote" or "Headphones"
            or "Charger" or "Cable" or "Game" or "Movie" or "Music" or "Domino" or "Cards" or "Die";

        MovePlan Fit(int i, Surface s, P center, int l, int b, int r, int f, int z, string pose, int tolerance)
        {
            var p = new Spot(s, 0, 0, z, pose);
            var d = Size(i, p);
            if (r - l < 2 * d.x || f - b < 2 * d.y)
                return default;
            int step = s == Surface.Floor ? 4 : 2;
            int u = Math.Clamp(Snap(center.x, step), l + d.x, r - d.x);
            int v = Math.Clamp(Snap(center.y, step), b + d.y, f - d.y);
            if (Math.Abs(center.x - u) > tolerance || Math.Abs(center.y - v) > tolerance)
                return default;
            int reach = Drawer(s) || s == Surface.Tray ? 10 : 0;
            for (int radius = 0; radius <= reach; radius++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    for (int y = -radius; y <= radius; y++)
                    {
                        if (Math.Abs(x) + Math.Abs(y) != radius)
                            continue;
                        p.u = u + x;
                        p.v = v + y;
                        if (p.u < l + d.x || p.u > r - d.x || p.v < b + d.y || p.v > f - d.y)
                            continue;
                        if (!Free(Items, i, p))
                            continue;
                        return Put(i, p);
                    }
                }
            }
            return default;
        }

        public bool ClearOfFurniture(int i, Spot p)
        {
            var d = Size(i, p);
            bool Hits(int l, int b, int r, int f) => p.u + d.x > l && p.u - d.x < r && p.v + d.y > b && p.v - d.y < f;
            if (p.surface == Surface.Floor)
            {
                if (Hits(4, 12, 38, 116) || Hits(4, 124, 50, 322) || Hits(100, 154, 164, 296) ||
                   Hits(199, 112, 294, 340) || Hits(210, 380, 267, 437))
                    return false;
                if (d.h > 12 && (Hits(49, 268, 88, 318) || Hits(49, 128, 88, 178)))
                    return false;
            }
            if (p.surface == Surface.TV && (Hits(12, 167, 34, 171) || Hits(12, 272, 34, 276) || Hits(18, 148, 24, 294)))
                return false;
            return true;
        }

        MovePlan Put(int i, Spot p)
        {
            var a = Lift(i);
            if (!ClearOfFurniture(i, p) || !Free(a, i, p))
                return default;
            Spot src = Items[i];
            for (int j = 0; j < a.Length; j++)
            {
                if (!Child(i, a[j].surface))
                    continue;
                if (p.surface == Surface.Under || p.surface == Surface.Cubby || Shelf(p.surface))
                    return default;
                a[j].u += p.u - src.u;
                a[j].v += p.v - src.v;
                a[j].z += p.z - src.z;
            }
            a[i] = p;
            return new MovePlan { next = a };
        }
    }
}
