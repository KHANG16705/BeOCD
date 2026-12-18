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

        // GetPixels32 bắt đầu ở đáy ảnh. Bỏ viền trong suốt và bóng mờ khi canh chân lên gỗ.
        readonly int[] bottomPadding = new int[Count];

        void MeasureShelfArt()
        {
            for (int i = 0; i < Count; i++)
            {
                var sprite = DetailArt(i);
                int first = Array.FindIndex(pixels[sprite], pixel => pixel.a >= 96);
                bottomPadding[i] = Mathf.Max(0, first) / sprite.texture.width;
            }
        }

        Rect ShelfFoot(int i, Spot p)
        {
            var r = Zone(p.s);
            var a = Grid.areas[(int)p.s];
            var body = Grid.Body(i, p);
            float dx = (r.width - 14) / (a.r - a.l);
            float depth = p.s == Surface.PantryB ? r.height - 38 : 28;
            float dy = depth / (a.b - a.t);
            float left = r.x + 7 + (body.l - a.l) * dx;
            float back = r.yMax - 6 - depth + (body.t - a.t) * dy;
            return new Rect(left, back, (body.r - body.l) * dx, (body.b - body.t) * dy);
        }

        Rect ShelfRect(int i, Spot p)
        {
            var foot = ShelfFoot(i, p);
            bool topDown = p.s == Surface.PantryB;
            if (topDown && (i == 48 || i == 52))
                return new Rect(Mathf.Round(foot.x) + 2, Mathf.Round(foot.y) + 1,
                    Mathf.Floor(foot.width) - 4, Mathf.Floor(foot.height) - 2);
            var tex = DetailArt(i).texture;
            var a = Grid.areas[(int)p.s];
            float clearance = Zone(p.s).height - 57;
            float unit = clearance / (a.roof - a.z);
            float maxHeight = topDown ? foot.height - 2 : Mathf.Min(clearance, Grid.size[i].z * unit * 1.4f + 10);
            float scale = Mathf.Min((foot.width - 4) / tex.width, maxHeight / (tex.height - bottomPadding[i]));
            int w = Mathf.RoundToInt(tex.width * scale), h = Mathf.RoundToInt(tex.height * scale);
            float bottom = Mathf.Round(foot.yMax - 1);
            return new Rect(Mathf.Round(foot.center.x - w / 2f), bottom - h + Mathf.Round(bottomPadding[i] * scale), w, h);
        }

        void ShelfContact(RoomCanvas canvas, int i, Spot p, Rect image, bool preview)
        {
            var foot = ShelfFoot(i, p);
            // Vệt tối theo đúng diện tích chiếm chỗ, kể cả khi thân chai thon hơn đáy.
            canvas.Image(foot, null, preview ? new Color(.42f, 1, .69f, .5f) : new Color(.19f, .06f, .03f, .18f));
            float w = Mathf.Round(image.width * (p.s == Surface.PantryB ? .99f : .78f));
            float x = Mathf.Round(image.center.x - w / 2);
            float y = Mathf.Round(foot.yMax - 1);
            canvas.Image(new Rect(x - 3, y - 3, w + 6, 5), null, new Color(.22f, .08f, .04f, .22f));
            canvas.Image(new Rect(x, y - 2, w, 3), null, new Color(.22f, .08f, .04f, .46f));
        }

        public Rect DetailRect(int i, Spot p)
        {
            if (p.rail >= 0)
                return MountedRect(i, p);
            if (FreeShelf(p.s))
                return ShelfRect(i, p);
            var a = Grid.areas[(int)p.s];
            var r = Zone(p.s);
            float u = (float)(p.u - a.l) / (a.r - a.l), v = (float)(p.v - a.t) / (a.b - a.t);
            var tex = DetailArt(i).texture;
            float x = r.x + 7 + u * (r.width - 14);
            float sx = (r.width - 14) / (a.r - a.l), sy = (r.height - 34) / (a.b - a.t);
            float scale = Mathf.Min((Grid.size[i].x * sx - 2) / tex.width, (Grid.size[i].y * sy - 2) / tex.height);
            float y = r.y + 26 + v * (r.height - 34) - (p.z - a.z);
            int w = Mathf.RoundToInt(tex.width * scale), h = Mathf.RoundToInt(tex.height * scale);
            if (p.s == Surface.DishesB)
            {
                w = Mathf.RoundToInt(Grid.size[i].x * 5.5f);
                h = Mathf.RoundToInt(w * (i < 8 ? .49f : .39f));
            }
            return new Rect(Mathf.Round(x - w / 2f), Mathf.Round(y - (Tray(p.s) ? h / 2f : h)), w, h);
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
                if (s == Surface.PantryB)
                {
                    // Khay nhìn từ trên xuống, tách khỏi mặt lưng của các ngăn đứng.
                    var tray = new Rect(r.x + 5, r.y + 29, r.width - 10, r.height - 33);
                    ui.Image(tray, null, new Color(1, .75f, .42f, .25f));
                    ui.Fill(new Rect(tray.x, tray.y, tray.width, 3), 0x784026);
                    ui.Fill(new Rect(tray.x, tray.yMax - 2, tray.width, 2), 0xe39b56);
                    ui.Fill(new Rect(tray.x, tray.y, 2, tray.height), 0x864729);
                    ui.Fill(new Rect(tray.xMax - 2, tray.y, 2, tray.height), 0x864729);
                }
                ui.Label(new Rect(r.x, r.y + 4, r.width, 23), Grid.names[(int)s], 14, 0xffe4b1);
            }
            foreach (int i in order)
            {
                var p = Grid.current[i];
                if (Owner(p.s) != View)
                    continue;
                var r = DetailRect(i, p);
                var s = DetailArt(i);
                if (FreeShelf(p.s))
                    ShelfContact(ui, i, p, r, false);
                else
                    ui.Image(new Rect(r.x + 2, r.y + 3, r.width, r.height), s, new Color(.15f, .06f, .08f, .36f));
                ui.Image(r, s, i == hover ? new Color(1, .92f, .68f) : Color.white);
                Register(i, r, s);
            }
        }
    }
}
