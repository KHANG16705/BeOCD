// Vẽ màn hình chính Hoàng Hôn, chọn màn 2 thẻ, chọn nhân viên toàn thân và hướng dẫn.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        Texture2D menuSky, menuCircle, soundOn, soundOff;
        static readonly Rect UvTL = new Rect(0f, .5f, .5f, .5f);
        static readonly Rect UvTR = new Rect(.5f, .5f, .5f, .5f);
        static readonly Rect UvBL = new Rect(0f, 0f, .5f, .5f);
        static readonly Rect UvBR = new Rect(.5f, 0f, .5f, .5f);

        const int SunsetCream = 0xfff2dc, SunsetSand = 0xf2dec0, SunsetPlate = 0xebd1ad;
        const int SunsetPlum = 0x3b2434, SunsetSlate = 0x4c3a47, SunsetTerra = 0xd96b43;
        const int SunsetMoss = 0x345e53, SunsetWood = 0xc77d48, SunsetInk = 0x36201c;

        void InitMenuArt()
        {
            const int W = 320, H = 180;
            menuSky = new Texture2D(W, H, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Color c0 = Hex(0x2e2138), c1 = Hex(0x6b3b4e), c2 = Hex(0xc87452), c3 = Hex(0xe8a86b);
            Color glow = Hex(0xffe4a0), horizon = Hex(0x2d1e2b);
            for (int y = 0; y < H; y++)
            {
                float ny = 1f - y / (float)(H - 1); // 0 = top, 1 = bottom
                Color row = ny < .42f ? Color.Lerp(c0, c1, ny / .42f) :
                            ny < .78f ? Color.Lerp(c1, c2, (ny - .42f) / .36f) :
                                        Color.Lerp(c2, c3, (ny - .78f) / .22f);
                bool ground = ny >= 560f / 720f;
                for (int x = 0; x < W; x++)
                {
                    float nx = x / (float)(W - 1);
                    Color col = row;
                    float dx = (nx - 860f / 1280f) / (440f / 1280f);
                    float dy = (ny - 300f / 720f) / (340f / 720f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist < 1f)
                    {
                        float g = (1f - dist) * (1f - dist) * .42f;
                        col = Color.Lerp(col, glow, g);
                    }
                    if (ground)
                        col = Color.Lerp(col, horizon, .62f);
                    col.a = 1f;
                    menuSky.SetPixel(x, y, col);
                }
            }
            menuSky.Apply();

            const int S = 64;
            menuCircle = new Texture2D(S, S, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            float half = (S - 1) * .5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half));
                    float a = Mathf.Clamp01(half - d + .5f);
                    menuCircle.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            menuCircle.Apply();
            soundOn = SpeakerIcon(false);
            soundOff = SpeakerIcon(true);
        }

        void DisposeMenuArt()
        {
            if (menuSky) Destroy(menuSky);
            if (menuCircle) Destroy(menuCircle);
            if (soundOn) Destroy(soundOn);
            if (soundOff) Destroy(soundOff);
        }

        static Color Hex(int rgb, float a = 1f) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);

        void RoundFill(Rect r, float rad, Color c)
        {
            rad = Mathf.Min(rad, Mathf.Min(r.width, r.height) * .5f);
            if (rad <= .5f)
            {
                ui.Tile(r, Texture2D.whiteTexture, Full, c);
                return;
            }
            ui.Tile(new Rect(r.x, r.y, rad, rad), menuCircle, UvTL, c);
            ui.Tile(new Rect(r.xMax - rad, r.y, rad, rad), menuCircle, UvTR, c);
            ui.Tile(new Rect(r.x, r.yMax - rad, rad, rad), menuCircle, UvBL, c);
            ui.Tile(new Rect(r.xMax - rad, r.yMax - rad, rad, rad), menuCircle, UvBR, c);
            if (r.width > rad * 2f)
            {
                ui.Tile(new Rect(r.x + rad, r.y, r.width - rad * 2f, rad), Texture2D.whiteTexture, Full, c);
                ui.Tile(new Rect(r.x + rad, r.yMax - rad, r.width - rad * 2f, rad), Texture2D.whiteTexture, Full, c);
            }
            if (r.height > rad * 2f)
                ui.Tile(new Rect(r.x, r.y + rad, r.width, r.height - rad * 2f), Texture2D.whiteTexture, Full, c);
        }

        void RoundBox(Rect r, float rad, Color fill, Color border, float bw = 2.5f)
        {
            RoundFill(r, rad, border);
            RoundFill(new Rect(r.x + bw, r.y + bw, r.width - bw * 2f, r.height - bw * 2f), Mathf.Max(0f, rad - bw), fill);
        }

        void DashedBox(Rect r, Color dashColor, float dash = 10f, float gap = 6f, float thick = 2f)
        {
            for (float x = r.x + 12f; x < r.xMax - 12f; x += dash + gap)
            {
                float w = Mathf.Min(dash, r.xMax - 12f - x);
                ui.Tile(new Rect(x, r.y, w, thick), Texture2D.whiteTexture, Full, dashColor);
                ui.Tile(new Rect(x, r.yMax - thick, w, thick), Texture2D.whiteTexture, Full, dashColor);
            }
            for (float y = r.y + 12f; y < r.yMax - 12f; y += dash + gap)
            {
                float h = Mathf.Min(dash, r.yMax - 12f - y);
                ui.Tile(new Rect(r.x, y, thick, h), Texture2D.whiteTexture, Full, dashColor);
                ui.Tile(new Rect(r.xMax - thick, y, thick, h), Texture2D.whiteTexture, Full, dashColor);
            }
        }

        void MenuButton(Rect r, string id, string text, int fillHex, int borderHex, int shadowHex, int textHex, int hiHex, int size = 20, float rad = 13f)
        {
            bool hover = r.Contains(mouse);
            buttons.Add((r, id));
            Rect draw = hover ? new Rect(r.x, r.y - 2f, r.width, r.height) : r;
            Color fill = hover ? Color.Lerp(Hex(fillHex), Color.white, .14f) : Hex(fillHex);
            Color border = hover ? Hex(0xffe7b8) : Hex(borderHex);
            RoundFill(new Rect(draw.x, draw.y + (hover ? 6f : 4f), draw.width, draw.height), rad, Hex(shadowHex, .86f));
            RoundBox(draw, rad, fill, border, 2.2f);
            RoundFill(new Rect(draw.x + 6f, draw.y + 4f, draw.width - 12f, 7f), 4f, Hex(hiHex, .42f));
            ui.Label(new Rect(draw.x, draw.y - 1f, draw.width, draw.height), text, size, textHex);
        }

        void MenuWorker(string key, V foot, int facing, float scale = 1f)
        {
            int col = Time.unscaledTime % 3.8f > 3.68f ? 3 : (int)(Time.unscaledTime * 2f) % 3;
            V p = Round(foot);
            ui.Tile(new Rect(p - new V(20, 11) * scale, new V(40, 18) * scale), shadow, Full, Color.white);
            var uv = new Rect(col / 4f, 1f - (facing + 1) / 12f, .25f, 1f / 12f);
            ui.Tile(new Rect(Round(p - feet * scale), frame * scale), textures[key], uv, Color.white);
        }

        void MenuBackdrop()
        {
            ui.Tile(ScreenRect, menuSky, Full, Color.white);
            float drift = Mathf.Sin(Time.unscaledTime * .35f) * 10f;
            RoundFill(new Rect(420f + drift, 58f, 210f, 26f), 13f, Hex(0xffdcb0, .16f));
            RoundFill(new Rect(480f + drift * .7f, 42f, 120f, 24f), 12f, Hex(0xffdcb0, .14f));
            RoundFill(new Rect(975f - drift * .8f, 76f, 230f, 28f), 14f, Hex(0xffdcb0, .16f));
            Back(0, dx: 195);
            Stamp("StairRail", dx: 195);
            MenuWorker("An", Map.ScreenPoint(new V(114, 220)) + new V(195, 0), 0);
            MenuWorker("Nhi", Map.ScreenPoint(new V(205, 178)) + new V(195, 0), 1);
        }

        void MenuModalFrame(Rect box, string title)
        {
            Shade(.106f, .067f, .129f, .68f);
            RoundFill(new Rect(box.x + 8f, box.y + 12f, box.width, box.height), 22f, Hex(0x0d0611, .68f));
            RoundBox(box, 20f, Hex(SunsetCream), Hex(SunsetWood), 3f);
            Rect head = new Rect(box.x + 18f, box.y + 18f, box.width - 36f, 64f);
            RoundFill(head, 14f, Hex(SunsetPlum));
            ui.Label(head, title, 28, SunsetCream);
        }

        void Menu()
        {
            MenuBackdrop();
            if (State == Phase.Menu)
            {
                DrawMainMenu();
                return;
            }
            if (State == Phase.Guide)
            {
                DrawGuideModal();
                return;
            }
            if (State == Phase.Order)
            {
                DrawOrderModal();
                return;
            }
            DrawChooseModal();
        }

        static Texture2D SpeakerIcon(bool muted)
        {
            var icon = new Texture2D(16, 16, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int h = y < 8 ? 7 - y : y - 8;
                bool cone = x >= 1 && x <= 7 && h <= Mathf.Max(2, x - 2);
                bool mark = muted
                    ? h < 3 && (x == 12 - h || x == 12 + h)
                    : (h < 3 && x == (h == 2 ? 9 : 10)) ||
                      (h < 5 && x == (h < 3 ? 14 : 16 - h));
                icon.SetPixel(x, y, cone || mark ? Color.white : Color.clear);
            }
            icon.Apply();
            return icon;
        }

        void DrawSoundButton()
        {
            var r = new Rect(1192, 24, 60, 60);
            buttons.Add((r, "audio"));
            bool hover = r.Contains(mouse);
            if (hover) r.y -= 2;
            RoundFill(new Rect(r.x, r.y + 4, 60, 60), 30, Hex(0x23152a, .75f));
            RoundBox(r, 30, Hex(music.mute ? SunsetSlate : SunsetMoss),
                Hex(hover ? SunsetCream : 0xe5b979), 2);
            ui.Tile(new Rect(r.x + 14, r.y + 14, 32, 32),
                music.mute ? soundOff : soundOn, Full, Hex(SunsetCream));
        }

        void DrawMainMenu()
        {
            float bob = Mathf.Round(Mathf.Sin(Time.unscaledTime * 1.8f) * 2.5f);
            ui.Label(new Rect(64, 52, 340, 26), "D Ị C H   V Ụ   D Ọ N   N H À", 14, Honey, true);
            Pic("Wordmark", new Rect(58, 86 + bob, 352, 86));
            ui.Label(new Rect(64, 184, 360, 30), "Xếp cho đã tay, dọn cho đã mắt.", 17, SunsetCream, true);

            DrawSoundButton();
            Rect dock = started ? new Rect(58, 294, 356, 368) : new Rect(58, 330, 356, 316);
            RoundFill(new Rect(dock.x + 6f, dock.y + 10f, dock.width, dock.height), 20f, Hex(0x1c0f17, .58f));
            RoundBox(dock, 18f, Hex(SunsetCream, .96f), Hex(SunsetWood), 2.5f);

            if (started)
            {
                MenuButton(new Rect(84, 322, 304, 56), "play", "Chơi ngay   ›", SunsetTerra, 0x732d18, 0x8c3b20, 0xfff7eb, 0xf5a687, 21, 13f);
                MenuButton(new Rect(84, 392, 304, 52), "resume", "Chơi tiếp  ·  " + Completed + "/4", SunsetMoss, 0x1d3b33, 0x24473e, 0xfff5e6, 0x629688, 18, 12f);
                MenuButton(new Rect(84, 458, 304, 50), "guide", "?   Cách chơi", 0xf5dfbe, 0xa8784c, 0xb8895c, 0x452a1e, 0xffffff, 18, 12f);
            }
            else
            {
                MenuButton(new Rect(84, 360, 304, 60), "play", "Chơi ngay   ›", SunsetTerra, 0x732d18, 0x8c3b20, 0xfff7eb, 0xf5a687, 22, 14f);
                MenuButton(new Rect(84, 438, 304, 54), "guide", "?   Cách chơi", 0xf5dfbe, 0xa8784c, 0xb8895c, 0x452a1e, 0xffffff, 19, 12f);
            }

            Rect plate = new Rect(84, dock.yMax - 110f, 304, 84);
            RoundFill(plate, 14f, Hex(SunsetPlate));
            Pic(Player + "_neutral", new Rect(plate.x + 14f, plate.y + 12f, 56f, 60f));
            ui.Label(new Rect(plate.x + 82f, plate.y + 18f, 208f, 24f), "NHÀ 01 · MINH & LAN", 13, 0x7a3a1e, true);
            ui.Label(new Rect(plate.x + 82f, plate.y + 44f, 208f, 24f), "Phi vụ tẩy trắng", 15, SunsetInk, true);
        }

        void DrawOrderModal()
        {
            MenuModalFrame(new Rect(190, 98, 900, 524), "Chọn màn chơi");

            // Card 1: Nhà 01 — Phi vụ tẩy trắng (clickable whole card)
            Rect c1 = new Rect(230, 204, 396, 294);
            bool hover1 = c1.Contains(mouse);
            buttons.Add((c1, "order"));
            Rect c1Draw = hover1 ? new Rect(c1.x, c1.y - 3f, c1.width, c1.height) : c1;
            RoundFill(new Rect(c1Draw.x, c1Draw.y + 6f, c1Draw.width, c1Draw.height), 16f, Hex(0xc79e72, .62f));
            RoundBox(c1Draw, 16f, Hex(hover1 ? 0xfffcf5 : 0xfff8eb), Hex(hover1 ? 0xe87b4f : SunsetTerra), 3f);

            Rect thumb = new Rect(c1Draw.x + 18f, c1Draw.y + 18f, c1Draw.width - 36f, 152f);
            RoundFill(thumb, 12f, Hex(0x2c2033));
            Pic("Ground", new Rect(c1Draw.x + 114f, c1Draw.y + 24f, 170f, 136f));
            Rect ready = new Rect(c1Draw.x + 28f, c1Draw.y + 28f, 96f, 26f);
            RoundFill(ready, 8f, Hex(SunsetMoss));
            ui.Label(ready, "SẴN SÀNG", 12, 0xfff5e6);

            ui.Label(new Rect(c1Draw.x + 18f, c1Draw.y + 184f, c1Draw.width - 36f, 34f), "01 · Phi vụ tẩy trắng", 22, SunsetInk);

            Rect cta = new Rect(c1Draw.x + 58f, c1Draw.y + 230f, c1Draw.width - 116f, 46f);
            RoundFill(new Rect(cta.x, cta.y + 4f, cta.width, cta.height), 11f, Hex(0x8c3b20, .82f));
            RoundBox(cta, 11f, Hex(hover1 ? 0xe67c53 : SunsetTerra), Hex(0x732d18), 2f);
            RoundFill(new Rect(cta.x + 6f, cta.y + 3f, cta.width - 12f, 6f), 3f, Hex(0xf5a687, .42f));
            ui.Label(cta, "Chọn nhà này  ›", 17, 0xfff7eb);

            // Card 2: Slot 02 (Locked preview)
            Rect c2 = new Rect(654, 204, 396, 294);
            RoundFill(c2, 16f, Hex(0xeddcc2, .78f));
            DashedBox(c2, Hex(0xc2a17a), 10f, 7f, 2f);
            Rect lockBox = new Rect(c2.x + 18f, c2.y + 18f, c2.width - 36f, 152f);
            RoundFill(lockBox, 12f, Hex(0xd9c2a3));
            ui.Label(lockBox, "?", 58, 0xa68763);
            ui.Label(new Rect(c2.x + 18f, c2.y + 186f, c2.width - 36f, 32f), "02 · ???", 21, 0x8f7154);
            Rect soon = new Rect(c2.x + 116f, c2.y + 232f, 164f, 34f);
            RoundFill(soon, 17f, Hex(0xdec8a9));
            ui.Label(soon, "Sắp mở khóa", 14, 0x8a6d50);

            MenuButton(new Rect(510, 534, 260, 54), "menu", "‹   Quay lại", SunsetSlate, 0x291d26, 0x21171f, 0xfff0d8, 0x7a6273, 18, 12f);
        }

        void DrawChooseModal()
        {
            MenuModalFrame(new Rect(250, 92, 780, 536), "Chọn nhân viên");

            for (int i = 0; i < 2; i++)
            {
                string key = i == 0 ? "An" : "Nhi";
                bool sel = choice == key;
                Rect card = new Rect(304 + 356 * i, 198, 316, 266);
                bool hover = card.Contains(mouse);
                buttons.Add((card, key));
                Rect draw = sel || hover ? new Rect(card.x, card.y - (sel ? 3f : 1.5f), card.width, card.height) : card;

                if (sel)
                    RoundFill(new Rect(draw.x, draw.y + 6f, draw.width, draw.height), 18f, Hex(0xb56845, .36f));
                RoundBox(draw, 18f, Hex(sel ? 0xfff8ec : hover ? 0xf7e8ce : SunsetSand),
                    Hex(sel ? SunsetTerra : hover ? 0xd98f5c : 0xcfa474), sel ? 3.5f : 2f);

                // Circular floor mat + live animated full-body worker
                ui.Tile(new Rect(draw.x + 68f, draw.y + 150f, 180f, 44f), menuCircle, Full, Hex(sel ? 0xffe4bd : 0xe5cca6));
                MenuWorker(key, new V(draw.x + 158f, draw.y + 174f), 0, 1.15f);

                if (sel)
                {
                    Rect badge = new Rect(draw.x + 88f, draw.y + 14f, 140f, 26f);
                    RoundFill(badge, 13f, Hex(SunsetTerra));
                    ui.Label(badge, "✓  ĐANG CHỌN", 12, 0xfff7eb);
                }

                ui.Label(new Rect(draw.x, draw.y + 208f, draw.width, 38f), key, 25, SunsetInk);
            }

            if (started)
                ui.Label(new Rect(300, 480, 680, 28), "Nhận đơn mới sẽ bắt đầu lại từ đầu.", 15, 0x8a4b2c);

            MenuButton(new Rect(344, 524, 250, 56), "play", "‹   Quay lại", SunsetSlate, 0x291d26, 0x21171f, 0xfff0d8, 0x7a6273, 18, 12f);
            MenuButton(new Rect(626, 524, 310, 56), "start", "Nhận đơn   ›", SunsetMoss, 0x1d3b33, 0x22453c, 0xfff7eb, 0x62998a, 20, 12f);
        }

        void DrawGuideModal()
        {
            MenuModalFrame(new Rect(250, 92, 780, 536), "Cách chơi");

            string[] heads = { "1. Di chuyển trong sảnh", "2. Dọn đủ bốn phòng", "3. Ba lời nhắn của Lan" };
            string[] bodies = {
                "Bấm sàn, cửa hoặc cầu thang để đi tới — hoặc dùng WASD / mũi tên rồi nhấn E.",
                "Kéo thả bằng chuột trái. Esc để hủy, G để gom vào giỏ. Rê chuột lên số món còn lại để xem gợi ý.",
                "Chú ý phong thư khi xếp sách, mở tủ áo và khay dụng cụ ăn. Đủ 3 dấu trước khi bàn giao để giữ kín bí mật!"
            };
            for (int i = 0; i < 3; i++)
            {
                Rect row = new Rect(296, 198 + i * 102, 688, 86);
                RoundBox(row, 14f, Hex(0xf8e7ca), Hex(0xd9b07c), 1.8f);
                RoundFill(new Rect(row.x + 14f, row.y + 14f, 6f, row.height - 28f), 3f, Hex(i == 0 ? SunsetTerra : i == 1 ? SunsetMoss : SunsetWood));
                ui.Label(new Rect(row.x + 32f, row.y + 10f, row.width - 48f, 26f), heads[i], 17, 0x6b3a1e, true);
                ui.Label(new Rect(row.x + 32f, row.y + 36f, row.width - 48f, 42f), bodies[i], 15, SunsetInk, true);
            }

            MenuButton(new Rect(510, 530, 260, 54), "menu", "Đã hiểu", SunsetTerra, 0x732d18, 0x8c3b20, 0xfff7eb, 0xf5a687, 19, 12f);
        }
    }
}
