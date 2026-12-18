// Dữ liệu lưới bếp. Resolve tìm vị trí, Commit ghi nhận kết quả.
using System;
using Newtonsoft.Json.Linq;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.KitchenV3
{
    public enum Surface
    {
        Floor, Breakfast, Sink, Prep, Cook, Landing, Table, LeftSeat, RightSeat,
        DishesA, DishesB, CupsA, CupsB, PantryA, PantryB, Spices, SpicesTop,
        Tray1, Tray2, Tray3, Tray4, Tray5, Tray6, Tray7, Tray8, Tray9, Tray10, BoxA, BoxB, Basket
    }

    public readonly struct Spot
    {
        public readonly Surface s;
        public readonly int u, v, z, rail;

        public Spot(Surface s, int u, int v, int z, int rail = -1)
        {
            this.rail = rail;
            this.s = s;
            this.u = u;
            this.v = v;
            this.z = z;
        }

        public P Pixel => new P(608 + u - v, 302 + (u + v) / 2 - z);
        public override string ToString() => $"{s} {u},{v},{z} [{rail}]";
    }

    public sealed partial class KitchenGrid
    {
        public const int Count = 82;

        public readonly struct Area
        {
            public readonly int l, t, r, b, z, roof;

            public Area(int l, int t, int r, int b, int z = 0, int roof = 1000)
            {
                this.l = l;
                this.t = t;
                this.r = r;
                this.b = b;
                this.z = z;
                this.roof = roof;
            }

            public bool Intersects(Area a) => l < a.r && r > a.l && t < a.b && b > a.t && z < a.roof && roof > a.z;
            public bool Inside(Area a) => l >= a.l && r <= a.r && t >= a.t && b <= a.b && z >= a.z && roof <= a.roof;
        }

        public readonly Spot[] current = new Spot[Count], initial = new Spot[Count], example = new Spot[Count];
        public readonly string[] ids = new string[Count], labels = new string[Count];
        public readonly Vector3Int[] size = new Vector3Int[Count];
        public readonly Area[] areas = new Area[(int)Surface.Basket];
        public readonly string[] names =
        {
            "Sàn", "Quầy sáng", "Bồn rửa", "Sơ chế", "Bếp từ",
            "Quầy cạnh bếp", "Bàn ăn", "Ghế trái", "Ghế phải", "Bình và hũ",
            "Đĩa", "Ly và hũ thấp", "Bát và cốc", "Dầu và gia vị", "Cuộn bọc và hũ nhỏ",
            "Kệ gia vị", "Kệ trên", "Muỗng", "Nĩa", "Đũa",
            "Dao", "Phới", "Muỗng và vá", "Kẹp và vá thủng", "Găng lò",
            "Khăn", "Miếng lót", "Khay gỗ", "Khay gỗ"
        };
        public int Open { get; private set; }
        public int Blocker { get; private set; } = -1;
        public bool boxA = true, boxB = true;
        static readonly Area[] Fixed =
        {
            new Area(4, 0, 72, 68),
            new Area(76, 0, 384, 64),
            new Area(0, 100, 60, 228),
            new Area(160, 176, 280, 248),
            new Area(116, 192, 156, 232),
            new Area(284, 192, 324, 232)
        };
        static Spot Read(JToken p) => new Spot(Enum.Parse<Surface>((string)p["surface"]), (int)p["uv"][0], (int)p["uv"][1], (int)p["baseZ"], (int?)p["slot"] ?? -1);

        // Each rail belongs to a 4-unit grid anchor. Fine channels can share an anchor.
        // Actual contacts use the machined channel edges, never the projected sprite bounds.
        public sealed class Rail
        {
            public Surface surface;
            public string kind;
            public int u, v, w, d, z, x, y, step, depth;
            public Spot At(int level = 0) => new Spot(surface, (u + 2) / 4 * 4, (v + 2) / 4 * 4, z + 3 * level, id);
            public int id;
        }

        public readonly Rail[] rails;
        public readonly string[] fit = new string[Count];

        public KitchenGrid(JObject data)
        {
            rails = data["slots"].ToObject<Rail[]>();
            for (int n = 0; n < rails.Length; n++)
            {
                rails[n].id = n;
            }
            for (int k = 0; k < areas.Length; k++)
            {
                var a = data["surfaces"][((Surface)k).ToString()];
                areas[k] = new Area((int)a[0], (int)a[1], (int)a[2], (int)a[3], (int)a[4], a is JArray arr && arr.Count > 5 ? (int)a[5] : 1000);
            }
            for (int i = 0; i < Count; i++)
            {
                var m = data["items"][i];
                fit[i] = (string)m["fit"];
                ids[i] = (string)m["id"];
                labels[i] = (string)m["name"];
                var a = m["volume"];
                size[i] = new Vector3Int((int)a[0], (int)a[1], (int)a[2]);
                initial[i] = Read(m["before"]);
                example[i] = Read(m["after"]);
            }
            Reset();
        }

        // Áp dụng một lần khi tạo phòng. Nút Chơi lại dùng lại chính bố cục này.
        public void StartWithStoredItems(params string[] itemIds)
        {
            foreach (string id in itemIds)
            {
                int i = Array.IndexOf(ids, id);
                if (i < 0 || Owner(example[i].s) == 0)
                    throw new ArgumentException("Missing storage example for " + id);
                initial[i] = example[i];
            }
            Reset();
        }

        public void Reset()
        {
            Array.Copy(initial, current, Count);
            Open = 0;
            Blocker = -1;
            boxA = boxB = true;
        }

        static readonly Surface[] Boxes = { Surface.BoxA, Surface.BoxB };

        public void Commit(int i, Spot p)
        {
            if (Covered(i))
                throw new InvalidOperationException("Lift the top item first");
            if (p.s != Surface.Basket && Error(i, p) != null)
                throw new InvalidOperationException("Illegal placement " + p);
            current[i] = p;
            boxA = Array.Exists(current, x => x.s == Surface.BoxA);
            boxB = Array.Exists(current, x => x.s == Surface.BoxB);
        }

        public Spot Resolve(int i, P raw)
        {
            // Pick the frontmost real surface before checking for collisions. A blocked
            // tabletop must never silently send the item to the floor behind it.
            int best = int.MaxValue;
            Spot target = default;
            for (int n = 0; n < areas.Length; n++)
            {
                var s = (Surface)n;
                if (!Active(s) || Owner(s) != 0)
                    continue;
                var a = areas[n];
                var uv = Axes(raw, a.z);
                int u = uv.x, v = uv.y;
                if (n != 0)
                {
                    if (u < a.l || u > a.r || v < a.t || v > a.b)
                        continue;

                    int left = (a.l + size[i].x / 2 + 3) / 4 * 4, right = (a.r - size[i].x / 2) / 4 * 4;
                    int back = (a.t + size[i].y / 2 + 3) / 4 * 4, front = (a.b - size[i].y / 2) / 4 * 4;
                    if (left <= right && back <= front)
                    {
                        int x = Mathf.Clamp(u, left, right), y = Mathf.Clamp(v, back, front);
                        if (Math.Abs(x - u) <= 4 && Math.Abs(y - v) <= 4)
                        {
                            u = x;
                            v = y;
                        }
                    }
                }
                if (Stack(i) > 0)
                {
                    for (int j = 0; j < Count; j++)
                    {
                        var basis = current[j];
                        if (j == i || Stack(i) != Stack(j) || basis.s != s || size[i].x > size[j].x)
                            continue;
                        var above = new Spot(s, basis.u, basis.v, basis.z + size[j].z);
                        if ((raw - above.Pixel).sqrMagnitude <= 36)
                        {
                            u = basis.u;
                            v = basis.v;
                            break;
                        }
                    }
                }
                var p = Place(i, s, u, v);
                int distance = (p.Pixel - raw).sqrMagnitude;
                int score = n == 0 ? 100000 : distance * 4 - a.z;

                if (score < best)
                {
                    best = score;
                    target = p;
                }
            }
            return target;
        }
    }
}
