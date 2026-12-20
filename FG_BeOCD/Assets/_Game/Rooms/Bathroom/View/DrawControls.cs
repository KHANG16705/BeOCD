// Vẽ các nút, giỏ, đồ trong tủ và tiến độ.
using System;
using UnityEngine;
using BeOCD.Carry;
using BeOCD.DragDrop;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        void Notify(string message, int highlight = -1)
        {
            Message = message;
            lit = highlight;
            until = Time.unscaledTime + (highlight >= 0 ? 4.5f : RoomDrag<int, Plan>.CaptionSeconds);
        }

        void Button(Rect r, string title, bool active = false)
        {
            bool over = r.Contains(cursor);
            canvas.Card(r, active ? Gold : over ? 0x454456 : 0x353441, active ? 0xc88952 : over ? Gold : 0x575467);
            canvas.Label(r, title, 15, active ? 0x472d26 : 0xfff1dd);
        }

        public void Draw()
        {
            canvas.Begin();
            hits.Clear();
            stacking.Clear();
            if (View == 0)
                DrawRoom();
            else
                canvas.Image(new Rect(0, 0, 1280, 720), View == 1 ? mirror : vanity);
            DrawButtons();

            DrawStoredItems();
            DrawHint();
            canvas.End();
        }

        private void DrawButtons()
        {
            canvas.Fill(new Rect(33, 17, 4, 31), Mint);
            canvas.Label(new Rect(44, 11, 135, 25), "PHÒNG TẮM", 18, Gold);
            canvas.Label(new Rect(44, 34, 165, 18), "MINT & WARM OAK    /    V3", 11, Mint);
            for (int j = 0; j < 3; j++)
            {
                Button(Nav(j), Tabs[j], View == j);
            }
            Button(ResetButton, "Chơi lại");
            BasketUI.DrawGatherButton(canvas, Bag, cursor);
        }

        private void DrawStoredItems()
        {
            Sorted = 0;
            Rect litRect = default;
            Sprite litSprite = null;
            for (int i = 0; i < N; i++)
            {
                int row = Grid.row[i];
                if (row == Room)
                    continue;
                if (Grid.Correct(i))
                    Sorted++;
                if (row == 0 || (row + 1) / 2 != View)
                    continue;
                if (Held == i && moved)
                    continue;
                var s = close[i] ? close[i] : props[i];
                int x = Grid.slot[i];
                int y = BathGrid.Level(row) - s.texture.height + 2;
                var rect = new Rect(x - s.texture.width / 2, y, s.texture.width, s.texture.height);
                if (Selected == i || (Checked && row > 0 && !Grid.Correct(i)))
                    canvas.Card(rect, 0x69483e, Selected == i ? Gold : Red);
                canvas.Image(rect, s, hover == i && Held < 0 ? ItemGuideUI.HoverTint : Color.white);
                Register(i, rect);
                if (lit == i)
                {
                    litRect = rect;
                    litSprite = s;
                }
            }
            if (lit >= 0 && litRect.width > 0f)
                ItemGuideUI.DrawSpotlight(canvas, litRect, litRect, litSprite, false, Time.unscaledTime);
            if (Bag.Visible)
            {
                int targetSlot = Held >= 0 && moved && pending.row == 0 ? pending.x : -1;
                BasketUI.DrawPanel(canvas, Bag, id =>
                {
                    int idx = Array.IndexOf(ids, id);
                    if (idx < 0)
                        return default;
                    return new BasketUI.SlotView(close[idx] ? close[idx] : props[idx], null, Selected == idx, Held == idx && moved);
                }, targetSlot, (k, r) =>
                {
                    int idx = Array.IndexOf(ids, Bag[k]);
                    if (idx >= 0)
                        Register(idx, r);
                });
            }
            if (View != 0)
                canvas.Label(new Rect(230, 451, 820, 33), View == 1 ? "MỸ PHẨM & CHĂM SÓC CÁ NHÂN" : "DỤNG CỤ VỆ SINH", 17, Gold);
            if (ShowGroupScore)
            {
                Button(CheckButton, "Kiểm tra    " + Sorted + " / 28");
                canvas.Fill(new Rect(1014, 664, 218, 4), 0x494758);
                canvas.Fill(new Rect(1014, 664, (int)(218f * Sorted / 28), 4), Mint);
            }
        }
    }
}
