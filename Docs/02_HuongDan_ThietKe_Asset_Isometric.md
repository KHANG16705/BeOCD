# Mỹ thuật và kỹ thuật asset BeOCD · Nhà isometric 2:1

**Cập nhật 16/12/2026** · [Phòng khách 55 món](#phong-khach) · [Sách Bốn Mùa](#sach-bon-mua) · [Che khuất](#khach-che-khuat) · [Kéo thả bốn phòng](04_KeoThaDungChung.md)

**Cập nhật ngày 18/12/2026** · [Scene phòng ngủ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity) · [Dữ liệu gốc](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json) · [Ảnh và biên bản Play Mode](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/PlayCheck.md)

BeOCD dùng **pixel art 2D đổ bóng phẳng (flat-shaded), chiếu song song isometric 2:1**. Sprite giữ nguyên kích thước khi di chuyển. Lưới 128×64 px định tỷ lệ căn phòng, lưới 8×4 px căn đáy đồ. Khi hai món che nhau, xét phần không gian mỗi món chiếm. Bóng không chiếm chỗ.

| Bạn đang làm gì? | Đọc trước |
|---|---|
| Chơi thử phòng tắm V3 hoặc dùng lại giỏ cho phòng khác | [Gom đồ và mở giỏ](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/README.md) · [Giỏ dùng chung](#gio-v3) |
| Chơi thử phòng tắm V2 | [Hướng dẫn bằng chuột và bàn phím](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/README.md) · [Mục tiêu và hai tủ](#tam-tu) |
| Vẽ hoặc sửa đồ phòng tắm | [Bố cục và asset](#phong-tam) · [Lưới và mặt đặt](#tam-luoi) · [Logic kéo thả](#tam-keo) · [Tra đủ 65 món](#tam-danh-muc) · [Kiểm thử](#tam-test) |
| Vẽ một món mới, chọn màu và chất liệu | [Mẫu tham khảo](#mau) · [Nét vẽ](#net) · [Bảng màu](#mau-sac) |
| Dựng phòng khác cùng phong cách | [Bố cục cả nhà](#bo-cuc) · [Tỷ lệ và lưới](#luoi) · [Đóng gói](#dong-goi) |
| Căn vật vào bàn, kệ, tủ | [Đo đáy và tính va chạm](#hinh-hoc) · [Bảng mặt đỡ](#mat-do) · [Tra 50 món, áo treo và ghế](#danh-muc) |
| Sửa kéo thả, che khuất, cửa hoặc khay | [Thao tác và thứ tự vẽ](#tuong-tac) · [Cơ cấu chuyển động](#co-cau) |
| Đưa thay đổi vào Unity | [Tệp cần sửa](#du-lieu) · [Nghiệm thu](#nghiem-thu) · [Chẩn đoán](#chan-doan) |

Mục 1–7 dùng phòng ngủ Warm Oak làm mẫu. Mục 8–9 mô tả phòng tắm V2 và V3. Mục 10 ghi thông số phòng khách Denim & Walnut. Mỗi phòng dùng gốc tọa độ, bước căn đồ nhỏ và cách mở tủ riêng. Xem [cách tích hợp bếp V3 và các phòng khác](04_KeoThaDungChung.md).

![Phòng ngủ mẫu trong Unity sau khi xếp 50 món và 8 áo treo, tủ mở](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png)

[Bản mỹ thuật gốc 1×](../FG_BeOCD/ArtPreviews/WarmOak36/Bedroom_Open_1x.png) · [Bản mỹ thuật gốc 1920×1080](../FG_BeOCD/ArtPreviews/WarmOak36/Bedroom_Open_1920x1080.png) · [36 món ban đầu](../FG_BeOCD/ArtPreviews/WarmOak36/Inventory_36_Detail.png) · [Ba trạng thái cửa bản gốc](../FG_BeOCD/ArtPreviews/WarmOak36/Wardrobe_Open_Half_Closed.png)

<a id="mau"></a>
## 1. Cách đọc mẫu và nguồn tham khảo

| Nguồn | Quan sát cụ thể | Áp dụng trong BeOCD |
|---|---|---|
| [Pixel Salvaje · Isometric Interiors](https://pixel-salvaje.itch.io/isometric-interiors) và [TinyHouse!](https://pixel-salvaje.itch.io/tinyhouse) | Đồ nhìn được cả mặt trên và hai mặt bên. Mỗi vật liệu có một vùng màu chính đủ rộng để nhận ra hình khối từ xa. | Dựng khối và bóng tiếp xúc trước. Xác định nét riêng sau bằng tay nắm, viền đệm, quai túi hoặc gáy sách. |
| [Góc bàn và giường](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8yNzc3NzY1Mi5wbmc=/original/q%2BlnbL.png) · [Bàn máy tính](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8xMTM3MDM3NC5wbmc=/original/kalDf1.png) · [Chăn và đèn](https://img.itch.zone/aW1nLzExNjkzMjIzLnBuZw==/original/OSGih5.png) | Cụm làm việc cao và dày chi tiết. Giường thấp có mảng vải lớn làm chỗ nghỉ mắt. | Giữ tủ bên trái, bàn hai tầng kệ mở ở góc sau, ghế xoay phía trước, giường và tủ nhỏ bên phải. Gối phồng, chăn gấp ở chân giường. |
| [Kệ sách](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8yMjI4MTMxMi5wbmc=/original/Y8su9N.png) · [Books](https://pixel-salvaje.itch.io/books) · [Các tư thế sách](https://img.itch.zone/aW1nLzIyMjgxMjgyLnBuZw==/original/kv5NuB.png) | Gáy sách đứng, sách nghiêng và chồng sách tạo nhịp. Khoảng hở cho thấy chiều sâu kệ. | Gom vài quyển cùng cỡ rồi xen một cụm khác chiều. Kệ trên ưu tiên sách, kệ dưới dành cho cây, khung ảnh và đồ cá nhân. |
| [Unpacking · trang chính thức](https://www.unpackinggame.com/) và hai ảnh phòng người dùng cung cấp | Nhìn từ cửa phòng vẫn đoán được đồ dùng thuộc khu vực nào. Mật độ đến từ các nhóm sinh hoạt có liên hệ với nhau. | Chia phòng theo góc học tập, thay đồ, nghỉ ngơi và tập nhẹ. Chừa mặt đặt cho món cần kéo và lối nhìn tới tay nắm. |

Ảnh bàn gỗ thật do người dùng cung cấp là mẫu cho hai vách đứng, vách chia giữa và mặt làm việc sâu. Bản duyệt giữ **hai tầng kệ mở**, bỏ cánh phía trên bàn và giữ trống khoảng để màn hình. Cánh trượt thuộc tủ áo. Kích thước, bố cục và bảng màu cuối dựa vào bản vẽ BeOCD. [Giải thích của tác giả bộ tham khảo](https://itch.io/post/18064567) phân biệt biến thể kích thước tường, sàn với đồ nội thất. Ô 128×64 là quy ước riêng của dự án. Dùng hình công khai làm tài liệu quan sát, chỉ đóng gói sprite do dự án tạo hoặc có quyền sử dụng.

<a id="net"></a>
## 2. Những dấu hiệu cần giữ giữa các phòng

- **Hình khối.** Vẽ chân đế hình thoi trước, dựng cạnh đứng thẳng. Cạnh xiên đi 2 px ngang rồi 1 px dọc. Dùng cùng góc nhìn cho cửa, tay nắm, mép sách và vạt chăn. Gần và xa có cùng tỷ lệ.
- **Ánh sáng.** Nguồn sáng cố định từ trên trái. Mặt trên nhận nhiều sáng, mặt bên chìm hơn, gầm và khe ráp tối nhất. Mép đón sáng có nét mảnh ngắt quãng. Điểm sáng nhất tập trung ở góc bo, khóa đồng, gờ cốc hoặc mép kính.
- **Nét.** Viền chọn màu theo chất liệu (Sel-Out) rộng khoảng 1 px ở 1×. Dùng nâu mận cho gỗ và xanh đen cho vải chàm. Tránh viền đen tuyền, làm nhòe biên, lọc mịn và nhiễu phủ đều. Phác bằng 4–5 bậc màu chính trên một chất liệu, thêm màu trung gian có chủ đích ở chi tiết.
- **Bề mặt.** Gỗ có vài nét vân ngắn song song thớ, đầu ván tối và cạnh sáng. Vải dùng cụm nếp gấp, cạnh hơi võng, góc gối có nếp ép. Kim loại có chấm lóe nhỏ. Kính dùng mảng xanh lạnh và vệt phản chiếu dứt khoát. Hạn chế lặp họa tiết trên nền sau đồ nhỏ.
- **Bóng.** Vật đặt trên mặt phẳng có phần tối sát đáy. Mép trước ngăn che phần lọt phía sau. Tách bóng của đồ di động khỏi mặt bàn, kệ và giường để khi nhấc không còn vết đen. Bóng gắn với nền chỉ dành cho cụm cố định.
- **Tỷ lệ.** Kiểm tra ghế có thể lọt giữa hai chân bàn, mặt ghế thấp hơn mặt bàn, khoảng trên laptop đủ mở nắp, mép trên tủ dưới đỉnh tường. Trên kệ, để lộ một phần ván ở cả hai phía của áo. Nét viền áo và mép kệ phải đọc được thành hai lớp riêng ở 1×.

### Cách dựng và duyệt một sprite ở 1×

1. **Đặt vật cạnh một món cùng công năng.** Chọn ảnh mốc ở đúng độ phân giải. So độ rộng vai áo với lòng ngăn, mặt ghế với gầm bàn, thân laptop với chỗ ngồi. Dùng kích thước khung PNG để xuất file, dùng phần có hình và điểm chạm để so tỷ lệ.
2. **Vẽ đáy và hình bao.** Đánh dấu chỗ chân hoặc cạnh đáy chạm mặt đỡ. Dựng trục đứng, mặt trên và hai mặt bên. Đặt thử một bản ở sàn, một bản trên mặt đỡ bằng cùng PNG. Xem ở 1× xem có nhận ra món chỉ qua hình bao hay chưa.
3. **Khóa mảng màu lớn.** Tách mặt sáng, mặt trung gian, mặt khuất và khe tối trước khi thêm vân. Trên đồ nhỏ chỉ giữ vài dấu hiệu đặc trưng. Chỗ cạnh cùng màu chạm nhau cần một viền tối hoặc một nấc sáng để người chơi vẫn nhận ra mép.
4. **Thêm chi tiết theo vật liệu.** Chia vân theo từng tấm ván. Nét thớ dừng ở mối ghép. Nếp vải đổi hướng tại điểm tì. Bo góc bằng cụm pixel có chủ đích. Giữ các đường thẳng theo trục 2:1, tránh răng cưa dài ngắn thất thường và viền bán trong suốt do đổi kích thước.
5. **Kiểm tra trên nền thật.** So từng món trên thảm tối, ván gỗ, ga chàm và tường sáng. Thử nhấc ra để lộ toàn bộ nền phía sau. Xóa quầng màu và bóng còn dính trên bề mặt. Xem riêng các khe nhỏ ở quai túi, chân đèn, bánh xe và tay nắm.

| Cụm đã duyệt | Cách giữ đúng cá tính của phòng | Lỗi cần tránh |
|---|---|---|
| [Tủ áo](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_WARDROBE.png) | Gỗ nâu đỏ sâu màu, nẹp bắt sáng, áo treo nghiêng cùng hướng. Hai ngăn xếp cách nhau 36 px theo chiều đứng. | Dán áo gấp vào nền tủ, kéo giãn áo hoặc để viền cắt qua thành ngăn. |
| [Bàn học](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_DESK.png) | Gỗ sáng hơn tủ, hai tầng kệ mở có vách chia, sách phía trên, cây và ảnh phía dưới. Chừa mặt làm việc cho đồ kéo được. | Thêm cánh, thêm tầng thứ ba hoặc vẽ bàn phím cố định vào mặt bàn. |
| [Ghế](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_CHAIR.png) | Đệm xanh xám, lưng bo, chân và bánh có điểm sáng. Giữ khoảng hở dưới đệm để thấy trụ. | Gộp ghế vào ảnh bàn hoặc để bóng bánh xe nằm lại trên thảm. |
| [Giường](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_BED.png) và [tủ đầu giường](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_NIGHT.png) | Gối kem phồng, nếp góc không đều, ga chàm là mảng lớn. Hai gối chàm và chăn gấp là đồ rời. | Gối thành hộp vuông, chăn xuất hiện hai lần hoặc chân bàn nằm trên nóc tủ nhỏ. |
| [Cửa sổ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/PR_WINDOW.png) và [thảm](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FLOOR_CARPET.png) | Cảnh xa ít tương phản hơn đồ trong phòng. Dùng họa tiết thảm nhỏ, đều và ít chênh sáng. | Vân nền mạnh hơn nét đồ nhỏ hoặc chi tiết trang trí trông như vật có thể nhấc. |

**Mẫu giao việc cho họa sĩ.** Ghi rõ tên phòng, mục đích món đồ, mã tham chiếu cùng tỷ lệ, hướng nhìn, khung PNG, pivot, vùng đáy, mặt đỡ và các trạng thái. Ví dụ với áo lam, giao một PNG 46×36 px, pivot dưới trái (22,6), góc nhìn cùng kệ, cổ áo và hai lớp vải đọc được ở 1×. Giữ lề trong suốt như bản mẫu. Dùng lại đúng PNG này khi ở sàn, ở tay người chơi và trên kệ. Lưu ảnh mô tả vị trí riêng với sprite.

<a id="mau-sac"></a>
## 3. Bảng màu sản xuất

Các mã dưới đây lấy trực tiếp từ [sprite nội thất](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room) và [lá cửa](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Door). Dùng lại dải màu cho cùng một chất liệu ở phòng khác. Khi thấy cả phòng bị bạc, kiểm tra lại mặt tối và khe tiếp xúc trước khi tăng độ bão hòa.

| Vật liệu | Mảng tối và trung gian | Mảng sáng hoặc điểm nhấn |
|---|---|---|
| Hai mặt tường | `#AC957F` · `#DAC4A7` | `#FFE5BA` trên nẹp |
| Gỗ sồi bàn | `#693328` · `#99502F` · `#C57840` | `#E49A56` trên mặt bàn |
| Tủ áo gỗ nâu đỏ | `#331F23` · `#522927` · `#693328` | `#B9693E` · `#C27846` |
| Lá cửa trượt | `#603024` · `#C0763E` | `#E3B884` · `#FFDD95` |
| Sàn gỗ và thảm | `#92502C` · `#BD713C` cho gỗ | `#49424A` · `#50494D` · `#584F50` cho thảm |
| Đệm ghế và ga giường | `#25212B` · `#303E52` · `#3A5077` | `#4B6391` · `#62879F` |
| Gối và cửa sổ | `#E9C08B` · `#F0D3A3` · `#FFE9C2` cho vải kem | `#8BC5CF` · `#A3D6DF` cho kính |

Giữ màu nhấn nhỏ theo GDD cho đồ cá nhân, ví dụ đất nung `#B05244`, vàng mù tạt `#CC9C4A`, rêu `#6C7C60`. Nền xem phòng là `#292731`. Dùng vật liệu Sprite Unlit khi so với ảnh duyệt để ánh sáng trong scene không nhuộm màu lại.

<a id="bo-cuc"></a>
## 4. Áp dụng cho cả nhà

Mặt bằng theo [GDD, mục 7](01_GDD_BeOCD_Isometric.md). Số ô dưới đây là ô lớn. Phòng ngủ đã có mẫu trong Unity. Bốn khu vực còn lại là định hướng sản xuất. Điểm chung là gỗ ấm, cạnh sáng mỏng, bóng nâu mận, điểm nhấn lạnh và hai vách sau gọn.

| Khu vực | Bố cục và nhịp đồ | Màu riêng, hình tham khảo |
|---|---|---|
| Phòng ngủ 6×6 | Liền trục tủ áo → bàn → cửa sổ. Kệ sách chia hai khoang theo chiều ngang. Giường quay chân về lối vào. Giỏ nằm ngoài đường trượt. | Thảm xám ấm, chăn chàm, ánh đồng của đèn. [Góc ngủ](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8xMDgyNzUzNC5wbmc=/original/Sn5s1g.png) |
| Phòng khách 7×5 | Kệ sách cao tựa vách, tủ TV thấp, sofa và bàn trà tạo cụm. Chừa góc thảm cho bàn tay người chơi tiếp cận đồ rơi. | Denim `#527294`, gạch `#A86246`, gỗ nâu của tủ mẫu. [Bố cục sofa](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8xMDgyNzUyOC5wbmc=/original/J5L4t7.png) |
| Bếp 6×5 | Tủ lạnh ở đầu dãy, nối mặt bếp theo vách. Chia nhịp bằng bồn rửa và bếp nấu. Bát đĩa theo cụm, để trống vùng đặt đồ nóng. | Ngà `#EAECEE`, đá `#3E4044`, viền gỗ mật ong. [Tủ bếp](https://img.itch.zone/aW1nLzI1MDQ0MDExLnBuZw==/original/oiRRQG.png) · [Lớp tủ lạnh](https://img.itch.zone/aW1nLzI0MTE5Nzc3LnBuZw==/original/VwUv4t.png) |
| [Phòng tắm 4×5](#phong-tam) | Bồn tắm ở tiền cảnh, máy giặt và kệ bên trái, lavabo dưới gương và tủ giấy bên phải. Chừa khoảng sàn giữa phòng để đặt đồ. | Tường bạc hà `#ADD3CC` và `#98C2BB`, gạch kem `#F1EDDD` và `#DEDFD2`, gỗ sồi ấm. [Ảnh Unity](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/01_Room.png) |
| Hành lang 8×2 | Nối bốn phòng bằng một cốt sàn. Đường gỗ chạy liên tục, tập trung chi tiết ở ngưỡng cửa, chừa trục đi giữa. | Lấy ván sàn và màu cạnh đế từ `FLOOR_HALL` và `FLOOR_EDGES` của mẫu. |

Khi dựng cả nhà, đặt hai tường cao ở biên sau. Vách trước và vách giáp hành lang là phần cắt thấp, có thể ẩn khi nhìn riêng một phòng. Kiểm tra một lần ở góc toàn nhà để đồ cao không che vùng thao tác phòng kế tiếp. Dùng chung một điểm gốc khi ghép sàn các phòng. Phần sàn gỗ nhô ra trước trong mẫu là đoạn nối hành lang.

### Từ mặt bằng đến các lớp hình

Phác ba vùng trước khi thêm chi tiết. Đặt cụm cao dọc hai tường sau, cụm thấp ở vùng giữa, rồi dành lối trước cho đồ rời và thao tác kéo. So [phòng vừa khui](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/01_Floor.png) với [phòng đã dọn](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png). Cả hai phải nhìn ra lối đi, mép bàn và cách mở tủ. Không dùng bước thu nhỏ riêng từng món để giải quyết thiếu chỗ.

**Ví dụ phòng ngủ.** Đặt tủ ở bên trái bàn, bàn nhận ánh sáng từ cửa sổ, đầu giường tựa vách phải. Giường và tủ nhỏ đã cùng dịch (+24,+12) px theo đường tường để tách khỏi chân bàn. Khi dịch cả cụm, kiểm tra lại giới hạn mặt đỡ, khối cản dưới sàn, tọa độ đồ mẫu, đường đi của ghế và phần tường còn treo được tranh.

<details>
<summary>Tra 12 lớp phòng ngủ ở 1×, từ dưới lên theo thứ tự lưu trong scene</summary>

| Lớp | Khung PNG | Pivot trên ảnh phòng | Thứ tự ban đầu |
|---|---:|---:|---:|
| [`FLOOR_EDGES`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FLOOR_EDGES.png) | 768×272 | (256,690) | -2000 |
| [`FLOOR_CARPET`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FLOOR_CARPET.png) | 766×384 | (257,610) | -1999 |
| [`FLOOR_HALL`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FLOOR_HALL.png) | 382×192 | (257,674) | -1998 |
| [`WALL_X`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/WALL_X.png) | 768×387 | (256,417) | -1997 |
| [`PR_WINDOW`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/PR_WINDOW.png) | 152×157 | (638,227) | -1996 |
| [`FF_NIGHT`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_NIGHT.png) | 116×126 | (705,350) | -1995 |
| [`PC_under_desk`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/PC_under_desk.png) | 34×62 | (556,323) | -1994 |
| [`FF_DESK`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_DESK.png) | 258×315 | (453,361) | -1993 |
| [`FF_CHAIR`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_CHAIR.png) | 89×119 | (589,389) | -1992 |
| [`FF_WARDROBE`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_WARDROBE.png) | 226×310 | (254,451) | -1991 |
| [`FF_BED`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_BED.png) | 323×264 | (637,481) | -1990 |
| [`ShelfLip`](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/ShelfLip.png) | 86×43 | (381,335) | -1989 |

Cả 12 PNG này có pivot cục bộ (0,0) ở góc dưới trái. Khi Play, ghế tham gia kéo thả và giường chuyển lên lớp 1400 để che phần bánh xe khuất sau thành giường. Ba lá cửa, đồ rời và các phần tạo bằng mã có lớp riêng.

</details>

**Khi chuyển sang phòng khác**, chọn vật mốc có cùng công năng, ví dụ mặt bàn bếp và mặt bàn học. Dựng một món cao, một món thấp và một món nhỏ trước. Ráp chúng với một vật đã duyệt từ phòng ngủ để kiểm tra cùng tỷ lệ và nguồn sáng. Sau đó mới nhân rộng bộ đồ. Thử trạng thái mở hết cửa, ngăn kéo và đường thao tác trước khi trang trí các khoảng còn trống.

<a id="luoi"></a>
## 5. Lưới, pivot và bề mặt

| Thông số phòng | Giá trị tại 1× |
|---|---|
| Khung chuẩn và gốc chiếu | 1280×720, gốc `(640,610)` tính từ trên trái |
| Ô lớn | 128×64 px, hai véc-tơ từ tâm `(+64,−32)` và `(−64,−32)` |
| Ô con | 64×32 px, hai véc-tơ `(+32,−16)` và `(−32,−16)` |
| Ô căn đáy đồ khi kéo | 8×4 px, hai bước `(4,2)` và `(−4,2)` theo trục sàn, bằng 1/16 ô lớn |
| Một bậc cao | 16 px lên trên |
| Nhập Unity | Sprite Single, Full Rect, 128 PPU, Point, Clamp, sRGB, không mipmap, không nén, NPOT None |
| Camera | Orthographic, size 2.8125, tâm thế giới `(0,250/128)`, giữ tỷ lệ 16:9 |

Trong công thức dựng phòng, `x` và `z` đếm ô con dọc hai trục sàn, `h` đếm bậc cao. Sang phần tính đáy, `x` và `y` là tọa độ pixel trên ảnh, còn `zMin` và `zMax` là cao độ theo pixel.

```text
px = 640 + 32 × (x − z)
py = 610 − 16 × (x + z) − 16 × h
worldX = (px − 640) / 128
worldY = (610 − py) / 128
```

**Hai gốc tọa độ.** `positionPx` của đồ cố định, `startPx` và `example.pivotPx` của đồ kéo được là vị trí pivot trên khung tính từ **trên trái**. `pivotPx` của sprite đo từ **dưới trái** PNG, tính cả lề trong suốt. Trong Unity dùng `(pivotX / width, pivotY / height)`. Góc trái trên của PNG khi đặt lên ảnh là `(px − pivotX, py − height + pivotY)`. Không tự cắt lề rồi đặt pivot mặc định.

Các tọa độ dưới đây dùng để kiểm tra một bố cục đã xếp. Người chơi có thể chọn vị trí khác trên mặt đủ chỗ.

| Món | PNG | Pivot dưới trái | Điểm xuất phát | Ví dụ đặt |
|---|---:|---:|---:|---:|
| Laptop `IT_02` | 88×74 | (44,6) | (455,593) | (571,215) trên bàn |
| Áo xanh lam `IT_13_BLUE` | 46×36 | (22,6) | (368,553) | (444,299) sát phải ngăn trên |
| Áo rêu `IT_13_SAGE` | 46×36 | (22,6) | (468,455) | (420,311) ở giữa ngăn trên |
| Quần jeans `IT_13_JEANS` | 46×36 | (22,6) | (492,530) | (424,344) ở giữa ngăn dưới |
| Chăn gấp `BR_01` | 92×46 | (46,6) | (529,622) | (709,388) ở chân giường |

<a id="hinh-hoc"></a>
### 5.1. Đo đáy, chiều cao và điểm bắt lưới

Phòng hiển thị bằng sprite 2D. [WarmOakGrid.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakGrid.cs) tính các hộp trong không gian ba trục để quyết định có thể đặt đồ hay không. Chuột xác định chỗ muốn đặt. Mặt đỡ quyết định cao độ. Không có mô phỏng trọng lực, tự đổ, tự trượt hay tự chồng đồ.

| Đại lượng | Cách đo và công dụng |
|---|---|
| `sizePx`, `pivotPx` | Đo trên PNG gốc. Giữ nguyên khung và pivot qua mọi lần nhấc, kể cả khi có lề trong suốt. |
| `bounds` | Hộp phần có hình trên PNG, ghi theo trái, trên, rộng, cao. Dùng để đối chiếu bản vẽ. Khi chạy, `Prepare()` đọc alpha thật để tạo vùng bắt chuột và biên hình. |
| `anchorPx` | Véc-tơ từ pivot đến điểm nên khớp lưới, theo chiều phải và xuống trên ảnh. Thường chọn gần giữa đáy. Có thể lệch tâm PNG, ví dụ chân đèn nằm về một bên. |
| `support` | Bốn biên của phần đáy trên hai trục xiên, tương đối với pivot. Đo vùng chịu lực. Bỏ bóng, không gian trong suốt và phần thân nhô cao khi xác định đáy. |
| `heightPx` | Chiều cao quy ước từ mặt tựa đến đỉnh vật, đo theo trục thẳng đứng ở 1×. Chiều cao PNG còn chứa chiều sâu nhìn thấy và lề. |
| `limits`, `elevation` | Biên hữu dụng của mặt đỡ trong hình chiếu và độ cao mặt đó so với sàn. Mặt gỗ có nẹp phải trừ bề dày nẹp khi đo. |

**Cách đo trên một bản vẽ mới**

1. Ráp vật vào ảnh 1× ở pivot dự kiến. Đánh dấu các góc đáy. Với chân rời, bao vùng giữa các điểm tì. Với áo, dùng hình thoi của lớp vải dưới cùng. Với đèn, đo đế tròn, giữ chiều cao đến chụp đèn.
2. Đổi từng điểm chạm `(dx,dy)` tương đối với pivot sang `(du,dv) = (dy+dx/2, dy−dx/2)`. Lấy min và max mỗi trục để điền `support`. Chấp nhận nửa pixel trên trục xiên khi x lẻ. Giữ vị trí sprite trên pixel nguyên.
3. Đo mặt đỡ bằng cùng công thức trên tọa độ tuyệt đối của ảnh phòng. Dùng phần lòng thật, tránh tính cả đường viền, tay nắm hoặc tấm chắn vào mặt phẳng có thể đặt.
4. Đo chiều cao tại một cạnh đứng hoặc so với khối mẫu cùng cỡ. Dùng giá trị này cho `heightPx`. Đo mặt đỡ từ sàn để lấy `elevation`. Bậc dựng phòng 16 px là đơn vị thiết kế. Mặt đỡ có thể được căn tinh, như mặt bàn cao 82 px.
5. Thử giữa mặt, bốn mép, góc sát vách và một bước ra ngoài. Nếu sai, xác định lỗi ở đáy, biên mặt, chiều cao hay lớp vẽ trước khi sửa.

**Cách bắt lưới trong lúc kéo.** Giữ cùng sprite, pivot và `localScale = (1,1,1)` suốt thao tác. Gọi P là vị trí pivot mong muốn sau khi cộng độ lệch từ điểm bấm, A là `anchorPx`, O là (640,610). Hàm `Snap` làm tròn cả hai trục bằng `Mathf.RoundToInt`. Một bước xiên là 4 đơn vị theo u hoặc v.

```text
(dx,dy) = P + A − O
U = 4 × round((dy + dx/2) / 4)
V = 4 × round((dy − dx/2) / 4)
P_đặt = O + (U − V, (U + V)/2) − A
```

**Ví dụ tính trọn một lần đặt laptop.** Với `IT_02`, vị trí mong muốn (572,215), A = (1,−11). Điểm lấy lưới tương đối gốc là (−67,−406). Làm tròn cho U = −440 và V = −372. Pivot cuối là **(571,215)**. Đổi pivot này sang trục xiên tuyệt đối được `u = 500.5`, `v = −70.5`. Cộng `support = [-30,9,-32,9]` thu được các biên sau.

| Kiểm tra | U | V | Cao độ |
|---|---|---|---|
| Lòng bàn trong hình chiếu | 465 đến 525 | −179 đến 6 | 82 |
| Đáy laptop trong hình chiếu | 470,5 đến 509,5 | −102,5 đến −61,5 | 82 |
| Khối laptop quy về sàn | 552,5 đến 591,5 | −20,5 đến 20,5 | 82 đến 129 |

Đáy nằm trong lòng bàn. Đỉnh khối cao 82 + 47 = 129. Nếu khối khác chỉ chạm một mặt thì có thể đặt. Nếu cả ba khoảng cùng giao nhau với độ dài dương thì từ chối. Lần thử thực tế còn xét phần bị che bởi vách cố định và các món đang có trong phòng.

**Ba áo trên một kệ.** Từ phải sang trái, pivot của áo lam, rêu và san hô lần lượt ở (444,299), (420,311), (396,323). Cả ba có u = 521 và đáy u từ 505 đến 523. Các khoảng v là [55,78], [79,102], [103,126]. Hai đáy kề nhau cách 1 px theo trục v. Ba quần jeans bên dưới dùng (448,332), (424,344), (400,356). Đo theo đáy riêng của từng mẫu khi đổi kệ.

<a id="mat-do"></a>
### 5.2. Mặt đỡ và khối cản của phòng mẫu

Bảng dưới là số liệu riêng của phòng ngủ trong `surfaces`. Mỗi hàng cho biết **mặt có thể đặt**. Biên được ghi theo thứ tự u nhỏ, u lớn, v nhỏ, v lớn. Một mặt có thể chứa nhiều món và mỗi món có thể chọn nhiều vị trí.

| Mặt | Tên trong dữ liệu | Biên chiếu (px) | Cao độ (px) |
|---|---|---:|---:|
| Sàn | `Floor` | Sàn chính và lối vào | 0 |
| Mặt bàn | `Desk` | `[465, 525, -179, 6]` | 82 |
| Khay bàn phím | `Tray` | `[529, 578, -95, -29]` | 58 |
| Móc tai nghe | `Hook` | `[545, 576, -136, -98]` | 44 |
| Tủ đầu giường | `Nightstand` | `[613, 659, -151, -99]` | 67 |
| Kệ tủ áo trên | `UpperShelf` | `[498, 523, 50, 146]` | 82 |
| Kệ tủ áo dưới | `LowerShelf` | `[534, 559, 86, 182]` | 46 |
| Giường | `Bed` | `[689, 807, -77, 46]` | 50 |
| Nóc kệ sách | `Hutch` | `[372, 394.5, -275, -94]` | 166 |
| Nóc tủ áo | `WardrobeTopBoard` | `[347, 387, -56, 85]` | 220 |
| Tường | `Wall` | `[600, 920, -288, -98]` | Theo vị trí treo |
| Ngăn kéo tủ áo trên | `WardrobeTop` | `[574, 622, 106, 190]` | 34 |
| Ngăn kéo tủ áo dưới | `WardrobeBottom` | `[592, 640, 124, 208]` | 16 |
| Ngăn bàn 1 | `Desk1` | `[535, 573, -22.5, 10]` | 77 |
| Ngăn bàn 2 | `Desk2` | `[553, 591, -4.5, 28]` | 59 |
| Ngăn bàn 3 | `Desk3` | `[571, 609, 13.5, 46]` | 41 |
| Ngăn bàn 4 | `Desk4` | `[589, 627, 31.5, 64]` | 23 |

**Mặt có điều kiện riêng**

- **Sàn.** Thảm chiếm u từ 546 đến 930, v từ −94 đến 290. Lối vào nối tiếp tới v = 418 trong dải u từ 674 đến 930. Vật bắc qua đường ghép được chấp nhận khi toàn bộ đáy còn trong sàn. Kiểm tra tiếp các khối cản cố định, vật rời và đường chạy đang sử dụng.
- **Bàn và tủ nhỏ.** Phần đáy chiếu theo x chạy từ `uMin−vMax` đến `uMax−vMin`. Bàn cho phép từ 478 đến 706, mép hình trái từ 477. Tủ đầu giường cho phép đáy từ 711 đến 816. Các giới hạn bổ sung này chừa khoảng cho vách bên.
- **Kệ áo.** Cửa phải mở hết. Ngoài đáy, kiểm tra từng pixel có hình nằm trong x từ 380 đến 468 và u từ `uMax−35` đến `uMax` của ngăn. Điều này giữ mép vải trong thành tủ và dưới ván phía trên. Cách xếp áo trên, quần dưới là bố cục mẫu. Người chơi vẫn có thể đổi ngăn.
- **Kệ bàn và móc.** `Hutch` chỉ phần nóc kệ sách. Sách, chậu cây và khung nhỏ ở hai tầng trong đã nằm trong sprite bàn. Mép hình trên của đồ trên nóc phải từ y = 31 trở xuống. Móc tai nghe cho pivot cách (669,236) tối đa 3 px trên mỗi trục.
- **Tường.** Khung treo có bề rộng theo tường, độ dày 3 đơn vị và đáy cao `−94−vMax`. Giới hạn hình là x từ 790 đến 1020, v từ −285 đến −191 ở phía đầu giường và tới −100 nếu x từ 954 trở đi. Với pivot x từ 994 đến 1030, `GuidePicture` có thể căn sang cột hợp lệ gần nhất, tối đa 4 bước theo tường. Sau khi căn vẫn phải kiểm tra trùng tranh.
- **Khay và ngăn.** Chỉ nhận đồ khi đã mở hết. `GuideTray` căn đáy vào các ô còn đủ bề rộng khi tâm đã vào vùng khay. Vật trong ngăn kéo còn phải lọt mép trước và cạnh gần. Vật cao quá khe khay được loại khỏi `allowed` khi thiết kế dữ liệu.

<details>
<summary>Bảy khối nội thất cố định và cách kiểm tra gầm bàn</summary>

`solids` mô tả **phần không gian đã có vật chiếm**. Tất cả các khoảng bên dưới đã quy về sàn. Cột cuối là đáy và đỉnh thật của khối.

| Khối | U | V | Cao |
|---|---:|---:|---:|
| `Wardrobe` | 540 đến 607 | 132 đến 291 | 0 đến 220 |
| `DeskCabinet` | 542 đến 610 | 51 đến 95 | 0 đến 82 |
| `DeskRight` | 542 đến 609 | -95 đến -86 | 0 đến 82 |
| `Desktop` | 542 đến 610 | -94 đến 91 | 76 đến 82 |
| `Tower` | 552 đến 601 | 25 đến 51 | 0 đến 57 |
| `Bed` | 738 đến 858 | -94 đến 100 | 0 đến 50 |
| `Nightstand` | 678 đến 732 | -94 đến -35 | 0 đến 67 |

Khi xét vật trên sàn, mặt bàn chỉ cản từ cao độ 76 đến 82. Hai chân và thùng máy có khối riêng. Vật thấp có thể lọt phần rỗng nếu con trỏ xác định được sàn và đáy tránh các khối khác. Một hộp lớn bao cả bàn sẽ chặn sai khoảng này. Ghế được tính như vật di chuyển, vì thế không ghi thêm khối ghế cố định vào `solids`.

</details>

<a id="tuong-tac"></a>
### 5.3. Từ lúc nhấc đến lúc thả

| Bước | Hành vi của bản demo |
|---|---|
| Chọn vật | Xét những sprite đang bật và có thể tiếp cận. Thử đúng pixel chuột trước, sau đó mở rộng tối đa 2 px. Ngưỡng alpha 64/255. Khi nhiều món cùng trúng, chọn lớp trước. Giữ Shift khi bấm để ưu tiên lớp sau. |
| Nhấc | Giữ vị trí và mặt cũ trong dữ liệu. Ghi khoảng lệch giữa con trỏ và pivot. Tắt bóng, đưa vật lên trước và vẽ hình thoi theo `support`. |
| Dịch chuyển | Đổi chuột về tọa độ ảnh qua camera, cộng độ lệch đã lưu, bắt lưới, căn tranh hoặc khay nếu phù hợp. Cả hình và viền đáy theo cùng vị trí dự kiến. |
| Tìm mặt | `Resolve` xét tâm đáy theo thứ tự ngược của danh sách mặt đã dựng. Ngăn mở hết được ưu tiên. Bỏ qua khay chưa mở, ngăn đang trượt và phần tường ngoài vùng. Nếu không trúng mặt nào thì xét sàn. |
| Kiểm tra | Lần lượt kiểm tra cửa, danh sách `allowed`, hình học mặt đỡ, đường chạy cơ cấu đang dùng và thể tích các món khác. Bỏ qua chính món đang cầm. Khi mặt đã chọn bị từ chối, game báo lý do và chờ người chơi dịch chuột. |
| Thả | Chỉ `Ready` cập nhật `location` và `zone`. Các trường hợp còn lại trả về lần đặt thành công gần nhất. Esc, thả ngoài khung camera hoặc mất tiêu điểm cũng hủy kéo. Khôi phục màu, lớp và bóng theo mặt đã lưu. |

**Ba câu hỏi độc lập khi kiểm tra một món**

1. **Chuột có bấm trúng không?** Xét alpha, trạng thái cửa và lớp hiển thị. Một vùng PNG trong suốt không bắt chuột.
2. **Món có đứng vừa không?** Xét đáy, chiều cao, mặt được phép và các khối đang chiếm chỗ. Đáy được chạm mép. Hai vật có thể che nhau trên ảnh khi khối của chúng tách rời.
3. **Cần vẽ món nào ở trước?** Tính thứ tự từ vị trí đáy, mặt đỡ và các lớp che. Thứ tự nhặt đồ không quyết định lớp của vật sau khi thả.

**Ca đối chiếu.** Màn hình CRT ở (456,558) chiếm u từ 764 đến 791. Laptop ở (491,579) chiếm u từ 794,5 đến 833,5. Hai khoảng u cách nhau 3,5 đơn vị, nên cả hai cùng nằm trên sàn dù laptop che một phần màn hình. Dịch laptop vào sâu hơn tới khi hai đáy giao nhau thì vị trí bị từ chối. [Xem ảnh che khuất](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/18_Occlusion.png).

<details>
<summary>Tra thứ tự vẽ, bóng và lớp che trong Unity</summary>

Gọi D là `round(tâmU + tâmV)` của đáy trong hình chiếu. Các phép chia thứ tự bên dưới là chia nguyên. Giá trị lớn hơn được vẽ phía trước trong cùng Sorting Layer.

| Thành phần | Sorting Order khi chạy |
|---|---|
| Tranh, móc, mặt khay, đồ trên khay | 20, 50, 55, `65 + D/20` |
| Đồ trên bàn, nóc tủ và mặt thông thường | `100 + D/10` |
| Đồ trên kệ áo và ba lá trượt | `180 + D/20`, rồi 225, 226, 227 |
| Lòng ngăn, đồ ở trong, mặt trước | 360, `380 + D/16`, 450 |
| Đồ sàn và ghế | `500 + D` khi đáy ở sau giường (u lớn nhất ≤ 738 và v nhỏ nhất < 100), còn lại `1000 + D` |
| Giường, đồ trên giường | 1400, `1410 + D/10` |
| Viền hướng dẫn, vật đang cầm | 2999, 3000 |

Với đồ rời thông thường, bóng dùng bản sao sprite lệch (+1,+2) px trên ảnh, màu tối với alpha 0,29 và thứ tự thấp hơn vật một lớp. Không thêm bóng này cho ghế, đồ trong ngăn hay vật trên khay đã thu. Khi cửa hoặc ngăn che đồ, kiểm tra cả khả năng bấm xuyên qua phần đã che. Việc cắt hình vật nằm trong ngăn đang chạy và khay đang thu do [WarmOakDetails.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDetails.cs) thực hiện.

</details>

<a id="co-cau"></a>
### 5.4. Cửa, ngăn kéo, khay và ghế

**Cửa trượt.** Tách ba lá 48×206 px có pivot (0,206). Gốc ray ở (331,233). Một bước `s` dịch (+2,−1) px trên ảnh. Lá sau giữ nguyên, lá giữa đi `max(0,s−23)` bước, lá trước đi `s` bước. Mở ở 0, nửa ở 23, kín ở 46. Kiểm tra khe ráp, tay nắm và miệng giỏ. Lớp áo dưới lá cửa và giỏ ở trước cửa. Chỉ cho lấy hoặc đặt áo vào ngăn khi cửa đã mở hết. [Tham khảo chuyển động ngăn tủ](https://img.itch.zone/aW1hZ2UvMTg0NDkxNC8yNDExOTY5MS5naWY=/original/50Npt8.gif).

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

![Cùng tủ áo lúc mới mở, sau khi xếp và khi kéo từng ngăn](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/Wardrobe_Compare.png)

- [Nguồn pixel](../FG_BeOCD/ArtPreviews/WarmOak36/Source/Wardrobe.cjs) dựng 23 PNG bằng Node và pngjs. Tách vùng áo nghiêng từ FF_WARDROBE. Mỗi màu có một dải 288×68 px, gồm tám khung theo phần vải lộ ra tại từng móc và một khung nhấc áo. Mỗi khung 32×68 px dùng pivot (16,62). Móc đầu ở (390,235), bước (+10,−5). Lớp RailOak chỉ che phần cần thay trong chế độ chơi. Áo xếp theo thứ tự gốc phải khớp từng pixel với hình tủ ban đầu. Thứ tự hiển thị bằng 210 trừ số thứ tự móc, dưới ba lá cửa.
- [WarmOakRail](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakRail.cs) dùng RoomDrag. Thứ tự trộn ban đầu theo mã màu là 5, 1, 7, 3, 0, 6, 2, 4. Xem trước chỉ dịch hình. Chỉ ghi thứ tự sau khi thả hợp lệ.
- GuideWardrobe trong [WarmOakGrid](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakGrid.cs) căn điểm tiếp xúc vào cột cách 24 đơn vị v trên kệ, 28 trong ngăn. Hai hàng trong ngăn cách 24 đơn vị u. Tủ vẫn xét biên, pixel, thể tích và độ mở sau khi căn. Đồ trên sàn và các mặt khác dùng lưới tự do như trước.
- Đáy ngăn nằm dưới miệng 8 px. Cạnh gỗ trước và hông che chân món đồ. Bóng tiếp xúc được tính từ pixel đặc thấp nhất của mỗi cột, di chuyển cùng đáy ngăn, biến mất khi nhấc đồ và không tham gia tính va chạm. Thân ngăn vẫn kiểm tra hành trình theo độ cao khung.

**Ngăn kéo.** Chỉ một trong sáu ngăn mở tại mỗi thời điểm. Hai ngăn tủ áo cần cửa mở hết. Bấm mặt trước để đóng. Khi kéo một món vào vùng tay nắm của ngăn tương thích, giữ 0,28 giây để yêu cầu mở. Kiểm tra vật cản trước khi cho ngăn đi ra. Khi đóng cửa tủ áo, ngăn của tủ thu vào trước. Trạng thái đóng vẫn giữ món và tọa độ đã chọn.

| Chỉ số | Mã | Gốc góc ngăn | Rộng × cao mặt trước | Độ dịch ảnh khi mở hết |
|---:|---|---:|---:|---:|
| 0 | [`WardrobeTop`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/05_WardrobeTop.png) | (380,374) | 88×18 | (+52,+26) |
| 1 | [`WardrobeBottom`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/06_WardrobeBottom.png) | (380,392) | 88×18 | (+52,+26) |
| 2 | [`Desk1`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/07_Desk1.png) | (522,272) | 34×18 | (+42,+21) |
| 3 | [`Desk2`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/08_Desk2.png) | (522,290) | 34×18 | (+42,+21) |
| 4 | [`Desk3`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/09_Desk3.png) | (522,308) | 34×18 | (+42,+21) |
| 5 | [`Desk4`](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/10_Desk4.png) | (522,326) | 34×18 | (+42,+21) |

**Khay bàn phím hở.** Kéo tay nắm màu đồng xuống phải để mở, đẩy lên trái để thu. Có thể bấm mép khay hoặc nhấn K. Khi đưa món tương thích tới mép khay đã thu, khay có thể tự mở. Bàn phím và chuột dùng chung một sprite. Vị trí ví dụ lúc mở là (613,260). Khi đẩy vào, phần hiển thị đi tới (581,244), dữ liệu vẫn lưu (613,260). Kéo ra sẽ khôi phục đúng ô. Chỉ lấy hoặc đặt đồ lúc khay đã mở hết. [Khay mở](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/13_Rearranged.png) · [Khay thu](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/15_TrayIn.png).

**Ghế xoay.** Ghế có mã `FF_CHAIR`, pivot cục bộ (0,0), điểm bắt lưới (43,−27) và chiều cao quy ước 94 px. Ghế di chuyển trên sàn và dùng cùng thao tác hủy như đồ nhỏ. Với vật hoặc đường chạy có đáy cao từ 50 px, phép kiểm tra `InPath` thu vùng xét về phần tựa lưng rộng 12 đơn vị theo u và thu 5 đơn vị ở mỗi đầu v. Ở thấp hơn, kiểm tra vùng chân và mặt ghế. [Ảnh ghế đã dời](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/16_Chair.png).

**Khoảng trống khi mở.** Quy vùng lòng ngăn về sàn, mở rộng 2 đơn vị mỗi phía. Dải kiểm tra theo chiều cao chạy từ `elevation−14` đến `elevation+18`. Ví dụ đáy vùng chạy ngăn tủ dưới cao 10 px, gối chàm chỉ cao 8 px. Vì thế gối có thể nằm sát chân tủ và ngăn vẫn kéo ra được. Khay có vùng chạy u từ 586 đến `644−TraySlide`, v từ −38 đến 30, cao từ 54 đến 75. Đường chạy toàn phần được kiểm tra khi mở. Khi đặt đồ trên sàn, xét trạng thái hiện tại của cơ cấu.

**Chuyển động.** Bước cửa chạy ở 105 bước/giây. Khay và ngăn chạy lần lượt ở 180 và 260 px ngang/giây, lấy bước 2 px ngang để giữ độ dịch dọc nguyên. Các tốc độ này dùng thời gian thực của Unity. Chúng là thông số của phòng mẫu.

<a id="dong-goi"></a>
## 6. Cách tạo và đóng gói một bộ asset

1. **Chốt kích thước trước khi vẽ.** Với vật đã có, tra [AssetCatalog.json](../FG_BeOCD/Assets/_Game/Rooms/Bedroom128/Data/AssetCatalog.json) để giữ `spriteId`, khung PNG và pivot cũ. Với vật mới, xác định mặt đặt, kích thước đáy, chiều cao, vùng thao tác và phần nào bị che. Vẽ thử khối trên cả sàn và mặt đích.
2. **Làm mẫu theo cụm.** Warm Oak đi qua ba lượt. Lượt đầu khóa tủ áo, bàn, ghế, kệ và hai tường. Lượt hai lấy màu gỗ và sáng tối từ lượt đầu cho giường, tủ đầu giường, cửa sổ và sàn. Lượt ba vẽ theo nhóm đồ nhỏ rồi ráp cửa trượt. Mỗi lượt giữ lại ảnh đã duyệt của lượt trước để so cả phòng.
3. **Tạo bản nháp.** Bộ mẫu dùng ImageGen để phác các tấm sprite rời trên nền cyan, dựa vào hình dáng và kích thước asset cũ của dự án. [Các lệnh gốc theo từng lượt](../FG_BeOCD/ArtPreviews/WarmOak36/Prompts.md) lưu lại yêu cầu về góc nhìn, chất liệu, hướng sáng và cách phân ô. Khi chuyển sang phòng khác, thay danh sách vật và ảnh khối mẫu. Giữ tham chiếu màu từ phòng ngủ. Chừa lề quanh từng vật, tránh bóng dính từ vật này sang vật khác.
4. **Hoàn thiện ở độ phân giải gốc.** Dùng công cụ xử lý PNG để tách nền, làm sạch viền cyan, đưa màu về dải chung, căn hình trong khung đã khóa và sửa bậc thang 2:1. Dựng mặt sàn, đường ghép, nẹp, bóng và ray theo tọa độ nguyên. So cả vùng trong suốt để giữ pivot. Kiểm tra tay nắm, chân ghế, cạnh chăn và các chi tiết mảnh sau khi thu về 1×.
5. **Ráp theo lớp.** Tách nền, tường, đồ cố định, bóng, vật đặt, mép che và lá cửa thành sprite. Mỗi món nhỏ có mã instance riêng. Các món dùng chung hình có thể trỏ tới cùng một PNG. Giữ bộ ảnh duyệt ngoài `Assets` để tránh Unity nhập cả ảnh phòng thành texture chơi.
6. **Kiểm tra trong máy chơi.** So ảnh camera Unity với bản duyệt ở cùng độ phân giải. Kiểm tra hình học trước, sau đó lớp che và màu. 1280×720 sang 1920×1080 là 1,5× nên độ dày nét có thể xen kẽ 1 và 2 pixel màn hình. Đánh giá điểm chạm, khe và sai lệch pixel ở 1×. Có thể dùng 2560×1440 để xem 2× nguyên.

<a id="du-lieu"></a>
### 6.1. Nguồn dữ liệu và tệp cần sửa

| Tệp | Vai trò |
|---|---|
| [Layout.json](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json) | Lưới, ảnh nội thất, ba lá cửa, danh sách đồ, ngăn kéo, mặt đỡ và khối cản. Đường dẫn PNG tính từ thư mục `BedroomWarmOak`. |
| [Sprites](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites) và [WarmOakUnlit.mat](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakUnlit.mat) | Ảnh phòng, cửa, đồ nhỏ và vật liệu hiển thị. Khi thay nội dung cùng asset, giữ tệp `.meta` tương ứng để giữ tham chiếu. |
| [WarmOakScene.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakScene.cs) | Đọc JSON, cấu hình import, đối chiếu catalog, dựng camera, gắn dữ liệu và lưu scene. |
| [WarmOakGrid.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakGrid.cs) | Bắt lưới, tìm mặt, xét đáy, cao độ, khối cản, đường chạy và gợi ý căn tranh, khay. |
| [WarmOakDemo.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDemo.cs) | Điều khiển chuột và bàn phím, trạng thái kéo, đổi lớp vẽ, chuyển động và đặt lại phòng. |
| [WarmOakDetails.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/WarmOakDetails.cs) | Vẽ móc, viền đáy, lòng ngăn, mặt trước và khay theo từng pixel. |
| [Bedroom128DemoView.cs](../FG_BeOCD/Assets/_Game/Rooms/Bedroom128/Scripts/Bedroom128DemoView.cs) | Giữ khung nhìn 16:9 ở giữa Game View. Phần ngoài khung không nhận thả đồ. |
| [WarmOakPlayCheck.cs](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Editor/WarmOakPlayCheck.cs) | Chạy thao tác mô phỏng và chụp ảnh. Dữ liệu xếp mẫu dùng để so sánh kết quả qua nhiều lượt. |

**Mẫu một bản ghi thật trong `items`**

```json
{
  "instanceId": "IT_02",
  "spriteId": "IT_02",
  "source": "box-1",
  "sizePx": [88, 74],
  "pivotPx": [44, 6],
  "label": "Laptop",
  "bounds": [4, 4, 80, 66],
  "file": "Sprites/Items/IT_02.png",
  "startPx": [455, 593],
  "support": [-30, 9, -32, 9],
  "anchorPx": [1, -11],
  "allowed": ["Desk", "Bed", "Floor"],
  "example": {
    "surface": "Desk",
    "pivotPx": [571, 215]
  },
  "heightPx": 47
}
```

- `instanceId` phân biệt từng món trong scene. `spriteId` tra kích thước và pivot trong catalog gốc. Hai chiếc bốt hoặc hai gối có thể dùng chung PNG nhưng cần mã vật riêng.
- `source` ghi nguồn thiết kế. `startPx` cho biết nơi vật thực sự xuất hiện lúc Play. Ghế thuộc `room` nên dùng `positionPx`.
- `allowed` ghi các mã mặt tương thích, có cả sàn. `example.surface` và `example.pivotPx` là một tình huống kiểm tra. Mỗi lần người chơi đặt thành công, `zone` và `location` mới được lưu trong phiên Play.
- Sprite tương tác và ghế cần bật **Read/Write** để đọc pixel. Khi xuất lại, kiểm tra tệp PNG và lề trước khi sửa thông số để bù trừ.

**Thay món trong phòng hiện tại.** Giữ bản sao scene trước khi dựng lại. Nếu chỉ chỉnh nét, giữ khung và pivot cũ, rà lại `bounds`, chân đế và chiều cao. Nếu đổi kích thước có chủ đích, cập nhật cả dữ liệu tham chiếu và các ca kiểm tra liên quan. Nếu dời nội thất, sửa ảnh phòng, mặt đỡ, khối cản, đường chuyển động và các giới hạn riêng trong mã. Rà lại vị trí đầu và mẫu của tất cả món bị ảnh hưởng.

**Tạo phòng mới.** Dùng thư mục riêng cho scene, bản vẽ và manifest. Có thể dùng chung quy tắc mỹ thuật và công thức chiếu. Trình dựng hiện kiểm tra đúng 50 món rời, 8 áo treo, 3 lá cửa, 6 ngăn kéo và kích thước canvas của phòng này. Một số tên như `Room/FF_BED`, `FF_CHAIR`, thứ tự lớp, biên sàn, vùng kệ, móc và đường ray còn nằm trong C#. Khi thay đổi số lượng hoặc cấu trúc phòng, cần cập nhật trình dựng và bộ kiểm tra, hoặc tách các giới hạn này thành dữ liệu từng phòng trước khi tái sử dụng.

<a id="danh-muc"></a>
### 6.2. Sổ vật dụng phòng ngủ

| Nguồn theo Layout | Số món | Thành phần |
|---|---:|---|
| Thùng 1 | 9 | Laptop, bộ phím chuột, đèn bàn, ống bút, bảng vẽ, SSD, thẻ màu, sạc, chăn gấp |
| Thùng 2 | 8 | Áo xanh lam, quần jeans gấp, mũ và hộp, thắt lưng, khăn len, tạ tay, dây kháng lực, gạch yoga |
| Thùng 3 | 5 | Sổ kem, sổ nâu vàng, nhật ký, khung bằng, tranh lá |
| Có sẵn | 11 | Màn hình CRT, đồng hồ, áo rêu, túi vải, bốt thứ nhất, giỏ mây, gối chàm thứ nhất, heo bông, sổ xanh, thảm yoga, hộp phụ kiện |
| Chuyển về | 3 | Tai nghe, bốt thứ hai và gối chàm thứ hai |
| Tủ áo mở rộng | 14 | 1 áo san hô, 2 jeans, 2 thắt lưng, 3 đôi tất, 3 quần lót và 3 khăn gấp |

**50 món rời dùng 48 PNG** vì hai chiếc bốt dùng chung hình, hai gối chàm cũng vậy. Tám áo treo và ghế xoay có cơ chế riêng. Bổ sung 14 món trên sàn so với bản 36 món. Giữ nguyên ảnh jeans chàm IT_13_JEANS và hai áo lam, rêu. Jeans xanh nhạt và xanh đá đổi màu vải từ jeans chàm. Áo san hô dùng mẫu áo lam. Ba biến thể giữ đường bao, nếp gấp, khung 46×36 và pivot (22,6) của mẫu gốc.

<details>
<summary>Tra kích thước, pivot, đáy va chạm và chiều cao của 50 món cùng ghế</summary>

Bấm tên món để mở PNG gốc. Dòng ghế thuộc nhóm nội thất. Chiều cao là số dùng khi kiểm tra thể tích. Các kích thước tính bằng pixel tại 1×.

| Tên và tệp | Mã vật | PNG | Pivot | Điểm bắt lưới tương đối | Đáy theo u, v | Cao |
|---|---|---:|---:|---:|---|---:|
| [Laptop](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_02.png) | `IT_02` | 88×74 | (44,6) | (1,-11) | `[-30,9,-32,9]` | 47 |
| [Màn hình CRT](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_03.png) | `IT_03` | 62×64 | (30,6) | (0,-8) | `[-22,5,-22,6]` | 46 |
| [Bàn phím và chuột](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_04.png) | `IT_04` | 100×38 | (50,6) | (-1,-12) | `[-37,11,-40,17]` | 9 |
| [Tai nghe](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_05.png) | `IT_05` | 36×54 | (6,6) | (10,-12) | `[-15,1,-29,-4]` | 32 |
| [Đèn bàn](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_06.png) | `IT_06` | 60×68 | (30,6) | (8,-2) | `[-7,10,-14,1]` | 52 |
| [Ống đựng bút](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_15.png) | `IT_15` | 34×42 | (16,6) | (-1,-2) | `[-10,4,-9,5]` | 26 |
| [Bảng vẽ điện tử](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_02.png) | `BR_02` | 64×52 | (32,6) | (-1,-7) | `[-21,5,-24,10]` | 30 |
| [Ổ SSD](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_03.png) | `BR_03` | 34×24 | (16,6) | (0,-4) | `[-13,5,-11,3]` | 7 |
| [Thẻ màu](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_04.png) | `BR_04` | 38×34 | (18,6) | (0,-3) | `[-12,5,-12,5]` | 17 |
| [Sạc laptop](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_05.png) | `BR_05` | 42×30 | (20,6) | (3,-8) | `[-15,6,-21,6]` | 10 |
| [Đồng hồ báo thức](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_07.png) | `IT_07` | 46×44 | (18,6) | (4,-10) | `[-18,2,-25,1]` | 23 |
| [Áo gấp xanh lam](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_13_BLUE.png) | `IT_13_BLUE` | 46×36 | (22,6) | (4,-9) | `[-16,2,-22,1]` | 17 |
| [Quần jeans chàm](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_13_JEANS.png) | `IT_13_JEANS` | 46×36 | (22,6) | (0,-10) | `[-20,-1,-22,2]` | 11 |
| [Áo gấp xanh rêu](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_13_SAGE.png) | `IT_13_SAGE` | 46×36 | (22,6) | (4,-9) | `[-16,2,-22,1]` | 17 |
| [Mũ và hộp](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_17.png) | `IT_17` | 58×36 | (28,6) | (0,-6) | `[-20,7,-19,6]` | 16 |
| [Túi vải](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_11.png) | `IT_11` | 46×66 | (4,6) | (19,-13) | `[-9,2,-37,-8]` | 34 |
| [Bốt 1](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_12.png) | `BOOT_LOCAL` | 48×50 | (18,6) | (5,-8) | `[-15,4,-23,3]` | 24 |
| [Bốt 2](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_12.png) | `BOOT_RETURN` | 48×50 | (18,6) | (5,-8) | `[-15,4,-23,3]` | 24 |
| [Giỏ mây](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_18.png) | `IT_18` | 102×102 | (48,6) | (0,-22) | `[-47,3,-47,4]` | 44 |
| [Thắt lưng](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_07.png) | `BR_07` | 36×28 | (18,6) | (0,-4) | `[-13,4,-13,4]` | 10 |
| [Chăn gấp](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_01.png) | `BR_01` | 92×46 | (46,6) | (-1,-12) | `[-37,11,-34,11]` | 14 |
| [Khăn len](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_09.png) | `BR_09` | 42×34 | (20,6) | (1,-4) | `[-14,6,-13,3]` | 15 |
| [Gối chàm 1](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_01.png) | `PILLOW_LOCAL` | 64×50 | (20,6) | (12,-21) | `[-28,-3,-47,-7]` | 8 |
| [Gối chàm 2](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_01.png) | `PILLOW_RETURN` | 64×50 | (20,6) | (12,-21) | `[-28,-3,-47,-7]` | 8 |
| [Heo bông](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_08.png) | `IT_08` | 60×44 | (30,6) | (-1,-9) | `[-24,5,-24,8]` | 20 |
| [Sổ xanh](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_16_SLATE.png) | `IT_16_SLATE` | 54×36 | (26,6) | (0,-8) | `[-18,4,-20,5]` | 11 |
| [Sổ kem](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_16_CREAM.png) | `IT_16_CREAM` | 54×28 | (26,6) | (0,-6) | `[-16,6,-19,7]` | 7 |
| [Sổ nâu vàng](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_16_OCHRE.png) | `IT_16_OCHRE` | 54×36 | (26,6) | (0,-8) | `[-18,4.5,-20,5]` | 11 |
| [Nhật ký](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_06.png) | `BR_06` | 46×32 | (22,6) | (1,-8) | `[-14,3,-21,8]` | 10 |
| [Khung bằng](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_14.png) | `IT_14` | 72×80 | (62,6) | (-26,-14) | `[-56,2,-5,4]` | 42 |
| [Tranh lá](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_12.png) | `BR_12` | 72×80 | (62,6) | (-26,-14) | `[-56,2,-5,4]` | 42 |
| [Thảm yoga](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_09.png) | `IT_09` | 64×46 | (32,6) | (-1,-13) | `[-22,-5,-35,11]` | 17 |
| [Hộp phụ kiện](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_08.png) | `BR_08` | 58×50 | (24,6) | (5,-11) | `[-20,3,-30,4]` | 24 |
| [Tạ tay](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/IT_10.png) | `IT_10` | 52×38 | (26,6) | (-1,-9) | `[-23,3,-21,4]` | 14 |
| [Dây kháng lực](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_11.png) | `BR_11` | 44×28 | (22,6) | (-1,-3) | `[-12,5,-15,10]` | 9 |
| [Gạch yoga](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Items/BR_10.png) | `BR_10` | 44×30 | (22,6) | (-1,-7) | `[-17,2,-17,5]` | 12 |
| [Áo gấp san hô](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/FoldCoral.png) | `FoldCoral` | 46×36 | (22,6) | (4,-9) | `[-16,2,-22,1]` | 17 |
| [Quần jeans xanh nhạt](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/DenimBlue.png) | `DenimBlue` | 46×36 | (22,6) | (0,-10) | `[-20,-1,-22,2]` | 11 |
| [Quần jeans xanh đá](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/DenimSlate.png) | `DenimSlate` | 46×36 | (22,6) | (0,-10) | `[-20,-1,-22,2]` | 11 |
| [Thắt lưng da nâu](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/BeltCocoa.png) | `BeltCocoa` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Thắt lưng xanh đen](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/BeltNavy.png) | `BeltNavy` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Tất gấp kem](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Socks0.png) | `Socks0` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Tất gấp xanh lam](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Socks1.png) | `Socks1` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Tất gấp san hô](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Socks2.png) | `Socks2` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Quần lót chàm](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Briefs0.png) | `Briefs0` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Quần lót xanh ngọc](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Briefs1.png) | `Briefs1` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Quần lót xanh lam](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Briefs2.png) | `Briefs2` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Khăn gấp hồng](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Towel0.png) | `Towel0` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Khăn gấp kem](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Towel1.png) | `Towel1` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Khăn gấp xanh ngọc](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Wardrobe/Towel2.png) | `Towel2` | 36×28 | (18,6) | (0,-4) | `[-12,4,-12,4]` | 10 |
| [Ghế xoay](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room/FF_CHAIR.png) | `FF_CHAIR` | 89×119 | (0,0) | (43,-27) | `[-26,15,-69,-28]` | 94 |

</details>

<details>
<summary>Tra nhóm vật và các bề mặt được phép đặt ngoài sàn</summary>

Tất cả các dòng đều cho phép sàn. Cột bên phải liệt kê các mặt bổ sung khi đủ chỗ. Một nhóm dùng chung danh sách mặt vẫn có thể cần đáy và chiều cao riêng cho từng món.

| Món có cùng lựa chọn | Mặt bổ sung |
|---|---|
| Laptop | Giường, Mặt bàn |
| Màn hình CRT | Mặt bàn |
| Bàn phím và chuột | Giường, Mặt bàn, Khay bàn phím |
| Tai nghe | Giường, Mặt bàn, Móc tai nghe, Tủ đầu giường |
| Đèn bàn | Mặt bàn, Tủ đầu giường |
| Ống đựng bút, Đồng hồ báo thức | Mặt bàn, Nóc kệ sách, Tủ đầu giường, Nóc tủ áo |
| Bảng vẽ điện tử | Giường, Mặt bàn, Tủ đầu giường |
| Ổ SSD, Sạc laptop, Nhật ký | Giường, Mặt bàn, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4, Nóc kệ sách, Kệ tủ áo dưới, Tủ đầu giường, Khay bàn phím, Kệ tủ áo trên, Nóc tủ áo |
| Thẻ màu | Giường, Mặt bàn, Ngăn bàn 1, Ngăn bàn 2, Ngăn bàn 3, Ngăn bàn 4, Nóc kệ sách, Tủ đầu giường, Nóc tủ áo |
| 3 áo gấp, 3 quần jeans | Giường, Kệ tủ áo dưới, Kệ tủ áo trên, Nóc tủ áo |
| 3 thắt lưng, 3 đôi tất, 3 quần lót, 3 khăn gấp | Kệ trên, kệ dưới, cả hai ngăn tủ áo, giường, nóc tủ áo |
| Mũ và hộp, Khăn len | Giường, Ngăn kéo tủ áo dưới, Ngăn kéo tủ áo trên, Nóc tủ áo |
| Túi vải | Giường, Nóc tủ áo |
| Bốt 1, Bốt 2, Giỏ mây, Thảm yoga, Tạ tay, Gạch yoga, Ghế xoay | Chỉ dùng sàn |
| Chăn gấp, Gối chàm 1, Gối chàm 2 | Giường |
| Heo bông, Hộp phụ kiện | Giường, Mặt bàn, Tủ đầu giường, Nóc tủ áo |
| Sổ xanh, Sổ kem, Sổ nâu vàng | Giường, Mặt bàn, Nóc kệ sách, Kệ tủ áo dưới, Tủ đầu giường, Khay bàn phím, Kệ tủ áo trên, Nóc tủ áo |
| Khung bằng, Tranh lá | Tường |
| Dây kháng lực | Kệ tủ áo dưới, Kệ tủ áo trên, Ngăn kéo tủ áo dưới, Ngăn kéo tủ áo trên |

</details>

**Cận cảnh là bộ riêng.** 26 món trong tủ áo, ngăn tất và ngăn bàn (8 + 8 + 10) thuộc bộ 2D cận cảnh 360×240 px theo GDD, nằm ngoài phạm vi scene này. Giữ hướng áo nghiêng 3/4, cỡ áo gợi ý 136–144 px, tất 58–64 px cùng hướng xuống trái. Hình cận cảnh có thể mô tả thêm kết cấu, giữ cùng màu và chất liệu của món nhìn từ phòng. Khi thay đổi màu hoặc số lượng cần đồng bộ với hình thu nhỏ.

<a id="nghiem-thu"></a>
## 7. Mở scene và nghiệm thu

Trong FG_BeOCD chọn **Tools → BeOCD → Open Bedroom Warm Oak** hoặc mở [Bedroom_36_WarmOak_Demo.unity](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity). Nhấn Play, bấm trong tab Game. Có 50 món bắt đầu trên sàn và 8 áo treo lộn màu trong tủ. Khi nhấc, xem tên món và trạng thái ở cạnh dưới màn hình. Bắt chuột theo phần có hình với dung sai 2 px cho chi tiết mảnh. Có thể nhấc lại từng món, kể cả từng chiếc bốt hoặc gối. Kéo ghế bằng chuột trái. Khi hai món che nhau, giữ Shift lúc bấm để chọn món ở sau.

[Trên sàn](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/01_Floor.png) · [Đã đặt](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png) · [Đổi cách xếp](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/13_Rearranged.png) · [Trượt nửa chừng](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/03_Half.png) · [Đóng kín](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/04_Closed.png) · [Biên bản kiểm thử](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/PlayCheck.md)

- [ ] Chạy **Tools → BeOCD → Validate Bedroom Warm Oak**. Đối chiếu số món, PPU, kích thước và pivot của từng PNG với [Layout.json](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json) và catalog phòng cũ.
- [ ] Nhấc từng món. Điểm bấm không nhảy, hình không đổi kích thước, bóng không lưu lại ở đích cũ. Thả sai, bấm Esc và thử nhấc lại sau khi đặt.
- [ ] Đặt laptop cạnh bảng vẽ, bàn phím trên khay, áo lam bên phải áo rêu, quần ở ngăn dưới và chăn ở chân giường. Quan sát chân laptop, mép áo, tua chăn và bóng ở 1×.
- [ ] Kéo tay nắm theo ray, dừng giữa đường, đóng và mở hết. Bấm cánh hoặc phím T để tự trượt. Thử lấy và đặt áo xuyên cửa đóng. Mở lại và kiểm tra vị trí áo. Phím R trả 50 món, 8 áo treo và ghế về vị trí đầu, đóng ngăn, thu khay và mở cửa trượt.
- [ ] Bấm tay nắm để kéo ngăn ra, bấm mặt trước để đóng. Trong lúc kéo món phù hợp, giữ chuột trên tay nắm 0,28 giây để mở. Chờ khay ra hết rồi thả. Chỉ một ngăn được mở mỗi lần. Tủ áo phải mở hết cửa trượt. Khi đóng cửa, ngăn tủ áo phải thu vào trước.
- [ ] Xếp 3 thắt lưng và 3 đôi tất vào [ngăn tủ áo trên](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/05_WardrobeTop.png), 3 quần lót và 3 khăn vào [ngăn dưới](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/06_WardrobeBottom.png). Thử thả vào ô đã có đồ, lấy món hàng sau rồi đóng và mở lại. Thử chen áo từ đầu sang cuối thanh, đổi chiều và hủy bằng Esc.
- [ ] Bốn ngăn bàn từ trên xuống đựng SSD, sạc, thẻ màu và nhật ký. Kéo mép khay bàn phím chéo xuống phải hoặc nhấn K. Thả bàn phím khi khay mở hết, đẩy lên trái rồi kéo ra lại.
- [ ] Thử đặt laptop ở hai đầu bàn rồi chuyển lên giường. Thử thả bảng vẽ trùng laptop, đặt áo vượt thành tủ, kéo bốt lên bàn và đưa áo vào sau cửa đóng. Kiểm tra từng món trở về đúng vị trí trước lần kéo. Lặp lại sau khi đổi thứ tự xếp.
- [ ] Thử gối chàm ở chân tủ, tranh lá trên phần tường trống bên phải, ghế trên sàn và hai món có hình chiếu che nhau. Xem [các ảnh kiểm tra](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/PlayCheck.md).
- [ ] Kiểm tra màu ảnh tại 1×, góc nhìn 16:9, vùng đen ngoài khung và độ rõ của vật nhỏ ở 1920×1080. Lưu ảnh đối chiếu cùng bộ tài liệu.

### 7.1. Dựng lại và chạy kiểm tra sau khi sửa

Mở scene đã lưu để chơi thử. Sau khi chỉnh JSON, cần chạy `WarmOakScene.Build` để ghi lại dữ liệu vào scene. Lệnh **Validate** chỉ kiểm tra dữ liệu và ảnh nhập. `Build` nhập lại texture, có thể sửa `.meta` và ghi đè scene cùng tên. Lưu các chỉnh sửa trong Editor trước và dùng bản sao dự án khi thử dựng lại.

Để dựng cả phòng riêng và prefab Nhà 01 trong cùng lượt, chạy `BeOCD.House01.HouseCheck.BedroomBuild` trong Unity batch mode. Lệnh này gọi `WarmOakScene.Build` rồi `HouseScene.Build` để đồng bộ cả bốn prefab. Tên file scene vẫn giữ số 36 để các đường dẫn đã có tiếp tục hoạt động.

Chạy từng khối PowerShell từ thư mục gốc của bản sao FG_BeOCD đã đóng Editor. Sửa đường dẫn Unity nếu máy khác. Lệnh đầu dành cho lúc cần dựng lại. Có thể chỉ chạy khối thứ hai để kiểm tra scene đã lưu, sau khi đặt biến `$unity` và `$project`. Bài kiểm tra dùng thiết bị đồ họa để chụp ảnh.

```powershell
$unity = 'D:\Python\6000.6.0f1\Editor\Unity.exe'
$project = (Get-Location).Path
if (!(Test-Path -LiteralPath "$project\Assets\_Game\Demos\BedroomWarmOak\Layout.json")) {
    throw 'Cần đứng trong thư mục gốc bản sao FG_BeOCD.'
}
$build = Start-Process -FilePath $unity -Wait -PassThru -WindowStyle Hidden -ArgumentList @(
    '-batchmode', '-quit', '-disableBurstCompilation', '-force-d3d11',
    '-projectPath', ('"{0}"' -f $project),
    '-executeMethod', 'BeOCD.WarmOak.WarmOakScene.Build',
    '-logFile', ('"{0}\WarmOakBuild.log"' -f $project)
)
if ($build.ExitCode -ne 0) { throw 'Xem WarmOakBuild.log trước khi tiếp tục.' }
```

```powershell
$check = Start-Process -FilePath $unity -Wait -PassThru -WindowStyle Hidden -ArgumentList @(
    '-batchmode', '-disableBurstCompilation', '-force-d3d11',
    '-projectPath', ('"{0}"' -f $project),
    '-executeMethod', 'BeOCD.WarmOak.WarmOakPlayCheck.Run',
    '-logFile', ('"{0}\WarmOakCheck.log"' -f $project)
)
if ($check.ExitCode -ne 0 -or !(Select-String -LiteralPath "$project\WarmOakCheck.log" -SimpleMatch 'WarmOak PLAY CHECK COMPLETE' -Quiet)) {
    throw 'Chưa hoàn tất kiểm tra. Xem WarmOakCheck.log.'
}
```

**Mốc đối chiếu của bản chốt.** Lượt Play Mode đã lưu dùng Unity 6000.6.0f1, chuột và bàn phím mô phỏng. [Nhật ký](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/PlayMode-results.txt) có 457 dòng `PASS`, bao gồm các bước nhỏ và phép kiểm tra tổng hợp. Dùng kết quả và ảnh để so khi thay đổi dữ liệu. Số dòng có thể thay đổi khi thêm ca kiểm thử.

| Phép thử | Kết quả ở bản chốt |
|---|---|
| Hình học | 101 vị trí đầu và mẫu gồm 50 × 2 và ghế. Đã so 4.910 cặp vị trí. |
| Mặt ngoài sàn | 215 cặp món và bề mặt có tổng 42.589 vị trí đạt kiểm tra hình học khi chưa đặt đồ rời khác. |
| Thay thứ tự | [Xếp xuôi](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png) và [xếp ngược](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/11_Reverse.png) trùng SHA-256. |
| Đặt lại sau nhiều lượt | [Bố cục thứ hai](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/13_Rearranged.png) và [sau khi đưa cả 50 món xuống sàn rồi trả lại](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/14_RoundTrip.png) trùng SHA-256. |
| Hai vị trí từng bị chặn | [Gối ở (488,393) và tranh lá ở (1014,318)](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/17_ReportedSpots.png) đều đặt được. Ngăn dưới vẫn mở qua gối. |
| Lớp che và va chạm | [Laptop che CRT](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/18_Occlusion.png) vẫn đặt được và Shift lấy được CRT. Hai đáy lấn nhau hoặc hai tranh trùng vị trí đều bị chặn. |

<a id="chan-doan"></a>
### 7.2. Khi hình trông đúng nhưng thao tác sai

| Dấu hiệu | Kiểm tra trước | Cách xử lý |
|---|---|---|
| Viền đỏ, báo chọn mặt khác (`WrongSurface`) | `anchorPx`, `HoverZone`, `allowed` và trạng thái khay | Xem tâm đáy đang vào mặt nào. Mở hết khay hoặc chọn mặt phù hợp. |
| Viền đỏ, báo không đủ chỗ (`Edge`) | Bốn biên đáy, vùng sàn, khối cố định, thành kệ, nẹp và kích thước vùng tranh | So từng giới hạn ở 1×. Nếu lệch ngay cả khi mặt trống, kiểm tra đúng hệ trục và độ lệch pivot. |
| Báo vướng đồ (`Occupied`) | Khoảng u, v và cao độ của hai khối, đường chạy khay và ngăn | Tìm trục thật sự giao nhau. Kiểm tra `heightPx` và `elevation` trước khi nới cả vùng đặt. |
| Báo mở hết tủ (`Locked`) | Bước ray và đích ray | Đợi cả hai trở về 0 và nhả tay nắm. |
| Bấm bị nhầm vật, hình vẽ sai lớp | Alpha, lớp mặt trước, `sortingOrder`, điểm bấm | Thử Shift và vùng lộ ra. Nếu sai lớp, kiểm tra `Restore` và vị trí so với giường. |
| Thả xong bị nhảy, phóng to hoặc mất nét | Pivot dưới trái, lề, PPU, Point, scale, tỉ lệ Game View | Đối chiếu PNG gốc, `.meta`, kích thước 1× và vị trí camera. Không sửa tỷ lệ riêng ở một mặt. |
| Dời bàn mà ngăn, khay hoặc ghế lệch | `room`, `surfaces`, `solids`, `drawers` và tọa độ nằm trong mã | Cập nhật cả cụm, dựng lại, kiểm tra ở hai đầu ray và giữa hành trình. |
| JSON đúng nhưng Play vẫn dùng bố cục cũ | Scene đang mở và bản dữ liệu đã ghi trong scene | Dựng lại, kiểm tra log, mở đúng scene Warm Oak. |

**Giới hạn hiện tại.** Các khối hộp xấp xỉ hình dạng cong, lõm và vật có nhiều chân. Móc, tranh, ghế, khay và tủ có cách xử lý riêng. Demo chưa cho xếp chồng vật, xoay tự do hoặc lưu bố cục qua lần Play khác. Khi thiết kế món mới, thử cả một vị trí sát mép hợp lệ và một vị trí phải bị từ chối để phát hiện vùng cản quá rộng.

Các gói 64 PPU, sheet nhân vật và manifest toàn nhà v3.1 vẫn có thông số riêng. Giữ nguyên những gói này khi bổ sung nội thất 128 PPU. Khi tạo phòng mới, tách thư mục theo phòng, lưu ảnh mẫu, thông số lưới, danh sách vật, các trạng thái và kết quả kiểm tra cùng phiên bản.

<a id="phong-tam"></a>
## 8. Phòng tắm Mint & Warm Oak V2

[Chơi thử từng bước](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/README.md) · [Scene Unity](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Scenes/Bathroom_V2_Demo.unity) · [Hình và pivot](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Manifest.json) · [Khối va chạm](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Layout.json) · [Danh mục](#tam-danh-muc) · [Kiểm thử](#tam-test)

**Mở trong FG_BeOCD** bằng **Tools → BeOCD → Open Bathroom V2 → Play**. Bấm vào tab **Game**, nhặt đồ từ hai thùng vào khay sáu ô. Nhấn **M** để xếp mỹ phẩm, **L** để cất đồ vệ sinh. Giữ **Shift** khi nhặt món bị che. **Esc** hủy kéo, bỏ chọn hoặc về phòng. **R** đặt lại toàn bộ.

![Phòng tắm khi bắt đầu với 40 món trong phòng, 25 món trong thùng và khay rỗng](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/01_Room.png)

### 8.1. Bố cục và quy cách vẽ

Tham khảo cách [Pixel Salvaje bố trí phòng tắm](https://pixel-salvaje.itch.io/isometric-interiors) và giữ hướng sáng, viền gỗ, độ tương phản của [phòng ngủ Warm Oak](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png). Dùng [bản dựng Mint & Warm Oak](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/01_Concept/README.md) để tra màu, [ảnh lưới](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/01_Concept/Bathroom_MintOak_Grid_2x.png) để đo mặt bằng và ảnh Unity để kiểm tra vùng tương tác.

| Khu vực | Cách dựng | Cần nhìn thấy ở 1× |
|---|---|---|
| Tường trái | Cửa gỗ, thanh khăn, máy giặt, áo choàng, giỏ mây, kệ khăn và kệ chai lọ | Mép kệ phân tầng rõ. Khăn lộ nếp gấp, chai có cổ và nắp riêng. |
| Tường phải | Tủ gương trên lavabo, bồn cầu sát tủ giấy | Giữ thoáng quanh vòi, mép mặt gỗ, tay nắm và khe cửa. Tủ lavabo cận cảnh có ống chữ U. |
| Tiền cảnh | Bồn tắm, khay gỗ bắc ngang và ghế đẩu bên cạnh | Thành bồn che phần dưới của vật ở phía sau. Tách riêng lớp trước để người chơi vẫn nhặt được vật. |
| Sàn | Gạch nhạt, thảm bạc hà, khoảng trống giữa hai vùng sử dụng | Mạch gạch là chi tiết trang trí. Khi căn đáy, bám theo trục U và V của lưới. |

- **Nét và màu.** Pixel art 2D đổ bóng phẳng. Mặt trên sáng, mặt phải tối, nguồn sáng trên trái. Dùng viền màu theo vật liệu dày khoảng 1 px ở 1×. Tường bạc hà `#ADD3CC` và `#98C2BB`, ốp kem `#F1EDDD` và `#DEDFD2`. Lặp gỗ sồi ấm ở nẹp, cánh tủ, nắp bồn cầu, khay. Giữ mảng xanh ngọc, vàng, san hô và tím trên chai để tách nhóm khỏi nền.
- **Đọc hình khi thu nhỏ.** Nhìn bóng dáng trước rồi mới thêm nhãn. Chai tẩy bồn cầu có cổ cong, nước lau sàn có quai, serum có ống nhỏ giọt. Chừa lỗ ở quai. Lược, găng và khăn đặt nằm theo trục sàn. Dùng cùng màu nắp, nhãn và thân giữa hai góc nhìn.
- **Tỷ lệ.** Lấy kích thước phần hình ở 1× làm mốc. Sữa dưỡng và nước rửa tay cùng 18×32 px. Bình xịt lavabo 18×32 px, bình xịt kính 17×32 px. Vẽ riêng góc nhìn trên xuống cho phòng và chính diện cho tủ. Giữ nguyên hình, tỷ lệ và pivot giữa sàn và mọi mặt đặt ngoài phòng.
- **Nhập sprite.** PNG RGBA, đệm trong suốt 2 px mỗi cạnh. Unity dùng Sprite Single, Full Rect, 128 PPU, Point, Uncompressed, Clamp, sRGB, giữ kích thước NPOT, tắt mipmap và bật Read/Write để đọc alpha khi nhặt. `sizePx` gồm đệm, `artSizePx` là phần hình. `pivotPx` đo từ góc dưới trái PNG. Chọn tâm điểm tì cho đồ đứng và điểm móc cho đồ treo. Thông số từng món ở [bảng tra](#tam-danh-muc).

[Ảnh nguồn bộ đầu](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/02_Assets/Source/Prompts.md) · [Hình cận cảnh V2](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/04_V2/Source/Prompts.md) · [Nguồn 25 sprite isometric](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/06_Isometric25/Source/Prompt.md) · [So 25 món ở 4×](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/06_Isometric25/Sprites_4x.png)

### 8.2. Cấu trúc dữ liệu và tài nguyên

**65 món độc lập** gồm 40 món đã có trong phòng và 25 món nằm trong hai thùng. Ba trong số 40 món đã có hình cận cảnh. Như vậy 28 món có hai cách hiển thị và 37 món chỉ dùng ngoài phòng. Có **93 sprite vật dụng** cùng 6 ảnh dựng cảnh, tổng cộng 99 PNG tại [Sprites](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Sprites).

| Tệp hoặc thư mục | Vai trò trong bản đang chạy |
|---|---|
| [Room](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Sprites/Room) | 65 hình `BTH_01` đến `BTH_65`. Tên tệp bắt đầu bằng mã rồi đến dấu gạch dưới và tên tiếng Anh. |
| [Mirror](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Sprites/Mirror) và [Vanity](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Sprites/Vanity) | 16 hình `BT_` và 12 hình `CL_` cho tủ và khay. Thùng hiển thị bản thu nhỏ 60% của hình cận cảnh. |
| [Fixtures](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Sprites/Fixtures) | Nền `Room_Back`, thành bồn `Tub_Front`, hai hình `Mirror_Open`, `Vanity_Open` cùng 1280×720. Hai hình bổ sung là tủ giấy `FIX_1_Wall` và thùng `FIX_2_Box`. |
| [Manifest.json](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Manifest.json) | Mỗi hình có `id`, đường dẫn, kích thước, pivot và `entity`. Trình dựng ghép hai góc nhìn theo `entity`. Ví dụ `BT_01` và `BTH_23` cùng đại diện cho một hũ kem. |
| [Layout.json](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Layout.json) | `models` theo thứ tự số của `BTH_`. `cartons` quy định mã và thứ tự ô cố định. `samples[2]` là bố cục khi bấm **Xem bản đã xếp**. |
| [BathGrid.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/BathGrid.cs) | Hệ trục, bề mặt, vùng cấm, khối vật, chuyển động cùng mặt đỡ, khay và điều kiện đặt vào kệ. |
| [BathroomV2.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/BathroomV2.cs) và [BathCanvas.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/BathCanvas.cs) | Đọc chuột và phím, đổi chế độ xem, kiểm tra điểm ảnh, vẽ lớp ảnh, viền báo và cập nhật trạng thái. |
| [BathroomV2Scene.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Editor/BathroomV2Scene.cs) | Nhập sprite, ghép hình vào 65 phần tử, dựng camera và ảnh xem trước, ghi scene. Menu **Open Bathroom V2** mở scene đã dựng. |

Các thư mục `01_Concept` đến `04_V2` lưu các bước phát triển trước đây. Khi chỉnh bản Unity, lấy dữ liệu trong [Demos/BathroomV2](../FG_BeOCD/Assets/_Game/Demos/BathroomV2) làm gốc. Bản HTML và scene BathroomMintOak cũ có phạm vi khác.

<a id="tam-luoi"></a>
### 8.3. Lưới phòng, điểm tựa và mặt đặt

Ảnh gốc 1280×720 px dùng gốc trên trái, X sang phải và Y xuống dưới. Sàn 4×5 ô, mỗi ô hình thoi 128×64 px. Góc sau nằm ở (672, 318). Tăng U một ô tương ứng (+64, +32) px, tăng V một ô tương ứng (−64, +32) px. Cao độ Z tăng theo hướng lên. Mỗi bước nhỏ dọc một trục là 4 đơn vị, chiếu được (±4, +2) px, tạo ô con 8×4 px.

```text
x = 672 + u − v
y = 318 + (u + v) / 2 − z
u = Snap4(y − 318 + z + (x − 672) / 2)
v = Snap4(y − 318 + z − (x − 672) / 2)
```

`Snap4` làm tròn đến bội số 4 gần nhất. Khi vẽ, `BathroomV2.Shift` đưa phòng lên 38 px để chừa chỗ cho khay. Khi đọc chuột, cộng lại 38 px trước khi đổi trục. Ví dụ chai rửa tay `BTH_04` bắt đầu tại (80, 36, 80) trên lavabo. Tâm đáy chiếu ra (716, 296), xuất hiện ở (716, 258) trong Game. PNG 22×36 với pivot (11, 5) có góc trên trái ở (705, 227). Đây là phép kiểm tra nhanh khi hình và viền đáy bị tách nhau.

**Mỗi dòng mô hình** có dạng `[a, b, h, zone, u, v, allowed]`. Hai nửa cạnh đáy là a và b, chiều cao là h. `zone, u, v` là điểm bắt đầu. `allowed` liệt kê các mặt được phép, sàn tự được thêm. Ví dụ đáy chai trên rộng 14×14, cao 27. Đáy chiếm U từ 73 đến 87 và V từ 29 đến 43. Đo các số này trong hệ trục của phòng, tách riêng khỏi chiều rộng và cao của PNG.

| Mặt trong mã | Khoảng U | Khoảng V | Z | Quy tắc riêng |
|---|---|---|---|---|
| Floor | 0–256 | 0–320 | 0 | Trừ diện tích máy giặt, tủ lavabo, bồn cầu và bồn tắm. |
| Washer | 5–59 | 66–128 | 89 | Kiểm tra chiều cao dưới hai vùng kệ nhô ra. |
| Basin | 68–170 | 8–50 | 80 | Loại lòng chậu và chân vòi. |
| Top / Lower | 0–21 | 74–149 / 10–72 | 171 / 112 | Kệ mở phía tường, độc lập với hai tủ cận cảnh. |
| Extra | 0–18 | 72–136 | 135 | Kệ khăn. |
| Tank | 208–241 | 10–31 | 64 | Mặt két bồn cầu. |
| Rail / Side | 5–11 / 173–179 | 267–307 / 15–41 | 120 / 64 | Hai thanh treo khăn. |
| Hook / Wall | 0–8 / 24–56 | 138–174 / 0–8 | 170 / 119 | Móc áo và móc gạt nước. |
| Water | 52–232 | 232–272 | 32 | Kiểm tra thêm từng hàng V theo đường cong mặt nước cho vịt. |
| Rim | 65–211 | 222–298 | 46 | Vùng đặt khay gỗ bắc qua bồn. |
| Tray | U khay ±10 | V khay ±36 | Z khay +5 | Mặt gỗ di chuyển cùng `BTH_02`. |
| Seat | U ghế ±13 | V ghế ±13 | Z ghế +24 | Mặt ghế di chuyển cùng `BTH_28`. |
| Paper | 196–232 | 0–16 | 131 | Hai cuộn đơn dùng điểm (204, 8) và (224, 8). |
| Reserve | 200–232 | 4–28 | 163 | Bộ ba cuộn tại (216, 16). Mở cánh gỗ trước khi lấy hoặc đặt. |

Các biên trong bảng giới hạn **toàn bộ đáy**. Tâm hợp lệ cách biên ít nhất a và b theo hai trục. Hai vùng giấy dùng tọa độ ảnh riêng trong `Spot.Pixel` để khớp ngăn gỗ. Muốn đổi hình tủ giấy, kiểm tra cả tọa độ đó, ngưỡng chọn hai cuộn, vùng bấm `PaperDoor` và nét cánh mở trong `DrawRoom`.

<a id="tam-keo"></a>
### 8.4. Từ khi bấm chuột đến khi thả

| Bước | Cách demo xử lý |
|---|---|
| Chọn | `Pick` duyệt từ lớp trước về sau. Ngoài phòng, bỏ qua điểm ảnh có alpha dưới 64/255 và phần bị thành bồn che. **Shift** khi nhấn cho phép tìm lớp phía sau. Thảm không giành lượt chọn khi đã tìm thấy món khác. |
| Phân biệt bấm và kéo | Độ dịch tính theo ảnh 1×. Đạt 3 px thì bắt đầu kéo. Với đồ ngoài phòng, lưu khoảng cách từ điểm nhấn tới pivot để hình không nhảy. Kéo từ khay vào phòng dùng chuột làm điểm đặt. |
| Chọn đích | `Destination` ưu tiên vùng khay chung. Trong cận cảnh, chọn hàng và tọa độ X. Ở phòng, có thể trả món trong khay về thùng gốc. Các điểm còn lại chuyển cho `BathGrid.Resolve`. |
| Căn đáy | Thử các mặt được phép, đổi về U/V theo Z từng mặt, làm tròn lưới rồi giới hạn tâm theo đáy. Mặt thường bắt trong bán kính 8 px. Móc, thanh, hai mép bồn và ngăn giấy bắt trong 18 px. Ưu tiên điểm gần, có lợi thế nhỏ cho mặt cao. Sàn là phương án cuối. |
| Kiểm tra | `Fits` kiểm tra loại mặt, cao độ, lưới, biên và vật cản cố định. `Check` kiểm tra các món đang ở trong phòng. Nếu điểm đã chọn vướng, giữ viền đỏ ở đó để người chơi tự dịch chuyển. |
| Xem trước | Hình thoi xanh là đáy đặt được, đỏ là đích bị từ chối. Món đang cầm và đồ nó chở được đưa lên trước. Vị trí gốc còn nguyên đến khi thả. |
| Thả và hủy | `Apply` chỉ ghi đích hợp lệ. `Commit` kiểm tra lại trước khi đổi vị trí. Thả sai, bấm Esc, mất tiêu điểm lúc đang kéo hoặc nhả chuột ngoài vùng camera sẽ giữ vị trí cũ. |

**Kiểm tra chồng lấn.** Hai đáy phải giao nhau trên cả U và V, đồng thời hai khoảng chiều cao phải giao nhau. Vật đứng chiếm từ Z đến Z+h. Đồ treo ở Rail, Side, Hook hoặc Wall chiếm từ Z−h đến Z. Hai cạnh vừa chạm được phép đặt. Bóng, lề PNG và phần hình che nhau không chiếm thêm thể tích. Khi chuyển đồ treo xuống sàn, điểm neo hình được nâng lên h−3 px so với tâm đáy. Thảm bỏ qua va chạm với vật di động, vẫn phải lọt vào vùng sàn hợp lệ.

**Mặt đỡ di động.** Ghế và khay gỗ mang theo đồ trên Seat và Tray. `Follow` tính độ dịch U, V, Z của từng món theo vật đỡ. Nếu một món trên mặt đỡ vướng vật khác, cả nhóm giữ nguyên vị trí. Khay chung sáu ô là giao diện riêng. Chỉ khay gỗ và ghế có cơ chế chở đồ trong phòng.

**Thứ tự vẽ.** Thảm ở lớp 1, đồ thường dùng `100 + u + v + z`. Thành bồn phân cách ở 1400. Rim và Water ở 2000, đồ trên Tray và Seat ở 3000. Khi kéo, vật đỡ ở 4000, vật đi cùng ở 4001. Nếu hũ nhỏ bị che kín, bấm ô **Trong phòng** để hiện khung vàng trong khoảng 2,4 giây, giữ Shift và nhặt tại khung.

<a id="tam-tu"></a>
### 8.5. Hai thùng, khay chung, tủ và cách tính 28/28

Hai thùng có **16 và 12 ô** trộn cả hai nhóm theo thứ tự `cartons`. Ban đầu 25 ô có đồ, 3 ô chỉ tới hũ kem trên kệ, cốc bàn chải trên lavabo và bình xịt kính trên sàn. Số còn lại bên thùng tính cả các món cận cảnh đang ở ngoài phòng. Mỗi món có duy nhất một trạng thái lưu trữ.

| `row[i]` | Vị trí | Dữ liệu dùng để đặt |
|---|---|---|
| −2 | Trong phòng | `spots[i]` gồm mặt, U, V và Z. |
| −1 | Trong thùng | Ô gốc theo mã trong `cartons`. |
| 0 | Khay chung | `slot[i]` là chỉ số 0–5. Tâm các ô cách nhau 110 px từ X=365. |
| 1 và 2 | Tủ gương | `slot[i]` là X. Mặt kệ trên Y=260 và dưới Y=413. |
| 3 và 4 | Tủ lavabo | `slot[i]` là X. Mặt kệ trên Y=239 và dưới Y=413. |

1. **Nhặt.** Bấm món trong thùng, trên kệ cận cảnh hoặc món ngoài phòng có hình cận cảnh sẽ đưa vào ô trống đầu tiên. Kéo vào một ô khay đã có đồ từ ngoài khay sẽ chọn ô trống khác. Kéo giữa hai ô trong khay sẽ hoán đổi. Món thứ bảy phải đợi.
2. **Cất.** Mở tủ rồi kéo từ khay lên kệ, hoặc chọn món trong khay và bấm chỗ trống. Đổi tủ vẫn giữ khay. Muốn chuyển món từ tủ gương sang tủ lavabo, lấy xuống khay trước. Muốn đặt ngoài phòng, bấm **Về phòng** rồi kéo từ khay tới mặt đỡ.
3. **Căn kệ.** X bắt theo bước 4 px. Chiều rộng W và chiều cao H dùng hình cận cảnh trừ 4 px đệm tổng cộng trên mỗi trục. Mép trái bằng X trừ phần nguyên của W/2, mép phải bằng mép trái cộng W. Hai mép phải nằm trong 370–910. Kệ trên lavabo cho phép H tối đa 108 px và chừa khoảng X từ 600 đến 688 cho ống. Ba kệ khác cho phép tới 132 px. Hai món cùng hàng không được lấn nhau.
4. **Ví dụ.** Bàn chải chà sàn rộng 67 px tại X=560 chiếm 527–594, nằm bên trái ống. Tại X=568, mép phải 602 lấn ống 2 px nên bị từ chối. Chuyển xuống hàng 4 sẽ hết giới hạn ống, nhưng vẫn cần khoảng trống.
5. **Kiểm tra.** Cho phép đặt nhầm tủ nếu vừa chỗ. `Correct` chỉ tính nhóm `BT_` ở hàng 1–2 và `CL_` ở hàng 3–4. Người chơi tự chọn tầng và vị trí. Nút **Kiểm tra** ưu tiên nhắc giấy dự phòng sai chỗ, sau đó mở tủ có đồ nhầm và đánh dấu đỏ. Cuối cùng báo số món còn thiếu hoặc đã đủ 28. Điểm này chỉ đo phần phân loại trong hai tủ.
6. **Giấy dự phòng.** Cất bộ ba cuộn vào khoang gỗ đóng mở phía trên bồn cầu. Hai cuộn đơn có thể nằm trên két hoặc trong ngăn mở. Giấy trên giá dùng hằng ngày thuộc ảnh nền. Ba món dự phòng được kiểm tra riêng, nên vẫn có thể nhận nhắc nhở ở 28/28.
7. **Đặt lại.** Đóng rồi mở lại tủ trong cùng phiên vẫn giữ đồ. **Khui lại** hoặc **R** trở về trạng thái ban đầu. **Xem bản đã xếp** thay toàn bộ bố cục bằng mẫu. Dừng Play sẽ mất tiến trình.

[Tủ gương](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/05_Mirror.png) · [Tủ lavabo và ống](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/06_Vanity.png) · [Khoang giấy](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/02_Reserve.png) · [Khay đầy](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/04_Tray.png)

<a id="tam-danh-muc"></a>
### 8.6. Bảng tra 65 món ngoài phòng và 28 hình cận cảnh

Hình ghi rộng × cao ở 1×, bỏ đệm. Pivot ngoài phòng ghi X,Y từ dưới trái PNG có đệm. Khối U×V×H đã nhân đôi hai nửa cạnh đáy. Cột ban đầu ghi tên mặt và tâm U,V hoặc thùng chứa. Tất cả đều được thử đặt trên sàn. Cột mặt ngoài sàn liệt kê các lựa chọn bổ sung. Cột cuối dùng mã cận cảnh, kích thước phần hình và hàng/X trong **Xem bản đã xếp**. Đây là một cách xếp hợp lệ, người chơi được đổi chỗ.

#### 40 món có sẵn trong phòng

| Mã và món | Hình · pivot | Khối U×V×H | Ban đầu | Mặt ngoài sàn | Cận cảnh · hình · hàng/X mẫu |
|---|---|---|---|---|---|
| BTH_01 · Vịt cao su | 24×20 · 14,5 | 16×16×15 | Water 88,256 | Water, Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_02 · Khay gỗ bắc bồn | 98×52 · 51,27 | 22×76×5 | Rim 148,260 | Rim | — |
| BTH_03 · Đĩa xà phòng | 24×15 · 14,7 | 10×16×8 | Tray 148,256 | Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_04 · Nước rửa tay | 18×32 · 11,5 | 14×14×27 | Basin 80,36 | Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_05 · Cốc bàn chải | 17×35 · 10,5 | 12×12×30 | Basin 100,36 | Washer, Basin, Top, Lower, Tray, Seat | BT_05 · 40×76 · 2/404 |
| BTH_06 · Dầu tắm | 17×33 · 10,5 | 12×12×28 | Top 12,104 | Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_07 · Dầu gội | 15×31 · 9,5 | 12×12×26 | Lower 12,36 | Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_08 · Dầu xả | 14×22 · 9,5 | 12×12×17 | Lower 12,20 | Washer, Basin, Top, Lower, Tray, Seat | — |
| BTH_09 · Chồng khăn san hô | 40×31 · 22,10 | 18×28×21 | Top 12,132 | Washer, Top, Lower | — |
| BTH_10 · Chồng khăn kem | 42×27 · 23,10 | 18×28×17 | Washer 48,84 | Washer, Top, Lower | — |
| BTH_11 · Khăn xanh treo | 23×40 · 13,35 | 6×22×34 | Rail 8,296 | Rail, Side | — |
| BTH_12 · Khăn vàng treo | 17×30 · 10,27 | 6×16×26 | Rail 8,276 | Rail, Side | — |
| BTH_13 · Giấy vệ sinh | 16×18 · 10,5 | 12×12×13 | Tank 216,20 | Tank, Washer, Top, Lower, Seat, Paper | — |
| BTH_14 · Giấy in hoa | 16×18 · 10,5 | 12×12×13 | Tank 232,20 | Tank, Washer, Top, Lower, Seat, Paper | — |
| BTH_15 · Bộ ba cuộn giấy | 34×32 · 19,8 | 24×20×24 | Reserve 216,16 | Washer, Seat, Reserve | — |
| BTH_16 · Khăn treo lavabo | 21×40 · 12,36 | 6×20×35 | Side 176,28 | Rail, Side | — |
| BTH_17 · Nước giặt | 23×32 · 13,6 | 18×16×26 | Washer 28,112 | Washer | — |
| BTH_18 · Nước xả vải | 15×28 · 9,5 | 12×12×23 | Washer 32,92 | Washer | — |
| BTH_19 · Bình xịt vệ sinh | 17×32 · 10,5 | 14×12×28 | Floor 104,144 | Washer | CL_03 · 51×98 · 4/596 |
| BTH_20 · Cọ bồn cầu | 19×45 · 11,6 | 14×14×39 | Floor 248,12 | — | — |
| BTH_21 · Máy sấy tóc | 35×29 · 19,8 | 24×20×20 | Seat 216,164 | Washer, Basin, Seat | — |
| BTH_22 · Bàn chải tóc | 28×18 · 16,9 | 10×20×9 | Basin 164,28 | Washer, Basin, Top, Lower, Seat | — |
| BTH_23 · Hũ kem dưỡng | 16×14 · 10,5 | 12×12×10 | Top 12,88 | Washer, Basin, Top, Lower, Tray, Seat | BT_01 · 46×48 · 1/404 |
| BTH_24 · Túi cá nhân | 35×25 · 19,8 | 16×22×17 | Lower 8,60 | Washer, Basin, Top, Lower, Seat | — |
| BTH_25 · Chậu trầu bà | 60×63 · 32,15 | 32×30×53 | Floor 20,284 | Washer | — |
| BTH_26 · Giỏ đồ giặt | 56×64 · 30,12 | 40×40×53 | Floor 40,156 | — | — |
| BTH_27 · Thùng rác | 27×45 · 15,8 | 20×20×39 | Floor 232,108 | — | — |
| BTH_28 · Ghế đẩu | 55×47 · 29,16 | 30×30×24 | Floor 216,164 | — | — |
| BTH_29 · Thảm chân | 152×77 · 78,42 | 104×56×1 | Floor 132,164 | — | — |
| BTH_30 · Dép đi tắm | 41×26 · 22,12 | 20×24×7 | Floor 92,116 | — | — |
| BTH_31 · Áo choàng tắm | 45×88 · 24,83 | 8×36×84 | Hook 4,156 | Hook | — |
| BTH_32 · Khăn cuộn xanh | 33×22 · 18,8 | 16×20×14 | Extra 8,124 | Extra, Washer | — |
| BTH_33 · Khăn cuộn hồng | 33×22 · 18,8 | 16×20×14 | Extra 8,100 | Extra, Washer | — |
| BTH_34 · Khăn mặt vàng | 26×14 · 15,7 | 14×16×6 | Extra 8,80 | Extra, Washer | — |
| BTH_35 · Khăn mặt lam | 26×14 · 15,7 | 14×16×6 | Washer 48,116 | Extra, Washer | — |
| BTH_36 · Cây gạt nước | 36×32 · 20,30 | 32×8×32 | Wall 40,4 | Wall | — |
| BTH_37 · Chậu nhựa | 48×32 · 26,10 | 30×30×22 | Floor 180,96 | — | — |
| BTH_38 · Giỏ đựng đồ tắm | 40×35 · 22,10 | 24×24×26 | Floor 80,160 | Washer | — |
| BTH_39 · Hộp khăn giấy | 32×27 · 18,8 | 16×20×20 | Floor 124,76 | Tank, Washer | — |
| BTH_40 · Cân sức khỏe | 48×29 · 26,14 | 30×30×6 | Floor 148,124 | — | — |

#### 14 món chăm sóc cá nhân trong thùng

| Mã và món | Hình · pivot | Khối U×V×H | Ban đầu | Mặt ngoài sàn | Cận cảnh · hình · hàng/X mẫu |
|---|---|---|---|---|---|
| BTH_41 · Serum | 12×23 · 8,4 | 10×10×19 | Thùng 1 | Washer, Basin, Top, Lower | BT_02 · 30×64 · 1/472 |
| BTH_42 · Nước cân bằng | 15×29 · 9,5 | 10×12×24 | Thùng 2 | Washer, Basin, Top, Lower | BT_03 · 38×80 · 1/536 |
| BTH_43 · Sữa dưỡng | 18×32 · 11,5 | 14×14×27 | Thùng 1 | Washer, Basin, Top, Lower | BT_04 · 48×96 · 1/608 |
| BTH_44 · Kem đánh răng | 12×23 · 8,4 | 6×10×20 | Thùng 1 | Washer, Basin, Top, Lower | BT_06 · 32×62 · 2/472 |
| BTH_45 · Chỉ nha khoa | 13×14 · 8,5 | 8×10×10 | Thùng 1 | Washer, Basin, Top, Lower | BT_07 · 32×34 · 2/536 |
| BTH_46 · Hũ tăm bông | 16×20 · 10,5 | 12×12×15 | Thùng 1 | Washer, Basin, Top, Lower | BT_08 · 43×54 · 2/608 |
| BTH_47 · Lược bỏ túi | 26×15 · 15,9 | 8×20×2 | Thùng 2 | Washer, Basin, Top, Lower | BT_09 · 27×66 · 2/676 |
| BTH_48 · Son dưỡng | 8×16 · 6,3 | 6×6×14 | Thùng 2 | Washer, Basin, Top, Lower | BT_10 · 18×42 · 1/880 |
| BTH_49 · Kem chống nắng | 13×25 · 8,4 | 6×10×22 | Thùng 1 | Washer, Basin, Top, Lower | BT_11 · 34×66 · 1/676 |
| BTH_50 · Nước tẩy trang | 15×27 · 9,5 | 12×12×22 | Thùng 1 | Washer, Basin, Top, Lower | BT_12 · 36×74 · 1/748 |
| BTH_51 · Nước hoa | 16×19 · 10,5 | 12×12×14 | Thùng 2 | Washer, Basin, Top, Lower | BT_13 · 42×52 · 1/816 |
| BTH_52 · Hộp bông tẩy trang | 17×17 · 10,5 | 12×12×12 | Thùng 1 | Washer, Basin, Top, Lower | BT_14 · 45×48 · 2/748 |
| BTH_53 · Nước súc miệng | 17×30 · 10,5 | 10×14×25 | Thùng 2 | Washer, Basin, Top, Lower | BT_15 · 44×82 · 2/816 |
| BTH_54 · Sữa rửa mặt | 14×23 · 9,4 | 6×10×20 | Thùng 2 | Washer, Basin, Top, Lower | BT_16 · 38×64 · 2/880 |

#### 11 dụng cụ vệ sinh trong thùng

| Mã và món | Hình · pivot | Khối U×V×H | Ban đầu | Mặt ngoài sàn | Cận cảnh · hình · hàng/X mẫu |
|---|---|---|---|---|---|
| BTH_55 · Gel tẩy bồn cầu | 18×36 · 11,5 | 14×14×31 | Thùng 1 | Washer | CL_01 · 48×104 · 4/416 |
| BTH_56 · Nước tẩy | 23×35 · 13,6 | 18×16×29 | Thùng 1 | Washer | CL_02 · 62×102 · 4/504 |
| BTH_57 · Nước lau sàn | 24×35 · 14,6 | 18×16×29 | Thùng 2 | Washer | CL_04 · 68×100 · 4/688 |
| BTH_58 · Bình xịt lavabo | 18×32 · 11,5 | 14×12×28 | Thùng 2 | Washer | CL_05 · 54×94 · 4/780 |
| BTH_59 · Chai tẩy cặn | 15×30 · 9,5 | 10×12×25 | Thùng 2 | Washer | CL_06 · 40×86 · 4/864 |
| BTH_60 · Găng tay cao su | 28×21 · 16,11 | 14×22×5 | Thùng 1 | Washer | CL_07 · 65×76 · 3/412 |
| BTH_61 · Bọt biển | 21×16 · 12,7 | 10×12×6 | Thùng 1 | Washer | CL_08 · 55×30 · 3/488 |
| BTH_62 · Bàn chải chà sàn | 27×22 · 15,8 | 10×18×10 | Thùng 1 | Washer | CL_09 · 67×42 · 3/560 |
| BTH_63 · Khăn lau | 26×18 · 15,8 | 14×16×6 | Thùng 2 | Washer | CL_10 · 63×35 · 3/724 |
| BTH_64 · Cuộn túi rác | 23×16 · 13,7 | 10×16×7 | Thùng 1 | Washer | CL_11 · 57×30 · 3/796 |
| BTH_65 · Hộp viên vệ sinh | 22×19 · 13,7 | 10×14×9 | Thùng 2 | Washer | CL_12 · 58×43 · 3/872 |

<a id="tam-test"></a>
### 8.7. Khi thay hình hoặc sửa logic

1. **Thay hình cùng kích thước.** Giữ đường dẫn và tệp `.meta` để giữ GUID. Đo điểm tì trên nền ở 1×. So điểm tì với hình thoi lúc kéo và khi thả. Nếu thay kích thước hoặc pivot, sửa cả dữ liệu ảnh và thông số nhập trong Unity.
2. **Đổi hình dạng.** Kiểm tra lại `a, b, h` trong `models` và vùng được phép. Đổi ảnh kệ thì kiểm tra `Surface`, `Fits`, `ShelfError`, `Level` và vùng bấm. Các giá trị thực thi có phần nằm trong C#, sửa riêng JSON có thể chưa đủ.
3. **Thêm mã mới.** Bản V2 cố định 65 vật, 93 hình, 40 món khởi tạo ngoài phòng và 28 món cần phân loại. Trước khi tăng số lượng, đồng bộ `Count`, mảng trong trình dựng, thứ tự `BTH_`, chỉ số cha con, `cartons`, bố cục thùng, `samples[2]`, bộ đếm và các điều kiện kiểm thử. Một ảnh của món đã có cần dùng đúng `entity` cũ.
4. **Dựng và chạy thử.** Lệnh dựng `BeOCD.BathV2.BathroomV2Scene.Build` ghi lại scene trong Unity batch mode. Dùng bản sao dự án khi dựng thử. Chạy [BathV2PlayCheck](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Editor/BathV2PlayCheck.cs) theo [hướng dẫn Play Mode](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/README.md). Giữ kết xuất ảnh để so trước và sau.
5. **Nghiệm thu.** Kiểm tra một vị trí sát mép hợp lệ và một vị trí vượt mép, một lần kéo bị chặn, một lần hủy, một món sau thành bồn, một mặt đỡ chở đồ và khay sáu ô đầy. Kiểm tra đồ qua lại giữa hai góc nhìn giữ đúng mã và chỉ xuất hiện ở một nơi.

**Mốc kiểm thử đã lưu.** [Log Unity](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/06_Isometric25/PlayMode-results.txt) ghi 93 hình vật dụng, 780 cặp lúc mở phòng, 149.851 điểm đặt thỏa điều kiện hình học và 17.584 phép thử kệ. Đã kéo trả 40 món, đưa 28 món qua khay và tủ, kiểm tra riêng 25 hình mới và [đặt đủ 65 món đồng thời](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/06_Isometric25/09_Isometric25.png). Ảnh cuối là tình huống kiểm thử. Khi mở scene bình thường, 25 món vẫn nằm trong thùng.

**Giới hạn.** Đáy chữ nhật và chiều cao là xấp xỉ. Chai có quai và đồ cong vẫn chiếm một khối bao. Tủ gương và lavabo mở thành giao diện cận cảnh. Demo chưa lưu qua phiên, chưa xoay tự do hoặc cho chồng tùy ý các món lên nhau.

<a id="gio-v3"></a>
## 9. Bathroom V3 và giỏ đồ dùng chung

[Chơi thử V3](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/README.md) · [Scene riêng](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/Scenes/Bathroom_V3_Demo.unity) · [Ảnh mở đầu](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/01_Room.png)

V3 bắt đầu với **65 món cùng nằm trong phòng**, kể cả bộ giấy ở khoang kín. Giữ 40 vị trí cũ. Với 25 dòng có vị trí ban đầu là thùng trong [bảng tra V2](#tam-danh-muc), thay bằng mặt và tọa độ U,V từ `scatter` trong [RoomSetup.json](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/RoomSetup.json). Cả 25 vị trí đều đi qua kiểm tra biên và va chạm khi nạp. Hai bảng thùng được bỏ. V3 dùng chung `BathGrid`, `BathCanvas`, dữ liệu nền và một phần hình của V2. Giữ thư mục BathroomV2 khi di chuyển demo.

**Tỷ lệ V3 hiện hành.** Dùng [bảng 65 món đã hiệu chỉnh và nguồn kích thước thực tế](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/08_RealScale/README.md). Mặt máy giặt Z=89 tương ứng khoảng 84,5 cm. Can nước giặt 5 lít có đáy 22×14, cao 37, hình 32×45 px. Trường `roomScale` ghi kích thước hình, pivot và khối va chạm riêng cho 39 món ngoài phòng. Hình chính diện trong tủ giữ tỷ lệ cận cảnh.

### 9.1. Quy tắc sử dụng

- Mặc định kéo để di chuyển. Bấm **G** để hiện giỏ và bật chế độ gom. Bấm từng món để nhặt. Giữ và kéo vẫn đặt được ngoài phòng. **G** lần nữa tắt gom và thu giỏ. **B** mở giỏ độc lập. Thu giỏ cũng tắt gom để tránh nhặt nhầm. Đồ trong giỏ được giữ khi đổi chế độ.
- V3 cho mang **58 món**. Bảy ngoại lệ trong `fixedInRoom` chỉ được chuyển trong phòng, gồm khay gỗ, chậu cây, giỏ quần áo, thùng rác, ghế, thảm và chậu nhựa. Có 28 món vào được hai tủ. 30 món nhỏ còn lại có thể mang và đặt lại trong phòng.
- Mở tủ sẽ dừng gom và hiện giỏ. Có thể kéo một món cận cảnh thẳng đến mặt cánh tủ, thả rồi bấm vào khoảng trống trên kệ. Hình tủ mở là bước chọn vị trí. Đích sai giữ món ở nguồn. **Esc** bỏ chọn. Các mặt cánh có cạnh xiên theo hướng tủ để tránh bắt nhầm mặt lavabo.
- Nút **Kiểm tra** nhắc lần lượt giấy dự trữ, đồ sai tủ, đồ còn trong giỏ và món cận cảnh cần tìm. 28/28 chỉ đếm phân loại tủ. Giỏ phải trống và giấy ở đúng chỗ để nhận thông báo xong.

### 9.2. Tích hợp phòng khác

[CarryBasket.cs](../FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs) là lớp C# thuần, quản lý sức chứa, vị trí ô, mã vật, trạng thái mở và chế độ gom. [BathroomV3.cs](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/BathroomV3.cs) xử lý chuột, phím, hình, luật tủ và tọa độ. Giỏ không phụ thuộc vào loại tủ hay Unity.

1. Gán mã ổn định và duy nhất cho từng vật. Hai góc nhìn cùng dùng một mã. Với nhiều bản cùng loại, thêm số thứ tự và phạm vi căn nhà hoặc phòng gốc. Giữ nguyên mã khi vật đi sang phòng khác.
2. Phòng quyết định món nào được mang. Gọi `TryStore(id, ô)` trước khi gỡ vật khỏi nguồn. Nếu giỏ đầy, giữ nguyên nguồn. Kéo trong giỏ sẽ đổi ô. Dùng `Find(id)` để tra ô hiện tại, kể cả khi người chơi vừa hoán đổi.
3. Phòng đích tự kiểm tra quy tắc của nó, ví dụ cặp tất, màu gáy sách, ngăn dụng cụ hoặc kích thước kệ. Chỉ gọi `Remove(id)` khi đích đã nhận món. Hủy kéo, giấu giỏ và đóng tủ đều giữ nguyên dữ liệu.
4. Trong demo này, `BathroomV3` tạo giỏ khi khởi tạo và xóa khi **Chơi lại**. Khi nối nhiều scene, để phiên chơi sở hữu một giỏ, cấp cùng đối tượng cho các phòng, đồng bộ danh mục hình theo mã và trạng thái của vật ở phòng gốc. Không gọi `Clear()` khi chuyển phòng. Việc đi giữa các phòng và lưu game chưa có trong bản thử.

[Kiểm thử Unity V3](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/PlayMode-results.txt) kiểm tra riêng lớp giỏ với mã từ nhiều phòng, sau đó kiểm tra bằng thao tác trong scene phòng tắm.

<a id="phong-khach"></a>
## 10. Phòng khách Denim & Walnut · 55 món

Mở **Tools → BeOCD → Open Living Room 55**, bấm **Play** rồi thao tác trong tab **Game**. Cả phòng nằm trong một khung hình. Bốn ngăn kéo mở ngay dưới TV. Nhấn một món để đọc tên ở cạnh dưới màn hình.

![Ảnh Play Mode đặt hai tranh sát giá, khủng long xanh trong ngăn thứ hai và ba gối trên sofa](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/05_Visibility.png)

[Vừa khui](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/01_Start.png) · [Đã xếp](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/04_Arranged.png) · [Scene Unity](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Scenes/LivingRoom_55_Demo.unity) · [Danh mục đang chạy](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Inventory.json) · [Cách dùng chuột và giỏ](04_KeoThaDungChung.md)

### 10.1. Bố cục, màu và nét vẽ

Dùng [Isometric Interiors của Pixel Salvaje](https://pixel-salvaje.itch.io/isometric-interiors) để đối chiếu tỷ lệ nội thất, cách đọc từng vật nhỏ và độ tương phản. Ảnh mẫu người dùng cung cấp định hướng bố cục, độ dày gáy sách và khoảng cách giữa các cuốn. [Nguồn mỹ thuật](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/Source/) lưu bản nghiên cứu, atlas, mô tả và mã dựng hình.

- **Vách gạch** đặt cửa sổ, kệ TV thấp, giá sách cao ở góc. **Vách kem** dành một khoảng tường liền cho tranh và đồng hồ, cửa ra vào ở ngoài cùng. Chừa lối từ cửa đến mép thảm.
- **Cụm giữa** gồm thảm sáng, bàn trà hai mặt đỡ, sofa denim quay về TV. Lưng ghế nằm gần người chơi. Tách mặt ngồi khỏi lưng ghế để gối nằm lọt vào lòng ghế, còn chăn vắt qua phía trước.
- **Nét vẽ** dùng pixel art 2D đổ bóng phẳng. Giữ đường xiên đi ngang 2 px thì lên hoặc xuống 1 px, cạnh đứng song song. Mặt trên bắt sáng, cạnh bên tối hơn, khe tủ có vùng tối riêng. Dùng điểm sáng mảnh ở mép gỗ, tay nắm và gáy sách. Vân gỗ ngắn, thưa. Kiểm tra ở 1× để chữ trên gáy và nếp vải không hòa vào viền.
- **Tỷ lệ** giữ cùng mật độ pixel giữa các phòng. Dùng một tư thế với kích thước và pivot cố định khi di chuyển. Với vật đổi tư thế, vẽ sẵn từng hướng trong catalog. Hình thu nhỏ trong ô giỏ chỉ phục vụ giao diện.

| Vật liệu | Màu thực dùng trong mã vẽ | Chi tiết nhận diện |
|---|---|---|
| Gỗ sáng | `#E49A56`, `#C57840`, `#99502F`, sáng `#FFDC90` | Mặt bàn, tủ TV, tay kéo |
| Gỗ nâu | `#C27846`, `#A35531`, `#693328`, viền `#331F23` | Vách kệ, lòng ngăn và cạnh khuất |
| Denim | `#273346`, `#3A5077`, `#4B6391`, `#62879F`, `#88A9B5` | Lưng ghế, mặt ngồi, đường may |
| Vải ấm | `#DB6845`, `#DE9B3E`, `#E9C08B` | Gối đỏ cam, gối vàng, chăn kem |
| Kiến trúc | `#B36047`, `#DAC4A7`, `#292731` | Gạch, tường sáng và nền ngoài phòng |

### 10.2. Danh mục sản xuất

**55 ID** tương ứng **77 PNG vật phẩm** và **16 PNG kết cấu**, tổng cộng **93 sprite nhập vào Unity**. Một cuốn sách có hai hình nhưng chỉ có một ID. Đồ cất trong ngăn vẫn thuộc 55 món.

| Nhóm | Số món | ID trong `Inventory.json` |
|---|---:|---|
| Sách Bốn Mùa | 16 | `BK_01`–`BK_16` |
| Giá sách và nóc tủ | 6 | `DinoGreen`, `DinoOrange`, `Pothos`, `Landscape`, `Pencils`, `Basket` |
| Bàn trà | 6 | `Tray`, `Teapot`, `Cup0`, `Cup1`, `Cookies`, `Flowers` |
| Sofa | 4 | `Pillow0`, `Pillow1`, `Pillow2`, `Throw` |
| Treo tường | 3 | `Art0`, `Art1`, `Clock` |
| Cạnh cửa | 3 | `Rattan`, `Umbrella0`, `Umbrella1` |
| Trang trí | 3 | `Photo`, `Lamp`, `Plant` |
| Thiết bị | 2 | `Console`, `Speaker` |
| Phụ kiện của bốn ngăn | 12 | Xem bảng ở mục 10.6 |

Phân biệt `Basket` là hộp mây trang trí, `Rattan` là giỏ cắm ô, còn `CarryBasket` là giỏ gom bằng G/B. `Tray` có thể mang theo ấm và hai chén. Khi di chuyển cả khay, cộng cùng độ dịch `u, v, z` vào từng món con. Cơ chế tương tự áp dụng cho ô trong giỏ mây. Lấy đồ con ra trước khi gom vật đỡ vào giỏ G/B.

### 10.3. Lưới, pivot và vùng đặt

Khung gốc 1280×720. Một ô 128×64 có hai vectơ ảnh (64, 32) và (−64, 32). Gốc sàn sau phòng ở (704, 268). Tọa độ ảnh tính từ trái trên. Mỗi bước 64 đơn vị theo `u` hoặc `v` đi hết một cạnh ô. Tăng `z` đưa điểm lên cao.

```text
x = 704 + u − v
y = 268 + ceil((u + v) / 2) − z
pivot Unity theo px = (pivotX, chiều cao PNG − pivotY)
```

Ví dụ, sách đứng tại (28, 100, 96) có điểm neo ảnh (632, 236). Đưa sang (28, 92, 96) dịch đúng (+8, −4) px. Trong [LivingScene.cs](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Editor/LivingScene.cs), chia pivot đã đổi trục cho kích thước PNG khi gán pivot chuẩn hóa. Import **Sprite Single, 128 PPU, Full Rect, Point, Uncompressed, Read/Write**, tắt mipmap. Giữ dữ liệu alpha để nhận chuột theo pixel.

| Mặt đỡ | Khoảng u | Khoảng v | z mặt đỡ | Điều kiện đáng chú ý |
|---|---|---|---|---|
| Sàn | 4–320 | 4–448 | 0 | Bước 4 đơn vị, trừ chân đồ lớn và hành trình ngăn kéo |
| Mặt kệ TV | 4–50 | 124–322 | 55 | Trừ chân và thân TV |
| Hộc máy chơi game | 18–46 | 181–265 | 16 | Trần z = 46 |
| Bàn trà trên / dưới | 100–164 / 106–158 | 154–296 / 160–290 | 45 / 16 | Trần tầng dưới z = 35 |
| Bàn bên / bậu cửa sổ | 210–267 / 0–16 | 380–437 / 329–438 | 57 / 80 | Kiểm tra toàn bộ đáy |
| Ghế sofa | 201–257 | 131–319 | 46 | Gối có vùng riêng. Chăn có tư thế vắt |
| Bốn tầng sách | 9–38 | 17–111 | 14, 55, 96, 137 | Lòng cao 37, bước tầng 41 |
| Nóc giá | 4–40 | 11–117 | 180 | Không tính vào Bốn Mùa |

Các khoảng trên là mép vùng đỡ. `Size` trả nửa chiều rộng, nửa chiều sâu và toàn bộ chiều cao. `Fit` trừ hai nửa kích thước khi giới hạn tâm, thường làm tròn theo bước 2 trên nội thất. Với khay và ngăn kéo, tìm thêm điểm trống lân cận trong 10 đơn vị. `Overlap` kiểm tra giao nhau trên các trục của cùng mặt đỡ. Hai mép vừa chạm vẫn hợp lệ. Tranh cùng vách xét theo u và z. Vùng bóng đổ và khoảng trong suốt không làm đáy vật rộng ra.

<a id="sach-bon-mua"></a>
### 10.4. Xếp sách Bốn Mùa

[LivingLayout.cs](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/LivingLayout.cs) xử lý `Resolve`, `Lift`, `OnShelf`, `Commit` và `Seasons`. Dùng `BK_01`–`04` cho xuân xanh lá, `05`–`08` cho hạ đỏ cam, `09`–`12` cho thu nâu đất, `13`–`16` cho đông xanh lam. Một tầng được một điểm khi có đủ bốn cuốn cùng mùa và không lẫn sách mùa khác. Có thể phối hợp sách đứng, sách nằm và đồ trang trí. Người chơi tự chọn tầng. Bộ đếm 4/4 chỉ xác nhận phần sách.

| Tư thế | Đáy u × v | Cao | PNG và pivot gốc của BK_01 |
|---|---|---:|---|
| Đứng, `upright` | 18 × 8 | 28 | 29×44, (14, 35) |
| Nằm, `flat` | 18 × 28 | 8 | 49×34, (24, 20) |

1. **Nhấc.** Sao chép các vị trí sang phương án tạm. Lấy một cuốn đứng sẽ kéo các cuốn sát nhau bên v nhỏ lên 8 đơn vị cho đến chỗ đứt hàng. Lấy sách nằm ở giữa chồng sẽ hạ sách ở trên cùng tâm xuống 8 đơn vị.
2. **Chọn tư thế.** Trong tầng trống, sách tự đứng. Đưa vào chồng nằm cùng tầng, cách tâm theo v tối đa 14 đơn vị, sách tự nằm. Trên mặt phẳng khác mặc định là nằm. Khi đang kéo, bấm phải để đổi và giữ tư thế cho lượt kéo đó. Bấm phải lần nữa để đổi lại.
3. **Chọn khe.** Gáy nhìn thấy nằm ở `u + 9`, gần người chơi hơn pivot. Nửa trái và phải của gáy quyết định phía chèn. Khi sắp xếp lại trong cùng tầng, tính vị trí cuốn đích sau khi đã khép khe nguồn.
4. **Dồn sách đứng.** Tách đoạn kệ bằng hai vật chắn gần nhất, kể cả chồng nằm. Sắp các tâm theo v. Muốn thêm một cuốn vào đoạn có n cuốn, chiều dài cần ít nhất `8 × (n + 1)`. Nếu cách hàng bên cạnh tối đa 12 đơn vị, hút vào nhịp 8. Giới hạn tâm theo số cuốn hai phía rồi đẩy những cuốn bị lấn sang hai bên. Từ chối nếu phải dời điểm chèn quá 16 đơn vị. Kệ trống dài 94 chứa tối đa 11 cuốn đứng.
5. **Chồng nằm.** Giữ trùng tâm, đáy cuốn sau bằng đỉnh cuốn trước. Ví dụ tầng z = 55 có các đáy 55, 63, 71, 79. Đỉnh cuốn thứ tư là 87, dưới trần 92. Cuốn thứ năm sẽ cao đến 95 và bị từ chối. Giới hạn này thuộc lòng kệ.
6. **Kết thúc.** Chỉ ghi cả phương án khi thả hợp lệ. Thả sai hoặc Esc giữ nguyên thứ tự, chiều cao chồng và ô giỏ ban đầu. Chuyển động dồn hàng chỉ làm mượt hình, không sửa dữ liệu trước khi thả.

<a id="khach-che-khuat"></a>
### 10.5. Che khuất và nhận chuột

Trong [LivingDemo.cs](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/LivingDemo.cs), `Order` quyết định lớp vẽ, `Opaque` đọc alpha và `Pick` tìm vật ở trước tại đúng pixel bấm. Sau bước chọn vật, kiểm tra các lớp nội thất nằm trước vật đó. Pixel có alpha trên 0,2 được coi là có hình. Khi lật ngang, cả khung nhận chuột và tọa độ đọc texture đều đổi theo. Viền miệng giỏ chọn chính giỏ mây. Bấm vào khoảng trống trong PNG có thể chọn món thấy được phía sau.

| Dấu hiệu cần kiểm tra | Cách dựng và xử lý |
|---|---|
| Thành giá cắt mất tranh | Giới hạn `Trim` theo biên gỗ. Vẽ tranh ở lớp 525 sau nẹp 520. Tâm hai tranh có u tối thiểu 72. Kiểm tra cả khung khi kéo sát mép trái. |
| Đầu mô hình lọt sang tầng trên | `BuildShelfCovers` dựng bốn dải che từ nền phòng ở đúng tọa độ. Lớp che của mỗi tầng cao hơn đồ trong tầng đó và thấp hơn đồ ở tầng kế tiếp. Khủng long xanh quay vào trong và đặt ở u = 30 khi vào kệ. |
| Gối nằm trên lưng ghế | Thứ tự vẽ là mặt ngồi, gối, lưng và tay vịn, chăn vắt. Tâm gối u = 218–234. Chăn ở u = 250, z = 29. Chừa ít nhất 50 đơn vị theo v giữa tâm chăn và từng gối. |
| Chuột xuyên bàn hoặc thành kéo | Dùng cùng SpriteRenderer cho lớp che và kiểm tra pixel. Các món phía sau chỉ nhặt được ở phần lộ ra. Đồ trên tầng dưới bàn nằm giữa `Table` và `TableFront`. |

### 10.6. Bốn ngăn kéo dưới TV

Nhấn tay nắm bằng chuột trái để mở hoặc đóng. Chỉ một ngăn mở tại một thời điểm. Cả bốn ngăn nhận cùng 12 phụ kiện. Bố cục dưới đây dùng để kiểm thử và gợi ý cho người chơi.

| Ngăn | Món mẫu | Ảnh Play Mode |
|---|---|---|
| Trái trên | `PadBlue`, `PadRed`, `Remote` | [0](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/03_Drawer0.png) |
| Trái dưới | `Headphones`, `Cable`, `Charger` | [1](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/03_Drawer1.png) |
| Phải trên | `Movie`, `Music`, `Game` | [2](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/03_Drawer2.png) |
| Phải dưới | `Domino`, `Cards`, `Die` | [3](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/03_Drawer3.png) |

`Drawer0…3` chứa lòng, đáy kín, thành xa và vách sau. `Lip0…3` chứa thành gần, mặt ngoài và tay nắm. Vẽ đồ giữa hai lớp. Thành dọc cao 9 đơn vị để hở phần cầm remote. Lòng mở có u = 51–85, v từ gốc ngăn +3 đến +47, z bằng đáy +3. Gốc v trái là 268, phải là 128. Đáy trên z = 31, dưới z = 12. Khi đọc bố cục mẫu, `drawer` đánh số 1–4 còn code dùng 0–3. Cộng 38 vào u của tọa độ cất để đối chiếu khi mở. Đóng ngăn chỉ ẩn đồ, mở lại giữ nguyên vị trí trong phiên.

### 10.7. Sửa asset và nghiệm thu

1. Chọn đúng nguồn. [Bản vẽ duyệt 05](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/05_LivingRoom55/) lưu hình gốc. [Bộ trong Unity](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/) chứa các chỉnh sửa sau khi chơi thử. Giữ `catalog`, `labels`, `states.01_Unpacked` và `states.02_Arranged` đồng bộ theo ID. Bố cục thứ hai là mẫu kiểm tra.
2. Với Node.js và `pngjs` 7, chạy `node LivingRoom55Shelf.cjs` từ thư mục [Source](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/Source/) để xuất lại bản duyệt 05. Thêm `--fronts` để ghi trực tiếp các PNG mặt trước, ngăn kéo, sofa và nẹp vào demo. Lệnh này chỉ dựng lại một phần bộ. Giữ các PNG còn lại, tên tiếng Việt và hiệu chỉnh tọa độ của Unity.
3. Đổi hình giữ nguyên tên và `.meta` nếu cùng asset. Đổi kích thước hoặc tư thế thì cập nhật pivot, vùng đỡ, lớp vẽ và bài thử. `LivingScene.Build` là lệnh batch dựng lại scene từ dữ liệu và ghi đè file scene. Để chơi hoặc chạy kiểm thử bản đã lưu chỉ cần mở scene.
4. Chạy [LivingCheck.Run](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Editor/LivingCheck.cs) theo [hướng dẫn bốn phòng](04_KeoThaDungChung.md). Kiểm tra 55 tên, nhặt và hủy, chèn hai phía, rút giữa chồng, kệ đầy, G/B, mở lại bốn ngăn và lấy đồ. Bài thử bố cục mẫu chạy 55 đích qua `Resolve`.
5. Đối chiếu [ảnh 1× và biên bản](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/). Ở các vị trí thử, hai tranh phải nhặt được trên 100% pixel có hình, khủng long xanh ít nhất 99%, mỗi gối ít nhất 70%. Các ngưỡng này dùng cho cảnh kiểm thử. Chúng không quyết định vật có được đặt vào chỗ trống hay không.
