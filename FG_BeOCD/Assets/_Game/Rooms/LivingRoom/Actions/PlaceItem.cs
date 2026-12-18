// Tìm vị trí thả theo con trỏ, bề mặt và tư thế món đồ.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingLayout
    {
        public static int Slot(P point) => point.x >= 24 && point.x < 122 && point.y >= 90 && point.y < 630 ? (point.y - 90) / 90 : -1;
        static int Snap(int value, int step = 2) => Mathf.RoundToInt((float)value / step) * step;

        public static bool InsideDrawer(int d, P p)
        {
            var uv = Plane(p, DrawerZ(d) + 3);
            return uv.x >= 46 && uv.x <= 89 && uv.y >= DrawerV(d) - 2 && uv.y <= DrawerV(d) + 52;
        }

        // Mỗi nhánh trả về một phương án đặt. Chỉ Commit mới thay đổi danh sách đồ.
        public MovePlan Resolve(int i, P cursor, P offset, bool? manual)
        {
            if (Bag.Visible && Slot(cursor) >= 0)
                return Store(i, Slot(cursor));
            string id = ids[i];
            bool book = Book(i);
            var target = cursor + offset;
            if (Open >= 0 && InsideDrawer(Open, cursor))
            {
                return PlaceInDrawer(i, id, cursor);
            }
            if (id == "Art0" || id == "Art1" || id == "Clock")
            {
                int depth = id == "Clock" ? 6 : 0;
                int u = cursor.x - 704 + depth;
                if (u > 22 && u < 204 && cursor.y < 258 + u / 2)
                {
                    var p = new Spot(Surface.Wall, Snap(u), depth, Snap(268 + (u + depth) / 2 - target.y));
                    var dim = Size(i, p);
                    p.u = Math.Clamp(p.u, Math.Max(38 + dim.x, id == "Clock" ? 62 : 72), 193 - dim.x);
                    p.z = Math.Clamp(p.z, 16, 219 - dim.h);
                    return Put(i, p);
                }
            }
            if ((id == "Cup0" || id == "Cup1" || id == "Teapot") && Items[tray].surface != Surface.Bag)
            {
                var t = Items[tray];
                var at = Plane(cursor, t.z + 3);
                if (Math.Abs(at.x - t.u) <= 19 && Math.Abs(at.y - t.v) <= 28)
                    return Fit(i, Surface.Tray, at, t.u - 15, t.v - 24, t.u + 15, t.v + 24, t.z + 3, "default", 12);
            }
            if (id.StartsWith("Umbrella", StringComparison.Ordinal) && Items[stand].surface == Surface.Floor)
            {
                var t = Items[stand];
                P diff = cursor - t.Pixel;
                if (Math.Abs(diff.x) <= 20 && diff.y >= -56 && diff.y <= 6)
                {
                    foreach (int sign in new[] { -1, 1 })
                    {
                        var move = Put(i, new Spot(Surface.Stand, t.u + sign * 4, t.v - sign * 3, 3, "up"));
                        if (move.Accepted)
                            return move;
                    }
                    return default;
                }
            }
            // The visible spine is on the front face, nine units in front of the pivot.
            // Use its two halves as insertion targets even near the right end of the shelf.
            if (book && manual != true)
            {
                for (int j = 0; j < Items.Length; j++)
                {
                    Spot q = Items[j];
                    if (i == j || !Shelf(q.surface) || q.pose != "upright")
                        continue;
                    P delta = cursor - Project(q.u + 9, q.v, q.z);
                    if (delta.x < -4 || delta.x >= 4 || delta.y + delta.x * .5f < -28 || delta.y + delta.x * .5f > 0)
                        continue;
                    return InsertBesideBook(i, j, q, delta);
                }
            }
            int vShelf = 732 - cursor.x;
            if (vShelf >= 14 && vShelf <= 114)
            {
                for (Surface s = Surface.Bottom; s <= Surface.Top; s++)
                {
                    int z = Height(s);
                    int dy = cursor.y - Project(28, vShelf, z).y;
                    if (dy < -34 || dy > 6)
                        continue;
                    if (book)
                    {
                        return PlaceBookOnShelf(i, s, vShelf, manual);
                    }
                    if (Size(i, new Spot(s, 25, 40, z)).h > 37)
                        return default;
                    // Face the green dinosaur into the opening and bring the small props forward.
                    int u = id switch
                    {
                        "DinoGreen" or "Flowers" => 30,
                        "Pencils" or "Landscape" => 28,
                        _ => 25
                    };
                    return Fit(i, s, new P(u, vShelf), 9, 17, 38, 111, z, "default", 12);
                }
            }
            string pose = book ? (manual == true || !manual.HasValue ? "flat" : "upright") :
                id switch
                {
                    "Pillow0" or "Pillow1" => "flat",
                    "Throw" => "fold",
                    "Umbrella0" or "Umbrella1" => "down",
                    _ => "default"
                };
            bool floorOnly = id == "Rattan" || pose == "down" || id == "Art0" || id == "Art1" || id == "Clock";
            bool textile = id.StartsWith("Pillow", StringComparison.Ordinal) || id == "Throw";
            if (book && manual != false)
            {
                for (int j = 0; j < Items.Length; j++)
                {
                    Spot q = Items[j];
                    if (i == j || !Book(j) || !Visible(q) || q.pose != "flat" || Shelf(q.surface))
                        continue;
                    var delta = cursor - q.Pixel;
                    if (Math.Abs(delta.x) + 2 * Math.Abs(delta.y + 6) > 28)
                        continue;
                    return StackBook(i, q);
                }
            }
            if (!floorOnly)
            {
                foreach (var b in boards)
                {
                    if (textile && b.s != Surface.Seat)
                        continue;
                    if (b.s == Surface.Seat && !(textile || book || DrawerItem(id)))
                        continue;
                    P uv = Plane(cursor, b.z);
                    if (uv.x < b.left - 3 || uv.x > b.right + 3 || uv.y < b.back - 3 || uv.y > b.front + 3)
                    {
                        if (b.s != Surface.Seat || id != "Throw" || !TryBackrest(cursor, out int backV))
                            continue;
                        uv.y = backV;
                    }
                    if (b.s == Surface.Seat && id == "Throw")
                        return Put(i, new Spot(b.s, 250, Math.Clamp(Snap(uv.y), 166, 284), 29, "drape"));
                    if (b.s == Surface.Seat && textile)
                        return PlaceCushion(i, uv, b.back, b.front, b.z);
                    string variant = pose;
                    int h = Size(i, new Spot(b.s, 0, 0, b.z, variant)).h;
                    if (b.z + h > b.ceiling)
                        return default;
                    return Fit(i, b.s, uv, b.left, b.back, b.right, b.front, b.z, variant, 21);
                }
            }
            var floor = Plane(target, 0);
            return Fit(i, Surface.Floor, floor, 4, 4, 320, 448, 0, pose, 9);
        }

        // Ngoài mặt đệm, cho phép thả chăn trực tiếp lên mặt lưng ghế đang nhìn thấy.
        static bool TryBackrest(P cursor, out int v)
        {
            const int back = 292, top = 76;
            P rail = Plane(cursor, top);
            if (rail.x >= 257 && rail.x <= back && rail.y >= 131 && rail.y <= 319)
            {
                v = rail.y;
                return true;
            }
            v = Project(back, 0, 0).x - cursor.x;
            int z = Project(back, v, 0).y - cursor.y;
            return v >= 114 && v <= 339 && z >= 22 && z <= top;
        }

        MovePlan PlaceCushion(int i, P uv, int back, int front, int z)
        {
            var p = new Spot(Surface.Seat, Math.Clamp(Snap(uv.x), 218, 234), 0, z);
            int halfWidth = Size(i, p).y;
            int start = Math.Clamp(Snap(uv.y), back + halfWidth, front - halfWidth);
            // Tìm ô gần nhất trong một bề ngang gối. Giữ nguyên mọi món đã đặt.
            for (int delta = 0; delta <= 2 * halfWidth; delta += 2)
            {
                p.v = start - delta;
                if (p.v >= back + halfWidth && Free(Items, i, p))
                    return Put(i, p);
                p.v = start + delta;
                if (delta > 0 && p.v <= front - halfWidth && Free(Items, i, p))
                    return Put(i, p);
            }
            return default;
        }

        private MovePlan PlaceInDrawer(int i, string id, P cursor)
        {
            if (!DrawerItem(id))
                return default;
            int v = DrawerV(Open), z = DrawerZ(Open) + 3;
            return Fit(i, DrawerAt(Open), Plane(cursor, z), 51, v + 3, 85, v + 47, z,
                id == "Remote" ? "sideways" : "default", 20);
        }
    }
}
