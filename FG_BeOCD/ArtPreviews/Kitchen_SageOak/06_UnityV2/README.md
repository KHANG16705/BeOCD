# Kitchen V2 · Sáu khoang độc lập

Trong FG_BeOCD, chọn **Tools → BeOCD → Open Kitchen V2**, bấm **Play** rồi thao tác trong tab **Game**. Có thể mở trực tiếp [Kitchen_V2_Demo.unity](../../Assets/_Game/Demos/KitchenV2/Scenes/Kitchen_V2_Demo.unity). Bản cũ vẫn ở KitchenSageOak.

[Phòng ban đầu](01_Room.png) · [Phòng sau khi xếp](Complete.png) · [Chồng đĩa trong tủ](Stacked.png)

## Chơi bằng chuột trái

- Bấm mặt tủ hoặc ngăn kéo. Cận cảnh hiện bên trái, giỏ hiện bên phải. Bấm khoang khác để chuyển. Bấm lại, bấm khoảng trống ngoài bảng hoặc dấu × để đóng. Tủ dưới bồn rửa dùng chung trạng thái mở, chỉ có cánh trong phòng.
- Thử kéo cuộn giấy bạc trên quầy tới tủ xanh bên phải. Giữ trên cánh khoảng 0,35 giây rồi kéo tiếp vào tầng trên. Nếu nhả ngay ở cánh, bấm tiếp vào chỗ muốn xếp. Tầng dưới dành cho chai và gia vị.
- Bấm biểu tượng ba mũi tên ở góc dưới trái, rồi bấm từng món để gom. Biểu tượng giỏ bên cạnh mở hoặc ẩn sáu ô. Có thể kéo từ giỏ hoặc bấm chọn rồi bấm đích. Bấm lại món đã chọn để hủy. Các phím G, B và Esc vẫn dùng được nếu thích.
- Bấm món trong cận cảnh để chuyển vào giỏ hoặc giữ để kéo trực tiếp. Trong phòng, bấm lần nữa cùng điểm để chọn món phía sau khi có nhiều món trùng hình. Lấy món trên cùng trước. Bốn món lớn gồm lò vi sóng, thùng rác, nồi cơm và khay úp chỉ kéo trực tiếp.
- Thả sai thì món giữ nguyên vị trí. Dời vật chắn trước khi kéo ngăn. Nút **Chơi lại** đặt lại toàn bộ ván. Bản demo giữ trạng thái trong lượt Play hiện tại.

## Nội dung

| Khoang | Nhóm | Hai món gợi ý có thể nhấc |
|---|---|---|
| [Trái](Focus1.png) | Ly trên, bình và hũ dưới | Ly thủy tinh, bình nước |
| [Giữa](Focus2.png) | Bát và cốc trên, đĩa dưới | Bát men, đĩa lớn |
| [Phải](Focus3.png) | Cuộn màng và giấy bạc trên, chai và gia vị dưới | Màng bọc, bộ gia vị |
| [Kéo trên](Focus4.png) | Bốn rãnh muỗng, nĩa, đũa, dao | Muỗng, nĩa |
| [Kéo giữa](Focus5.png) | Ba rãnh phới, muỗng và vá, kẹp và vá thủng | Phới lồng, muỗng gỗ |
| [Kéo dưới](Focus6.png) | Một ô dài cho găng, hai ô ngắn cho khăn và miếng lót | Găng lò, khăn kẻ |

Có 60 ID duy nhất. 12 món mẫu tính trong tổng 60, 48 món ngoài phòng có bộ đếm riêng. Điểm tính theo nhóm bề mặt. Một số món đã đúng nhóm từ đầu. Không bắt buộc đặt đúng tọa độ ảnh mẫu.

## Dữ liệu và kiểm thử

- [Manifest](../../Assets/_Game/Demos/KitchenV2/Manifest.json) lưu kích thước, pivot, thể tích, điểm đặt đầu và một cách xếp đủ chỗ. Tọa độ 2:1 dùng ô 128 × 64, bước 4 theo U và V. X = 608 + U − V và Y = 302 + (U + V)/2 − Z. Hình cận cảnh dùng chung ID với hình phòng.
- [KitchenGrid](../../Assets/_Game/Demos/KitchenV2/KitchenGrid.cs) kiểm tra thân, tay cầm chảo, mép trong, vách chia, khoảng trống phía trên và điểm tựa. Các món cùng bộ có thể chồng đồng tâm nếu lớp dưới đủ rộng. Khay đóng giữ tọa độ theo tư thế mở và ngừng chiếm chỗ ngoài lối đi. Ba khay có đáy riêng, thành bên cao 18 và vách chia cao 6. [KitchenDemo](../../Assets/_Game/Demos/KitchenV2/KitchenDemo.cs) chỉ hiện đồ của khoang đang mở, giữa lớp lòng và mặt che.
- [Build.cjs](Build.cjs) và [Layers.js](Layers.js) dùng pngjs 7 với hình học từ [bản thử](../05_StoragePlan/README.md). Để dựng lại, chạy `node Build.cjs ../../Assets/_Game/Demos/KitchenV2` từ thư mục này. Chạy Unity batch với `-executeMethod BeOCD.KitchenV2.KitchenScene.Build -quit` để nhập sprite và lưu scene. Chỉ dùng trên bản sao khi cần dựng lại vì lệnh này ghi lại scene V2.
- [KitchenPlayCheck](../../Assets/_Game/Demos/KitchenV2/Editor/KitchenPlayCheck.cs) chạy với `-batchmode -disableBurstCompilation -executeMethod BeOCD.KitchenV2.KitchenPlayCheck.Run` và đường dẫn project qua `-projectPath`. Để bài test tự thoát. Cần thiết bị đồ họa để chụp ảnh. [Kết quả kiểm tra](PlayMode.txt).
