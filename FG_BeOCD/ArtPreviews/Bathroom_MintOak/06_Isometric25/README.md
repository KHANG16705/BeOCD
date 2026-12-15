# Bathroom V2 · 25 vật dụng isometric

Trong FG_BeOCD, mở **Tools → BeOCD → Open Bathroom V2** rồi nhấn **Play**. [Scene](../../../Assets/_Game/Demos/BathroomV2/Scenes/Bathroom_V2_Demo.unity) vẫn mở với 40 món trong phòng. [Ảnh kiểm thử đủ 65 món](09_Isometric25.png) ghi lại trạng thái sau khi lấy hết đồ trong thùng.

1. Bấm một món trong thùng để nhặt vào khay chung. Kéo từ khay lên sàn. Khi con trỏ đi vào phòng, hình cận cảnh đổi thành sprite isometric của cùng món.
2. Kéo mỹ phẩm lên lavabo, kệ hoặc máy giặt. Dụng cụ vệ sinh có thể đặt trên máy giặt. Các món luôn giữ nguyên kích thước và điểm tựa giữa các bề mặt trong phòng.
3. Bấm **Trong phòng** nếu cần tìm đồ. Khung vàng đánh dấu vị trí, kể cả sau thành bồn. Giữ **Shift** khi nhặt món bị che. Bấm món để đưa về khay rồi mở tủ bằng **M** hoặc **L**.

## Hình và tỷ lệ

[25 hình phóng 4×](Sprites_4x.png) · [Nguồn và prompt](Source/Prompt.md) · [PNG dùng trong Unity](../../../Assets/_Game/Demos/BathroomV2/Sprites/Room)

| Nhóm | Mã ngoài phòng | Mã trong tủ |
|---|---|---|
| 14 món cá nhân | BTH_41–54 | BT_02–04, BT_06–16 |
| 11 món vệ sinh | BTH_55–65 | CL_01–02, CL_04–12 |

Ba cặp đã có sẵn là BTH_23 và BT_01, BTH_05 và BT_05, BTH_19 và CL_03. Trường `entity` trong [Manifest](../../../Assets/_Game/Demos/BathroomV2/Manifest.json) đảm bảo mỗi cặp cùng dùng một trạng thái. Thùng, khay và tủ giữ hình chính diện. Bản HTML duyệt cũ ở 04_V2 vẫn giữ nguyên.

Tỷ lệ dựa trên các món đã duyệt ở 1×. Chai sữa dưỡng có phần hình 18×32 px như chai rửa tay, bình xịt lavabo 18×32 px gần với bình xịt kính 17×32 px. Lược nằm theo cạnh dài của mặt sàn. Các PNG dùng 128 PPU, Point, không nén, không mipmap, đệm 2 px. Trục U và V của ô 128×64 dịch theo bước 4 đơn vị, tương ứng 4 px ngang và 2 px dọc. [Layout](../../../Assets/_Game/Demos/BathroomV2/Layout.json) lưu nửa cạnh đáy theo U và V cùng chiều cao ước lượng riêng cho từng món. Bề mặt và va chạm được kiểm tra theo các kích thước này.

## Kiểm thử bàn giao

[Log Play Mode](PlayMode-results.txt) · [Cách chạy lại](../05_UnityV2/README.md)

Unity 6000.6.0f1 chạy trên bản sao dự án bằng chuột và bàn phím mô phỏng. Bộ thử kiểm tra 93 sprite vật dụng, 28 lượt từ tủ qua khay ra phòng rồi cất lại, kích thước và pivot khi kéo 25 món mới lên bề mặt và về sàn, thả chồng, hủy kéo, lấy lại hũ tăm bông bị che và đặt 65 món đồng thời. Tám ảnh kiểm thử cũ giữ nguyên từng pixel. Đã đối chiếu 221 tệp của demo với bản đã chạy và kiểm tra 103 tham chiếu riêng trong scene.
