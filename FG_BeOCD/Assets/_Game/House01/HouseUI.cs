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
                case Phase.Letter:
                case Phase.Review:
                    if (Current == null) DrawHall();
                    else DrawRoom();
                    if (State == Phase.Letter) DrawLetter();
                    else DrawReview();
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
            HallLetters();
            hallTips.Draw(ui, y: 644f, height: 48f);
        }

        void DrawRoomHints(int count)
        {
            bool pulsedBasket = false, pulsedReturn = false;
            float t = Time.unscaledTime;
            for (int i = 0; i < count && i < Current.hintTargets.Count; i++)
            {
                var target = Current.hintTargets[i];
                switch (target.kind)
                {
                    case HouseVisit.HintKind.RoomItem:
                        ItemGuideUI.DrawSpotlight(ui, target.focusRect, target.spriteRect, target.sprite, target.flipX, t);
                        break;
                    case HouseVisit.HintKind.BasketSlot:
                        ItemGuideUI.DrawFramePulse(ui, target.focusRect, t, Honey);
                        break;
                    case HouseVisit.HintKind.ClosedBasket:
                        if (!pulsedBasket)
                        {
                            ItemGuideUI.DrawFramePulse(ui, target.focusRect, t, Honey);
                            pulsedBasket = true;
                        }
                        break;
                    case HouseVisit.HintKind.ReturnToRoom:
                        if (!pulsedReturn)
                        {
                            ItemGuideUI.DrawFramePulse(ui, target.focusRect, t, Honey);
                            pulsedReturn = true;
                        }
                        break;
                }
            }
        }

        string FirstHintNote(int count)
        {
            for (int i = 0; i < count && i < Current.hintTargets.Count; i++)
            {
                if (!string.IsNullOrEmpty(Current.hintTargets[i].note))
                    return Current.hintTargets[i].note;
            }
            return null;
        }

        void RoomBar()
        {
            bool done = Current.Done;
            if (done)
                roomHintUntil = 0;
            Rect area = new Rect(892, 14, 213, 40);
            bool hovering = !done && !Current.Busy && area.Contains(mouse);
            bool pinned = !done && !Current.Busy && Time.unscaledTime < roomHintUntil;
            if (hovering || pinned)
                DrawRoomHints(Mathf.Min(4, Current.hintTargets.Count));
            Button(new Rect(222, 14, 157, 40), "back", done ? "Xong  ›  Ra sảnh" : "‹  Ra sảnh", done ? Moss : Dark, 16);
            if (!done && !Current.Busy)
                buttons.Add((area, "room_hint"));
            if (done && Completed == 4)
                buttons.Add((area, "review"));
            int cardFill = done ? Moss : hovering ? 0x453b47 : pinned ? 0x4a3d34 : Dark;
            int cardBorder = done ? Border : hovering || pinned ? Honey : Border;
            ui.Card(area, cardFill, cardBorder);
            string status = done ? (Completed == 4 ? "4/4   ·   Bàn giao" : "Đã dọn xong") :
                pinned ? "Đang sáng  ·  Còn " + Current.Remaining :
                "Còn " + Current.Remaining + " món  ·  Gợi ý";
            ui.Label(area, status, 16, done ? Dark : hovering || pinned ? Honey : Paper);
            RoomLetterButton();
            if (hovering)
            {
                int count = Mathf.Min(4, Current.left.Count);
                var hint = Current.left.GetRange(0, count);
                string extraNote = FirstHintNote(count);
                if (!string.IsNullOrEmpty(extraNote))
                    hint.Add(extraNote);
                if (index == 2)
                    hint.Add("Đồ để sàn cần ra khỏi lối vào.");
                if (Current.left.Count > count)
                    hint.Add("… và " + (Current.left.Count - count) + " món");
                hint.Add(pinned ? "Đang giữ sáng  ·  Bấm để tắt" : "Bấm để giữ sáng 5 giây");
                var box = new Rect(846, 60, 304, 27 * hint.Count + 16);
                ui.Card(box, Dark, Honey);
                ui.Label(box, string.Join("\n", hint), 15, Paper);
            }
        }
    }
}
