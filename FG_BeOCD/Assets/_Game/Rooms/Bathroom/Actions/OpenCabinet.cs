// Nhận cú bấm lên tủ gương, tủ lavabo và chuyển góc nhìn.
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

        void Switch(int view, int selected = -1)
        {
            View = view;
            Selected = selected;
            Message = null;
            drag.Cancel();
            hover = lit = -1;
            if (view != 0)
            {
                Bag.SetCollecting(false);
                Bag.SetVisible(true);
            }
            else if (Bag.Count == 0)
            {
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
