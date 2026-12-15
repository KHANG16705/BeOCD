# Phương án bếp V2 · Mỗi lần mở một khoang

[Mở bản thử bằng chuột trái](Review.html) · [Sáu trạng thái phóng lớn](Compare.png) · [Scene hiện tại](../04_Unity/README.md)

Bản thử mô tả cách mở, chuyển, đóng và xem gần. Phòng được lược bớt đồ rời để dễ nhìn cơ cấu. Phần kéo thả và lưu vị trí dưới đây là phương án cho Unity, chưa thay đổi Kitchen_Demo.

## 1. Chẩn đoán

- [KitchenGrid.cs](../../../Assets/_Game/Demos/KitchenSageOak/KitchenGrid.cs) dùng chung cờ cupboard cho sáu mặt kệ trên. [KitchenDemo.cs](../../../Assets/_Game/Demos/KitchenSageOak/KitchenDemo.cs) vẽ và bắt click trên một cặp ảnh gồm cả ba tủ. Cận cảnh bát đĩa hiện cũng gộp tủ trái với tủ giữa.
- [Build.cjs](../Source/Build.cjs) vẽ hai mặt ngăn dưới liền với thân Kitchen. Khay đầu có mặt trước cao 25, đáy dày 4, hai thành ngoài chỉ cao 4 như vách chia. Khe hở lớn ở góc nhìn 2:1 đến từ hình học khay.
- Bản hiện tại đặt bốn rãnh vào chung một ngăn. Cần phân biệt ba ngăn vật lý với các vùng nhận đồ bên trong chúng.

## 2. Cách chia và mốc vẽ

Giữ góc 2:1, lưới 128 × 64, bước đặt 4 đơn vị trên từng trục, vị trí thân bếp và pivot của 48 vật hiện tại. Tách cánh, tay nắm, lòng, ván chia và lớp che phía trước. Từng khoang có mã ổn định, một mặt nhận click và ảnh cận cảnh riêng. Dùng mép trong thay vì mép ngoài khi đo chỗ đặt.

| Mã | Công năng và vùng chứa | Hai món đặt sẵn |
|---|---|---|
| C1 · trái | Đáy Z157, ván Z192–195, nóc trong Z218. Tầng dưới cao 35 chứa bình và hũ, tầng trên cao 23 chứa ly. Bề sâu hữu dụng 30, không ép vật quá sâu vào tủ. | KT_23 bình nước, KT_13 ly |
| C2 · giữa | Hai tầng cao 29. Kệ trên cho bát, cốc. Kệ dưới cho đĩa. Cho phép chồng cùng bộ, đáy lớn ở dưới. | DS_01 đĩa lớn, DS_05 bát men |
| C3 · phải | Ván Z193–196. Tầng dưới cao 36 cho chai, tầng trên cao 22 cho cuộn nằm ngang. | KT_14 bộ gia vị có dầu, cuộn màng bọc |
| D1 · trên | Bốn rãnh cho muỗng, nĩa, đũa, dao. | CT_01 muỗng, CT_03 nĩa |
| D2 · giữa | Ba rãnh rộng cho phới, muỗng và vá, kẹp. Chuyển CT_08 xuống đây. | Phới lồng và muỗng gỗ |
| D3 · dưới | Một ô dài cho găng, hai ô ngắn cho khăn và miếng lót. Cho phép xếp khăn theo chiều cao còn lại. | KT_30 khăn kẻ và găng tay lò |

**Tổng đề xuất 60 vật thể.** 8 món cũ và 4 món mới đã cất, có thể nhấc ra. Còn 40 món cũ và 8 món mới để người chơi xếp. Tám món mới ở ngoài gồm giấy bạc, chai dầu mè, kẹp gắp, vá thủng, phới dẹt, lót nồi, khăn xanh và bộ lót ly. Chỉ 4 món mới đặt sẵn được minh họa trong bản thử. Mỗi món có đúng một ID và một nguồn hiện thời. Vật được đặt sẵn không sinh thêm bản sao. Khi chấm điểm, kiểm tra trạng thái cuối của cả 60 món và chỉ tính tiến độ dọn ban đầu cho 48 món ở ngoài.

**Ngăn kéo.** Gốc Z lần lượt 61, 34 và 7. Thân rộng 56, sâu 48, mặt trước rộng 58 cao 25. Thành hai bên dày 2, cao 18, lưng kín, vách trong thấp 6. Khoảng trống dưới trần phải đủ cho cả vật cao nhất trước khi đóng. Tách lớp đáy, lưng và thành xa, đồ vật, thành gần và mặt trước. Mặt trước và khay cùng dịch theo V từ 64 đến 112. Khi đóng, lưu tọa độ cục bộ. Bỏ vùng nhận thả ngoài phòng của ngăn đã đóng. Kiểm tra toàn bộ đường kéo với chướng ngại. Giữ vật tại nguồn nếu đường mở bị chặn.

## 3. Chuột trái và focus

1. Rê trúng cánh hoặc mặt ngăn thì viền sáng nhẹ. Chỉ mở khi nhả chuột và chưa kéo quá ngưỡng 3 px. Gộp hai cánh của một tủ vào cùng vùng bấm. Bỏ T, K, thanh phím tắt và thao tác Soi riêng. Đưa nút giỏ và gom về biểu tượng có chú thích khi rê. Sáu nút điều hướng trên bản thử dành cho so sánh bố cục.
2. Dùng một mã activeStorage duy nhất. Bấm khoang mới thì kiểm tra đường mở, đóng khoang cũ rồi mở khoang mới. Cánh dưới bồn dùng cùng nguyên tắc. Nếu bị vướng thì giữ trạng thái cũ và chỉ chỗ vướng.
3. Mở tự động đưa vào cận cảnh đúng khoang, làm dịu nền. Tủ nhìn thẳng, ngăn kéo nhìn từ trên. Giữ giỏ sáu ô bên cạnh và cho phép chuyển khoang bằng cách bấm vào tủ khác. Bấm ngoài hoặc nút đóng để trở về. Dùng chuyển động ngắn, tránh thay đổi tỷ lệ sprite ngoài phòng.
4. Kéo món từ phòng vào cánh đang đóng thì mở đúng khoang khi rê giữ một lúc. Thả thành công mới chuyển quyền sở hữu. Thả sai, bấm hủy hoặc đóng trong khi đang chọn thì trả lại chỗ cũ. Chọn gom, giỏ, lấy đồ bị che và hủy đều có đường dùng chuột trái. Khi nhiều món cùng trúng, cho bấm lần nữa để lần lượt chọn món phía sau. Không cho lấy đĩa đang đỡ đĩa khác.
5. Kệ còn chỗ thì cho đặt tự do theo lưới. Kiểm tra thể tích, trần, rãnh chia và phần chịu lực. Không dùng bóng hoặc toàn bộ PNG làm khối va chạm. Với hình cận cảnh chỉ chuyển hệ tọa độ của cùng vật. Bộ đếm tách riêng các nhóm, thay tổng 16 món của V1.

## 4. Thứ tự thực hiện nếu duyệt

- Tách ảnh và vùng click của sáu khoang. Dựng lại thân bếp sạch và hai góc nhìn của 12 món mới. Duyệt ảnh từng khoang ở 1× và 1920 × 1080.
- Tạo scene V2 riêng. Dùng chung logic focus một khoang, giỏ sáu ô, danh sách vật và tọa độ cục bộ. Giữ scene V1 để so.
- Kiểm thử đủ 30 hướng chuyển giữa sáu khoang, đường mở bị chắn, thả sai, ngăn kín khi đóng, vật nằm trên mép vách, lấy 12 vật sẵn có ra rồi cất lại, giữ đủ 60 ID sau các lượt gom. Thử một lượt từ đầu tới cuối không dùng bàn phím.

Bản thử nằm riêng trong 05_StoragePlan. Dựng lại bằng `node BuildPlan.cjs` với pngjs 7. Trình dựng dùng các hàm vẽ pixel của dự án, đọc sprite đã duyệt, chỉ ghi các ảnh mới trong thư mục này.
