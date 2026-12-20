// Vẽ người dọn dẹp và gia đình theo diễn biến câu chuyện.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Person(V foot, int facing, bool walk = false, float scale = 1)
        {
            int col = walk ? (int)(Time.unscaledTime * 10) % 4 : Time.unscaledTime % 3.8f > 3.68f ? 3 : (int)(Time.unscaledTime * 2) % 3;
            int row = (walk ? 4 : 0) + facing;
            V p = Round(foot);
            ui.Tile(new Rect(p - new V(20, 11) * scale, new V(40, 18) * scale), shadow, Full, Color.white);
            var uv = new Rect(col / 4f, 1 - (row + 1) / 12f, 1 / 4f, 1 / 12f);
            ui.Tile(new Rect(Round(p - feet * scale), frame * scale), textures[Player], uv, Color.white);
        }

        void Actor(string key, float u, float v, float alpha = 1)
        {
            var tex = textures[key];
            V p = Round(Map.ScreenPoint(new V(u, v)));
            int width = key == "Hug" ? 68 : 40;
            ui.Tile(new Rect(p.x - width / 2, p.y - 11, width, 18), shadow, Full, Tint(alpha));
            Pic(key, new Rect(p.x - tex.width / 2, p.y - feet.y, tex.width, tex.height), alpha);
        }

        void Family()
        {
            bool intro = State == Phase.Intro, exit = State == Phase.Exit;
            Back(0, door: intro || exit || line == 1 ? "Entry" : null);
            Stamp("StairRail");
            if (intro)
            {
                Person(Map.ScreenPoint(new V(62, 249)), 0);
                Actor("Lan", 155, 211);
                return;
            }
            if (line < 3 || missing >= 0)
            {
                float arrive = line == 0 ? Mathf.Clamp01(timer / .6f) : 1;
                Actor("Lan", 135 + 31 * arrive, 112 + 91 * arrive);
                if (line >= 1)
                {
                    float enter = line == 1 ? Mathf.Clamp01(timer / .58f) : 1;
                    Actor("Minh", 15 + 72 * enter, 251, Mathf.Min(1, enter * 3));
                    if (!exit && (string)Closing[line][3] == "angry")
                    {
                        V head = Map.ScreenPoint(new V(87, 251));
                        Anger(head.x - 13, head.y - 148);
                    }
                }
            }
            else
            {
                Actor("Hug", 171, 210);
                V p = Map.ScreenPoint(new V(171, 210));
                Pic("Heart", new Rect(p.x - 13, p.y - 136 + Mathf.Round(Mathf.Sin(Time.unscaledTime * 4) * 3), 28, 26));
            }
            float t = exit ? Mathf.Clamp01(timer / .94f) : 0;
            if (t < 1)
                Person(Map.ScreenPoint(new V(238 - 225 * t, 164 + 87 * t + 78 * Mathf.Sin(t * Mathf.PI))), t > .27f ? 3 : 1, exit);
            if (exit && timer > .87f)
            {
                float e = Mathf.Clamp01((timer - .87f) / .6f);
                Shade(.16f, .153f, .192f, e);
                float s = 48 + 240 * e;
                Pic(Player + "_neutral", new Rect(300 + 340 * e - s / 2, 373 - 64 * e - s * .53f, s, s * 17 / 16), e);
            }
        }
    }
}
