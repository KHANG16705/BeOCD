// Tìm vị trí đặt gần con trỏ trong tủ và ngăn kéo.
using System.Collections.Generic;
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        readonly List<int> columns = new List<int>();
        readonly List<int> rows = new List<int>();

        // Giữ các tâm lưới cũ trước, bổ sung các điểm sát vách và sát đồ bên cạnh.
        void ShelfAxis(List<int> points, int i, Surface s, bool horizontal)
        {
            points.Clear();
            if (!horizontal && s == Surface.PantryB)
            {
                points.Add(RearLedge);
                points.Add(FrontLedge);
                return;
            }
            var a = Grid.areas[(int)s];
            int half = (horizontal ? Grid.size[i].x : Grid.size[i].y) / 2;
            int min = (horizontal ? a.l : a.t) + half, max = (horizontal ? a.r : a.b) - half;
            for (int x = (min + 3) / 4 * 4; x <= max; x += 4)
                points.Add(x);
            if (!FreeShelf(s)) return;
            void Add(int x)
            {
                if (x >= min && x <= max && !points.Contains(x)) points.Add(x);
            }
            Add(min);
            Add(max);
            for (int j = 0; j < Count; j++)
            {
                if (j == i || Grid.current[j].s != s) continue;
                var body = Grid.Body(j, Grid.current[j]);
                Add((horizontal ? body.l : body.t) - half);
                Add((horizontal ? body.r : body.b) + half);
            }
            // Nhấc rồi đặt lại sau khi món bên cạnh đã được di chuyển.
            if (Grid.current[i].s == s) Add(horizontal ? Grid.current[i].u : Grid.current[i].v);
        }

        void BuildPlaces(int i, Surface s)
        {
            cachedItem = i;
            cachedZone = s;
            places.Clear();
            rejected = "Không vừa ngăn";
            if (!Allowed(i, s))
            {
                rejected = Tray(s) ? "Sai ngăn dụng cụ" : "Sai tầng tủ";
                return;
            }
            var a = Grid.areas[(int)s];
            if (Grid.size[i].z > a.roof - a.z)
            {
                rejected = "Món này cao hơn ngăn";
                return;
            }
            ShelfAxis(columns, i, s, true);
            ShelfAxis(rows, i, s, false);
            foreach (int u in columns)
            {
                foreach (int v in rows)
                {
                    var q = Grid.Place(i, s, u, v);
                    var error = Grid.Error(i, q);
                    if (error != null)
                    {
                        rejected = error;
                        continue;
                    }
                    places.Add((q, DetailRect(i, q).center));
                }
            }
            // Two tools share these bins. On entry leave room for the partner.
            // Inside the bin all legal 4-unit positions remain available.
            if (places.Count > 1 && Grid.current[i].s != s && (s == Surface.Tray5 || s == Surface.Tray6 || s == Surface.Tray7 || s == Surface.Tray10))
            {
                int left = columns[0], right = columns[columns.Count - 1];
                bool bothEdges = places[0].spot.u == left && places[places.Count - 1].spot.u == right;
                if (bothEdges)
                for (int k = places.Count - 1; k >= 0; k--)
                {
                    int u = places[k].spot.u;
                    if (u != left && u != right)
                        places.RemoveAt(k);
                }
            }
        }

        Plan StorageTarget(int i, P p)
        {
            foreach (var s in Zones[View])
            {
                if (!Zone(s).Contains(p))
                    continue;
                if (cachedItem != i || cachedZone != s)
                    BuildPlaces(i, s);
                if (places.Count == 0)
                    return new Plan { open = -1, error = rejected };
                Vector2 aim = p;
                if (moving && Grid.current[i].s == s)
                    aim += grip.center - (Vector2)press;
                float best = float.PositiveInfinity;
                Spot target = default;
                foreach (var pair in places)
                {
                    float score = (pair.center - aim).sqrMagnitude;
                    if (score < best)
                    {
                        target = pair.spot;
                        best = score;
                    }
                }
                // One canvas pixel of hysteresis on the previous valid cell.
                if (moving && plan.error == null && plan.p.s == s)
                {
                    Vector2 prev = DetailRect(i, plan.p).center;
                    if ((prev - aim).sqrMagnitude <= best + 2 * Vector2.Distance(prev, DetailRect(i, target).center))
                        target = plan.p;
                }
                return new Plan { p = target };
            }
            return new Plan { open = -1, error = "Thả vào trong ngăn" };
        }
    }
}
