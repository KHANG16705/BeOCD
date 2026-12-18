// Cập nhật khi kéo, tìm chỗ đặt, thả hoặc hủy.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        void Cancel()
        {
            drag.Cancel();
            Selected = hover = turning = -1;
            Message = null;
            pressedDoor = dwell = 0;
        }

        // Thử lần lượt ô giỏ, vùng cận cảnh, tay nắm rồi mới tới bề mặt trong phòng.
        Plan Destination(int i, P p)
        {
            if (Bag.Visible && Panel.Contains(p))
            {
                for (int k = 0; k < 6; k++)
                {
                    if (Slot(k).Contains(p))
                    {
                        return new Plan
                        {
                            p = new Spot(Surface.Basket, 0, 0, 0),
                            slot = k,
                            error = !Portable(i) ? "Vật lớn, chỉ kéo trong phòng" : Bag.Count >= 6 && Grid.current[i].s != Surface.Basket ? "Giỏ đầy" : null
                        };
                    }
                }
                return new Plan { open = -1, error = "Thả vào ô giỏ" };
            }
            if (Focus && (FittedView ? FitArea : Detail).Contains(p))
            {
                return FittedView ? FitTarget(i, p) : StorageTarget(i, p);
            }
            int door = Door(p);
            if (door > 0 && door <= 6)
            {
                if (Tracking && door != View)
                {
                    foreach (var zone in Zones[door])
                    {
                        if (Allowed(i, zone))
                            return new Plan { open = door };
                    }
                    return new Plan { open = -1, error = "Món này không thuộc " + Titles[door] };
                }
                return new Plan { open = door };
            }
            var spot = Grid.Resolve(i, p + drag.Offset);
            return new Plan { p = spot, error = Grid.Error(i, spot) };
        }

        void Reject(int i, Plan dest)
        {
            Selected = -1;
            Tell(dest.error);
        }

        void Apply(int i, Plan dest)
        {
            Selected = -1;
            if (dest.open > 0)
            {
                if (OpenDoor(dest.open))
                    Selected = i;
                return;
            }
            if (dest.p.s == Surface.Basket)
            {
                Store(i, dest.slot);
                return;
            }
            Grid.Commit(i, dest.p);
            Bag.Remove(Grid.ids[i]);
            hover = -1;
        }

        private void DragItem(bool down)
        {
            if (!down)
                lastItem = -1;
            bool refreshed = drag.Step();
            if (!down)
            {
                turning = -1;
                dwell = 0;
            }
            if (moving)
            {
                if (refreshed)
                    UpdateTurn();
                if (dwell != plan.open)
                {
                    dwell = plan.open;
                    entered = Time.unscaledTime;
                }
                if (down && dwell > 0 && View != dwell && Time.unscaledTime - entered > .35f)
                {
                    OpenDoor(dwell);
                    entered = Time.unscaledTime;
                }
            }
        }
    }
}
