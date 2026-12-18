// Kiểm tra mặt đặt, va chạm, chồng đồ và đường mở ngăn kéo.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenGrid
    {
        static int Stack(int i)
        {
            if (i == 6 || i == 7 || i >= 32 && i <= 35 || i >= 60 && i <= 63 || i == 80 || i == 81)
                return 1;
            if (i == 8 || i == 9 || i == 36 || i == 37 || i == 64 || i == 65)
                return 2;
            return i == 29 || i == 58 ? 3 : 0;
        }

        public static bool Portable(int i) => i != 0 && i != 18 && i != 20 && i != 28;

        public static bool Allowed(int i, Surface s)
        {
            switch (s)
            {
                case Surface.Basket:
                    return Portable(i);
                case Surface.Floor:
                    return true;
                case Surface.Cook:
                    return i == 4 || i == 5;
                case Surface.DishesA:
                case Surface.CupsA:
                    // Hai tầng dùng chung nhóm đồ. Chiều cao thực quyết định món nào vừa.
                    return i is 2 or 10 or 11 or 12 or 16 or 17 or 21 or 22 or 25 or 26 or 38 or 39;
                case Surface.DishesB:
                    return Stack(i) == 1;
                case Surface.CupsB:
                    return Stack(i) == 2 || i == 38 || i == 39 || i == 10 || i == 11;
                case Surface.PantryA:
                    return i is 13 or 16 or 17 or 24 or 25 or 26 or 27 or 53;
                case Surface.PantryB:
                    return i is 48 or 52 or 17 or 25 or 27;
                case Surface.Spices:
                case Surface.SpicesTop:
                    return i == 30 || i == 24 || i == 25 || i == 27 || i == 17 || i == 53;
                case Surface.Tray1:
                    return i == 40 || i == 41 || i >= 66 && i <= 69;
                case Surface.Tray2:
                    return i == 42 || i == 43 || i >= 70 && i <= 73;
                case Surface.Tray3:
                    return i == 44 || i == 45 || i >= 74 && i <= 77;
                case Surface.Tray4:
                    return i == 46 || i == 78 || i == 79;
                case Surface.Tray5:
                    return i == 49 || i == 56;
                case Surface.Tray6:
                    return i == 47 || i == 50;
                case Surface.Tray7:
                    return i == 54 || i == 55;
                case Surface.Tray8:
                    return i == 51;
                case Surface.Tray9:
                    return Stack(i) == 3;
                case Surface.Tray10:
                    return i == 57 || i == 59;
                default:
                    return i != 18;
            }
        }

        public bool Active(Surface s) => Owner(s) > 0 ? Open == Owner(s) : s == Surface.BoxA ? boxA : s == Surface.BoxB ? boxB : s != Surface.Basket;

        public Area Body(int i, Spot p)
        {
            if (p.rail >= 0)
            {
                var r = rails[p.rail];
                int h = r.surface == Surface.DishesB ? r.d : size[i].z;
                return new Area(r.u - r.w / 2, r.v - r.d / 2, r.u - r.w / 2 + r.w, r.v - r.d / 2 + r.d, p.z, p.z + h);
            }
            var v = size[i];
            return new Area(p.u - v.x / 2, p.v - v.y / 2, p.u + v.x / 2, p.v + v.y / 2, p.z, p.z + v.z);
        }

        // The pan's elevated handle is a separate solid, never part of its contact patch.
        static Area Handle(Spot p) => new Area(p.u - 3, p.v - 29, p.u + 3, p.v - 13, p.z + 4, p.z + 8);

        public bool Collides(int i, Spot a, int j, Spot b)
        {
            if (a.s == Surface.Basket || b.s == Surface.Basket)
                return false;
            // A closed tray occupies the inside of the base unit, not the aisle.
            if (Tray(a.s) != Tray(b.s) && (!Active(a.s) || !Active(b.s)))
                return false;
            var x = Body(i, a);
            var y = Body(j, b);
            return x.Intersects(y) || i == 5 && Handle(a).Intersects(y) || j == 5 && x.Intersects(Handle(b));
        }

        public bool Covered(int i)
        {
            var p = current[i];
            if (p.rail >= 0)
                return p.z == rails[p.rail].z && Occupant(p.rail, 1) >= 0;
            if (Stack(i) == 0 || p.s == Surface.Basket)
                return false;
            for (int j = 0; j < Count; j++)
            {
                var q = current[j];
                if (p.s == q.s && p.u == q.u && p.v == q.v && q.z > p.z)
                    return true;
            }
            return false;
        }

        public static int Snap(float f) => Mathf.RoundToInt(f / 4f) * 4;

        public static P Axes(P p, int z)
        {
            float x = (p.x - 608) * .5f, y = p.y - 302 + z;
            return new P(Snap(y + x), Snap(y - x));
        }

        public Spot Place(int i, Surface s, int u, int v)
        {
            int z = areas[(int)s].z;
            if (Stack(i) > 0)
            for (int j = 0; j < Count; j++)
            {
                var t = current[j];
                if (i != j && Stack(i) == Stack(j) && t.s == s && t.u == u && t.v == v && size[j].x >= size[i].x)
                    z = Math.Max(z, t.z + size[j].z);
            }
            return new Spot(s, u, v, z);
        }

        // Swept envelope of one mechanism, including the full extension of the drawer.
        static Area Sweep(int n)
        {
            if (n <= 3)
            {
                int u = 76 + (n - 1) * 70;
                return new Area(u, 32, u + (n == 3 ? 60 : 70), 68, 155, 218);
            }
            if (n == 7)
                return new Area(77, 64, 155, 102, 7, 87);
            int z = 61 - (n - 4) * 27;
            return new Area(217, 64, 275, 113, z, z + 25);
        }

        static bool Obstructs(int n, int i, Spot p, Area body)
        {
            if (n == 0 || p.s == Surface.Basket || Owner(p.s) > 0)
                return false;
            var a = Sweep(n);
            return body.Intersects(a) || i == 5 && Handle(p).Intersects(a);
        }
    }
}
