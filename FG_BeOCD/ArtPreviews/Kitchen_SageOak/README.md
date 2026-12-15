# Bếp gỗ sồi và xanh rêu · Duyệt hình 01

**[Chơi Kitchen Demo trong Unity](04_Unity/README.md)** · [Kết quả Play Mode](04_Unity/PlayMode-results.txt). Hai đợt duyệt hình bên dưới được giữ riêng.

[Mở bộ ảnh](Review.html) và dùng mũi tên trái, phải để đổi cảnh. Chế độ 1× và 2× để soi nét. [Phương án ban đầu](00_Plan/README.md) · [Hướng dẫn asset](../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md) · [Mẫu tham khảo bố cục của Pixel Salvaje](https://pixel-salvaje.itch.io/isometric-interiors).

## Đợt 1 · Nội thất

| Trạng thái | 1× | 1920 × 1080 | 2× nguyên |
|---|---|---|---|
| Phòng trống, đóng cánh | [PNG](01_Furniture/Furniture_1x.png) | [PNG](01_Furniture/Furniture_1920x1080.png) | [PNG](01_Furniture/Furniture_2x.png) |
| Phòng trống, mở cánh | [PNG](01_Furniture/FurnitureOpen_1x.png) | [PNG](01_Furniture/FurnitureOpen_1920x1080.png) | [PNG](01_Furniture/FurnitureOpen_2x.png) |

20 lớp PNG trong [Tiles](01_Furniture/Tiles) gồm vỏ phòng, cửa và cửa sổ, tủ lạnh, quầy phụ, dãy bếp, ván tủ, các trạng thái cánh tủ trên, cánh dưới bồn, khay và mặt kéo, bàn, hai ghế, hai khay tạm ở sàn. Cánh tủ trên vẽ theo nhóm. Tủ lạnh, lò và máy rửa bát giữ đóng theo phạm vi đợt này. Bộ mới chỉ chứa hình tĩnh và dữ liệu bố trí. Chưa có hoạt ảnh hay logic Unity.

## Đợt 2 · Vật dụng

| Trạng thái | 1× | 1920 × 1080 | 2× nguyên |
|---|---|---|---|
| Trước khi xếp | [PNG](03_Review/01_Before_1x.png) | [PNG](03_Review/01_Before_1920x1080.png) | [PNG](03_Review/01_Before_2x.png) |
| Đã xếp | [PNG](03_Review/02_After_1x.png) | [PNG](03_Review/02_After_1920x1080.png) | [PNG](03_Review/02_After_2x.png) |
| Mở cánh và kéo khay | [PNG](03_Review/03_AfterOpen_1x.png) | [PNG](03_Review/03_AfterOpen_1920x1080.png) | [PNG](03_Review/03_AfterOpen_2x.png) |
| Hai góc cận cảnh | [PNG](03_Review/04_CloseUp_1x.png) | [PNG](03_Review/04_CloseUp_1920x1080.png) | — |

- [Danh mục hình](03_Review/Inventory.png) gồm [48 PNG ngoài phòng](02_Assets/Room) và [16 PNG cận cảnh](02_Assets/Close). KT_01–32 là đồ dùng. DS_01–08 và CT_01–08 có hai góc cùng mã. Những vật giống nhau dùng chung mẫu với ID riêng.
- Hai khay gỗ tạm dùng để bát đĩa không tiếp xúc sàn và được cất đi khi xếp xong. 24 món ở ngoài và 24 món ở tủ hoặc khay. Đóng tủ chỉ ẩn món nằm trong tủ. Mở tủ có thể thấy một phần đồ bị che bởi ván, cánh hoặc đồ xếp chồng.
- Cận cảnh là ảnh minh họa phân nhóm. Đĩa xếp phẳng trong phòng và được trình bày hướng mặt ra ở giá cận cảnh để so hoa văn. 8 dụng cụ đặt riêng trong 4 rãnh. Mẫu khung cận cảnh 560 × 324 px để giữ tỷ lệ đồ. [Tủ trống](02_Assets/Dish_Empty.png) · [Tủ đủ](02_Assets/Dish_Full.png) · [Khay trống](02_Assets/Tray_Empty.png) · [Khay đủ](02_Assets/Tray_Full.png).
- Chọn tường ngà, ốp xanh rêu, gỗ ấm, tủ lạnh đỏ đất và sàn caro nhẹ. Tỷ lệ lấy theo phòng tắm V3 và kích thước mục tiêu trong phương án. Vật nhỏ dùng màu nhấn và hình bao rõ khi xem 1×.

## Bàn giao và kiểm tra

[Manifest](02_Assets/Manifest.json) dùng gốc sau (608,302) trong ảnh 1280 × 720. Hai trục sàn là (+64,+32) và (−64,+32). X = 608 + U − V, Y = 302 + (U + V)/2 − Z. Một bước di chuyển là 4 đơn vị U hoặc V. sizePx gồm cả lề trong suốt. pivotPx tính từ góc dưới trái sprite. positionPx là điểm đặt pivot đo từ góc trên trái ảnh. volume ghi chiều U, V, Z. surfaces ghi U nhỏ nhất, V nhỏ nhất, U lớn nhất, V lớn nhất, cao độ, và nếu có thì trần. Các lớp cố định ghi topLeft để ráp theo frames.order. Bóng tiếp xúc đồ nhỏ do công cụ xem trước vẽ riêng.

[Kiểm tra bố cục](03_Review/Checks.json) trên hai bộ tọa độ gồm 1.128 cặp khối mỗi bộ, kiểm tra đáy, trần kệ, cán chảo, lỗ bồn và vật cản sàn. [Tỷ lệ pixel lộ ra](03_Review/Visibility.json) tính theo lớp có alpha ≥ 170. Kiểm tra khung cận cảnh theo hình bao. Các phép thử tĩnh chưa mô phỏng chuyển động cánh tủ hay thao tác chuột. Ảnh 1920 × 1080 lấy mẫu gần nhất 1,5× nên độ dày pixel xen kẽ. Dùng 1× hoặc 2× để kiểm tra lưới.

Nguồn ảnh đồ dùng do imagegen tạo trong [Source](Source). Tệp [Build.cjs](Source/Build.cjs) dựng lớp nội thất, cắt atlas, vẽ bổ sung lò vi sóng và hai góc dụng cụ, xuất sprite, ráp ảnh và kiểm tra. Chạy từ thư mục này với Node.js và gói pngjs 7.0.0 đã cài. Lệnh `node Source/Build.cjs` ghi lại các PNG, manifest và báo cáo. Chỉnh thông số trong nguồn trước khi dựng lại.
