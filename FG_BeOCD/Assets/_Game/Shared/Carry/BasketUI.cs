// Nút gom [G] duy nhất và bảng giỏ đồ 2x3 bên phải dùng chung cho cả bốn phòng.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.Carry
{
    public static class BasketUI
    {
        public readonly struct SlotView
        {
            public readonly Sprite sprite;
            public readonly string caption;
            public readonly bool selected;
            public readonly bool hidden;

            public SlotView(Sprite sprite, string caption = null, bool selected = false, bool hidden = false)
            {
                this.sprite = sprite;
                this.caption = caption;
                this.selected = selected;
                this.hidden = hidden;
            }
        }

        public static readonly Rect GatherButton = new Rect(32, 616, 122, 52);
        public static readonly Rect Panel = new Rect(1062, 146, 208, 360);

        const int Light = 0xffd391, Good = 0xb5dfa6, DarkText = 0x422c29;

        public static Rect SlotRect(int index) =>
            new Rect(1070 + (index % 2) * 99, 190 + (index / 2) * 102, 93, 94);

        public static bool OverGather(P point) => GatherButton.Contains(point);

        public static bool OverPanel(CarryBasket bag, P point) =>
            bag != null && bag.Visible && Panel.Contains(point);

        public static int SlotAt(CarryBasket bag, P point)
        {
            if (!OverPanel(bag, point))
                return -1;
            for (int k = 0; k < bag.Capacity; k++)
            {
                if (SlotRect(k).Contains(point))
                    return k;
            }
            return -1;
        }

        public static Rect IconRect(Sprite sprite, Rect slot, bool withCaption = false)
        {
            float sw = sprite.rect.width, sh = sprite.rect.height;
            if (withCaption)
            {
                float scale = Mathf.Min(2f, 62f / Mathf.Max(sw, sh));
                int w = Mathf.RoundToInt(sw * scale), h = Mathf.RoundToInt(sh * scale);
                return new Rect(slot.center.x - w / 2, slot.y + 38 - h / 2, w, h);
            }
            float s = Mathf.Min(2f, 78f / Mathf.Max(sw, sh));
            int width = Mathf.RoundToInt(sw * s), height = Mathf.RoundToInt(sh * s);
            return new Rect(slot.center.x - width / 2, slot.center.y - height / 2, width, height);
        }

        public static void DrawGatherButton(RoomCanvas ui, CarryBasket bag, P cursor)
        {
            if (ui == null || bag == null)
                return;
            bool on = bag.Collecting;
            bool hover = GatherButton.Contains(cursor);
            int fill = on ? Light : hover ? 0x504957 : 0x393844;
            int border = on ? 0xc88040 : bag.Visible ? Light : 0x625a64;
            ui.Card(GatherButton, fill, border);
            ui.Label(new Rect(GatherButton.x, GatherButton.yMax + 3, GatherButton.width, 22),
                on ? "Dừng [G]" : "Gom [G]", 13, Light);

            int c = on ? DarkText : Light;
            for (int k = 0; k < 3; k++)
            {
                ui.Fill(new Rect(48 + 16 * k, 626, 8, 8), c);
                ui.Fill(new Rect(50 + 16 * k, 639, 4, 6), c);
                ui.Fill(new Rect(48 + 16 * k, 645, 8, 2), c);
                ui.Fill(new Rect(50 + 16 * k, 647, 4, 2), c);
            }
            ui.Fill(new Rect(46, 653, 44, 4), c);
            ui.Label(new Rect(96, 618, 52, 48), bag.Count + "/" + bag.Capacity, 15, c);
        }

        public static void DrawPanel(RoomCanvas ui, CarryBasket bag, Func<string, SlotView> describe,
            int highlightSlot = -1, Action<int, Rect> onSlot = null)
        {
            if (ui == null || bag == null || !bag.Visible)
                return;
            ui.Card(Panel, 0x363440, 0x796258);
            ui.Label(new Rect(Panel.x, Panel.y + 5, Panel.width, 32), "GIỎ ĐỒ   " + bag.Count + "/" + bag.Capacity, 16, Light);
            for (int k = 0; k < bag.Capacity; k++)
            {
                var r = SlotRect(k);
                ui.Card(r, 0x364948, highlightSlot == k ? Light : 0x698273);
                ui.Label(new Rect(r.x + 2, r.y + 2, 18, 18), (k + 1).ToString(), 12, Good);
                string id = bag[k];
                if (string.IsNullOrEmpty(id))
                    continue;
                var view = describe(id);
                if (view.hidden || !view.sprite)
                    continue;
                if (view.selected)
                    ui.Card(r, 0x705449, Light);
                bool hasCaption = !string.IsNullOrEmpty(view.caption);
                ui.Image(IconRect(view.sprite, r, hasCaption), view.sprite);
                if (hasCaption)
                    ui.Label(new Rect(r.x, r.yMax - 22, r.width, 18), view.caption, 12, 0xffefdc);
                onSlot?.Invoke(k, r);
            }
        }
    }
}
