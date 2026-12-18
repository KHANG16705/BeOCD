# Warm Oak · Ghế, khay bàn phím và va chạm theo thể tích

[Mở scene](../../../Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity) · [Thông số](../../../Assets/_Game/Demos/BedroomWarmOak/Layout.json) · [Lưới và pivot](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md) · [Nhật ký Play Mode](PlayMode-results.txt)

1. Dừng Play, mở **Tools → BeOCD → Open Bedroom Warm Oak** và bấm Play trong tab Game.
2. Kéo mép khay màu nâu có tay nắm đồng xuống phải, bấm mép khay hoặc dùng K. Khi khay mở hết, đặt bộ bàn phím và chuột lên đó. Đẩy lên trái để thu lại. Mặt trước luôn hở. Đồ trên khay đi theo ray. Giữ món phù hợp gần mép khay đang thu cũng mở được khay.
3. Kéo ghế xoay bằng chuột trái như một món trên sàn. Nếu ghế hoặc đồ cao chắn ngăn kéo, dời vật chắn trước khi mở. Bấm T để trượt cửa tủ áo. Bấm từng tay nắm để mở ngăn tương ứng.
4. Xanh cho phép thả, đỏ báo lỗi. Khi hai món che nhau, bấm phần lộ ra hoặc giữ Shift và bấm vào vùng chung để lấy món phía sau. Esc hủy kéo. R đặt lại phòng, ghế và khay.

**Tủ áo tương tác**

Mở hết cửa trượt. Giữ chuột trái trên một áo rồi rê đến móc muốn chen. Áo đang cầm nhô lên 5 px, các áo ở giữa dạt đúng một móc. Thả chuột để chốt. Nhấn Esc hoặc thả xa thanh để hoàn tác. Thứ tự màu do người chơi chọn. Cửa đóng hoặc mở dở sẽ chặn lấy áo.

| Vị trí | Gợi ý xếp từ trái sang phải |
|---|---|
| Thanh treo | 8 áo từ đỏ gạch, san hô, cam, vàng mật đến xanh lá, xanh ngọc, xanh lam, chàm |
| Kệ trên | Áo gấp san hô, rêu, xanh lam |
| Kệ dưới | Jeans xanh đá, chàm, xanh nhạt |
| Ngăn trên | Hàng sau 3 thắt lưng, hàng trước 3 đôi tất gấp |
| Ngăn dưới | Hàng sau 3 quần lót, hàng trước 3 khăn gấp |

Kéo từng món vào gần ô trống. Cả hai kệ đều nhận áo và jeans, hai ngăn đều nhận các phụ kiện nhỏ. Hàng và màu chỉ gợi ý bố cục. Đồ trên thanh đã ở trong tủ nên không tăng số món cần dọn trong Nhà 01.

![Bốn trạng thái tủ](Wardrobe_Compare.png)

[Ảnh đang chen áo vào cuối thanh](20_Insertion.png) · [Ngăn thắt lưng và tất](05_WardrobeTop.png) · [Ngăn quần lót và khăn](06_WardrobeBottom.png)

Đáy ngăn hạ 8 px. Thử nhấc một món ở hàng sau để kiểm tra bóng dưới món đó biến mất. Thả lại và mở ngăn lần nữa để kiểm tra đồ nằm sau mép gỗ.

## Hình trong Game

[Ban đầu](01_Floor.png) · [Khay kéo ra](13_Rearranged.png) · [Khay thu vào](15_TrayIn.png) · [Ghế đã chuyển chỗ](16_Chair.png) · [Hai chỗ từng bị chặn](17_ReportedSpots.png) · [Hai vật che nhau](18_Occlusion.png)

![Gối ở chân tủ và tranh trên phần tường bên phải](17_ReportedSpots.png)

## Cách tính

Mỗi món có đáy theo hai trục xiên và chiều cao ước lượng từ hình. Khối va chạm dùng đơn vị pixel ở 1×. Chân đèn, chân ghế và chiều cao vật quyết định khoảng cần chừa. Bóng và phần rỗng của PNG không chiếm chỗ. Hộp va chạm là mô hình gần đúng, các cạnh cong hoặc lõm có thể vẫn cần thêm khoảng hở. Không hỗ trợ xếp chồng đồ.

Tủ đầu giường và giường cùng dịch 24 px sang phải, 12 px xuống dưới. Mặt đỡ và vị trí mẫu dịch cùng nội thất. Bộ 50 món dùng PPU 128 và giữ nguyên pivot giữa các mặt. Ghế là nội thất di chuyển riêng. Kệ trên bàn đã có sách và cây cố định. Đồ di động dùng phần trống trên nóc kệ. Khay có hành trình 32×16 px. Bảng vẽ dựng đứng và thẻ màu xòe cao hơn khe khay, nên dùng mặt bàn hoặc các vị trí trong bảng dưới.

## Đối chiếu

Chạy [kiểm tra tự động](../../../Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) trong Unity 6000.6.0f1 trên bản sao dự án bằng chuột và bàn phím mô phỏng. Camera xuất ảnh 1280×720. So SHA-256 sau khi chép về FG_BeOCD.

- Khi 8 áo trở về thứ tự màu gốc, ảnh Unity khớp từng pixel với ảnh dùng tủ gốc. Trình thử chụp cả hai trong cùng lượt rồi so sánh nội dung PNG.
- 101 vị trí gồm hai bố cục của 50 món và ghế. Đã so 4.910 cặp và quét 215 cặp món với bề mặt ngoài sàn khi trống.
- [Xếp xuôi](02_Open.png) và [xếp ngược](11_Reverse.png) trùng ảnh. [Đổi chỗ](13_Rearranged.png) và [đưa từng món xuống sàn rồi trả lại](14_RoundTrip.png) trùng ảnh.
- Thử gối ở chân tủ, tranh bên phải, bàn phím theo khay, kéo ghế và Esc. Cho phép laptop che màn hình CRT khi hai đáy tách nhau. Từ chối khi hai đáy lấn nhau hoặc hai tranh chiếm cùng vị trí trên tường.

## Các mặt có thể chọn

Mọi món đều có thể đặt trên phần sàn còn trống. Các vị trí khác còn phụ thuộc kích thước phần trống và trạng thái cửa, ngăn hoặc khay.

| Món | Cao quy ước (px) | Mặt ngoài sàn |
|---|---:|---|
| Laptop | 47 | Mặt bàn, Giường |
| Màn hình CRT | 46 | Mặt bàn |
| Bàn phím và chuột | 9 | Mặt bàn, Khay bàn phím, Giường |
| Tai nghe | 32 | Mặt bàn, Tủ đầu giường, Giường, Móc tai nghe |
| Đèn bàn | 52 | Mặt bàn, Tủ đầu giường |
| Ống đựng bút | 26 | Mặt bàn, Tủ đầu giường, Nóc kệ sách, Nóc tủ áo |
| Bảng vẽ điện tử | 30 | Mặt bàn, Giường, Tủ đầu giường |
| Ổ SSD | 7 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Giường, Nóc tủ áo, Nóc kệ sách, Kệ tủ áo trên, Kệ tủ áo dưới, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4 |
| Thẻ màu | 17 | Mặt bàn, Tủ đầu giường, Giường, Nóc tủ áo, Nóc kệ sách, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4 |
| Sạc laptop | 10 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Giường, Nóc tủ áo, Nóc kệ sách, Kệ tủ áo trên, Kệ tủ áo dưới, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4 |
| Đồng hồ báo thức | 23 | Mặt bàn, Tủ đầu giường, Nóc kệ sách, Nóc tủ áo |
| Áo gấp xanh lam | 17 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Quần jeans gấp | 11 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Áo gấp xanh rêu | 17 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Mũ và hộp | 16 | Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Túi vải | 34 | Giường, Nóc tủ áo |
| Bốt 1 | 24 | Chỉ dùng sàn |
| Bốt 2 | 24 | Chỉ dùng sàn |
| Giỏ mây | 44 | Chỉ dùng sàn |
| Thắt lưng | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Chăn gấp | 14 | Giường |
| Khăn len | 15 | Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Gối chàm 1 | 8 | Giường |
| Gối chàm 2 | 8 | Giường |
| Heo bông | 20 | Giường, Tủ đầu giường, Mặt bàn, Nóc tủ áo |
| Sổ xanh | 11 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Nóc kệ sách, Nóc tủ áo, Kệ tủ áo trên, Kệ tủ áo dưới, Giường |
| Sổ kem | 7 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Nóc kệ sách, Nóc tủ áo, Kệ tủ áo trên, Kệ tủ áo dưới, Giường |
| Sổ nâu vàng | 11 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Nóc kệ sách, Nóc tủ áo, Kệ tủ áo trên, Kệ tủ áo dưới, Giường |
| Nhật ký | 10 | Mặt bàn, Tủ đầu giường, Khay bàn phím, Giường, Nóc tủ áo, Nóc kệ sách, Kệ tủ áo trên, Kệ tủ áo dưới, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4 |
| Khung bằng | 42 | Tường |
| Tranh lá | 42 | Tường |
| Thảm yoga | 17 | Chỉ dùng sàn |
| Hộp phụ kiện | 24 | Mặt bàn, Tủ đầu giường, Giường, Nóc tủ áo |
| Tạ tay | 14 | Chỉ dùng sàn |
| Dây kháng lực | 9 | Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới, Kệ tủ áo trên, Kệ tủ áo dưới |
| Gạch yoga | 12 | Chỉ dùng sàn |
| Áo gấp san hô | 17 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Quần jeans xanh nhạt | 11 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Quần jeans xanh đá | 11 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo |
| Thắt lưng da nâu | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Thắt lưng xanh đen | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Tất gấp kem | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Tất gấp xanh lam | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Tất gấp san hô | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Quần lót chàm | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Quần lót xanh ngọc | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Quần lót xanh lam | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Khăn gấp hồng | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Khăn gấp kem | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Khăn gấp xanh ngọc | 10 | Kệ tủ áo trên, Kệ tủ áo dưới, Giường, Nóc tủ áo, Ngăn kéo tủ áo trên, Ngăn kéo tủ áo dưới |
| Ghế xoay | 94 | Chỉ dùng sàn |
