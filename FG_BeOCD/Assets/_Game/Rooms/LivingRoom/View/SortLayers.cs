// Xếp thứ tự hiển thị và cập nhật hình sau khi đồ thay đổi vị trí.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.LivingRoom.LivingLayout;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingDemo
    {
        int Order(Spot p, Spot[] a)
        {
            int depth = p.u + p.v;
            if (Shelf(p.surface))
                return 80 + 100 * (p.surface - Surface.Bottom) + p.v / 2 + p.z - Height(p.surface);
            if (p.surface == Surface.Crown)
                return 521 + p.z - 180 + p.v / 4;
            if (Drawer(p.surface))
                return 720 + p.u + (p.v - DrawerV(Grid.Open));
            if (p.surface == Surface.Tray)
                return Order(a[Grid.tray], a) + 1 + p.v - a[Grid.tray].v + 25;
            if (p.surface == Surface.Stand)
                return Order(a[Grid.stand], a) + 1;
            return p.surface switch
            {
                Surface.Wall => 525,
                Surface.Cubby => 510,
                Surface.TV => 540 + p.v / 3,
                Surface.Under => 1110 + p.v / 2,
                Surface.Table => 1310 + depth / 2 + p.z,
                Surface.Seat => 1720 + depth / 2,
                Surface.End => 2410 + depth / 2 + p.z,
                Surface.Sill => 510,
                _ => p.u > 290 || p.v > 435 ? 3000 + depth + p.z :
                    p.u > 166 && p.v > 330 ? 2150 + depth / 4 + p.z :
                    p.u > 165 && p.v >= 145 ? 1570 + depth / 6 + p.z : 900 + depth / 4 + p.z
            };
        }

        void Render(bool initial)
        {
            bool moving = !initial && Drag.Moving;
            var a = moving && Drag.Preview.Accepted ? Drag.Preview.next : Grid.Items;
            for (int d = 0; d < 4; d++)
            {
                drawers[d].enabled = lips[d].enabled = Grid.Open == d;
            }
            for (int i = 0; i < a.Length; i++)
            {
                var r = props[i];
                var q = a[i];
                bool picked = moving && i == Drag.Item;
                bool bad = picked && !Drag.Preview.Accepted;
                if (bad && Grid.Book(i) && manual.HasValue)
                    q.pose = manual.Value ? "flat" : "upright";
                bool visible = Grid.Visible(q);
                r.enabled = visible || bad;
                if (!r.enabled)
                    continue;
                r.sprite = art[q.SpriteName(Grid.ids[i])];
                r.flipX = !bad && Shelf(q.surface) && Grid.ids[i] == "DinoGreen";
                P pixel = bad ? Drag.Point + Drag.Offset : q.Pixel;
                if (!initial && !picked && Grid.Book(i) && (Shelf(q.surface) || q.surface == Surface.Crown))
                {
                    var old = Pixel(r.transform.position);
                    float distance = Vector2.Distance(old, pixel);
                    if (distance <= 40 && distance > 0)
                        pixel = P.RoundToInt(Vector2.MoveTowards(old, pixel, Math.Max(1, Time.unscaledDeltaTime * 95)));
                }
                r.transform.position = World(pixel);
                r.sortingOrder = bad ? 5000 : Order(q, a);
                r.color = bad ? new Color(1, .45f, .42f, .86f) : picked ? new Color(.73f, 1, .84f, .94f) :
                    (!initial && !moving && hover == i ? ItemGuideUI.HoverTint : Color.white);
            }
            var holder = props[Grid.stand];
            rim.enabled = holder.enabled;
            rim.transform.position = holder.transform.position;
            rim.sortingOrder = holder.sortingOrder + 2;
        }
    }
}
