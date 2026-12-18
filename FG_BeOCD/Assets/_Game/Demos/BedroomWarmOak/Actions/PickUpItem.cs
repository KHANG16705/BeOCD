// Chọn đồ có thể nhặt, bắt đầu kéo và xem trước chỗ thả.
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

        private bool StartPick(Vector2Int px)
        {
            // Hit only visible alpha, with a small tolerance for thin objects such as the headphones.
            bool behind = drag.Shift;
            Drop hit = null;
            for (int radius = 0; radius <= 2 && hit == null; radius++)
            {
                foreach (var d in Movable)
                {
                    if (!d.item.enabled || !Accessible(d))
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
            if (hit == null)
                return false;
            drag.BeginWorld(hit, hit.item.transform.position);
            hit.item.sortingOrder = HeldOrder;
            hit.shadow.enabled = false;
            if (grid.surfaces[hit.zone].drawer >= 0)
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
                var px = drag.Point;
                if (!StartPick(px))
                {
                    if (!Open || !rack.Pick(px))
                        ClickFurniture(pointer, px);
                    return;
                }
            }
            if (down)
                HoverHandle(drag.Point);
            // Drawer and tray geometry can change while holding the pointer still.
            drag.Step(geometryChanged: true);
            if (!drag.Active)
                return;
            var plan = drag.Preview;
            Verdict = plan.verdict;
            HoverZone = plan.zone;
            bool ok = plan.Accepted;
            var p = plan.location;
            held.item.transform.position = preview.transform.position = World(p.x, p.y);
            preview.enabled = true;
            preview.color = ok ? new Color(.40f, 1, .68f) : new Color(1, .29f, .17f);
            held.item.color = ok ? new Color(1, 1, 1, .89f) : new Color(1, .53f, .51f, .83f);
        }
    }
}
