# Kéo thả dùng chung trong FG_BeOCD

Mở project `FG_BeOCD`, vào **Tools → BeOCD**, chọn một trong ba lệnh dưới đây rồi bấm **Play**. Mỗi scene tạo một phiên [RoomDrag](../FG_BeOCD/Assets/_Game/Shared/DragDrop/RoomDrag.cs) riêng. Dữ liệu đồ vật và giỏ thuộc về phiên chơi của phòng.

| Mở demo | Cách thử | Phần phòng tự xử lý |
| --- | --- | --- |
| [Open Bedroom 36 Warm Oak](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity) | Kéo laptop lên bàn, áo lên kệ, thử di chuyển ghế và kéo khay bàn phím | [WarmOakDemo](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDemo.cs) nhấc ngay lúc bấm. Vùng đỡ, thứ tự che khuất, cửa trượt, ngăn kéo và khay vẫn dùng hình học phòng ngủ. |
| [Open Bathroom V3](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Scenes/Bathroom_V3_Demo.unity) | Nhấn G, bấm món cần gom, dùng B mở giỏ. Kéo mỹ phẩm lên tủ gương và đồ vệ sinh vào tủ lavabo | [BathroomV3](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/BathroomV3.cs) xử lý đồ đi theo ghế hoặc khay, ống thoát nước, tủ giấy, hai khoang cận cảnh và chức năng kiểm tra phân loại. |
| [Open Kitchen V3](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Scenes/Kitchen_V3_Demo.unity) | Kéo đĩa qua hai rãnh, kéo cốc vào giá inox rồi thử cất cốc ở tủ bình | [KitchenDemo](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenDemo.cs) chọn mặt phẳng hoặc rãnh. [KitchenDrag](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenDrag.cs) tìm ô trống và vẽ lớp kéo. [KitchenStorage](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/KitchenStorage.cs) xử lý xoay, úp và xếp lồng. |

## Phần dùng chung

- `Read(camera)` đọc chuột trái, Shift, Esc và vùng hiển thị. Vị trí chuột được đổi sang pixel bằng hàm của từng phòng. Nhấn bên ngoài rồi rê vào phòng khi còn giữ chuột sẽ không nhấc đồ.
- `Begin(item, anchor)` giữ khoảng cách từ con trỏ đến điểm neo. Với SpriteRenderer, dùng `BeginWorld` để cộng độ lệch trước khi làm tròn. Cách này giữ đúng ô khi điểm cầm ở giữa hai pixel.
- Phòng tắm và bếp dùng ngưỡng 3 px của khung logic. Bấm nhẹ gọi thao tác chọn hoặc gom. Phòng ngủ đặt ngưỡng 0 để giữ cơ chế nhấc ngay. Sau khi vượt ngưỡng, rê ngược về điểm cũ vẫn là kéo.
- `Step()` tính đích xem trước khi bắt đầu kéo, khi con trỏ đổi vị trí và ngay khi nhả. Nếu bề mặt thay đổi dưới con trỏ đứng yên, dùng `Step(geometryChanged:true)`. Hoạt ảnh riêng như xoay đĩa vẫn cần cập nhật khung hình khi chuột đứng yên.
- Khi nhả, chỉ phương án có `Accepted` mới gọi `commit`. Bấm chọn rồi bấm nơi đặt dùng `Place` với cùng quy tắc. Esc, mất tiêu điểm, tắt component và nhả ngoài vùng camera phải trả vật về nguồn. Thả sai gọi `restore` rồi `reject` nếu phòng khai báo các hàm này.
- Giữ nguyên dữ liệu vị trí và ô giỏ trong quá trình xem trước. Nếu dùng [CarryBasket](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs), chỉ bỏ ID khỏi giỏ sau khi đặt thành công. Chuyển cảnh và lưu trạng thái là chức năng riêng.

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
        click: SelectItem, reject: ShowError, restore: RestoreView);
}

void Update()
{
    if (drag.Read(roomCamera)) return;
    if (drag.EscapePressed) { CloseOrDeselect(); return; }
    if (!drag.Inside) return;
    if (drag.Pressed && TryPick(drag.Point, out int id))
        drag.Begin(id, AnchorOf(id));
    if (drag.Step() && drag.Moving)
        DrawPreview(drag.Item, drag.Preview);
}

void OnDisable() => drag?.Cancel();
void OnApplicationFocus(bool focused) { if (!focused) drag?.Cancel(); }
```

`Pixel(Vector3)` trả về tọa độ pixel. `Resolve(id, point)` kiểm tra bề mặt dưới con trỏ và dùng `point + drag.Offset` khi tính vị trí chân vật. `drag.Carry(rect)` dịch hình theo chuột. `Commit(id, plan)` cập nhật dữ liệu và hình cuối. `RestoreView(id)` dọn hình xem trước và khôi phục hình gốc. Xử lý nút giao diện trước khi gọi `TryPick` để tránh nhấc vật xuyên nút.

## Kiểm thử

Chạy lần lượt các phương thức sau trong Unity batch Play Mode với `-batchmode -disableBurstCompilation -projectPath <đường dẫn project> -executeMethod <phương thức> -logFile <tệp log>`. Dùng một bản sao khi project chính đang mở. Các bài kiểm thử dùng thiết bị đồ họa để so ảnh và tự thoát khi xong, nên bỏ cờ `-quit` và `-nographics`.

- [Phòng ngủ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) dùng `BeOCD.WarmOak.WarmOakPlayCheck.Run`.
- [Phòng tắm](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Editor/BathV3PlayCheck.cs) dùng `BeOCD.BathV3.BathV3PlayCheck.Run`.
- [Phòng bếp](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Editor/KitchenPlayCheck.cs) dùng `BeOCD.KitchenV3.KitchenPlayCheck.Run`.

[Xem kết quả Play Mode của ba phòng](../FG_BeOCD/ArtPreviews/SharedDrag/PlayMode.txt). Khi thêm phòng, thử cả thả hợp lệ, sai bề mặt, chạm mép, chồng vật, Esc, nhả ngoài khung và đổi đích ở lần lấy mẫu cuối.
