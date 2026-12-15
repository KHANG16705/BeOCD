# Phòng tắm Mint & Warm Oak · Demo Unity

Trong FG_BeOCD, dừng Play rồi chọn **Tools → BeOCD → Open Bathroom Mint Oak**. Hoặc tìm `Bathroom_MintOak_Demo` trong Project, mở [scene](../../../Assets/_Game/Demos/BathroomMintOak/Scenes/Bathroom_MintOak_Demo.unity), bấm Play và thao tác trong tab Game.

![30 vật dụng trong Game](01_Room.png)

## Thử kéo thả

- Kéo bằng chuột trái. Viền xanh cho phép thả, đỏ báo vị trí bị chắn hoặc thiếu chỗ. Thả sai hoặc bấm Esc để hoàn tác. Giữ Shift khi nhấn chuột để chọn vật phía sau. R đưa cả phòng và hai tủ về trạng thái ban đầu.
- Thử chai hồng trên lavabo, đặt xuống sàn rồi lên máy giặt. Thử đưa lọ có vòi bơm trên kệ xuống khay gỗ, sau đó kéo khay dọc miệng bồn. Khay mang theo đồ trên mặt. Kéo ghế đẩu cũng mang máy sấy theo. Có thể nhấc từng món trên mặt đỡ ra riêng.
- Bấm vào gương hoặc nhấn M. Bấm mặt tủ dưới lavabo hoặc nhấn L. Mỗi tủ có hai tầng. Lấy đồ từ khay dưới cùng, thả lên kệ và kéo ngang để căn vị trí. Để chuyển đồ giữa hai tủ, đưa món đó xuống khay chung rồi chọn tủ khác. Mỗi món chỉ có một bản trong hai tủ. Dùng × hoặc Esc để đóng. Nếu đang kéo, lần Esc đầu hủy kéo.
- 10 món cận cảnh độc lập với 30 món trong phòng. Vị trí được giữ khi đóng mở trong cùng lượt Play. Dừng Play sẽ đặt lại demo.

[Khay ban đầu](03_Tray.png) · [Tủ gương](04_Mirror.png) · [Tủ lavabo](05_Vanity.png) · [Đổi mặt đặt](07_Transfers.png) · [Bắt lưới](08_Snap.png)

## Lưới và va chạm

Giữ nguyên [PNG và pivot đã duyệt](../02_Assets/Manifest.json), 128 PPU, lọc Point. Gốc sàn (672, 318) trên ảnh 1280×720. Mỗi ô 128×64 chia 16 bước theo mỗi trục, hình chiếu mỗi bước là (±4, 2) px. Trong [BathGrid.cs](../../../Assets/_Game/Demos/BathroomMintOak/BathGrid.cs), vị trí u, v, z chiếu thành (672 + u − v, 318 + (u + v)/2 − z). Khăn treo neo ở nếp gấp và bù khoảng cách đến đáy khi đặt xuống sàn.

Va chạm dùng hộp đáy và chiều cao ước lượng ở 1×. Cho phép hai mặt vừa chạm nhau, hình chiếu che nhau và đồ đứng trên thảm. Không dùng bóng hoặc cả khung PNG làm vùng cấm. Lòng lavabo, vòi nước và khoảng trống dưới kệ được kiểm riêng. Vịt dùng vùng đỡ theo đường cong mặt nước. Ở góc cận cảnh, mỗi tầng có một hàng sâu, bước ngang 4 px, tính biên sau khi trừ lề trong suốt.

## Kiểm tra Play Mode

Unity 6000.6.0f1 trên bản sao FG_BeOCD, dùng [chuột và bàn phím mô phỏng](../../../Assets/_Game/Demos/BathroomMintOak/Editor/MintOakPlayCheck.cs). Chạy batch với `-executeMethod BeOCD.MintOak.MintOakPlayCheck.Run` trên bản sao có đồ họa, để bài kiểm tra tự thoát. [Kết quả](PlayMode-results.txt) có mã thoát 0. Ảnh chụp từ camera không gồm thanh hướng dẫn IMGUI.

- So 435 cặp ban đầu. Quét 121 cặp món và mặt đặt, có 65.249 điểm đạt điều kiện hình học trước khi xét các món di động khác. Đây là lượt quét hình học, chưa mô phỏng kéo chuột tới từng điểm.
- Thử kéo từng món trong 30 món sang chỗ khác và trả lại. [Ảnh sau](02_Return.png) trùng từng byte với [ảnh đầu](01_Room.png). Thử chuyển bề mặt, lấy đồ che nhau, trả về khi thả sai, hủy bằng Esc và chỉnh lệch 1 px.
- Thử 5.560 vị trí dọc hai tầng của cả hai tủ. Chuyển 10 món sang tủ gương rồi qua khay sang tủ lavabo. [Mở lại](06_Reopen.png) khớp với [trước khi đóng](05_Vanity.png).
- Đối chiếu SHA-256 của 106 tệp demo sau khi chép về dự án đang mở, gồm 40 sprite và hai lớp nền. Các cạnh bo và vật không đều vẫn dùng thể tích gần đúng.
