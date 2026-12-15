# Phòng tắm V3 · Gom đồ và mở giỏ

[So tỷ lệ trước và sau](../08_RealScale/README.md) · [Can nước giặt 5 lít trên máy giặt, ảnh 3×](06_Washer_3x.png)

Trong **FG_BeOCD**, dừng Play nếu đang chạy, chọn **Tools → BeOCD → Open Bathroom V3**, bấm **Play** và chọn tab **Game**. Có thể tìm `Bathroom_V3_Demo` trong Project rồi nhấp đúp [scene](../../../Assets/_Game/Demos/BathroomV3/Scenes/Bathroom_V3_Demo.unity). Góc trên trái ghi **V3**. Cả hai bên phòng đều trống.

![Bố cục khi vừa mở phòng](01_Room.png)

## Thử gom và cất món đầu tiên

1. Nhấn **G** hoặc bấm **Gom đồ** ở góc dưới trái. Sáu ô giỏ hiện ra.
2. Bấm một lần vào **can xanh lá nắp vàng** trên sàn giữa máy giặt và tủ lavabo. Can chuyển vào giỏ. Nhấn **G** lần nữa để ngừng gom. Nhấn **B** để xem lại can.
3. Nhấn **L** hoặc bấm cánh tủ gỗ dưới bồn rửa. Kéo can từ giỏ lên kệ dưới, thả khi vạch xanh. Bộ đếm sẽ lên **1/28**.
4. Bấm can trên kệ để lấy xuống giỏ, nhấn **Esc** để về phòng, rồi kéo can ra sàn. Muốn cất trực tiếp, kéo can tới cánh tủ gỗ, thả rồi bấm vị trí muốn đặt trên kệ.

![Giỏ đủ sáu món do người chơi chọn](02_Collect.png)

## Các thao tác còn lại

| Điều khiển | Tác dụng |
|---|---|
| Giữ chuột trái và kéo | Đặt tự do trên mặt hợp lệ. Viền đỏ báo vướng. Thả sai sẽ giữ chỗ cũ. |
| G | Bật hoặc tắt gom từng món. Khi bật có dấu cộng bên cạnh con trỏ trên món có thể mang. |
| B | Mở giỏ để kéo ra, kéo vào hoặc đổi ô. Thu giỏ dừng gom và giữ các món đã nhặt. |
| M / L | Mở [tủ gương](04_Mirror.png) / [tủ lavabo](03_Vanity.png). Bấm lại cùng phím để về phòng. |
| Shift + bấm | Chọn vật bị che, kể cả sau thành bồn. |
| Esc | Hủy kéo hoặc bỏ chọn trước. Khi tay trống, thoát cận cảnh hoặc thu giỏ. |
| Kiểm tra | Kiểm tra giấy, đồ sai tủ, giỏ và gợi ý món tiếp theo cần gom. |
| Chơi lại | Đưa 65 món về ban đầu, xóa giỏ. Dừng Play sẽ mất tiến trình. |

**Mục tiêu** là cất 16 món chăm sóc cá nhân vào tủ gương và 12 dụng cụ vệ sinh vào tủ lavabo. Giữ giấy trên két hoặc trong ngăn phù hợp, lấy hết đồ còn trong giỏ. Kệ trên tủ lavabo cần chừa khoảng trống cho ống thoát nước.

## Kiểm thử

Unity 6000.6.0f1, bản sao riêng của FG_BeOCD, chạy Play Mode với mô phỏng chuột và bàn phím. Kiểm tra 2.080 cặp vật lúc khởi tạo, 58 lượt đưa vào giỏ và trả về đúng điểm, 7 vật cồng kềnh, giỏ đầy, đổi ô, va chạm, Esc, Shift, cánh tủ, ống nước, xếp nhầm và phân loại đủ 28 món. Ảnh [sau khi trả đồ](05_Return.png) trùng từng pixel với ảnh ban đầu.

[Nhật ký kiểm thử](PlayMode-results.txt) · [Luật và cách tái sử dụng giỏ](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md#gio-v3) · [Bài thử Play Mode](../../../Assets/_Game/Demos/BathroomV3/Editor/BathV3PlayCheck.cs)

Để kiểm tra lại, chạy Unity trên bản sao dự án với `-batchmode -projectPath "<thư mục dự án>" -executeMethod BeOCD.BathV3.BathV3PlayCheck.Run`. Giữ kết xuất hình ảnh và để kiểm thử tự thoát. Lệnh ghi lại các PNG. Tệp văn bản bàn giao trích các dòng `BathV3 PASS` và mã thoát từ log.
