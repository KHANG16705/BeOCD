# BeOCD — Game Design Document (v4.0)

**BeOCD** là trò chơi dọn dẹp và giải đố sắp xếp không gian 2.5D góc nhìn Isometric. Người chơi vào vai nhân viên dịch vụ dọn nhà thuê, đi lại giữa các phòng trong một ngôi nhà liền khối, khui thùng, dọn rác, mang trả đồ thất lạc về đúng phòng và sắp xếp cả đồ đạc ngoài phòng lẫn từng hộc tủ cận cảnh.

| Mục | Giá trị |
|---|---|
| Tên trò chơi | BeOCD |
| Thể loại | Cozy Organizing / Spatial Puzzle / Isometric Simulation |
| Nhóm phát triển | FG (4 thành viên) |
| Thành viên | Nông Bằng Khang – B23DCPT162<br>Phan Nhật Huy – B23DCPT154<br>Nguyễn Tiến Đạt – B23DCPT062<br>Vũ Văn Phong – B23DCPT250 |
| Nền tảng | PC (Windows), bàn phím + chuột |
| Công cụ phát triển | Unity 6000.6.0f1 (2D URP — Pixel Perfect Camera + 2D Lights) |
| Ngôn ngữ trong game | Tiếng Việt |
| Phiên bản tài liệu | v4.0 (Studio / Working GDD) |
| Phiên bản trò chơi mục tiêu | MVP 0.1 — Vertical Slice (Ngôi nhà #1) |
| Ngày cập nhật | 02/12/2026 |

**Quy ước nhãn phạm vi (dùng thống nhất trong toàn tài liệu):**
- `[MVP]`: có mặt trong bản Vertical Slice đầu tiên (Ngôi nhà #1 hoàn chỉnh).
- `[Later]`: có trong bản đầy đủ sau khi MVP chứng minh được vòng lặp chơi.
- `[Vision]`: định hướng mở rộng dài hạn, chưa cam kết thực hiện; gom riêng ở mục 15.

### Lịch sử phiên bản

| Phiên bản | Ngày | Người thực hiện | Nội dung thay đổi chính |
|---|---|---|---|
| v1.0 | 30/11/2026 | Nhóm FG | Khởi tạo ý tưởng BeOCD: dịch vụ dọn nhà thuê, lưới Isometric 2:1, hệ khối va chạm 3D. |
| v2.0 | 01/12/2026 | Nhóm FG | Chốt cấu trúc Ngôi nhà #1 liền khối (4 phòng quanh hành lang trung tâm), hai nhân vật An/Nhi, camera 2 nấc `960×540` và `640×360`. |
| v2.1 | 02/12/2026 | Nhóm FG | Bổ sung hệ thống Zoom 3 Tầng, 6 cụm tủ OCD cận cảnh 2D ở Tầng 3 và cơ chế đồng bộ màu trực tiếp ra ngoài phòng. |
| v3.0 | 02/12/2026 | Nhóm FG | Chuyển mỹ thuật sang phong cách điểm ảnh chân thực (viền Sel-Out, chất liệu đời thực), thêm áo treo góc 3/4, tất cùng chiều và hoạt ảnh nhân vật đủ 4 hướng. |
| v3.1 | 02/12/2026 | Nhóm FG | Nâng mật độ đồ đạc theo nhịp *Unpacking*, thêm cơ chế ẩn tường trước khi Zoom Focus, kiểm lỗi viền đỏ và đồ thất lạc liên phòng. |
| v4.0 | 02/12/2026 | Nhóm FG | Đồng bộ chính xác toàn bộ số liệu với `AssetManifest_BeOCD.json` (61 mã / 84 món Tầng 2, 10 thùng, 12 rác, 56 món Tầng 3); bổ sung đầy đủ các mục UI/UX, Âm thanh, Kiến trúc kỹ thuật, Save JSON, Bản đồ trạng thái, 16 ca kiểm thử `TC01–TC16`, Câu hỏi mở và Vision. |

---

## 1. Tổng quan trò chơi

### 1.1. Ý tưởng cốt lõi (High Concept)
Người chơi đóng vai An hoặc Nhi — nhân viên của dịch vụ dọn nhà BeOCD — nhận đơn dọn căn hộ mới chuyển đến của cặp vợ chồng Minh và Lan. Căn hộ gồm 4 phòng nối liền quanh một hành lang trung tâm, đang ngổn ngang 10 thùng giấy chưa khui, 12 điểm rác bụi, hàng chục món đồ đời thực vương vãi và 6 cụm tủ/ngăn kéo để hé bừa bộn.

Điểm đặc trưng của BeOCD là sự chuyển tiếp liền mạch giữa **ba lớp không gian**: đi bộ dọc hành lang mang đồ nhầm phòng qua lại giữa các phòng (Tầng 1), phóng to vào từng phòng để khui thùng và bố trí đồ trên các bề mặt nhiều tầng (Tầng 2), rồi mở cận cảnh các hộc tủ 2D để sắp xếp tỉ mỉ theo màu sắc, kích cỡ và cặp đôi (Tầng 3). Mọi sắp xếp trong tủ ở Tầng 3 lập tức phản chiếu trở lại hình ảnh thu nhỏ ngoài phòng.

### 1.2. Đối tượng người chơi mục tiêu
Người chơi PC yêu thích nhịp chơi chậm, cảm giác ngăn nắp khi biến không gian bừa bộn thành gọn gàng, thích quan sát chi tiết sinh hoạt và giải đố không gian nhẹ nhàng không áp lực thời gian *(giả định ban đầu, cần kiểm chứng qua playtest)*.

Họ chơi để:
- Tự tay dọn dẹp một căn nhà lộn xộn cho tới khi mọi thứ đâu vào đấy.
- Tự do chọn cách bài trí hợp lý theo gu cá nhân thay vì chỉ có một đáp án duy nhất.
- Thư giãn với phản hồi hình ảnh và âm thanh chân thực theo từng chất liệu đồ vật.
- Khám phá câu chuyện của chủ nhà qua chính những món đồ họ sử dụng hằng ngày.

### 1.3. Trụ cột thiết kế (Design Pillars)
- **Trụ cột 1 — Không gian đầy đặn, có sức nặng sinh hoạt:** Phòng không được trống trải hay chỉ có vài món đại diện. Mật độ 13–26 món mỗi phòng cùng thùng giấy và đồ bày bừa sẵn tạo ra khối lượng công việc thực thụ, khiến khoảnh khắc phòng gọn lại có giá trị rõ rệt.
- **Trụ cột 2 — Thư giãn nhưng có quy tắc không gian rõ ràng:** Không đếm ngược, không phạt điểm, không Game Over. Trò chơi cho phép tự do sáng tạo vị trí miễn đúng logic sử dụng; những chỗ thật sự vô lý (để máy nướng bánh trong phòng tắm, đặt nồi dưới sàn) chỉ được nhắc nhẹ bằng viền đỏ khi kiểm tra phòng.
- **Trụ cột 3 — Liên thông ba tầng không gian:** Các phòng nối vật lý quanh hành lang chung thay vì tách thành các màn chơi rời rạc. Việc mang đồ thất lạc giữa các phòng và nhìn thấy dải màu áo, gáy sách trong tủ đồng bộ ngay ra ngoài phòng là sợi dây nối toàn bộ trải nghiệm thành một căn nhà thật.

### 1.4. Game tham khảo và điểm khác biệt

| Game tham khảo | Kế thừa gì | BeOCD làm khác ở đâu |
|---|---|---|
| *Unpacking* | Nhịp khui từng thùng giấy, đồ đạc dày đặc kể chuyện, bề mặt nhiều tầng, kiểm lỗi mềm bằng viền đỏ, phong cách pixel chân thực viền Sel-Out. | Thêm nhân vật đi lại dọc hành lang nhà liền khối để tự tay chuyển đồ liên phòng bằng Khay mang đi, thay vì chỉ cắt cảnh từng phòng cố định. |
| *A Little to the Left* | Cảm giác đã mắt khi xếp gọn đồ vật theo quy luật (màu sắc, chiều cao, ghép đôi, chia ngăn) và chấp nhận nhiều cách xếp hợp lệ (ví dụ tăng dần hoặc giảm dần). | Gắn các bài giải đố sắp xếp đó vào chính từng hộc tủ/ngăn kéo trong ngôi nhà (Tầng 3) thay vì tách thành màn chơi rời. |
| *Assemble with Care* | Nhịp chơi ấm cúng, âm thanh tương tác vật lý tỉ mỉ theo chất liệu, kể chuyện nhẹ nhàng qua đồ vật của khách hàng. | Tập trung vào quy hoạch không gian sống và sắp xếp tổng thể căn hộ thay vì sửa chữa cơ khí từng món đơn lẻ. |

### 1.5. Tông của game
BeOCD vận hành trên hai lớp song song:
- **Lớp quy hoạch (logic không gian):** Lưới 3D chặt chẽ, va chạm chính xác, phân loại phòng và bề mặt rõ ràng, quy tắc chấm OCD minh bạch và nhất quán.
- **Lớp cảm xúc (đời thường ấm cúng):** Bảng màu trầm ấm từ gỗ, vải, gạch trần và gốm sứ; ánh sáng chuyển dần từ trầm khi bừa sang nắng ấm khi xong; âm thanh ASMR dịu theo chất liệu; kể chuyện kín đáo qua từng món đồ như chiếc bốt bị thất lạc hay tấm bằng tốt nghiệp.

---

## 2. Phạm vi dự án (Single Source of Truth)

Mục tiêu của bản `[MVP]` là hoàn thiện một **Vertical Slice chơi trọn vẹn Ngôi nhà #1**, chứng minh đủ vòng lặp 3 Tầng: đi lại hành lang → khui thùng, dọn rác, trả đồ nhầm phòng, sắp xếp Tầng 2 → giải đố 6 cụm tủ OCD Tầng 3 kèm đồng bộ màu → tổng kết Trước và Sau.

**Bảng dưới là nơi duy nhất chốt phạm vi dự án.** Các mục từ 3 đến 14 chỉ mô tả quy tắc vận hành; các định hướng dài hạn `[Vision]` nằm riêng ở mục 15.

| Hệ thống | `[MVP]` (Bản 0.1 — Ngôi nhà #1) | `[Later]` (Sau MVP) |
|---|---|---|
| Mặt bằng & Di chuyển (mục 4, 7) | 1 Ngôi nhà liền khối (Hành lang `8×2` + 4 phòng), nhân vật An/Nhi đi 4 hướng (`WASD + E`). | Nhiều căn hộ/nhà nhiều tầng (Nhà #2–#5) với kiến trúc và yêu cầu khác nhau. |
| Camera & Kiến trúc (mục 4, 7) | Camera 2 nấc (`960×540` và `640×360`), tự ẩn tường lửng mặt trước khi Focus, làm tối phòng ngoài. | Tự do zoom/pan mượt ở chế độ chụp ảnh. |
| Vật thể Tầng 2 (mục 5, 8) | 61 mã / 84 món đồ đời thực, 10 thùng kraft (6 lớn, 4 nhỏ), 12 rác/bụi, 10 món nhầm phòng, Khay mang đi 6 ô. | Đồ dễ vỡ có phản ứng riêng, mở rộng bộ đồ theo nghề nghiệp khách hàng. |
| Nội thất mở được (mục 5) | Cánh tủ gầm Lavabo, ngăn kéo dao nĩa Bếp, cánh tủ gương, ngăn kéo tất và bàn học. | Tủ lạnh mở được để xếp thực phẩm, máy giặt mở cửa cho đồ vào. |
| Kiểm lỗi phòng (mục 5.3) | Kiểm tra 5 điều kiện hoàn thành, viền đỏ cho món sai phòng/sai bề mặt/thiếu yêu cầu khách. | Hệ thống gợi ý thông minh từng nấc nếu người chơi kẹt quá lâu. |
| Tầng 3 Cận cảnh OCD (mục 5.4, 8.3) | 6 cụm tủ/ngăn kéo (7 khung `360×240`, 56 món), 4 luật chấm, đồng bộ màu áo và gáy sách ra ngoài phòng. | Thêm cơ chế xếp theo hướng/hình khối phức tạp hơn (tủ thuốc, hộp dụng cụ, vali). |
| Giao diện & Tổng kết (mục 9) | Main Menu, Chọn nhân vật, Bảng đơn hàng, HUD tối giản, Checklist, Floorplan, Cài đặt, Màn so sánh Trước–Sau. | Photo Mode có khung lọc màu, nhật ký khách hàng cũ, thành tích tùy chọn. |
| Âm thanh & Ánh sáng (mục 10) | Nhạc nền dịu, bộ SFX ASMR theo 6 chất liệu, URP 2D Light đổi sáng theo tiến độ phòng. | Nhạc nền động theo từng phòng, âm thanh thời tiết ngoài cửa sổ. |
| Lưu/Tải (mục 11.3) | 1 ô lưu tự động định dạng JSON, khôi phục trọn trạng thái Ngôi nhà #1. | Nhiều khe lưu, lưu lại nhiều bản chụp Trước–Sau cho từng căn nhà. |

**Điều kiện hoàn thành phiên MVP:** Cả 4 phòng (Ngủ, Khách, Bếp, Tắm) và Hành lang đạt đủ 5 điều kiện hoàn thành, bật dấu ✓ xanh trên cửa → mở Màn Tổng kết so sánh ảnh Trước & Sau kèm lời cảm ơn của Minh và Lan. Game **không có điều kiện thua**.

---

## 3. Luồng trò chơi và vòng lặp

### 3.1. Luồng màn hình tổng thể
`Mở game (Main Menu)` → `Cài đặt` / `Chơi tiếp (Continue)` / `Chơi mới (New Game)` → `Chọn nhân vật (An hoặc Nhi)` → `Bảng Đơn hàng: Căn hộ Minh & Lan` → `Tầng 1: Toàn nhà liền khối (960×540)` ⇄ `Tầng 2: Focus 1 phòng (640×360)` ⇄ `Tầng 3: Cận cảnh tủ/ngăn kéo OCD 2D (360×240)` → khi hoàn thành 4/4 phòng → `Màn Tổng kết (So sánh ảnh Trước & Sau)` → về `Main Menu`.

Từ Tầng 1, Tầng 2 hoặc Tầng 3, phím `Esc` đóng lớp hiện tại quay về lớp ngay bên ngoài; ở Tầng 1, `Esc` mở màn hình Tạm dừng.

### 3.2. Ba tầng vòng lặp chơi
1. **Vòng lặp vi mô (2–5 giây):** Nhặt đồ / khui thùng / dọn rác / mở cánh tủ → xoay hướng phù hợp (`Chuột phải` hoặc `R`) → đặt xuống bề mặt → nghe tiếng ASMR theo chất liệu thật và thấy hiệu ứng nhún nhẹ.
2. **Vòng lặp chính (8–12 phút mỗi phòng):** Điều khiển nhân vật tới cửa phòng, nhấn `E` để phóng to và ẩn tường trước → dọn rác/bụi → gom đồ nhầm phòng vào Khay mang đi (tối đa 6 ô) → khui toàn bộ thùng giấy → sắp xếp đồ lên bàn, kệ, tủ và tường (chỉnh lại các món báo viền đỏ nếu có) → mở từng hộc tủ OCD Tầng 3 sắp xếp đạt chuẩn → đóng tủ thấy dải màu cập nhật ngay ngoài phòng và phòng sáng ấm lên, cửa bật dấu ✓ xanh → thoát ra hành lang mang đồ trong Khay sang phòng tiếp theo.
3. **Vòng lặp phiên chơi (35–50 phút cho Ngôi nhà #1):** Hoàn thành đủ 4/4 phòng và hành lang → xem so sánh ảnh Trước và Sau của cả căn hộ và từng phòng → đọc lời cảm ơn của khách hàng.

### 3.3. Kiểm tra nhanh thời lượng MVP (Sanity Check)
Ước tính nhanh khối lượng thao tác ở Ngôi nhà #1 (cần kiểm chứng lại qua playtest):
- **Tầng 2:** 84 món đồ × ~12–15 giây/món (khui, tìm chỗ, xoay, đặt) ≈ 17–21 phút; 12 điểm rác/bụi ≈ 1 phút; đi lại hành lang trả 10 món nhầm phòng (tối thiểu 2–3 lượt Khay) ≈ 2–3 phút.
- **Tầng 3:** 6 cụm tủ (7 màn khung, 56 món) × ~1,5–2,5 phút/cụm ≈ 10–15 phút.
- **Tổng thời lượng dự kiến:** **30–40 phút** cho một lượt chơi bình tĩnh, phù hợp với phạm vi một Vertical Slice trọn vẹn mà không bị quá ngắn hay gây mệt mỏi.

---

## 4. Hệ thống điều khiển và camera

### 4.1. Bảng điều khiển chi tiết

| Tầng / Ngữ cảnh | Phím / Thao tác | Hành động | Điều kiện kích hoạt | Phản hồi hệ thống |
|---|---|---|---|---|
| Tầng 1 — Toàn nhà | `W / A / S / D` hoặc Mũi tên | Di chuyển nhân vật theo 4 hướng Isometric | Không mở panel chặn hoặc Tạm dừng | Phát hoạt ảnh `Walk` hoặc `CarryWalk` (nếu Khay có đồ) kèm tiếng bước chân nhẹ |
| Tầng 1 — Toàn nhà | `E` | Mở cửa vào Focus phòng / đọc Bảng ghi chú Hành lang | Nhân vật đứng trong vùng tương tác cửa hoặc bảng | Gợi ý `[E] Vào phòng` hiện trên cửa; camera chuyển mượt sang Tầng 2 |
| Tầng 1 & Tầng 2 | `Tab` | Bật/tắt Tờ yêu cầu khách hàng và Checklist tiến độ | Không ở màn Menu | Hiện bảng gọn ghi số thùng còn, số rác còn, số tủ OCD còn và 4 yêu cầu khách |
| Tầng 2 — Focus phòng | `Chuột trái` (nhấn) | Dọn rác / mở thùng rút đồ / mở-đóng cánh tủ Lavabo & ngăn kéo Bếp / mở hộc tủ OCD | Con trỏ trỏ đúng đối tượng hợp lệ và tay không cầm đồ (khi mở tủ OCD) | Phát âm thanh chất liệu tương ứng; rút 1 món ra tay hoặc mở bảng Tầng 3 |
| Tầng 2 — Focus phòng | `Chuột trái` (nhấc / thả) | Nhấc đồ lên, kéo tới bề mặt hợp lệ rồi đặt xuống | Món đồ không bị vật khác đè lên trên | Hiện bóng đặt xanh (hợp lệ) hoặc đỏ (chặn va chạm); thả xuống nhún nhẹ + SFX |
| Tầng 2 — Focus phòng | `Chuột phải` hoặc `R` | Xoay món đồ đang cầm `90°` (4 hướng) | Đang cầm vật phẩm hỗ trợ xoay | Đổi hướng sprite/khối hộp `(W, D)` ngay trên con trỏ + tiếng xoay nhẹ |
| Tầng 2 — Focus phòng | Kéo vào ô Khay mang đi | Cất món nhầm phòng vào Khay mang đi | Đang cầm đồ Tầng 2 và Khay còn chỗ (`< 6` ô) | Đồ thu vào ô Khay, cập nhật số lượng `X/6`; nếu đầy hiện nhắc ngắn |
| Tầng 3 — Cận cảnh OCD | `Chuột trái` (kéo – thả) | Sắp xếp áo, tất, đồ bàn học, sách, bát đĩa, dao nĩa, chai lọ | Đang trong bảng cận cảnh `360×240` | Món đồ bám khay/thanh treo mượt; âm thanh theo chất liệu |
| Tầng 3 — Cận cảnh OCD | `Chuột phải` hoặc `R` | Xoay vật phẩm 2D (nếu hộc tủ cho phép) | Đang cầm vật phẩm ở `OCD_03` hoặc `OCD_05` | Xoay góc `90°` giúp xếp khít ngăn |
| Mọi tầng | `Esc` hoặc nút `[Ra ngoài]` | Tầng 3 → Tầng 2; Tầng 2 → Tầng 1; Tầng 1 → Tạm dừng | Luôn khả dụng | Nếu đang cầm đồ Tầng 2, tự trả món về vị trí trước khi nhấc rồi mới đóng |

### 4.2. Camera 2 nấc và cơ chế chống che khuất
- **Tầng 1 — Toàn nhà liền khối (`960 × 540`):** Camera nhìn bao quát toàn bộ Hành lang và 4 phòng cùng lúc. Hai cạnh bao phía sau nhà dùng tường cao `96 px`; toàn bộ vách ngăn với hành lang và mép mặt trước dùng tường cắt lửng thấp `20 px` trên đế sàn dày `8 px`. Nhờ vậy người chơi đọc được ngay phòng nào còn bừa mà vách ngăn không che mất nội thất bên trong.
- **Tầng 2 — Focus 1 phòng (`640 × 360`):** Khi nhấn `E` trước cửa, camera phóng to mượt (`~0,35 giây`) vừa khít căn phòng đã chọn. Ba phòng còn lại và Hành lang giảm độ sáng (`dim 25%`) để tập trung thị giác, đồng thời hệ thống **tự động ẩn hai cạnh tường cắt lửng mặt trước** (*Cutaway Auto-Hide*). Phòng lúc này mở hoàn toàn theo cấu trúc 2 tường sau như *Unpacking*, giúp kéo thả đồ sát mép trước không bị vướng tường.

---

## 5. Cơ chế Gameplay cốt lõi

### 5.1. Lưới không gian 3D (`RoomGrid3D`) và bề mặt đa tầng
Asset Tầng 2 mới theo [mẫu Warm Oak](02_HuongDan_ThietKe_Asset_Isometric.md) dùng lưới isometric `2:1`, `PPU = 128`. Giữ nguyên khoảng cách trong thế giới Unity khi chuyển từ bộ 64 PPU.
- Ô sàn lớn `128 × 64 px` dùng cho sàn và kiến trúc.
- Ô con đặt đồ `64 × 32 px`. Mỗi bậc độ cao `H = 1` bằng `16 px`.
- **Công thức quy đổi tọa độ màn hình:**
  `worldX = (x - z) * 0.25`
  `worldY = (x + z) * 0.125 + y * 0.125`

Mỗi món đồ cố định trong phòng khai báo nhiều vùng đặt hợp lệ theo độ cao `y` và nhãn bề mặt (19 loại): `Floor`, `Bed`, `DeskTop`, `UpperShelf`, `UnderDesk`, `TVTop`, `TVCubbie`, `CoffeeTableTop`, `CoffeeTableLower`, `SofaSeat`, `KitchenCounter`, `StoveBurner`, `UpperDishShelf`, `UnderSinkCabinet`, `BathtubRim`, `VanityTop`, `ToiletTank`, `WasherTop` và `Wall`.

**Quy tắc xếp chồng và chiều sâu:**
- Cho phép xếp chồng hợp lý theo nhãn bề mặt trên của món đồ (sách chồng sách, đĩa chồng đĩa, hộp board game chồng nhau, cốc đặt trên khay/đế). Chặn xếp chồng vô lý (đồ nặng đè lên cốc, chậu cây, đèn) và chặn đặt đồ vào vùng mở cửa `2×2` ô con.
- Thứ tự vẽ dùng **Topological Depth Sorting** theo khối hộp `(x, y, z, W, D, H)` để vật đặt trước/trên không bao giờ bị xuyên hình qua vật phía sau.

### 5.2. Khui thùng kraft, dọn rác và Khay mang đi (Carry Tray)
- **10 Thùng giấy kraft:** Rải đều 4 phòng (Phòng Ngủ 3 thùng, Phòng Khách 3 thùng, Nhà Bếp 2 thùng, Phòng Tắm 2 thùng — gồm 6 thùng lớn `SYS_01/02` và 4 thùng nhỏ `SYS_03`). Mỗi cú click rút 1 món ra tay; khi rút món cuối cùng, thùng tự gấp gọn và biến mất. Nhịp khui từng thùng đóng vai trò mốc tiến độ tự nhiên mà không cần thanh phần trăm gây áp lực.
- **12 Điểm rác và bụi (`SYS_04`–`SYS_08`):** Gồm giấy vò nhăn (4), vỏ bim bim & lon nước (3), chai nhựa bóp méo (2), cục bụi sàn (2) và vết dấu giày cửa Hành lang (1). Click 1 lần để dọn gọn kèm hiệu ứng nhẹ.
- **Khay mang đi 6 ô:** Chứa tối đa **6 món đồ Tầng 2** để nhân vật bê qua hành lang trả sang phòng khác. Trong Ngôi nhà #1 có **10 món nhầm phòng** — giới hạn 6 ô là chủ ý thiết kế để người chơi không thể gom sạch cả nhà trong một lần, mà phải thực sự đi qua hành lang ít nhất 2 lượt, tạo cảm giác rõ ràng rằng mình đang dọn một ngôi nhà có nhiều phòng nối với nhau.

### 5.3. Hệ thống kiểm lỗi Viền Đỏ (Soft Semantic Validation)
Người chơi được đặt đồ khá tự do trong lúc đang dọn (ví dụ tạm đặt đồ dưới sàn trong khi lấy thêm đồ từ thùng) — trò chơi **không chặn đặt ngay** những vị trí lệch phòng để tránh gây ức chế.

Cơ chế kiểm lỗi mềm chỉ bật lên khi phòng đã **khui hết thùng và dọn sạch rác**:
- Nếu còn món nào nằm sai phòng hợp lệ (ví dụ máy sấy tóc vẫn ở Phòng Ngủ), sai loại bề mặt (giày trên giường, nồi dưới sàn, đồ không treo trên tường) hoặc chưa thỏa yêu cầu riêng của khách hàng, hệ thống làm **nhấp nháy viền đỏ nhẹ** quanh chính các món đó kèm một dòng gợi ý ngắn ở đáy màn hình.
- Riêng nhóm đồ trung tính (chậu cây nhỏ, sách, cốc nước, đồng hồ treo tường) được khai báo **nhiều phòng hoặc nhiều bề mặt hợp lệ** để tôn trọng gu trang trí của người chơi.

### 5.4. Cận cảnh 6 cụm tủ OCD (Tầng 3) và đồng bộ màu trực tiếp
Khi nhìn thấy một cánh tủ hoặc ngăn kéo đang hé mở ở Tầng 2 (không có món nào đang cầm trên tay), người chơi click vào để mở khung 2D phẳng `360 × 240 px`. Nhà #1 có **6 cụm tủ** (gồm **7 màn khung**, do Nhà Bếp tách riêng tủ bát đĩa `OCD_05A` và khay muỗng đũa `OCD_05B`) với tổng cộng **56 món đồ chi tiết**.

Hệ thống `OCDSortValidator` chấm theo 4 nhóm quy tắc thoáng và tự nhiên:
1. **Gom cụm cùng màu liền kề (`OCD_01` Tủ áo):** 8 áo sơ mi góc 3/4 thuộc 4 màu (2 Đỏ đất, 2 Vàng mù tạt, 2 Xanh rêu, 2 Xanh navy). Mọi thứ tự màu đều hợp lệ miễn hai chiếc cùng màu đứng liền nhau.
2. **Ghép đúng cặp đôi (`OCD_02` Ngăn kéo tất):** 8 chiếc tất cùng hướng xuống-trái (4 hoa văn); chỉ cần 2 chiếc cùng mẫu nằm chung 1 ô trong khay `2×2`, không ép ô nào chứa mẫu nào.
3. **Sắp xếp theo thứ tự kích cỡ hoặc màu (`OCD_04` Kệ sách, `OCD_06` Tủ gương):** Chấp nhận **cả tăng dần (trái → phải) lẫn giảm dần (phải → trái)**; riêng `OCD_04` chấp nhận cả xếp theo chiều cao lẫn gom cụm theo 4 màu gáy.
4. **Phân đúng khu vực công năng (`OCD_03` Ngăn bàn học, `OCD_05A/05B` Bếp):** Đưa từng nhóm đồ vào đúng ngăn chia sẵn, đĩa lớn nằm dưới đĩa nhỏ, không để chồng lấn ra ngoài viền ngăn.

**Đồng bộ màu trực tiếp (Dynamic Mini-Color Sync):** Khi đóng `OCD_01` (Tủ quần áo) hoặc `OCD_04` (Kệ sách), thứ tự màu và chiều cao người chơi vừa xếp được ghi nhận và tô trực tiếp lên các sprite trắng `Mini_Shirt_White.png` và `Mini_BookSpine_White.png` nằm bên trong tủ âm tường / kệ sách Isometric ngoài phòng. Điều này nối liền Tầng 3 với Tầng 2 và Tầng 1 thay vì tách thành minigame độc lập.

### 5.5. Điều kiện hoàn thành phòng và 6 tình huống biên

Một phòng bật dấu **✓ xanh** ở cửa Hành lang khi thỏa đồng thời **5 điều kiện**:
1. Đã khui hết toàn bộ thùng kraft thuộc phòng đó.
2. Đã dọn sạch toàn bộ rác/bụi thuộc phòng đó.
3. Toàn bộ vật phẩm đặt trong phòng không còn viền đỏ và thỏa các yêu cầu riêng của khách hàng.
4. Toàn bộ hộc tủ/ngăn kéo OCD trong phòng đã đạt chuẩn.
5. Không còn món nào thuộc phòng đó nằm trong Khay mang đi.

| Tình huống biên (Edge Case) | Cách xử lý chuẩn | Lý do thiết kế |
|---|---|---|
| 1. Nhấc đồ đang bị vật khác đè phía trên | Chặn nhấc, rung nhẹ món trên cùng kèm âm gõ nhỏ | Tránh hiện tượng đồ lơ lửng giữa không trung và giúp người chơi biết cần nhấc món trên trước |
| 2. Nhấn `Esc` khi tay đang cầm đồ Tầng 2 | Tự trả món đồ về đúng tọa độ trước khi nhấc rồi mới thoát phòng | Đảm bảo không bao giờ mất đồ hoặc làm kẹt trạng thái con trỏ |
| 3. Khay mang đi đã đủ `6/6` ô | Chặn nhét thêm, nháy nhẹ viền khay và hiện nhắc mang trả phòng khác | Giữ đúng giới hạn 6 ô mà không làm biến mất món đang cầm |
| 4. Đặt đồ chắn vùng mở cửa (`2×2` trước cửa) | Hiển thị bóng đỏ chặn đặt | Bảo vệ lối đi của nhân vật ở Tầng 1 và giữ cảm giác sinh hoạt thực tế |
| 5. Click vào hộc tủ OCD khi tay đang cầm đồ Tầng 2 | Bỏ qua thao tác mở tủ Tầng 3 | Tránh mở chồng giao diện và làm mất ngữ cảnh món đang cầm |
| 6. Xếp áo ngược thứ tự màu hoặc sách giảm dần ở Tầng 3 | Chấp nhận hợp lệ | Tôn trọng thói quen thẩm mỹ cá nhân (trái-sang-phải hay phải-sang-trái đều gọn gàng) |

---

## 6. Cốt truyện, nhân vật và hồ sơ khách hàng

### 6.1. Cách kể chuyện qua môi trường
BeOCD không dùng cắt cảnh dài hay hội thoại rườm rà. Câu chuyện của khách hàng hiện ra tự nhiên qua đồ đạc trong thùng: đôi bốt da bị thất lạc mỗi phòng một chiếc, tấm bằng tốt nghiệp còn nằm trong thùng, chiếc máy console kèm 2 tay cầm, gấu bông lợn hồng, thảm yoga và khung ảnh cưới. Mục tiêu là để người chơi vừa dọn vừa tự ghép nên tính cách và nhịp sống của chủ nhà.

### 6.2. Nhân vật người chơi: An và Nhi
Người chơi chọn **An (Nam)** hoặc **Nhi (Nữ)** khi bắt đầu ván mới. Lựa chọn hoàn toàn mang tính thẩm mỹ, không thay đổi chỉ số hay lối chơi.
- **Tạo hình chung:** Tỷ lệ khoảng 2,5 đầu hòa hợp với đồ nội thất đời thực. Đồng phục dịch vụ BeOCD gồm áo sơ mi trắng ngà xắn tay, tạp dề vải canvas xanh rêu trầm (`#54624C`) có túi trước và dây chéo sau lưng, quần jean xám than (`#3A3C42`) và giày sneaker nâu đậm.
- **An:** Tóc nâu hạt dẻ cắt gọn.
- **Nhi:** Tóc nâu hạt dẻ búi cao buộc dây cam đất.
- Cả hai nhân vật có đủ 4 hướng Isometric (Đông-Nam, Tây-Nam, Đông-Bắc, Tây-Bắc) cho 3 trạng thái: Đứng (`Idle`), Đi bộ (`Walk`) và Bê khay đồ (`CarryWalk`).

### 6.3. Khách hàng #1 (MVP): Căn hộ của vợ chồng Minh và Lan
- **Bối cảnh:** Minh là lập trình viên thích chơi game console và board game; Lan là họa sĩ thiết kế yêu thích yoga, đọc sách, trồng cây trong nhà và sưu tầm gốm sứ. Cả hai vừa chuyển về căn hộ 4 phòng nhưng bận tăng ca suốt tuần nên toàn bộ 10 thùng đồ còn nguyên, nhiều món bị để lẫn phòng (chiếc bốt da của Minh, bộ skincare của Lan, cốc uống nước, gối ngủ) và 6 cụm tủ đều đang để hé.
- **Tờ giấy nhắn dán ở Bảng ghi chú Hành lang:**
  > *"Cảm ơn nhóm BeOCD! Tụi mình mới chuyển nhà mà tăng ca cả tuần nên 10 thùng đồ vẫn còn nguyên và bày lung tung khắp 4 phòng. Nhờ bạn dọn rác, khui hết thùng, gom mấy món để nhầm phòng (hình như chiếc bốt của mình và khay skincare của Lan bị lạc sang phòng khác) về đúng chỗ, rồi sắp lại giúp cả 6 tủ đang mở hé nhé.*
  > *Nhắn riêng: đặt giúp Laptop và Bàn phím lên bàn làm việc, treo Bằng đại học ở Phòng Ngủ, xếp máy Console cùng 2 tay cầm vào hộc kệ TV Phòng Khách, và đặt Khung ảnh cưới ở vị trí dễ nhìn nhất."*
- **4 yêu cầu cụ thể (được kiểm tra khi chấm hoàn thành phòng):**
  1. `IT_02` (Laptop) và `IT_04` (Bàn phím cơ & Chuột) đặt trên mặt Bàn học Phòng Ngủ (`DeskTop`).
  2. `IT_14` (Bằng tốt nghiệp đóng khung) treo trên tường Phòng Ngủ (`Wall`).
  3. `IT_19` (Máy Console & 2 Tay cầm) đặt trong hộc dưới Kệ TV Phòng Khách (`TVCubbie`).
  4. `IT_31` (Khung ảnh cưới Minh & Lan) đặt trên mặt Kệ TV hoặc Kệ sách Phòng Khách (`TVTop` / `UpperShelf`).

---

## 7. Thiết kế màn chơi: Ngôi nhà #1 liền khối

### 7.1. Bố cục mặt bằng tổng thể
Ngôi nhà #1 là một khối liền mạch xoay quanh **Hành lang trung tâm (`8 × 2` ô)** nối thẳng cửa của 4 phòng:
- Phía sau bên trái: **Phòng Ngủ (`6 × 6` ô)**
- Phía sau bên phải: **Nhà Bếp (`6 × 5` ô)**
- Phía trước bên trái: **Phòng Khách (`7 × 5` ô)**
- Phía trước bên phải: **Phòng Tắm (`4 × 5` ô)**

Toàn bộ nội thất cao (Tủ áo âm tường, Bàn học có kệ hutch 2 tầng, Kệ sách 4 tầng, Tủ lạnh, Tủ bếp trên, Kệ TV, Tủ gương, Vách kính tắm) đều kê sát 2 vách sau của từng phòng; đồ thấp (Giường, Sofa, Bàn trà, Bàn ăn, Bồn tắm) đặt phía giữa để giữ tầm nhìn thông thoáng ở cả Tầng 1 và Tầng 2.

### 7.2. Bảng tổng hợp 5 khu vực Ngôi nhà #1

> **Phòng ngủ Warm Oak trong FG_BeOCD** dùng [danh sách 36 món](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json) gồm 22 món từ ba thùng, 11 món có sẵn và 3 món chuyển về. 26 món cận cảnh tính riêng. Bảng ngân sách MVP dưới đây và §8.1 vẫn ghi số lượng theo manifest cũ (24 món phòng ngủ, 84 món toàn nhà). Khi dựng phòng ngủ mới, dùng danh sách Warm Oak. Demo cho [kéo thả tự do cả 36 món](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/PlayCheck.md) trên bề mặt phù hợp, kể cả hai ngăn kéo tủ áo và bốn ngăn kéo bàn. Đáy bắt lưới 8×4 bên trong ô 128×64. Kiểm tra mép và thể tích khi thả. Cho phép che khuất nhau trên màn hình. Ghế kéo được trên sàn và khay bàn phím có thể trượt.

| Khu vực | Kích thước (`64×32`) | Nội thất cố định | Mật độ Tầng 2 (theo Manifest) | Cụm tủ OCD (Tầng 3) |
|---|---|---|---|---|
| **Hành lang** | `8 × 2` ô | Cửa chính, Thảm chùi chân, Bảng ghi chú, Kệ giày nhỏ | 1 món (`IT_00` Ô dù) + 1 vết bụi cửa (`SYS_08`) | Không |
| **1. Phòng Ngủ** | `6 × 6` ô | Giường gỗ óc chó, Tủ đầu giường, Bàn học kệ hutch 2 tầng, Ghế xoay, Tủ áo cửa trượt âm tường | 3 thùng kraft (2 lớn, 1 nhỏ) · **18 mã / 24 món** + 3 rác/bụi | `OCD_01` Tủ áo (8)<br>`OCD_02` Ngăn tất (8)<br>`OCD_03` Ngăn bàn học (10) |
| **2. Phòng Khách** | `7 × 5` ô | Kệ TV có hộc dưới + TV, Sofa vải denim, Bàn trà 2 tầng, Kệ sách 4 tầng, Bàn góc | 3 thùng kraft (2 lớn, 1 nhỏ) · **17 mã / 26 món** + 3 rác/bụi | `OCD_04` Kệ sách (8) |
| **3. Nhà Bếp** | `6 × 5` ô | Hệ tủ bếp (bếp từ, lò nướng, bồn rửa, máy rửa bát, ngăn kéo rút), Tủ bát trên, Tủ lạnh, Bàn ăn + 2 ghế | 2 thùng kraft (1 lớn, 1 nhỏ) · **15 mã / 20 món** + 3 rác/bụi | `OCD_05A` Tủ bát đĩa (8)<br>`OCD_05B` Khay muỗng đũa (8) |
| **4. Phòng Tắm** | `4 × 5` ô | Bồn tắm + vòi sen & vách kính, Bồn cầu, Tủ Lavabo mở cánh dưới, Máy giặt cửa trước, Tủ gương | 2 thùng kraft (1 lớn, 1 nhỏ) · **10 mã / 13 món** + 2 rác/bụi | `OCD_06` Tủ gương (6) |
| **Tổng cộng** | — | — | **10 thùng · 61 mã / 84 món · 12 rác/bụi** | **6 cụm (7 khung) · 56 món** |

*Tổng vật thể tương tác trong Ngôi nhà #1: `84 + 10 + 12 + 56 = 162` vật thể (khớp 100% với `Items_3D_Manifest.json` và `CloseUp_OCD_Manifest.json`).*

---

## 8. Danh mục đối tượng và dữ liệu màn chơi

### 8.1. Danh sách 61 mã / 84 món đồ Tầng 2 (`Items_3D`)

#### Phòng Ngủ (`IT_01` – `IT_18` · 18 mã / 24 món)
| Mã | Tên món đồ | SL | Hộp 3D `(W×D×H)` | Vị trí đặt hợp lệ | Trạng thái khởi đầu |
|---|---|---:|---|---|---|
| `IT_01` | Gối ngủ xanh chàm | 2 | `2×1×1` | Đầu Giường | 1 sàn Ngủ, 1 **nhầm ở Phòng Khách** |
| `IT_02` | Laptop làm việc | 1 | `2×2×1` | Mặt Bàn học *(Yêu cầu khách)* | Thùng Ngủ #1 |
| `IT_03` | Cây PC & Màn hình | 1 | `2×2×2` | Mặt Bàn học / Kệ gầm bàn | Sàn trước tủ Ngủ |
| `IT_04` | Bàn phím cơ & Chuột | 1 | `2×1×1` | Mặt Bàn học *(Yêu cầu khách)* | Thùng Ngủ #1 |
| `IT_05` | Tai nghe phòng thu | 1 | `1×1×1` | Bàn học / Kệ TV | **Nhầm trên Bàn ăn Nhà Bếp** |
| `IT_06` | Đèn bàn kẹp kim loại | 1 | `1×1×2` | Bàn học / Tủ đầu giường | Thùng Ngủ #1 |
| `IT_07` | Đồng hồ báo thức | 1 | `1×1×1` | Tủ đầu giường / Kệ hutch | Sàn cạnh giường |
| `IT_08` | Gấu bông lợn hồng | 1 | `1×1×2` | Trên Giường / Kệ hutch | Sàn gần cửa Ngủ |
| `IT_09` | Thảm tập Yoga cuộn | 1 | `2×1×1` | Kệ hutch / Góc sàn Ngủ | Vứt ngang giữa sàn |
| `IT_10` | Cặp tạ tay xanh lá | 1 | `1×1×1` | Gầm bàn học / Góc sàn | Thùng Ngủ #2 |
| `IT_11` | Túi đeo chéo canvas | 1 | `1×1×2` | Cạnh bàn học / Móc tường | Sàn Ngủ |
| `IT_12` | Bốt da đỏ (1 chiếc) | 2 | `1×1×1` | Xếp đôi trước tủ áo / Kệ giày | 1 chiếc ở Ngủ, 1 **nhầm ở Phòng Khách** |
| `IT_13` | Chồng quần áo gấp | 3 | `2×1×1` | Kệ hutch / Ngăn tủ áo | 2 trong Thùng Ngủ #2, 1 sàn Ngủ |
| `IT_14` | Bằng tốt nghiệp khung | 1 | `2×1×2` | Treo tường Ngủ *(Yêu cầu khách)* | Thùng Ngủ #3 |
| `IT_15` | Ống bút & Kéo | 1 | `1×1×1` | Mặt Bàn học | Thùng Ngủ #1 |
| `IT_16` | Chồng sách vở học tập | 3 | `1×1×1` | Kệ hutch / Tủ đầu giường / Kệ sách | 2 trong Thùng Ngủ #3, 1 sàn Ngủ |
| `IT_17` | Mũ lưỡi trai & Hộp | 1 | `1×1×1` | Kệ hutch / Nóc tủ đầu giường | Thùng Ngủ #2 |
| `IT_18` | Giỏ đựng đồ giặt | 1 | `2×2×2` | Góc phòng Ngủ hoặc Phòng Tắm | Sàn Ngủ cạnh giường |

#### Phòng Khách & Hành lang (`IT_00`, `IT_19` – `IT_35` · 18 mã / 27 món)
| Mã | Tên món đồ | SL | Hộp 3D `(W×D×H)` | Vị trí đặt hợp lệ | Trạng thái khởi đầu |
|---|---|---:|---|---|---|
| `IT_00` | Ô dù gập Hành lang | 1 | `1×1×2` | Góc cửa chính Hành lang / Ống ô | Sàn cạnh cửa chính |
| `IT_19` | Máy Console & 2 Tay cầm | 1 | `2×2×1` | Hộc dưới Kệ TV *(Yêu cầu khách)* | Thùng Khách #1 |
| `IT_20` | Chồng hộp đĩa game/DVD | 2 | `1×1×2` | Hộc Kệ TV / Kệ sách | Thùng Khách #1 |
| `IT_21` | Bộ sách bìa cứng dựng | 3 | `2×1×2` | Kệ sách 4 tầng / Bàn góc | 2 Thùng Khách #2, 1 sàn Khách |
| `IT_22` | Sách mở & Sổ lò xo | 1 | `2×1×1` | Mặt Bàn trà / Bàn học | Đặt xéo trên Bàn trà |
| `IT_23` | Chồng hộp Board Game | 2 | `2×2×2` | Kệ gầm Bàn trà / Kệ sách dưới | 1 sàn Khách, 1 Thùng Khách #2 |
| `IT_24` | Chăn dệt thổ cẩm gấp | 1 | `2×1×1` | Trên Sofa / Góc giường | Sàn trước Sofa |
| `IT_25` | Gối tựa Sofa đất nung | 2 | `1×1×1` | Hai đầu Sofa denim | 1 sàn Khách, 1 **nhầm ở Phòng Ngủ** |
| `IT_26` | Điều khiển TV | 1 | `1×1×1` | Mặt Bàn trà / Mặt Kệ TV | Sàn cạnh Sofa |
| `IT_27` | Loa Bluetooth xanh-gỗ | 1 | `1×1×1` | Mặt Kệ TV / Bàn góc / Kệ sách | Thùng Khách #1 |
| `IT_28` | Chậu trầu bà rủ | 3 | `1×1×2` | Nóc Kệ sách, Bàn góc, Bệ cửa sổ | 2 Thùng Khách #3, 1 **nhầm Thùng Bếp #2** |
| `IT_29` | Mô hình khủng long | 2 | `1×1×1` | Mặt Kệ TV / Kệ sách / Bàn học | Thùng Khách #3 |
| `IT_30` | Tranh nghệ thuật khung | 2 | `2×1×3` | Treo tường gạch trần / Tường Khách | Thùng Khách #3 |
| `IT_31` | Khung ảnh Minh–Lan | 1 | `1×1×2` | Kệ TV / Kệ sách *(Yêu cầu khách)* | Thùng Khách #1 |
| `IT_32` | Ống mây đựng ô dù | 1 | `1×1×3` | Góc cửa Khách / Hành lang | Sàn Khách |
| `IT_33` | Hộp khăn giấy gỗ | 1 | `1×1×1` | Mặt Bàn trà / Bàn ăn | Sàn Khách |
| `IT_34` | Bộ bình trà & chén | 1 | `1×1×1` | Mặt Bàn trà / Bàn ăn | Thùng Khách #2 |
| `IT_35` | Đồng hồ treo tường | 1 | `2×1×2` | Treo tường Khách / Bếp | Thùng Khách #3 |

#### Nhà Bếp (`IT_36` – `IT_50` · 15 mã / 20 món)
| Mã | Tên món đồ | SL | Hộp 3D `(W×D×H)` | Vị trí đặt hợp lệ | Trạng thái khởi đầu |
|---|---|---:|---|---|---|
| `IT_36` | Lò vi sóng đen-inox | 1 | `2×2×2` | Mặt Kệ bếp / Nóc tủ lạnh | Thùng Bếp #1 |
| `IT_37` | Máy nướng bánh mì | 1 | `1×1×1` | Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_38` | Ấm đun siêu tốc inox | 1 | `1×1×2` | Mặt Kệ bếp | Sàn Bếp |
| `IT_39` | Cuộn giấy ăn đế gỗ | 1 | `1×1×2` | Mặt Kệ bếp / Bàn ăn | Thùng Bếp #1 |
| `IT_40` | Nồi gang đất nung | 1 | `2×2×2` | Bếp từ / Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_41` | Chảo chống dính gỗ | 1 | `2×2×1` | Bếp từ / Mặt Kệ bếp | Sàn Bếp |
| `IT_42` | Chồng đĩa sứ xanh | 2 | `2×2×1` | Tủ bát trên / Mặt Kệ bếp | Thùng Bếp #2 |
| `IT_43` | Chồng bát men lam | 2 | `1×1×2` | Tủ bát trên / Mặt Kệ bếp | Thùng Bếp #2 |
| `IT_44` | Cốc gốm & Ly nước | 3 | `1×1×2` | Tủ bát trên / Bàn ăn / Bàn học | 1 ở Bếp, 1 **nhầm Ngủ**, 1 **nhầm Khách** |
| `IT_45` | Muối tiêu & Dầu ô-liu | 1 | `1×1×2` | Mặt Kệ bếp cạnh bếp từ | Thùng Bếp #2 |
| `IT_46` | Thớt gỗ & Đế dao | 1 | `2×1×2` | Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_47` | Nước rửa bát & Bọt | 1 | `1×1×1` | Cạnh Bồn rửa inox | Sàn Bếp |
| `IT_48` | Ngũ cốc, Trà, Cà phê | 2 | `1×1×2` | Tủ bếp trên / Mặt Kệ bếp | Thùng Bếp #2 |
| `IT_49` | Thùng rác đạp chân | 1 | `1×1×2` | Sàn cạnh Kệ bếp | Sàn giữa Bếp |
| `IT_50` | Bát hoa quả tươi | 1 | `2×2×1` | Giữa Bàn ăn / Mặt Kệ bếp | Đặt sẵn trên Bàn ăn |

#### Phòng Tắm (`IT_51` – `IT_60` · 10 mã / 13 món) và Hệ thống (`SYS_01` – `SYS_08`)
| Mã | Tên món đồ | SL | Hộp 3D `(W×D×H)` | Vị trí đặt hợp lệ | Trạng thái khởi đầu |
|---|---|---:|---|---|---|
| `IT_51` | Cuộn giấy VS đơn | 2 | `1×1×1` | Giá giấy VS / Nóc két bồn cầu | Thùng Tắm #1 |
| `IT_52` | Chồng 3 cuộn giấy VS | 1 | `1×1×2` | Trong tủ gầm Lavabo / Cạnh bồn cầu | Thùng Tắm #1 |
| `IT_53` | Khăn tắm xanh treo | 1 | `2×1×2` | Thanh treo tường cạnh Lavabo | Thùng Tắm #2 |
| `IT_54` | Chồng khăn cotton gấp | 2 | `2×1×1` | Nóc Máy giặt / Tủ gầm Lavabo | 1 Thùng Tắm #2, 1 **nhầm ở Phòng Ngủ** |
| `IT_55` | Cốc bàn chải & Kem | 1 | `1×1×2` | Mặt Lavabo | Sàn Tắm |
| `IT_56` | Cặp dầu gội & dầu xả | 1 | `1×1×2` | Thành Bồn tắm | Sàn Tắm |
| `IT_57` | Khay xà phòng & Kem | 1 | `1×1×2` | Mặt Lavabo / Thành Bồn tắm | **Nhầm trên Bàn trà Phòng Khách** |
| `IT_58` | Tẩy rửa & Nước giặt | 2 | `1×1×2` | Trong tủ gầm Lavabo / Cạnh Máy giặt | Sàn Tắm |
| `IT_59` | Thảm chân phòng tắm | 1 | `2×1×1` | Sàn trước Bồn tắm / Trước Lavabo | Thùng Tắm #2 |
| `IT_60` | Máy sấy & Lược tóc | 1 | `1×1×1` | Mặt Lavabo / Trong tủ Lavabo | **Nhầm trên Bàn học Phòng Ngủ** |
| `SYS_01–03` | Thùng kraft lớn (6) & nhỏ (4) | 10 | `2×2×2` / `1×1×1` | Khui hết để thùng tự biến mất | Rải đều 4 phòng (3-3-2-2) |
| `SYS_04–08` | Rác, vỏ lon, chai nhựa, bụi sàn | 12 | `1×1×1` | Dọn sạch toàn bộ | Rải 4 phòng (3-3-3-2) & 1 ở Hành lang |

### 8.2. Bản đồ 10 món nhầm phòng
| # | Mã | Món đồ | Xuất phát | Phòng đích | Chi tiết kể chuyện |
|---:|---|---|---|---|---|
| 1 | `IT_01` | Gối ngủ xanh chàm (#2) | Phòng Khách | Phòng Ngủ | Bỏ quên khi ngủ gật trên sofa lúc dọn nhà |
| 2 | `IT_12` | Bốt da đỏ (chiếc #2) | Phòng Khách | Phòng Ngủ | Ghép đôi lại với chiếc #1 ở Phòng Ngủ |
| 3 | `IT_05` | Tai nghe phòng thu | Bàn ăn Nhà Bếp | Phòng Ngủ | Minh đeo nghe nhạc lúc khui đồ bếp rồi bỏ quên |
| 4 | `IT_25` | Gối tựa Sofa đất nung (#2) | Phòng Ngủ | Phòng Khách | Trả về đủ cặp cân xứng hai đầu sofa |
| 5 | `IT_28` | Chậu trầu bà rủ (#3) | Thùng Bếp #2 | Phòng Khách | Đóng nhầm thùng khi chuyển nhà |
| 6 | `IT_44` | Cốc gốm & Ly nước (#2) | Phòng Ngủ | Nhà Bếp | Cốc uống nước đêm đặt trên bàn học |
| 7 | `IT_44` | Cốc gốm & Ly nước (#3) | Phòng Khách | Nhà Bếp | Ly nước trên bàn trà |
| 8 | `IT_54` | Chồng khăn cotton gấp (#2) | Phòng Ngủ | Phòng Tắm | Gấp xong để quên trong phòng ngủ |
| 9 | `IT_57` | Khay xà phòng & skincare | Bàn trà Khách | Phòng Tắm | Lan để tạm hộp đồ dưỡng da khi mới dọn |
| 10 | `IT_60` | Máy sấy & Lược tóc | Bàn học Ngủ | Phòng Tắm | Sấy tóc xong đặt tạm trên bàn học |

### 8.3. Đặc tả 6 cụm tủ OCD Tầng 3 (`360 × 240 px` · 56 món)

| Mã tủ | Phòng | Số món | Thành phần chi tiết (theo `CloseUp_OCD_Manifest.json`) | Quy tắc chấm đạt chuẩn & Đồng bộ |
|---|---|---:|---|---|
| `OCD_01` | Phòng Ngủ | 8 | 8 áo sơ mi góc 3/4 (`SH_01`–`SH_08`, cao `148 px`): 2 Đỏ đất, 2 Vàng mù tạt, 2 Xanh rêu, 2 Xanh navy | Hai chiếc cùng màu treo liền kề nhau (không ép thứ tự 4 màu) → đồng bộ màu lên 8 áo mini trong tủ âm tường |
| `OCD_02` | Phòng Ngủ | 8 | 8 chiếc tất đơn cùng chiều xuống-trái (`SK_01`–`SK_08`, cao `64 px`): 4 cặp hoa văn | Ghép đúng 2 chiếc cùng mẫu vào cùng 1 ô trong 4 ô khay `2×2` → đóng ngăn kéo tất |
| `OCD_03` | Phòng Ngủ | 10 | 4 bút (`DK_01`–`04`), thước gỗ (`DK_05`), 2 vở (`DK_06`–`07`), tẩy, kéo, dây cáp USB (`DK_08`–`10`) | Chia đúng 3 khu ngăn kéo (vở bên trái, phụ kiện trên phải, bút & thước dưới phải), không chồng đè |
| `OCD_04` | Phòng Khách | 8 | 8 cuốn sách (`BK_01`–`BK_08`), 4 cỡ cao `66 / 86 / 106 / 126 px` × 4 tông màu gáy | Xếp theo chiều cao (tăng hoặc giảm dần) **hoặc** gom cụm theo 4 màu → đồng bộ lên kệ sách ngoài phòng |
| `OCD_05A` | Nhà Bếp | 8 | Tủ bát đĩa 2 tầng: 2 đĩa lớn, 2 đĩa nhỏ, 2 bát men lam, 2 cốc mèo (`DS_01`–`DS_08`) | Tầng dưới xếp đĩa (lớn cạnh nhỏ gọn gàng), tầng trên xếp bát và cốc tách nhóm riêng |
| `OCD_05B` | Nhà Bếp | 8 | Khay 4 rãnh: 2 muỗng, 2 nĩa, 2 đôi đũa, 1 dao bếp, 1 vá gỗ (`CT_01`–`CT_08`) | Phân đúng 4 rãnh theo nhóm (muỗng, nĩa, đũa, dao & vá) → đóng ngăn kéo bếp ngoài phòng |
| `OCD_06` | Phòng Tắm | 6 | 4 chai lọ 4 cỡ (`48 / 64 / 80 / 96 px`), cốc bàn chải, hộp & tuýp kem đánh răng (`BT_01`–`BT_06`) | 4 chai xếp theo thứ tự chiều cao trên kệ kính trên (tăng hoặc giảm); cốc và kem ở ngăn dưới → đóng cánh tủ gương |

---

## 9. Giao diện người dùng và trải nghiệm (UI/UX)

### 9.1. Nguyên tắc thiết kế giao diện
- **Tối giản để nhường không gian cho căn nhà:** Không có thanh điểm số, không đồng hồ đếm ngược, không bảng chỉ số chồng chéo.
- **Đọc được ngay lý do:** Khi một món đồ bật viền đỏ hoặc không đặt được, giao diện luôn kèm biểu tượng và dòng giải thích ngắn gọn (không dùng màu sắc làm tín hiệu duy nhất).
- **Nhất quán chất liệu:** Panel giao diện lấy cảm hứng từ sổ tay giấy kem (`#FAF7F2`), viền gỗ óc chó (`#624A38`), nút nhấn màu xanh tạp dề (`#54624C`) và màu cảnh báo đất nung (`#B05244`).

### 9.2. Các màn hình chính

| Màn hình | Thành phần chính | Tương tác & chuyển tiếp |
|---|---|---|
| **Main Menu** | Logo BeOCD trên nền Ngôi nhà #1 dịu nhẹ; 4 nút: `Chơi tiếp` (ẩn nếu chưa có save), `Chơi mới`, `Cài đặt`, `Thoát`. | Chuột chọn nút; `Chơi mới` hiện hộp xác nhận nếu đã có bản lưu. |
| **Chọn nhân vật** | Thẻ chọn An (Nam) và Nhi (Nữ) kèm xem trước hoạt ảnh đi bộ 4 hướng; nút `Bắt đầu đơn hàng`. | Click chọn thẻ → xác nhận → sang Bảng Đơn hàng. |
| **Bảng Đơn hàng** | Tờ giấy dán tường ghi lời nhắn của Minh & Lan + 4 yêu cầu cụ thể + nút `Bắt đầu dọn`. | Có thể mở xem lại bất kỳ lúc nào qua phím `Tab` hoặc tương tác bảng Hành lang. |
| **Tạm dừng (`Esc`)** | `Tiếp tục`, `Lưu ngay`, `Cài đặt`, `Về Main Menu` (kèm xác nhận). | Dừng toàn bộ tương tác gameplay; giữ nguyên vị trí nhân vật. |
| **Cài đặt** | 2 nhóm gọn: *Hiển thị* (Fullscreen/Windowed, Độ phân giải mặc định `1920×1080`, V-Sync) và *Âm thanh* (Master, Nhạc nền, SFX ASMR). | Lưu tách riêng khỏi save tiến trình (dùng `PlayerPrefs` hoặc `settings.json`). |
| **Tổng kết Trước–Sau** | Thanh trượt so sánh ảnh Trước khi dọn và Sau khi dọn của toàn nhà và từng phòng; lời cảm ơn của Minh & Lan; nút `Ngắm nhà tự do` hoặc `Về Main Menu`. | Tự kích hoạt khi hoàn thành 4/4 phòng và hành lang. |

### 9.3. Bố cục HUD trong gameplay

| Thành phần HUD | Vị trí | Nội dung hiển thị | Điều kiện xuất hiện |
|---|---|---|---|
| **Thanh công cụ trái trên** | Góc trên-trái | 3 nút gọn: `Checklist [Tab]`, `Mặt bằng (Floorplan)`, `Ảnh Trước–Sau` (mở khóa dần theo phòng xong) | Hiện ở Tầng 1 và Tầng 2 |
| **Thanh hệ thống phải trên** | Góc trên-phải | Nút `Cài đặt` và nút `Ra ngoài [Esc]` (khi đang ở Tầng 2 hoặc Tầng 3) | Luôn hiện trong gameplay |
| **Khay mang đi (6 ô)** | Cạnh phải màn hình | 6 ô gỗ óc chó chứa thumbnail đồ mang theo, bộ đếm `X/6` | Hiện đầy đủ ở Tầng 2; thu gọn thành huy hiệu số lượng cạnh nhân vật ở Tầng 1 |
| **Gợi ý thao tác ngắn** | Đáy màn hình | Ví dụ: `[Chuột phải / R] Xoay đồ`, `[E] Vào Phòng Ngủ`, `Còn 2 món chưa đúng vị trí` | Chỉ hiện theo ngữ cảnh, tự mờ sau 2,5 giây |
| **Nhãn tiến độ tủ OCD** | Góc trên khung `360×240` | Tên tủ và biểu tượng trạng thái (đang xếp / đã gọn ✓) | Chỉ hiện ở Tầng 3 |

### 9.4. Bảng phản hồi trạng thái

| Tình huống | Phản hồi hình ảnh | Phản hồi âm thanh |
|---|---|---|
| Đặt đồ hợp lệ (Tầng 2) | Món đồ nhún nhẹ (`squash & stretch` 0,12 giây), bụi nhỏ dưới đáy | SFX theo 1 trong 6 nhóm chất liệu |
| Đặt đồ vướng va chạm | Bóng đặt chuyển đỏ, rung ngang nhẹ 0,15 giây | Âm gõ gỗ trầm ngắn |
| Khui thùng hết món cuối | Nắp thùng khép lại, thu nhỏ biến mất kèm bụi giấy kraft | Tiếng gấp bìa các-tông |
| Phòng còn món sai vị trí | Nhấp nháy viền đỏ mềm quanh các món lỗi + nhắc ngắn ở đáy | Âm báo nhẹ trầm (không gây giật mình) |
| Hoàn thành 1 tủ OCD Tầng 3 | Viền khung sáng vàng ấm ngắn, huy hiệu ✓ xanh hiện lên | Tiếng *ting* gốm/chuông dịu |
| Hoàn thành 1 phòng | Đèn phòng tăng độ sáng nắng ấm, dấu ✓ xanh bật trên cửa Hành lang | Hợp âm guitar/piano ấm ngắn |

---

## 10. Mỹ thuật, ánh sáng và âm thanh

### 10.1. Định hướng mỹ thuật và quy chuẩn tài nguyên
Toàn bộ hình ảnh dùng phong cách **2D Pixel Art đổ bóng phẳng (Flat-Shaded)** với **viền Sel-Out** (viền 1 px cùng họ màu đậm hơn chất liệu 1–2 bậc). Không dùng đen tuyền `#000000`, không dùng viền mờ bán trong suốt (*anti-aliasing*) và không dùng tỷ lệ chibi hoạt hình.

Ánh sáng đi từ trên trái xuống dưới phải. Đặt bóng tiếp xúc dưới chân đồ vật và tối nhẹ ở góc tường. Dùng [hướng dẫn Warm Oak](02_HuongDan_ThietKe_Asset_Isometric.md) cho nét vẽ, bảng màu, nguồn tham khảo, pivot và các trạng thái cửa của mọi phòng mới. [Phòng ngủ mẫu ở 1×](../FG_BeOCD/ArtPreviews/WarmOak36/02_Open.png) là mốc so hình.

Bảng sau ghi riêng **244 sprite của bộ cũ** trong `Assets/_Game/Sprites/` để tra cứu khi bảo trì.

| Nhóm tài nguyên (`Assets/_Game/Sprites/`) | Số file | Quy chuẩn kỹ thuật (`AssetManifest_BeOCD.json`) |
|---|---:|---|
| `Rooms/` | 10 PNG | Bản đồ tổng `1536×864 px` + 4 phòng Zoom Focus 2-Tường Mở (mỗi ảnh có bản nền lưới và bản RGBA trong suốt) |
| `Characters/` | 100 PNG | An & Nhi `48×64 px/frame`, `Pivot = (0.5, 0.0625)` tại chân `y = 60`, Sheet `4×6` (`192×384`), Sheet `4×12` đủ 4 hướng (`192×768`) và 96 frame lẻ |
| `Items_3D/` | 69 PNG | 61 mã đồ đời thực + 3 trạng thái thùng kraft + 5 mẫu rác/bụi; chuẩn sub-grid `32×16 px`, bước cao `8 px`, `Pivot = (0.5, 0.125)` |
| `CloseUp_OCD/` | 65 PNG | 7 nền tủ `360×240 px` + 56 món chi tiết (áo treo 3/4 cao `148 px`, tất cùng chiều `64 px`, sách `66/86/106/126 px`, chai lọ `48/64/80/96 px`) + 2 sprite trắng đồng bộ màu |

### 10.2. Bảng màu chuẩn Ngôi nhà #1

Các màu dưới đây định hướng từng khu vực trong GDD. Khi sản xuất, dùng các dải màu sáng, trung gian và tối đo từ [bộ Warm Oak](02_HuongDan_ThietKe_Asset_Isometric.md) cho vật liệu dùng chung.
- **Hành lang:** Sàn gỗ sồi ấm `#926948` · Tường taupe `#C6B69E`
- **Phòng Ngủ:** Thảm than chì ấm `#4C4A4E` · Tường taupe `#C6B69E` · Gỗ óc chó `#624A38` · Chăn chàm `#404C66`
- **Phòng Khách:** Sàn gỗ óc chó `#624A38` · Tường gạch trần `#A86246` · Sofa vải denim `#527294`
- **Nhà Bếp:** Sàn gỗ sồi mật ong `#B68C62` · Tường trắng ngà `#EAECEE` · Gạch ốp đá đen `#3E4044`
- **Phòng Tắm:** Sàn đá đen mờ `#3E4044` · Tường gạch xanh xám `#CBD6DF` · Sứ trắng `#EEF4F8` · Kính tắm `#7EA49A`
- **Điểm nhấn vật liệu:** Bìa kraft `#C29466` / `#9A724E` · Đất nung `#B05244` · Vàng mù tạt `#CC9C4A` · Rêu trầm `#6C7C60` · Tạp dề BeOCD `#54624C`

### 10.3. Ánh sáng URP 2D và hiệu ứng thị giác
- **Chuyển sắc độ theo tiến độ phòng:** Phòng khi chưa dọn giữ cường độ ánh sáng khoảng `88%` (trầm nhẹ, nhiều bóng góc). Khi phòng hoàn thành, đèn và tia nắng xiên qua cửa sổ tăng lên `100%` với sắc vàng ấm dịu, tạo phần thưởng thị giác rõ ràng khi người chơi thu nhỏ ra Tầng 1.
- **Hiệu ứng nhỏ (Micro-VFX):** Hạt bụi giấy khi khui thùng kraft, nhún nhẹ khi đặt đồ, gợn sáng vàng ngắn khi hoàn thành tủ OCD, làm tối mờ 3 phòng ngoài (`25%`) khi Focus Tầng 2.

### 10.4. Thiết kế âm thanh ASMR và nhạc nền

| Nhóm / ID | Mô tả âm thanh | Định dạng & thời lượng | Thời điểm kích hoạt |
|---|---|---|---|
| `BGM_MAIN` | Nhạc nền acoustic / lo-fi guitar + piano chậm, ấm áp | OGG stereo 44,1 kHz, vòng lặp 90–120 giây | Phát suốt Tầng 1–3, giảm nhẹ âm lượng ở Tầng 3 để nổi bật SFX |
| `SFX_PLACE_WOOD` | Tiếng đặt đồ lên gỗ (sách, hộp board game, thớt, đồ gỗ) | WAV 16-bit, 0,15–0,25 giây (2–3 biến thể pitch) | Thả vật phẩm nhóm gỗ hợp lệ |
| `SFX_PLACE_CERAMIC` | Tiếng gõ nhẹ sứ/thủy tinh (bát đĩa, cốc, lọ, bình trà) | WAV 16-bit, 0,15–0,25 giây | Thả vật phẩm nhóm sứ/thủy tinh |
| `SFX_PLACE_FABRIC` | Tiếng sột soạt êm (gối, chăn, khăn tắm, áo treo, tất) | WAV 16-bit, 0,2–0,3 giây | Đặt đồ vải hoặc móc áo lên thanh treo |
| `SFX_PLACE_PLASTIC` | Tiếng cạch nhẹ nhựa/điện tử (laptop, console, chai dầu gội) | WAV 16-bit, 0,15–0,25 giây | Thả vật phẩm nhựa hoặc đồ điện tử |
| `SFX_PLACE_METAL` | Tiếng chạm kim loại gọn (nồi, chảo, kéo, muỗng nĩa) | WAV 16-bit, 0,15–0,25 giây | Đặt dụng cụ bếp/kim loại |
| `SFX_BOX_OPEN` / `FOLD` | Tiếng rạch băng dính, sột soạt giấy kraft, gấp thùng | WAV 16-bit, 0,25–0,4 giây | Khui thùng mới, rút món, gấp thùng biến mất |
| `SFX_TRASH_CLEAR` | Tiếng vo giấy / quét gọn | WAV 16-bit, 0,2–0,3 giây | Click dọn 1 trong 12 điểm rác/bụi |
| `SFX_DOOR_CABINET` | Tiếng mở/đóng cửa phòng, kéo ngăn kéo, mở cánh tủ | WAV 16-bit, 0,25–0,35 giây | Vào phòng, mở cánh tủ Lavabo, mở/đóng tủ OCD |
| `SFX_STEP` | Tiếng bước chân mềm trên sàn gỗ hành lang | WAV 16-bit, 0,1 giây (3 biến thể) | Theo nhịp hoạt ảnh `Walk` / `CarryWalk` ở Tầng 1 |
| `SFX_UI_ERROR` | Tiếng gõ gỗ trầm khi bị chặn đặt hoặc có món viền đỏ | WAV 16-bit, 0,15 giây | Va chạm đặt đồ / khay đầy / còn lỗi phòng |
| `SFX_COMPLETE_OCD` / `ROOM` | Tiếng *ting* gốm dịu (tủ OCD) và hợp âm ấm (xong phòng) | WAV 16-bit, 0,5–1,2 giây | Đạt chuẩn 1 tủ Tầng 3 hoặc hoàn thành 1 phòng |

---

## 11. Kiến trúc kỹ thuật và hệ thống Lưu/Tải

### 11.1. Công nghệ và quy chuẩn nhập tài nguyên
- **Engine:** Unity `6000.6.0f1` (Universal 2D — URP), C#, quản lý mã nguồn Git + Git LFS.
- **Warm Oak trong FG_BeOCD** dùng `Assets/_Game/Demos/BedroomWarmOak/Layout.json`, cấu hình trong `.meta` và bộ kiểm tra `Editor/WarmOakScene.cs`. Đặt 128 PPU, Point, Full Rect, tắt nén và mipmap. Đọc pivot riêng theo từng sprite và đối chiếu với `Rooms/Bedroom128/Data/AssetCatalog.json`.
- **Bộ cũ** giữ importer 64 PPU và `Assets/_Game/Data/AssetManifest_BeOCD.json` cùng ba manifest con `Characters`, `Items_3D`, `CloseUp_OCD` trong phạm vi tài nguyên cũ.

### 11.2. Kiến trúc mã nguồn (14 Script C#)

| Nhóm | Script C# | Phụ trách | Nhiệm vụ chính |
|---|---|---|---|
| Tầng 2 (3D) | `ItemData.cs` | TV1 | ScriptableObject định nghĩa 61 mã đồ: ID, hộp `(W, D, H)`, danh sách phòng & bề mặt hợp lệ, yêu cầu khách, nhóm SFX ASMR. |
| Tầng 2 (3D) | `ItemInstance.cs` | TV1 | Lưu tọa độ `(x, y, z)`, hướng xoay `0–3`, hiệu ứng nhún và bật/tắt shader viền đỏ. |
| Tầng 2 (3D) | `RoomGrid3D.cs` | TV1 | Quản lý mảng chiếm chỗ 3D đa bề mặt, kiểm tra va chạm, luật xếp chồng và Topological Depth Sorting. |
| Tầng 2 (3D) | `UnpackingController.cs` | TV1 | Xử lý nhấc/thả/xoay đồ Tầng 2, mở cánh tủ Lavabo & ngăn kéo Bếp, chặn nhấc đồ bị đè, hoàn tác khi nhấn `Esc`. |
| Kiểm tra luật | `RoomValidator.cs`, `OCDSortValidator.cs` | TV1 | Kiểm tra 5 điều kiện hoàn thành phòng và 4 hàm chấm OCD Tầng 3 (cụm màu, ghép đôi, chiều cao, chia ngăn). |
| Tầng 1 (Nhà) | `PlayerController.cs`, `RoomDoor.cs` | TV2 | Di chuyển An/Nhi 4 hướng trên Hành lang, điều khiển Animator `Idle/Walk/CarryWalk`, tương tác `E` với 4 cửa và cập nhật dấu ✓ xanh. |
| Camera Focus | `CameraZoomController.cs` | TV2 | Chuyển mượt `960×540` ↔ `640×360`, làm tối 3 phòng ngoài và tự ẩn tường lửng mặt trước (*Cutaway Auto-Hide*). |
| Thùng & Khay | `CardboardBox.cs`, `CarryTrayManager.cs` | TV2 | Quản lý danh sách đồ trong 10 thùng kraft, trạng thái đóng/mở/biến mất, dọn 12 rác và Khay mang đi 6 ô. |
| Tầng 3 & Sync | `CloseUpContainerUI.cs`, `MiniColorSyncVisual.cs` | TV2 | Hiển thị và kéo thả 7 khung `360×240`, gọi `OCDSortValidator`, cập nhật màu/chiều cao áo & sách mini ngoài phòng. |
| Hệ thống | `GameManager.cs`, `SaveSystem.cs` | TV2 | Điều phối luồng màn hình, chụp ảnh Trước–Sau bằng RenderTexture, lưu/tải JSON an toàn. |

### 11.3. Hệ thống Lưu/Tải (`SaveSystem.cs`)
- **Định dạng:** 1 tệp JSON (`save_house01.json`) đặt tại `Application.persistentDataPath`, ghi theo cơ chế tệp tạm rồi đổi tên (atomic write) để tránh hỏng file khi mất điện/tắt đột ngột.
- **Thời điểm tự động lưu:** Sau khi rời phòng (Tầng 2 → Tầng 1), sau khi đóng tủ OCD đạt chuẩn, sau khi hoàn thành một phòng và khi chọn `Lưu ngay` trong menu Tạm dừng.
- **Dữ liệu lưu trữ:**
  - `schemaVersion`, nhân vật đã chọn (`An` / `Nhi`), vị trí nhân vật trên Hành lang.
  - Trạng thái 84 vật phẩm Tầng 2 (`itemId`, `instanceIndex`, `roomId`, `x, y, z`, `rotation`, `isPlaced`, `isInTray`).
  - Trạng thái 10 thùng kraft (còn những món nào, đã mở chưa) và 12 rác/bụi (đã dọn chưa).
  - Trạng thái cánh tủ mở/đóng (tủ Lavabo, ngăn kéo Bếp).
  - Trạng thái 6 cụm tủ OCD Tầng 3 (vị trí 56 món, cờ `isSolved`, mảng thứ tự màu/chiều cao phục vụ `MiniColorSyncVisual`).
  - Cờ hoàn thành 4 phòng và đường dẫn ảnh chụp Trước–Sau (`before_house.png`, `after_house.png`).

---

## 12. Bản đồ biến số và liên kết trạng thái

Bảng này theo dõi mọi trạng thái cốt lõi trong BeOCD để khi sửa một tính năng, cả nhóm biết ngay những hệ thống nào bị ảnh hưởng theo:

| Biến / Trạng thái | Thay đổi bởi | Ảnh hưởng trực tiếp tới | Rủi ro cần kiểm soát |
|---|---|---|---|
| `RoomGrid3D Occupancy` *(ô bị chiếm & lớp chồng)* | Nhấc đồ, đặt đồ, xoay đồ, rút đồ từ thùng, mở/đóng tủ | Va chạm bóng xanh/đỏ, chặn nhấc đồ bị đè, Topological Depth Sorting | **Vùng nguy hiểm:** lệch tọa độ khi hủy thao tác hoặc xoay `90°` sẽ tạo "ô ma" không đặt đồ được. |
| `ItemLocationState` *(trong thùng / ngoài phòng / trong Khay)* | Khui thùng, thả vào Khay, lấy khỏi Khay, đặt xuống phòng | `RoomValidator`, đếm số thùng còn, hoạt ảnh `CarryWalk` của nhân vật | **Vùng nguy hiểm:** 1 món cùng lúc chỉ được thuộc đúng 1 chủ sở hữu (không vừa nằm trong Khay vừa nằm trên sàn). |
| `CarryTraySlots (0–6)` | Kéo món vào Khay, kéo món ra phòng | Hoạt ảnh `CarryWalk`, chặn thêm khi đủ `6/6`, điều kiện #5 của `RoomValidator` | Phải kiểm tra món thuộc phòng A còn nằm trong Khay thì phòng A chưa được bật ✓ xanh. |
| `BoxRemainingItems` (10 thùng) | Click khui thùng rút từng món | Sprite thùng (`SYS_01` → `SYS_02` → biến mất), Checklist, điều kiện #1 kích hoạt Viền Đỏ | Phải bảo toàn danh sách đồ còn lại trong thùng khi Save/Load giữa chừng. |
| `TrashRemaining` (12 điểm) | Click dọn rác/bụi | Checklist, điều kiện #2 hoàn thành phòng | Điểm bụi ở Hành lang cần được tính rõ vào Checklist chung để không sót tiến độ. |
| `RedOutlineFlags` | Đánh giá phòng sau khi hết thùng & hết rác | Nhấp nháy viền đỏ trên `ItemInstance`, gợi ý đáy màn hình, điều kiện #3 | Nhóm đồ trung tính (sách, cốc, cây) phải đồng bộ danh sách phòng hợp lệ trong `ItemData` để tránh báo lỗi oan. |
| `OCDContainerState` (6 cụm tủ) | Kéo–thả Tầng 3 + `OCDSortValidator` | `MiniColorSyncVisual` (áo & sách ngoài phòng), trạng thái ngăn kéo đóng/mở, điều kiện #4 | Đóng tủ bằng `Esc` khi chưa giải xong vẫn phải lưu vị trí tạm của các món trong tủ. |
| `RoomCompletionFlag` (4 phòng) | `RoomValidator` thỏa đủ 5 điều kiện | Đèn phòng (`88%` → `100%`), dấu ✓ cửa Hành lang, mở khóa Tổng kết Trước–Sau | Nếu người chơi quay lại phòng đã xanh rồi lấy bớt 1 món mang đi, trạng thái phòng phải tự cập nhật lại (tắt ✓) thay vì khóa chết. |

---

## 13. Kế hoạch sản xuất, phân công và kiểm thử

### 13.1. Phân công nhóm FG (4 thành viên) và quy ước Git

| Thành viên | Vai trò chính | Hạng mục phụ trách | Nhánh Git |
|---|---|---|---|
| **TV1** | Core Gameplay Programmer | `ItemData`, `ItemInstance`, `RoomGrid3D`, `UnpackingController`, Depth Sorting, Viền Đỏ, `RoomValidator`, `OCDSortValidator`. | `feat/tv1-core` |
| **TV2** | Systems & UI Programmer | `PlayerController`, `RoomDoor`, `CameraZoomController` (`Cutaway`), `CardboardBox`, `CarryTrayManager`, `CloseUpContainerUI`, `MiniColorSyncVisual`, `SaveSystem`. | `feat/tv2-systems` |
| **TV3** | Environment & Props Artist | Map Ngôi nhà #1 liền khối, 4 phòng Focus, 69 sprite `Items_3D` và kiểm định khớp lưới `64×32` / `32×16`. | `feat/tv3-art-iso` |
| **TV4** | Character, OCD Art, Audio & QA | Nhân vật An/Nhi 4 hướng, 65 sprite `CloseUp_OCD`, UI tối giản, bộ SFX ASMR, chạy bộ test `TC01–TC16`. | `feat/tv4-art-ui` |

*Quy ước ghép mã: `main` luôn chạy được bản build mới nhất; `dev` dùng để tích hợp cuối mỗi tuần trước khi merge vào `main`.*

### 13.2. Lộ trình triển khai 4 tuần

| Tuần | Mục tiêu chính | Kết quả nghiệm thu cuối tuần |
|---|---|---|
| **Tuần 1** | Khung Ngôi nhà #1 liền khối & luồng 3 Tầng thông suốt | An/Nhi đi 4 hướng trên hành lang, bấm `E` zoom vào 4 phòng (tự ẩn tường trước), mở được khung Tầng 3 và đặt thử đồ trên `RoomGrid3D`. |
| **Tuần 2** | Luật cốt lõi & hoàn chỉnh 2 phòng mẫu (Ngủ + Tắm) | Chạy đủ Depth Sorting, Viền Đỏ, 6 Edge Cases, Khay 6 ô, Save JSON; lắp đủ đồ Phòng Ngủ (3 thùng, 24 món, `OCD_01..03`) và Phòng Tắm (2 thùng, 13 món, tủ Lavabo, `OCD_06`). |
| **Tuần 3** | Hoàn thiện toàn bộ Ngôi nhà #1 & Âm thanh ASMR | Lắp nốt Phòng Khách (3 thùng, 26 món, `OCD_04`) và Nhà Bếp (2 thùng, 20 món, `OCD_05A/05B`); bố trí đủ 10 món nhầm phòng, 4 yêu cầu Minh & Lan và toàn bộ SFX/BGM. |
| **Tuần 4** | Đánh bóng ánh sáng, QA `TC01–TC16` & đóng gói | Hoàn thiện URP 2D Light (`88% → 100%`), màn so sánh Trước–Sau, sửa lỗi playtest, pass 16/16 ca kiểm thử và xuất bản chạy thử `BeOCD.exe`. |

### 13.3. Yêu cầu hiệu năng và nghiệm thu kỹ thuật
- Duy trì ổn định tối thiểu **60 FPS** ở độ phân giải `1920×1080` trên máy tính cấu hình tầm trung (card đồ họa tích hợp vẫn chạy mượt).
- Không xảy ra mờ pixel hoặc răng cưa lệch lưới khi chuyển giữa `960×540` và `640×360`.
- Thời gian tải vào Ngôi nhà #1 không quá 3 giây; lưu/tải JSON không làm khựng khung hình.

### 13.4. Bảng 16 ca kiểm thử nghiệm thu (`TC01–TC16`)

| Mã | Hạng mục | Thao tác kiểm thử | Kết quả kỳ vọng |
|---|---|---|---|
| `TC01` | Di chuyển Tầng 1 | Lái An và Nhi bằng `WASD` đi hết Hành lang theo đủ 4 hướng khi tay không và khi Khay có đồ. | Chuyển đúng hoạt ảnh 4 hướng `Idle/Walk/CarryWalk`; không xuyên tường hay mắc kẹt ở mép cửa. |
| `TC02` | Chuyển Camera & Ẩn tường | Đứng trước 4 cửa nhấn `E` vào Focus, sau đó nhấn `Esc` thoát ra Tầng 1. | Zoom mượt `960×540 ↔ 640×360`; 3 phòng ngoài tối mờ; 2 tường lửng mặt trước phòng đang Focus ẩn hoàn toàn. |
| `TC03` | Khui thùng & biến mất | Khui lần lượt cả 10 thùng kraft (6 lớn, 4 nhỏ) cho tới món cuối cùng. | Thùng đóng chuyển sang thùng mở ngay lần đầu; khi rút món cuối, thùng gấp biến mất và Checklist cập nhật đúng. |
| `TC04` | Dọn 12 rác/bụi | Click dọn đủ 11 rác trong 4 phòng và 1 vết bụi cửa Hành lang. | Rác biến mất kèm hiệu ứng & SFX; không cần dọn lặp; Checklist báo `0/12` rác còn lại. |
| `TC05` | Lưới 3D, Xoay & Xếp chồng | Đặt đồ lên bề mặt nhiều tầng (hutch, hộc TV, gầm bàn trà, tường), xoay `R` 4 hướng, thử xếp chồng hợp lệ và bất hợp lệ. | Xoay đúng khối `(W, D)`; cho phép sách chồng sách/đĩa chồng đĩa; bóng đỏ chặn đặt đồ nặng lên cốc hoặc vùng cửa `2×2`. |
| `TC06` | Edge Case: Đè vật & `Esc` | Thử nhấc cuốn sách nằm dưới cùng trong chồng; nhấc 1 món khác rồi nhấn `Esc` khi tay đang cầm đồ. | Chặn nhấc vật bị đè và rung nhẹ món trên; nhấn `Esc` trả vật đang cầm về nguyên vị trí cũ, không mất đồ. |
| `TC07` | Mở/đóng nội thất | Click mở cánh tủ gầm Lavabo cất nước giặt/giấy VS, đóng lại; mở/đóng ngăn kéo bếp. | Chỉ đặt được đồ vào gầm Lavabo khi cánh tủ mở; đồ bên trong được giữ nguyên khi đóng cánh. |
| `TC08` | Khay 6 ô & 10 món nhầm phòng | Gom 6 món nhầm phòng vào Khay, thử nhét món thứ 7; mang sang phòng đích đặt ra rồi quay lại lấy tiếp 4 món còn lại (gồm ghép đôi bốt da `IT_12`). | Chặn món thứ 7 kèm thông báo Khay đầy; cả 10 món trả về đúng phòng đích, không trùng hay mất vật thể. |
| `TC09` | Kiểm lỗi Viền Đỏ & Yêu cầu khách | Khui hết thùng và rác Phòng Ngủ nhưng cố tình để máy sấy ở bàn học hoặc chưa treo Bằng tốt nghiệp. | Máy sấy nhấp nháy viền đỏ; phòng chưa bật ✓ xanh cho tới khi sửa hết lỗi và đặt đúng 4 yêu cầu của Minh & Lan. |
| `TC10` | `OCD_01` & Đồng bộ màu áo | Mở Tủ quần áo, xếp 8 áo thành 4 cụm màu theo thứ tự bất kỳ (thử cả thứ tự ngược) rồi đóng tủ. | Hệ thống chấm đạt chuẩn ✓; 8 áo mini trong tủ âm tường ngoài phòng lập tức đổi màu đúng thứ tự vừa xếp. |
| `TC11` | `OCD_02` & `OCD_03` | Mở Ngăn kéo tất ghép 4 đôi vào 4 ô bất kỳ; mở Ngăn bàn học chia đúng 3 khu không chồng đè. | Chấm đạt chuẩn dù đổi vị trí giữa các ô; kéo thả mượt, ngăn kéo ngoài phòng chuyển sang trạng thái đóng gọn. |
| `TC12` | `OCD_04` & Đồng bộ sách | Mở Kệ sách, thử nghiệm thu theo cả 2 cách: xếp theo chiều cao giảm dần và gom cụm theo 4 màu. | Cả hai cách đều chấm đạt chuẩn; 8 gáy sách mini trên kệ sách ngoài phòng đồng bộ đúng màu và độ cao. |
| `TC13` | `OCD_05A/05B` & `OCD_06` | Xếp Tủ bát đĩa, Khay 4 rãnh muỗng đũa và Tủ gương Phòng Tắm (4 chai xếp giảm dần). | Tất cả chấm đạt chuẩn; cửa tủ gương và ngăn kéo bếp đóng gọn sau khi hoàn thành. |
| `TC14` | Phản hồi hoàn thành & Tái kiểm | Hoàn thành Phòng Ngủ thấy đèn sáng và cửa bật ✓; sau đó vào lại phòng lấy 1 món bỏ vào Khay mang ra ngoài. | Khi xong phòng đèn tăng sáng `100%` và bật ✓; khi lấy đồ mang ra, dấu ✓ tự tắt để phản ánh đúng trạng thái mới. |
| `TC15` | Lưu & Tải JSON giữa chừng | Dọn dở 2 phòng, giữ 3 món trong Khay, giải xong 2 tủ OCD, đóng game mở lại chọn `Chơi tiếp`. | Khôi phục chính xác 100% tọa độ đồ, thùng còn lại, Khay 3 món, vị trí đồ trong tủ OCD và màu áo/sách đồng bộ. |
| `TC16` | Tổng kết Trước–Sau & Hiệu năng | Hoàn thành đủ 4/4 phòng và Hành lang; kéo thanh so sánh ảnh Trước–Sau; đo FPS ở `1920×1080`. | Màn Tổng kết hiển thị đúng ảnh trước và sau của căn nhà; duy trì ổn định ≥ 60 FPS, không rò rỉ âm thanh hay lỗi pixel. |

---

## 14. Quyết định đã chốt, câu hỏi mở và rủi ro cần playtest

### 14.1. Các quyết định thiết kế đã chốt

| Hạng mục | Quyết định đã chốt | Lý do cốt lõi | Mục |
|---|---|---|---|
| Bố cục nhà | 1 Ngôi nhà liền khối quanh Hành lang `8×2`, không tách rời từng phòng | Tạo lý do vật lý cho nhân vật đi lại và mang đồ nhầm phòng | 7.1 |
| Chống che khuất | Tường lửng `20 px` ở Tầng 1; tự ẩn 2 tường trước khi Focus Tầng 2 | Giữ tổng thể liền khối ở Tầng 1 mà vẫn thao tác thoáng ở Tầng 2 | 4.2 |
| Sức chứa Khay | Cố định 6 ô (với 10 món nhầm phòng) | Buộc người chơi di chuyển ít nhất 2 lượt qua hành lang, tránh gom 1 lần cho xong | 5.2 |
| Kiểm lỗi | Kiểm lỗi mềm bằng Viền Đỏ sau khi hết thùng & rác, không chặn đặt ngay | Giữ cảm giác tự do sắp xếp, tránh gây ức chế khi cần chỗ đặt tạm | 5.3 |
| Luật OCD Tầng 3 | Chấp nhận đảo chiều (tăng/giảm dần, mọi thứ tự cụm màu) | Tránh biến giải đố thư giãn thành đoán ý lập trình viên | 5.4 |
| Điều kiện thua | Không đếm giờ, không phạt, không Game Over | Bảo toàn bản chất thư giãn cốt lõi của thể loại | 1.3 |

### 14.2. Các tham số và câu hỏi còn mở cần kiểm chứng bằng playtest
Các thông số dưới đây là giá trị khởi đầu, cần xác nhận qua chơi thử thực tế ở cuối Tuần 2 và Tuần 3:
- **Tốc độ di chuyển ở Hành lang:** Hành lang `8×2` khá ngắn, nhưng nếu nhân vật đi quá chậm thì 2–3 lượt bê Khay sẽ gây sốt ruột; cần playtest để chốt tốc độ `tile/s` vừa tay (đề xuất khởi đầu: `3,2–3,6 ô/giây`).
- **Độ rộng vùng hợp lệ của đồ trung tính:** Người chơi thử có hay bị báo viền đỏ ở những vị trí mà họ thấy "hoàn toàn hợp lý" không (ví dụ để chậu cây ở Phòng Tắm hay cốc nước trên tủ đầu giường)? Cần ghi log mọi vị trí bị báo đỏ trong buổi playtest đầu tiên để nới luật `ItemData`.
- **Tỷ lệ thời gian Tầng 2 vs Tầng 3:** Mục tiêu là Tầng 2 chiếm khoảng 60–65% thời lượng và Tầng 3 chiếm 35–40%. Nếu 6 cụm tủ OCD chiếm quá nửa thời gian chơi, cần tinh giản nhẹ số món ở `OCD_03` hoặc `OCD_05`.
- **Gợi ý khi bị kẹt đồ nhầm phòng:** Nếu người chơi không nhận ra một món (như chiếc bốt lẻ hay khay skincare) thuộc phòng nào, chỉ viền đỏ có đủ rõ không, hay cần hiện thêm 1 dòng gợi ý nhẹ khi di chuột lên món đang nhấp nháy đỏ? *(Đề xuất: hiện tooltip ngắn khi hover vào món đang báo đỏ, ví dụ "Có vẻ không thuộc phòng này").*
- **Khả năng đọc pixel nhỏ ở Tầng 2:** Kiểm chứng trên màn hình laptop 14–15 inch xem các món `1×1×1` (điều khiển TV, đồng hồ báo thức, cuộn giấy VS) có dễ nhắm chuột hay cần tăng nhẹ vùng hitbox chọn đồ thêm `4–6 px`.

---

## 15. Định hướng dài hạn `[Vision]`

Phần này ghi lại hướng phát triển nếu BeOCD đi tiếp sau bản MVP 0.1. Mọi nội dung dưới đây **chưa cam kết triển khai trong đồ án hiện tại** và chỉ xem xét sau khi Ngôi nhà #1 chứng minh được sức hút của vòng lặp 3 Tầng:

- **Chuỗi khách hàng đa dạng (Nhà #2 – Nhà #5):** Mở rộng sang nhiều kiểu không gian và câu chuyện khác nhau — ví dụ studio vẽ của họa sĩ trẻ, căn hộ có mèo (thêm lông thú và đồ chơi thú cưng), nhà cũ nhiều đồ kỷ niệm hoặc căn nhà hai tầng.
- **Sổ khách hàng và chế độ chụp ảnh (Photo Mode):** Lưu lại album ảnh Trước–Sau của các căn nhà đã dọn, cho phép quay lại ngắm nhà hoặc thay đổi góc ánh sáng sáng/chiều/tối để chụp ảnh.
- **Độ sâu mới cho Tầng 3:** Thêm các hộc tủ có quy tắc sắp xếp trực quan mới (hộp thuốc phân loại vỉ/chai, ngăn gia vị xếp theo nhãn, hộp đồ nghề xếp khít hình khối kiểu *packing puzzle*).
- **Vòng lặp quản trị dịch vụ nhẹ (tùy chọn):** Nhận thư phản hồi từ khách hàng cũ để mở khóa tạp dề, huy hiệu trang trí cho văn phòng BeOCD hoặc dụng cụ dọn dẹp mang tính thẩm mỹ.

**Rủi ro cần nhớ khi mở rộng:** Tuyệt đối tránh đẩy nhánh "dịch vụ dọn nhà thuê" sang hướng tính tiền phạt theo giây, KPI chấm sao khắc nghiệt hay quản lý tài chính căng thẳng. Mọi tính năng mới phải trả lời được câu hỏi: *nó có giữ được cảm giác bình tĩnh, thỏa mãn thị giác và niềm vui sắp xếp không gian của BeOCD hay không?*
