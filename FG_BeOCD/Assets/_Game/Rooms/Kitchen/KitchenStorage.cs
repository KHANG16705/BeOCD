// Quản lý góc xoay của bát đĩa, cốc và dụng cụ khi đưa vào giá.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        bool large;
        int turning = -1;
        float turnStart;
        public bool FittedView => View == 2 || View == 4;
        public int PreviewRail => Held >= 0 && moving && turning >= 0 ? turning : -1;
        int renderedFrame = -1;
        bool TurningDish => HasStoragePreview && turning >= 0 && Ceramic(Grid.fit[Held]);
        bool TurnFrameChanged => TurningDish && renderedFrame != PreviewFrame;
        public int PreviewFrame => turning < 0 ? 0 : Mathf.Clamp((int)((Time.unscaledTime - turnStart) * 7 / .165f), 0, 7);
        float Scale => large ? .75f : .5f;
        float Top => large ? 100 : 166;
        Rect FitArea => new Rect(0, Top - 42, 1280 * Scale, 720 * Scale + 42);
        Rect Enlarge => new Rect(373, Top - 39, 113, 36);
        Rect CloseFit => new Rect(508, Top - 39, 73, 36);
        Sprite Art(string name) => tiles[index["Fit_" + name]];
        static bool Ceramic(string t) => t == "cup" || t == "blue" || t == "green" || t == "large" || t == "small";

        bool Utensil(int i) => Owner(Grid.example[i].s) is 4 or 5;

        Sprite Normal(int i)
        {
            string t = Grid.fit[i];
            if (Ceramic(t))
                return Art(t + "Flat");
            if (Owner(Grid.example[i].s) == 4)
                return Art(t);
            return DetailArt(i);
        }

        Rect ToCanvas(float x, float y, float w, float h) => new Rect(Mathf.Round(x * Scale), Top + Mathf.Round(y * Scale),
            Mathf.Round(w * Scale), Mathf.Round(h * Scale));

        public P RailCenter(int n)
        {
            var r = Grid.rails[n];
            float x = r.x, y = r.y;
            if (r.kind == "large")
            {
                x += 22;
                y -= 105;
            }
            else if (r.kind == "small")
            {
                x += 16;
                y -= 76;
            }
            else if (r.surface == Surface.CupsB)
                y -= 50;
            else
                y += 175;
            return P.RoundToInt(new Vector2(x * Scale, Top + y * Scale));
        }

        const float PlateSlope = .21256f;
        static float RailAxis(Rail r, float y) => r.x + (r.surface == Surface.DishesB ? (r.y - y) * PlateSlope : 0);

        public int RailAt(P p)
        {
            float x = p.x / Scale, y = (p.y - Top) / Scale;
            foreach (var r in Grid.rails)
            {
                if (Owner(r.surface) != View)
                    continue;
                float dy = r.y - y, dx = x - RailAxis(r, y);
                if (r.surface == Surface.DishesB)
                {
                    if (dy < -4 || dy > (r.kind == "small" ? 158 : 217))
                        continue;
                }
                else if (r.surface == Surface.CupsB)
                {
                    if (dy < -4 || dy > 114)
                        continue;
                }
                else if (y < 115 || y > 532)
                    continue;
                if (dx >= -r.step * .5f && dx < r.step * .5f)
                    return r.id;
            }
            return -1;
        }

        Plan FitTarget(int i, P p)
        {
            int n = RailAt(p);
            if (n < 0)
                return new Plan { open = -1, error = "Chọn lòng rãnh" };
            if (moving && turning >= 0 && turning != n)
            {
                var prior = Grid.rails[turning];
                var next = Grid.rails[n];
                float axis = RailAxis(prior, (p.y - Top) / Scale) * Scale;
                if (next.surface == prior.surface && next.kind == prior.kind && next.y == prior.y &&
                    Mathf.Abs(p.x - axis) < prior.step * .5f * Scale + 2 &&
                    Grid.Error(i, Grid.Fit(i, n)) == null)
                    n = turning;
            }
            var q = Grid.Fit(i, n);
            var error = Grid.Error(i, q);
            return new Plan { p = q, error = error, open = error == null ? 0 : -1 };
        }

        void UpdateTurn()
        {
            int n = plan.open == 0 && plan.error == null && Fitted(plan.p.s) ? plan.p.rail : -1;
            // Crossing adjacent compatible slots should not restart a turn.
            if (n >= 0 && turning < 0)
                turnStart = Time.unscaledTime;
            turning = n;
        }
    }
}
