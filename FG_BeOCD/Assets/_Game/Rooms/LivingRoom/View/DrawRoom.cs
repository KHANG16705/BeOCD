// Tạo hình cho phòng, đồ vật và các lớp che của kệ.
using System.Linq;
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.LivingRoom.LivingLayout;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingDemo
    {
        SpriteRenderer Add(string label, int order, Sprite sprite = null)
        {
            var r = new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform, false);
            r.sortingOrder = order;
            r.sprite = sprite;
            return r;
        }

        public void BuildPreview()
        {
            Grid = new LivingLayout(manifest.text);
            foreach (Sprite s in sprites)
            {
                art[s.name] = s;
            }
            void Layer(string name, int order) => furniture.Add(Add(name, order, art[name]));
            Layer("Room", 0);
            Layer("Trim", 520);
            Layer("Table", 1100);
            Layer("TableFront", 1300);
            Layer("Sofa", 1700);
            Layer("SofaFront", 2100);
            Layer("EndTable", 2400);
            if (Application.isPlaying)
                BuildShelfCovers();
            drawers = new SpriteRenderer[4];
            lips = new SpriteRenderer[4];
            for (int d = 0; d < 4; d++)
            {
                drawers[d] = Add("Drawer" + d, 710, art["Drawer" + d]);
                lips[d] = Add("Lip" + d, 890, art["Lip" + d]);
                furniture.Add(drawers[d]);
                furniture.Add(lips[d]);
            }
            props = Grid.ids.Select(id => Add(id, 1)).ToArray();
            rim = Add("Rim", 0, art["Rim"]);
            furniture.Add(rim);
            Render(true);
        }

        // Each shelf hides only the excess pixels from the compartment underneath.
        // Use the room pixels at the same coordinates, before drawing the next row of objects.
        void BuildShelfCovers()
        {
            const int left = 598, width = 133, height = 96;
            for (int row = 0; row < 4; row++)
            {
                int edge = Height(Surface.Bottom + row) + 37;
                int top = 268 + 19 + 6 - edge - 36;
                var pixels = art["Room"].texture.GetPixels(left, 720 - top - height, width, height);
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int v = 742 - left - x;
                        int z2 = 2 * (268 - top - y) + 38 + v;
                        if (z2 < edge * 2 || z2 > 2 * (edge + 34))
                            pixels[(height - 1 - y) * width + x] = Color.clear;
                    }
                }
                var tex = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                tex.SetPixels(pixels);
                tex.Apply(false);
                var cover = Sprite.Create(tex, new Rect(0, 0, width, height), Vector2.up, 128, 0, SpriteMeshType.FullRect);
                shelfCovers.Add(cover);
                var r = Add("Shelf edge " + row, 170 + row * 100, cover);
                r.transform.position = World(new P(left, top));
                furniture.Add(r);
            }
        }

        void OnDestroy()
        {
            foreach (var s in shelfCovers)
            {
                Destroy(s.texture);
                Destroy(s);
            }
        }
    }
}
