# Bếp gỗ sồi V3 · Giá inox và khay ăn

Trong FG_BeOCD, chọn **Tools → BeOCD → Open Kitchen V3** hoặc mở [Kitchen_V3_Demo.unity](../../../Assets/_Game/Demos/KitchenV3/Scenes/Kitchen_V3_Demo.unity). Bấm **Play**, thao tác trong tab **Game**.

[Phòng ban đầu](01_Room.png) · [Giỏ](Basket.png) · [Rê đĩa vào rãnh](Tilt.png) · [Tủ đầy](RackFull.png) · [Khay đầy](TrayFull.png) · [Phòng đã dọn](Complete.png)

## Thử trong một phút

1. Bấm biểu tượng ba mũi tên ở góc dưới trái để gom. Bấm đĩa hoa xanh trên bàn ăn và một bát trên khay gỗ. Giỏ có sáu ô. Nút hình giỏ ẩn hoặc hiện giỏ.
2. Bấm hai cánh kính của tủ giữa. Chọn **Phóng to**. Kéo đĩa từ giỏ sang rãnh còn trống phía dưới bên trái. Đĩa dựng nghiêng khoảng 12° khi vào đúng rãnh. Rê ra ngoài để trở lại tư thế cầm. Nhả chuột để đặt. Đĩa nhỏ nằm ở dãy bên phải.
3. Kéo bát lên giá bên trái hoặc cốc lên giá bên phải. Bát và cốc tự úp. Khi đặt sai cỡ, trùng chỗ hoặc bấm Esc, vật vẫn ở nguồn. Muốn lấy ra, bấm vào món trên giá hoặc kéo về giỏ.
4. Thu nhỏ hoặc đóng bằng dấu ×. Gom thìa và nĩa rồi bấm ngăn kéo trên cùng dưới quầy sơ chế. Kéo thìa vào cột đang có một thìa. Mỗi cột tối đa hai chiếc cùng loại, phải nhấc chiếc trên trước. Các đôi đũa và dao ăn có rãnh riêng.
5. Có thể kéo từ phòng rồi giữ trên mặt tủ khoảng 0,35 giây để mở. Nếu thả ở cánh trước, bấm vào rãnh muốn đặt. Thao tác mở, gom và đặt dùng được hoàn toàn bằng chuột trái. G, B và Esc là tùy chọn. **Chơi lại** đặt lại lượt hiện tại.

## Quy tắc và dữ liệu

- 82 ID gồm 24 món đặt sẵn và 58 món ngoài phòng. Bộ đếm đầu tính các món ngoài phòng đang ở đúng nhóm, kể cả món đã đúng ngay lúc đầu. Bộ đếm tổng tính cả đồ mẫu. Bản demo giữ trạng thái trong lượt Play.
- Tủ giữa chứa 6 bát, 4 cốc, 6 đĩa lớn và 6 đĩa nhỏ. Khay trên chứa 6 thìa, 6 nĩa, 6 đôi đũa và 3 dao ăn. Mỗi đôi đũa là một vật phẩm.
- [Manifest](../../../Assets/_Game/Demos/KitchenV3/Manifest.json) dùng lưới 128 × 64, bước 4 đơn vị. Điểm lưới định vị cụm rãnh. Trường slot phân biệt các rãnh hẹp chung điểm lưới, lưu cả khi đóng tủ. Tọa độ cục bộ của rãnh xác định phần chiếm chỗ. Khi xoay đĩa, bề dày chiếm chiều ngang còn đường kính chiếm chiều cao và chiều sâu.
- [KitchenGrid](../../../Assets/_Game/Demos/KitchenV3/KitchenGrid.cs) kiểm tra cỡ, loại, vách, trần, vật cản và điểm tựa. [KitchenStorage](../../../Assets/_Game/Demos/KitchenV3/KitchenStorage.cs) chiếu rãnh sang hai mức phóng và đổi tư thế trong 0,165 giây. Các khung chuyển động chỉ để xem trước. [KitchenDemo](../../../Assets/_Game/Demos/KitchenV3/KitchenDemo.cs) chuyển ID sau khi thả hợp lệ. Cả ba tủ trên và ba ngăn kéo dùng quy tắc bên dưới.
- Giữ kích thước PNG và pivot ngoài phòng của 60 ID từ V2. Trong V3, KT_07 đến KT_10 dùng hình một đĩa hoặc bát và chiều cao tương ứng thay cho chồng đồ cũ. Thêm 22 ID dùng lại các sprite cùng bộ. Hình cận cảnh dùng mẫu theo loại, ví dụ các cốc dùng chung họa tiết mèo.
- [Build.cjs](Build.cjs) dùng pngjs 7 và [mẫu đã duyệt](../07_RackPreview/Review.html). Từ thư mục này chạy `node Build.cjs ../../../Assets/_Game/Demos/KitchenV3` trong bản sao nếu cần dựng lại. Chạy Unity batch với `-executeMethod BeOCD.KitchenV3.KitchenScene.Build -quit` để ghi scene, rồi `-executeMethod BeOCD.KitchenV3.KitchenPlayCheck.Run` trong tiến trình riêng để chạy [bài kiểm thử](../../../Assets/_Game/Demos/KitchenV3/Editor/KitchenPlayCheck.cs). Cả hai dùng `-batchmode -disableBurstCompilation -projectPath` với đường dẫn dự án, có thiết bị đồ họa. Lượt kiểm thử tự thoát.
- [Kết quả Play Mode](PlayMode.txt) ghi các kiểm tra đã chạy. Bản V2 vẫn nằm ở KitchenV2.

## Kéo thả chung cho ba tủ và ba ngăn kéo

Giữ chuột trái trên món đồ rồi kéo. Khi đã di chuyển 3 px trong khung 1280 × 720, hình cầm tay đi theo điểm đã nhấn. Khung hoặc vạch xanh cho biết chỗ món đồ sẽ nằm sau khi nhả chuột. Khi nhả sai vùng hoặc bấm Esc, món đồ vẫn ở chỗ ban đầu. Bấm nhanh vào đồ trong ngăn để cất vào giỏ.

- [Tủ bình và ly](JugsPlaced.png) có tầng trên để ly và cốc, tầng dưới để bình và hũ. [Kéo hũ sát bình](DragJar.png) để xem vị trí trống gần nhất trong cùng tầng. Cốc đặt ở đây vẫn đứng thẳng.
- [Tủ bát đĩa](Tilt.png) dùng rãnh inox. Đĩa dựng nghiêng, bát và [cốc tự úp](InvertedCup.png) khi vào đúng rãnh còn trống. Giữ yên chuột vẫn xoay đủ hình. Rê qua rãnh phù hợp liền kề giữ nguyên tư thế. Kéo ra ngoài hoặc sang rãnh đã đầy sẽ trả món về tư thế cầm. Có thể nhả ngay khi chọn đúng rãnh.
- [Tủ gia vị](PantryPlaced.png) có ngăn cuộn bọc nhìn từ trên xuống và kệ dầu, gia vị nhìn từ trước. Trong đúng tầng, trò chơi tìm ô hợp lệ gần nhất. [Ví dụ khi kéo dầu mè](DragSpice.png).
- [Ngăn trên](DragSpoon.png) giữ vị trí khi chuột rung nhẹ ở ranh giới hai rãnh cùng loại còn chỗ. Khi đủ hai thìa hoặc hai nĩa, phải lấy chiếc trên ra trước. Không tự chuyển sang rãnh bên cạnh nếu thả vào rãnh đầy.
- [Ngăn giữa](CookingPlaced.png) cho phép nhấc cán mảnh cách nét vẽ tối đa 3 px trong cùng khoang. Lần đầu đặt vào khoang đôi trống, ưu tiên bên gần nhất còn chừa chỗ cho món kia. Khi chỉnh lại trong khoang, có thể dùng mọi điểm lưới hợp lệ.
- [Ngăn dưới](LinenPlaced.png) cho xếp khăn lên nhau, găng lò bên trái và hai miếng lót bên phải. Hai miếng lót dùng cùng quy tắc chừa chỗ như ngăn giữa.

[KitchenDrag](../../../Assets/_Game/Demos/KitchenV3/KitchenDrag.cs) giữ điểm cầm, lưu danh sách ô hợp lệ trong lần kéo và chỉ cập nhật lớp hiển thị kéo khi nền ổn định. Mở khoang khác hoặc bắt đầu lần nhấn mới sẽ xóa bộ nhớ đệm. Khi thả, KitchenGrid kiểm tra lại va chạm, điểm tựa và giới hạn trước khi ghi vị trí. Trong cả sáu khoang, rê qua tay nắm của tủ không nhận món đang cầm sẽ giữ nguyên ngăn hiện tại.

Khi thêm khoang mới, khai báo các bề mặt trong `Zones` và ánh xạ `KitchenGrid.Owner`. `Focus` kích hoạt cùng luồng nhấc, xem trước, thả và hủy. `StorageTarget` chọn ô hợp lệ trên mặt phẳng. `FitTarget` chọn rãnh, kiểm tra loại và sức chứa. `DragFeedback` vẽ lớp kéo chung. Với đồ sứ, `DrawRailPreview` vẽ lần lượt các tư thế phía sau thanh chắn inox. Mỗi khi khung xoay thay đổi, Unity cập nhật lớp kéo dù chuột đứng yên.

### Đo trong Unity Play Mode

Thời gian trung bình của KitchenDemo.Update tính bằng mili giây cho một lần cập nhật. Hai tủ bên trái được đo khi mở rộng luồng kéo chung. Bốn khoang còn lại dùng kết quả của lần tối ưu trước. Mỗi vùng dùng 18 lượt làm nóng và 120 lần rê chuột mô phỏng trong cùng scene, cùng đường đi trước và sau. Unity 6000.6.0f1 chạy batch với Burst tắt. Phép đo không bao gồm GPU, thời gian hiển thị toàn khung hoặc độ trễ chuột thật.

| Khu vực | Trước | Sau |
| --- | ---: | ---: |
| Tủ bình và ly | 0,339 | 0,018 |
| Tủ bát đĩa | 0,287 | 0,027 |
| Tủ gia vị | 0,368 | 0,018 |
| Ngăn trên | 0,220 | 0,030 |
| Ngăn giữa | 0,220 | 0,018 |
| Ngăn dưới | 0,211 | 0,020 |

[Xem kết quả kiểm thử bản không gắn bộ đo](PlayMode.txt) và [số đo gốc](DragTiming.txt).
