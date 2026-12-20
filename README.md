# BeOCD · Nhà 01 — Phi vụ tẩy trắng

Game sắp xếp đồ đạc bằng tiếng Việt trên PC. Chọn An hoặc Nhi, nhận việc từ Lan rồi đi qua hai tầng nhà để dọn bốn phòng trước khi Minh về.

## Chạy trong Unity

1. Trong Unity Hub, chọn **Add → Add project from disk** và mở thư mục [FG_BeOCD](FG_BeOCD) có `Assets`, `Packages` và `ProjectSettings`. Dự án dùng [Unity 6000.6.0f1](FG_BeOCD/ProjectSettings/ProjectVersion.txt).
2. Trong Editor, chọn **Tools → BeOCD → Open House 01** hoặc mở [House01.unity](FG_BeOCD/Assets/_Game/House01/Scenes/House01.unity).
3. Bấm **Play**, chuyển sang tab **Game**, chọn **Chơi ngay → Phi vụ tẩy trắng → An hoặc Nhi → Nhận đơn**.

Bấm vào cửa để đi tới phòng. Đọc hết thoại rồi dùng chuột trái kéo đồ. Rê vào **Còn … món** để xem gợi ý. Khi cả bốn phòng đã gọn và các giỏ đều trống, bạn chọn **Dọn tiếp** hoặc **Bàn giao**.

**Ba lời nhắn của Lan** xuất hiện khi bạn nhấc sách, mở tủ áo hoặc mở khay dụng cụ ăn. Bấm phong thư để xem quy tắc và xin gợi ý. Đạt **3/3 dấu** để giữ kín bí mật. Nếu thiếu dấu khi bàn giao, Minh sẽ phát hiện và nổi cáu với Lan. [Xem cách nhận từng dấu](Docs/01_ThietKeVaCachChoiNha01.md#ba-lời-nhắn-của-lan).

![Sảnh Nhà 01 trong Unity](FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/04_Hall.png)

## Các scene đang dùng

[House01](FG_BeOCD/Assets/_Game/House01/Scenes/House01.unity) là scene khởi động trong Build Settings. Bốn scene phòng dùng để thử riêng trong Editor. Nhà 01 nạp bốn prefab từ [House01/Rooms](FG_BeOCD/Assets/_Game/House01/Rooms).

| Người phụ trách code | Phần việc |
| --- | --- |
| **Khang** · trưởng nhóm | Sảnh, tiến độ, phần dùng chung, [phòng tắm](FG_BeOCD/Assets/_Game/Rooms/Bathroom/Scenes/Bathroom.unity) và tích hợp |
| **Huy** | [Bếp](FG_BeOCD/Assets/_Game/Rooms/Kitchen/Scenes/Kitchen.unity), tủ, giá và khay |
| **Đạt** | [Phòng ngủ](FG_BeOCD/Assets/_Game/Rooms/Bedroom/Scenes/Bedroom.unity), tủ áo, khay bàn phím và ghế |
| **Phong** | [Phòng khách](FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Scenes/LivingRoom.unity) và [hội thoại toàn bộ Nhà 01](FG_BeOCD/Assets/_Game/House01/Dialogue) |

## Tài liệu

| Bạn muốn làm gì? | Mở tài liệu |
| --- | --- |
| Chơi, mở từng phòng hoặc tìm món còn thiếu | [01 · Thiết kế và cách chơi Nhà 01](Docs/01_ThietKeVaCachChoiNha01.md) |
| Vẽ thêm đồ đúng màu, tỷ lệ, lưới và điểm neo | [02 · Quy chuẩn asset isometric](Docs/02_QuyChuanAssetIsometric.md) |
| Sửa vùng đặt, giỏ, xoay sách và che khuất | [03 · Kéo thả và va chạm](Docs/03_KeoThaVaCham.md) |
| Tra phân công nhóm, tìm file C# và học qua ví dụ kéo laptop | [04 · Đọc code theo hành động](Docs/04_DocCodeTheoHanhDong.md) |
| Xem lịch code từng tuần, cách ghép bốn phòng và gửi pull request | [05 · Quy trình làm việc 4 tuần](Docs/05_QuyTrinhLamViec4Tuan.md) |

Mở [House01](FG_BeOCD/Assets/_Game/House01) để sửa luồng chơi, [Rooms](FG_BeOCD/Assets/_Game/Rooms) để sửa một trong bốn phòng, [Shared](FG_BeOCD/Assets/_Game/Shared) để sửa chức năng dùng chung. Thư mục [ArtPreviews](FG_BeOCD/ArtPreviews) chứa ảnh duyệt và mã dựng hình. Khi cần đối chiếu thiết kế ban đầu, xem [GDD v4.0 dạng PDF](Docs/BeOCD_GDD_v4.0_FG.pdf) hoặc [bộ tài liệu trước khi rút gọn](https://github.com/KHANG16705/BeOCD/tree/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs).
