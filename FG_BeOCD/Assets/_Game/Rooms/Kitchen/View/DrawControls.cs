// Vẽ giỏ, nút điều khiển và tiến độ của bếp.
using System;
using UnityEngine;
using BeOCD.DragDrop;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        void Button(Rect r, string t, bool on = false)
        {
            ui.Card(r, on ? Light : r.Contains(cursor) ? 0x504957 : 0x393844, on ? 0xc88040 : 0x625a64);
            ui.Label(r, t, 15, on ? 0x45261f : 0xffefdc);
        }

        void DrawBag()
        {
            ui.Card(Panel, 0x363440, 0x796258);
            ui.Label(new Rect(1038, 151, 232, 35), "GIỎ ĐỒ    " + Bag.Count + "/6", 16, Light);
            for (int k = 0; k < 6; k++)
            {
                var r = Slot(k);
                ui.Card(r, 0x364948, moving && !Tracking && plan.slot == k && plan.p.s == Surface.Basket ? Light : 0x698273);
                ui.Label(new Rect(r.x + 2, r.y + 2, 18, 18), (k + 1).ToString(), 12, Good);
                int i = Array.IndexOf(Grid.ids, Bag[k]);
                if (i < 0 || Hidden(i))
                    continue;
                if (i == Selected)
                    ui.Card(r, 0x705449, Light);
                var s = Normal(i);
                ui.Image(BagIcon(i, s, r), s);
                if (Utensil(i))
                    ui.Label(new Rect(r.x, r.yMax - 24, r.width, 20), Grid.labels[i], 13, 0xffefdc);
                Register(i, r, null);
            }
        }

        public bool Sorted(int i)
        {
            var s = Grid.current[i].s;
            if (s == Surface.Basket || s == Surface.BoxA || s == Surface.BoxB)
                return false;
            if (Owner(Grid.example[i].s) > 0)
                return Owner(s) == Owner(Grid.example[i].s) && Allowed(i, s);
            return s == Grid.example[i].s || Owner(s) > 0 && Allowed(i, s);
        }

        void Controls()
        {
            Button(Reset, "Chơi lại");
            Button(Gather, "", Bag.Collecting);
            Button(Basket, "", Bag.Visible);
            ui.Label(new Rect(Gather.x, Gather.yMax + 3, Gather.width, 22), Bag.Collecting ? "Dừng [G]" : "Gom [G]", 13, Light);
            ui.Label(new Rect(Basket.x, Basket.yMax + 3, Basket.width, 22), "Giỏ [B]", 13, Light);
            int c = Bag.Collecting ? 0x422c29 : Light;
            for (int k = 0; k < 3; k++)
            {
                ui.Fill(new Rect(56 + 16 * k, 626, 8, 8), c);
                ui.Fill(new Rect(58 + 16 * k, 639, 4, 6), c);
                ui.Fill(new Rect(56 + 16 * k, 645, 8, 2), c);
                ui.Fill(new Rect(58 + 16 * k, 647, 4, 2), c);
            }
            ui.Fill(new Rect(54, 653, 44, 4), c);
            c = Bag.Visible ? 0x422c29 : Light;
            ui.Card(new Rect(137, 636, 33, 20), 0x785044, c);
            ui.Fill(new Rect(135, 634, 37, 4), c);
            for (int k = 0; k < 9; k++)
            {
                ui.Fill(new Rect(144 + k, 634 - k, 20 - k * 2, 2), c);
            }
            ui.Label(new Rect(171, 622, 36, 42), Bag.Count + "/6", 14, c);
        }

        public void Draw()
        {
            ui.Begin();
            layers.Clear();
            order.Clear();
            Array.Clear(hits, 0, hits.Length);
            for (int i = 0; i < Count; i++)
            {
                if (!Hidden(i) && Grid.Active(Grid.current[i].s))
                    order.Add(i);
            }
            order.Sort((a, b) => Depth(Grid.current[a]) == Depth(Grid.current[b]) ? a.CompareTo(b) : Depth(Grid.current[a]).CompareTo(Depth(Grid.current[b])));
            Room();
            if (Focus)
                Zoom();
            if (Grid.Blocker >= 0 && Message != null && Message.StartsWith("Bị chắn"))
            {
                int blocked = Grid.Blocker;
                if (!Focus || !Detail.Overlaps(hits[blocked]))
                    ui.Image(hits[blocked], props[blocked], new Color(1, .38f, .34f, .95f));
            }
            if (hotDoor > 0)
                Highlight(hotDoor);
            ui.Fill(new Rect(34, 14, 4, 34), Good);
            ui.Label(new Rect(45, 10, 134, 26), "PHÒNG BẾP", 18, Light);
            ui.Label(new Rect(46, 35, 134, 14), "SỒI  &  XANH RÊU", 11, Good);
            Controls();
            if (Bag.Visible)
            {
                layers.Add((Panel, null, -1));
                DrawBag();
            }
            if (ShowGroupScore)
            {
                int done = 0, total = 0, loose = 0;
                for (int i = 0; i < Count; i++)
                {
                    if (Owner(Grid.initial[i].s) == 0)
                        loose++;
                }
                for (int i = 0; i < Count; i++)
                {
                    if (Sorted(i))
                    {
                        total++;
                        if (Owner(Grid.initial[i].s) == 0)
                            done++;
                    }
                }
                ui.Label(new Rect(987, 619, 265, 34), "Đúng nhóm   " + done + "/" + loose + "    ·    Tổng   " + total + "/" + Count, 15, total == Count ? Good : Light);
                ui.Fill(new Rect(1017, 658, 212, 4), 0x504958);
                ui.Fill(new Rect(1017, 658, 212 * total / Count, 4), Good);
            }
            if (Tracking)
            {
                ui.End();
                return;
            }
            if (dragLayer != null)
            {
                dragLayer.Begin();
                dragLayer.End();
            }
            DrawHint();
            ui.End();
        }

        void Tell(string s)
        {
            Message = s;
            until = Time.unscaledTime + RoomDrag<int, Plan>.CaptionSeconds;
        }
    }
}
