// Nhấc sách, chèn sách trên kệ và kiểm tra thứ tự theo mùa.
using System;
using System.Collections.Generic;
using System.Linq;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingLayout
    {
        public int Season(int i) => Book(i) ? (int.Parse(ids[i].Substring(3)) - 1) / 4 : -1;

        public int Seasons()
        {
            int n = 0;
            for (Surface s = Surface.Bottom; s <= Surface.Top; s++)
            {
                int first = -1, count = 0;
                for (int j = 0; j < ids.Length; j++)
                {
                    if (Items[j].surface == s && Book(j))
                    {
                        if (first < 0)
                            first = Season(j);
                        if (first != Season(j))
                        {
                            count = 0;
                            break;
                        }
                        count++;
                    }
                }
                if (count == 4)
                    n++;
            }
            return n;
        }

        // A proposed move includes the entire affected row. Escape and invalid releases discard it.
        Spot[] Lift(int i)
        {
            var a = (Spot[])Items.Clone();
            Spot p = a[i];
            a[i].surface = Surface.Bag;
            if (!Book(i))
                return a;
            if (p.pose == "flat")
            {
                for (int j = 0; j < a.Length; j++)
                {
                    if (a[j].surface == p.surface && a[j].u == p.u && a[j].v == p.v && a[j].z > p.z &&
                                           Book(j) && a[j].pose == "flat")
                        a[j].z -= 8;
                }
            }
            else if (Shelf(p.surface))
            {
                int v = p.v;
                while (true)
                {
                    int j = Array.FindIndex(a, q => q.surface == p.surface && q.pose == "upright" && q.v == v - 8);
                    if (j < 0)
                        break;
                    a[j].v = v;
                    v -= 8;
                }
            }
            return a;
        }

        // Each prop or flat stack is a fixed divider. An insertion can move both halves of the row.
        public MovePlan OnShelf(int i, Surface s, int v, bool flat)
        {
            var a = Lift(i);
            if (!Shelf(s))
                return default;
            int pixelV = v, z = Height(s), lo = 17, hi = 111;
            var p = new Spot(s, 28, v, z, flat ? "flat" : "upright");
            if (!Book(i))
                return default;
            if (flat)
            {
                p.v = Math.Clamp(v, lo + 14, hi - 14);
                foreach (var q in a)
                {
                    if (q.surface == s && q.pose == "flat" && Math.Abs(q.v - v) <= 14)
                    {
                        p.u = q.u;
                        p.v = q.v;
                        p.z = Math.Max(p.z, q.z + 8);
                    }
                }
                if (p.z + 8 > z + 37 || !Free(a, i, p))
                    return default;
            }
            else
            {
                var row = new List<int>();
                for (int j = 0; j < a.Length; j++)
                {
                    var q = a[j];
                    if (q.surface != s)
                        continue;
                    if (q.pose == "upright")
                    {
                        row.Add(j);
                        continue;
                    }
                    int w = Size(j, q).y;
                    if (q.v <= v)
                        lo = Math.Max(lo, q.v + w);
                    else
                        hi = Math.Min(hi, q.v - w);
                }
                row.RemoveAll(j => a[j].v < lo || a[j].v > hi);
                row.Sort((l, r) => a[l].v.CompareTo(a[r].v));
                int index = row.FindAll(j => a[j].v < v).Count;
                if (hi - lo < 8 * (row.Count + 1))
                    return default;
                if (index > 0 && v - a[row[index - 1]].v <= 12)
                    v = a[row[index - 1]].v + 8;
                else if (index < row.Count && a[row[index]].v - v <= 12)
                    v = a[row[index]].v - 8;
                p.v = Math.Clamp(v, lo + 4 + 8 * index, hi - 4 - 8 * (row.Count - index));
                if (Math.Abs(p.v - pixelV) > 16)
                    return default;
                int edge = p.v;
                for (int k = index - 1; k >= 0; k--)
                {
                    edge = a[row[k]].v = Math.Min(edge - 8, a[row[k]].v);
                }
                edge = p.v;
                for (int k = index; k < row.Count; k++)
                {
                    edge = a[row[k]].v = Math.Max(edge + 8, a[row[k]].v);
                }
                if (!Free(a, i, p))
                    return default;
            }
            a[i] = p;
            return new MovePlan { next = a };
        }

        // Chọn bên chèn theo nửa gáy sách mà con trỏ đang trỏ vào.
        private MovePlan InsertBesideBook(int i, int j, Spot q, P delta)
        {
            int side = delta.x < 0 ? 1 : -1;
            int center = Items[i].surface == q.surface ? Lift(i)[j].v : q.v;
            return OnShelf(i, q.surface, center + side, false);
        }

        // Ưu tiên hướng xoay thủ công. Nếu chưa chọn, dùng tư thế của chồng sách gần nhất.
        private MovePlan PlaceBookOnShelf(int i, Surface s, int vShelf, bool? manual)
        {
            bool pile = Items.Where((q, j) => j != i && q.surface == s && q.pose == "flat" && Book(j))
                .Any(q => Math.Abs(q.v - vShelf) <= 14);
            return OnShelf(i, s, vShelf, manual ?? pile);
        }

        // Tính độ cao sau khi nhấc cuốn đang kéo khỏi chồng cũ.
        private MovePlan StackBook(int i, Spot q)
        {
            var a = Lift(i);
            int z = a.Where(r => r.surface == q.surface && r.u == q.u && r.v == q.v && r.pose == "flat").Max(r => r.z) + 8;
            if (q.surface == Surface.Under && z + 8 > 35 || q.surface == Surface.Cubby && z + 8 > 46)
                return default;
            q.z = z;
            return Put(i, q);
        }
    }
}
