// Kiểm tra bề mặt, mép và va chạm khi di chuyển đồ trong phòng tắm.
using UnityEngine;

namespace BeOCD.BathV3
{
    public sealed partial class BathGrid
    {
        public Area Surface(Zone zone)
        {
            switch (zone)
            {
                case Zone.Hook:
                    return new Area(0, 138, 8, 174, 170);
                case Zone.Wall:
                    return new Area(24, 0, 56, 8, 119);
                case Zone.Extra:
                    return new Area(0, 72, 18, 136, 135);
                case Zone.Reserve:
                case Zone.Paper:
                    return new Area(204, 8, 244, 24, zone == Zone.Reserve ? 174 : 144);
                case Zone.Washer:
                    return new Area(5, 66, 59, 128, 89);
                case Zone.Basin:
                    return new Area(68, 8, 170, 50, 80);
                case Zone.Top:
                    return new Area(0, 74, 21, 149, 171);
                case Zone.Lower:
                    return new Area(0, 10, 21, 72, 112);
                case Zone.Tank:
                    return new Area(208, 10, 241, 31, 64);
                case Zone.Rail:
                    return new Area(5, 267, 11, 307, 120);
                case Zone.Side:
                    return new Area(173, 15, 179, 41, 64);
                case Zone.Water:
                    return new Area(52, 232, 216, 272, 32);
                case Zone.Rim:
                    return new Area(65, 222, 211, 298, 46);
                case Zone.Tray:
                    var b = spots[Board];
                    return new Area(b.u - 10, b.v - 36, b.u + 10, b.v + 36, b.z + 5);
                case Zone.Seat:
                    var s = spots[Stool];
                    return new Area(s.u - 13, s.v - 13, s.u + 13, s.v + 13, s.z + 24);
                default:
                    return new Area(0, 0, 256, 320, 0);
            }
        }

        static bool Obstacle(RectInt r, int u, int v, int width, int depth) =>
            r.Overlaps(new RectInt(u, v, width, depth));

        public bool Fits(int i, Spot p)
        {
            var surface = Surface(p.zone);
            var r = Foot(i, p);
            if (!Allowed(i, p.zone) || p.z != surface.z || p.u % Step != 0 || p.v % Step != 0 || !surface.Contains(r))
                return false;
            switch (p.zone)
            {
                case Zone.Paper:
                case Zone.Reserve:
                    int distance = Mathf.Abs(p.u - surface.Center.x);
                    return p.v == surface.Center.y && distance == (i == PaperPack ? 0 : 8);
                case Zone.Floor:
                    return !Obstacle(r, 0, 64, 61, 66) && !Obstacle(r, 65, 0, 106, 54)
                        && !Obstacle(r, 202, 0, 39, 74) && !Obstacle(r, 36, 211, 212, 97);
                case Zone.Washer:
                    // The lower floating shelf projects over the back corner of the washer.
                    return (p.z + Model[i].h <= 106 || !Obstacle(r, 0, 10, 21, 62)) &&
                           (p.z + Model[i].h <= 130 || !Obstacle(r, 0, 72, 18, 64));
                case Zone.Basin:
                    return !Obstacle(r, 110, 12, 37, 31) && !Obstacle(r, 111, 6, 14, 10);
                case Zone.Water:
                    // Scan lines through the rounded waterline in Tub_Front at z=32,
                    // inset by the duck's 8-unit contact patch on both axes.
                    switch (p.v)
                    {
                        case 240:
                            return p.u >= 188;
                        case 244:
                            return p.u >= 84;
                        case 248:
                            return p.u >= 68 && p.u <= 204;
                        case 252:
                            return p.u <= 200;
                        case 256:
                            return p.u <= 192;
                        case 260:
                            return p.u <= 184;
                        case 264:
                            return p.u >= 64 && p.u <= 96;
                        default:
                            return false;
                    }
                default:
                    return true;
            }
        }

        public bool Collides(int i, Spot p, int j, Spot q)
        {
            if (i == j || i == Mat || j == Mat)
                return false; // A textile floor covering.
            int lowP = p.z - (Hangs(p.zone) ? Model[i].h : 0);
            int lowQ = q.z - (Hangs(q.zone) ? Model[j].h : 0);
            int heightP = Model[Unfolded(i, p) ? PaperRoll : i].h;
            int heightQ = Model[Unfolded(j, q) ? PaperRoll : j].h;
            return lowP < lowQ + heightQ && lowQ < lowP + heightP && Foot(i, p).Overlaps(Foot(j, q));
        }

        // Preview is transactional. Test the moving support and every passenger together.
        public Spot Follow(int i, int moving, Spot target)
        {
            if (i == moving)
                return target;
            var p = spots[i];
            if (Parent(p.zone) == moving)
            {
                var from = spots[moving];
                p.u += target.u - from.u;
                p.v += target.v - from.v;
                p.z += target.z - from.z;
            }
            return p;
        }

        public Result Check(int moving, Spot target)
        {
            if (target.zone == Zone.Reserve && !paperOpen)
                return Result.Blocked;
            if (!Allowed(moving, target.zone))
                return Result.Wrong;
            if (!Fits(moving, target))
                return Result.Edge;
            for (int i = 0; i < Count; i++)
            {
                if (i != moving && (row[i] != InRoom || Parent(spots[i].zone) != moving))
                    continue;
                var p = Follow(i, moving, target);
                for (int j = 0; j < Count; j++)
                {
                    if (row[j] == InRoom && Collides(i, p, j, Follow(j, moving, target)))
                        return Result.Blocked;
                }
            }
            return Result.Ready;
        }
    }
}
