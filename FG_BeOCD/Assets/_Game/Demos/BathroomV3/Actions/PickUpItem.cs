// Xác định món dưới con trỏ, xử lý nhấn, kéo và hủy.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using BeOCD.BathV2;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        public Rect Bounds(int i) => hits.TryGetValue(i, out var r) ? r : default;

        void Register(int i, Rect r)
        {
            hits[i] = r;
            stacking.Add(i);
        }

        public int Pick(P p, bool behind = false)
        {
            int result = -1;
            bool underBath = View == 0 && p.x >= 0 && p.x < 1280 && p.y + Shift >= 0 && p.y + Shift < 720
                && bathInk[(719 - p.y - Shift) * 1280 + p.x].a > 0;
            for (int n = stacking.Count - 1; n >= 0; n--)
            {
                int i = stacking[n];
                var r = hits[i];
                if (!r.Contains(p))
                    continue;
                if (Grid.row[i] == Room)
                {
                    if (underBath && Depth(i) < 1400 && !behind)
                        continue;
                    var tex = props[i].texture;
                    int x = (int)((p.x - r.x + .5f) * tex.width / r.width);
                    int y = tex.height - 1 - (int)((p.y - r.y + .5f) * tex.height / r.height);
                    if (x < 0 || x >= tex.width || y < 0 || y >= tex.height || ink[i][y * tex.width + x].a < 64)
                        continue;
                }
                if (behind && i == BathGrid.Mat && result >= 0)
                    continue;
                result = i;
                if (!behind || Grid.row[i] != Room)
                    break;
            }
            return result;
        }

        void Press(P p, bool behind)
        {
            Message = null;
            lit = hover = -1;
            for (int j = 0; j < 3; j++)
            {
                if (Nav(j).Contains(p))
                {
                    Navigate(j);
                    return;
                }
            }
            if (ResetButton.Contains(p))
            {
                Restart();
                return;
            }
            if (ShowGroupScore && CheckButton.Contains(p))
            {
                Inspect();
                return;
            }
            if (GatherButton.Contains(p))
            {
                ToggleCollect();
                return;
            }
            if (BagButton.Contains(p))
            {
                ToggleBag();
                return;
            }
            if (Selected >= 0 && View != 0 && p.y >= 102 && p.y <= 436 && p.x >= 340 && p.x <= 940)
            {
                drag.Place(Selected, p);
                return;
            }
            int i = Pick(p, behind);
            if (i >= 0)
            {
                P anchor = Grid.row[i] == Room ? Grid.Pivot(i, Grid.spots[i]) - new P(0, Shift) :
                    Grid.row[i] > 0 ? new P(Grid.slot[i], p.y) : p;
                drag.Begin(i, anchor);
                return;
            }
            if (View == 0)
            {
                if (OnMirror(p))
                {
                    Navigate(1);
                    return;
                }
                if (OnVanity(p))
                {
                    Navigate(2);
                    return;
                }
                if (PaperDoor.Contains(p))
                    Grid.paperOpen = !Grid.paperOpen;
            }
            Selected = -1;
        }

        void TapItem(int i)
        {
            if (Grid.row[i] == 0)
            {
                if (!close[i] && View != 0)
                    Notify("Bấm Phòng để đặt món này ra ngoài.");
                else
                    Selected = Selected == i ? -1 : i;
            }
            else if (Grid.row[i] > 0 || Bag.Collecting)
                Collect(i);
            else
                Notify(labels[i] + (IsPortable(i) ? "   ·   Kéo để xếp hoặc nhấn G để gom" : "   ·   Kéo để di chuyển"));
        }

        void Cancel()
        {
            drag.Cancel();
            Selected = hover = lit = -1;
            Message = null;
            Draw();
        }

        static bool OverButton(P p) => ResetButton.Contains(p) || GatherButton.Contains(p) || BagButton.Contains(p)
            || CheckButton.Contains(p) || Nav(0).Contains(p) || Nav(1).Contains(p) || Nav(2).Contains(p);

        // Chỉ vẽ lại khi thao tác hoặc thông báo làm thay đổi nội dung hiển thị.
        private void UpdatePointer()
        {
            bool dirty = false;
            if (Message != null && Time.unscaledTime > until)
            {
                Message = null;
                lit = -1;
                dirty = true;
            }
            if (!drag.Inside)
            {
                if (dirty)
                    Draw();
                return;
            }
            P p = drag.Point;
            if (drag.Pressed)
            {
                Press(p, drag.Shift);
                dirty = true;
            }
            if (drag.Active)
                dirty |= drag.Step();
            else if (!drag.Pressed && p != cursor)
            {
                int i = Pick(p);
                if (i != hover || Bag.Collecting && i >= 0)
                {
                    hover = i;
                    dirty = true;
                }
                if (OverButton(cursor) || OverButton(p))
                    dirty = true;
            }
            cursor = p;
            if (dirty)
                Draw();
        }
    }
}
