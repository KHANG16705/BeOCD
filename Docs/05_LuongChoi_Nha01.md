# Nhà 01 · Đơn hàng bí mật

Demo Unity cập nhật ngày 18/12/2026. Người chơi tự chọn thứ tự phòng, được quay ra sảnh giữa chừng và dọn theo cách của mình.

**Ba quyết định đã chốt**
Lan đón nhân viên một mình. Minh đi công tác và chỉ về lúc bàn giao. Phòng khách và bếp ở tầng trệt, phòng ngủ và phòng tắm ở tầng trên. Cất hết đồ rải rác là xong, không bắt buộc phân loại đúng nhóm.

**Mở bản Unity** trong dự án `FG_BeOCD` bằng **Tools → BeOCD → Open House 01** hoặc nhấp đúp [House01_Demo.unity](../FG_BeOCD/Assets/_Game/Demos/House01/Scenes/House01_Demo.unity). Nhấn Play, chọn **Chơi → Đơn hàng bí mật → An hoặc Nhi → Nhận đơn**. Chọn Play Maximized ở cửa sổ Game nếu muốn xem rộng.

[Menu](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/01_Menu.png) · [Sảnh Full HD](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/04_Hall_FullHD.png) · [Cảnh bàn giao](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/07_Hug.png) · [Bộ ảnh Play Mode](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity) · [Dữ liệu sảnh](../FG_BeOCD/Assets/_Game/Demos/House01/Data/hall.json) · [Lời thoại Unity](../FG_BeOCD/Assets/_Game/Demos/House01/Data/Story.vi.json)

[Bản HTML lưu để so hình](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity/../BeOCD_House01.html) dùng ảnh nền và nút mô phỏng. Scene Unity dùng bốn phòng chơi được. Tiến độ giữ trong phiên Play hiện tại. Dừng Play hoặc nhận đơn mới sẽ bắt đầu lại.

## 1. Một lượt chơi

| Điểm đến | Người chơi thấy và làm gì | Quy tắc chuyển |
| --- | --- | --- |
| Menu | Logo BeOCD, sảnh minh họa, Chơi, Cách chơi. Hiện Chơi tiếp khi đã có lượt | Chơi mở danh sách đơn. Chơi tiếp về đúng lượt đang dở |
| Chọn màn | Một đơn thực sự có thể nhận, **01 · Đơn hàng bí mật**, nhà Minh & Lan, 2 tầng, 4 phòng | Chọn đơn rồi chọn An hoặc Nhi như trong GDD. Cả hai dùng chung cơ chế |
| Cửa chính | Nhân viên đứng trên thảm, Lan đón khách. Khung thoại trên cùng có chân dung, tên và nút Tiếp | Chỉ bật di chuyển khi đóng câu “BIẾN HÌNHHHH!” |
| Sảnh | Thấy tầng hiện tại và số phòng đã dọn. Bấm sàn để tự tìm đường, bấm cửa để đi tới và mở. Có thể dùng WASD hoặc phím mũi tên rồi nhấn E ở gần cửa hay đầu thang. Bấm cầu thang để đổi tầng | Khi đến đúng ngưỡng mới mở cửa. Bấm cửa khác trước khi tới sẽ đổi đích. Lúc qua cửa hoặc đang lên thang thì khóa lệnh mới |
| Lần đầu vào phòng | Dựng phòng trước, đặt nhân viên ở lối vào và phát hai câu riêng. Che HUD dọn đồ | Tiếp, Enter hoặc Space sang câu sau. Đọc hết mới đánh dấu đã nghe, ẩn người, bật chuột |
| Dọn | Kéo thả như demo. Tên món ở dưới, số đồ rải rác còn lại ở góc trên. Có nút Ra sảnh | Ra sảnh về ngay trước cửa vừa đi qua. Quay vào giữ đồ và giỏ, bỏ qua thoại đã nghe |
| Phòng gọn | Cửa đã dọn chuyển màu xanh. Có thể vào xem lại | Khi đủ 4/4 và nhả đồ, sảnh trệt tự hiện sau khoảng 1,35 giây để phát cảnh kết. Chọn Ra sảnh để bàn giao ngay |
| Kết | Lan cảm ơn, Minh về, hai người ôm nhau, nhân viên đi ra. Zoom mặt và hiện lời kết | Chơi lại chọn nhân viên mới hoặc Về menu. Kết cảnh chỉ phát một lần cho một lần bàn giao |

**Nhịp chơi đề xuất.** “Chiều nay chồng tôi về” tạo tình huống hài. Không đếm ngược và không phạt người chơi dọn chậm. Đường chính đi được hoàn toàn bằng chuột. WASD, E, Space, Enter là lối tắt. Esc hủy lượt kéo trước, tiếp đó đóng lớp đang mở, sau cùng mới ra sảnh hoặc mở menu. Nút Chơi tiếp giữ đúng nhân viên và vị trí trong cùng phiên.

![Tầng trệt](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/05_Hall.png)
![Tầng trên](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/06_Upper.png)

## 2. Sảnh, vị trí cửa và cầu thang

Tham khảo [Isometric Interiors của Pixel Salvaje, mục v0.19 Stairs: Connecting Levels](https://pixel-salvaje.itch.io/isometric-interiors) và ảnh cầu thang đã gửi. Giữ ý tưởng hai mặt tường cắt mở, cầu thang một vế, khoảng thông tầng, tay vịn và đồng hồ gỗ. Sảnh BeOCD có lối đi rộng để quay về cửa, thảm định hướng và biểu tượng riêng cho mỗi phòng. Khi chơi chỉ hiện tầng đang đứng. Hình ghép hai tầng phục vụ duyệt bố cục.

| Tầng | Cửa | Dấu hiệu trên cánh | Tâm cửa (u,v) | Điểm đứng trong sảnh (u,v) |
| --- | --- | --- | --- | --- |
| Trệt | Cửa chính bên trái | Nâu gỗ, mái nhà | 0,252 | 65,253 |
| Trệt | Phòng khách | Xanh denim, ghế bành | 0,83 | 64,80 |
| Trệt | Phòng bếp | Xanh xô thơm, dao nĩa | 76,0 | 96,64 |
| Trên | Phòng ngủ | Hồng đất, giường | 0,101 | 64,96 |
| Trên | Phòng tắm | Xanh bạc hà, bồn tắm | 100,0 | 96,64 |

Cửa chính dành cho đầu và cuối đơn. Bốn cửa phòng có vùng chọn riêng. Tên và dấu ✓ bổ sung cho màu và hình, người chơi vẫn phân biệt được khi khó nhận ra màu.

- Khung thiết kế 1280×720, 2D isometric 2:1. Lưới 128×64, mỗi bước một ô tăng 64 đơn vị u hoặc v. Sàn 512×320 đơn vị, tương ứng 8×5 ô. Tọa độ màn hình tính từ góc trên trái theo `x = 544 + u − v`, `y = 259 + (u + v)/2 − z`. Bước tìm đường 16 đơn vị, bằng 1/4 ô.
- Chân cầu thang (438,60,0), đầu thang (214,60,224). Mỗi bậc đi 16 đơn vị theo −u và cao 16 px. Tổng 14 bậc. Từ trệt tiếp cận qua (464,80), lên đến (176,64) ở lầu. Đường xuống chạy ngược. Khung chuyển tầng khoảng 1,85 giây. Điểm đặt chân quyết định độ cao.
- Cả hai tầng dùng chung [Navigation.cjs](../FG_BeOCD/ArtPreviews/House01_Welcome/Source/Navigation.cjs). Vùng chân 32×32 theo u,v tương đương hình thoi 64×32 px trên sàn, tâm là pivot chân. Tường chiếm 14 đơn vị ở hai mép phía sau. Tâm bàn chân ở trong giới hạn u từ 30 tới 496, v từ 30 tới 304. Mép chạm nhau được phép. Bóng, đầu, tóc và tay không chiếm thêm diện tích.
- Mỗi hàng `navigation.obstacles` trong [hall.json](../FG_BeOCD/ArtPreviews/House01_Welcome/hall.json) ghi tên, u nhỏ, v nhỏ, u lớn, v lớn và chiều cao. Tầng trệt chặn bàn, giỏ ô, đồng hồ và gầm thang. Trên lầu chặn bàn, chậu cây và toàn bộ ô thông tầng có lan can. Mở rộng chân đế mỗi vật 16 đơn vị mỗi phía để kiểm tra đường đi của tâm chân nhân viên. Quét toàn đoạn di chuyển kể cả khi khung hình chậm. Khi đi chéo bằng phím, trượt theo cạnh còn trống.
- Bấm sàn sẽ tìm đường theo bốn hướng tới vị trí trống gần đích. Khi dùng chuột sau khi đi bằng phím, chỉ nối tới điểm lưới đầu tiên bằng đoạn thông thoáng. Cửa và thang chỉ kích hoạt sau khi đến đúng điểm đứng. Vùng bấm theo nét vẽ của cánh cửa, thân thang, tay vịn và ô thông tầng. Sàn bên cạnh vẫn nhận click đi bộ.
- Thứ tự vẽ áp dụng theo vị trí chân so với từng chân đế. Khi vật phía trước che đầu hoặc thân, giảm độ đục của lớp đó còn 30% khi đi ở sảnh. Giữ nguyên va chạm. Lúc leo, vẽ người giữa mặt bậc và tay vịn gần. Xem [sát bàn](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/AtBench.png), [sau cầu thang](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/BehindStairs.png) và [cạnh lan can](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/PastRail.png).
- Mỗi ảnh trong `hall.json.layers` có hình chữ nhật [trái, trên, rộng, cao] trên khung gốc. Cửa mở và đóng cùng gốc khung, chiều cao ảnh khác nhau. Khi nhập Unity căn theo ngưỡng cửa, tránh lấy tâm của hai ảnh làm mốc chung. Tách vị trí người trong phòng khỏi vị trí người ngoài sảnh. `entry` trong JSON thoại là tọa độ xem trước trên ảnh 1280×720, `spawn` là tọa độ u,v của sảnh.
- Ba phòng khách, bếp và tắm có cửa trong ảnh hiện tại. Ở phòng ngủ, nối thêm một ô ngưỡng lát gỗ ngoài biên sàn để tránh che laptop, thắt lưng và túi xách. Lúc vào phòng khách, nhân viên đứng giữa cửa và hai chiếc ô, ở bếp đứng sát cửa bên trái chậu cây. Vòi và mép bồn ở phòng tắm được vẽ trước chân nhân viên.
- [Bốn ngưỡng cửa ở 1×](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/RoomEntries_1x.png) được cắt từ ảnh chạy thật của bản HTML. Ảnh nền từng phòng có tỷ lệ khác sảnh. Hệ số trình bày `entryScale` trong Story.vi.json là 1,5 ở phòng khách, bếp và phòng ngủ, 1,375 ở phòng tắm. Áp dụng đều hai trục quanh tâm chân khi thoại. Nhân vật cao khoảng 144 px hoặc 132 px trên các ảnh này. Đây là thông số ghép với ảnh chụp của bản thử. Khi ghép scene thật, dùng mốc sàn và camera của phòng, kiểm tra lại với chiều cao cánh cửa và mặt bàn trước khi chọn tỷ lệ.

## 3. Thoại và diễn xuất

Nguồn của bản thử là [Story.vi.json](../FG_BeOCD/ArtPreviews/House01_Welcome/Story.vi.json). Ký hiệu `$` thay bằng tên và chân dung An hoặc Nhi. Tên, biểu cảm và câu thoại nằm cùng hàng dữ liệu. Bấm một lần đi một câu. Giữ phím không tự lướt. Nút cuối đổi thành Vào nhà, Dọn thôi hoặc Rời đi tùy cảnh.

### Lúc nhận đơn

- **Lan** — “Ôi, may quá, cậu tới rồi! Chiều nay chồng tôi đi công tác về, mà nhà cửa còn bừa bộn quáaaa!”
- **Lan** — “Cậu giúp tôi dọn cho ngăn nắp thật nhanh nhé. Anh ấy mà thấy cảnh này thì gia đình tôi tan nát mất, hu hu…”
- **Nhân viên** — “Chị yên tâm! Em sẽ cho ngôi nhà này… BIẾN HÌNHHHH!”

### Tự nhủ ở cửa từng phòng

| Phòng | Câu đầu | Câu thứ hai |
| --- | --- | --- |
| Phòng khách | Ơ, bộ ấm chén đang chơi trốn tìm à? Ấm một nơi, chén một nẻo. | Mình gom cả bộ lên khay trước. Còn sách thì… bốn mùa trong một ngày luôn! |
| Phòng bếp | Ủa, ai bày tiệc mà mời cả nồi niêu xuống sàn thế này? | Để mình thử cái giá inox kia. Xếp đĩa vào rãnh nghe «keng» một cái là mê! |
| Phòng ngủ | Chỗ này là phòng ngủ hay phòng trưng bày… những thứ chưa kịp gấp? | Cứu cái laptop trước đã. Nó sắp thành thảm chùi chân rồi! |
| Phòng tắm | Chà, thơm thế! Khoan… chai nào là dầu gội, chai nào là nước giặt vậy? | Thôi, nhặt mấy cuộn giấy lên chỗ khô trước. Còn vịt thì cứ việc bơi nhé! |

### Khi bàn giao

| Diễn xuất | Người nói | Thoại |
| --- | --- | --- |
| Lan chạy lại. Nghe tiếng chìa khóa | Lan | Trời ơi, sạch quá! Cảm ơn cậu, cảm ơn cậu nhiều lắm! Ơ… tiếng chìa khóa! |
| Mở cửa chính, Minh bước vào | Minh | Anh về rồi đây! Ủa… em ơi, ai đây? |
| Lan vội đỡ lời | Lan | À… bạn giao hàng ấy mà anh! |
| Minh nhìn quanh rồi ôm Lan. Tim bật lên | Minh | Nhà mình đẹp quá! Em vất vả rồi. Lại đây anh ôm cái nào! |
| Nhân viên lách qua hai người và đi ra cửa | Nhân viên | Dạ, em vừa giao xong… một căn nhà sạch bong. Em xin phép ạ! |

Máy quay theo nhân viên ra cửa rồi phóng gần trong 0,6 giây. Nhân viên giữ nét mặt bình thường trong câu chào tạm biệt và suốt lúc rời đi. Chỉ khi màn kết quả **Nhiệm vụ hoàn thànhhhhhh!** hiện lên mới chuyển sang mặt cười nhắm mắt, có giọt mồ hôi. Giữ màn hình kết để đọc câu “Lần đầu đi dọn nhà mà kiêm luôn giao hàng…”.

![Đoạn kết](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/08_Final.png)

## 4. Cách tính “đã cất” trong Unity

Giữ [logic kéo thả dùng chung](04_KeoThaDungChung.md). Mỗi phòng thêm một lớp chuyển dữ liệu từ trạng thái vật lý sang tiến độ cốt truyện. Không dùng điểm phân loại trong demo làm điều kiện mở kết cảnh.

| Demo hiện có | Giữ lại | Thay đổi riêng cho đơn này |
| --- | --- | --- |
| [Phòng ngủ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity) · 50 món rời, 8 áo treo và ghế | Cửa trượt, ngăn, khay kéo, xoay vị trí ghế, kiểm tra thể tích | Ghế có thể ở sàn. Quần áo nằm lọt trên kệ là đạt, không chấm theo ngăn trên hay ngăn dưới |
| [Phòng tắm](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Scenes/Bathroom_V3_Demo.unity) · 65 món, 28 món có bài phân loại | Giỏ, tủ gương, lavabo, khoảng trống ống nước, đồ con theo khay | Chai ở kệ trống vừa chiều cao tính là cất. Phân loại 28 món là gợi ý. Giữ các điểm neo riêng của vòi, móc và trục giấy |
| [Phòng bếp](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Scenes/Kitchen_V3_Demo.unity) · 82 ID gồm 24 món mẫu và 58 món ngoài | Ba tủ, ba ngăn, giá inox, tự xoay, xếp lồng | Mẫu đã gọn không buộc động vào. Đĩa có thể trên bàn hoặc rãnh. Chỉ xoay, úp hoặc lồng khi vừa cơ cấu chứa |
| [Phòng khách](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Scenes/LivingRoom_55_Demo.unity) · 55 món | Chen sách, xoay, xếp chồng, khay trà, bốn ngăn và lớp che | Sách có thể đứng, nằm, trộn mùa. Cốc gọn trên bàn cũng đạt. Không bắt xếp thành bộ |

**Đơn vị tính là từng ID.** Đặt khóa theo (nhà, phòng, ID món). Đánh dấu rõ đồ rải rác lúc bắt đầu bằng danh sách ID lấy từ bố cục đã duyệt. Khu bày tạm gồm vùng khui đồ, sàn rải đồ và các vị trí tạm có đồ lúc khởi tạo. Chỉ tính món có thể di chuyển. Phân biệt nội thất cố định, món đã gọn và đồ được phép đỗ trên sàn. Số ID toàn phòng trong bảng trên dùng để rà dữ liệu, không phải số bắt buộc cất.

| Trạng thái | Còn phải cất? | Ví dụ |
| --- | --- | --- |
| Rải rác hoặc đang đặt tạm | Có | Laptop ở sàn, bát trên vùng khui, hũ mỹ phẩm bị chuyển từ góc sàn này sang góc khác |
| Còn trong giỏ | Có, mỗi ID một lần | Đã gom sáu món, giỏ bị ẩn vẫn còn sáu món |
| Đang kéo hoặc xem trước | Chưa ghi kết quả | Không phát kết cảnh trong lúc giữ món cuối. Esc hay thả sai khôi phục đúng trạng thái cũ |
| Đã đặt ổn định | Không | Mặt bàn, kệ, tủ, ngăn kéo, giường, khay đã đặt, vị trí treo hoặc vùng đỗ hợp lệ cho vật dùng trên sàn |
| Được đặt sẵn và đang gọn | Không | Đồ mẫu, sách ở kệ. Nếu bị lấy ra vứt xuống sàn thì chuyển sang rải rác |

1. Chỉ cập nhật sau khi thao tác đã được xác nhận. Giữ kích thước, pivot, chiều cao, diện tích đáy, vùng đỡ và kiểm tra không lấn mép, không xuyên nhau. Cho phép che tầm mắt khi thể tích không giao nhau. Mọi mặt đặt chung nhận đồ vừa hình học trong chế độ cốt truyện. Không yêu cầu đúng nhóm, màu, mùa hay đúng một vị trí.
2. Rãnh, móc và vị trí xếp lồng vẫn cần hình học tương thích. Nếu cơ cấu đó không nhận, luôn có phương án cất trên mặt phẳng khác đủ chỗ. Kiểm tra từng ID có ít nhất một đích và chạy một lượt cất đồng thời tất cả để phát hiện thiếu diện tích.
3. Khay và vật con giữ liên kết khi di chuyển. Chỉ tính vật con đã gọn nếu nó đặt hợp lệ và vật đỡ cuối cùng ở nơi hợp lệ. Dùng tập ID duy nhất để tránh đếm đôi qua nhiều lớp. Kiểm tra lại cả nhóm sau khi dịch khay, chen sách hay thay đổi tư thế.
4. Đánh dấu phòng xong khi tập ID còn rải rác rỗng, giỏ phòng trống, không còn thao tác kéo và mọi ID đều có đúng một nơi tồn tại. Bỏ dấu ✓ nếu người chơi bày đồ ra trước lúc bàn giao. Khi chỉ còn vài món, nút **Tìm đồ** có thể nháy viền món, giỏ hoặc tay nắm đang che nó.
5. Mỗi phòng giữ giỏ riêng như demo. Không mang đồ qua cửa ở đơn này. G/B và nút chuột tương ứng chỉ hoạt động trong các phòng có giỏ. Ra sảnh lưu nguyên đồ đang gom. Có thể trở vào phòng lấy ra tiếp.

## 5. Tài sản hình ảnh và âm thanh

Áp dụng [quy chuẩn hình ảnh](02_HuongDan_ThietKe_Asset_Isometric.md). Sảnh dùng pixel art 2D, các mảng sáng tối phẳng, viền nâu đậm, cạnh bắt sáng mảnh và màu gỗ ấm. Gạch xanh xám ở trệt, thảm đỏ đất dẫn từ cửa vào. Lầu trên có ván gỗ, thảm xanh ngọc và cửa sổ nhìn ra tán cây. Bảng thoại kem, chân dung ở trái và nút tiếp nằm cố định bên phải.

| Nhóm | Đã vẽ trong bản duyệt | Khi nối Unity |
| --- | --- | --- |
| Sảnh · 10 PNG | Ground, Upper, EntryBench, LandingBench, Umbrellas, Clock, Pot, StairFlight, StairRail, Balustrade | Tách vùng đi, ngưỡng, ô thông tầng và thứ tự trước sau của tay vịn |
| Cửa · 10 PNG | Entry, Living, Kitchen, Bedroom, Bath, mỗi cửa có ảnh đóng và mở | Đặt chung điểm bản lề và ngưỡng, thêm khung trung gian nếu cần |
| Chân dung · 10 PNG | An và Nhi dùng neutral, wink. Lan và Minh dùng neutral, concern, warm | Cả bốn nhân vật dùng ảnh 96×102. Giữ tỉ lệ 16:17 khi hiển thị. Chỉ dùng wink ở màn kết quả |
| Cảnh diễn · 3 PNG | Lan, Minh và tư thế hai người ôm nhau | Hiện có dáng tĩnh và chuyển vị trí. Bổ sung chu kỳ bước cho Lan và Minh, khung chìa khóa và chuyển tư thế ôm |
| Phụ trợ · 3 PNG | Ngưỡng cửa phòng ngủ, logo, trái tim | Dựng khung thoại co giãn, nút thường, rê và nhấn, dấu đã dọn và thẻ chọn đơn từ mẫu HTML |
| Nhân viên · 2 PNG | [An](../FG_BeOCD/ArtPreviews/House01_Welcome/Sprites/An.png) và [Nhi](../FG_BeOCD/ArtPreviews/House01_Welcome/Sprites/Nhi.png), mỗi người 48 khung vẽ ở kích thước hiển thị | Ô 96×128, 128 PPU, chân (48,8) từ góc dưới trái. Dùng cùng mốc cho cả 4 hướng và cả 3 trạng thái |
| Âm thanh cần làm | Bản thử chạy im lặng | Tiếng bước gạch và gỗ, tay nắm cửa, chìa khóa, phản hồi cất đồ, chuông phòng xong và nhạc kết ngắn |

Tổng cộng **38 PNG** trong Sprites. Dùng Point, không mipmap, không nén mất chi tiết, xuất ảnh gốc riêng khỏi ảnh chụp giao diện. Các ảnh 1920×1080 dùng để duyệt khung hình. Nhập các layer gốc vào Unity để tránh lấy ảnh chụp đã co giãn làm sprite.

### Nhân vật ở độ phân giải gốc

[Biểu cảm theo từng cảnh](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/Expressions.png) · [Bộ chân dung](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/Portraits.png)

An, Nhi, Lan và Minh dùng chung [bảng mẫu nhân vật](../FG_BeOCD/ArtPreviews/House01_Welcome/Source/HouseCast.png) tạo bằng ImageGen. [Workers.cjs](../FG_BeOCD/ArtPreviews/House01_Welcome/Source/Workers.cjs) lấy mẫu vùng đầu, giới hạn bảng màu và dựng trang phục, chuyển động, chân dung và tư thế ôm trên lưới pixel. Xem [hai nhân viên từ trước và sau](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/WorkerPair.png). Hai bảng WorkerModels và WorkerPortraits của lần thử trước chỉ lưu làm tham khảo.

An và Nhi giữ nét mặt bình thường khi chọn nhân viên, đi lại, bê khay và nói chuyện ở cả bốn phòng, kể cả khi đã dọn đủ 4/4. Thanh thoại và đoạn zoom ra cửa dùng `neutral`. Lan và Minh chỉ thay đổi nhẹ chân mày và khóe môi. Biểu cảm hài của nhân viên được kích hoạt bởi trạng thái kết quả `done`. Khi chơi lại, thẻ chọn nhân viên trở về `neutral`.

[So sánh trên cùng nền](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/Characters_Comparison.png) · [Dáng người và đồng phục](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof/Cast.png) · [Thông số cắt sheet](../FG_BeOCD/ArtPreviews/House01_Welcome/cast.json)

- Theo [GDD mục 4.2, 5.1, 6.2 và 10.1](01_GDD_BeOCD_Isometric.md), cả bốn người dùng dáng gọn khoảng 2,5 đầu. Mốc từ chân tới đỉnh tóc là 96 px, tương ứng 6 đơn vị cao H, đầu khoảng 38 px. Búi tóc, bước chân và dáng cúi có thể thay đổi vài pixel. Trên cùng lưới, mặt bàn cao 49 px, tay nắm cửa 56 px, cánh cửa 128 px và bậc thang 16 px. Ô lấy sáng cố định nằm trên cửa, tách khỏi chiều cao thông thủy.
- An tóc ngắn nâu hạt dẻ, khăn xanh. Nhi búi tóc buộc dây cam, khăn vàng. Hai người mặc áo kem xắn tay, tạp dề xanh rêu có túi trước và dây chéo sau, quần than và giày nâu. Lan tóc dài có hoa cài và váy cam đất. Minh đeo kính, áo xanh. Giữ cùng cách vẽ mắt, viền một pixel theo chất liệu và mảng sáng tối phẳng. Tách bóng khỏi chân.
- Mỗi sheet 384×1536, 4 cột, 12 hàng từ trên xuống. Hàng 1–4 đứng, 5–8 đi, 9–12 bê khay. Trong mỗi nhóm, thứ tự lần lượt là Đông Nam, Tây Nam, Đông Bắc, Tây Bắc. Điểm chân (48,120) từ góc trên trái tương đương pivot Unity (0.5,0.0625). Đặt Max Size ít nhất 2048 để tránh thu nhỏ cả sheet. Ảnh Lan và Minh cùng kích thước ô với nhân viên. Ảnh ôm 144×128 dùng cùng trục chân y.
- Bản duyệt dùng trực tiếp các sheet trong thư mục sảnh. Giữ nguyên bộ gốc 48×64 của dự án. Vẽ nhân vật ở tọa độ nguyên trên khung 1280×720, không thu nhỏ riêng lúc mở menu và đọc thoại. Phóng toàn khung bằng lấy mẫu điểm khi màn hình lớn hơn. Ở 1920×1080 hệ số là 1,5× nên bề rộng pixel hiển thị luân phiên 1 và 2 pixel.
- `CheckCast.cjs` rà khung bị cắt, độ trong suốt ở viền, màu, mốc chân và đối chiếu màu từng điểm ảnh của An và Nhi trong ảnh chụp sảnh với sheet ở cả hai kích thước. Trạng thái bê khay có trong sheet để dùng về sau. Bản duyệt hiện đi lại và đứng chờ.
- [CheckNavigation.cjs](../FG_BeOCD/ArtPreviews/House01_Welcome/Source/CheckNavigation.cjs) kiểm tra kết nối của 420 điểm tầng trệt và 394 điểm tầng trên, thử 3.256 lượt đi theo trục với bước dài, điểm dừng ở bảy vật cản, khe hẹp, đường vòng và lối vào các cửa. Bản kiểm thử trình duyệt còn giữ phím sát bàn và bấm sàn cạnh lan can. Các kiểm tra này áp dụng cho hai sảnh. Khi có thoại trong phòng, nhân vật đứng yên ở ngưỡng cửa.

## 6. Bản Unity và kiểm thử

Xem [hướng dẫn đọc code theo hành động](06_DocCodeTheoHanhDong.md). Từ `HouseDemo.Update`, đi tới [MovePlayer](../FG_BeOCD/Assets/_Game/Demos/House01/Actions/MovePlayer.cs) để xem cách đi trong sảnh hoặc [EnterRoom](../FG_BeOCD/Assets/_Game/Demos/House01/Actions/EnterRoom.cs) để theo dõi lúc đổi phòng và chuyển thoại.

[HouseDemo.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HouseDemo.cs) điều khiển menu, di chuyển, hội thoại, vào phòng và bàn giao. [HallMap.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HallMap.cs) dùng tọa độ từ `Data/hall.json` và diện tích chân từ `Data/cast.json`. [HouseArt.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HouseArt.cs) và [HouseUI.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HouseUI.cs) hiển thị hình, các lớp che, chân dung và giao diện. Bộ ảnh trong `Art` được nhập theo Point, không nén và không tạo mipmap.

[HouseScene.cs](../FG_BeOCD/Assets/_Game/Demos/House01/Editor/HouseScene.cs) tạo bốn prefab trong `Rooms` từ bốn scene gốc và dùng lại sprite, manifest cùng mã điều khiển của từng demo. Mỗi lần vào một phòng mới, [HouseVisit.cs](../FG_BeOCD/Assets/_Game/Demos/House01/HouseVisit.cs) tạo một thể hiện của prefab, chuyển camera và tắt điều khiển trong lúc thoại. Sau câu cuối phải nhả chuột, Space hoặc Enter. Ra sảnh tạm ẩn phòng. Nếu sửa các tham chiếu trong scene gốc thì chạy lại `BeOCD.House01.HouseScene.Build` ở Unity batch mode để đồng bộ prefab. Không cần thêm các scene phòng vào Build Settings để bấm Play trong Editor.

### Đếm đồ trong bản hiện tại

Rê chuột lên **Gợi ý** để đọc tên tối đa bốn món còn lại. Cất theo bề mặt tương thích của trò chơi cũ. Các giới hạn hình học, vị trí treo, rãnh tủ và danh sách bề mặt hợp lệ của từng demo vẫn áp dụng. Các điều kiện mở rộng ở mục 4 là hướng thiết kế. Phiên bản này đọc vị trí đã xác nhận của từng món và trạng thái giỏ, độc lập với điểm xếp đúng nhóm.

| Phòng | Cần cất lúc đầu | Điều kiện |
| --- | ---: | --- |
| Khách | 25 | Cất đồ trên sàn và trong giỏ. Giỏ mây đựng ô đặt được ở sàn. Ô phải cắm vào giỏ. Cốc, ấm trên khay chỉ được tính khi đã cất cả khay. Sách không cần đúng mùa. |
| Bếp | 32 | Dọn đồ trên sàn và hai khay gỗ tạm, lấy hết đồ trong giỏ. Thùng rác có thể ở sàn. Bát đĩa trên bàn đã có điểm tựa, không buộc úp vào giá. |
| Ngủ | 50 | Cất hết 50 món. Có thể kéo chen 8 áo treo để xếp theo màu. Thanh áo không tính vào số đồ còn rải rác. Túi, bốt, giỏ mây, thảm yoga, tạ, dây kháng lực và gạch yoga có thể chuyển sang sàn trong phòng, ra khỏi vị trí ban đầu. Mép ngoài theo v tối đa 290, riêng giỏ mây lớn 330. Ghế di chuyển tự do. |
| Tắm | 24 | Cất đồ dưới sàn và trong giỏ. Thảm, dép, chậu, cọ bồn cầu, cây, giỏ đựng, cân, ghế và thùng rác được đặt ở sàn. Hai tủ nhận món vừa ngăn. Không cần đạt điểm phân loại 28/28. |

### Chạy lại kiểm thử Unity

Đóng Editor đang mở dự án này. Chạy lệnh sau từ thư mục `FG_BeOCD` trong PowerShell, thay đường dẫn Unity nếu cài ở vị trí khác. Bài thử tự thoát khi xong. Chỉ dùng `-quit` khi dựng lại scene bằng `HouseScene.Build`.

```powershell
& 'D:/Python/6000.6.0f1/Editor/Unity.exe' -batchmode --burst-disable-compilation -projectPath "$PWD" -executeMethod BeOCD.House01.HouseCheck.Run -logFile "$PWD/Logs/house-play.log"
```

[HouseCheck.cs](../FG_BeOCD/Assets/_Game/Demos/House01/Editor/HouseCheck.cs) chạy trong Play Mode, thử đường đi ở hai tầng, các vật cản, bốn cửa, thang hai chiều, khóa điều khiển lúc thoại, quay lại phòng và bàn giao. Tuyến thử là khách → bếp → ngủ → tắm. Ở phòng khách, bài thử dùng chuột với sách và giỏ, sau đó giải 55 đích bằng `LivingLayout.Resolve` và nạp bố cục vào phòng để thử tiến độ. Ba phòng khác dùng thao tác chuột và phím mô phỏng. Ảnh kết quả nằm trong [Unity](../FG_BeOCD/ArtPreviews/House01_Welcome/Unity). Chưa lưu ra đĩa giữa hai lượt chạy, chưa thử đủ 24 thứ tự dọn phòng.

### Cách chạy lại bản duyệt

Mở trực tiếp `FG_BeOCD/ArtPreviews/House01_Welcome/BeOCD_House01.html` bằng Chrome hoặc Edge. Bản đã đóng gói không cần máy chủ. Để dựng lại từ nguồn, chạy các lệnh sau trong thư mục đó, với Node.js có `pngjs`, `playwright-core` và Chrome trên máy. Có thể trỏ biến môi trường `CHROME_PATH` đến trình duyệt.

```powershell
node Source/HouseArt.cjs
node Source/Pack.cjs
node Source/Check.cjs
```

`Check.cjs` kiểm tra bản HTML trong Chrome và ghi ảnh vào [Proof](../FG_BeOCD/ArtPreviews/House01_Welcome/Proof). Ảnh sắp xếp trong HTML lấy từ các bản duyệt đã có, gồm cả ảnh phòng tắm sau khi cất của V2. Chúng minh họa chuyển cảnh và không dùng làm dữ liệu kiểm tra hoàn thành.
