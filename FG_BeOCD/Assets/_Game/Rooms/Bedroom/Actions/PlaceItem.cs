// Thử vị trí, đặt đồ hoặc trả về chỗ cũ khi hủy.
using BeOCD.Carry;
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private void Restore(Drop d)
        {
            if (d.inBasket)
            {
                d.item.color = Color.white;
                d.item.enabled = false;
                d.shadow.enabled = false;
                return;
            }
            var area = grid.surfaces[d.zone];
            bool tray = area.id == "Tray";
            int shift = tray ? TraySlide : 0;
            d.item.transform.position = World(d.location.x - shift, d.location.y - shift / 2);
            // Sort by the contact point, not by the order in which objects were picked.
            var foot = WarmOakGrid.Foot(d, d.location);
            int depth = Mathf.RoundToInt(foot.center.x + foot.center.y);
            bool behindBed = foot.xMax <= 738 && foot.yMin < 100;
            int order = d.zone == 0 ? (behindBed ? 500 : 1000) + depth : area.id == "Bed" ? 1410 + depth / 10 : area.drawer >= 0 ? 380 + depth / 16 :
                area.wardrobe ? 180 + depth / 20 : tray ? 65 + depth / 20 :
                area.id == "Wall" ? 20 : 100 + depth / 10;
            d.item.sortingOrder = order;
            d.item.color = Color.white;
            d.item.enabled = (area.drawer < 0 || DrawerReady(area.drawer)) && shift == 0;
            d.shadow.enabled = area.drawer < 0 && !d.chair && shift == 0;
            d.shadow.transform.position = d.item.transform.position + new Vector3(1, -2, 0) / PPU;
            d.shadow.sortingOrder = order - 1;
        }

        // Thử căn vào lưới trước. Chỉ PlaceItem mới ghi vị trí đã được chấp nhận.
        private Placement ResolvePlacement(Drop item, Vector2Int pointer)
        {
            if (BasketUI.OverPanel(Bag, pointer))
            {
                int slot = BasketUI.SlotAt(Bag, pointer);
                bool canStore = slot >= 0 && !item.chair && (item.inBasket || Bag.Count < Bag.Capacity);
                return new Placement
                {
                    basketSlot = slot,
                    zone = -1,
                    verdict = canStore ? WarmOakGrid.Result.Ready :
                        !item.chair && slot >= 0 ? WarmOakGrid.Result.Occupied : WarmOakGrid.Result.WrongSurface
                };
            }
            var p = WarmOakGrid.Snap(item, pointer + drag.Offset);
            p = grid.GuidePicture(item, p);
            if (TrayOpen)
                p = grid.GuideTray(item, p);
            if (Open)
                p = grid.GuideWardrobe(this, item, p);
            var result = grid.Resolve(this, item, p, out int zone);
            return new Placement { location = p, zone = zone, basketSlot = -1, verdict = result };
        }

        private void PlaceItem(Drop item, Placement plan)
        {
            if (plan.basketSlot >= 0)
            {
                bool wasInDrawer = !item.inBasket && grid.surfaces[item.zone].drawer >= 0;
                Bag.TryStore(item.item.name, plan.basketSlot);
                item.inBasket = true;
                EndPreview(item);
                if (wasInDrawer && ActiveDrawer >= 0)
                    details.Show(ActiveDrawer, Travel);
                return;
            }
            if (item.inBasket)
            {
                Bag.Remove(item.item.name);
                item.inBasket = false;
            }
            item.location = plan.location;
            item.zone = plan.zone;
            EndPreview(item);
        }

        private void EndPreview(Drop item)
        {
            HoverZone = hoverDrawer = -1;
            ClearHover();
            Restore(item);
            if (!item.inBasket && grid.surfaces[item.zone].drawer >= 0 && ActiveDrawer >= 0)
                details.Show(ActiveDrawer, Travel);
            preview.enabled = false;
        }

        private void Cancel()
        {
            ClearHover();
            if (pulling)
            {
                pulling = false;
                SetSlide(oldSlide);
            }
            drag?.Cancel();
            rack?.Cancel();
            if (doorGrabbed)
            {
                doorGrabbed = false;
                Goal = priorStep;
                SetDoor(priorStep);
            }
        }
    }
}
