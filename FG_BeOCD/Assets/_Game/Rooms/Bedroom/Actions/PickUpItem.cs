// Chọn đồ có thể nhặt, bắt đầu kéo và xem trước chỗ thả.
using BeOCD.Carry;
using BeOCD.DragDrop;
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private bool Accessible(Drop d)
        {
            var here = grid.surfaces[d.zone];
            return (here.id != "Tray" || TrayOpen) && (!here.wardrobe || Open) && (here.drawer < 0 || DrawerReady(here.drawer));
        }

        private Drop PickDrop(Vector2Int px, bool behind)
        {
            int slot = BasketUI.SlotAt(Bag, px);
            if (slot >= 0)
                return FindByName(Bag[slot]);
            if (BasketUI.OverPanel(Bag, px))
                return null;
            // Hit only visible alpha, with a small tolerance for thin objects such as the headphones.
            Drop hit = null;
            for (int radius = 0; radius <= 2 && hit == null; radius++)
            {
                foreach (var d in Movable)
                {
                    if (d.inBasket || !d.item.enabled || !Accessible(d))
                        continue;
                    if (hit != null && (behind ? d.item.sortingOrder >= hit.item.sortingOrder :
                        d.item.sortingOrder <= hit.item.sortingOrder))
                        continue;
                    if (grid.surfaces[d.zone].drawer >= 0 && details.Covers(px.x, px.y))
                        continue;
                    if (d.item.sortingOrder < 360 && details.Hit(px.x, px.y))
                        continue;
                    bool found = false;
                    for (int dx = -radius; dx <= radius && !found; dx++)
                    {
                        for (int dy = -radius; dy <= radius; dy++)
                        {
                            if (d.Contains(px + new Vector2Int(dx, dy)))
                            {
                                found = true;
                                break;
                            }
                        }
                    }
                    if (found)
                        hit = d;
                }
            }
            return hit;
        }

        private void GatherDrop(Drop hit)
        {
            drag.Identify(hit);
            if (hit.chair)
            {
                message = "Vật lớn, chỉ kéo trong phòng";
                until = Time.unscaledTime + RoomDrag<Drop, Placement>.CaptionSeconds;
                return;
            }
            if (!Bag.TryStore(hit.item.name))
            {
                message = "Giỏ đầy";
                until = Time.unscaledTime + RoomDrag<Drop, Placement>.CaptionSeconds;
                return;
            }
            RoomDragInput.NotifyPick(hit.item.name);
            hit.inBasket = true;
            hit.item.color = Color.white;
            hit.item.enabled = false;
            hit.shadow.enabled = false;
            if (grid.surfaces[hit.zone].drawer >= 0 && ActiveDrawer >= 0)
                details.Show(ActiveDrawer, Travel);
            message = "Đã cho vào giỏ";
            until = Time.unscaledTime + RoomDrag<Drop, Placement>.CaptionSeconds;
        }

        private bool StartPick(Vector2Int px)
        {
            Drop hit = PickDrop(px, drag.Shift);
            if (hit == null)
                return false;
            if (Bag.Collecting && !hit.inBasket)
            {
                GatherDrop(hit);
                return true;
            }
            if (hit.inBasket)
            {
                hit.item.enabled = true;
                hit.item.transform.position = drag.World;
                drag.BeginWorld(hit, drag.World);
            }
            else
                drag.BeginWorld(hit, hit.item.transform.position);
            hit.item.sortingOrder = HeldOrder;
            hit.shadow.enabled = false;
            if (!hit.inBasket && grid.surfaces[hit.zone].drawer >= 0)
                details.Show(ActiveDrawer, Travel);
            hoverDrawer = -1;
            details.DrawFootprint(hit.support);
            BindTexture(preview);
            return true;
        }

        // Khi bấm, ưu tiên thử đồ rời, rồi đến áo treo và tay nắm.
        private void DragItem(Vector3 pointer, bool down)
        {
            if (held == null)
            {
                if (!drag.Pressed)
                    return;
                ClearHover();
                var px = drag.Point;
                if (BasketUI.OverGather(px))
                {
                    ToggleGather();
                    return;
                }
                if (!StartPick(px))
                {
                    if (BasketUI.OverPanel(Bag, px))
                        return;
                    if (Open && rack.Pick(px))
                        tips.ShowOnce("bed_rail", 3.8f,
                            new KeyHint("Kéo ngang", "Chen áo dọc thanh treo"),
                            new KeyHint("Esc", "Hủy"));
                    else
                        ClickFurniture(pointer, px);
                    return;
                }
                if (held == null)
                    return;
            }
            bool overBasket = BasketUI.OverPanel(Bag, drag.Point);
            if (down && !overBasket)
                HoverHandle(drag.Point);
            // Drawer and tray geometry can change while holding the pointer still.
            drag.Step(geometryChanged: true);
            if (!drag.Active)
                return;
            var plan = drag.Preview;
            Verdict = plan.verdict;
            HoverZone = plan.zone;
            bool ok = plan.Accepted;
            if (plan.basketSlot >= 0 || BasketUI.OverPanel(Bag, drag.Point))
            {
                preview.enabled = false;
                held.item.transform.position = World(drag.Point.x, drag.Point.y);
                held.item.color = ok ? new Color(.75f, 1, .83f, .94f) : new Color(1, .45f, .42f, .86f);
                return;
            }
            var p = plan.location;
            held.item.transform.position = preview.transform.position = World(p.x, p.y);
            preview.enabled = true;
            preview.color = ok ? new Color(.40f, 1, .68f) : new Color(1, .29f, .17f);
            held.item.color = ok ? new Color(1, 1, 1, .89f) : new Color(1, .53f, .51f, .83f);
        }
    }
}
