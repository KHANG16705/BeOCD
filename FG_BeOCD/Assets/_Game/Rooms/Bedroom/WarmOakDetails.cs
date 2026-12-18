// Chuẩn bị các lớp hình của đồ nội thất và vùng nhận chuột.
using UnityEngine;

namespace BeOCD.WarmOak
{
    // Small procedural surfaces in the same 2:1 projection as the sprite art.
    // Coordinates here are in the 1280x720 frame, y down. No asset resampling.
    internal sealed partial class WarmOakDetails
    {
        private sealed class Plane
        {
            public readonly Texture2D texture;
            public readonly SpriteRenderer view;
            public readonly Color32[] colors;
            public readonly int w, h;
            public int x, y;

            public Plane(WarmOakDemo scene, string name, int order, int width, int height)
            {
                w = width;
                h = height;
                texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    name = name
                };
                colors = new Color32[w * h];
                var sprite = Sprite.Create(texture, new Rect(0, 0, w, h), Vector2.up, 128, 0, SpriteMeshType.FullRect);
                view = scene.NewSprite(name, sprite, order);
            }

            public void Clear(int left, int top)
            {
                x = left;
                y = top;
                System.Array.Clear(colors, 0, colors.Length);
                view.transform.position = WarmOakDemo.World(x, y);
            }

            public void Put(int px, int py, Color32 color)
            {
                int col = px - x, row = py - y;
                if (col >= 0 && col < w && row >= 0 && row < h)
                    colors[(h - 1 - row) * w + col] = color;
            }

            public void Put(int px, int py, int hex)
            {
                Put(px, py, new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255));
            }

            public void Apply()
            {
                texture.SetPixels32(colors);
                texture.Apply(false);
                view.enabled = true;
            }

            public bool Covers(int px, int py)
            {
                int col = px - x, row = py - y;
                return view.enabled && col >= 0 && col < w && row >= 0 && row < h && colors[(h - 1 - row) * w + col].a > 0;
            }

            public void Dispose()
            {
                Object.Destroy(view.sprite);
                Object.Destroy(texture);
            }
        }

        readonly Plane fittings, inside, face, tray;
        readonly WarmOakDemo scene;
        readonly Texture2D marker;
        readonly Sprite outline;

        public WarmOakDetails(WarmOakDemo demo)
        {
            scene = demo;
            marker = new Texture2D(160, 112, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            outline = Sprite.Create(marker, new Rect(0, 0, 160, 112), Vector2.one * .5f, 128, 0, SpriteMeshType.FullRect);
            demo.preview.sprite = outline;
            fittings = new Plane(demo, "Headphone hook", 50, 174, 105);
            tray = new Plane(demo, "Sliding keyboard shelf", 55, 206, 144);
            inside = new Plane(demo, "Open drawer", 360, 150, 130);
            face = new Plane(demo, "Drawer front", 450, 150, 130);
            fittings.Clear(520, 190);
            for (int x = 667; x < 682; x++)
            {
                for (int y = 192; y < 203; y++)
                {
                    int r = (x - 675) * (x - 675) + (y - 197) * (y - 197);
                    if (r < 25)
                        fittings.Put(x, y, r >= 13 ? 0x512b24 : y < 197 ? 0xffdb8c : 0xba7238);
                }
            }
            fittings.Apply();
            Hide();
        }

        public bool HitTray(Vector2Int p) => tray.Covers(p.x, p.y);

        // The shelf runs along the near desk edge's normal. The desktop occludes the
        // back of the board and its contents, leaving an open slot and the pull exposed.
        public void SlideTray(int slide)
        {
            tray.Clear(500, 174);
            for (int x = 520; x <= 683; x++)
            {
                for (int y = 185; y <= 295; y++)
                {
                    int side = x - 2 * y, front = x + 2 * y + slide * 2;
                    if (side < 56 || side > 191 || front < 1058 || front > 1172 || x + 2 * y < 1068)
                        continue;
                    bool pull = side >= 107 && side <= 141;
                    int col = side <= 57 || side >= 190 || front >= 1171 ? 0x462328 :
                        front >= 1160 ? (pull ? (front < 1163 || front >= 1169 ? 0x532623 :
                            front <= 1165 ? 0xffd184 : 0xc77b3c) : front < 1163 ? 0xb26233 : 0x824026) :
                        front >= 1157 ? 0xffcf82 : side < 62 || side >= 186 ? 0xe29a55 :
                        x + 2 * y < 1082 ? 0x763721 : x + 2 * y < 1092 ? 0x9d5231 :
                        (front == 1120 && side > 93 && side < 119 || front == 1142 && side > 148 && side < 161) ?
                        0xad5b32 : 0xc27846;
                    tray.Put(x, y, col);
                }
            }
            if (slide != 0)
            {
                foreach (var a in scene.drops)
                {
                    if (a.inBasket || scene.grid.surfaces[a.zone].id != "Tray" || scene.IsHeld(a))
                        continue;
                    int left = a.location.x - a.pivot.x - slide, baseline = a.location.y + a.pivot.y - slide / 2;
                    for (int i = 0; i < a.pixels.Length; i++)
                    {
                        var c = a.pixels[i];
                        if (c.a == 0)
                            continue;
                        int x = left + i % a.width, y = baseline - 1 - i / a.width;
                        if (x + 2 * y >= 1068)
                            tray.Put(x, y, c);
                    }
                }
            }
            tray.Apply();
        }

        public void DrawFootprint(Rect rect)
        {
            var pixels = new Color32[marker.width * marker.height];
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = i % marker.width - 80, y = 55 - i / marker.width;
                float u = y + x * .5f, v = y - x * .5f;
                float margin = Mathf.Min(Mathf.Min(u - rect.xMin, rect.xMax - u), Mathf.Min(v - rect.yMin, rect.yMax - v));
                if (margin >= -2)
                    pixels[i] = new Color32(255, 255, 255, (byte)(margin <= 0 ? 255 : 90));
            }
            marker.SetPixels32(pixels);
            marker.Apply(false);
        }

        public void Dispose()
        {
            tray.Dispose();
            fittings.Dispose();
            inside.Dispose();
            face.Dispose();
            Object.Destroy(outline);
            Object.Destroy(marker);
        }

        public void Hide()
        {
            inside.view.enabled = face.view.enabled = false;
        }

        public bool Covers(int x, int y) => face.Covers(x, y);
        public bool Hit(int x, int y) => Covers(x, y) || inside.Covers(x, y);
    }
}
