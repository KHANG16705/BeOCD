# 03 · Kéo thả và va chạm

[Trang chủ](../README.md) · [Cách chơi](01_ThietKeVaCachChoiNha01.md) · [Đo đáy và pivot](02_QuyChuanAssetIsometric.md) · [Tìm file C#](04_DocCodeTheoHanhDong.md)

Cả bốn phòng dùng [RoomDrag.cs](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) để theo dõi chuột, [ItemGuideUI.cs](../FG_BeOCD/Assets/_Game/Shared/View/ItemGuideUI.cs) để làm sáng món đang rê chuột và hiện thẻ xem trước bên trái, cùng [CarryBasket.cs](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs) và [BasketUI.cs](../FG_BeOCD/Assets/_Game/Shared/Carry/BasketUI.cs) cho nút `Gom [G]` duy nhất và bảng giỏ 6 ô bên phải. Mỗi phòng tự chọn món, tìm mặt đặt, vẽ thử và ghi kết quả.

## Phần dùng chung nằm ở đâu?

| File trong `Assets/_Game/Shared` | Trách nhiệm | Nơi sử dụng |
| --- | --- | --- |
| [DragDrop/RoomDrag.cs](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) | Đọc chuột, giữ điểm cầm, phân biệt bấm với kéo, tính lại lúc nhả, hủy và hiện tên. | Cả bốn phòng. Thanh áo có phiên kéo riêng cùng loại. |
| [Carry/CarryBasket.cs](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs) | Chứa ID từng món, đổi ô, lấy ra, bật/tắt gom bằng `ToggleGather()`. Giỏ đầy vẫn đổi chỗ được hai món bên trong. | Cả bốn phòng (tắm, bếp, khách, ngủ). Mỗi phòng tạo giỏ riêng và hỗ trợ `SetBasket` để dùng chung giữa các phòng. |
| [Carry/BasketUI.cs](../FG_BeOCD/Assets/_Game/Shared/Carry/BasketUI.cs) | Vẽ nút `Gom [G]` kèm số lượng `X/6` ở góc dưới trái và bảng giỏ `2 × 3` bên phải (`1062..1270`). | Cả bốn phòng. |
| [View/ItemGuideUI.cs](../FG_BeOCD/Assets/_Game/Shared/View/ItemGuideUI.cs) | Màu làm sáng `HoverTint` và thẻ xem trước món đồ bên trái (tự thu gọn dưới giỏ khi mở cận cảnh tủ). | Cả bốn phòng. |
| [View/RoomCamera.cs](../FG_BeOCD/Assets/_Game/Shared/View/RoomCamera.cs) | Giữ khung 16:9 ở giữa màn hình. Vùng nhận chuột căn theo khung camera. | Sảnh và cả bốn phòng. |
| [View/RoomCanvas.cs](../FG_BeOCD/Assets/_Game/Shared/View/RoomCanvas.cs) | Vẽ ảnh (cắt đúng UV `sprite.rect`), chữ, thẻ và lớp xem trước theo tọa độ 1280 × 720. Các lệnh vẽ nằm giữa `Begin` và `End`. | Sảnh và cả bốn phòng. |

**Khi sửa một lỗi**, hãy xác định phạm vi trước. Nếu chỉ có đĩa xoay sai, xem `KitchenStorage.cs`. Nếu mọi phòng đều lệch điểm nhấc, bắt đầu ở `RoomDrag.Begin` và `BeginWorld`. Các file `Actions/PickUpItem.cs` và `Actions/PlaceItem.cs` của từng phòng giữ cách chọn món và chỗ thả riêng. Luật mở tủ, va chạm và chồng đồ phụ thuộc hình học phòng.

**Ví dụ ở phòng ngủ.** `StartPick` gọi `BeginWorld`. Khi rê, `Step` gọi `ResolvePlacement` để thử mặt bàn. Khi nhả hợp lệ, `PlaceItem` mới ghi vị trí. Nếu hủy, `EndPreview` trả hình về đúng vị trí cũ. [Theo dõi từng bước với laptop](04_DocCodeTheoHanhDong.md).

## Một lần kéo diễn ra thế nào?

| Bước | Hàm | Việc cần giữ |
| --- | --- | --- |
| Đọc | `Read(camera)` | Đọc một lần đầu khung hình. Bấm ngoài vùng chơi rồi rê vào khi vẫn giữ chuột sẽ không nhấc đồ. |
| Nhặt | `Begin` hoặc `BeginWorld` | Ghi ID, tên món và độ lệch từ chuột tới điểm neo. `BeginWorld` tính độ lệch trước khi làm tròn tọa độ. |
| Rê | `Step` | Tính lại khi chuột di chuyển, khi bề mặt đổi hoặc khi nhả. Dùng `geometryChanged: true` khi ngăn kéo vẫn trượt dù chuột đứng yên. |
| Thử | `Resolve` hoặc `Destination` của phòng | Tính chỗ đặt thử. Giữ nguyên dữ liệu gốc, cả thứ tự sách, áo và ô giỏ, cho tới khi thả. |
| Thả | `Finish` | Nếu `Accepted` đúng, gọi hàm ghi vị trí của phòng. Nếu sai, khôi phục hình và báo lý do theo cách của phòng. Bấm để đặt bằng `Place` cũng đi qua bước này. |
| Hủy | `Cancel` | Xóa hình xem trước, khôi phục món khi bấm Esc, thả ngoài vùng chơi hoặc khi phòng hủy lượt kéo. |

Đồ rời phòng ngủ nhấc ngay khi bấm. Áo treo và ba phòng kia dùng ngưỡng 3 px. Khi chưa vượt ngưỡng, thao tác có thể là chọn, gom hoặc xem tên. Truyền tên món qua `itemName`, gọi `Identify` khi gom trực tiếp và dùng `Caption` cho dòng dưới cùng. Tên còn hiện tối đa 2,1 giây sau khi nhả.

## Phân biệt vật bị che với vật bị chắn

- **Nhặt vật** dựa vào phần hình nhìn thấy và thứ tự vẽ. Phòng ngủ và tắm hỗ trợ Shift để chọn phía sau. Trong bếp có thể bấm lại chỗ có nhiều món. Ở phòng khách, [SortLayers](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/View/SortLayers.cs) và [PickUpItem](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PickUpItem.cs) xử lý lớp che và điểm bấm.
- **Đặt vật** dựa vào đáy, chiều cao và mặt đỡ. Toàn bộ đáy phải nằm trong mép sử dụng. Kiểm tra khoảng trống bên trên và giao nhau theo cả ba chiều. Hai hình có thể che nhau trên màn hình mà vẫn đứng cách nhau. Bóng, viền trong suốt và hiệu ứng kéo không chiếm ô.
- **Di chuyển cả cụm** cần tính lại vật đi cùng. Xem [khay trà và giỏ ô](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Rules/CheckPlacement.cs) hoặc [ghế và khay bồn tắm](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Rules/CheckPlacement.cs). Khi mở ngăn kéo, kiểm tra cả đường trượt.

## Lưới từng phòng

U và V là hai trục sàn. Z là độ cao. Bước 4 theo một trục sàn dịch hình 4 px ngang và 2 px dọc. Mỗi phòng có gốc riêng, vì thế hãy gọi hàm của phòng khi đổi tọa độ.

| Phòng | Gốc và cách căn | Trường hợp riêng |
| --- | --- | --- |
| [Ngủ](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakGrid.cs) | (640, 610), bước 4. Cộng `anchor`, căn lưới rồi trừ `anchor`. | [GuideWardrobe](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Rules/SnapToSurface.cs) căn đồ gấp vào kệ. [WarmOakRail](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakRail.cs) chèn áo theo vị trí móc khi cửa mở hết. |
| [Tắm](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/BathGrid.cs) | (672, 318), bước 4. [PlaceItem](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/PlaceItem.cs) cộng lại độ dịch 38 px lúc đổi từ chuột sang lưới. | Hàng 0 là giỏ, hàng 1–2 thuộc tủ gương, 3–4 thuộc tủ lavabo. [ShelfError](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Rules/StoreInCabinet.cs) kiểm tra chiều cao, khoảng trống và ống nước. |
| [Bếp](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenGrid.cs) | (608, 302), bước 4. Tủ bình và tủ gia vị có thêm điểm sát mép. Các rãnh hẹp có thể chung điểm lưới, phân biệt bằng `slot`. | [FindStorageSlot](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Rules/FindStorageSlot.cs) tìm chỗ gần chuột. [KitchenStorage](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenStorage.cs) xử lý đĩa nghiêng, cốc úp và xếp lồng. Mỗi cột muỗng hoặc nĩa chứa tối đa hai chiếc cùng loại. |
| [Khách](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingLayout.cs) | (704, 268), hàm `Snap` mặc định bước 2. Hàng sách có bước riêng theo bề dày gáy. | [PlaceItem](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PlaceItem.cs) chọn ngăn, tường, khay, giá, mặt bàn hoặc sàn theo điểm thả. |

### Tủ giấy treo trên bồn cầu

- [Khi mở](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/Paper_Open_4x.png), cả hai kệ đều nhận giấy. [Khi đóng](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/Paper_Closed_4x.png), ngăn dưới vẫn dùng được. Bấm vào cánh bên phải để đóng. Bấm vào khoảng trống trên kệ sẽ giữ nguyên trạng thái tủ.
- `BathGrid.Project` chiếu nóc tủ từ (204, 0, 210). Mặt kệ trên ở Z = 174, kệ dưới ở Z = 144. Cả hai hàng có V = 16. Hai cuộn rời đặt tại U = 216 và 232. Đáy cuộn thứ hai lệch sang phải 16 px và xuống 8 px so với cuộn thứ nhất.
- Bộ ba cuộn `BTH_15` vẫn là một món. Khi đặt vào tủ, ba cuộn đứng liền nhau quanh U = 224, chiếm vùng 36 × 12 và cao 13. Người chơi có thể nắm bất kỳ cuộn nào để nhấc cả bộ. Ra ngoài tủ, bộ giấy trở về dáng xếp chồng. Va chạm kiểm tra khối tương ứng với từng dáng.
- [PaperCabinet.cjs](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/08_RealScale/PaperCabinet.cjs) tạo hai trạng thái cùng kích thước và pivot. [BathV3PlayCheck](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Editor/BathV3PlayCheck.cs) kiểm tra hai tầng, giấy bị che, thả trùng chỗ và hủy thao tác.

### Hai tủ bếp xếp tự do

- **Bình và ly** dùng chung nhóm bình, cốc và hũ ở hai tầng. Chiều cao ngăn quyết định món nào vừa. **Gia vị và màng bọc** nhận gia vị, gạo và ngũ cốc ở dưới.
- [Ngăn trên của tủ gia vị](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Kitchen_Pantry.png) có hai đợt gỗ độc lập. Kéo ngang để xếp hộp màng bọc, giấy bạc và hũ nhỏ dọc từng đợt. Kéo lên hoặc xuống để đổi đợt. Hai hàng dùng tọa độ V = 12 và 24 của mẫu. Trục U vẫn căn lưới và bắt sát cạnh, kể cả khi đổi chỗ hai hộp. Cả hình xem trước lẫn hình đã đặt dùng cùng `LedgeY` với mép gỗ.
- [PantryArt.cjs](../FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/PantryArt.cjs) tạo 7 sprite chính diện cho bộ gia vị, trà, nước mắm, đường, ớt, màng bọc và giấy bạc. Chạy với `pngjs` 7 và một thư mục xuất riêng. `Manifest.json` tham chiếu các hình này qua `close`, ảnh phòng vẫn dùng `sprite` và pivot gốc.
- `ShelfAxis` thử các tâm cách nhau 4 đơn vị, thêm điểm chạm vách, cạnh món bên cạnh và tâm cũ. [CheckStorage](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Rules/CheckStorage.cs) kiểm tra toàn bộ khối, mặt đỡ và giới hạn chiều cao. Ví dụ [hũ đường rộng 12](../FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/ShelfGap.png) vừa khe từ U = 244 đến 256 tại U = 250. Hai tâm 248 và 252 đều va chạm.
- [DrawCabinet](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawCabinet.cs) chiếu diện tích chiếm chỗ lên gỗ và căn chân sprite sau khi bỏ viền trong suốt. Hình xem trước và hình sau khi thả dùng cùng `DetailRect`. Bóng đổ chỉ dùng để vẽ.
- Với dụng cụ mảnh, [KitchenDrag](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenDrag.cs) ưu tiên điểm bấm trực tiếp rồi mới tìm pixel nhìn thấy trong bán kính 3 px. Tên trong giỏ và nhãn dưới bốn khoang giúp phân biệt muỗng, nĩa, đũa và dao.

## Sách Bốn Mùa

Trong [ArrangeBooks.cs](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/ArrangeBooks.cs), nhấc sách khỏi hàng cũ trên bản thử trước khi tính chỗ mới. Hai nửa gáy xác định bên chèn. Dịch các cuốn bên cạnh vừa đủ, giữ thứ tự và chặn nếu không còn bề rộng cho thêm một gáy. Rê vào chồng nằm để tự chọn tư thế nằm. Chuột phải khi kéo ưu tiên tư thế người chơi chọn. Rút cuốn giữa chồng thì hạ các cuốn phía trên. Esc khôi phục cả hàng.

## Thử lại sau khi sửa

1. Nhặt lệch tâm, kéo sát mép rồi nhả nhanh. Kiểm tra điểm cầm, kích thước, tên món và khả năng nhặt lại.
2. Thả sai, bấm Esc, thả ngoài khung. Mỗi ID phải còn đúng một chỗ. Thử cả khi giỏ đầy hoặc ngăn đang trượt.
3. Đổi phòng rồi quay lại. Tiến độ chỉ tính đồ đã đặt xong. Chạy lại [HouseCheck](../FG_BeOCD/Assets/_Game/House01/Editor/HouseCheck.cs) nếu sửa điều kiện hoàn thành.
4. Khi thêm phòng, tham khảo [mẫu kết nối RoomDrag và kiểm thử](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs/04_KeoThaDungChung.md). Giữ quy tắc từng phòng cạnh dữ liệu của phòng đó.
