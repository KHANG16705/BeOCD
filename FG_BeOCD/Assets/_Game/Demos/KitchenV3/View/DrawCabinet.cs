// Vẽ cận cảnh từng tủ và những món đang cất bên trong.
using System;
using UnityEngine;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        // The close views are projections of the same physical spots, never extra copies.
        public Rect Zone(Surface s)
        {
            int owner = Owner(s), j = Array.IndexOf(Zones[owner], s);
            if (owner < 4)
                return new Rect(36, 182 + 184 * j, 526, 174);
            if (owner == 6)
                return j == 0 ? new Rect(36, 182, 225, 358) : new Rect(271, 182 + 184 * (j - 1), 291, 174);
            int step = owner == 4 ? 134 : 179;
            return new Rect(36 + j * step, 182, step - 10, 358);
        }

        public Rect DetailRect(int i, Spot p)
        {
            if (p.rail >= 0)
                return MountedRect(i, p);
            var a = Grid.areas[(int)p.s];
            var r = Zone(p.s);
            bool lane = Tray(p.s);
            float u = (float)(p.u - a.l) / (a.r - a.l), v = (float)(p.v - a.t) / (a.b - a.t);
            var tex = DetailArt(i).texture;
            float x = r.x + 7 + u * (r.width - 14), y;
            float scale;
            if (lane)
            {
                float sx = (r.width - 14) / (a.r - a.l), sy = (r.height - 34) / (a.b - a.t);
                scale = Mathf.Min((Grid.size[i].x * sx - 2) / tex.width, (Grid.size[i].y * sy - 2) / tex.height);
                y = r.y + 26 + v * (r.height - 34) - (p.z - a.z);
            }
            else
            {
                // Front view with a shallow shelf depth cue, anchored on the support plane.
                float height = (r.height - 48) / (a.roof - a.z);
                y = r.yMax - 35 + v * 30 - (p.z - a.z) * height;
                scale = Mathf.Min((Grid.size[i].x + 2) * (r.width - 14) / (a.r - a.l) / tex.width,
                    (Grid.size[i].z * height + 10) / tex.height);
                if (!close[i])
                    scale = Mathf.Min(3, scale);
                if (p.s == Surface.PantryB)
                {
                    // The rolls are seen from above. Two legal rows are at least 8 units apart.
                    float step = (r.height - 74) / 20f;
                    y = r.y + 68 + (p.v - 8) * step;
                    scale = Mathf.Min(scale, (step * 8 - 2) / tex.height);
                }
            }
            int w = Mathf.RoundToInt(tex.width * scale), h = Mathf.RoundToInt(tex.height * scale);
            if (p.s == Surface.DishesB)
            {
                w = Mathf.RoundToInt(Grid.size[i].x * 5.5f);
                h = Mathf.RoundToInt(w * (i < 8 ? .49f : .39f));
            }
            return new Rect(Mathf.Round(x - w / 2f), Mathf.Round(y - (lane ? h / 2f : h)), w, h);
        }

        void Zoom()
        {
            ui.Image(new Rect(0, 0, 1280, 720), null, new Color(.09f, .055f, .1f, .23f * Shade));
            if (FittedView)
            {
                FittedPanel();
                return;
            }
            ui.Card(Detail, 0x703c2b, 0x402332);
            ui.Card(new Rect(20, 123, 558, 440), 0xc4743c, 0xffca79);
            ui.Fill(new Rect(25, 128, 548, 40), 0x4a302c);
            ui.Label(new Rect(38, 128, 478, 40), Titles[View], 20, Light);
            Button(Exit, "×");
            layers.Add((Detail, null, -1));
            foreach (var s in Zones[View])
            {
                var r = Zone(s);
                string bg = s == Surface.PantryB ? "Bin4" : Cabinet(s) ? "ShelfBack" : View == 5 ? "Bin2" : s == Surface.Tray8 ? "Bin3" : "Bin4";
                ui.Image(r, tiles[index[bg]]);
                ui.Label(new Rect(r.x, r.y + 4, r.width, 23), Grid.names[(int)s], 14, 0xffe4b1);
            }
            foreach (int i in order)
            {
                var p = Grid.current[i];
                if (Owner(p.s) != View)
                    continue;
                var r = DetailRect(i, p);
                var s = DetailArt(i);
                ui.Image(new Rect(r.x + 2, r.y + 3, r.width, r.height), s, new Color(.15f, .06f, .08f, .36f));
                ui.Image(r, s, i == hover ? new Color(1, .92f, .68f) : Color.white);
                Register(i, r, s);
            }
        }
    }
}
