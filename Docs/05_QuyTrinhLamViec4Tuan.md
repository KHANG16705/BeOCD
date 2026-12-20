# 05 · Quy trình làm việc 4 tuần cho nhóm BeOCD

[Trang chủ](../README.md) · [Cách chơi](01_ThietKeVaCachChoiNha01.md) · [Kéo thả dùng chung](03_KeoThaVaCham.md) · [Tra cứu code](04_DocCodeTheoHanhDong.md)

**Mục tiêu đầu tiên là chơi được một lượt ngắn ngay cuối tuần 1.** Từ sảnh, người chơi lên xuống cầu thang, vào được cả bốn phòng, kéo một món trong mỗi phòng và quay lại mà đồ vẫn ở chỗ vừa đặt.

Kế hoạch giả định ngày đầu chỉ có asset. Cả bốn người đều lập trình. Việc tạo hình bằng AI nằm ngoài lịch này. Tên file theo cấu trúc dự án hiện có để nhóm có thể mở bản mẫu đối chiếu. Nếu đang làm trên bản đã chạy, giữ nguyên bản đó và dùng từng mốc bên dưới để kiểm tra hoặc thực hành trên nhánh riêng.

[Tuần 1](#tuan-1) · [Tuần 2](#tuan-2) · [Tuần 3](#tuan-3) · [Tuần 4](#tuan-4) · [Ghép 4 phòng](#ghep-phong) · [GitHub](#github) · [Kiểm thử](#kiem-thu)

## Lịch bàn giao nhanh

| Tuần | Khang | Huy | Đạt | Phong | Cả nhóm cùng thử |
| --- | --- | --- | --- | --- | --- |
| 1 | Tạo project, làm kéo thả mẫu ở phòng tắm, nối sảnh | Đĩa và bàn ăn | Laptop và bàn học | Sách và bàn trà, dữ liệu thoại mẫu | Vào đủ bốn phòng, mỗi phòng đặt được một món |
| 2 | Giỏ chung, hai tủ tắm, chuyển trạng thái chơi | Giá đĩa, tủ và ngăn kéo | Tủ áo, ghế, khay bàn phím | Kệ sách, ngăn TV, hội thoại | Hủy kéo không mất đồ, quay lại phòng giữ tiến độ |
| 3 | Menu, đếm tiến độ, tạo prefab và ghép nhà | Bàn giao bếp đủ đồ | Bàn giao phòng ngủ đủ đồ | Bàn giao phòng khách và toàn bộ thoại | Chơi từ menu đến kết màn |
| 4 | Kiểm tra nhà và tắm, xuất bản chạy thử | Kiểm tra bếp, thử chéo phòng ngủ | Kiểm tra phòng ngủ, thử chéo phòng khách | Kiểm tra phòng khách, thử chéo tắm và sảnh | Hoàn thành một lượt trên máy thứ hai |

## Ai phụ trách phần nào?

Các đường dẫn dưới đây tính từ [FG_BeOCD/Assets/_Game](../FG_BeOCD/Assets/_Game). Trong bảng từng tuần, đọc tên file theo thư mục của người phụ trách. Ví dụ, `Actions/PickUpItem.cs` của Huy nằm ở `Rooms/Kitchen/Actions/PickUpItem.cs`.

| Người | Thư mục chính | Chịu trách nhiệm khi bàn giao |
| --- | --- | --- |
| **Khang · trưởng nhóm** | [Shared](../FG_BeOCD/Assets/_Game/Shared), [House01](../FG_BeOCD/Assets/_Game/House01) trừ `Dialogue`, [Rooms/Bathroom](../FG_BeOCD/Assets/_Game/Rooms/Bathroom) | Hệ thống chung, sảnh, menu, phòng tắm, tiến độ, ghép phòng và bản chạy Windows |
| **Huy** | [Rooms/Kitchen](../FG_BeOCD/Assets/_Game/Rooms/Kitchen) | Mặt bếp, tủ, ngăn kéo, giá, xoay và xếp lồng |
| **Đạt** | [Rooms/Bedroom](../FG_BeOCD/Assets/_Game/Rooms/Bedroom) | Kệ, tủ áo, thanh treo, ngăn kéo, ghế và khay bàn phím |
| **Phong** | [Rooms/LivingRoom](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom), [House01/Dialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue) | Phòng khách và **toàn bộ hội thoại** mở đầu, bốn phòng, kết màn |

**Thứ tự phụ thuộc.** Khang chốt cấu trúc và cách gọi phần dùng chung trước. Ba người còn lại dựng scene riêng song song. Khi kéo thử được ở phòng tắm, các phòng nối vào cùng `RoomDrag`. Mỗi người bàn giao scene của mình, Khang tạo prefab và ghép vào nhà. Phong có thể soạn thoại từ ngày đầu, sau đó nối vào các trạng thái do Khang cung cấp.

**Cách đọc tên file.** File `.cs` chứa code. File `.json` chứa dữ liệu như danh sách món, tọa độ và lời thoại. File `.unity` là scene để mở trong Unity. Một lớp C# có từ khóa `partial` có thể chia ra nhiều file. Ví dụ, Khang viết `EnterRoom.cs` và Phong viết `AdvanceDialogue.cs` cho cùng lớp `HouseDemo`. Chỉ gắn một component `HouseDemo` trên đối tượng điều khiển nhà.

<a id="tuan-1"></a>
## Tuần 1 · Dựng khung và ghép thử bốn phòng

### Ngày 1–2 · Cả nhóm bắt đầu cùng lúc

| Người | File viết trước | Kết quả cần đưa cho nhóm |
| --- | --- | --- |
| **Khang** | `Shared/View/RoomCamera.cs`, `Shared/View/RoomCanvas.cs`, `House01/HouseDemo.cs`, `House01/HouseVisit.cs` | Tạo project Unity 6000.6.0f1, khung 16:9 và scene `House01.unity`. Công bố tên bốn phòng, thứ tự cửa, cách bật tắt điều khiển và ví dụ một vật có ID, pivot, mặt đặt. |
| **Huy** | `KitchenDemo.cs`, `KitchenGrid.cs`, `View/DrawRoom.cs`, `Manifest.json` | Dựng `Kitchen.unity`. Hiển thị một chiếc đĩa và xác định mép bàn ăn. |
| **Đạt** | `WarmOakDemo.cs`, `WarmOakGrid.cs`, `Rules/BedroomItems.cs`, `View/DrawItems.cs`, `Layout.json` | Dựng `Bedroom.unity`. Hiển thị laptop trên sàn và xác định vùng mặt bàn. |
| **Phong** | `LivingDemo.cs`, `LivingLayout.cs`, `View/DrawRoom.cs`, `Inventory.json` và `House01/Dialogue/Story.vi.json` | Dựng `LivingRoom.unity` với một quyển sách và bàn trà. Soạn một câu mở đầu, một câu khi vào phòng và một câu kết để thử chuyển trạng thái. |

**Để các phòng có thể làm song song**, Khang đưa bản nền lên `dev` ngay ngày 1. Mỗi người tạo nhánh từ bản nền, mở đúng project `FG_BeOCD` rồi làm trong thư mục của mình. Lúc này `HouseVisit` chỉ cần giữ đối tượng phòng, camera và script điều khiển. Chỉ thêm tham chiếu tới `LivingDemo`, `KitchenDemo`, `WarmOakDemo` và `BathroomV3` khi các lớp tương ứng đã có trên nhánh tích hợp.

**Bàn giao ngày 2.** Khang ghép phần camera và khung sảnh đã biên dịch được vào `dev`. Huy, Đạt và Phong cập nhật nhánh của mình rồi thử chạy scene riêng. Mỗi phòng có một camera và một script điều khiển chính. Khi một phòng chưa sẵn sàng, Khang có thể dùng một phòng mẫu để thử cơ chế vào và ra.

### Ngày 3–5 · Nhặt một món rồi nối cửa

1. **Khang làm mẫu trước.** Viết `Shared/DragDrop/RoomDrag.cs`. Trong `Rooms/Bathroom`, viết `BathroomV3.cs`, `BathGrid.cs`, `View/DrawRoom.cs`, `Actions/PickUpItem.cs` và `Actions/PlaceItem.cs`. Dùng một chai trên máy giặt để thử nhấc, thả lên kệ, thả sai và hủy bằng Esc.
2. **Huy, Đạt và Phong nối song song.** Mỗi người viết `Actions/PickUpItem.cs` và `Actions/PlaceItem.cs` của phòng mình. Huy và Phong thêm `Rules/CheckPlacement.cs`. Đạt thêm `Rules/CheckCollision.cs` và `Rules/SnapToSurface.cs`. Chỉ cần một mặt đặt hợp lệ, một mép bị từ chối và thao tác trả đồ về chỗ cũ.
3. **Trong lúc các phòng nối kéo thả**, Khang viết phần tối thiểu của `House01/HallMap.cs`, `Actions/MovePlayer.cs`, `Actions/HandleInput.cs`, `Actions/EnterRoom.cs` và `View/DrawHall.cs`. Cho nhân vật đi tới bốn cửa, đổi tầng và về sảnh. Bắt đầu bằng một nút Chơi và một nhân vật mặc định.
4. **Ngày 5**, từng người gửi scene qua pull request. Khang thử phòng đầu tiên ngay khi nhận được, sau đó nối ba phòng còn lại theo [bảng ghép phòng](#ghep-phong). Dùng prefab thử nếu chưa có đủ dữ liệu để chạy công cụ dựng phòng hoàn chỉnh.

### Phần dùng chung cần thống nhất trước khi ghép

| Khang cung cấp | Chủ phòng nối vào bằng cách nào? |
| --- | --- |
| `RoomCamera.cs` và `RoomCanvas.cs` | Dùng chung cách hiển thị và đổi tọa độ chuột. Thử nhấc đúng điểm vừa bấm ở cửa sổ nhỏ và toàn màn hình. Giữ lưới isometric 128×64, tỷ lệ và pivot của từng món. |
| [RoomDrag.cs](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) | Mỗi phòng tạo một bộ xử lý kéo. Truyền cách tìm điểm đặt (`resolve`), cách ghi vị trí khi thả đúng (`commit`) và cách trả về chỗ cũ khi hủy (`restore`). Khi rê chỉ xem trước, thả đúng mới ghi dữ liệu. |
| `HouseVisit.cs` | Chủ phòng cho Khang biết cách đọc danh sách đồ, món đang cầm, giỏ và tủ đang mở. Khang dùng dữ liệu này để chặn ra sảnh giữa thao tác và đếm số món còn lại. |

Ví dụ với laptop, Đạt xác định mặt bàn đủ chỗ và vật nào đang chiếm chỗ. `RoomDrag` nhận thao tác chuột và Esc. Khi thả hợp lệ, Đạt ghi vị trí mới, sau đó Khang đọc lại tiến độ. Xem [luật kéo thả và va chạm](03_KeoThaVaCham.md) để thống nhất cách xử lý mép, chiều cao và che khuất.

**Nghiệm thu tuần 1.** Cả nhóm thử cùng một bản `dev`. Vào lần lượt bếp → ngủ → tắm → khách. Trong mỗi phòng, kéo một món, thả sai một lần, thả đúng rồi ra sảnh. Mở lại phòng đầu tiên và kiểm tra vị trí đã đặt. Ghi lỗi theo từng phòng.

<a id="tuan-2"></a>
## Tuần 2 · Hoàn thiện tương tác riêng và hội thoại

**Thứ hai**, Khang bàn giao `Shared/Carry/CarryBasket.cs` cho bếp, tắm và khách. Mỗi phòng tạo giỏ sáu ô riêng. Phong và Khang thống nhất tên trạng thái thoại trước khi viết hai phía. Đạt có thể làm tủ áo ngay.

| Người | File cần viết hoặc bổ sung trong tuần | Nghiệm thu ở scene riêng |
| --- | --- | --- |
| **Khang** | Trong phòng tắm, viết `Actions/UseBasket.cs`, `Actions/OpenCabinet.cs`, `Rules/StoreInCabinet.cs`, `Rules/CheckPlacement.cs`, `Rules/CheckItems.cs`, `View/DrawControls.cs` và `View/ShowHint.cs`. Nối `Layout.json`, `Manifest.json`, `RoomSetup.json`. | G để gom, B mở giỏ. Chuyển đồ giữa phòng và hai tủ, thử kệ vướng ống nước. Đóng rồi mở lại vẫn đủ đồ. |
| **Huy** | Viết `Actions/OpenCabinet.cs`, `Actions/UseBasket.cs`, `KitchenDrag.cs`, `KitchenStorage.cs`, `Rules/CheckStorage.cs`, `Rules/FindStorageSlot.cs`, `View/DrawCabinet.cs` và `View/DrawRack.cs`. | Mở riêng từng tủ và ngăn. Đĩa nghiêng, cốc úp, thìa và nĩa xếp lồng. Rê ra ngoài rồi hủy không làm mất ô cũ. |
| **Đạt** | Viết `Actions/OpenFurniture.cs`, `Actions/PullKeyboardTray.cs`, `WarmOakRail.cs`, `WarmOakDetails.cs` và `View/DrawDrawer.cs`. Bổ sung luật va chạm và dữ liệu `ItemSizes.json`. | Cửa trượt mở hết mới lấy áo. Chen áo rồi hủy trả đúng thứ tự. Thử áo gấp, quần, hai ngăn tủ, ghế chắn đường và bàn phím đi theo kệ. |
| **Phong** | Trong phòng khách, viết `Actions/ArrangeBooks.cs` và `View/SortLayers.cs`, bổ sung `LivingLayout.cs` và `Actions/PlaceItem.cs`. Trong `House01/Dialogue`, viết `ShowDialogue.cs`, `AdvanceDialogue.cs` và hoàn thiện `Story.vi.json`. | Chen, xoay, chồng sách, mở bốn ngăn TV, chuyển cả khay trà. Thử một đoạn thoại với An và Nhi, qua câu cuối không nhặt nhầm đồ. |

**Thứ tư**, Khang ghép thoại vào `HouseDemo.cs` và `Actions/EnterRoom.cs` để các phòng thử ngay. Phong viết phần hiển thị và chuyển câu trong `House01/Dialogue`. Hai người dùng chung lớp `partial HouseDemo`, mỗi người sửa các file mình phụ trách. **Thứ sáu**, chạy cả bốn phòng từ Nhà 01. Sau khi quay lại phòng đã ghé, đồ và giỏ còn nguyên, thoại đầu phòng không lặp trong cùng lượt.

<a id="tuan-3"></a>
## Tuần 3 · Hoàn thiện màn hình chính và ghép toàn bộ nội dung

### Màn hình người chơi nhìn thấy

| Thứ tự | File chịu trách nhiệm | Hành vi cần có |
| --- | --- | --- |
| 1. Menu | Khang · `House01/View/DrawMenu.cs`, `HouseUI.cs`, `Actions/HandleInput.cs` | Tên game và sảnh minh họa. Bấm **Chơi**, **Cách chơi** hoặc **Chơi tiếp** khi có lượt đang dở. |
| 2. Chọn đơn và nhân viên | Khang · `View/DrawMenu.cs`, `HouseDemo.cs` | Chọn **Phi vụ tẩy trắng → An hoặc Nhi → Nhận đơn**. Quay lại trước khi nhận đơn vẫn giữ lượt cũ. |
| 3. Gặp Lan và vào phòng | Phong · ba file trong `Dialogue`. Khang · `HouseArt.cs`, `View/DrawFamily.cs`, `View/DrawHall.cs` | Lan đón người chơi ở cửa. Thoại ở phía trên. Lần đầu vào mỗi phòng có câu riêng. Nhân viên ẩn đi khi bắt đầu dọn. |
| 4. Dọn và theo dõi | Khang · `HouseVisit.cs`, `HouseUI.cs`, `HouseDemo.cs` | Hiện số món còn lại, gợi ý và nút **Ra sảnh**. Tính đồ đã cất theo vị trí hợp lệ, cho phép người chơi tự chọn thứ tự phòng. |
| 5. Kết màn | Phong · `Dialogue`. Khang · `View/DrawFamily.cs`, `View/ShowResult.cs` | Đủ 4/4, giỏ trống và đã nhả đồ thì chọn **Dọn tiếp** hoặc **Bàn giao**. Khi bàn giao, thử cả nhánh đủ ba dấu và nhánh Minh phát hiện. Hiện kết quả, **Chơi lại** và **Về menu**. |

### Bàn giao theo thứ tự

| Người | Đầu tuần | Giữa và cuối tuần |
| --- | --- | --- |
| **Khang** | Hoàn thiện menu và `Rooms/Bathroom/Editor/BathroomV3Scene.cs`. Thử đủ 65 món tắm, gồm 28 món có hình cận cảnh. | Hoàn thiện `House01/Editor/HouseScene.cs`. Sau khi nhận đủ bốn scene, dựng lại prefab, nối dữ liệu và chạy từ menu tới kết màn. |
| **Huy** | Bổ sung `View/DrawControls.cs`, `View/ShowHint.cs` và `Editor/KitchenScene.cs`. | Bàn giao `Kitchen.unity`, đủ 82 ID gồm cả 24 món mẫu. Kiểm tra giỏ, rãnh, ngăn và nhấc lần lượt từng món trong chồng. |
| **Đạt** | Hoàn thiện `WarmOakDemo.cs`, `WarmOakGrid.cs` và `Editor/WarmOakScene.cs`. | Bàn giao `Bedroom.unity`, đủ 50 món rời, 8 áo treo và ghế. Thử nhặt đồ bị che, kéo sát mép, mở tủ và thu khay. |
| **Phong** | Hoàn thiện `LivingDemo.cs`, `LivingLayout.cs` và `Editor/LivingScene.cs`. | Bàn giao `LivingRoom.unity`, đủ 55 món gồm 16 sách. Chạy lại toàn bộ `Dialogue` với hai nhân vật, kiểm tra kết màn chỉ phát một lần. |

### Nếu đưa lưu game sau khi thoát vào phạm vi phát hành

Bản mẫu hiện giữ tiến độ trong một lượt Play. **Chơi tiếp** sử dụng lượt đang mở. Các file dưới đây là đề xuất mới cho tính năng lưu ra đĩa.

- Khang chốt cấu trúc `Shared/Save/SaveData.cs` trước, sau đó viết `Shared/Save/SaveGame.cs` để đọc và ghi nhân vật, phòng, ID đồ và trạng thái đã xem thoại.
- Mỗi người viết `RoomSave.cs` trong phòng của mình. Huy lưu cả rãnh và lớp xếp, Đạt lưu thứ tự áo và vị trí ghế, Phong lưu tư thế sách và vật đi cùng khay, Khang lưu hàng kệ và giỏ phòng tắm.
- Chỉ lưu vị trí đã thả thành công. Thử đóng hẳn game, mở lại, kiểm tra từng phòng và bắt đầu đơn mới. Chỉ giới thiệu tính năng lưu lâu dài sau khi qua bài thử này.

**Nghiệm thu tuần 3.** Một người ngoài nhóm có thể tự bắt đầu, ghé bốn phòng theo thứ tự bất kỳ, quay lại phòng cũ, dọn hết và xem kết quả mà không cần mở scene bằng tay.

<a id="tuan-4"></a>
## Tuần 4 · Kiểm thử chéo và xuất bản Windows

**Đầu tuần**, chốt danh sách tính năng. Từng người hoàn thiện bài kiểm tra cho code của mình, sau đó đổi người chơi thử. Người phát hiện lỗi ghi cách lặp lại, người sở hữu file sửa, người báo lỗi thử lại.

| Người | File kiểm thử cần hoàn thiện | Việc thử chéo |
| --- | --- | --- |
| **Khang** | `House01/Editor/HouseCheck.cs`, `Rooms/Bathroom/Editor/BathV3PlayCheck.cs` | Thử bếp của Huy bằng chuột, mở và đóng tủ khi đang cầm món. Kiểm tra build Windows từ đầu tới cuối. |
| **Huy** | `Rooms/Kitchen/Editor/KitchenPlayCheck.cs` | Thử phòng ngủ của Đạt, nhấn Esc khi chen áo và kéo laptop ra ngoài khung. |
| **Đạt** | `Rooms/Bedroom/Editor/WarmOakPlayCheck.cs` | Thử phòng khách của Phong, rút sách giữa chồng, nhặt vật bị che và chơi lại bằng nhân vật còn lại. |
| **Phong** | `Rooms/LivingRoom/Editor/LivingCheck.cs`. Gửi Khang các tình huống thoại cần thêm vào `HouseCheck.cs`. | Thử phòng tắm và sảnh, cất món cuối rồi về menu, kiểm tra thoại không lặp khi quay lại. |

**Giữa tuần**, Khang tổng hợp lỗi. Ưu tiên lỗi không chạy, mất đồ, nhân đôi ID, kẹt điều khiển và không thể hoàn thành 4/4. Sau đó xử lý lỗi hình ảnh và câu chữ. Sửa phần dùng chung thì thử lại cả bốn phòng.

**Cuối tuần**, Khang mở Unity → **File → Build Profiles**, chọn Windows và kiểm tra `House01.unity` là scene khởi động. Xuất bản thử vào thư mục riêng. Một bạn khác chép cả thư mục build sang máy thứ hai, chạy file `.exe` và hoàn thành một lượt. Nếu đạt, nhóm thực hiện bước phát hành trong [quy trình GitHub](#github).

<a id="ghep-phong"></a>
## Khang ghép bốn phòng như thế nào?

**Scene** là nơi một thành viên mở phòng để làm và thử riêng. **Prefab** là gói đối tượng của phòng mà Nhà 01 tạo ra khi người chơi bước vào. Bản chạy bắt đầu ở [House01.unity](../FG_BeOCD/Assets/_Game/House01/Scenes/House01.unity). Cả bốn prefab nằm trong [House01/Rooms](../FG_BeOCD/Assets/_Game/House01/Rooms).

| Ô trong `HouseDemo.rooms` | Cửa và tầng | Scene nguồn | Script điều khiển | Prefab |
| --- | --- | --- | --- | --- |
| 0 | `Living` · trệt | [LivingRoom.unity](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Scenes/LivingRoom.unity) | `LivingDemo.cs` | `Living.prefab` |
| 1 | `Kitchen` · trệt | [Kitchen.unity](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Scenes/Kitchen.unity) | `KitchenDemo.cs` | `Kitchen.prefab` |
| 2 | `Bedroom` · trên | [Bedroom.unity](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Scenes/Bedroom.unity) | `WarmOakDemo.cs` | `Bedroom.prefab` |
| 3 | `Bath` · trên | [Bathroom.unity](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Scenes/Bathroom.unity) | `BathroomV3.cs` | `Bath.prefab` |

### Lần ghép thử cuối tuần 1

1. Người phụ trách phòng mở scene của mình, gom camera, nội thất, vật phẩm và script điều khiển vào một đối tượng cha. Chạy thử với một món thật, báo cho Khang tên script và cách biết phòng đang cầm đồ.
2. Khang tạo prefab thử bằng cách kéo đối tượng cha từ Hierarchy vào thư mục Project dành cho bản thử. Mở `House01.unity`, chọn đối tượng có `HouseDemo`, gắn camera sảnh vào `hallCamera`, đặt kích thước mảng `rooms` bằng 4 và kéo từng prefab vào đúng ô theo bảng.
3. Viết bản tối thiểu của `HouseVisit` nhận camera, script điều khiển và tình trạng đang kéo. Khi chưa có thoại, cho đi thẳng sang bước chờ nhả chuột. Mỗi lần chỉ bật camera của khu vực đang chơi.
4. Thử vào, đặt đồ, ra sảnh và quay lại. Nếu có hai hình phòng chồng lên nhau, kiểm tra đối tượng xem trước trong Editor và số lần tạo prefab. Nếu bấm nhầm cửa, kiểm tra thứ tự `rooms` trước khi sửa tọa độ.

### Khang và Phong nối tọa độ cửa với lời thoại

Khang chuẩn bị các lớp hình và vùng đi trong [hall.json](../FG_BeOCD/Assets/_Game/House01/Data/hall.json), điểm chân và diện tích nhân vật trong [cast.json](../FG_BeOCD/Assets/_Game/House01/Data/cast.json). Khang gửi tọa độ cửa cho Phong. Phong ghi vào [Story.vi.json](../FG_BeOCD/Assets/_Game/House01/Dialogue/Story.vi.json) một mục cho mỗi mã `Living`, `Kitchen`, `Bedroom`, `Bath`.

| Trường dữ liệu | Cách kiểm tra trong game |
| --- | --- |
| `label`, `lines` | Nhãn cửa đúng tên phòng, câu đầu khớp với nơi vừa vào. |
| `spawn` | Trong sảnh, nhân viên đi đến đúng ngưỡng cửa và quay về đó khi ra khỏi phòng. |
| `entry`, `entryScale` | Trong phòng, nhân viên đứng đúng cửa và có chiều cao phù hợp khi nói. |

Ví dụ, với bếp, Khang và Huy thử cửa thứ hai ở tầng trệt. Nếu vào đúng bếp nhưng người đứng sai vị trí trong lúc thoại, Phong kiểm tra `rooms.Kitchen.entry`. Nếu ra sảnh sai chỗ, kiểm tra `rooms.Kitchen.spawn`. Nếu hiện cả phòng khác, Khang kiểm tra `rooms[1]` trên `HouseDemo`.

### Khi đủ dữ liệu và scene của cả nhóm

1. Huy, Đạt, Phong và Khang lần lượt gửi **scene nguồn, dữ liệu và file `.meta` liên quan**. Chỉ Khang ghi bốn prefab tích hợp và scene Nhà 01. Hãy ghép các thay đổi nguồn vào `dev` trước khi tạo nhánh tích hợp.
2. Khang dùng [HouseScene.Build](../FG_BeOCD/Assets/_Game/House01/Editor/HouseScene.cs) theo [lệnh bên dưới](#kiem-thu). Công cụ mở từng scene, tìm đúng một script điều khiển, loại hình xem trước khi cần, đóng gói đối tượng rồi ghi bốn prefab và dựng lại Nhà 01. Công cụ yêu cầu các tham chiếu và dữ liệu đầy đủ, trong đó có 38 ảnh của sảnh.
3. Nếu thay liên kết trong Inspector, thêm đối tượng hoặc đổi scene nguồn, dựng lại prefab rồi thử cả phòng riêng và Nhà 01. Nếu chỉ đổi thân hàm C# và các liên kết giữ nguyên, thường chỉ cần biên dịch và chạy lại bài thử liên quan.
4. Khi chuyển sang bộ prefab hoàn chỉnh, bỏ liên kết với prefab thử. Xem `git diff` và chạy lại từ menu trước khi gửi pull request tích hợp.

### Luồng vào, ra và giữ tiến độ

| Sự kiện | Người xử lý | Kết quả |
| --- | --- | --- |
| Bấm cửa | Khang · [MovePlayer](../FG_BeOCD/Assets/_Game/House01/Actions/MovePlayer.cs) và [EnterRoom](../FG_BeOCD/Assets/_Game/House01/Actions/EnterRoom.cs) | Đi đến ngưỡng, tắt camera sảnh, tạo phòng lần đầu bằng `HouseVisit`. |
| Vào phòng lần đầu | Phong · [ShowDialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue/ShowDialogue.cs) và [AdvanceDialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue/AdvanceDialogue.cs) | Hiện câu của phòng. Hết thoại mở đầu chuyển sang `Hall`, hết thoại trong phòng chuyển sang `Release`, hết thoại kết chuyển sang `Exit`. |
| Nhả nút cuối | Khang · [HouseDemo](../FG_BeOCD/Assets/_Game/House01/HouseDemo.cs) | Đợi nhả chuột hoặc phím rồi bật script của phòng và chuyển sang `Clean`. |
| Dọn đồ | Chủ phòng cung cấp dữ liệu, Khang đọc bằng [HouseVisit.Scan](../FG_BeOCD/Assets/_Game/House01/HouseVisit.cs) | Đếm đồ rải rác đã thực sự đặt. Món trong giỏ vẫn còn phải cất. `Busy` cho biết đang thao tác, `InDetail` cho biết đang mở phần cận cảnh hoặc giỏ. |
| Ra sảnh rồi vào lại | Khang · `LeaveRoom` và `EnterRoom` | Tắt phòng bằng `SetActive(false)`. Khi quay lại, bật chính phòng đó và bỏ qua thoại đã nghe. |
| Đủ bốn phòng | Khang kiểm tra trong `LateUpdate`, Phong phụ trách thoại kết | Đợi người chơi nhả đồ, hiện bảng xác nhận một lần. Chỉ phát cảnh kết khi chọn **Bàn giao**. Nhận đơn mới khởi tạo lại bốn phòng. |

<a id="github"></a>
## Quy trình làm việc trên GitHub

Một **Issue** mô tả một việc có người phụ trách. Người đó tạo **nhánh** riêng, lưu từng thay đổi bằng **commit** và dùng **push** để đưa nhánh lên GitHub. **Pull request (PR)** là yêu cầu nhóm xem và ghép nhánh đó vào nhánh đích. **Merge** là bước ghép sau khi đã kiểm tra.

### Lần đầu bắt đầu dự án

- **Khang** tạo bản nền trên `dev` với project `FG_BeOCD`, `Assets`, `Packages`, `ProjectSettings`, `.gitignore` và cấu trúc thư mục thống nhất. Nếu nhóm dùng lại kho hiện tại, kiểm tra `dev` trên GitHub đã có `Assets/_Game/Rooms`, `House01` và `Shared` trước khi giao việc theo tài liệu này.
- **Ba thành viên còn lại** nhận quyền truy cập, tải kho và mở đúng thư mục `FG_BeOCD` trong Unity Hub. Ai đã có kho trên máy chỉ cần cập nhật nhánh. Khi thực hành từ asset, dùng bản nền học tập riêng để giữ nguyên bản chơi được.
- **Cả nhóm** dùng `dev` để ghép tính năng, `main` cho bản đã nghiệm thu. Mỗi nhiệm vụ dùng một nhánh ngắn hạn. Tránh bắt đầu từ các nhánh `feat/tv...` cũ.

Chạy lệnh sau nếu máy chưa có kho. Từ đây, mọi lệnh Git trong tài liệu đều chạy tại thư mục chứa `README.md` và `FG_BeOCD`.

```powershell
git clone --branch dev https://github.com/KHANG16705/BeOCD.git
Set-Location BeOCD
```

### Mỗi tuần và mỗi nhiệm vụ

| Thời điểm | Người làm | Việc cụ thể |
| --- | --- | --- |
| Thứ hai | Khang và cả nhóm | Chọn mục tiêu tuần. Tạo GitHub Issue cho từng việc khoảng 1–2 ngày, ghi người làm, file, việc phải chờ, người kiểm tra và điều kiện đạt. |
| Mỗi sáng | Từng thành viên | Cập nhật việc đã xong, việc hôm nay và phần đang chờ. Nếu cần người khác thay đổi hàm dùng chung, thống nhất tên hàm và tham số trước. |
| Khi xong một việc | Tác giả | Thử riêng, mở pull request (PR) vào `dev`, gắn Issue và ghi cách thử. Gửi sớm PR mà người khác đang chờ. |
| Khi có PR | Người kiểm tra | Đọc thay đổi, thử theo hướng dẫn, ghi lỗi hoặc duyệt. Huy kiểm tra Đạt, Đạt kiểm tra Phong, Phong kiểm tra Khang, Khang kiểm tra Huy. Người phụ trách phòng bị ảnh hưởng cùng thử khi thay `Shared`. |
| Cuối tuần | Khang và cả nhóm | Ghép các PR đã đạt, dựng lại prefab nếu cần, chạy một lượt trên `dev` và ghi lỗi còn lại vào tuần sau. |

Trên GitHub Projects, kéo thẻ theo thứ tự **Backlog → Ready → In Progress → In Review → Testing → Done**. Đưa thẻ về **In Progress** nếu còn lỗi. Chỉ đánh dấu **Done** khi PR đã ghép và thử lại trên `dev`.

### Ví dụ Huy làm tính năng xếp đĩa

**Issue minh họa #42 · Tự xoay đĩa khi vào rãnh.** Huy phụ trách, Khang kiểm tra. Cần `RoomDrag` và vùng rãnh đã định vị. Thử kéo một đĩa vào rãnh trống, rãnh đầy và nhấn Esc khi đang xoay. Đạt khi đĩa vào đúng rãnh, thả sai trở về vị trí cũ và tổng số đĩa không đổi.

**1. Tạo nhánh từ `dev` mới nhất.** Chạy `git status` trước. Nếu còn việc dở, lưu thay đổi trên đúng nhánh đang làm trước khi chuyển.

```powershell
git status
git switch dev
git pull --ff-only origin dev
git switch -c feature/42-kitchen-plate-rotation
```

**2. Sửa, thử, kiểm tra và đẩy nhánh.** Ví dụ này giả sử Huy chỉ sửa hai script đã có. Nếu tạo file mới, thêm cả file `.meta` do Unity sinh ra.

```powershell
git status --short
git diff
git add -- FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenStorage.cs FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawRack.cs
git diff --cached --stat
git diff --cached --check
git commit -m "feat(kitchen) rotate plates when hovering over a rack"
git push -u origin feature/42-kitchen-plate-rotation
```

**3. Mở PR trên GitHub.** Chọn `base = dev` và `compare = feature/42-kitchen-plate-rotation`. Gắn Issue #42 qua mục Development. Có thể dùng mẫu dưới đây và đánh dấu theo kết quả thực tế.

```text
Việc đã làm
- …

File hoặc scene bị ảnh hưởng
- …

Cách kiểm tra
1. …
2. …

Kết quả
- [ ] Chạy được scene riêng
- [ ] Thử lại trong Nhà 01
- [ ] Đã thử thả sai và hủy nếu có thay đổi kéo thả
- [ ] Đã kèm .meta cho asset hoặc script mới
- [ ] Đã ghi rõ có cần Khang dựng lại prefab hay không

Ảnh, log hoặc lỗi còn lại
- …
```

**4. Cập nhật khi `dev` đã đổi.** Trên nhánh tính năng đã lưu hết thay đổi, chạy `git fetch origin` rồi `git merge origin/dev`. Nếu có xung đột, dùng `git status` để tìm file. Hai người phụ trách thống nhất phần cần giữ, sửa file rồi `git add` đúng file và `git commit`. Chạy lại Unity và `git push` để cập nhật PR.

**5. Ghép và phát hành.** Sau khi được duyệt, ghép PR vào `dev`. Nếu thay đổi cần dựng lại nhà, Khang tạo nhánh tích hợp mới từ `dev` và gửi PR chứa bốn prefab hoặc scene đã thay đổi. Khi bản Windows đã qua kiểm tra cuối tuần 4, Khang tạo PR từ `dev` sang `main`, kiểm tra đúng commit đã thử, sau đó gắn phiên bản và tạo GitHub Release.

### Quy tắc tránh xung đột Unity

- Mỗi scene nguồn do một người ghi trong cùng thời điểm. Nếu hai người cùng sửa `.unity` hoặc `.prefab`, trao đổi trước, ưu tiên mở Unity và áp lại phần thay đổi nhỏ trên bản đã thống nhất. Nếu chưa rõ cách ghép, dùng `git merge --abort` để quay về trước lần merge đang dở.
- Đổi tên hoặc chuyển asset trong cửa sổ Project để giữ GUID. Commit cả asset và `.meta`, kể cả `.meta` của thư mục mới. Kiểm tra Inspector sau khi đổi tên.
- Chỉ đưa file liên quan vào PR. Loại `Library`, `Temp`, `Logs`, file IDE, bản build và ảnh thử ngoài phạm vi nhiệm vụ. Kiểm tra trước khi đưa thay đổi `Packages` hoặc `ProjectSettings` cho Khang duyệt.

<a id="kiem-thu"></a>
## Chạy công cụ ghép phòng và kiểm thử

Các lệnh sau dành cho giai đoạn đã viết xong công cụ trong `Editor`. Chạy PowerShell ở gốc kho trên một bản làm việc đã lưu, đóng Unity đang mở cùng project. Thay đường dẫn Unity nếu máy cài ở nơi khác. Các bài thử có thể ghi lại ảnh vào `ArtPreviews`.

**Dựng lại Nhà 01.** Lệnh này ghi lại prefab và scene tích hợp. Kiểm tra `git status` trước và xem các file thay đổi sau khi chạy. Việc xuất file Windows thực hiện riêng ở tuần 4.

```powershell
$unity = 'D:\Python\6000.6.0f1\Editor\Unity.exe'
$project = (Resolve-Path .\FG_BeOCD).Path
$log = Join-Path $env:TEMP 'BeOCD-HouseBuild.log'
$unityArgs = @('-batchmode', '-projectPath', ('"' + $project + '"'),
    '-executeMethod', 'BeOCD.House01.HouseScene.Build',
    '-logFile', ('"' + $log + '"'), '-quit')
$job = Start-Process -FilePath $unity -ArgumentList $unityArgs -WindowStyle Hidden -PassThru -Wait
if ($job.ExitCode -ne 0) { throw "Dựng Nhà 01 thất bại. Xem $log" }
git status --short
```

**Chạy một bộ kiểm thử.** Đặt `$method` theo bảng. Khi nghiệm thu toàn bộ, chạy lần lượt bốn phòng rồi tới cả nhà. Mỗi hàm `Run` tự thoát Unity sau khi mô phỏng xong thao tác, vì vậy lệnh kiểm thử bỏ tham số `-quit`. Giữ lại log và mã commit của lần thử.

| Người | Phạm vi | Giá trị `$method` |
| --- | --- | --- |
| Khang | Cả nhà | `BeOCD.House01.HouseCheck.Run` |
| Khang | Tắm | `BeOCD.BathV3.BathV3PlayCheck.Run` |
| Huy | Bếp | `BeOCD.KitchenV3.KitchenPlayCheck.Run` |
| Đạt | Ngủ | `BeOCD.WarmOak.WarmOakPlayCheck.Run` |
| Phong | Khách | `BeOCD.LivingRoom.LivingCheck.Run` |

```powershell
$unity = 'D:\Python\6000.6.0f1\Editor\Unity.exe'
$project = (Resolve-Path .\FG_BeOCD).Path
$method = 'BeOCD.House01.HouseCheck.Run'
$log = Join-Path $env:TEMP "$method.log"
$unityArgs = @('-batchmode', '-projectPath', ('"' + $project + '"'),
    '-executeMethod', $method, '-logFile', ('"' + $log + '"'))
$job = Start-Process -FilePath $unity -ArgumentList $unityArgs -WindowStyle Hidden -PassThru -Wait
if ($job.ExitCode -ne 0) { throw "Kiểm thử thất bại. Xem $log" }
Select-String -LiteralPath $log -Pattern ' PASS | FAIL '
```

**Điều kiện bàn giao chung.** Dự án mở được trên máy khác, Console không có lỗi biên dịch, Inspector không thiếu script, bốn cửa dẫn tới đúng phòng, dọn được 4/4, thoại kết chỉ phát một lần và chơi lại tạo lượt mới. Ghi rõ phần nào chưa kiểm tra trong PR phát hành.
