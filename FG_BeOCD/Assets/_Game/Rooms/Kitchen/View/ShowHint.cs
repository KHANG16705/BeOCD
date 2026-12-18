// Vẽ vị trí thả dự kiến và hiện hướng dẫn khi kéo.
using UnityEngine;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        void Ghost(int i, Spot p, bool ok)
        {
            Color tint = ok ? new Color(.75f, 1, .83f, .94f) : new Color(1, .39f, .36f, .88f);
            if (Ceramic(Grid.fit[i]) && (plan.open != 0 || p.s == Surface.Basket))
            {
                var s = Normal(i);
                float scale = 86f / Mathf.Max(s.texture.width, s.texture.height);
                int w = Mathf.RoundToInt(s.texture.width * scale), h = Mathf.RoundToInt(s.texture.height * scale);
                ui.Image(new Rect(cursor.x - w / 2, cursor.y - h / 2, w, h), s, tint);
                return;
            }
            if (p.s == Surface.Basket || plan.open != 0)
            {
                var t = props[i].texture;
                ui.Image(new Rect(cursor.x - t.width / 2, cursor.y - t.height / 2, t.width, t.height), props[i], tint);
                return;
            }
            RoomMarker(ui, i, p, ok);
            ui.Image(RoomRect(i, p), props[i], tint);
        }

        void RoomMarker(RoomCanvas canvas, int i, Spot p, bool ok)
        {
            int c = ok ? 0x54e9a7 : 0xff5549;
            int a = Grid.size[i].x / 2, b = Grid.size[i].y / 2;
            var center = p.Pixel;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                for (int u = -a; u <= a; u += 2)
                {
                    canvas.Fill(new Rect(center.x + u - b * sign, center.y + (u + b * sign) / 2, 3, 2), c);
                }
                for (int v = -b; v <= b; v += 2)
                {
                    canvas.Fill(new Rect(center.x + a * sign - v, center.y + (v + a * sign) / 2, 3, 2), c);
                }
            }
        }

        void ItemGuide(int i)
        {
            var dest = Grid.example[i].s;
            int owner = KitchenGrid.Owner(dest);
            string suggestion = owner > 0 ? Titles[owner] : Grid.names[(int)dest];
            var s = Normal(i);
            var card = Focus ? new Rect(1038, 534, 232, 78) : new Rect(40, 234, 204, 212);
            ui.Card(card, 0x34333e, 0x766353);
            var art = Focus ? new Rect(card.x + 6, card.y + 6, 62, 66) : new Rect(card.x + 8, card.y + 8, 188, 128);
            ui.Fill(art, 0x39504d);
            float scale = Mathf.Min(4f, (art.width - 10) / s.texture.width, (art.height - 10) / s.texture.height);
            int w = Mathf.RoundToInt(s.texture.width * scale), h = Mathf.RoundToInt(s.texture.height * scale);
            ui.Image(new Rect(art.center.x - w / 2, art.center.y - h / 2, w, h), s);
            float x = Focus ? art.xMax : card.x, y = Focus ? card.y + 9 : art.yMax + 6;
            ui.Label(new Rect(x, y, card.xMax - x, 30), Grid.labels[i], Focus ? 15 : 18, Light);
            ui.Label(new Rect(x, y + 30, card.xMax - x, 24), suggestion, 13, Good);
        }

        private void DrawHint()
        {
            string hint = Bag.Collecting ? "Bấm từng món để gom vào giỏ" :
                Focus ? "Kéo vào đúng ngăn   ·   Bấm món trong ngăn để cho vào giỏ   ·   Bấm ngoài để đóng" :
                "Bấm vào tủ hoặc ngăn kéo để mở   ·   Giữ và kéo món đồ để xếp";
            if (FittedView && !Bag.Collecting)
                hint = View == 2 ? "Bát và cốc ở trên   ·   Đĩa lớn bên trái, đĩa nhỏ bên phải" : "Mỗi rãnh muỗng hoặc nĩa xếp lồng được hai chiếc";
            if (hover >= 0 && Held < 0 && Selected < 0 && hotDoor == 0)
                ItemGuide(hover);
            if (hover >= 0)
                hint = Grid.labels[hover] + (Grid.Covered(hover) ? "   ·   Nhấc món trên trước" : "");
            if (Selected >= 0)
                hint = Grid.labels[Selected] + "   ·   Bấm nơi muốn đặt hoặc bấm lại để hủy";
            if (hotDoor > 0)
                hint = (View == hotDoor ? "Đóng   ·   " : "Mở   ·   ") + Titles[hotDoor];
            if (Gather.Contains(cursor))
                hint = Bag.Collecting ? "Dừng gom" : "Gom đồ vào giỏ";
            if (Basket.Contains(cursor))
                hint = Bag.Visible ? "Đóng giỏ" : "Mở giỏ";
            if (Message != null)
                hint = Message;
            if (moving)
            {
                hint = DragHint();
                Ghost(Held, plan.p, plan.error == null);
            }
            if (drag.Active || Message != null)
                hint = drag.Caption(!moving && drag.Active ? null : hint);
            ui.Label(new Rect(200, 675, 880, 30), hint, 16, moving && plan.error != null ? Bad : 0xffead0);
        }
    }
}
