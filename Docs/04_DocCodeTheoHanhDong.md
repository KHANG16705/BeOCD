# 04 · Đọc code Nhà 01 theo hành động

[Trang chủ](../README.md) · [Cách chơi](01_ThietKeVaCachChoiNha01.md) · [Chuẩn asset](02_QuyChuanAssetIsometric.md) · [Kéo thả](03_KeoThaVaCham.md)

Mở Unity → **Tools → BeOCD → Open House 01** để chạy cả nhà. Nếu chỉ học kéo thả, mở **Open Bedroom** và thử kéo laptop lên bàn. Trong cửa sổ Project, mở `Assets/_Game/Rooms` rồi chọn đúng thư mục phòng.

## Phân công code

Xem [lịch viết file và bàn giao từng tuần](05_QuyTrinhLamViec4Tuan.md), [cách ghép bốn phòng](05_QuyTrinhLamViec4Tuan.md#ghep-phong) và [quy trình GitHub](05_QuyTrinhLamViec4Tuan.md#github).

| Thành viên | Phạm vi | Việc kiểm tra trước khi ghép |
| --- | --- | --- |
| **Khang** · trưởng nhóm | [Shared](../FG_BeOCD/Assets/_Game/Shared), [sảnh và tiến độ](../FG_BeOCD/Assets/_Game/House01/HouseDemo.cs), [phòng tắm](../FG_BeOCD/Assets/_Game/Rooms/Bathroom). Tích hợp prefab và cấu hình chạy game. | Đổi tầng, vào lại phòng, giỏ và hai tủ tắm, xác nhận bàn giao khi đủ 4/4. |
| **Huy** | [Rooms/Kitchen](../FG_BeOCD/Assets/_Game/Rooms/Kitchen). Tủ, ngăn kéo, giá inox, tự xoay, xếp lồng. | Nhấc chiếc trên cùng, chuyển giữa giỏ và rãnh, thả sai rồi lấy lại. |
| **Đạt** | [Rooms/Bedroom](../FG_BeOCD/Assets/_Game/Rooms/Bedroom). Thanh áo, cửa trượt, ngăn kéo, kệ bàn phím, ghế và va chạm. | Chen áo, đóng mở ngăn khi bị chắn, kéo laptop sát mép bàn. |
| **Phong** | [Rooms/LivingRoom](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom) và [House01/Dialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue). Phụ trách thoại mở đầu, bốn phòng và kết màn. | Xoay, chen và chồng sách. Thử thoại với cả An lẫn Nhi, vào lại phòng không lặp thoại, nhả chuột sau câu cuối không nhặt nhầm đồ. |

**Chỗ bàn giao giữa Phong và Khang.** Phong sửa [lời thoại](../FG_BeOCD/Assets/_Game/House01/Dialogue/Story.vi.json), [hàm chuyển câu](../FG_BeOCD/Assets/_Game/House01/Dialogue/AdvanceDialogue.cs) và [khung thoại](../FG_BeOCD/Assets/_Game/House01/Dialogue/ShowDialogue.cs). Sau câu cuối, `AdvanceDialogue` chuyển sang `Hall`, `Release` hoặc `Exit`. Khang xử lý di chuyển, bật điều khiển dọn đồ và kết thúc lượt sau khi nhận trạng thái đó.

**Cách làm nhóm.** Mỗi nhiệm vụ tạo một nhánh từ `dev`. Thử scene phòng trước rồi thử trong Nhà 01. Khi sửa cùng một scene hoặc prefab, thống nhất một người ghi file. Gửi pull request kèm cách thử và kết quả. Khi sửa phần dùng chung, mời một người phụ trách phòng khác kiểm tra lại.

## 1. Mở file nào trước?

| Muốn tìm | File đầu tiên | Đọc gì |
| --- | --- | --- |
| Luồng cả nhà | [House01/HouseDemo.cs](../FG_BeOCD/Assets/_Game/House01/HouseDemo.cs) | `Update` xem đang ở menu, sảnh, hội thoại hay lúc dọn |
| Phòng ngủ | [Rooms/Bedroom/WarmOakDemo.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakDemo.cs) | `Update` phân biệt kéo áo treo, cửa, kệ bàn phím và đồ rời |
| Phòng tắm | [Rooms/Bathroom/BathroomV3.cs](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/BathroomV3.cs) | `Update` đọc phím và gọi `UpdatePointer` |
| Phòng bếp | [Rooms/Kitchen/KitchenDemo.cs](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenDemo.cs) | `Update` chuyển thao tác chuột sang `UpdatePointer` |
| Phòng khách | [Rooms/LivingRoom/LivingDemo.cs](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingDemo.cs) | `Update` đọc chuột phải, gọi `Press`, `DragItem` và `Render` |

Trong file chính, tìm `Awake` để xem phòng chuẩn bị những gì lúc khởi tạo. Tìm `Update` để xem game làm gì mỗi khung hình. Đặt con trỏ vào tên hàm rồi nhấn **F12** trong Visual Studio hoặc VS Code có hỗ trợ C# để mở phần định nghĩa.

| Thư mục | Câu hỏi cần trả lời | Ví dụ |
| --- | --- | --- |
| `Actions` | Người chơi vừa làm gì? | `PickUpItem.cs`, `PlaceItem.cs`, `OpenCabinet.cs` |
| `Rules` | Hành động ấy có hợp lệ không? | `CheckPlacement.cs`, `CheckCollision.cs` |
| `View` | Người chơi nhìn thấy gì? | `DrawRoom.cs`, `ShowHint.cs`, `DrawDrawer.cs` |
| `_Game/Shared` | Những phần nào các phòng dùng chung? | `RoomDrag.cs`, `CarryBasket.cs` |
| `Editor` | Unity tạo và kiểm tra scene thế nào? | `HouseScene.cs`, `HouseCheck.cs` |

**Vì sao nhiều file cùng ghi `partial class WarmOakDemo`?** C# ghép chúng thành một lớp khi biên dịch. Bấm vào laptop trong phòng ngủ chỉ chạy một `WarmOakDemo`. Các file con dùng cùng dữ liệu của nó. Giữ nguyên script gốc trên GameObject. Bạn không cần kéo từng file con vào Inspector.

Cùng tên file có thể xuất hiện ở nhiều phòng. Hãy nhìn thư mục cha. Chẳng hạn `Rooms/Kitchen/Actions/PickUpItem.cs` xử lý nhặt đồ trong bếp, còn `Rooms/LivingRoom/Actions/PickUpItem.cs` xử lý phòng khách. Để biết file đang bổ sung cho lớp nào, đọc tên ngay sau `partial class`.

## 2. Theo dõi một lần kéo laptop

1. [WarmOakDemo.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakDemo.cs) chuẩn bị một phiên kéo trong `Awake`. Mỗi khung hình, `Update` đọc chuột và gọi `DragItem` sau khi kiểm tra cửa và kệ.
2. [Actions/PickUpItem.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/PickUpItem.cs) gọi `StartPick` để tìm món dưới chuột. `BeginWorld` ghi nhớ điểm cầm trên món đó.
3. [RoomDrag.cs](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) dùng `Step` để theo dõi chuột. Phòng ngủ cung cấp hàm `ResolvePlacement` để tính chỗ thả thử.
4. [Actions/PlaceItem.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/PlaceItem.cs) căn vị trí theo lưới. [WarmOakGrid.Resolve](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakGrid.cs) tìm mặt đỡ và dùng [Rules/CheckCollision.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Rules/CheckCollision.cs) để kiểm tra mép, độ cao và vật cản.
5. Khi nhả chuột, `RoomDrag.Finish` dùng kết quả vừa tính. Nếu hợp lệ, `PlaceItem` ghi `location` và `zone`. Nếu thả sai hoặc hủy bằng Esc, `EndPreview` và `Restore` vẽ lại món ở chỗ đã lưu.

**Bài tập nhỏ**. Đặt điểm dừng ở `StartPick`, `ResolvePlacement` và `PlaceItem`. Thử thả laptop lên bàn, thả ra ngoài mép rồi nhấn Esc giữa lúc kéo. Chỉ lần thả hợp lệ mới chạy qua `PlaceItem`. Nếu xem trước liên tục dừng ở `ResolvePlacement`, tắt điểm dừng đó sau lần đầu.

## 3. Tra cứu theo việc cần sửa

| Việc cần xem | Nơi xử lý |
| --- | --- |
| Nhận phím, chọn lệnh, đi đến cửa | [HandleInput](../FG_BeOCD/Assets/_Game/House01/Actions/HandleInput.cs), [MovePlayer](../FG_BeOCD/Assets/_Game/House01/Actions/MovePlayer.cs), [HallMap](../FG_BeOCD/Assets/_Game/House01/HallMap.cs) |
| Vào phòng, quay lại sảnh | [EnterRoom](../FG_BeOCD/Assets/_Game/House01/Actions/EnterRoom.cs) |
| Qua câu và vẽ thoại | [AdvanceDialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue/AdvanceDialogue.cs), [ShowDialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue/ShowDialogue.cs) |
| Chọn màn, vẽ sảnh và nhân vật | [DrawMenu](../FG_BeOCD/Assets/_Game/House01/View/DrawMenu.cs), [DrawHall](../FG_BeOCD/Assets/_Game/House01/View/DrawHall.cs), [DrawFamily](../FG_BeOCD/Assets/_Game/House01/View/DrawFamily.cs) |
| Kiểm tra dấu và gợi ý | [CheckLetters.cs](../FG_BeOCD/Assets/_Game/House01/Actions/CheckLetters.cs) kiểm tra trạng thái đã đặt. [DrawLetters.cs](../FG_BeOCD/Assets/_Game/House01/View/DrawLetters.cs) vẽ thư và bảng xác nhận. |
| Chọn kết thúc | [HandOver.cs](../FG_BeOCD/Assets/_Game/House01/Actions/HandOver.cs) kiểm tra lại bốn phòng và chọn nhánh thoại. [HouseCheck.cs](../FG_BeOCD/Assets/_Game/House01/Editor/HouseCheck.cs) kiểm thử LN01–LN06 trong Unity. |
| Đếm đồ còn lại để kết màn | [HouseVisit.Scan](../FG_BeOCD/Assets/_Game/House01/HouseVisit.cs) gọi `CheckLivingRoom`, `CheckKitchen`, `CheckBedroom` hoặc `CheckBathroom`. [HouseDemo.LateUpdate](../FG_BeOCD/Assets/_Game/House01/HouseDemo.cs) kiểm tra tiến độ cả nhà |
| Áo treo, áo gấp, cửa trượt, ngăn kéo | [WarmOakRail](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakRail.cs), [SnapToSurface](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Rules/SnapToSurface.cs), [OpenFurniture](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/OpenFurniture.cs), [DrawDrawer](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/View/DrawDrawer.cs) |
| Kéo kệ bàn phím | [PullKeyboardTray](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/PullKeyboardTray.cs) |
| Mở tủ gương, tủ lavabo và cất đồ | [OpenCabinet](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/OpenCabinet.cs), [PlaceItem](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/PlaceItem.cs), [StoreInCabinet](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Rules/StoreInCabinet.cs) |
| Vị trí ngoài phòng tắm | Phòng tắm dùng [BathGrid](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/BathGrid.cs) và [CheckPlacement](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Rules/CheckPlacement.cs) trong thư mục **Rooms/Bathroom** |
| Tìm ô trong tủ bếp, xoay đĩa, xếp thìa | [OpenCabinet](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/OpenCabinet.cs), [FindStorageSlot](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Rules/FindStorageSlot.cs), [KitchenStorage](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenStorage.cs), [DrawRack](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawRack.cs) |
| Xoay, chèn hoặc chồng sách | [PickUpItem](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PickUpItem.cs) đọc hướng xoay. [PlaceItem](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PlaceItem.cs) chọn đích. [ArrangeBooks](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/ArrangeBooks.cs) tính thứ tự mới |
| Đồ bị che trong phòng khách | [SortLayers](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/View/SortLayers.cs) quyết định thứ tự vẽ. [CheckPlacement](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Rules/CheckPlacement.cs) kiểm tra chỗ trống |
| Gom đồ và mở giỏ | [CarryBasket](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs) quản lý các ô. Xem cách dùng ở [phòng tắm](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/UseBasket.cs), [bếp](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/UseBasket.cs) và [phòng khách](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingDemo.cs) |

## 4. Khi thêm chức năng

- Nếu chỉ đổi cách vẽ, bắt đầu từ `View`. Nếu vật nhìn như còn chỗ nhưng bị từ chối, kiểm tra `Rules` và vị trí đặt thử trong `Actions`.
- Mỗi phòng cung cấp cách chọn và đặt đồ riêng cho [RoomDrag](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs). Chỉ sửa phần dùng chung khi muốn cả bốn phòng cùng đổi cách nhận thao tác.
- Khi tách thêm một hành động, giữ đúng `namespace` và tên lớp của phòng. Ví dụ `BeOCD.KitchenV3` là tên nhóm mã của bếp. Đặt file mới cạnh các hành động cùng loại và gọi hàm mới từ luồng đang có.
- Sau khi sửa, thử nhặt, thả hợp lệ, thả sai, hủy và trở lại phòng từ sảnh.

## 5. Tìm bài kiểm tra trong Unity

Mỗi bộ có hàm `Run` trong thư mục `Editor`. Bấm vào tên để xem các tình huống được thử. Nếu sửa `RoomDrag`, kiểm tra cả bốn phòng và cả lượt chơi Nhà 01.

| Bộ kiểm tra | Tình huống nên đọc trước |
| --- | --- |
| [HouseCheck](../FG_BeOCD/Assets/_Game/House01/Editor/HouseCheck.cs) | Di chuyển, cầu thang, chuyển phòng, thư của Lan, cả tám tổ hợp dấu khi bàn giao và chơi lại |
| [WarmOakPlayCheck](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Editor/WarmOakPlayCheck.cs) | Tủ áo, kệ bàn phím, ghế và va chạm |
| [BathV3PlayCheck](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Editor/BathV3PlayCheck.cs) | Giỏ, kệ tủ, vùng ống nước |
| [KitchenPlayCheck](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Editor/KitchenPlayCheck.cs) | Rãnh, ngăn kéo, xoay và xếp lồng |
| [LivingCheck](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Editor/LivingCheck.cs) | Sách, ngăn TV và thứ tự lớp che |

Để chạy riêng LN01–LN06 cùng các bước kiểm tra Nhà 01, mở Unity ở chế độ chạy tự động với tham số `-batchmode -projectPath "<đường dẫn đầy đủ tới FG_BeOCD>" -executeMethod BeOCD.House01.HouseCheck.Run -screen-width 1280 -screen-height 720 -logFile "<đường dẫn tới tệp nhật ký>"`. Dùng bản sao dự án nếu cần giữ ảnh duyệt cũ. Bộ kiểm tra ghi ảnh vào `ArtPreviews/House01_Welcome/Unity` rồi tự thoát. Dòng `House01 batch exit 0` xác nhận đã chạy hết.

Bài thử dùng chuột và phím mô phỏng. Để thử đủ các nhánh trong cùng lượt, nó dựng bố cục mẫu phòng khách, thay đổi vị trí sách và muỗng trong dữ liệu thử rồi quay lại sảnh sau mỗi kết thúc. Thứ tự áo được thay bằng thao tác kéo trên thanh treo. Xem [ảnh đối chiếu thư, bàn giao và hai đoạn kết](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters).
