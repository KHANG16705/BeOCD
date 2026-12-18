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

        // Mặt gỗ và đáy sprite lấy cùng một cao độ trên màn hình.
        static float LedgeY(Rect zone, int row) => row == RearLedge ? zone.y + 85 : zone.yMax - 11;

        Rect ShelfFoot(int i, Spot p)
        {
            var r = Zone(p.s);
            var a = Grid.areas[(int)p.s];
            var body = Grid.Body(i, p);
            float dx = (r.width - 14) / (a.r - a.l);
            float left = r.x + 7 + (body.l - a.l) * dx;
            float width = (body.r - body.l) * dx;
            if (p.s == Surface.PantryB)
                return new Rect(left, LedgeY(r, p.v) - 9, width, 10);
            float dy = 28f / (a.b - a.t);
            float back = r.yMax - 34 + (body.t - a.t) * dy;
            return new Rect(left, back, width, (body.b - body.t) * dy);
        }

        Rect ShelfRect(int i, Spot p)
        {
            var foot = ShelfFoot(i, p);
            var tex = DetailArt(i).texture;
            var a = Grid.areas[(int)p.s];
            float clearance = Zone(p.s).height - 57;
            float unit = clearance / (a.roof - a.z);
            float maxHeight = p.s == Surface.PantryB ? 44 : Mathf.Min(clearance, Grid.size[i].z * unit * 1.4f + 10);
            if (Grid.ids[i] == "KT_14") maxHeight = tex.height * 2;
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
            float w = Mathf.Round(image.width * (p.s == Surface.PantryB || Grid.ids[i] == "KT_14" ? .97f : .78f));
            float x = Mathf.Round(image.center.x - w / 2);
            float y = Mathf.Round(foot.yMax - 1);
            canvas.Image(new Rect(x - 3, y - 3, w + 6, 5), null, new Color(.22f, .08f, .04f, .22f));
            canvas.Image(new Rect(x, y - 2, w, 3), null, new Color(.22f, .08f, .04f, .46f));
        }

        void DrawPantryLedge(Rect zone, int row)
        {
            float x = zone.x + 2, y = LedgeY(zone, row), width = zone.width - 4;
            if (row == RearLedge)
            {
                // Đợt sau cao hơn. Lấy vân ngang của mặt kệ, thêm bóng dưới mép trước.
                var wood = tiles[index["ShelfBack"]].texture;
                ui.Image(new Rect(x, y + 9, width, 7), null, new Color(.19f, .06f, .03f, .32f));
                ui.Fill(new Rect(x, y - 12, width, 2), 0x572a24);
                ui.Tile(new Rect(x, y - 10, width, 13), wood, new Rect(0, 5f / wood.height, 1, 13f / wood.height), Color.white);
            }
            ui.Fill(new Rect(x, y + 3, width, 8), 0x512728);
            ui.Fill(new Rect(x, y + 3, width, 2), 0xffc06a);
            ui.Fill(new Rect(x, y + 5, width, 4), 0xac582b);
            ui.Fill(new Rect(x, y + 5, width, 1), 0xd57c3b);
            for (int side = 0; side < 2; side++)
            {
                float pin = x + 6 + side * (width - 16);
                ui.Fill(new Rect(pin, y + 5, 4, 4), 0x72361d);
                ui.Fill(new Rect(pin, y + 5, 3, 2), 0xf6b657);
            }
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
                string bg = Cabinet(s) ? "ShelfBack" : View == 5 ? "Bin2" : s == Surface.Tray8 ? "Bin3" : "Bin4";
                ui.Image(r, tiles[index[bg]]);
                if (s == Surface.PantryB)
                {
                    DrawPantryLedge(r, RearLedge);
                    DrawPantryLedge(r, FrontLedge);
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
