// Nhận diện tay nắm và mở đúng tủ hoặc ngăn kéo.
using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        public static P Handle(int n)
        {
            if (n == 7)
                return new Spot(Surface.Floor, 116, 64, 46).Pixel;
            return n < 4 ? new Spot(Surface.Floor, n == 3 ? 246 : 111 + 70 * (n - 1), 34, 185).Pixel :
                new Spot(Surface.Floor, 246, 64, 74 - 27 * (n - 4)).Pixel;
        }

        int Door(P p)
        {
            if (Focus && (FittedView ? FitArea : Detail).Contains(p))
                return 0;
            for (int n = 1; n <= 6; n++)
            {
                var delta = p - Handle(n);
                if (Math.Abs(delta.x) < (n < 3 ? 35 : n == 3 ? 30 : 29) && Math.Abs(delta.y - delta.x * .5f) < (n <= 3 ? 31 : 13))
                    return n;
            }
            if (View >= 4 && View <= 6 && On("Lip" + (View - 3), p))
                return View;
            if (View >= 1 && View <= 3 && On("Upper" + View, p))
                return View;
            return On(View == 7 ? "SinkOpen" : "SinkClosed", p) ? 7 : 0;
        }

        void Highlight(int n)
        {
            var p = Handle(n);
            int a = n < 3 ? 35 : n == 3 ? 30 : n == 7 ? 39 : 29, b = n < 4 ? 31 : n == 7 ? 39 : 13;
            for (int k = -1; k <= 1; k += 2)
            {
                ui.Fill(new Rect(p.x + k * a, p.y + k * a / 2 - b, 2, b * 2), Light);
                for (int x = -a; x < a; x += 2)
                {
                    ui.Fill(new Rect(p.x + x, p.y + x / 2 + k * b, 2, 2), Light);
                }
            }
        }

        bool OpenDoor(int n)
        {
            if (!Grid.Show(n))
            {
                Tell("Bị chắn bởi " + Grid.labels[Grid.Blocker]);
                return false;
            }
            large = false;
            cachedItem = -1;
            if (Focus)
            {
                focusTime = Time.unscaledTime;
                Bag.SetCollecting(false);
                Bag.SetVisible(true);
                if (View == 2)
                    tips.ShowOnce("kitchen_dishes", 4.5f,
                        new KeyHint("Bát và cốc ở trên  ·  Đĩa lớn bên trái, đĩa nhỏ bên phải"),
                        new KeyHint("Esc", "Đóng"));
                else if (View == 4)
                    tips.ShowOnce("kitchen_cutlery", 4.5f,
                        new KeyHint("Mỗi rãnh muỗng hoặc nĩa xếp lồng được hai chiếc"),
                        new KeyHint("Esc", "Đóng"));
                else
                    tips.ShowOnce("kitchen_cabinet", 4.2f,
                        new KeyHint("Kéo", "Xếp vào ngăn"),
                        new KeyHint("Bấm", "Cho vào giỏ"),
                        new KeyHint("Esc", "Đóng"));
            }
            else if (n == 7)
            {
                tips.ShowOnce("kitchen_sink", 3.8f,
                    new KeyHint("Kéo", "Xếp đồ dưới bồn rửa"),
                    new KeyHint("Bấm cửa", "Đóng tủ"));
            }
            else if (n == 0)
            {
                tips.Dismiss();
                if (Bag.Count == 0)
                    Bag.SetVisible(false);
            }
            hover = -1;
            return true;
        }
    }
}
