# Phòng khách 55 món

[Danh mục và quy cách vẽ](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md#phong-khach) · [Logic xếp sách](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md#sach-bon-mua) · [Lớp che](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md#khach-che-khuat) · [Kéo thả bốn phòng](../../../../Docs/04_KeoThaDungChung.md)

[Vừa khui](01_Start.png) · [Đã xếp](04_Arranged.png) · [Thử tranh sát kệ, khủng long và gối](05_Visibility.png) · [Biên bản kiểm thử](PlayMode.txt)

Trong FG_BeOCD, vào **Tools → BeOCD → Open Living Room 55** hoặc mở `Assets/_Game/Demos/LivingRoom55/Scenes/LivingRoom_55_Demo.unity`. Nhấn **Play** và thao tác trong tab **Game**.

- Bấm chuột trái vào phần nhìn thấy của món để đọc tên dưới màn hình. Giữ chuột trái để kéo. Xem trước màu xanh là đặt được. Vị trí đỏ, thả ngoài khung hoặc Esc sẽ trả cả nhóm về chỗ cũ.
- Kéo sách vào hàng để dựng đứng. Đưa con trỏ lên nửa trái hoặc phải của gáy để chèn ở phía đó. Hàng sách dồn trong phạm vi còn trống giữa hai vật trang trí.
- Kéo lên chồng sách nằm để đặt tiếp. Muốn bắt đầu chồng mới trên kệ trống, giữ chuột trái, di chuyển sách rồi bấm chuột phải để đổi tư thế. Mỗi tầng cao 37 đơn vị, tối đa 4 cuốn nằm. Nhấc cuốn giữa để các cuốn trên tự hạ xuống.
- Bốn Mùa tính mỗi tầng có đủ bốn cuốn cùng mùa, không lẫn mùa khác. Xanh lá là xuân, đỏ cam là hạ, nâu là thu và xanh lam là đông. Tầng và tư thế do người chơi chọn.
- Bấm tay nắm để mở một trong bốn ngăn kệ TV. Kéo đồ vào lòng ngăn, bấm tay nắm lần nữa để đóng. Cả bốn ngăn đều nhận phụ kiện như tay cầm, điều khiển, tai nghe, dây, sạc, hộp đĩa, bài và xúc xắc.
- **G** bật hoặc tắt gom bằng click. **B** mở hoặc đóng giỏ sáu ô. Kéo món từ giỏ vào phòng như bình thường.
- Kéo ấm và hai chén lên khay rồi chuyển cả khay. Thả ô lên giỏ mây để dựng ô. Lấy hết đồ bên trong trước khi gom khay hoặc giỏ mây.
- Đây là demo trong một phiên Play. Dừng Play để trở về cảnh vừa khui.

## Kiểm thử

Đóng phiên Editor đang mở dự án trước khi chạy kiểm thử tự động bằng Unity 6000.6.0f1 tại thư mục FG_BeOCD. Phương thức kiểm thử tự thoát khi kết thúc.

```powershell
& 'D:/Python/6000.6.0f1/Editor/Unity.exe' -batchmode -disableBurstCompilation -projectPath (Get-Location).Path -executeMethod BeOCD.LivingRoom.LivingCheck.Run -logFile "$env:TEMP/Living55.log"
```

Ảnh 1280×720 được lấy từ camera trong Play Mode, không bao gồm hướng dẫn OnGUI. Ảnh 04 dùng bố cục mẫu kiểm tra qua hàm đặt đồ của demo, không yêu cầu người chơi xếp đúng từng tọa độ đó. Nhật ký tóm tắt trong `PlayMode.txt` phân biệt các thử nghiệm nhập liệu và kiểm tra quy tắc đặt đồ.
