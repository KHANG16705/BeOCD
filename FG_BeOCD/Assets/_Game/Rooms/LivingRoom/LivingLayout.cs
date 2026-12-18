// Dữ liệu phòng khách, tọa độ, ngăn kéo và cách ghi nhận thay đổi.
using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using BeOCD.Carry;
using BeOCD.DragDrop;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public enum Surface
    {
        Floor, TV, Cubby, Table, Under, End, Seat, Sill, Wall,
        Bottom, Second, Third, Top, Crown,
        LeftTop, LeftBottom, RightTop, RightBottom, Tray, Stand, Bag
    }

    public struct Spot
    {
        public Surface surface;
        public int u, v, z;
        public string pose;

        public Spot(Surface surface, int u, int v, int z, string pose = "default")
        {
            this.surface = surface;
            this.u = u;
            this.v = v;
            this.z = z;
            this.pose = pose;
        }

        public P Pixel => LivingLayout.Project(u, v, z);
        public string SpriteName(string id) => pose == "default" ? id : id + "_" + pose;
    }

    public struct MovePlan : IDropPlan
    {
        public Spot[] next;
        public bool Accepted => next != null;
        public int slot;
    }

    public sealed partial class LivingLayout
    {
        public readonly string[] ids, labels, suggestions;
        public Spot[] Items { get; private set; }
        public readonly int tray, stand;
        public int Open { get; private set; } = -1;
        public CarryBasket Bag { get; private set; } = new CarryBasket();
        public void SetBasket(CarryBasket shared) => Bag = shared ?? new CarryBasket();
        public int Index(string key) => Array.IndexOf(ids, key);
        public bool Book(int i) => ids[i].StartsWith("BK_", StringComparison.Ordinal);
        public static bool Shelf(Surface s) => s >= Surface.Bottom && s <= Surface.Top;
        public static bool Drawer(Surface s) => s >= Surface.LeftTop && s <= Surface.RightBottom;
        public static Surface DrawerAt(int d) => Surface.LeftTop + d;
        public static int DrawerV(int d) => d < 2 ? 268 : 128;
        public static int DrawerZ(int d) => d % 2 == 0 ? 31 : 12;
        public static P Handle(int d, bool open) => Project(open ? 89 : 50, DrawerV(d) + 25, DrawerZ(d) + 9);
        public static P Project(int u, int v, int z) => new P(704 + u - v, 268 + (u + v + 1) / 2 - z);

        static P Plane(P p, int z)
        {
            int x = p.x - 704, y = p.y - 268 + z;
            return new P(y + x / 2, y - x / 2);
        }

        public static int Height(Surface s) => s == Surface.Crown ? 180 : 14 + 41 * (s - Surface.Bottom);

        static string Suggest(string id, JToken a)
        {
            if (a == null)
                return "Sàn";
            if (a["drawer"] != null)
                return "Ngăn tủ TV";
            if ((string)a["pose"] == "up")
                return "Giỏ đựng ô";
            if (id is "Cup0" or "Cup1" or "Teapot")
                return "Khay trà";
            if (id is "Art0" or "Art1" or "Clock")
                return "Tường";
            int v = (int)a["base"][1], z = (int)a["base"][2];
            return z switch
            {
                0 => "Sàn",
                16 => "Hộc tủ TV",
                55 when v > 120 => "Kệ TV",
                45 => "Bàn trà",
                46 or 44 => "Sofa",
                57 => "Bàn cạnh sofa",
                80 => "Bệ cửa sổ",
                >= 180 => "Nóc kệ sách",
                _ => "Kệ sách"
            };
        }

        public LivingLayout(string json)
        {
            var data = JObject.Parse(json);
            ids = ((JObject)data["catalog"]).Properties().Select(p => p.Name).ToArray();
            labels = ids.Select(id => (string)data["labels"][id] ?? throw new FormatException("Missing name " + id)).ToArray();
            var arranged = data["states"]?["02_Arranged"];
            suggestions = ids.Select(id => Suggest(id, arranged?[id])).ToArray();
            tray = Index("Tray");
            stand = Index("Rattan");
            Items = new Spot[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                var a = data["states"]["01_Unpacked"][ids[i]];
                int u = (int)a["base"][0], v = (int)a["base"][1], z = (int)a["base"][2];
                Surface s = z switch
                {
                    0 => Surface.Floor,
                    55 when v > 120 => Surface.TV,
                    45 => Surface.Table,
                    46 or 44 => Surface.Seat,
                    57 => Surface.End,
                    80 => Surface.Sill,
                    >= 180 => Surface.Crown,
                    _ => Surface.Bottom + (z - 14) / 41
                };
                Items[i] = new Spot(s, u, v, z, (string)a["pose"]);
            }
        }

        public bool Visible(Spot p) => p.surface != Surface.Bag && (!Drawer(p.surface) || p.surface == DrawerAt(Open) && Open >= 0);

        public void Toggle(int d)
        {
            if (d < 0 || d > 3)
                return;
            Open = Open == d ? -1 : d;
        }

        public MovePlan Store(int i, int slot = -1)
        {
            if (Bag.Count == Bag.Capacity && Items[i].surface != Surface.Bag || Items.Any(q => Child(i, q.surface)))
                return default;
            return new MovePlan { next = Lift(i), slot = slot };
        }

        public void Commit(int i, MovePlan plan)
        {
            if (!plan.Accepted)
                return;
            if (plan.next[i].surface == Surface.Bag)
            {
                if (!Bag.TryStore(ids[i], plan.slot))
                    return;
            }
            else
                Bag.Remove(ids[i]);
            Items = plan.next;
        }

        static readonly (Surface s, int left, int back, int right, int front, int z, int ceiling)[] boards =
        {
            (Surface.Crown, 4, 11, 40, 117, 180, 300),
            (Surface.TV, 4, 124, 50, 322, 55, 200),
            (Surface.Cubby, 18, 181, 46, 265, 16, 46),
            (Surface.Sill, 0, 329, 16, 438, 80, 210),
            (Surface.Table, 100, 154, 164, 296, 45, 200),
            (Surface.Under, 106, 160, 158, 290, 16, 35),
            (Surface.End, 210, 380, 267, 437, 57, 200),
            (Surface.Seat, 201, 131, 257, 319, 46, 160)
        };
    }
}
