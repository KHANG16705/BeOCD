// Tìm vị trí đặt gần con trỏ trong tủ và ngăn kéo.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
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
            int halfU = Grid.size[i].x / 2, halfV = Grid.size[i].y / 2;
            int left = (a.l + halfU + 3) / 4 * 4, right = (a.r - halfU) / 4 * 4;
            for (int u = left; u <= right; u += 4)
            {
                for (int v = (a.t + halfV + 3) / 4 * 4; v <= a.b - halfV; v += 4)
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
            if (Grid.current[i].s != s && (s == Surface.Tray5 || s == Surface.Tray6 || s == Surface.Tray7 || s == Surface.Tray10))
            {
                bool bothEdges = places.Count > 1 && places[0].spot.u == left && places[places.Count - 1].spot.u == right;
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
