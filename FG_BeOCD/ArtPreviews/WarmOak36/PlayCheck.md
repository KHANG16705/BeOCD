# Biên bản kiểm tra phòng ngủ Warm Oak

Ngày 14/12/2026 · Unity 6000.6.0f1 · Windows, D3D11, Play Mode, tắt Burst cho tiến trình kiểm thử.

Bản sao của FG_BeOCD chạy [WarmOakPlayCheck](../../Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) với chuột và bàn phím mô phỏng qua Input System. Kiểm tra ba món kéo được trong scene có 36 món. Kết quả gồm 26 lần kiểm tra đạt, tiến trình Unity trả mã 0. Đã so SHA-256 của 126 tệp bao gồm metadata trong thư mục demo và tệp meta của thư mục gốc sau khi đưa vào FG_BeOCD. Cả 126 trùng bản đã thử.

| Trạng thái | Ảnh camera Unity | Ảnh duyệt | Số pixel RGBA khác ở 1280×720 |
|---|---|---|---:|
| Khởi đầu | [Ba món trên sàn](01_Floor.png) | Trạng thái dành riêng cho demo | — |
| Đã đặt, cửa mở | [Mở](02_Open.png) | [Mở 1×](Bedroom_Open_1x.png) | 0 / 921.600 |
| Đã đặt, cửa ở bước 23 | [Trượt nửa chừng](03_Half.png) | Kiểm tra vị trí các lá trên ray | — |
| Đã đặt, cửa đóng | [Đóng](04_Closed.png) | [Đóng 1×](Bedroom_Closed_1x.png) | 0 / 921.600 |

So sánh trên dữ liệu RGBA sau giải mã PNG ở khung camera gốc. Các ảnh 1920×1080 trong thư mục là bản duyệt mỹ thuật. Kết quả này chưa đo cảm giác kéo bằng chuột thật trên màn hình người dùng.

## Các dòng kết quả từ Unity

```text
Warm Oak: validated 36 item sizes, pivots, grid, room layers and three tracks.
WarmOak PASS scene bindings
WarmOak PASS IT_02 pickup and move
WarmOak PASS IT_02 reject
WarmOak PASS IT_02 Escape
WarmOak PASS IT_02 exact placement
WarmOak PASS IT_02 restore placed
WarmOak PASS IT_13_BLUE pickup and move
WarmOak PASS IT_13_BLUE reject
WarmOak PASS IT_13_BLUE Escape
WarmOak PASS IT_13_BLUE exact placement
WarmOak PASS IT_13_BLUE restore placed
WarmOak PASS BR_01 pickup and move
WarmOak PASS BR_01 reject
WarmOak PASS BR_01 Escape
WarmOak PASS BR_01 exact placement
WarmOak PASS BR_01 restore placed
WarmOak PASS half open
WarmOak PASS closed
WarmOak PASS no grabbing through door
WarmOak PASS tap opens
WarmOak PASS tap reopen with shirt intact
WarmOak PASS reset
WarmOak PASS tap close
WarmOak PASS reject drop behind closed door
WarmOak PASS T key opens door
WarmOak PASS cancel partial slide
WarmOak PLAY CHECK COMPLETE
```

[Cách chạy lại và quy ước mỹ thuật](../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md)
