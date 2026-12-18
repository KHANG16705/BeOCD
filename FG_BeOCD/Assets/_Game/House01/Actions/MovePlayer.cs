// Chọn điểm đến, đi theo đường trong sảnh và chuyển tầng.
using UnityEngine;
using UnityEngine.InputSystem;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        V Goal(int id) => id == StairTarget ? Map.stairs[Floor] : spawn[id];

        void Go(int id)
        {
            if (id < 0 || id != StairTarget && id / 2 != Floor)
                return;
            route = Map.Path(Floor, Position, Goal(id), true);
            queued = route.Count > 0 ? id : -1;
        }

        void PickHall()
        {
            for (int i = Floor * 2; i < Floor * 2 + 2; i++)
            {
                if (Hit(roomID[i] + "Closed", mouse))
                {
                    Go(i);
                    return;
                }
            }
            V at = Map.Axes(mouse);
            if (Floor == 0 ? Hit("StairRail", mouse) || Hit("StairFlight", mouse) :
                Hit("Balustrade", mouse) || new Rect(214, 7, 224, 127).Contains(at))
            {
                Go(StairTarget);
                return;
            }
            if (!Map.floor.Contains(at))
                return;
            queued = -1;
            route = Map.Path(Floor, Position, at, false);
        }

        void Walk(float dt)
        {
            walking = false;
            if (escape)
            {
                Command("menu");
                return;
            }
            if (clicked)
                PickHall();
            if (interact)
            {
                float distance = 95;
                int best = -1;
                for (int i = Floor * 2; i <= StairTarget; i++)
                {
                    if (i != StairTarget && i / 2 != Floor)
                        continue;
                    float d = V.Distance(Position, Goal(i));
                    if (d < distance && Map.Free(Floor, Position, Goal(i)))
                    {
                        distance = d;
                        best = i;
                    }
                }
                Go(best);
            }
            var kb = Keyboard.current;
            int Axis(Key a, Key b) => kb != null && (kb[a].isPressed || kb[b].isPressed) ? 1 : 0;
            V delta = new V(Axis(Key.D, Key.RightArrow) - Axis(Key.A, Key.LeftArrow),
                Axis(Key.S, Key.DownArrow) - Axis(Key.W, Key.UpArrow));
            V before = Position;
            if (delta != V.zero)
            {
                route.Clear();
                queued = -1;
                Position = Map.Move(Floor, before, delta.normalized * 150 * dt);
            }
            else if (route.Count != 0)
            {
                V target = route[0];
                Position = V.MoveTowards(before, target, 150 * dt);
                if (Position == target)
                {
                    Position = target;
                    route.RemoveAt(0);
                }
                if (route.Count == 0 && queued >= 0)
                {
                    if (queued == StairTarget)
                    {
                        queued = -1;
                        Set(Phase.Stairs);
                    }
                    else
                    {
                        direction = queued % 2 == 0 ? 3 : 2;
                        Set(Phase.Door);
                    }
                    return;
                }
            }
            V moved = Position - before;
            walking = moved != V.zero;
            if (walking)
                direction = Mathf.Abs(moved.x) > Mathf.Abs(moved.y) ? (moved.x > 0 ? 0 : 3) : (moved.y > 0 ? 1 : 2);
        }
    }
}
