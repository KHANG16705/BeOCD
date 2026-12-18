// Paint chọn giao diện theo trạng thái của Nhà 01.
using UnityEngine;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        const int Paper = 0xffebca, Honey = 0xffcb76, Moss = 0x90cbb3, Dark = 0x31252c, Border = 0x60372b;
        static readonly Rect ScreenRect = new Rect(0, 0, 1280, 720);
        void Shade(float r, float g, float b, float a) =>
            ui.Tile(ScreenRect, Texture2D.whiteTexture, Full, new Color(r, g, b, a));

        void Button(Rect r, string id, string text, int color = 0x433d48, int size = 18)
        {
            bool hover = r.Contains(mouse);
            buttons.Add((r, id));
            ui.Fill(new Rect(r.x, r.y + 4, r.width, r.height), 0x211920);
            ui.Card(r, hover ? 0xffe0a2 : color, hover ? Paper : Border);
            if (text.Length > 0)
                ui.Label(r, text, size, hover || color == Honey || color == Moss ? Dark : Paper);
        }

        void Paint()
        {
            switch (State)
            {
                case Phase.Menu:
                case Phase.Order:
                case Phase.Choose:
                case Phase.Guide:
                    Menu();
                    break;
                case Phase.Hall:
                case Phase.Door:
                    DrawHall();
                    if (State == Phase.Hall)
                        HallBar();
                    break;
                case Phase.Stairs:
                    DrawStairs();
                    break;
                case Phase.Intro:
                case Phase.Outro:
                case Phase.Exit:
                    Family();
                    if (State != Phase.Exit)
                        Dialogue();
                    break;
                case Phase.Done:
                    Result();
                    break;
                default:
                    DrawRoom();
                    break;
            }
        }

        void HallBar()
        {
            ui.Label(new Rect(15, 17, 180, 24), "N H À   0 1", 15, Honey);
            ui.Label(new Rect(15, 44, 180, 43), Floor == 0 ? "Tầng trệt" : "Tầng trên", 25, Paper);
            ui.Label(new Rect(1065, 17, 200, 24), "Đ Ã   D Ọ N", 15, Honey);
            ui.Label(new Rect(1065, 44, 200, 43), Completed + " / 4 phòng", 24, Paper);
            for (int i = 2 * Floor; i < 2 * Floor + 2; i++)
            {
                bool done = visits[i]?.Done == true;
                Button(labels[i], roomID[i], names[i] + (done ? "  ✓" : ""), done ? Moss : Dark, 16);
            }
            Button(new Rect(24, 646, 132, 46), "menu", "Menu");
            Button(new Rect(1080, 642, 176, 50), "stairs", Floor == 0 ? "Lên tầng" : "Xuống trệt", Honey);
            ui.Label(new Rect(180, 682, 920, 32), "Bấm sàn để đi   ·   Bấm cửa để vào phòng   ·   WASD di chuyển   ·   E tương tác", 15, Paper);
        }

        void RoomBar()
        {
            bool done = Current.Done;
            Button(new Rect(222, 14, 157, 40), "back", done ? "Xong  ›  Ra sảnh" : "‹  Ra sảnh", done ? Moss : Dark, 16);
            Rect area = new Rect(892, 14, 213, 40);
            ui.Card(area, done ? Moss : Dark, Border);
            string status = done ? (Completed == 4 ? "4/4   ·   Bàn giao nhà" : "Đã dọn xong") :
                "Còn " + Current.Remaining + " món  ·  Gợi ý";
            ui.Label(area, status, 16, done ? Dark : Paper);
            if (!done && !Current.Busy && area.Contains(mouse))
            {
                int count = Mathf.Min(4, Current.left.Count);
                var hint = Current.left.GetRange(0, count);
                if (index == 2)
                    hint.Add("Đồ để sàn cần ra khỏi lối vào.");
                if (Current.left.Count > count)
                    hint.Add("… và " + (Current.left.Count - count) + " món");
                var box = new Rect(862, 60, 272, 28 * hint.Count + 16);
                ui.Card(box, Dark, Honey);
                ui.Label(box, string.Join("\n", hint), 16, Paper);
            }
        }
    }
}
