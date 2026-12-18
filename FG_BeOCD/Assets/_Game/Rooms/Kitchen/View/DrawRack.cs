// Vẽ giá, món đã đặt và vị trí gợi ý.
using UnityEngine;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        Rect MountedRect(int i, Spot p)
        {
            var r = Grid.rails[p.rail];
            var tex = Art(Grid.fit[i]).texture;
            float x = r.x, y = r.y;
            if (r.surface == Surface.DishesB)
            {
                x -= 40;
                y -= 218;
            }
            else if (r.kind == "bowl")
            {
                x -= 76;
                y -= 93;
            }
            else if (r.kind == "cup")
            {
                x -= 61;
                y -= 108;
            }
            else
            {
                x -= 55;
                if (r.depth > 1)
                {
                    bool low = p.z == r.z;
                    x += low ? 6 : -5;
                    y += low ? 26 : 0;
                }
            }
            return ToCanvas(x, y, tex.width, tex.height);
        }

        void Mounted(int i, Spot p)
        {
            var r = MountedRect(i, p);
            var s = Art(Grid.fit[i]);
            var tint = i == hover ? new Color(1, .91f, .69f) :
                Grid.Covered(i) ? new Color(.79f, .77f, .81f) : Color.white;
            if (Tray(p.s))
                ui.Image(new Rect(r.x + 2, r.y + 3, r.width, r.height), s, new Color(.09f, .07f, .1f, .32f));
            ui.Image(r, s, tint);
            Register(i, r, s);
        }

        void MarkRail(Rail rail, int color)
        {
            if (Tray(rail.surface))
                Outline(ToCanvas(rail.x - rail.step / 2 + 2, 116, rail.step - 4, 415), color);
            else
                dragLayer.Fill(ToCanvas(rail.x - rail.step / 2 + 4, rail.y - 19, rail.step - 8, 8), color);
        }

        void DrawRailPreview(Spot p)
        {
            var rail = Grid.rails[p.rail];
            var r = MountedRect(Held, p);
            var sprite = Art(Grid.fit[Held]);
            if (TurningDish)
            {
                renderedFrame = PreviewFrame;
                if (renderedFrame < 7)
                {
                    float t = renderedFrame / 7f;
                    sprite = renderedFrame == 0 ? gripSprite : Art(Grid.fit[Held] + renderedFrame);
                    var start = CarriedRect;
                    var center = Vector2.Lerp(start.center, RailCenter(p.rail), t);
                    float scale = Mathf.Lerp(start.width / gripSprite.texture.width, Scale, t);
                    int w = Mathf.RoundToInt(sprite.texture.width * scale), h = Mathf.RoundToInt(sprite.texture.height * scale);
                    r = renderedFrame == 0 ? start : new Rect(Mathf.Round(center.x - w / 2f), Mathf.Round(center.y - h / 2f), w, h);
                }
            }
            dragLayer.Image(r, sprite, new Color(.77f, 1, .84f, .94f));
            // Steel dividers stay in front of the dish, including during the turn.
            if (TurningDish)
                dragLayer.Image(ToCanvas(0, 0, 1280, 720), Art("front"));
            MarkRail(rail, 0x78ecb0);
        }

        void FittedPanel()
        {
            layers.Add((FitArea, null, -1));
            ui.Card(FitArea, 0x393440, 0x665259);
            ui.Label(new Rect(15, Top - 40, 340, 36), Titles[View], 19, Light);
            Button(Enlarge, large ? "Thu nhỏ" : "Phóng to");
            Button(CloseFit, "×");
            var rect = ToCanvas(0, 0, 1280, 720);
            ui.Image(rect, Art(View == 2 ? "empty" : "drawer"));
            if (View == 4)
            {
                for (int j = 0; j < Zones[4].Length; j++)
                    ui.Label(ToCanvas(108 + 271 * j, 653, 246, 58), Grid.names[(int)Zones[4][j]], large ? 17 : 14, Light);
            }
            int chosen = Held >= 0 && moving ? Held : Selected;
            if (chosen >= 0)
            {
                int at = Tracking ? -1 : RailAt(cursor);
                foreach (var r in Grid.rails)
                {
                    if (Owner(r.surface) != View)
                        continue;
                    bool valid = Grid.Matches(chosen, r) && Grid.Error(chosen, Grid.Fit(chosen, r.id)) == null;
                    if (valid || r.id == at)
                    {
                        int y = View == 4 ? 521 : r.y - 19;
                        int c = !valid ? Bad : r.id == at ? Light : Good;
                        ui.Fill(ToCanvas(r.x - r.step / 2 + 6, y, r.step - 12, 7), c);
                        if (View == 2)
                        {
                            int h = r.kind == "large" ? 211 : r.kind == "small" ? 153 : 104;
                            int dx = r.surface == Surface.DishesB ? Mathf.RoundToInt(h * PlateSlope) : 0;
                            ui.Image(ToCanvas(r.x - r.step * .34f + dx / 2, r.y - h, r.step * .68f, h - 21), null,
                                valid ? new Color(.49f, 1, .72f, .11f) : new Color(1, .29f, .17f, .23f));
                        }
                    }
                }
            }
            foreach (int i in order)
            {
                var p = Grid.current[i];
                if (Owner(p.s) == View)
                    Mounted(i, p);
            }
            if (View == 2)
                ui.Image(rect, Art("front"));
        }
    }
}
