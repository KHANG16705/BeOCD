// Tìm nơi thả và cập nhật vị trí món đồ.
using UnityEngine;
using BeOCD.Carry;
using P = UnityEngine.Vector2Int;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        // Hàng 0 là giỏ. Các hàng dương là kệ trong tủ. Vật ở ngoài phòng dùng lưới BathGrid.
        Plan Destination(int i, P p)
        {
            if (BasketUI.OverPanel(Bag, p))
            {
                int slot = BasketUI.SlotAt(Bag, p);
                return new Plan
                {
                    row = 0,
                    x = slot,
                    error = slot < 0 ? "Thả vào ô giỏ" : !IsPortable(i) ? "Vật lớn, chỉ kéo trong phòng" : Grid.row[i] != 0 && Bag.Count >= Bag.Capacity ? "Giỏ đầy" : null
                };
            }
            if (View != 0)
            {
                if (!close[i])
                    return new Plan { error = "Món này dùng ngoài phòng" };
                if (p.y < 102 || p.y > 436 || p.x < 340 || p.x > 940)
                    return new Plan { error = "Thả lên kệ hoặc giỏ" };
                int r = 2 * View - (p.y < BathGrid.Level(2 * View - 1) + 14 ? 1 : 0);
                int x = BathGrid.Snap(p.x + drag.Offset.x);
                return new Plan { row = r, x = x, error = Grid.ShelfError(i, r, x) };
            }
            if (close[i] && (OnMirror(p) || OnVanity(p)))
                return new Plan { row = OnMirror(p) ? ToMirror : ToVanity };
            var status = Grid.Resolve(i, p + drag.Offset + new P(0, Shift), out var spot);
            return new Plan
            {
                row = Room,
                spot = spot,
                error = status == BathGrid.Result.Ready ? null :
                status == BathGrid.Result.Blocked ? "Vướng đồ khác" : "Không đủ chỗ"
            };
        }

        void Apply(int i, Plan plan)
        {
            if (plan.row == 0)
            {
                Collect(i, plan.x);
                return;
            }
            // Opening a cabinet is a preview. Only the subsequent shelf click commits.
            if (plan.row == ToMirror || plan.row == ToVanity)
            {
                Switch(plan.row == ToMirror ? 1 : 2, i);
                return;
            }
            if (plan.row == Room)
                Grid.Commit(i, plan.spot);
            else
            {
                Grid.row[i] = plan.row;
                Grid.slot[i] = plan.x;
            }
            Bag.Remove(ids[i]);
            Selected = hover = -1;
        }
    }
}
