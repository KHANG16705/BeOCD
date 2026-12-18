// Kiểm tra loại giá, ô trống, tủ và ngăn tương ứng.
using System;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenGrid
    {
        public static bool Fitted(Surface s) => Owner(s) == 2 || Owner(s) == 4;
        public static bool FreeShelf(Surface s) => Owner(s) == 1 || Owner(s) == 3;
        // Hai hàng sâu của khay có gờ đỡ riêng. Giữ tọa độ V của bộ mẫu.
        public const int RearLedge = 12, FrontLedge = 24;
        public bool Matches(int i, Rail r) => r.kind == "bowl" ? fit[i] == "green" || fit[i] == "blue" : fit[i] == r.kind;

        public int Occupant(int n, int level, int skip = -1)
        {
            for (int j = 0; j < Count; j++)
            {
                if (j != skip && current[j].rail == n && current[j].z == rails[n].z + level * 3)
                    return j;
            }
            return -1;
        }

        public Spot Fit(int i, int n)
        {
            var r = rails[n];
            return r.At(r.depth == 2 && Occupant(n, 0, i) >= 0 ? 1 : 0);
        }

        public static bool Cabinet(Surface s) => s >= Surface.DishesA && s <= Surface.PantryB;
        public static bool Tray(Surface s) => s >= Surface.Tray1 && s <= Surface.Tray10;

        public static int Owner(Surface s)
        {
            if (s == Surface.DishesA || s == Surface.CupsA)
                return 1;
            if (s == Surface.DishesB || s == Surface.CupsB)
                return 2;
            if (s == Surface.PantryA || s == Surface.PantryB)
                return 3;
            return !Tray(s) ? 0 : s <= Surface.Tray4 ? 4 : s <= Surface.Tray7 ? 5 : 6;
        }

        public bool Show(int n)
        {
            if (n < 0 || n > 7)
                throw new ArgumentOutOfRangeException(nameof(n));
            Blocker = -1;
            if (n != 0)
            for (int i = 0; i < Count; i++)
            {
                if (Obstructs(n, i, current[i], Body(i, current[i])))
                {
                    Blocker = i;
                    return false;
                }
            }
            Open = n;
            return true;
        }

        public string Error(int i, Spot p)
        {
            if (p.s == Surface.Basket)
                return "Dùng ô giỏ";
            if (!Active(p.s) && !current[i].Equals(p))
                return "Hãy mở tủ hoặc ngăn kéo";
            if (!Allowed(i, p.s))
                return Tray(p.s) ? "Sai rãnh dụng cụ" : "Không hợp bề mặt";
            if (p.s == Surface.PantryB && p.v != RearLedge && p.v != FrontLedge)
                return "Đặt lên một trong hai đợt gỗ";
            if (Fitted(p.s))
            {
                if (p.rail < 0 || p.rail >= rails.Length)
                    return "Cần chọn rãnh";
                var r = rails[p.rail];
                if (p.s != r.surface || !Matches(i, r))
                    return "Sai loại hoặc cỡ";
                int level = (p.z - r.z) / 3;
                if (level < 0 || level >= r.depth || !p.Equals(r.At(level)))
                    return "Vượt vách ngăn";
                int bottom = Occupant(p.rail, 0, i);
                if (level > 0 && (bottom < 0 || fit[bottom] != fit[i]))
                    return "Thiếu món cùng loại bên dưới";
                if (Occupant(p.rail, level, i) >= 0)
                    return "Rãnh đã đầy";
            }
            else if (p.rail >= 0)
                return "Sai vị trí";
            var a = areas[(int)p.s];
            var body = Body(i, p);
            if (!FreeShelf(p.s) && (p.u % 4 != 0 || p.v % 4 != 0))
                return "Lệch lưới";
            if (!body.Inside(a) || i == 5 && !Handle(p).Inside(a))
                return "Vượt mép hoặc quá cao";
            if (p.rail < 0 && p.z != a.z)
            {
                bool supported = false;
                for (int j = 0; j < Count; j++)
                {
                    var q = current[j];
                    if (j != i && q.s == p.s && q.u == p.u && q.v == p.v && q.z + size[j].z == p.z &&
                        Stack(i) != 0 && Stack(j) == Stack(i) && size[j].x >= size[i].x && size[j].y >= size[i].y)
                        supported = true;
                }
                if (!supported)
                    return "Thiếu điểm tựa";
            }
            if (Obstructs(Open, i, p, body))
                return "Vướng cửa tủ";
            if (p.s == Surface.Floor)
            {
                foreach (var f in Fixed)
                {
                    if (body.Intersects(f) || i == 5 && Handle(p).Intersects(f))
                        return "Vướng nội thất";
                }
                foreach (var s in Boxes)
                {
                    if (Active(s))
                    {
                        var b = areas[(int)s];
                        var frame = new Area(b.l - 2, b.t - 2, b.r + 2, b.b + 2, 0, 15);
                        if (body.Intersects(frame) || i == 5 && Handle(p).Intersects(frame))
                            return "Vướng khay";
                    }
                }
            }
            if (p.s == Surface.Sink && (body.Intersects(new Area(90, 9, 141, 50)) || body.Intersects(new Area(112, 1, 132, 10))))
                return "Vướng chậu rửa";
            for (int j = 0; j < Count; j++)
            {
                if (j != i && Collides(i, p, j, current[j]))
                    return "Vướng " + labels[j];
            }
            return null;
        }
    }
}
