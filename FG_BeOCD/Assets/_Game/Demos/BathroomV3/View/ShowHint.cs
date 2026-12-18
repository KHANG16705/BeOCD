// Hiện tên món, hướng dẫn và vị trí thả dự kiến.
using UnityEngine;
using BeOCD.BathV2;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        private void DrawHint()
        {
            string hint = View == 0 ? "Kéo đồ để xếp   ·   Nhấn G rồi bấm từng món để gom vào giỏ" :
                "Kéo từ giỏ lên kệ   ·   Bấm để lấy xuống   ·   Esc về phòng";
            if (Bag.Collecting)
                hint = "Đang gom   ·   Bấm món muốn nhặt   ·   Shift để nhặt đồ bị che";
            else if (View == 0 && Bag.Visible)
                hint = "Kéo món ra sàn hoặc chọn tủ để cất đồ";
            if (hover >= 0)
            {
                hint = labels[hover];
                if (Grid.row[hover] == Room && Bag.Collecting)
                    hint += IsPortable(hover) ? "   ·   Bấm để gom" : "   ·   Chỉ kéo trong phòng";
                else if (Grid.row[hover] == 0)
                    hint += close[hover] ? (Grid.personal[hover] ? "   ·   Tủ gương" : "   ·   Tủ lavabo") : "   ·   Dùng ngoài phòng";
            }
            if (Selected >= 0)
                hint = labels[Selected] + (View == 0 ? "   ·   Chọn tủ hoặc kéo từ giỏ ra sàn" : "   ·   Bấm lên kệ để đặt   ·   Esc để hủy");
            if (Message != null)
                hint = Message;
            if (Held >= 0 && moved)
            {
                int row = pending.row;
                hint = labels[Held] + "    ·    " + (pending.error ?? (Projecting ? BathGrid.Labels[(int)pending.spot.zone] :
                    row == 0 ? "Giỏ đồ" : row == ToMirror ? "Mở tủ gương" : row == ToVanity ? "Mở tủ lavabo" :
                    row % 2 == 1 ? "Kệ trên" : "Kệ dưới"));
                if (!Projecting)
                {
                    var s = close[Held] ? close[Held] : props[Held];
                    bool shelf = row >= 1 && row <= 4;
                    int x = shelf ? pending.x : cursor.x;
                    int y = shelf ? BathGrid.Level(row) : cursor.y + s.texture.height / 2;
                    canvas.Fill(new Rect(x - s.texture.width / 2, y - 2, s.texture.width, 3), pending.error == null ? Mint : Red);
                    canvas.Image(new Rect(x - s.texture.width / 2, y - s.texture.height + 2, s.texture.width, s.texture.height), s);
                }
            }
            if (View != 0 && Selected >= 0 && Grid.row[Selected] == Room)
            {
                var icon = close[Selected];
                canvas.Image(new Rect(178 - icon.texture.width / 2, 510 - icon.texture.height / 2, icon.texture.width, icon.texture.height), icon);
            }
            if (View == 0 && hover >= 0 && Grid.row[hover] == Room && close[hover] && !Bag.Collecting && Held < 0 && Message == null)
                hint = labels[hover] + "   ·   Kéo đến cánh tủ hoặc nhấn G để gom";
            if (drag.Active || Message != null)
                hint = drag.Caption(!moved && drag.Active ? null : hint);
            int hintY = Bag.Visible ? 568 : 620;
            if (Bag.Visible && View == 0)
                canvas.Fill(new Rect(306, 574, 668, 16), 0x282734);
            canvas.Label(new Rect(306, hintY, 668, 26), hint, 15, moved && pending.error != null ? Red : Bag.Collecting ? Mint : 0xffefcf);
            if (Bag.Collecting && hover >= 0 && Grid.row[hover] == Room && !moved)
            {
                // A small pickup indicator follows the pointer without covering the item.
                int x = cursor.x + 13, y = cursor.y + 8;
                canvas.Card(new Rect(x, y, 16, 16), 0x282734, IsPortable(hover) ? Mint : Red);
                canvas.Fill(new Rect(x + 4, y + 7, 8, 2), IsPortable(hover) ? Mint : Red);
                if (IsPortable(hover))
                    canvas.Fill(new Rect(x + 7, y + 4, 2, 8), Mint);
            }
        }
    }
}
