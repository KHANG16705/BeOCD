// Nhận cú bấm lên tủ gương, tủ lavabo và chuyển góc nhìn.
using BeOCD.Carry;
using P = UnityEngine.Vector2Int;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        // Follow the diagonal door faces, keeping the horizontal countertop accessible.
        static bool OnDoor(P p, int left, int top, int width, int height)
        {
            int dx = p.x - left, dy = p.y - top - dx / 2;
            return dx >= 0 && dx < width && dy >= 0 && dy < height;
        }

        static bool OnMirror(P p) => OnDoor(p, 750, 140, 85, 66);
        static bool OnVanity(P p) => OnDoor(p, 686, 275, 106, 62);

        // Cùng một mặt cánh cho cả thao tác bấm và viền sáng. Không bắt vùng kệ bên dưới.
        P PaperHinge => BathGrid.Project(Grid.paperOpen ? 255 : 206, 24, 207) - new P(0, Shift);
        int PaperWidth => Grid.paperOpen ? 27 : 49;
        float PaperSlope => Grid.paperOpen ? 31f / 26 : .5f;
        bool OnPaperDoor(P p)
        {
            var d = p - PaperHinge;
            int y = d.y - (int)(d.x * PaperSlope);
            return d.x >= 0 && d.x < PaperWidth && y >= 0 && y < 34;
        }

        int HoverDoor(P p)
        {
            if (View != 0 || BasketUI.OverPanel(Bag, p))
                return 0;
            if (OnMirror(p))
                return 1;
            if (OnVanity(p))
                return 2;
            if (OnPaperDoor(p))
                return 3;
            return 0;
        }

        void DrawDoorHighlight(int door)
        {
            if (door == 1)
                CabinetHoverUI.DrawFace(canvas, 750, 140, 85, 66, 0.5f);
            else if (door == 2)
                CabinetHoverUI.DrawFace(canvas, 686, 275, 106, 62, 0.5f);
            else if (door == 3)
                CabinetHoverUI.DrawFace(canvas, PaperHinge.x, PaperHinge.y, PaperWidth, 34, PaperSlope);
        }

        void Switch(int view, int selected = -1)
        {
            View = view;
            Selected = selected;
            Message = null;
            drag.Cancel();
            hover = lit = -1;
            hotDoor = 0;
            if (view != 0)
            {
                Bag.SetCollecting(false);
                Bag.SetVisible(true);
                if (view == 1)
                    tips.ShowOnce("bath_mirror", 4.2f,
                        new KeyHint("Kéo", "Từ giỏ lên kệ"),
                        new KeyHint("Bấm", "Lấy xuống"),
                        new KeyHint("Esc", "Về phòng"));
                else
                    tips.ShowOnce("bath_vanity", 4.5f,
                        new KeyHint("Chừa chỗ cho ống nước ở giữa kệ trên"),
                        new KeyHint("Esc", "Về phòng"));
            }
            else
            {
                tips.Dismiss();
                if (Bag.Count == 0)
                    Bag.SetVisible(false);
            }
            Draw();
        }

        void Navigate(int view)
        {
            int keep = view != 0 && Selected >= 0 && close[Selected] ? Selected : -1;
            Switch(view, keep);
        }
    }
}
