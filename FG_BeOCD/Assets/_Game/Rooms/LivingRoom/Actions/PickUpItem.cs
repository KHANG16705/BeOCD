// Chọn món dưới chuột, nhận biết ngăn kéo và xoay sách khi kéo.
using System;
using UnityEngine;
using BeOCD.Carry;
using P = UnityEngine.Vector2Int;
using static BeOCD.LivingRoom.LivingLayout;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingDemo
    {
        public RectInt Bounds(int i) => Bounds(props[i]);

        static RectInt Bounds(SpriteRenderer r)
        {
            var s = r.sprite;
            P p = Pixel(r.transform.position);
            return new RectInt(p.x - Mathf.RoundToInt(r.flipX ? s.rect.width - s.pivot.x : s.pivot.x), p.y - Mathf.RoundToInt(s.rect.height - s.pivot.y),
                (int)s.rect.width, (int)s.rect.height);
        }

        static bool Opaque(SpriteRenderer r, P p)
        {
            if (!r.enabled || !r.sprite)
                return false;
            var b = Bounds(r);
            if (!b.Contains(p))
                return false;
            return r.sprite.texture.GetPixel(r.flipX ? b.xMax - 1 - p.x : p.x - b.x, b.yMax - 1 - p.y).a > .2f;
        }

        public int Pick(P p)
        {
            int slot = BasketUI.SlotAt(Grid.Bag, p);
            if (slot >= 0)
                return Grid.Index(Grid.Bag[slot]);
            if (BasketUI.OverPanel(Grid.Bag, p))
                return -1;
            int best = -1, order = -1;
            for (int i = 0; i < props.Length; i++)
            {
                var r = props[i];
                if (!r.enabled || r.sortingOrder <= order)
                    continue;
                if (!Opaque(r, p))
                    continue;
                order = r.sortingOrder;
                best = i;
            }
            if (best < 0)
                return -1;
            // Resolve the same occluders as the renderer. The basket rim itself selects the basket.
            foreach (var layer in furniture)
            {
                if (layer.sortingOrder > order && Opaque(layer, p))
                {
                    if (layer == rim)
                    {
                        best = Grid.stand;
                        order = layer.sortingOrder;
                    }
                    else
                        return -1;
                }
            }
            return best;
        }

        static bool Face(P p, int d, bool open)
        {
            P delta = p - Handle(d, open);
            return Math.Abs(delta.x) <= 25 && Math.Abs(delta.y + delta.x * .5f) <= 9;
        }

        int HoverDrawer(P p, int picked)
        {
            if (BasketUI.OverPanel(Grid.Bag, p))
                return -1;
            if (Grid.Open >= 0 && Face(p, Grid.Open, true) && (picked < 0 || !Drawer(Grid.Items[picked].surface) ||
                (p - Handle(Grid.Open, true)).sqrMagnitude < 36))
                return Grid.Open;
            if (picked >= 0)
                return -1;
            for (int d = 0; d < 4; d++)
            {
                if (Face(p, d, false))
                    return d;
            }
            return -1;
        }

        void Press(P p)
        {
            if (BasketUI.OverGather(p))
            {
                ToggleGather();
                return;
            }
            int i = Pick(p);
            if (i < 0 && BasketUI.OverPanel(Grid.Bag, p))
                return;
            if (Grid.Open >= 0 && Face(p, Grid.Open, true) && (i < 0 || !Drawer(Grid.Items[i].surface) ||
                (p - Handle(Grid.Open, true)).sqrMagnitude < 36))
            {
                ToggleDrawer(Grid.Open);
                return;
            }
            if (i < 0)
            {
                for (int d = 0; d < 4; d++)
                {
                    if (Face(p, d, false))
                    {
                        ToggleDrawer(d);
                        return;
                    }
                }
                return;
            }
            Drag.Identify(i);
            until = 0;
            var q = Grid.Items[i];
            if (Grid.Bag.Collecting && q.surface != Surface.Bag)
            {
                var plan = Grid.Store(i);
                if (plan.Accepted)
                {
                    Commit(i, plan);
                    BeOCD.DragDrop.RoomDragInput.NotifyPick(Grid.ids[i]);
                }
                else
                    Note("Giỏ đầy hoặc cần lấy đồ bên trong ra trước");
                return;
            }
            manual = null;
            Drag.Begin(i, q.surface == Surface.Bag ? p + new P(0, 6) : q.Pixel);
        }

        // Chuột phải đảo hướng so với tư thế đang xem trước.
        private void DragItem(bool rotate)
        {
            int i = Drag.Item;
            if (rotate && Grid.Book(i))
            {
                var predicted = Grid.Resolve(i, Drag.Point, Drag.Offset, manual);
                manual = !(manual ?? ((predicted.next ?? Grid.Items)[i].pose == "flat"));
            }
            Drag.Step(rotate);
            if (!Drag.Active)
                tips.Dismiss("living_book");
            else if (Drag.Moving && Grid.Book(i))
                tips.ShowOnce("living_book", 3.8f,
                    new KeyHint("Chuột phải", "Xoay sách"),
                    new KeyHint("Esc", "Hủy kéo"));
        }
    }
}
