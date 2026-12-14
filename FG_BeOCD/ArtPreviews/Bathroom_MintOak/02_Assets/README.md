# Mint & Warm Oak · Bộ đồ phòng tắm

[Ảnh 1×](Review/All_1x.png) · [Ảnh 2×](Review/All_2x.png) · [Phòng trống](Base/Bathroom_Empty.png) · [Thông số sprite](Manifest.json) · [Ảnh nguồn và prompt](Source/Prompts.md)

![Phòng tắm với 30 món rời](Review/All_2x.png)

Bộ này gồm 30 PNG cho phòng và 10 PNG cho cận cảnh tủ gương. Đây là phạm vi mở rộng của bản thử phòng tắm so với số lượng trong GDD v4.0. Mỗi mã tương ứng một món có thể nhấc nguyên khối. Chồng khăn, bộ ba cuộn giấy, cốc có bàn chải và đôi dép là các cụm. Cuộn giấy đã lắp trên tường và thảm nhỏ trước cửa thuộc phần cố định. Khay bắc bồn và đĩa xà phòng là hai món riêng.

## Cách ráp

- Lưới 4×5, ô 128×64 px, khung 1280×720. Gốc sàn tại (672, 318) đo từ trên trái. Hai bước trục lần lượt là (+64, +32) và (−64, +32) px. Khuyến nghị 128 PPU, Point, Clamp, không mipmap, không nén.
- [Room_Back](Base/Room_Back.png) và [Tub_Front](Base/Tub_Front.png) đặt trùng khung. Xen các món sau bồn vào giữa hai lớp. Vịt, khay và đĩa xà phòng nằm trên lớp bồn. Ghép hai lớp trống sẽ ra [Bathroom_Empty](Base/Bathroom_Empty.png). Chỉ dùng một trong hai cách ráp.
- [Manifest](Manifest.json) ghi kích thước PNG, kích thước phần hình, pivot tính từ dưới trái và gợi ý vị trí. Lề mỗi cạnh 2 px. Giữ nguyên PNG và pivot khi di chuyển. Khăn treo neo ở nếp gấp. Các món cận cảnh neo theo đường đáy.
- [Example](Review/Example.json) ghi tọa độ pivot từ trên trái khung hình và thứ tự vẽ thử. Góc trên trái khi ráp bằng (x − pivotX, y − chiều cao PNG + pivotY). Các ảnh giới thiệu có thể phóng khác nhau để dễ đọc. Dùng tệp trong hai thư mục sprite cho kích thước thật.
- Bố cục minh họa cho phép đồ che nhau theo góc nhìn. Ví dụ đĩa nằm trên khay, máy sấy nằm trên ghế. Các gợi ý trong bảng chưa phải dữ liệu va chạm hay quy tắc gameplay. Bộ này chưa nhập Unity.

## 30 món trong phòng

![Bảng đánh số 30 món](Review/Room_30.png)

| Mã | Món | PNG (px) | Pivot (px) | Gợi ý |
|---|---|---:|---:|---|
| [BTH_01](Room_30/BTH_01_Duck.png) | Vịt cao su | 28 × 24 | 14, 5 | Nước trong bồn |
| [BTH_02](Room_30/BTH_02_BathBridge.png) | Khay gỗ bắc bồn | 102 × 56 | 51, 27 | Hai mép bồn |
| [BTH_03](Room_30/BTH_03_SoapDish.png) | Đĩa xà phòng | 28 × 19 | 14, 7 | Khay gỗ, lavabo |
| [BTH_04](Room_30/BTH_04_HandWash.png) | Nước rửa tay | 22 × 36 | 11, 5 | Lavabo, kệ |
| [BTH_05](Room_30/BTH_05_BrushCup.png) | Cốc bàn chải | 21 × 39 | 10, 5 | Lavabo |
| [BTH_06](Room_30/BTH_06_AmberPump.png) | Dầu tắm | 21 × 37 | 10, 5 | Kệ, khay gỗ |
| [BTH_07](Room_30/BTH_07_Shampoo.png) | Dầu gội | 19 × 35 | 9, 5 | Kệ, khay gỗ |
| [BTH_08](Room_30/BTH_08_Conditioner.png) | Dầu xả | 18 × 26 | 9, 5 | Kệ, khay gỗ |
| [BTH_09](Room_30/BTH_09_CoralStack.png) | Chồng khăn san hô | 44 × 35 | 22, 10 | Kệ, máy giặt |
| [BTH_10](Room_30/BTH_10_LinenStack.png) | Chồng khăn kem | 46 × 31 | 23, 10 | Kệ, máy giặt |
| [BTH_11](Room_30/BTH_11_NavyTowel.png) | Khăn xanh treo | 27 × 44 | 13, 35 | Thanh treo tường |
| [BTH_12](Room_30/BTH_12_SunTowel.png) | Khăn vàng treo | 21 × 34 | 10, 27 | Thanh treo tường |
| [BTH_13](Room_30/BTH_13_PaperRoll.png) | Giấy vệ sinh | 20 × 22 | 10, 5 | Nóc két, tủ dưới |
| [BTH_14](Room_30/BTH_14_FlowerRoll.png) | Giấy in hoa | 20 × 22 | 10, 5 | Nóc két, tủ dưới |
| [BTH_15](Room_30/BTH_15_PaperStack.png) | Bộ ba cuộn giấy | 38 × 36 | 19, 8 | Tủ dưới, cạnh bồn cầu |
| [BTH_16](Room_30/BTH_16_SageTowel.png) | Khăn treo lavabo | 25 × 44 | 12, 36 | Thanh bên lavabo |
| [BTH_17](Room_30/BTH_17_Detergent.png) | Nước giặt | 27 × 36 | 13, 6 | Máy giặt, tủ dưới |
| [BTH_18](Room_30/BTH_18_Softener.png) | Nước xả vải | 19 × 32 | 9, 5 | Máy giặt, tủ dưới |
| [BTH_19](Room_30/BTH_19_Spray.png) | Bình xịt vệ sinh | 21 × 36 | 10, 5 | Tủ dưới, máy giặt |
| [BTH_20](Room_30/BTH_20_ToiletBrush.png) | Cọ bồn cầu | 23 × 49 | 11, 6 | Sàn cạnh bồn cầu |
| [BTH_21](Room_30/BTH_21_Dryer.png) | Máy sấy tóc | 39 × 33 | 19, 8 | Mặt khô, tủ dưới |
| [BTH_22](Room_30/BTH_22_Hairbrush.png) | Bàn chải tóc | 32 × 22 | 16, 9 | Mặt khô, tủ dưới |
| [BTH_23](Room_30/BTH_23_Cream.png) | Hũ kem dưỡng | 20 × 18 | 10, 5 | Lavabo, kệ |
| [BTH_24](Room_30/BTH_24_Washbag.png) | Túi cá nhân | 39 × 29 | 19, 8 | Kệ, máy giặt |
| [BTH_25](Room_30/BTH_25_Plant.png) | Chậu trầu bà | 64 × 67 | 32, 15 | Sàn |
| [BTH_26](Room_30/BTH_26_Hamper.png) | Giỏ đồ giặt | 60 × 68 | 30, 12 | Sàn cạnh máy giặt |
| [BTH_27](Room_30/BTH_27_Bin.png) | Thùng rác | 31 × 49 | 15, 8 | Sàn |
| [BTH_28](Room_30/BTH_28_Stool.png) | Ghế đẩu | 59 × 51 | 29, 16 | Sàn |
| [BTH_29](Room_30/BTH_29_Mat.png) | Thảm chân | 156 × 81 | 78, 42 | Sàn cạnh bồn tắm |
| [BTH_30](Room_30/BTH_30_Slippers.png) | Dép đi tắm | 45 × 30 | 22, 12 | Sàn |

## 10 món cận cảnh tủ gương

![Bảng đánh số 10 món](Review/CloseUp_10.png)

Bốn lọ đầu cao lần lượt 48, 64, 80, 96 px tính theo phần hình sau khi trừ lề. Bộ cận cảnh dùng góc nhìn chính diện. Cốc BT_05 có hình chiếu riêng so với BTH_05 trong phòng.

| Mã | Món | PNG (px) | Pivot (px) | Gợi ý |
|---|---|---:|---:|---|
| [BT_01](CloseUp_10/BT_01_Cherry.png) | Kem anh đào | 50 × 52 | 25, 2 | Kệ trên |
| [BT_02](CloseUp_10/BT_02_Serum.png) | Serum | 34 × 68 | 17, 2 | Kệ trên |
| [BT_03](CloseUp_10/BT_03_Toner.png) | Nước cân bằng | 42 × 84 | 21, 2 | Kệ trên |
| [BT_04](CloseUp_10/BT_04_Lotion.png) | Sữa dưỡng | 52 × 100 | 26, 2 | Kệ trên |
| [BT_05](CloseUp_10/BT_05_BrushCup.png) | Cốc bàn chải | 44 × 80 | 22, 2 | Kệ dưới |
| [BT_06](CloseUp_10/BT_06_Toothpaste.png) | Kem đánh răng | 36 × 66 | 18, 2 | Kệ dưới |
| [BT_07](CloseUp_10/BT_07_Floss.png) | Chỉ nha khoa | 36 × 38 | 18, 2 | Kệ dưới |
| [BT_08](CloseUp_10/BT_08_Cotton.png) | Hũ tăm bông | 47 × 58 | 23, 2 | Kệ dưới |
| [BT_09](CloseUp_10/BT_09_Comb.png) | Lược bỏ túi | 31 × 70 | 15, 2 | Kệ dưới |
| [BT_10](CloseUp_10/BT_10_LipBalm.png) | Son dưỡng | 22 × 46 | 11, 2 | Kệ dưới |
