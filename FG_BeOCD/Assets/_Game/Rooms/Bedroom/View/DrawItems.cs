// Chuẩn bị hình của món đồ và vẽ giao diện xem trước, giỏ đồ, hướng dẫn.
using BeOCD.Carry;
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private void OnEnable()
        {
            foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            {
                if (r.sprite)
                    BindTexture(r);
            }
        }

        private static void BindTexture(SpriteRenderer r)
        {
            var properties = new MaterialPropertyBlock();
            r.GetPropertyBlock(properties);
            properties.SetTexture("_MainTex", r.sprite.texture);
            r.SetPropertyBlock(properties);
        }

        internal SpriteRenderer NewSprite(string label, Sprite sprite, int order)
        {
            var r = new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform, false);
            r.sharedMaterial = preview.sharedMaterial;
            r.sprite = sprite;
            r.sortingOrder = order;
            BindTexture(r);
            return r;
        }

        private void DrawUI()
        {
            if (ui == null || !Application.IsPlaying(gameObject))
                return;
            ui.Begin();
            int furnitureLit = held != null && hoverDrawer >= 0 ? hoverDrawer + 1 : (!Interacting ? hotFurniture : 0);
            if (furnitureLit != 0)
                DrawFurnitureHighlight(furnitureLit);
            BasketUI.DrawGatherButton(ui, Bag, cursor);
            if (Bag.Visible)
            {
                int targetSlot = held != null && BasketUI.OverPanel(Bag, drag.Point) ? drag.Preview.basketSlot : -1;
                BasketUI.DrawPanel(ui, Bag, id =>
                {
                    var d = FindByName(id);
                    if (d == null)
                        return default;
                    return new BasketUI.SlotView(d.item.sprite, null, false, held == d);
                }, targetSlot);
            }
            if (!Interacting)
            {
                if (hoverDrop != null)
                    ItemGuideUI.Draw(ui, hoverDrop.item.sprite, hoverDrop.label, hoverDrop.suggestion);
                else if (hoverShirt >= 0)
                {
                    int shirtId = rack.ShirtAt(hoverShirt);
                    ItemGuideUI.Draw(ui, rack.FrontSprite(shirtId), rack.labels[shirtId], "Màu số " + (shirtId + 1) + "  ·  Móc " + (hoverShirt + 1));
                }
            }
            string hint = null;
            bool bad = false;
            if (held != null)
            {
                if (BasketUI.OverPanel(Bag, drag.Point))
                {
                    var plan = drag.Preview;
                    bad = !plan.Accepted;
                    string dest = plan.Accepted ? "Giỏ đồ" :
                        held.chair ? "Vật lớn, chỉ kéo trong phòng" :
                        plan.basketSlot < 0 ? "Thả vào ô giỏ" : "Giỏ đầy";
                    hint = drag.Caption(dest);
                }
                else if (HoverZone >= 0)
                {
                    bad = Verdict != WarmOakGrid.Result.Ready && hoverDrawer < 0;
                    string detail = hoverDrawer >= 0 ? "Giữ để mở ngăn" : Verdict switch
                    {
                        WarmOakGrid.Result.Ready => grid.surfaces[HoverZone].label,
                        WarmOakGrid.Result.Locked => "Mở hết cửa tủ trước (T)",
                        WarmOakGrid.Result.WrongSurface => "Chọn bề mặt khác",
                        WarmOakGrid.Result.Occupied => "Vướng đồ khác",
                        _ => "Không đủ chỗ"
                    };
                    hint = drag.Caption(detail);
                }
            }
            else
            {
                bool hasMessage = Time.unscaledTime < until && !string.IsNullOrEmpty(message);
                if (hasMessage)
                    hint = drag?.Caption(message) ?? message;
                else if (rack != null && rack.Active)
                    hint = rack.Caption;
                else if (BasketUI.OverGather(cursor))
                    hint = Bag.Collecting ? "Dừng gom" : "Gom đồ vào giỏ";
                else if (hoverDrop != null)
                    hint = hoverDrop.label;
                else if (hoverShirt >= 0)
                    hint = rack.labels[rack.ShirtAt(hoverShirt)];
                else if (hotFurniture != 0)
                    hint = FurnitureHint(hotFurniture);
                else if (!string.IsNullOrEmpty(rack?.Caption))
                    hint = rack.Caption;
                else if (!string.IsNullOrEmpty(drag?.ItemName))
                    hint = drag.ItemName;
            }
            if (!string.IsNullOrEmpty(hint))
                ui.Label(new Rect(200, 675, 880, 30), hint, 16, bad ? 0xff9376 : 0xffead0);
            tips.Draw(ui, y: 620f, height: 44f);
            ui.End();
        }
    }
}
