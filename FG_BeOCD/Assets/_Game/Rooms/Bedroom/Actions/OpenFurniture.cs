// Xử lý tay nắm, cửa trượt và ngăn kéo.
using BeOCD.Carry;
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private bool CanOpen(int index)
        {
            if (grid.CanExtend(this, index))
                return true;
            message = index < 0 ? "Dời vật chắn trước khay bàn phím" : "Dời vật chắn trước ngăn kéo";
            until = Time.unscaledTime + 1.6f;
            return false;
        }

        private void SetDoor(float value)
        {
            progress = Mathf.Clamp(value, 0, Closed);
            Step = Mathf.RoundToInt(progress);
            panels[1].transform.position = doorOrigin + Rail * Mathf.Max(0, Step - Closed / 2);
            panels[2].transform.position = doorOrigin + Rail * Step;
        }

        private bool OnDoor(Vector3 pointer)
        {
            Vector3 local = (pointer - doorOrigin) * PPU;
            float depth = -local.y + local.x * .5f - 24f;
            return local.x >= 0 && local.x < 48 + 2 * Step && depth >= 0 && depth < 182;
        }

        private bool WardrobeDrawer => ActiveDrawer >= 0 && drawers[ActiveDrawer].wardrobe;

        private int HoverFurniture(Vector3 pointer, Vector2Int px)
        {
            if (BasketUI.OverPanel(Bag, px))
                return 0;
            if (ActiveDrawer >= 0 && details.Hit(px.x, px.y))
                return ActiveDrawer + 1;
            if (details.HitTray(px))
                return -2;
            if (OnDoor(pointer))
                return -1;
            for (int i = 0; i < drawers.Length; i++)
            {
                var dr = drawers[i];
                if ((dr.wardrobe && !Open) || !dr.Hit(px))
                    continue;
                return i + 1;
            }
            return 0;
        }

        private void DrawFurnitureHighlight(int target)
        {
            if (target == 0)
                return;
            if (target == -1)
            {
                var o = Pixel(doorOrigin);
                CabinetHoverUI.DrawFace(ui, o.x, o.y + 24, 48 + 2 * Step, 182, -0.5f);
                return;
            }
            if (target == -2)
            {
                CabinetHoverUI.DrawFlat(ui, 56, 191, 1068, 1172 - TraySlide * 2);
                return;
            }
            int idx = target - 1;
            var d = drawers[idx];
            int travel = ActiveDrawer == idx ? Travel : 0;
            CabinetHoverUI.DrawFace(ui, d.corner.x + travel, d.corner.y + travel * 0.5f, d.width, d.height, -0.5f);
        }

        private string FurnitureHint(int target)
        {
            if (target == -1)
                return (Open ? "Đóng   ·   " : "Mở   ·   ") + "Cửa tủ quần áo";
            if (target == -2)
                return (TrayOpen ? "Đóng   ·   " : "Mở   ·   ") + "Khay bàn phím";
            int idx = target - 1;
            return (ActiveDrawer == idx ? "Đóng   ·   " : "Mở   ·   ") +
                (drawers[idx].wardrobe ? "Ngăn tủ quần áo" : "Ngăn kéo bàn");
        }

        private void MoveDrawer()
        {
            if (ActiveDrawer < 0)
            {
                if (DrawerGoal < 0)
                    return;
                ActiveDrawer = DrawerGoal;
            }
            int i = ActiveDrawer;
            int target = DrawerGoal == i ? drawers[i].depth : 0;
            drawerProgress = Mathf.MoveTowards(drawerProgress, target, 260f * Time.unscaledDeltaTime);
            int next = 2 * Mathf.RoundToInt(drawerProgress / 2);
            if (next == Travel && next != 0)
                return;
            Travel = next;
            if (Travel == 0 && target == 0)
            {
                ActiveDrawer = -1;
                drawerProgress = 0;
                details.Hide();
            }
            else if (Travel != 0)
                details.Show(i, Travel);
            foreach (var d in Movable)
            {
                if (!d.inBasket && grid.surfaces[d.zone].drawer == i && held != d)
                    Restore(d);
            }
        }

        private void ToggleDoor()
        {
            if (WardrobeDrawer || (DrawerGoal >= 0 && drawers[DrawerGoal].wardrobe))
                DrawerGoal = -1;
            Goal = Goal == 0 ? Closed : 0;
        }

        // A held item never chooses a drawer on its own. Hover the actual handle to open it.
        private void HoverHandle(Vector2Int px)
        {
            int hovered = -1;
            if (trayGoal == Retracted && details.HitTray(px))
            {
                foreach (int index in held.allowed)
                {
                    if (grid.surfaces[index].id == "Tray" && CanOpen(-1))
                        trayGoal = 0;
                }
            }
            if (!details.Hit(px.x, px.y))
            {
                foreach (int index in held.allowed)
                {
                    int i = grid.surfaces[index].drawer;
                    if (i < 0 || i == DrawerGoal || (drawers[i].wardrobe && !Open))
                        continue;
                    if (drawers[i].Hit(px))
                    {
                        hovered = i;
                        break;
                    }
                }
            }
            if (hovered != hoverDrawer)
            {
                hoverDrawer = hovered;
                dwell = 0;
            }
            if (hovered < 0)
                return;
            dwell += Time.unscaledDeltaTime;
            if (dwell >= .28f && CanOpen(hovered))
            {
                DrawerGoal = hovered;
                tips.ShowOnce("bed_drawer", 4.0f,
                    new KeyHint("Bấm ngăn", "Đóng ngăn"),
                    new KeyHint("Giữ tay nắm", "Mở khi kéo đồ"));
            }
        }

        private void ClickFurniture(Vector3 pointer, Vector2Int px)
        {
            if (details.Hit(px.x, px.y))
            {
                DrawerGoal = -1;
                tips.Dismiss("bed_drawer");
                return;
            }
            if (details.HitTray(px))
            {
                pulling = true;
                trayMoved = false;
                oldSlide = TraySlide;
                press = pointer;
                tips.ShowOnce("bed_tray", 3.5f,
                    new KeyHint(new[] { "Kéo khay", "K" }, "Đóng / mở khay bàn phím", orKeys: true));
                return;
            }
            if (OnDoor(pointer))
            {
                if (WardrobeDrawer)
                {
                    ToggleDoor();
                    return;
                }
                press = pointer;
                priorStep = Step;
                doorMoved = false;
                doorGrabbed = true;
                tips.ShowOnce("bed_door", 3.6f,
                    new KeyHint(new[] { "Kéo cửa", "T" }, "Đóng / mở cửa tủ", orKeys: true));
                return;
            }
            for (int i = 0; i < drawers.Length; i++)
            {
                var dr = drawers[i];
                if (dr.wardrobe && !Open || !dr.Hit(px))
                    continue;
                if (DrawerGoal == i)
                {
                    DrawerGoal = -1;
                    tips.Dismiss("bed_drawer");
                }
                else if (CanOpen(i))
                {
                    DrawerGoal = i;
                    tips.ShowOnce("bed_drawer", 4.0f,
                        new KeyHint("Bấm ngăn", "Đóng ngăn"),
                        new KeyHint("Giữ tay nắm", "Mở khi kéo đồ"));
                }
                return;
            }
        }

        private void UpdateFurniture()
        {
            if (!pulling && slideProgress != trayGoal)
                SetSlide(Mathf.MoveTowards(slideProgress, trayGoal, 180f * Time.unscaledDeltaTime));
            MoveDrawer();
            if (!doorGrabbed && !WardrobeDrawer && progress != Goal)
                SetDoor(Mathf.MoveTowards(progress, Goal, 105f * Time.unscaledDeltaTime));
        }

        private void DragDoor(Vector3 pointer, bool down)
        {
            float along = Vector3.Dot(pointer - press, Rail) / Rail.sqrMagnitude;
            doorMoved |= Mathf.Abs(along) >= 1.5f;
            if (doorMoved)
                SetDoor(priorStep + along);
            if (!down)
            {
                doorGrabbed = false;
                Goal = doorMoved ? Step : priorStep < Closed / 2 ? Closed : 0;
            }
        }
    }
}
