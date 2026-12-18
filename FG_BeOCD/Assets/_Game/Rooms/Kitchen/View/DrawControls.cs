// Vẽ giỏ, nút điều khiển và tiến độ của bếp.
using System;
using UnityEngine;
using BeOCD.Carry;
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
            BasketUI.DrawGatherButton(ui, Bag, cursor);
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
                layers.Add((BasketUI.Panel, null, -1));
                int targetSlot = moving && !Tracking && plan.p.s == Surface.Basket ? plan.slot : -1;
                BasketUI.DrawPanel(ui, Bag, id =>
                {
                    int idx = Array.IndexOf(Grid.ids, id);
                    if (idx < 0)
                        return default;
                    return new BasketUI.SlotView(Normal(idx), Utensil(idx) ? Grid.labels[idx] : null, idx == Selected, Hidden(idx));
                }, targetSlot, (k, r) =>
                {
                    int idx = Array.IndexOf(Grid.ids, Bag[k]);
                    if (idx >= 0)
                        Register(idx, r, null);
                });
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
