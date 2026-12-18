// Theo dõi tiến độ một phòng. Scan gọi hàm kiểm tra của phòng đang chơi.
using System;
using System.Collections.Generic;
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
    public sealed class HouseVisit
    {
        public readonly GameObject root;
        public readonly Camera camera;
        public readonly MonoBehaviour driver;
        public readonly List<string> left = new();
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
                driver = bedroom;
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
            if (Busy)
                return;
            left.Clear();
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

        void CheckBasket(int count)
        {
            if (left.Count == 0 && count > 0)
                left.Add("Giỏ đồ");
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
                if (s == LS.Bag || s == LS.Floor && i != grid.stand && grid.Items[i].surface != LS.Stand)
                    left.Add(grid.labels[i]);
            }
            CheckBasket(grid.Bag.Count);
        }

        private void CheckKitchen()
        {
            var grid = kitchen.Grid;
            for (int i = 0; i < grid.current.Length; i++)
            {
                KS s = grid.current[i].s;
                if (s == KS.Basket || s == KS.BoxA || s == KS.BoxB || s == KS.Floor && grid.ids[i] != "KT_19")
                    left.Add(grid.labels[i]);
            }
            CheckBasket(kitchen.Bag.Count);
        }

        private void CheckBedroom()
        {
            foreach (var d in bedroom.drops)
            {
                if (d.inBasket)
                {
                    left.Add(d.label);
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
                    left.Add(d.label);
            }
            CheckBasket(bedroom.Bag.Count);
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
                    left.Add(bath.labels[i]);
                    continue;
                }
                if (g.spots[i].zone != Zone.Floor)
                    continue;
                // Brush, plant, hamper, bin, stool, mat, slippers, bucket, caddy and scale.
                if (bath.ids[i] is "BTH_20" or "BTH_25" or "BTH_26" or "BTH_27" or "BTH_28" or
                    "BTH_29" or "BTH_30" or "BTH_37" or "BTH_38" or "BTH_40")
                    continue;
                left.Add(bath.labels[i]);
            }
            CheckBasket(bath.Bag.Count);
        }
    }
}
