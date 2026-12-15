# Kitchen Demo · Bếp gỗ sồi và xanh rêu

Trong FG_BeOCD, dừng Play, chọn **Tools → BeOCD → Open Kitchen Demo**, bấm **Play** rồi chọn tab **Game**. Nếu menu chưa xuất hiện, chọn **Assets → Refresh**, đợi Unity biên dịch rồi tìm `Kitchen_Demo` trong Project. [Mở thư mục scene](../../../Assets/_Game/Demos/KitchenSageOak/Scenes).

![Phòng bếp trong Play Mode](01_Room.png)

## Thử ngay

1. Kéo máy nướng bánh đỏ từ sàn lên quầy dưới cửa sổ. Đáy xanh báo đặt được, đáy đỏ báo vị trí bị chặn. Thả sai hoặc bấm Esc để trả món về chỗ cũ. Giữ Shift khi bấm để chọn món bị che.
2. Nhấn G rồi bấm từng món để gom. Kéo khi đang gom vẫn di chuyển đồ. B mở hoặc thu giỏ sáu ô. Thu giỏ sẽ dừng gom. Kéo giữa các ô để hoán đổi. Bấm một ô rồi bấm nơi đặt hoặc kéo trực tiếp từ giỏ. Lò vi sóng, thùng rác, nồi cơm và khay úp bát chỉ di chuyển trong phòng.
3. Bấm cánh tủ trên hoặc nhấn T. Bấm mặt ngăn kéo hoặc nhấn K. Kéo đồ lên kệ hoặc vào rãnh. Ngăn đồ khô ở bên phải. Bấm cánh dưới bồn rửa để xem đường ống.
4. Với món nhỏ, gom vào giỏ rồi chọn **Soi tủ bát** hoặc **Soi khay**. Kéo từ giỏ vào đúng ngăn hoặc bấm món đã cất để lấy ra. Có thể kéo bát đĩa hoặc dụng cụ thẳng tới cửa tương ứng đang đóng rồi bấm nơi muốn đặt. Esc hủy chọn, Esc lần nữa về phòng.
5. Xếp đĩa nhỏ lên giữa đĩa lớn. Nhấc đĩa trên trước. Khay có bốn rãnh cho muỗng, nĩa, đũa, dao và vá chung rãnh cuối. Bộ đếm 16 món chỉ dành cho bát đĩa lẻ và dụng cụ. Các chồng bát đĩa dự trữ thuộc nhóm đồ dùng thường.
6. Hai khay gỗ trên sàn biến mất khi lấy hết đồ. **Chơi lại** phục hồi bố cục ban đầu. Demo độc lập chưa lưu tiến trình giữa các lần Play.

[Giỏ đầy](02_Bag.png) · [Tủ mở](03_Open.png) · [Soi tủ](04_Dishes.png) · [Soi khay](05_Tray.png) · [Đã xếp](06_After.png) · [Kết quả kéo bằng chuột mô phỏng](07_UserMoves.png)

## Lưới và kiểm thử

[Manifest](../../../Assets/_Game/Demos/KitchenSageOak/Manifest.json) giữ nguyên 48 ID, 16 góc cận cảnh, pivot và thể tích đã duyệt. Scene dùng lại [CarryBasket](../../../Assets/_Game/Shared/Carry/CarryBasket.cs), BathCanvas và camera 16:9. [KitchenGrid](../../../Assets/_Game/Demos/KitchenSageOak/KitchenGrid.cs) kiểm tra đáy trên hai trục U và V, trần kệ, lòng bồn, cán chảo, nội thất và thể tích các món. Mép chạm nhau hợp lệ. Bóng và vùng trong suốt không chiếm chỗ. Lưới 128 × 64, bước nhỏ 8 × 4. Icon trong giỏ và hình cận cảnh được hiển thị lớn hơn, còn sprite khi kéo trong phòng giữ kích thước gốc.

[Nhật ký Play Mode](PlayMode-results.txt) trên Unity 6000.6.0f1, bản sao dự án. Các bài thử gồm thiết bị chuột và bàn phím mô phỏng trong Play Mode, phép thử hình học trên lưới và đối chiếu bố cục mẫu. Hai lệnh chạy lại trên bản sao đóng Editor dùng `-batchmode -disableBurstCompilation -projectPath <đường_dẫn>` với `-executeMethod BeOCD.Kitchen.KitchenScene.Build -quit` để dựng và `-executeMethod BeOCD.Kitchen.KitchenPlayCheck.Run` để kiểm tra. Bài thử tự thoát Unity và lưu ảnh trong thư mục này.
