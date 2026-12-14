# Phòng ngủ BeOCD

Mở một trong ba scene dưới `Assets/_Game/Rooms/Bedroom/Scenes`. Ở Game View, chọn `640×360` để xem pixel gốc.

| Scene | Nội dung |
|---|---|
| `Bedroom_Unpacked` | 22 món vừa khui, 11 món có sẵn và 3 điểm rác. Ba món thất lạc sẽ về phòng ở trạng thái đã xếp. |
| `Bedroom_Sorted_Socks` | 36 món đã về vị trí. Chỉ ngăn tất mở. |
| `Bedroom_Sorted_Briefs` | Cùng 36 món và bố cục. Chỉ ngăn sịp mở. |

Trong Hierarchy, bật `Grid 12x12 (off by default)` dưới nhóm `Grid` để kiểm footprint. Các vách trước và hai trạng thái cửa nằm trong nhóm `Cutaway`; có thể bật từng đối tượng để kiểm ở góc toàn nhà. Ba prefab phòng dùng chung nội thất, tile và pivot.

## Thư mục

- `Sprites/Architecture` chứa tile sàn, vách, ngưỡng theo lưới, cửa, cửa sổ và hình lưới thử.
- `Sprites/Furniture` chứa giường, bàn hutch ba tầng, ghế, tủ đầu giường và ba trạng thái tủ áo.
- `Sprites/Items` chứa đồ kéo thả, thùng kraft và rác.
- `Sprites/CloseUp` chứa 3 khung và 26 sprite cận cảnh. Hai ngăn tủ 3×2 là phần art của tủ đang mở.
- `Data/BedroomPreview.json` chứa điểm đặt và danh sách vật dụng của các scene thử. `Assets/_Game/Data/AssetCatalog.json` lưu kích thước, pivot, footprint và thông số import.

Đồ dùng chung sprite ở các trạng thái. Toạ độ Unity của điểm đặt là `((x − z) × 16, (x + z + h) × 8) / 64`; x, z là ô con và h là bậc cao. Mỗi ô lớn có 2×2 ô con. Sprite dùng Point, 64 PPU, Full Rect, alpha dứt khoát, tắt mipmap và không nén.

Có thể dựng lại các fixture bằng **Tools → BeOCD → Rebuild Bedroom Asset Previews** sau khi chỉnh dữ liệu. Đóng các scene thử trước khi dựng lại. Đây là scene để xem và kéo sprite trong Editor; thử luật kéo thả, va chạm và đóng/mở khi chơi sẽ dùng hệ gameplay riêng.
