# BeOCD · Nhà 01 — Đơn hàng bí mật

Game sắp xếp đồ đạc bằng tiếng Việt trên PC. Chọn An hoặc Nhi, nhận việc từ Lan rồi đi qua hai tầng nhà để dọn bốn phòng trước khi Minh về.

## Chạy trong Unity

1. Trong Unity Hub, chọn **Add → Add project from disk** và mở thư mục [FG_BeOCD](FG_BeOCD) có `Assets`, `Packages` và `ProjectSettings`. Dự án dùng [Unity 6000.6.0f1](FG_BeOCD/ProjectSettings/ProjectVersion.txt).
2. Trong Editor, chọn **Tools → BeOCD → Open House 01** hoặc mở [House01_Demo.unity](FG_BeOCD/Assets/_Game/Demos/House01/Scenes/House01_Demo.unity).
3. Bấm **Play**, chuyển sang tab **Game**, chọn **Chơi → Đơn hàng bí mật → An hoặc Nhi → Nhận đơn**.

Bấm vào cửa để đi tới phòng. Đọc hết thoại rồi dùng chuột trái kéo đồ. Rê vào **Còn … món** để xem gợi ý. Khi cả bốn phòng đã gọn và các giỏ đều trống, cảnh kết tự chạy.

![Sảnh Nhà 01 trong Unity](FG_BeOCD/ArtPreviews/House01_Welcome/Unity/04_Hall.png)

## Tài liệu

| Bạn muốn làm gì? | Mở tài liệu |
| --- | --- |
| Chơi, mở từng phòng hoặc tìm món còn thiếu | [01 · Thiết kế và cách chơi Nhà 01](Docs/01_ThietKeVaCachChoiNha01.md) |
| Vẽ thêm đồ đúng màu, tỷ lệ, lưới và điểm neo | [02 · Quy chuẩn asset isometric](Docs/02_QuyChuanAssetIsometric.md) |
| Sửa vùng đặt, giỏ, xoay sách và che khuất | [03 · Kéo thả và va chạm](Docs/03_KeoThaVaCham.md) |
| Tìm file C# theo hành động và học qua ví dụ kéo laptop | [04 · Đọc code theo hành động](Docs/04_DocCodeTheoHanhDong.md) |

Mã đang chạy nằm trong [Demos](FG_BeOCD/Assets/_Game/Demos/) và [Shared](FG_BeOCD/Assets/_Game/Shared/). Thư mục [ArtPreviews](FG_BeOCD/ArtPreviews) chứa ảnh duyệt và mã dựng hình. Khi cần đối chiếu thiết kế ban đầu, xem [GDD v4.0 dạng PDF](Docs/BeOCD_GDD_v4.0_FG.pdf) hoặc [bộ tài liệu trước khi rút gọn](https://github.com/KHANG16705/BeOCD/tree/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs).
