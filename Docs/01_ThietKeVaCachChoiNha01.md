# 01 · Thiết kế và cách chơi Nhà 01

[Trang chủ](../README.md) · [Chuẩn asset](02_QuyChuanAssetIsometric.md) · [Kéo thả](03_KeoThaVaCham.md) · [Đọc code](04_DocCodeTheoHanhDong.md)

**Phi vụ tẩy trắng** là một màn dọn nhà tự do. Lan đón nhân viên ở cửa khi Minh còn đang đi công tác. Người chơi có thể đi tới bất kỳ phòng nào, dọn một phần rồi quay lại. Không giới hạn thời gian. Đồ cần nằm gọn ở chỗ hợp lệ. Tiến độ dọn nhà quyết định lúc có thể bàn giao. Ba lời nhắn của Lan quyết định đoạn kết.

## Âm thanh

Bấm **biểu tượng loa ở góc trên bên phải menu chính** để tắt hoặc bật cả nhạc và hiệu ứng. Trò chơi lưu lựa chọn trên máy. Nhạc nhỏ dần khi có hội thoại hoặc khi đọc thư.

[HouseAudio.cs](../FG_BeOCD/Assets/_Game/House01/HouseAudio.cs) giữ nhạc Daylight xuyên suốt khi đổi phòng. [ItemSound.cs](../FG_BeOCD/Assets/_Game/House01/ItemSound.cs) chọn tiếng động theo mã món đồ. Mỗi nhóm có một tiếng nhấc (Lift) và hai tiếng đặt xen kẽ (Place, Set). Đồ chưa phân nhóm dùng bộ âm mặc định. Các hiệu ứng vật dụng, bước chân và cửa dùng [bản thu thực tế đã biên tập](AmThanh_Nguon.md). Tài nguyên nằm trong [Resources/HouseAudio](../FG_BeOCD/Assets/_Game/House01/Resources/HouseAudio).

## Một lượt chơi

1. **Nhận đơn.** Mở [House01](../FG_BeOCD/Assets/_Game/House01/Scenes/House01.unity), bấm Play trong Unity, chọn **Chơi ngay → Phi vụ tẩy trắng → An hoặc Nhi → Nhận đơn**. Hai nhân vật dùng chung cách điều khiển.
2. **Đi trong sảnh.** Bấm vào sàn để đi, bấm cửa hoặc cầu thang để đi tới và tương tác. Có thể dùng WASD hoặc phím mũi tên rồi nhấn **E** khi đứng gần. Nhân vật đi vòng qua vật cản và chỉ mở cửa khi đến nơi.
3. **Vào phòng.** Lần đầu ghé, bấm **Tiếp**, Enter hoặc Space để nghe hai câu của nhân viên và một lời nhắc của Lan. Bấm **Dọn thôi** rồi nhả chuột hoặc phím để bắt đầu. Khi quay lại phòng trong cùng lượt, bạn có thể dọn tiếp ngay.
4. **Dọn từng khu.** Giữ chuột trái để kéo, nhả để đặt, nhấn **Esc** khi đang kéo để hủy. Rê chuột lên bất kỳ món nào ở cả bốn phòng để làm sáng vật và xem ảnh lớn, tên cùng gợi ý chỗ cất ở mép trái. Bấm **G** (hoặc nút `Gom [G]` ở góc dưới trái) để mở giỏ 6 ô và bật chế độ gom — bấm từng món muốn nhặt; bấm **G** lần nữa (hoặc **Esc**) để dừng và đóng giỏ. Mở tủ ở bếp hoặc tắm sẽ tự hiện giỏ để xếp đồ vào kệ. Mỗi phòng giữ giỏ riêng.
5. **Đổi phòng.** Bấm **Ra sảnh** khi đã nhả đồ. Esc ưu tiên hủy thao tác hoặc đóng phần đang xem. Trở vào phòng sẽ giữ nguyên bố cục trong lượt chơi và bỏ qua thoại đã nghe. **Chơi tiếp** ở menu dùng lại lượt đang mở. Nhận đơn mới sẽ dọn lại từ đầu.
6. **Bàn giao.** Sau khi dọn đủ **4/4 phòng** và nhả món cuối, bảng xác nhận hiện một lần. Chọn **Dọn tiếp** để ở lại hoặc **Bàn giao** để Minh về. Nếu đã đóng bảng, bấm **Bàn giao** ở sảnh khi cả bốn phòng đều gọn.

## Ba lời nhắn của Lan

Phong thư hiện cạnh bộ đếm khi bạn thực hiện thao tác trong bảng. Bấm thư để đọc, sau đó chọn **Chỉ món cần sửa**. Bạn vẫn nhận dấu khi tự xếp đúng trước khi đọc thư.

| Phòng | Cách tìm thư | Cách giữ dấu |
| --- | --- | --- |
| [Khách](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/Letter_Living.png) | Nhấc một cuốn sách | Chia 16 cuốn thành bốn tầng, mỗi tầng đủ bốn cuốn cùng mùa. Có thể dựng hoặc đặt nằm, các mùa theo thứ tự tùy chọn. |
| [Ngủ](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/Letter_Bedroom.png) | Mở hết tủ áo bằng cửa trượt hoặc phím **T** | Kéo áo dọc thanh treo theo dãy 1–8 hoặc 8–1. Rê chuột lên áo để xem tên màu và số. |
| [Bếp](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/Letter_Kitchen.png) | Mở khay dụng cụ ăn | Xếp đúng rãnh 6 muỗng, 6 nĩa, 6 đôi đũa và 3 dao. Tính cả đồ cất sẵn. Vá gỗ có ngăn riêng. |
| Tắm | Không có thư | Dọn gọn để đủ bốn phòng. |

Mỗi phòng có thư chỉ cấp một dấu. Kéo sai rồi hủy bằng **Esc** vẫn giữ dấu. Nếu đã đặt sai, xếp lại đúng để lấy lại dấu. Đổi phòng hoặc chọn **Chơi tiếp** giữ tiến độ trong lượt hiện tại. Nhận đơn mới hoặc đóng trò chơi sẽ xóa tiến độ.

- **[Đủ ba dấu](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/08_Done.png)**. Minh tin Lan, ôm cô và Lan nháy mắt với nhân viên.
- **[Còn thiếu dấu](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Letters/Review_2.png)**. Nếu bàn giao, Minh phát hiện và nổi cáu với Lan. Anh nhắc lỗi đầu tiên theo thứ tự kệ sách, tủ áo, khay dụng cụ ăn. Màn kết quả liệt kê tất cả phòng thiếu dấu.

## Lời nhắc đầu phòng trong Nhà 01

| Phòng | Thao tác nên thử |
|---|---|
| [Khách](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Living_Guide.png) | Giữ chuột trái kéo sách. Bấm chuột phải khi đang cầm để đổi giữa dựng đứng và đặt nằm. |
| [Bếp](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Kitchen_Guide.png) | Rê chuột lên [món nhỏ](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Kitchen_Spoon.png) để xem ảnh lớn, tên và chỗ cất gợi ý. Nhấn G, bấm từng món rồi bấm tay nắm tủ. Kéo từ giỏ vào [ngăn có nhãn](../FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/CutleryGuide.png). |
| [Ngủ](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bedroom_Guide.png) | Bấm mở cửa trượt rồi kéo áo dọc thanh treo để đổi chỗ. |
| [Tắm](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bath_Guide.png) | Nhấn G để gom từng chai, mở tủ gương hoặc tủ lavabo rồi kéo từ giỏ lên kệ. |

**Bếp Nhà 01** có 21 món cần dọn lúc bắt đầu, giảm từ 32. [HouseVisit](../FG_BeOCD/Assets/_Game/House01/HouseVisit.cs) cất sẵn thêm 11 món trên sàn và 3 món trên bàn. Cả 82 món vẫn có mặt, gồm 38 món trong tủ và 44 món ở ngoài. Bạn có thể lấy đồ đã cất ra. **Chơi lại** khôi phục bố cục này. Mở riêng Kitchen.unity để thử bộ đầy đủ với 24 món mẫu ban đầu.

## Mở riêng từng phòng

Trong **Tools → BeOCD**, chọn lệnh ở cột thứ hai. Bấm tên phòng để mở đường dẫn scene. Ảnh trước và sau lấy từ lượt chạy Nhà 01.

| Tầng và phòng | Lệnh mở | Thử thao tác | Ảnh Unity |
| --- | --- | --- | --- |
| Trệt · [Khách](../FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Scenes/LivingRoom.unity) | Open Living Room | 55 món. Rê vào gáy để chen sách, chuột phải khi đang kéo để đổi tư thế. Mở bốn ngăn dưới TV. | [Đầu lượt](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Living_Start.png) · [Đã dọn](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Living_Tidy.png) |
| Trệt · [Bếp](../FG_BeOCD/Assets/_Game/Rooms/Kitchen/Scenes/Kitchen.unity) | Open Kitchen | 82 món gồm 24 món mẫu và 58 món ngoài. Bấm tay nắm hoặc giữ món trên tủ khoảng 0,35 giây. Đưa đĩa vào giá để tự xoay. | [Đầu lượt](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Kitchen_Start.png) · [Đã dọn](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Kitchen_Tidy.png) |
| Trên · [Ngủ](../FG_BeOCD/Assets/_Game/Rooms/Bedroom/Scenes/Bedroom.unity) | Open Bedroom | 50 món rời, 8 áo treo và ghế. Mở hết cửa trượt rồi kéo áo dọc thanh. Bấm ngăn kéo hoặc kéo kệ bàn phím. | [Đầu lượt](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bedroom_Start.png) · [Đã dọn](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bedroom_Tidy.png) |
| Trên · [Tắm](../FG_BeOCD/Assets/_Game/Rooms/Bathroom/Scenes/Bathroom.unity) | Open Bathroom | 65 món, 58 món có thể gom và 28 món có hình cận cảnh. Gom đồ, mở tủ gương hoặc lavabo, kéo từ giỏ lên kệ. | [Đầu lượt](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bath_Start.png) · [Đã dọn](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/Bath_Tidy.png) |

## Đã xếp xong mà vẫn còn món?

Rê chuột vào **Còn … món · Gợi ý** ở góc trên bên phải khi đã nhả đồ để xem tối đa bốn tên. Kiểm tra giỏ trước, sau đó đối chiếu quy tắc của phòng.

| Phòng | Những chỗ hay bỏ sót |
| --- | --- |
| Khách | Nhấc khay trà khỏi sàn, kể cả khi đã xếp đủ ấm chén. Giỏ ô được đứng trên sàn và ô được cắm trong giỏ. Mùa sách chỉ ảnh hưởng đến dấu của Lan. |
| Bếp | Dọn cả hai thùng, giỏ và sàn. Thùng rác `KT_19` được đặt trên sàn. |
| Ngủ | Túi vải, hai bốt, giỏ mây, thảm yoga, tạ, dây và gạch yoga có thể ở sàn chính sau khi rời điểm ban đầu và ra khỏi lối vào. Ghế được ở sàn. |
| Tắm | Cọ bồn cầu, chậu cây, giỏ giặt, thùng rác, ghế, thảm, dép, chậu nhựa, giỏ tắm và cân được ở sàn. Đồ đã cất vào một trong hai tủ đều tính cho tiến độ Nhà 01. |

## Khi sửa màn

- [Story.vi.json](../FG_BeOCD/Assets/_Game/House01/Dialogue/Story.vi.json) chứa thoại. Phong phụ trách nội dung, thứ tự câu và khung thoại trong [Dialogue](../FG_BeOCD/Assets/_Game/House01/Dialogue). [hall.json](../FG_BeOCD/Assets/_Game/House01/Data/hall.json) định vị sảnh, cửa và thang. [cast.json](../FG_BeOCD/Assets/_Game/House01/Data/cast.json) xác định khung nhân vật và điểm chân.
- [HouseVisit.cs](../FG_BeOCD/Assets/_Game/House01/HouseVisit.cs) đếm đồ từng phòng. [HouseDemo.cs](../FG_BeOCD/Assets/_Game/House01/HouseDemo.cs) chuyển trạng thái và kiểm tra bàn giao.
- Nhà 01 dùng [bốn prefab](../FG_BeOCD/Assets/_Game/House01/Rooms). Nếu thay liên kết asset trong scene phòng, đồng bộ lại bằng [HouseScene.Build](../FG_BeOCD/Assets/_Game/House01/Editor/HouseScene.cs). Thử cả scene phòng lẫn Nhà 01 để phát hiện trường hợp chỉ một bên nhận thay đổi.
- [Thiết kế đầy đủ trước khi rút gọn](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs/05_LuongChoi_Nha01.md) lưu bản đồ sảnh, kịch bản và quy trình dựng. [GDD v4.0](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs/01_GDD_BeOCD_Isometric.md) lưu định hướng ban đầu của nhóm.
