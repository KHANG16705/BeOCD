// Vẽ sảnh, đồ che nhân vật và cầu thang.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        bool Covers(string name, V p)
        {
            for (int i = -9; i <= 9; i += 9)
            {
                if (Hit(name, p + new V(i, -actorHeight + 19)) || Hit(name, p + new V(i, -50)))
                    return true;
            }
            return false;
        }

        void Walls(int floor, string door = null, float dy = 0, float alpha = 1, float dx = 0)
        {
            Stamp(floor == 0 ? "Ground" : "Upper", dy, alpha, dx);
            if (floor == 0)
                Stamp(door == "Entry" ? "EntryOpen" : "EntryClosed", dy, alpha, dx);
            for (int i = 2 * floor; i < 2 * floor + 2; i++)
            {
                Stamp(roomID[i] + (door == roomID[i] ? "Open" : "Closed"), dy, alpha, dx);
            }
        }

        void Back(int f, float dy = 0, float alpha = 1, float dx = 0, string door = null)
        {
            Walls(f, door, dy, alpha, dx);
            foreach (var prop in Map.props[f])
            {
                if (prop.name != "Balustrade")
                    Stamp(prop.name, dy, alpha, dx);
            }
        }

        void DrawHall()
        {
            Walls(Floor, State == Phase.Door ? roomID[queued] : null);
            V p = Map.ScreenPoint(Position);
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1)
                    Person(p, direction, walking);
                foreach (var prop in Map.props[Floor])
                {
                    if (prop.InFront(Position) != (pass == 1))
                        continue;
                    float a = pass == 1 && Covers(prop.name, p) ? .30f : 1;
                    Stamp(prop.name, 0, a);
                    if (prop.name == "StairFlight")
                        Stamp("StairRail", 0, a);
                }
            }
        }

        void DrawStairs()
        {
            var stairs = plan["stairs"];
            float t = Mathf.Clamp01(timer / 1.85f);
            if (Floor == 1)
                t = 1 - t;
            float climb = Mathf.Clamp01((t - .08f) / .82f);
            float lead = Mathf.Clamp01(1 - t / .08f), end = Mathf.Clamp01((t - .90f) / .1f);
            float s = climb * (int)stairs["treads"], n = Mathf.Floor(s);
            float z = (int)stairs["rise"] * (n + Mathf.Clamp01((s - n - .6f) / .4f));
            V at = HallMap.Pair(stairs["foot"]) + new V(-s * (int)stairs["run"] + 26 * lead - 38 * end, 20 * lead + 4 * end);
            float rise = (int)plan["rise"], dy = rise * Mathf.Clamp01((climb - .42f) / .52f);
            float fade = Mathf.Clamp01((climb - .78f) / .22f);
            if (fade < 1)
                Back(0, dy);
            if (fade > 0)
                Back(1, dy - rise, fade);
            Person(Map.ScreenPoint(at, z - dy), Floor == 1 ? 0 : 3, true);
            if (fade < 1)
                Stamp("StairRail", dy, 1 - fade);
            if (fade > 0)
                Stamp("Balustrade", dy - rise, fade);
        }
    }
}
