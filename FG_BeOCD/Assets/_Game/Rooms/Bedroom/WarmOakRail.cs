// Kéo áo trên thanh treo. Pick chọn áo, Resolve tìm chỗ chèn, Commit đổi thứ tự.
using System;
using BeOCD.DragDrop;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.WarmOak
{
    // Positions along the diagonal rod are independent of floor and shelf storage.
    [Serializable]
    public sealed class WarmOakRail
    {
        public P origin, pitch;
        public SpriteRenderer[] shirts;
        public SpriteRenderer lining;
        public string[] labels;
        public int[] initial;

        struct Insertion : IDropPlan
        {
            public int slot;
            public bool Accepted => slot >= 0;
        }

        RoomDrag<int, Insertion> drag;
        // Each atlas uses the original, partially occluded silhouettes from
        // the eight hooks, plus the fully exposed front shirt while held.
        const int Width = 32, Height = 68, PivotX = 16, PivotY = 62;
        Sprite[,] frames;
        int[] order;
        public bool Active => drag?.Active == true;
        public int ShirtAt(int slot) => order[slot];
        public Sprite FrontSprite(int shirtId) => frames != null && shirtId >= 0 && shirtId < shirts.Length ? frames[shirtId, shirts.Length] : null;
        public Sprite SlotSprite(int slot) => frames != null && order != null && slot >= 0 && slot < order.Length ? frames[order[slot], slot] : null;
        public P Hook(int slot) => origin + pitch * slot;
        public Rect ShirtRect(int slot)
        {
            var h = Hook(slot);
            return new Rect(h.x - PivotX, h.y + PivotY - Height, Width, Height);
        }
        public static int Order(int slot) => 210 - slot;
        public string Caption => drag?.Caption(Active ? "Kéo dọc thanh để chen áo" : null);

        internal void Prepare()
        {
            frames = new Sprite[shirts.Length, shirts.Length + 1];
            for (int i = 0; i < shirts.Length; i++)
            {
                var sheet = shirts[i].sprite.texture;
                for (int slot = 0; slot <= shirts.Length; slot++)
                {
                    frames[i, slot] = Sprite.Create(sheet, new Rect(slot * Width, 0, Width, Height),
                                            new Vector2(PivotX / (float)Width, PivotY / (float)Height), 128, 0, SpriteMeshType.FullRect);
                }
                shirts[i].enabled = true;
            }
            lining.enabled = true;
            drag = new RoomDrag<int, Insertion>(WarmOakDemo.Pixel, Resolve, Commit,
                restore: _ => Draw(), itemName: slot => labels[order[slot]], itemId: _ => "Shirt");
        }

        internal void Dispose()
        {
            if (frames != null)
            foreach (var sprite in frames)
            {
                UnityEngine.Object.Destroy(sprite);
            }
        }

        internal void Reset()
        {
            Cancel();
            order = (int[])initial.Clone();
            Draw();
        }

        internal bool Read(Camera camera) => drag.Read(camera);
        internal void Cancel() => drag?.Cancel();

        public int PickSlot(P point)
        {
            if (order == null || frames == null)
                return -1;
            // The left sleeve covers part of its neighbour. Pick the foremost ink.
            for (int slot = 0; slot < order.Length; slot++)
            {
                var local = point - Hook(slot);
                int x = local.x + PivotX, y = PivotY - 1 - local.y;
                if (x < 0 || y < 0 || x >= Width || y >= Height ||
                    frames[order[slot], slot].texture.GetPixel(slot * Width + x, y).a < .25f)
                    continue;
                return slot;
            }
            return -1;
        }

        public void SetHover(int slot)
        {
            if (Active || shirts == null || order == null)
                return;
            for (int i = 0; i < order.Length; i++)
            {
                shirts[order[i]].color = i == slot ? ItemGuideUI.HoverTint : Color.white;
            }
        }

        internal bool Pick(P point)
        {
            int slot = PickSlot(point);
            if (slot < 0)
                return false;
            drag.Begin(slot, Hook(slot));
            return true;
        }

        Insertion Resolve(int source, P pointer)
        {
            var hook = pointer + drag.Offset;
            int slot = Mathf.Clamp(Mathf.RoundToInt((hook.x - origin.x) / (float)pitch.x), 0, order.Length - 1);
            // Allow a horizontal mouse sweep as well as following the slanted rod.
            var delta = hook - Hook(slot);
            bool inside = Mathf.Abs(delta.x) <= 12 && Mathf.Abs(delta.y) <= 40 &&
                pointer.y + pointer.x * .5f >= origin.y + origin.x * .5f - 9 &&
                pointer.y + pointer.x * .5f <= origin.y + origin.x * .5f + 56;
            return new Insertion { slot = inside ? slot : -1 };
        }

        internal void Step()
        {
            if (drag.Step() && drag.Active && drag.Moving)
                Draw(drag.Item, drag.Preview.slot);
        }

        void Commit(int from, Insertion plan)
        {
            int to = plan.slot, shirt = order[from];
            if (to > from)
                Array.Copy(order, from + 1, order, from, to - from);
            if (to < from)
                Array.Copy(order, to, order, to + 1, from - to);
            order[to] = shirt;
            Draw();
        }

        // Preview only moves renderers. Cancel and rejected drops reuse the original order.
        void Draw(int from = -1, int to = -1)
        {
            for (int i = 0; i < order.Length; i++)
            {
                bool moving = i == from;
                int slot = i;
                if (to >= 0)
                {
                    if (moving)
                        slot = to;
                    else if (i > from && i <= to)
                        slot--;
                    else if (i < from && i >= to)
                        slot++;
                }
                var point = Hook(slot);
                if (moving)
                    point = to < 0 ? drag.Point + drag.Offset : point + new P(0, -5);
                var r = shirts[order[i]];
                r.sprite = frames[order[i], moving ? shirts.Length : slot];
                r.transform.position = WarmOakDemo.World(point.x, point.y);
                r.sortingOrder = moving ? 3000 : Order(slot);
                r.color = moving && to < 0 ? new Color(1f, .63f, .56f, .8f) : Color.white;
            }
        }
    }
}
