# 04 · Đọc code Nhà 01 theo hành động

[Trang chủ](../README.md) · [Cách chơi](01_ThietKeVaCachChoiNha01.md) · [Chuẩn asset](02_QuyChuanAssetIsometric.md) · [Kéo thả](03_KeoThaVaCham.md)

Mở Unity → **Tools → BeOCD → Open House 01** để chạy cả nhà. Nếu chỉ học kéo thả, mở **Open Bedroom Warm Oak** và thử kéo laptop lên bàn. Trong cửa sổ Project, mở `Assets/_Game/Demos` rồi chọn đúng thư mục phòng.

## 1. Mở file nào trước?

| Muốn tìm | File đầu tiên | Đọc gì |
| --- | --- | --- |
| Luồng cả nhà | [House01/HouseDemo.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HouseDemo.cs) | `Update` xem đang ở menu, sảnh, hội thoại hay lúc dọn |
| Phòng ngủ | [BedroomWarmOak/WarmOakDemo.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDemo.cs) | `Update` phân biệt kéo áo treo, cửa, kệ bàn phím và đồ rời |
| Phòng tắm | [BathroomV3/BathroomV3.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/BathroomV3.cs) | `Update` đọc phím và gọi `UpdatePointer` |
| Phòng bếp | [KitchenV3/KitchenDemo.cs](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenDemo.cs) | `Update` chuyển thao tác chuột sang `UpdatePointer` |
| Phòng khách | [LivingRoom55/LivingDemo.cs](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/LivingDemo.cs) | `Update` đọc chuột phải, gọi `Press`, `DragItem` và `Render` |

Trong file chính, tìm `Awake` để xem phòng chuẩn bị những gì lúc khởi tạo. Tìm `Update` để xem game làm gì mỗi khung hình. Đặt con trỏ vào tên hàm rồi nhấn **F12** trong Visual Studio hoặc VS Code có hỗ trợ C# để mở phần định nghĩa.

| Thư mục | Câu hỏi cần trả lời | Ví dụ |
| --- | --- | --- |
| `Actions` | Người chơi vừa làm gì? | `PickUpItem.cs`, `PlaceItem.cs`, `OpenCabinet.cs` |
| `Rules` | Hành động ấy có hợp lệ không? | `CheckPlacement.cs`, `CheckCollision.cs` |
| `View` | Người chơi nhìn thấy gì? | `DrawRoom.cs`, `ShowHint.cs`, `DrawDrawer.cs` |
| `_Game/Shared` | Những phần nào các phòng dùng chung? | `RoomDrag.cs`, `CarryBasket.cs` |
| `Editor` | Unity tạo và kiểm tra scene thế nào? | `HouseScene.cs`, `HouseCheck.cs` |

**Vì sao nhiều file cùng ghi `partial class WarmOakDemo`?** C# ghép chúng thành một lớp khi biên dịch. Bấm vào laptop trong phòng ngủ chỉ chạy một `WarmOakDemo`. Các file con dùng cùng dữ liệu của nó. Giữ nguyên script gốc trên GameObject. Bạn không cần kéo từng file con vào Inspector.

Cùng tên file có thể xuất hiện ở nhiều phòng. Hãy nhìn thư mục cha. Chẳng hạn `KitchenV3/Actions/PickUpItem.cs` xử lý nhặt đồ trong bếp, còn `LivingRoom55/Actions/PickUpItem.cs` xử lý phòng khách. Để biết file đang bổ sung cho lớp nào, đọc tên ngay sau `partial class`.

## 2. Theo dõi một lần kéo laptop

1. [WarmOakDemo.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDemo.cs) chuẩn bị một phiên kéo trong `Awake`. Mỗi khung hình, `Update` đọc chuột và gọi `DragItem` sau khi kiểm tra cửa và kệ.
2. [Actions/PickUpItem.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Actions/PickUpItem.cs) gọi `StartPick` để tìm món dưới chuột. `BeginWorld` ghi nhớ điểm cầm trên món đó.
3. [RoomDrag.cs](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) dùng `Step` để theo dõi chuột. Phòng ngủ cung cấp hàm `ResolvePlacement` để tính chỗ thả thử.
4. [Actions/PlaceItem.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Actions/PlaceItem.cs) căn vị trí theo lưới. [WarmOakGrid.Resolve](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakGrid.cs) tìm mặt đỡ và dùng [Rules/CheckCollision.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Rules/CheckCollision.cs) để kiểm tra mép, độ cao và vật cản.
5. Khi nhả chuột, `RoomDrag.Finish` dùng kết quả vừa tính. Nếu hợp lệ, `PlaceItem` ghi `location` và `zone`. Nếu thả sai hoặc hủy bằng Esc, `EndPreview` và `Restore` vẽ lại món ở chỗ đã lưu.

**Bài tập nhỏ**. Đặt điểm dừng ở `StartPick`, `ResolvePlacement` và `PlaceItem`. Thử thả laptop lên bàn, thả ra ngoài mép rồi nhấn Esc giữa lúc kéo. Chỉ lần thả hợp lệ mới chạy qua `PlaceItem`. Nếu xem trước liên tục dừng ở `ResolvePlacement`, tắt điểm dừng đó sau lần đầu.

## 3. Tra cứu theo việc cần sửa

| Việc cần xem | Nơi xử lý |
| --- | --- |
| Nhận phím, chọn lệnh, đi đến cửa | [HandleInput](../FG_BeOCD/Assets/_Game/Demos/House01/Actions/HandleInput.cs), [MovePlayer](../FG_BeOCD/Assets/_Game/Demos/House01/Actions/MovePlayer.cs), [HallMap](../FG_BeOCD/Assets/_Game/Demos/House01/HallMap.cs) |
| Vào phòng, qua thoại, quay lại sảnh | [EnterRoom](../FG_BeOCD/Assets/_Game/Demos/House01/Actions/EnterRoom.cs), [ShowDialogue](../FG_BeOCD/Assets/_Game/Demos/House01/View/ShowDialogue.cs) |
| Chọn màn, vẽ sảnh và nhân vật | [DrawMenu](../FG_BeOCD/Assets/_Game/Demos/House01/View/DrawMenu.cs), [DrawHall](../FG_BeOCD/Assets/_Game/Demos/House01/View/DrawHall.cs), [DrawFamily](../FG_BeOCD/Assets/_Game/Demos/House01/View/DrawFamily.cs) |
| Đếm đồ còn lại để kết màn | [HouseVisit.Scan](../FG_BeOCD/Assets/_Game/Demos/House01/HouseVisit.cs) gọi `CheckLivingRoom`, `CheckKitchen`, `CheckBedroom` hoặc `CheckBathroom`. [HouseDemo.LateUpdate](../FG_BeOCD/Assets/_Game/Demos/House01/HouseDemo.cs) kiểm tra tiến độ cả nhà |
| Áo treo, áo gấp, cửa trượt, ngăn kéo | [WarmOakRail](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakRail.cs), [SnapToSurface](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Rules/SnapToSurface.cs), [OpenFurniture](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Actions/OpenFurniture.cs), [DrawDrawer](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/View/DrawDrawer.cs) |
| Kéo kệ bàn phím | [PullKeyboardTray](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Actions/PullKeyboardTray.cs) |
| Mở tủ gương, tủ lavabo và cất đồ | [OpenCabinet](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Actions/OpenCabinet.cs), [PlaceItem](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Actions/PlaceItem.cs), [StoreInCabinet](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Rules/StoreInCabinet.cs) |
| Vị trí ngoài phòng tắm | Phòng tắm V3 dùng [BathGrid](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/BathGrid.cs) và [CheckPlacement](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Rules/CheckPlacement.cs) trong thư mục **BathroomV2** |
| Tìm ô trong tủ bếp, xoay đĩa, xếp thìa | [OpenCabinet](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Actions/OpenCabinet.cs), [FindStorageSlot](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Rules/FindStorageSlot.cs), [KitchenStorage](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenStorage.cs), [DrawRack](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/View/DrawRack.cs) |
| Xoay, chèn hoặc chồng sách | [PickUpItem](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Actions/PickUpItem.cs) đọc hướng xoay. [PlaceItem](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Actions/PlaceItem.cs) chọn đích. [ArrangeBooks](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Actions/ArrangeBooks.cs) tính thứ tự mới |
| Đồ bị che trong phòng khách | [SortLayers](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/View/SortLayers.cs) quyết định thứ tự vẽ. [CheckPlacement](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Rules/CheckPlacement.cs) kiểm tra chỗ trống |
| Gom đồ và mở giỏ | [CarryBasket](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs) quản lý các ô. Xem cách dùng ở [phòng tắm](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Actions/UseBasket.cs), [bếp](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Actions/UseBasket.cs) và [phòng khách](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/LivingDemo.cs) |

## 4. Khi thêm chức năng

- Nếu chỉ đổi cách vẽ, bắt đầu từ `View`. Nếu vật nhìn như còn chỗ nhưng bị từ chối, kiểm tra `Rules` và vị trí đặt thử trong `Actions`.
- Mỗi phòng cung cấp cách chọn và đặt đồ riêng cho [RoomDrag](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs). Chỉ sửa phần dùng chung khi muốn cả bốn phòng cùng đổi cách nhận thao tác.
- Khi tách thêm một hành động, giữ đúng `namespace` và tên lớp của phòng. Ví dụ `BeOCD.KitchenV3` là tên nhóm mã của bếp. Đặt file mới cạnh các hành động cùng loại và gọi hàm mới từ luồng đang có.
- Sau khi sửa, thử nhặt, thả hợp lệ, thả sai, hủy và trở lại phòng từ sảnh.

## 5. Tìm bài kiểm tra trong Unity

Mỗi bộ có hàm `Run` trong thư mục `Editor`. Bấm vào tên để xem các tình huống được thử. Nếu sửa `RoomDrag`, kiểm tra cả bốn phòng và cả lượt chơi Nhà 01.

| Bộ kiểm tra | Tình huống nên đọc trước |
| --- | --- |
| [HouseCheck](../FG_BeOCD/Assets/_Game/Demos/House01/Editor/HouseCheck.cs) | Di chuyển, cầu thang, chuyển phòng, bàn giao, chơi lại |
| [WarmOakPlayCheck](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) | Tủ áo, kệ bàn phím, ghế và va chạm |
| [BathV3PlayCheck](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Editor/BathV3PlayCheck.cs) | Giỏ, kệ tủ, vùng ống nước |
| [KitchenPlayCheck](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Editor/KitchenPlayCheck.cs) | Rãnh, ngăn kéo, xoay và xếp lồng |
| [LivingCheck](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Editor/LivingCheck.cs) | Sách, ngăn TV và thứ tự lớp che |
