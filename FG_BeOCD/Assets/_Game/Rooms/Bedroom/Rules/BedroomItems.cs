// Dữ liệu của món đồ, ngăn kéo và kết quả thử đặt.
using System;
using BeOCD.DragDrop;
using System.Collections.Generic;
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        public enum Pack
        {
            Free, Fold, Small
        }

        [Serializable]
        public sealed class Drawer
        {
            public string id;
            public Vector2Int corner;
            public int width, height, depth;
            public bool wardrobe;
            public Vector3 Handle(int travel) => World(corner.x + width / 2 + travel, corner.y - width / 4 + height / 2 + travel / 2);

            public bool Hit(Vector2Int p)
            {
                int x = p.x - corner.x, y = 2 * (p.y - corner.y) + x;
                return x >= 0 && x < width && y >= 0 && y < 2 * height;
            }
        }

        [Serializable]
        public sealed class Drop
        {
            public SpriteRenderer item;
            public Vector3 start;
            public string label;
            public string suggestion;
            public Rect support;
            public int height;
            public bool chair;
            public Pack pack;
            public Vector2Int anchor;
            public int[] allowed;

            [NonSerialized] public Vector2Int location;
            [NonSerialized] public int zone;
            [NonSerialized] public bool inBasket;
            [NonSerialized] public RectInt ink;
            [NonSerialized] public Vector2Int[] opaque;
            [NonSerialized] public Color32[] pixels;
            [NonSerialized] public int width;
            [NonSerialized] public Vector2Int pivot;
            [NonSerialized] public SpriteRenderer shadow;

            public void Prepare()
            {
                var s = item.sprite;
                pivot = Vector2Int.RoundToInt(s.pivot);
                width = s.texture.width;
                pixels = s.texture.GetPixels32();
                var points = new List<Vector2Int>();
                int l = width, r = -width, t = s.texture.height, b = -t;
                for (int i = 0; i < pixels.Length; i++)
                {
                    if (pixels[i].a == 0)
                        continue;
                    int x = i % width - pivot.x, y = pivot.y - 1 - i / width;
                    points.Add(new Vector2Int(x, y));
                    l = Math.Min(l, x);
                    r = Math.Max(r, x);
                    t = Math.Min(t, y);
                    b = Math.Max(b, y);
                }
                opaque = points.ToArray();
                ink = new RectInt(l, t, r - l + 1, b - t + 1);
            }

            public bool Contains(Vector2Int p)
            {
                var pos = Pixel(item.transform.position);
                int x = p.x - pos.x + pivot.x, y = pos.y + pivot.y - p.y - 1;
                return x >= 0 && x < width && y >= 0 && y * width + x < pixels.Length && pixels[y * width + x].a >= 64;
            }
        }

        private struct Placement : IDropPlan
        {
            public Vector2Int location;
            public int zone;
            public int basketSlot;
            public WarmOakGrid.Result verdict;
            public bool Accepted => verdict == WarmOakGrid.Result.Ready;
        }
    }
}
