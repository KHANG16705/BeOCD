# Kéo thả dùng chung trong FG_BeOCD

Xem [bản đồ code theo hành động](06_DocCodeTheoHanhDong.md) để tìm nhanh file xử lý nhặt, thả, mở ngăn kéo và kiểm tra vị trí trong từng phòng.

Mở project `FG_BeOCD`, vào **Tools → BeOCD**, chọn một trong bốn lệnh dưới đây rồi bấm **Play**. Mỗi scene tạo một phiên [RoomDrag](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) riêng. Dữ liệu đồ vật và giỏ thuộc về phiên chơi của phòng.

| Mở demo | Cách thử | Phần phòng tự xử lý |
| --- | --- | --- |
| [Open Bedroom Warm Oak](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity) | Kéo laptop lên bàn, áo lên kệ, thử di chuyển ghế và kéo khay bàn phím | [WarmOakDemo](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDemo.cs) nhấc ngay lúc bấm. Vùng đỡ, thứ tự che khuất, cửa trượt, ngăn kéo và khay vẫn dùng hình học phòng ngủ. |
| [Open Bathroom V3](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Scenes/Bathroom_V3_Demo.unity) | Nhấn G, bấm món cần gom, dùng B mở giỏ. Kéo mỹ phẩm lên tủ gương và đồ vệ sinh vào tủ lavabo | [BathroomV3](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/BathroomV3.cs) xử lý đồ đi theo ghế hoặc khay, ống thoát nước, tủ giấy, hai khoang cận cảnh và chức năng kiểm tra phân loại. |
| [Open Kitchen V3](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Scenes/Kitchen_V3_Demo.unity) | Kéo đĩa qua hai rãnh, kéo cốc vào giá inox rồi thử cất cốc ở tủ bình | [PlaceItem](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Actions/PlaceItem.cs) chọn mặt phẳng hoặc rãnh. [FindStorageSlot](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Rules/FindStorageSlot.cs) tìm ô trống. [KitchenDrag](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenDrag.cs) vẽ lớp kéo. [KitchenStorage](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenStorage.cs) xử lý xoay, úp và xếp lồng. |
| [Open Living Room 55](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Scenes/LivingRoom_55_Demo.unity) | Nhấn món để xem tên, kéo vào giá và dùng chuột phải để xoay sách | [SortLayers](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/View/SortLayers.cs) xếp lớp che, [PickUpItem](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Actions/PickUpItem.cs) chọn theo pixel. [ArrangeBooks](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Actions/ArrangeBooks.cs) xử lý các hàng sách. |

## Thao tác và khác biệt giữa bốn phòng

Giữ chuột trái để kéo trong tab Game. Đưa vật qua đích để xem thử. Nhả để đặt, hoặc giữ chuột và nhấn **Esc** để hủy. Với tủ, ngăn kéo và cửa, kiểm tra nút và vùng tay nắm trước khi bắt đầu một lượt kéo. Giao diện chọn đích và quy tắc nhận đồ thuộc từng phòng.

| Phòng | Nguồn và cách nhặt | Đích đặc biệt | Thử tình huống dễ lỗi |
|---|---|---|---|
| Ngủ Warm Oak | 50 món, 8 áo trên thanh và ghế. Nhấc đồ rời ngay khi bấm, Shift ưu tiên vật phía sau | Mặt bàn, ray bàn phím, kệ áo, ngăn kéo, giường. Ghế di chuyển trên sàn | Kéo bàn phím vào khay, đẩy vào rồi kéo ra. Kiểm tra vị trí, bóng và khả năng nhặt lại |
| Tắm V3 | 65 món, 58 món vào được giỏ. Shift giúp nhặt phía sau. Bấm G rồi bấm từng món hoặc kéo trực tiếp | 28 món cất trong tủ. Chọn tủ gương hoặc lavabo rồi đặt trên kệ, chừa vùng ống nước | Thử vị trí vướng ống, đổi tủ khi giỏ còn đồ, hủy và kiểm tra lại ô nguồn |
| Bếp V3 | 82 ID gồm 24 món mẫu và 58 món ngoài phòng. Bấm lại để chọn phía sau. G/B có nút chuột tương ứng | Ba tủ và ba ngăn. Giữ trên mặt tủ khoảng 0,35 giây để mở. Đĩa nghiêng, cốc úp, mỗi cột thìa hoặc nĩa chứa tối đa hai chiếc cùng loại | Rê qua rãnh đúng rồi ra ngoài. Thử nhấc chiếc dưới trước, sau đó lấy chiếc trên. [Ảnh từng bước](../FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/README.md) |
| Khách 55 | Bấm để xem tên. G gom từng món, B mở giỏ. Nhấn phải khi đang kéo sách để đổi tư thế | [Giá Bốn Mùa](02_HuongDan_ThietKe_Asset_Isometric.md#sach-bon-mua), bốn ngăn TV, khay trà, giỏ ô và sofa. Giữ toàn cảnh khi thao tác | Chèn vào cả hai nửa gáy, hủy khi hàng đã dạt sang bên, rút giữa chồng và mở lại ngăn có remote |

## Tên món và vùng nhận chuột

Mỗi phòng truyền hàm lấy tên vào `RoomDrag` qua đối số `itemName`. Sau khi nhận diện món, `Begin` hoặc `BeginWorld` ghi nhận tên ngay lúc nhấn. Nếu gom thẳng vào giỏ, gọi `Identify` ở nhánh bỏ qua kéo. Dùng `Caption(hint)` trong thanh thông báo dưới khung chơi để ghép tên với gợi ý của phòng. Tên được giữ khi kéo và tối đa 2,1 giây sau khi nhả. Esc hoặc lần nhấn mới xóa tên cũ.

Trong phòng khách, chọn món theo pixel hiện ra sau khi vẽ các lớp phía trước, kể cả khi sprite lật ngang. Kiểm tra va chạm theo kích thước vật trên mặt đỡ. Mỗi tầng sách che riêng phần vượt lên từ tầng dưới. Thành kéo gần người chơi, lưng sofa và tay vịn cũng tham gia kiểm tra điểm bấm.

[Ảnh kiểm tra che khuất](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/05_Visibility.png) · [Kết quả Play Mode bốn phòng](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/PlayMode.txt)

## Phần dùng chung

- `Read(camera)` đọc chuột trái, Shift, Esc và vùng hiển thị. Vị trí chuột được đổi sang pixel bằng hàm của từng phòng. Nhấn bên ngoài rồi rê vào phòng khi còn giữ chuột sẽ không nhấc đồ.
- `Begin(item, anchor)` giữ khoảng cách từ con trỏ đến điểm neo. Với SpriteRenderer, dùng `BeginWorld` để cộng độ lệch trước khi làm tròn. Cách này giữ đúng ô khi điểm cầm ở giữa hai pixel.
- Phòng tắm, bếp và khách dùng ngưỡng 3 px của khung logic. Bấm nhẹ gọi thao tác chọn, gom hoặc xem tên tùy phòng. Ở phòng ngủ, đồ rời dùng ngưỡng 0, áo treo dùng ngưỡng 3 px. [WarmOakRail](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakRail.cs) dùng cùng RoomDrag, giữ thứ tự cũ khi hủy và chỉ chen áo khi thả trên thanh. Cửa phải mở hết. Một lần bấm chỉ bắt một món. Sau khi vượt ngưỡng, rê ngược về điểm cũ vẫn là kéo.
- `Step()` tính đích xem trước khi bắt đầu kéo, khi con trỏ đổi vị trí và ngay khi nhả. Nếu bề mặt thay đổi dưới con trỏ đứng yên, dùng `Step(geometryChanged:true)`. Hoạt ảnh riêng như xoay đĩa vẫn cần cập nhật khung hình khi chuột đứng yên.
- Khi nhả, chỉ phương án có `Accepted` mới gọi `commit`. Bấm chọn rồi bấm nơi đặt dùng `Place` với cùng quy tắc. Esc, mất tiêu điểm, tắt component và nhả ngoài vùng camera phải trả vật về nguồn. Thả sai gọi `restore` rồi `reject` nếu phòng khai báo các hàm này.
- Giữ nguyên dữ liệu vị trí và ô giỏ trong quá trình xem trước. Nếu dùng [CarryBasket](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs), chỉ bỏ ID khỏi giỏ sau khi đặt thành công. Chuyển cảnh và lưu trạng thái là chức năng riêng.

### Trạng thái của một lượt kéo

| Thời điểm | Dữ liệu trong `RoomDrag` | Việc của phòng |
|---|---|---|
| Nhấn mới trong camera | `Pressed`, `Point`, `Origin` | Chọn món từ lớp đang thấy, kiểm tra vùng khóa hoặc nút trước khi gọi `Begin` |
| Đã bắt món | `Active`, `Item`, `Offset = anchor − Point` | Giữ nguyên nguồn, ghi tên. Tách điểm cầm khỏi điểm tiếp xúc đáy |
| Vượt ngưỡng | `Moving`, `Preview` | Dùng con trỏ để chọn vùng đích. Khi cần giữ điểm cầm, dùng điểm neo đã cộng độ lệch. Vẽ cả nhóm dự kiến nếu vật đỡ hoặc sách khác sẽ di chuyển |
| Nhả trong camera | `Step` giải lại ở tọa độ cuối và kết thúc trạng thái cầm trước callback | Dùng tham số item và plan trong callback. Không đọc lại `drag.Item` sau khi phiên đã tách |
| Hủy hoặc từ chối | `Cancel` gọi hàm khôi phục nếu có. Thả sai còn gọi hàm báo lỗi | Khôi phục hình, lớp vẽ và bóng. Giữ ID ở ô cũ, cả hàng sách hoặc nhóm vật con ở nguồn |

**Ví dụ cần tính lại khi chuột đứng yên.** Cửa đang trượt, khay vừa mở hết hoặc người chơi vừa bấm phải đổi tư thế sách đều có thể làm đích đổi tính hợp lệ. Gọi `Step(true)` khi hình học thay đổi. Khi điểm và hình học cùng giữ nguyên, bộ điều khiển có thể dùng lại kết quả xem trước.

### Giỏ sáu ô và dữ liệu giữa các phòng

Phòng tắm, bếp và khách dùng cùng lớp `CarryBasket`. Phòng ngủ Warm Oak xử lý trực tiếp trong phòng. Mỗi demo hiện khởi tạo dữ liệu riêng trong phiên Play.

1. `SetCollecting(true)` mở giỏ và bật gom. `SetVisible(false)` ẩn giỏ và tắt gom, giữ lại đồ.
2. Kiểm tra điều kiện được mang của phòng trước khi gọi `TryStore(id, preferred)`. Nếu ô chọn đã có đồ, món mới dùng ô trống khác. Khi giỏ đầy, món mới ở nguyên nguồn. Kéo ID đã có sang ô khác trong giỏ sẽ hoán đổi hai ô.
3. Khi kéo ra, dùng `Find(id)` để kiểm tra ô theo ID hiện tại. Chỉ gọi `Remove(id)` sau khi đích nhận món. Đặt thất bại hoặc Esc giữ ô cũ.
4. Khi triển khai chuyển phòng, cần một phiên sở hữu giỏ, mã vật duy nhất giữa phòng và cơ chế lưu nguồn. Các demo hiện chưa mang đồ xuyên scene hay lưu sau khi thoát Play.

## Tích hợp phòng tiếp theo

Đặt script mới trong thư mục phòng. Dùng namespace `BeOCD.DragDrop`. Không cần sửa bộ điều khiển chung để thêm loại đồ. Khung tích hợp dưới đây minh họa một phòng dùng ID kiểu int. Các hàm chọn vật, tính vị trí, vẽ, ghi dữ liệu và hoàn tác do phòng cung cấp.

```csharp
struct Plan : IDropPlan
{
    public Vector2Int position;
    public string error;
    public bool Accepted => error == null;
}

RoomDrag<int, Plan> drag;

void Awake()
{
    drag = new RoomDrag<int, Plan>(Pixel, Resolve, Commit,
        click: SelectItem, reject: ShowError, restore: RestoreView,
        itemName: id => labels[id]);
}

void Update()
{
    bool cancelled = drag.Read(roomCamera);
    if (cancelled) return;
    if (drag.EscapePressed) { CloseOrDeselect(); return; }
    if (!drag.Inside) return;
    if (drag.Pressed && TryPick(drag.Point, out int id))
        drag.Begin(id, AnchorOf(id));
    if (drag.Step(geometryChanged: geometryChanged) && drag.Moving)
        DrawPreview(drag.Item, drag.Preview);
    DrawBottomBar(drag.Caption());
}

void OnDisable() => drag?.Cancel();
void OnApplicationFocus(bool focused) { if (!focused) drag?.Cancel(); }
```

`Pixel(Vector3)` trả về tọa độ pixel. `Resolve(id, point)` kiểm tra bề mặt dưới con trỏ và dùng `point + drag.Offset` khi tính vị trí chân vật. `drag.Carry(rect)` dịch hình theo chuột. `Commit(id, plan)` cập nhật dữ liệu và hình cuối. `RestoreView(id)` dọn hình xem trước và khôi phục hình gốc. Phòng cung cấp bảng `labels`, cờ `geometryChanged` và hàm `DrawBottomBar`. Nếu dùng OnGUI, đọc `drag.Caption()` khi vẽ để tên tự hết hạn cả lúc con trỏ ra ngoài camera.

## Kiểm thử

Chạy lần lượt các phương thức sau trong Unity batch Play Mode với `-batchmode -disableBurstCompilation -projectPath <đường dẫn project> -executeMethod <phương thức> -logFile <tệp log>`. Dùng một bản sao khi project chính đang mở. Các bài kiểm thử dùng thiết bị đồ họa để so ảnh và tự thoát khi xong, nên bỏ cờ `-quit` và `-nographics`.

- [Phòng ngủ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) dùng `BeOCD.WarmOak.WarmOakPlayCheck.Run`.
- [Phòng tắm](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Editor/BathV3PlayCheck.cs) dùng `BeOCD.BathV3.BathV3PlayCheck.Run`.
- [Phòng bếp](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Editor/KitchenPlayCheck.cs) dùng `BeOCD.KitchenV3.KitchenPlayCheck.Run`.

- [Phòng khách](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Editor/LivingCheck.cs) dùng `BeOCD.LivingRoom.LivingCheck.Run`.

[Biên bản bốn phòng ngày 16/12/2026](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/PlayMode.txt) ghi kết quả trên bản sao dự án. Số PASS là số nhóm hoặc lần xác nhận của từng bộ thử. Khi thêm phòng, thử cả thả hợp lệ, sai bề mặt, chạm mép, chồng vật, Esc, nhả ngoài khung và đổi đích ở lần lấy mẫu cuối. Kiểm tra riêng việc hiện tên khi bấm nhẹ, khi xoay tư thế, khi đóng ngăn và khi chọn món mới.
