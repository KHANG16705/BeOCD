// Tìm đường trong sảnh và kiểm tra vật cản theo tọa độ sàn.
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    // Floor coordinates u,v use 64 units per tile. Only the contact diamond blocks movement.
    public sealed class HallMap
    {
        public readonly struct Obstacle
        {
            public readonly string name;
            public readonly Rect body, blocked;

            public Obstacle(JToken a, V radius)
            {
                name = (string)a[0];
                body = Rect.MinMaxRect((int)a[1], (int)a[2], (int)a[3], (int)a[4]);
                blocked = new Rect(body.min - radius, body.size + 2 * radius);
            }

            public bool InFront(V p) => (p.x <= body.xMin || p.y <= body.yMin) && p.x < body.xMax && p.y < body.yMax;
        }

        public readonly List<Obstacle>[] props = { new(), new() };
        readonly Dictionary<V, List<V>>[] nodes = { new(), new() };
        public readonly V[] stairs = new V[2];
        public readonly Rect floor;
        readonly Rect bounds;
        readonly V origin;
        public static V Pair(JToken a) => new V((int)a[0], (int)a[1]);

        public HallMap(JObject hall, JObject cast)
        {
            var nav = hall["navigation"];
            origin = Pair(hall["origin"]);
            var half = Pair(cast["footprint"]) / 2;
            int pitch = (int)nav["step"], wall = (int)nav["wall"];
            floor = new Rect(0, 0, (int)hall["width"], (int)hall["depth"]);
            bounds = Rect.MinMaxRect(wall + half.x, wall + half.y, floor.width - half.x, floor.height - half.y);
            for (int f = 0; f < 2; f++)
            {
                stairs[f] = Pair(nav["stairs"][f]);
                foreach (var a in nav["obstacles"][f])
                {
                    props[f].Add(new Obstacle(a, half));
                }
                var grid = nodes[f];
                for (int u = 0; u <= floor.width; u += pitch)
                {
                    for (int v = 0; v <= floor.height; v += pitch)
                    {
                        var p = new V(u, v);
                        if (Free(f, p, p))
                            grid.Add(p, new List<V>(4));
                    }
                }
                var axes = new[] { V.right, V.up, V.down, V.left };
                foreach (var pair in grid)
                {
                    foreach (var axis in axes)
                    {
                        var next = pair.Key + axis * pitch;
                        if (grid.ContainsKey(next) && Free(f, pair.Key, next))
                            pair.Value.Add(next);
                    }
                }
            }
        }

        public IEnumerable<V> Nodes(int f) => nodes[f].Keys;
        public V ScreenPoint(V p, float height = 0) => origin + new V(p.x - p.y, (p.x + p.y) * .5f - height);

        public V Axes(V p)
        {
            V d = p - origin;
            return new V(d.y + d.x * .5f, d.y - d.x * .5f);
        }

        bool Inside(V p) => p.x >= bounds.xMin && p.x <= bounds.xMax && p.y >= bounds.yMin && p.y <= bounds.yMax;

        // Swept segment against expanded bases, including long frames. Tangency is allowed.
        public bool Free(int f, V from, V to)
        {
            if (!Inside(from) || !Inside(to))
                return false;
            foreach (var obj in props[f])
            {
                var rect = obj.blocked;
                float first = 0, last = 1;
                for (int k = 0; k < 2; k++)
                {
                    float delta = to[k] - from[k], low = rect.min[k], high = rect.max[k];
                    if (delta == 0)
                    {
                        if (from[k] <= low || from[k] >= high)
                        {
                            last = 0;
                            break;
                        }
                        continue;
                    }
                    float a = (low - from[k]) / delta, b = (high - from[k]) / delta;
                    first = Mathf.Max(first, Mathf.Min(a, b));
                    last = Mathf.Min(last, Mathf.Max(a, b));
                }
                if (first < last)
                    return false;
            }
            return true;
        }

        public V Move(int f, V p, V delta)
        {
            for (int k = 0; k < 2; k++)
            {
                if (delta[k] == 0)
                    continue;
                float next = Mathf.Clamp(p[k] + delta[k], bounds.min[k], bounds.max[k]);
                foreach (var obj in props[f])
                {
                    var r = obj.blocked;
                    if (p[1 - k] <= r.min[1 - k] || p[1 - k] >= r.max[1 - k])
                        continue;
                    if (p[k] <= r.min[k])
                        next = Mathf.Min(next, r.min[k]);
                    if (p[k] >= r.max[k])
                        next = Mathf.Max(next, r.max[k]);
                }
                p[k] = next;
            }
            return p;
        }

        // Rejoin the grid only via a visible segment. Never teleport through a corner to join a route.
        public List<V> Path(int f, V from, V target, bool exact)
        {
            var route = new List<V>();
            if (!Free(f, from, from) || exact && !Free(f, target, target))
                return route;
            if (Free(f, from, target))
            {
                route.Add(target);
                return route;
            }
            var grid = nodes[f];
            V start = default;
            float best = float.MaxValue;
            foreach (var v in grid.Keys)
            {
                float d = (from - v).sqrMagnitude;
                if (d < best && Free(f, from, v))
                {
                    start = v;
                    best = d;
                }
            }
            if (best == float.MaxValue)
                return route;
            var parent = new Dictionary<V, V> { { start, start } };
            var queue = new Queue<V>();
            queue.Enqueue(start);
            V end = start;
            best = float.MaxValue;
            while (queue.Count > 0)
            {
                V p = queue.Dequeue();
                float d = (target - p).sqrMagnitude;
                if (d < best)
                {
                    end = p;
                    best = d;
                }
                if (d == 0)
                    break;
                foreach (V next in grid[p])
                {
                    if (parent.TryAdd(next, p))
                        queue.Enqueue(next);
                }
            }
            if (best > 0 && Free(f, end, target))
                route.Add(target);
            else if (best > 0 && exact)
                return route;
            for (V p = end; p != start; p = parent[p])
            {
                route.Add(p);
            }
            route.Add(start);
            route.Reverse();
            return route;
        }
    }
}
