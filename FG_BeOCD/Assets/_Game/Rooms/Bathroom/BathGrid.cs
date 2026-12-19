// Lưới dùng cho phòng tắm. Resolve tìm vị trí, Commit ghi nhận kết quả.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.BathV3
{
    // Pixel units at 1x. Each 4-unit world step projects to (+/-4,+2) pixels.
    public sealed partial class BathGrid
    {
        public const int Count = 65, Step = 4;

        public enum Zone
        {
            Floor, Washer, Basin, Top, Lower, Tank, Rail, Side, Water, Rim, Tray, Seat, Hook, Extra, Wall, Paper, Reserve
        }

        public enum Result
        {
            Ready, Edge, Blocked, Wrong
        }

        public static readonly string[] Labels = {
            "Sàn", "Máy giặt", "Lavabo", "Kệ trên", "Kệ dưới", "Két nước",
            "Thanh treo", "Thanh bên tủ", "Mặt nước", "Hai mép bồn", "Khay gỗ", "Ghế đẩu", "Móc áo", "Kệ khăn", "Móc gạt nước", "Ngăn giấy", "Tủ giấy" };

        public struct Spot
        {
            public Zone zone;
            public int u, v, z;

            public Spot(Zone zone, int u, int v, int z)
            {
                this.zone = zone;
                this.u = u;
                this.v = v;
                this.z = z;
            }

            public P Pixel => Project(u, v, z);
        }

        public readonly struct Area
        {
            public readonly RectInt bounds;
            public readonly int z;
            public P Center => P.RoundToInt(bounds.center);

            public Area(int left, int near, int right, int far, int height)
            {
                bounds = new RectInt(left, near, right - left, far - near);
                z = height;
            }

            public bool Contains(RectInt r) => r.xMin >= bounds.xMin && r.xMax <= bounds.xMax &&
                r.yMin >= bounds.yMin && r.yMax <= bounds.yMax;
        }

        // Keep room coordinates independent from crop margins and the pivot on a hanging towel.
        public static P Project(int u, int v, int z) => new P(672 + u - v, 318 + (u + v) / 2 - z);

        public static P Axes(P p, int z)
        {
            int x = p.x - 672, y = p.y - 318 + z;
            return new P(Snap(y + x * .5f), Snap(y - x * .5f));
        }

        public static int Snap(float x) => Mathf.RoundToInt(x / Step) * Step;

        readonly struct Shape
        {
            public readonly int a, b, h, mask;
            public readonly Zone start;
            public readonly int u, v;

            public Shape(int a, int b, int h, Zone zone, int u, int v, int mask = 0)
            {
                this.a = a;
                this.b = b;
                this.h = h;
                this.u = u;
                this.v = v;
                start = zone;
                this.mask = mask | 1;
            }
        }

        readonly Shape[] Model = new Shape[Count];
        public bool paperOpen;
        public const int PaperRoll = 12, PaperPack = 14, RollWidth = 12;
        public static bool PaperShelf(Zone z) => z == Zone.Paper || z == Zone.Reserve;
        public static bool Unfolded(int i, Spot p) => i == PaperPack && PaperShelf(p.zone);
        // Mép sau trái của nóc tủ, sát tường. Hai kệ và cánh cửa cùng dùng phép chiếu này.
        public static P CabinetAnchor => Project(204, 0, 210);
        public const int InRoom = -2, Carton = -1, TrayRow = 0;
        // A single location record per physical object even when two sprites share its ID.
        public readonly int[] row = new int[Count], slot = new int[Count];
        public readonly int[] widths = new int[Count], heights = new int[Count];
        public readonly bool[] personal = new bool[Count];
        public const int Mat = 28, Stool = 27, Board = 1;
        public readonly Spot[] spots = new Spot[Count];
        public bool Allowed(int i, Zone zone) => (Model[i].mask & (1 << (int)zone)) != 0;
        public Zone HomeZone(int i) => Model[i].start;
        public static int Parent(Zone zone) => zone == Zone.Tray ? Board : zone == Zone.Seat ? Stool : -1;
        public P Offset(int i, Zone zone) => zone == Zone.Floor && Hangs(Model[i].start)
            ? new P(0, Model[i].h - 3) : P.zero;
        public P Pivot(int i, Spot p) => p.Pixel - Offset(i, p.zone);

        public RectInt Foot(int i, Spot p)
        {
            if (Unfolded(i, p))
                return new RectInt(p.u - 3 * RollWidth / 2, p.v - RollWidth / 2, 3 * RollWidth, RollWidth);
            var s = Model[i];
            return new RectInt(p.u - s.a, p.v - s.b, s.a * 2, s.b * 2);
        }

        static bool Hangs(Zone zone) => zone == Zone.Rail || zone == Zone.Side || zone == Zone.Hook || zone == Zone.Wall;

        public BathGrid(Newtonsoft.Json.Linq.JToken layout, Sprite[] close)
        {
            for (int i = 0; i < Count; i++)
            {
                if (close[i])
                {
                    widths[i] = close[i].texture.width - 4;
                    heights[i] = close[i].texture.height - 4;
                    personal[i] = close[i].name.StartsWith("BT_", StringComparison.Ordinal);
                }
                // Native isometric geometry is independent of the cabinet artwork.
                var f = layout["models"][i];
                int mask = 0;
                foreach (var key in ((string)f[6]).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mask |= 1 << (int)Enum.Parse<Zone>(key);
                }
                Model[i] = new Shape((int)f[0], (int)f[1], (int)f[2], Enum.Parse<Zone>((string)f[3]), (int)f[4], (int)f[5], mask);
            }
            Reset();
        }

        public void Reset()
        {
            paperOpen = false;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Count; i++)
                {
                    var s = Model[i];
                    if ((Parent(s.start) >= 0) != (pass == 1))
                        continue;
                    row[i] = i < 40 ? InRoom : Carton;
                    spots[i] = new Spot(s.start, s.u, s.v, Surface(s.start).z);
                }
            }
        }

        // Prefer the visible support at the intended base. Never jump over a blocker
        // into a nearby slot: only guide a few pixels onto thin rails and narrow rims.
        public Result Resolve(int i, P raw, out Spot target)
        {
            float best = float.MaxValue;
            target = default;
            for (int k = Labels.Length - 1; k >= 0; k--)
            {
                var zone = (Zone)k;
                if (!Allowed(i, zone) || (zone == Zone.Reserve && !paperOpen))
                    continue;
                Area s = Surface(zone);
                P anchor = raw + Offset(i, zone);
                P uv = Axes(anchor, s.z);
                int u = uv.x, v = uv.y;
                if (PaperShelf(zone))
                {
                    // Đo theo đường xiên của mặt kệ để hai đầu hàng đều nhận đúng tầng.
                    int center = s.Center.x;
                    v = s.Center.y;
                    P delta = anchor - Project(center, v, s.z);
                    int height = delta.y - delta.x / 2;
                    if (Mathf.Abs(delta.x) > s.bounds.width / 2 + Step || height < -18 || height > 10)
                        continue;
                    u = i == PaperPack ? center : center + (delta.x < 0 ? -8 : 8);
                }
                else if (zone != Zone.Floor)
                {
                    var r = s.bounds;
                    var model = Model[i];
                    int minU = Mathf.CeilToInt((r.xMin + model.a) / 4f) * 4, maxU = Mathf.FloorToInt((r.xMax - model.a) / 4f) * 4;
                    int minV = Mathf.CeilToInt((r.yMin + model.b) / 4f) * 4, maxV = Mathf.FloorToInt((r.yMax - model.b) / 4f) * 4;
                    if (minU > maxU || minV > maxV)
                        continue;
                    u = Mathf.Clamp(u, minU, maxU);
                    v = Mathf.Clamp(v, minV, maxV);
                }
                var candidate = new Spot(zone, u, v, s.z);
                float dist = (anchor - candidate.Pixel).sqrMagnitude;
                bool guide = zone == Zone.Rim || Hangs(zone);
                if (zone != Zone.Floor && !PaperShelf(zone) && dist > (guide ? 18 * 18 : 8 * 8))
                    continue;
                // At a shared pixel, the higher support (e.g. seat) wins over floor.
                float score = zone == Zone.Floor ? 10000 : dist - s.z * .01f;
                if (score >= best)
                    continue;
                target = candidate;
                best = score;
            }
            return Check(i, target);
        }

        public void Commit(int i, Spot target)
        {
            if (Check(i, target) != Result.Ready)
                throw new InvalidOperationException("Invalid bathroom placement");
            for (int j = 0; j < Count; j++)
            {
                if (row[j] == InRoom && Parent(spots[j].zone) == i)
                    spots[j] = Follow(j, i, target);
            }
            spots[i] = target;
            row[i] = InRoom;
        }
    }
}
