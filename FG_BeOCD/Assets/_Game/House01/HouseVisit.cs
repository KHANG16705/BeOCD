// Theo dõi tiến độ một phòng. Scan gọi hàm kiểm tra của phòng đang chơi.
using System;
using System.Collections.Generic;
using BeOCD.Carry;
using BeOCD.WarmOak;
using BeOCD.KitchenV3;
using BeOCD.BathV3;
using BeOCD.LivingRoom;
using UnityEngine;
using LS = BeOCD.LivingRoom.Surface;
using KS = BeOCD.KitchenV3.Surface;
using Zone = BeOCD.BathV3.BathGrid.Zone;

namespace BeOCD.House01
{
    // One live instance per visited room. Keep each original controller as the only writer.
    public sealed partial class HouseVisit
    {
        public enum HintKind { None, RoomItem, BasketSlot, ClosedBasket, ReturnToRoom }

        public readonly struct HintTarget
        {
            public readonly string label;
            public readonly HintKind kind;
            public readonly Rect focusRect;
            public readonly Rect spriteRect;
            public readonly Sprite sprite;
            public readonly bool flipX;
            public readonly string note;

            public HintTarget(string label, HintKind kind, Rect focusRect, Rect spriteRect = default,
                Sprite sprite = null, bool flipX = false, string note = null)
            {
                this.label = label;
                this.kind = kind;
                this.focusRect = focusRect;
                this.spriteRect = spriteRect;
                this.sprite = sprite;
                this.flipX = flipX;
                this.note = note;
            }
        }

        static readonly Rect BathRoomTab = new Rect(424, 12, 136, 36);

        public readonly GameObject root;
        public readonly Camera camera;
        public readonly MonoBehaviour driver;
        public readonly List<string> left = new();
        public readonly List<HintTarget> hintTargets = new();
        public int Remaining => left.Count;
        public bool Done => Remaining == 0 && !Busy;
        readonly LivingDemo living;
        readonly KitchenDemo kitchen;
        readonly WarmOakDemo bedroom;
        readonly BathroomV3 bath;

        public HouseVisit(GameObject prefab)
        {
            root = UnityEngine.Object.Instantiate(prefab);
            camera = root.GetComponentInChildren<Camera>();
            living = root.GetComponentInChildren<LivingDemo>();
            kitchen = root.GetComponentInChildren<KitchenDemo>();
            bedroom = root.GetComponentInChildren<WarmOakDemo>();
            bath = root.GetComponentInChildren<BathroomV3>();
            if (living)
            {
                driver = living;
                living.ShowGroupScore = false;
            }
            else if (bedroom)
            {
                driver = bedroom;
                bedroom.StartWithClosedWardrobe();
            }
            else if (kitchen)
            {
                driver = kitchen;
                kitchen.ShowGroupScore = false;
                // Nhà 01 chỉ để lại một bộ muỗng, nĩa, đũa, dao cho người mới tập.
                kitchen.Grid.StartWithStoredItems(
                    "CT_05", "CT_08", "KV_07", "KV_08", "KV_09",
                    "V3_67", "V3_68", "V3_69", "V3_71", "V3_72", "V3_73", "V3_76", "V3_77", "V3_79");
                kitchen.Draw();
            }
            else if (bath)
            {
                driver = bath;
                bath.ShowGroupScore = false;
                bath.Draw();
            }
            else
                throw new ArgumentException(prefab.name);
            driver.enabled = false;
            Scan();
        }

        public bool Busy => living ? living.Drag.Active : bedroom ? bedroom.Interacting :
            kitchen ? kitchen.Held >= 0 || kitchen.Selected >= 0 : bath.Held >= 0 || bath.Selected >= 0;

        // Escape belongs to a local drag / drawer / cabinet / bag before it means leave.
        public bool InDetail => living ? living.Grid.Open >= 0 || living.Grid.Bag.Visible :
            bedroom ? bedroom.Bag.Visible :
            kitchen ? kitchen.View != 0 || kitchen.Bag.Visible :
            bath && (bath.View != 0 || bath.Bag.Visible);

        // Read only committed records. A trip to a basket or an invalid preview cannot finish a room.
        public void Scan()
        {
            DiscoverLetter();
            if (Busy)
                return;
            ScoreLetter();
            left.Clear();
            hintTargets.Clear();
            if (living)
            {
                CheckLivingRoom();
            }
            else if (kitchen)
            {
                CheckKitchen();
            }
            else if (bedroom)
            {
                CheckBedroom();
            }
            else
            {
                CheckBathroom();
            }
        }

        void AddHint(HintTarget target)
        {
            left.Add(target.label);
            hintTargets.Add(target);
        }

        static int FindBasketSlot(CarryBasket bag, string id)
        {
            if (bag == null || string.IsNullOrEmpty(id))
                return -1;
            for (int k = 0; k < bag.Capacity; k++)
            {
                if (bag[k] == id)
                    return k;
            }
            return -1;
        }

        static HintTarget BasketTarget(string label, CarryBasket bag, string id)
        {
            if (bag != null && bag.Visible)
            {
                int slot = FindBasketSlot(bag, id);
                if (slot >= 0)
                    return new HintTarget(label, HintKind.BasketSlot, BasketUI.SlotRect(slot));
            }
            return new HintTarget(label, HintKind.ClosedBasket, BasketUI.GatherButton,
                note: "Mở giỏ [G] để lấy món trong giỏ.");
        }

        void CheckBasket(CarryBasket bag)
        {
            if (left.Count != 0 || bag == null || bag.Count <= 0)
                return;
            if (bag.Visible)
            {
                for (int k = 0; k < bag.Capacity; k++)
                {
                    if (!string.IsNullOrEmpty(bag[k]))
                    {
                        AddHint(new HintTarget("Giỏ đồ", HintKind.BasketSlot, BasketUI.SlotRect(k)));
                        return;
                    }
                }
            }
            AddHint(new HintTarget("Giỏ đồ", HintKind.ClosedBasket, BasketUI.GatherButton,
                note: "Mở giỏ [G] để lấy món còn lại."));
        }

        private void CheckLivingRoom()
        {
            var grid = living.Grid;
            for (int i = 0; i < grid.Items.Length; i++)
            {
                LS s = grid.Items[i].surface;
                if (s == LS.Tray)
                    s = grid.Items[grid.tray].surface;
                if (s == LS.Stand)
                    s = grid.Items[grid.stand].surface;
                if (s == LS.Bag)
                    AddHint(BasketTarget(grid.labels[i], grid.Bag, grid.ids[i]));
                else if (s == LS.Floor && i != grid.stand && grid.Items[i].surface != LS.Stand)
                {
                    var b = living.VisibleProp(i) ? living.Bounds(i) : default;
                    var r = new Rect(b.x, b.y, b.width, b.height);
                    if (r.width > 0f && r.height > 0f)
                        AddHint(new HintTarget(grid.labels[i], HintKind.RoomItem, r, r, living.SpriteOf(i), living.Flipped(i)));
                    else
                        AddHint(new HintTarget(grid.labels[i], HintKind.None, default));
                }
            }
            CheckBasket(grid.Bag);
        }

        private void CheckKitchen()
        {
            var grid = kitchen.Grid;
            var focusArea = kitchen.FocusBounds;
            var focusClose = kitchen.FocusCloseButton;
            bool focus = focusArea.width > 0f;
            for (int i = 0; i < grid.current.Length; i++)
            {
                KS s = grid.current[i].s;
                if (s == KS.Basket)
                {
                    AddHint(BasketTarget(grid.labels[i], kitchen.Bag, grid.ids[i]));
                    continue;
                }
                if (s != KS.BoxA && s != KS.BoxB && !(s == KS.Floor && grid.ids[i] != "KT_19"))
                    continue;
                var r = kitchen.Bounds(i);
                if (r.width > 0f && r.height > 0f)
                {
                    if (focus && focusArea.Overlaps(r))
                        AddHint(new HintTarget(grid.labels[i], HintKind.ReturnToRoom, focusClose,
                            note: "Đóng tủ để xem món bị che."));
                    else
                        AddHint(new HintTarget(grid.labels[i], HintKind.RoomItem, r, r, kitchen.props[i]));
                }
                else if (focus)
                    AddHint(new HintTarget(grid.labels[i], HintKind.ReturnToRoom, focusClose,
                        note: "Đóng tủ để xem món ngoài phòng."));
                else
                    AddHint(new HintTarget(grid.labels[i], HintKind.None, default));
            }
            CheckBasket(kitchen.Bag);
        }

        private void CheckBedroom()
        {
            foreach (var d in bedroom.drops)
            {
                if (d.inBasket)
                {
                    AddHint(BasketTarget(d.label, bedroom.Bag, d.item.name));
                    continue;
                }
                if (d.zone != 0)
                    continue;
                // Only the main floor can park these items. The unpacking strip starts at v=290.
                string id = d.item.name;
                bool park = id is "IT_11" or "BOOT_LOCAL" or "BOOT_RETURN" or "IT_18" or
                    "IT_09" or "IT_10" or "BR_11" or "BR_10";
                // The wide hamper straddles the edge at the foot of the wardrobe.
                float edge = id == "IT_18" ? 330 : 290;
                if (!park || d.location == WarmOakDemo.Pixel(d.start) || WarmOakGrid.Foot(d, d.location).yMax > edge)
                {
                    var spriteRect = d.item.enabled ? WarmOakDemo.SpriteRect(d) : default;
                    var inkRect = d.item.enabled ? WarmOakDemo.InkRect(d) : default;
                    if (inkRect.width > 0f && inkRect.height > 0f)
                        AddHint(new HintTarget(d.label, HintKind.RoomItem, inkRect, spriteRect, d.item.sprite));
                    else
                        AddHint(new HintTarget(d.label, HintKind.None, default));
                }
            }
            CheckBasket(bedroom.Bag);
        }

        private void CheckBathroom()
        {
            var g = bath.Grid;
            for (int i = 0; i < g.row.Length; i++)
            {
                if (g.row[i] > 0)
                    continue; // Either cabinet is valid, irrespective of group.
                if (g.row[i] != BathGrid.InRoom)
                {
                    AddHint(BasketTarget(bath.labels[i], bath.Bag, bath.ids[i]));
                    continue;
                }
                if (g.spots[i].zone != Zone.Floor)
                    continue;
                // Brush, plant, hamper, bin, stool, mat, slippers, bucket, caddy and scale.
                if (bath.ids[i] is "BTH_20" or "BTH_25" or "BTH_26" or "BTH_27" or "BTH_28" or
                    "BTH_29" or "BTH_30" or "BTH_37" or "BTH_38" or "BTH_40")
                    continue;
                if (bath.View != 0)
                {
                    AddHint(new HintTarget(bath.labels[i], HintKind.ReturnToRoom, BathRoomTab,
                        note: "Bấm Phòng để xem món ngoài sàn."));
                    continue;
                }
                var r = bath.Bounds(i);
                if (r.width > 0f && r.height > 0f)
                    AddHint(new HintTarget(bath.labels[i], HintKind.RoomItem, r, r, bath.props[i]));
                else
                    AddHint(new HintTarget(bath.labels[i], HintKind.None, default));
            }
            CheckBasket(bath.Bag);
        }
    }
}
