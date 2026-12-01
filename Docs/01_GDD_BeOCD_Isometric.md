# TÀI LIỆU THIẾT KẾ GAME (GDD v2.0 — CHUẨN 12 PHẦN)
# TÊN GAME: BeOCD

| Thông tin tài liệu | Chi tiết |
|---|---|
| **Tên dự án** | **BeOCD** *(Trò chơi dọn dẹp & sắp xếp không gian Isometric)* |
| **Phiên bản tài liệu** | `v2.0` — Tài liệu sống (*Living Document — sẽ cập nhật trong quá trình làm game*) |
| **Bối cảnh phát triển** | Đồ án môn học — Nhóm **4 thành viên** |
| **Nền tảng & Công cụ** | PC (Windows) — **Unity 2D (URP)** *(bộ dựng hình 2D có ánh sáng đẹp)* |
| **Ngôn ngữ trong game** | **Tiếng Việt 100%** |
| **Phạm vi bản đầu (MVP)** | **MVP** *(Minimum Viable Product — phiên bản hoàn chỉnh gọn nhẹ đầu tiên)*: **1 Ngôi nhà hoàn chỉnh** (1 Hành lang + 4 Phòng: Ngủ, Khách, Bếp, Tắm) |

> **Quy ước đọc tài liệu:** Mọi thuật ngữ chuyên ngành làm game đều có giải thích ngắn bằng tiếng Việt đời thường ngay bên cạnh trong dấu ngoặc đơn `(...)`.

---

## PHẦN 1: TÓM TẮT ĐIỀU HÀNH (*EXECUTIVE SUMMARY*)

### 1.1. Câu giới thiệu cốt lõi (*Elevator Pitch*)
**BeOCD** là trò chơi mô phỏng dọn dẹp và giải đố sắp xếp 2.5D phong cách **Pixel Art Isometric** *(tranh điểm ảnh góc chiếu xiên 2:1)* mang tính thư giãn. Người chơi vào vai nhân viên của dịch vụ dọn nhà thuê **BeOCD**, điều khiển nhân vật đi mở cửa từng căn phòng đang bừa bộn, khui thùng giấy, dọn rác, mang đồ bị để nhầm về đúng phòng và sắp xếp mọi vật dụng gọn gàng bằng hệ thống **Khối hộp va chạm 3D** *(3D Bounding Box)*, rồi bước ra ngoài ngắm nhìn cả ngôi nhà biến hình ngăn nắp ngay trước mắt.

### 1.2. Ba Trụ cột Thiết kế (*Design Pillars*)
Mọi tính năng mới muốn thêm vào game đều phải phục vụ ít nhất 1 trong 3 trụ cột này:
1. **Ngăn nắp đã tay (*Tactile Satisfaction*):** Từng thao tác nhặt, xoay, đặt đồ lên bàn, xếp chồng hay dọn rác đều phải mượt, khít lưới 3D, có hiệu ứng nảy nhẹ và âm thanh **ASMR** *(âm thanh chạm/đặt đồ nghe cực thư giãn)*.
2. **Thuần thư giãn, không áp lực (*Zero-Stress Cozy*):** Không đồng hồ đếm ngược, không trừ điểm, không thua cuộc (*Game Over*). Người chơi tự do tận hưởng cảm giác biến "bãi chiến trường" thành không gian gọn đẹp.
3. **Kể chuyện qua đồ vật (*Environmental Storytelling*):** Không cần thoại dài dòng — chính những món đồ bừa bộn và vài câu ghi chú ngắn của từng khách hàng (vợ chồng trẻ bận bịu, cô gái độc thân, ông bà già...) sẽ tự kể câu chuyện đời thường ấm áp.

### 1.3. Điểm khác biệt (*USP — Unique Selling Proposition*) & Tham chiếu (*Reference*)
- **Tham chiếu:** Học hỏi cảm giác xếp đồ khối hộp 3D mượt mà của ***Unpacking*** và góc nhìn ngôi nhà cắt tường của ***The Sims***.
- **Điểm khác biệt riêng của BeOCD:**
  1. **Kết hợp 2 trải nghiệm liền mạch trong 1 góc nhìn đồng nhất:** Điều khiển nhân vật (`WASD + E`) đi quanh ngôi nhà mở cửa từng phòng → Camera phóng to (*Zoom in*) vào chế độ xếp đồ bằng chuột → thoát ra (*Zoom out*) mọi đồ vật **giữ nguyên 100% vị trí**.
  2. **Cơ chế chuyển đồ liên phòng bằng nhân vật:** Đồ bị bỏ nhầm phòng sẽ cho vào **Khay mang đi** *(Carry Tray)* để nhân vật tự tay ôm ra hành lang, mở cửa phòng khác mang vào trả đúng chỗ.
  3. **Chủ đề dịch vụ dọn nhà thuê đa khách hàng:** Mỗi màn là một ngôi nhà với chủ nhân, màu sắc, kiểu bừa bộn (vừa có đồ vứt lung tung, vừa có thùng đồ mới chưa khui) và yêu cầu riêng khác nhau.

### 1.4. Đối tượng người chơi (*Target Audience*)
- Người chơi phổ thông, sinh viên, dân văn phòng (15–35 tuổi) yêu thích game nhẹ nhàng (*Cozy Game*), giải đố thư giãn và cảm giác "thỏa mãn hội chứng ngăn nắp" (*OCD satisfaction*).
- Thời lượng chơi dự kiến cho 1 Ngôi nhà (MVP): **15–25 phút**.

---

## PHẦN 2: LUỒNG TRÒ CHƠI & VÒNG LẶP (*GAME FLOW & CORE LOOPS*)

### 2.1. Sơ đồ luồng màn hình (*Screen Flow Diagram*)
```text
[Mở Game]
   │
   ▼
[Màn hình Chính (Main Menu)] ──▶ [Cài đặt (Âm lượng, Màn hình)]
   │
   ├──▶ [Chơi Tiếp (Continue)] ──────────────────────┐
   │                                                 │
   └──▶ [Chơi Mới (New Game)]                        │
           │                                         │
           ▼                                         ▼
   [Chọn Nhân vật: Nam / Nữ mặc tạp dề] ──▶ [Bảng Đơn Hàng: Chọn Nhà #1]
                                                     │
                                                     ▼
                                       [Màn chơi Chính — Chế độ Đi lại (Explore)]
                                         │        ▲                      │
                            (Bấm E ở cửa)│        │(Bấm Esc / Ra ngoài)  │(Dọn xong 4/4 phòng)
                                         ▼        │                      ▼
                            [Chế độ Xếp đồ trong phòng]         [Màn Tổng Kết: Trước & Sau]
                                (Unpacking Mode)                         │
                                                                         ▼
                                                                [Quay về Bảng Đơn Hàng /
                                                                 Mở khóa Nhà #2 (Sau MVP)]
```

### 2.2. Ba tầng Vòng lặp chơi (*Micro / Core / Meta Loop*)
- **Vòng lặp Vi mô (*Micro Loop* — 2 đến 5 giây):** Click nhặt món đồ (hoặc rút từ thùng) → Xoay góc phù hợp → Rê chuột thấy bóng đổ khớp mặt bàn/kệ → Thả xuống → Nghe tiếng *cộc* + hiệu ứng nhún nhẹ.
- **Vòng lặp Chính (*Core Loop* — 4 đến 6 phút/phòng):** Lái nhân vật tới cửa phòng → Bấm `E` phóng to vào phòng → Dọn rác + khui thùng + nhặt đồ vứt bừa bãi → Cho đồ sai phòng vào Khay mang đi → Xếp gọn toàn bộ đồ đúng chỗ → Phòng phát sáng hoàn thành → Thoát ra ngắm căn phòng gọn gàng trên bản đồ to.
- **Vòng lặp Dài hạn (*Meta Loop* — cả trò chơi):** Hoàn thành 4/4 phòng của Khách hàng #1 → Xem ảnh so sánh **Trước & Sau khi dọn** + Lời cảm ơn của khách → Mở khóa khách hàng tiếp theo (sau MVP).

---

## PHẦN 3: CƠ CHẾ CHƠI CHI TIẾT (*GAMEPLAY MECHANICS & SYSTEMS*)

### 3.1. Bảng Điều khiển (*Input Mapping*)

| Chế độ | Phím / Chuột | Hành động |
|---|---|---|
| **Đi lại (*Explore*)** | `W / A / S / D` hoặc Phím mũi tên | Di chuyển nhân vật dọc theo các trục hành lang Isometric |
| **Đi lại (*Explore*)** | `E` | Mở cửa vào phòng (khi đứng trong vùng cửa) / Đọc tờ giấy yêu cầu của khách |
| **Đi lại (*Explore*)** | `Tab` | Bật/Tắt nhanh Tờ giấy yêu cầu & Tiến độ 4 phòng |
| **Xếp đồ (*Unpacking*)** | `Chuột trái` | Click thùng giấy để rút đồ / Nhặt đồ / Thả đồ / Dọn rác nhanh |
| **Xếp đồ (*Unpacking*)** | `Chuột phải` hoặc phím `R` | Xoay món đồ đang cầm theo **4 hướng** *(mỗi lần bấm xoay 90°)* |
| **Xếp đồ (*Unpacking*)** | `Esc` hoặc nút `[Ra ngoài]` | Thoát khỏi phòng, thu nhỏ Camera về chế độ Đi lại |
| **Mọi lúc** | `P` | Mở menu Tạm dừng (*Pause*) |

### 3.2. Máy Trạng thái Trò chơi (*Game State Machine*)
*(Giúp lập trình viên biết chính xác trạng thái nào được phép làm gì, tránh xung đột nút bấm)*:
1. `EXPLORE`: Nhận phím `WASD`, `E`, `Tab`. Tắt kéo–thả chuột. Camera theo dõi nhân vật ở góc rộng (*Zoom Out*).
2. `TRANSITION_ZOOM`: Khóa toàn bộ điều khiển trong **`0.4 giây`** trong lúc Camera phóng to/thu nhỏ mượt vào phòng.
3. `UNPACKING_IDLE`: Đang ở trong phòng, tay chuột đang trống. Cho phép click thùng giấy, click nhặt đồ di chuyển được, click dọn rác, hoặc bấm `Esc` thoát phòng.
4. `UNPACKING_HOLDING`: Đang cầm 1 món đồ trên con trỏ chuột. Cho phép rê chuột (hiển thị bóng đổ + viền xanh/đỏ), bấm `Chuột phải / R` để xoay, bấm `Chuột trái` để thả xuống vị trí hợp lệ hoặc thả vào Khay mang đi.
5. `ROOM_VALIDATION`: Tự động kích hoạt khi trong phòng **không còn thùng giấy chưa khui** và **không còn rác**. Đánh dấu đỏ các món đặt sai; nếu 0 lỗi → đánh dấu phòng hoàn thành.
6. `HOUSE_COMPLETE`: Kích hoạt khi cả 4/4 phòng hoàn thành → hiện màn hình tổng kết Trước & Sau.

### 3.3. Hệ thống Khối hộp va chạm 3D (*3D Bounding Box Grid*)
- **Lưới 2 tầng (đã chốt độ mịn `2×2`):**
  - **Ô sàn lớn (*Macro Tile*):** `64 × 32 pixel` (dùng lát gạch sàn, đặt tường, cửa, tính đường đi nhân vật).
  - **Ô con đặt đồ (*Sub-grid*):** Chia mỗi ô sàn lớn thành `2 × 2` ô con (`32 × 16 pixel`).
  - **Tầng chiều cao (*Height Step*):** Mỗi `1` đơn vị cao = `8 pixel` hiển thị theo chiều dọc.
- **Công thức chuyển tọa độ 3D `(x, y, z)` sang màn hình 2D:**
  - `worldX = (x - z) * 0.25`
  - `worldY = (x + z) * 0.125 + y * 0.125` *(với chuẩn Unity `PPU = 64`)*
- **Phân loại 2 nhóm đồ vật (ĐÃ CHỐT):**
  1. **Đồ nội thất to cố định (*Fixed Furniture*):** Giường, Sofa, Tủ quần áo, Kệ TV, Bàn làm việc, Tủ lạnh, Bếp nấu, Kệ bếp, Bàn ăn, Lavabo, Bồn tắm, Máy giặt... **Đặt cố định sẵn trong phòng, người chơi không nhấc lên được**, chỉ dùng bề mặt trên của chúng để xếp đồ nhỏ lên (ví dụ đặt laptop lên bàn, gối lên giường, đĩa lên bàn ăn).
  2. **Đồ tương tác di chuyển được (*Movable Items*):** Đồ nhỏ/vừa vứt bừa bãi khắp sàn và đồ rút ra từ thùng giấy (sách, cốc, gối, nồi, dầu gội, khung ảnh, tranh treo tường, chậu cây nhỏ...). Người chơi nhặt, xoay 4 hướng, xếp chồng và mang sang phòng khác thoải mái.

### 3.4. Quy tắc xử lý các Tình huống biên (*Edge Cases* — BẮT BUỘC CODE ĐÚNG)
| Tình huống biên (*Edge Case*) | Quy tắc xử lý chính thức của BeOCD |
|---|---|
| **1. Nhấc món đồ đang có đồ khác đè lên trên** *(ví dụ: nhấc quyển sách dưới đáy khi trên nó còn 2 quyển sách)* | **CHẶN KHÔNG CHO NHẤC.** Món đồ bị chặn rung lắc nhẹ + phát âm thanh nhẹ nhàng + hiện dòng nhắc ngắn *"Hãy lấy đồ phía trên ra trước nhé!"*. |
| **2. Đang cầm món đồ trên chuột mà bấm `Esc` thoát phòng** | Món đồ **TỰ ĐỘNG QUAY VỀ VỊ TRÍ CŨ** (nếu lấy từ sàn/bàn) hoặc **quay lại vào thùng/khay** (nếu vừa rút ra chưa kịp đặt) — tuyệt đối không bao giờ làm rơi mất đồ! |
| **3. Kéo đồ thả vào vị trí không hợp lệ (chồng xuyên đồ khác / lơ lửng / ngoài tường)** | Không cho thả; bóng đổ chuyển sang **màu đỏ nhạt**; click chuột trái phát tiếng *bụp* trầm nhẹ báo không đặt được. |
| **4. Khay mang đi (*Carry Tray*) đã đầy** *(sức chứa tối đa: **6 món**)* | Chặn không cho bỏ thêm, hiện nhắc *"Khay đang đầy (6/6), hãy mang sang phòng khác đặt bớt nhé!"*. |
| **5. Cố gắng hoàn thành phòng khi Khay mang đi vẫn còn giữ đồ của phòng đó** | Phòng chỉ tính là hoàn thành khi: (a) Hết thùng giấy trong phòng, (b) Hết rác, (c) Mọi đồ thuộc phòng đó đã được đặt đúng chỗ (không còn nằm trong Khay). |
| **6. Đặt đồ nhỏ chắn ngay vùng mở cửa phòng (`2×2` ô con trước cửa)** | Vùng này hiển thị gạch chéo mờ nhẹ khi cầm đồ tới gần và **không cho đặt đồ xuống**, đảm bảo nhân vật luôn ra vào cửa được. |

### 3.5. Luật Kiểm tra Hoàn thành Phòng (*Room Validation Rules*)
Một căn phòng được đánh dấu **Hoàn thành (✓ Xanh)** khi thỏa đủ **4 điều kiện**:
1. Toàn bộ **Thùng giấy** trong phòng đã được khui hết.
2. Toàn bộ **Rác / Vết bẩn** trong phòng đã được dọn sạch.
3. **100% món đồ đang nằm trong phòng đều hợp lệ:**
   - Thuộc danh sách phòng cho phép (`validRooms` — ví dụ không có nồi nấu ăn trong Phòng Tắm, không có bàn chải đánh răng trên Sofa).
   - Đặt đúng loại bề mặt (`Surface Rule` — đồ treo tường phải dính tường, cốc/đĩa/mỹ phẩm không vứt dưới sàn nhà).
4. **Đạt Yêu cầu riêng của Khách hàng** tại phòng đó (nếu có).
- *Phản hồi khi sai:* Các món đặt sai vị trí sẽ **nhấp nháy viền đỏ dịu** (kèm 1 câu gợi ý nhỏ nếu rê chuột vào, ví dụ: *"Món này nên ở Nhà Bếp"* hoặc *"Đừng để cốc dưới sàn nhé"*).

---

## PHẦN 4: CỐT TRUYỆN, THẾ GIỚI & NHÂN VẬT (*NARRATIVE & CHARACTERS*)

### 4.1. Nhân vật người chơi (*Playable Characters*)
Người chơi chọn 1 trong 2 nhân viên của tiệm dịch vụ dọn nhà **BeOCD** (mặc đồng phục **áo sơ mi sáng + tạp dề xanh rêu/be có logo BeOCD**):
- **Nhân vật Nam (An):** Tóc nâu gọn, mặc tạp dề xanh rêu, phong thái nhanh nhẹn.
- **Nhân vật Nữ (Nhi):** Tóc búi cao gọn gàng, mặc tạp dề xanh rêu, phong thái dịu dàng.
- *Lưu ý:* Hai nhân vật có lối chơi giống nhau 100%, chỉ khác ngoại hình theo sở thích người chơi.

### 4.2. Hồ sơ Khách hàng #1 (Bản MVP — Ngôi nhà #1)
- **Khách hàng:** **Vợ chồng anh Minh & chị Lan** (27–28 tuổi, dân văn phòng bận rộn, vừa làm việc tăng ca cả tuần vừa đặt mua thêm một số đồ gia dụng mới về nhà mà chưa kịp khui thùng).
- **Tính cách căn nhà:** Ấm cúng, hiện đại, có nhiều dấu vết đời sống vợ chồng dễ thương (hai chiếc cốc đôi, khung ảnh cưới, laptop làm việc, túi đồ skincare của vợ để lẫn sang phòng khách, tai nghe chơi game của chồng để quên trong bếp...).
- **Tờ giấy nhắn dán ở Hành lang:**
  1. *"Cảm ơn tiệm BeOCD! Tuần rồi tụi mình bận quá nên nhà cửa bày bừa hết cả lên, mấy thùng đồ mới mua cũng chưa kịp mở."*
  2. *"Nhờ bạn xếp lại giúp **Phòng Ngủ, Phòng Khách, Nhà Bếp và Phòng Tắm**, nhớ mang mấy món tụi mình vứt nhầm phòng về đúng chỗ nha!"*
  3. *"Góc nhỏ giúp mình: **Khung ảnh cưới** đặt giúp trên **Kệ TV phòng khách** hoặc **Tủ đầu giường**, và **Laptop** để gọn trên **Bàn làm việc** nhé!"*

### 4.3. Danh sách Khách hàng mở rộng (Sau MVP — định hướng phát triển tiếp)
- **Ngôi nhà #2 — Cô gái trẻ độc thân (Thảo, họa sĩ minh họa):** Căn hộ tông màu pastel sáng, nhiều đồ vẽ, cây xanh và tranh treo tường.
- **Ngôi nhà #3 — Ông bà lớn tuổi (Ông Tâm & Bà Hoa):** Ngôi nhà gỗ cổ điển ấm áp, nhiều đồ kỷ niệm xưa (ấm trà, đồng hồ quả lắc, album ảnh cũ, đồ chơi của chú mèo già).

---

## PHẦN 5: THIẾT KẾ MÀN CHƠI (*LEVEL DESIGN — NGÔI NHÀ #1*)

### 5.1. Nguyên tắc phân biệt trực quan 4 Phòng & Thùng giấy chưa khui
Để người chơi **nhìn phát nhận ra ngay phòng nào là phòng nào** ngay cả khi nhìn từ Bản đồ to (Zoom Out):

| Phòng | Gạch sàn đặc trưng | Tường đặc trưng | Đồ cố định nhận diện (*Landmark*) | Biểu tượng trên cánh cửa |
|---|---|---|---|---|
| **Hành lang** | Sàn gỗ sồi sáng | Tường kem trơn | Thảm chùi chân + Bảng ghi chú | Cửa chính ra vào |
| **1. Phòng Ngủ** | Sàn gỗ vàng ấm | Tường kem ấm + cửa sổ rèm vải | Giường đôi, Tủ quần áo, Bàn làm việc | Icon **Cái giường** |
| **2. Phòng Khách** | Sàn gỗ nâu trầm + Thảm lớn | Tường xanh xô thơm (*Sage Green*) nhạt | Sofa lớn, Bàn trà, Kệ TV | Icon **Cái sofa** |
| **3. Nhà Bếp** | Gạch vuông ca-rô trắng–kem | Tường ốp gạch thẻ trắng | Tủ lạnh, Bếp nấu, Bồn rửa chén, Bàn ăn | Icon **Dao nĩa** |
| **4. Phòng Tắm** | Gạch men xanh dương nhạt | Tường ốp gạch sứ trắng–xanh | Bồn tắm/Vòi sen, Bồn rửa mặt (*Lavabo*), Máy giặt | Icon **Giọt nước** |

**Thiết kế Thùng giấy chưa khui (*Carton Boxes*):**
- Mỗi thùng có **nhãn dán icon nhỏ bên hông** (hình cái giường / sofa / dao nĩa / giọt nước) hoặc **dải băng keo màu** để gợi ý nguồn gốc thùng hàng.
- Mỗi thùng có **3 trạng thái hình ảnh**:
  1. `Box_Closed` *(đóng kín dán băng keo — có biểu tượng dấu chấm hỏi/chạm nhẹ sáng viền)*
  2. `Box_Open` *(mở 4 cánh nắp, thấy món đồ lấp ló bên trong — đang khui dở)*
  3. `Box_Empty` *(khi rút món cuối cùng, thùng tự gấp gọn và biến mất kèm hiệu ứng bụi giấy nhỏ)*

### 5.2. Sơ đồ Mặt bằng Ngôi nhà #1 (*Floor Plan Blueprint*)
*(Kích thước tính theo **Ô gạch sàn lớn `64×32 px`** — toàn bộ xoay nghiêng Isometric `2:1` trong Unity)*:

```text
           [Cửa sổ]                      [Cửa sổ]
      ┌───────────────────┬─────────────────────────────┐
      │   1. PHÒNG NGỦ    │         3. NHÀ BẾP          │
      │    (6 × 6 ô)      │          (6 × 5 ô)          │
      │  [Giường][Bàn LV] │  [Tủ lạnh][Bếp][Bàn ăn]     │
      └───────┬──[Cửa 1]──┴───────[Cửa 3]───┬───────────┘
              │                             │
              │    HÀNH LANG CHUNG (8×2 ô)  ├──[Cửa 4]──┐
              │    [Điểm xuất phát (Spawn)] │ 4. PHÒNG  │
              │    [Bảng ghi chú khách]     │    TẮM    │
      ┌───────┴──[Cửa 2]────────────────────┤ (4 × 5 ô) │
      │          2. PHÒNG KHÁCH             │ [Lavabo]  │
      │            (7 × 5 ô)                │ [Bồn tắm] │
      │      [Sofa] [Bàn trà] [Kệ TV]       └───────────┘
      └─────────────────────────────────────┘
```
- **Điểm xuất phát (*Spawn Point*):** Giữa Hành lang, ngay trước Bảng ghi chú.
- **Đường cong độ khó ngay trong Ngôi nhà #1:**
  - *Phòng Tắm (4×5 ô):* Nhỏ nhất, ít đồ nhất → thích hợp làm phòng dọn đầu tiên cho quen tay.
  - *Phòng Ngủ & Nhà Bếp (6×6 / 6×5 ô):* Rộng hơn, nhiều bề mặt (bàn làm việc, đầu giường, kệ bếp, bàn ăn) và bắt đầu có đồ bị để nhầm phòng.
  - *Phòng Khách (7×5 ô):* Nhiều đồ trang trí, yêu cầu đặt Khung ảnh cưới đúng chỗ, tạo cảm giác mãn nhãn nhất khi hoàn thành!

---

## PHẦN 6: BẢNG DỮ LIỆU ĐỐI TƯỢNG (*MASTER ITEM DATA TABLE — NGÔI NHÀ #1*)

*(Tổng cộng **32 món đồ tương tác** + **4 Thùng giấy** + **8 Túi rác/Vết bẩn** — vừa đủ phong phú, gọn gàng cho đồ án 4 người làm trong 4–5 tuần)*

### 6.1. Danh sách Đồ tương tác di chuyển được (*Movable Items*)
*(Kích thước 3D tính theo **Ô con `32×16 px`** và **Tầng cao `8 px`**)*:

| Mã ID | Tên hiển thị | Hộp 3D `(W×D×H)` | Loại đặt | Xếp chồng lên đỉnh? | Phòng hợp lệ | Vị trí ban đầu (Bừa bộn / Trong thùng) | Ghi chú câu chuyện (*Flavor Text*) |
|---|---|---|---|---|---|---|---|
| `IT_01` | Gối ngủ (×2) | `2×1×1` | Bề mặt (Giường) | Không | Ngủ | 1 vứt sàn Ngủ, 1 vứt nhầm ở **Khách** | *"Gối bông êm yêu thích của chị Lan"* |
| `IT_02` | Laptop làm việc | `2×2×1` | Bàn | Không | Ngủ | Trong thùng Ngủ | *"Vẫn còn dán giấy nhớ deadline thứ 2"* |
| `IT_03` | Tai nghe chụp tai | `1×1×1` | Bàn / Kệ | Không | Ngủ, Khách | Vứt nhầm trên bàn ăn **Bếp** | *"Anh Minh hay đeo lúc cày game khuya"* |
| `IT_04` | Đèn ngủ đầu giường | `1×1×2` | Bàn / Tủ thấp | Không | Ngủ | Trong thùng Ngủ | *"Ánh đèn vàng ấm dịu mắt"* |
| `IT_05` | Chồng sách (×2) | `1×1×1` | Bàn / Kệ | **Có** (tối đa 3) | Ngủ, Khách | Vứt sàn Ngủ & Khách | *"Sách thiết kế và tiểu thuyết trinh thám"* |
| `IT_06` | Đồng hồ báo thức | `1×1×1` | Bàn / Tủ thấp | Không | Ngủ | Vứt sàn Ngủ | *"Báo thức đặt 6:30, 6:35 và 6:40"* |
| `IT_07` | Tranh phong cảnh | `2×1×3` | Treo tường | Không | Ngủ, Khách | Trong thùng Ngủ | *"Mua trong chuyến đi Đà Lạt năm ngoái"* |
| `IT_08` | Chậu cây mini (×2) | `1×1×2` | Bàn / Kệ / Sàn | Không | Ngủ, Khách, Bếp | Trong thùng Khách & Bếp | *"Cây sen đá dễ sống, ít cần tưới"* |
| `IT_09` | Khung ảnh cưới | `1×1×2` | Bàn / Kệ | Không | Khách, Ngủ | Trong thùng Khách | *"Ảnh cưới cười tít mắt của Minh & Lan"* *(Yêu cầu khách)* |
| `IT_10` | Gối tựa Sofa (×2) | `1×1×1` | Bề mặt (Sofa) | Không | Khách | 1 vứt sàn Khách, 1 vứt nhầm ở **Ngủ** | *"Gối màu xanh rêu hợp tông tường"* |
| `IT_11` | Điều khiển TV | `1×1×1` | Bàn / Sofa | Không | Khách | Vứt sàn Khách | *"Luôn biến mất mỗi khi cần tìm"* |
| `IT_12` | Loa Bluetooth | `1×1×1` | Bàn / Kệ | Không | Khách, Ngủ | Trong thùng Khách | *"Chuyên mở nhạc Lofi tối cuối tuần"* |
| `IT_13` | Đồng hồ treo tường | `2×1×2` | Treo tường | Không | Khách, Bếp | Trong thùng Khách | *"Tiếng tích tắc rất êm tai"* |
| `IT_14` | Bình hoa thủy tinh | `1×1×2` | Bàn / Kệ | Không | Khách, Bếp | Trong thùng Khách | *"Vừa mới mua hôm qua"* |
| `IT_15` | Bộ hộp Skincare | `1×1×2` | Bàn / Kệ | Không | Tắm, Ngủ | Vứt nhầm trên bàn trà **Khách** | *"Bộ dưỡng da tối của chị Lan"* |
| `IT_16` | Nồi nấu canh | `2×2×2` | Bếp / Kệ bếp | Không | Bếp | Trong thùng Bếp | *"Nồi gang nấu canh chua cực ngon"* |
| `IT_17` | Chảo chống dính | `2×2×1` | Bếp / Kệ bếp | Không | Bếp | Vứt sàn Bếp | *"Chuyên làm trứng ốp la buổi sáng"* |
| `IT_18` | Chồng đĩa sứ (×2) | `1×1×1` | Bàn / Kệ bếp | **Có** (tối đa 3) | Bếp | Trong thùng Bếp | *"Bộ đĩa gốm Bát Tràng đặt mua chung"* |
| `IT_19` | Cốc sứ đôi (×2) | `1×1×2` | Bàn / Kệ bếp | Không | Bếp | 1 ở Bếp, 1 vứt nhầm ở **Phòng Ngủ** | *"Cốc đôi in hình mèo béo"* |
| `IT_20` | Bộ hũ gia vị | `1×1×1` | Kệ bếp / Bàn ăn | Không | Bếp | Trong thùng Bếp | *"Muối, tiêu và đường phèn"* |
| `IT_21` | Ấm đun siêu tốc | `1×1×2` | Kệ bếp | Không | Bếp | Vứt sàn Bếp | *"Cứu tinh cho những sáng vội đi làm"* |
| `IT_22` | Thớt gỗ | `2×1×1` | Kệ bếp | Không | Bếp | Trong thùng Bếp | *"Thớt gỗ nghiến rất chắc tay"* |
| `IT_23` | Chai dầu gội & Sữa tắm (×2) | `1×1×2` | Kệ tắm / Bồn tắm | Không | Tắm | Trong thùng Tắm | *"Mùi hương bưởi và bạc hà mát lạnh"* |
| `IT_24` | Cốc bàn chải đánh răng | `1×1×2` | Lavabo / Kệ tắm | Không | Tắm | Vứt sàn Tắm | *"Hai chiếc bàn chải xanh và hồng"* |
| `IT_25` | Khăn tắm gấp gọn (×2) | `2×1×1` | Kệ tắm / Máy giặt | **Có** (tối đa 2) | Tắm | 1 trong thùng Tắm, 1 vứt nhầm ở **Ngủ** | *"Khăn cotton mềm mới giặt thơm phức"* |
| `IT_26` | Cuộn giấy vệ sinh (×2) | `1×1×1` | Kệ tắm | **Có** (tối đa 2) | Tắm | Trong thùng Tắm | *"Dự trữ sẵn cho yên tâm"* |
| `IT_27` | Chai nước giặt | `1×1×2` | Kệ tắm / Sàn cạnh máy giặt | Không | Tắm | Vứt sàn Tắm | *"Mùi nắng mai dịu nhẹ"* |
| `IT_28` | Gương tròn treo tường | `2×1×2` | Treo tường | Không | Tắm | Trong thùng Tắm | *"Treo ngay phía trên bồn rửa mặt"* |

*(Ghi chú: 5 món bị để **nhầm phòng** được tô đậm ở cột Vị trí ban đầu — đảm bảo người chơi luôn có lý do thú vị để dùng Khay mang đi và lái nhân vật di chuyển qua lại giữa 4 phòng!)*

---

## PHẦN 7: GIAO DIỆN NGƯỜI DÙNG & TRẢI NGHIỆM (*UI / UX & WIREFRAMES*)

### 7.1. Phác thảo bố cục màn hình (*Wireframe* — Độ phân giải chuẩn `1920×1080` / `1280×720`)

**A. Màn hình Chế độ Đi lại (*Explore Mode*):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│ [Nhà #1: Minh & Lan]                                   [Cài đặt ⚙]  │
│ [Tiến độ: 1/4 Phòng ✓]                                               │
│                                                                      │
│                         (Toàn cảnh Ngôi nhà                          │
│                        Isometric + Nhân vật                          │
│                        + Các cửa có icon)                            │
│                                                                      │
│ [Tab: Giấy yêu cầu 📋]                    [Khay mang đi: 2/6 🧺]     │
└──────────────────────────────────────────────────────────────────────┘
```

**B. Màn hình Chế độ Xếp đồ trong phòng (*Unpacking Mode*):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│ [← Ra ngoài (Esc)]   [PHÒNG NGỦ — Còn 1 thùng, 2 rác]  [Kiểm tra ✓]  │
│                                                                      │
│                                                       ┌────────────┐ │
│             (Camera Zoom sát vào Phòng Ngủ,           │ KHAY MANG  │ │
│              các phòng khác làm tối mờ)               │  ĐI (2/6)  │ │
│                                                       │ [Nồi] [Gối]│ │
│                                                       │  [ ]  [ ]  │ │
│                                                       │  [ ]  [ ]  │ │
│                                                       └────────────┘ │
│  [Tên món đồ đang rê chuột + 1 dòng ghi chú kỷ niệm nhỏ]             │
│  (Chuột trái: Lấy/Đặt  |  Chuột phải / R: Xoay  |  Esc: Ra ngoài)    │
└──────────────────────────────────────────────────────────────────────┘
```

### 7.2. Phản hồi trực quan (*Visual Feedback / Signifiers*)
- **Rê chuột lên đồ nhặt được:** Viền trắng sáng nhẹ quanh đồ + hiện tên & dòng ghi chú ngắn ở cạnh dưới.
- **Đang cầm đồ di chuyển:**
  - Bóng đổ màu **Xanh lá nhạt** = Vị trí đặt hợp lệ.
  - Bóng đổ màu **Đỏ nhạt** = Vị trí bị chặn / không hợp lệ.
- **Thả đồ thành công:** Đồ vật nhún nhẹ (*Squash & Stretch*: giãn ngang `1.1x`, nén dọc `0.9x` trong `0.15 giây`) + tóe 3–4 hạt bụi nhỏ.
- **Phòng hoàn thành:** Viền phòng lóe sáng vàng ấm + dấu ✓ xanh hiện trên cánh cửa ngoài hành lang.

---

## PHẦN 8: ĐỊNH HƯỚNG MỸ THUẬT (*ART DIRECTION*)

*(Chi tiết kỹ thuật vẽ và quy trình AI + Aseprite/Pixelorama nằm trong tài liệu riêng [02_HuongDan_ThietKe_Asset_Isometric.md](file:///d:/LT%20Game/BeOCD/Docs/02_HuongDan_ThietKe_Asset_Isometric.md))*

- **Phong cách:** Pixel Art Isometric `2:1` ấm cúng (*Cozy Pastel & Warm Wood*).
- **Bảng màu chủ đạo (*Color Palette*):** Dùng chung 1 bảng **32–48 màu** (tông gỗ mật ong, kem sữa, xanh rêu dịu, xanh da trời nhạt cho phòng tắm), viền nét `1 px` màu nâu đậm (không dùng đen tuyền).
- **Ánh sáng (*Lighting*):** Dùng **URP 2D Light** tạo ánh nắng xiên nhẹ qua cửa sổ và ánh vàng ấm từ đèn ngủ/đèn đứng.
- **Hoạt ảnh (*Animations*):**
  - 2 Nhân vật (Nam & Nữ): `Idle` (2 khung), `Walk` (4 khung), `CarryWalk` (4 khung) — vẽ 2 hướng chéo rồi dùng `Flip X` thành 4 hướng.
  - Thùng giấy: 3 trạng thái (Đóng / Mở / Biến mất).
  - Cánh cửa: Đóng / Mở hé.

---

## PHẦN 9: ĐỊNH HƯỚNG ÂM THANH (*AUDIO DIRECTION*)

| Nhóm | Tên sự kiện | Mô tả âm thanh | Nguồn |
|---|---|---|---|
| **Nhạc nền (*BGM*)** | Nhạc nền chính | Acoustic / Piano Lofi êm dịu, lặp mượt (*Loop*) | Tận dụng `HomeLoop.ogg` |
| **Di chuyển** | Bước chân & Mở cửa | Tiếng bước chân nhẹ trên gỗ, tiếng tay nắm cửa gỗ | Tạo/tìm thêm (2 SFX) |
| **Xếp đồ (*ASMR*)** | Đặt đồ theo chất liệu | 3 tiếng khác nhau: **Gỗ** (*cộc*), **Sứ/Kính** (*cạch*), **Vải/Gối** (*bụp êm*) — tự động đổi nhẹ cao độ (`Pitch 0.95–1.05`) để nghe không chán | Tận dụng `Place.wav`, `Cloth.wav` + thêm 2 SFX |
| **Tương tác** | Khui thùng / Xoay đồ / Dọn rác | Tiếng rọc băng keo, tiếng *tách* nhẹ khi xoay, tiếng chổi/vò túi rác | Tận dụng `Click.wav`, `Sweep.wav` + thêm 1 SFX |
| **Trạng thái** | Đặt sai / Hoàn thành phòng / Xong nhà | Tiếng *bụp* trầm nhẹ khi sai; tiếng chuông gió ấm khi xong phòng & xong nhà | Tận dụng `Ready.wav` |

---

## PHẦN 10: YÊU CẦU KỸ THUẬT & HỆ THỐNG LƯU GAME (*TECHNICAL SPECS & SAVE*)

- **Engine:** Unity 2D (URP), sử dụng **2 nấc khung nhìn Pixel Perfect** sắc nét trên màn PC Full HD `1920×1080`:
  - *Chế độ Đi lại (Explore):* `960 × 540` (phóng đúng `2×`, thấy trọn 100% cả ngôi nhà 4 phòng).
  - *Chế độ Xếp đồ (Unpacking):* Zoom mượt vào `640 × 360` (phóng đúng `3×`, căn phòng chiếm ~80% chiều cao màn hình).
  - Mục tiêu **60 FPS ổn định**.
- **Định dạng Lưu game (*Save Schema* — lưu file `save_house01.json`):**
  ```json
  {
    "selectedCharacter": "Female",
    "currentHouseId": "House_01",
    "completedRooms": ["Bathroom"],
    "carryTrayItemIds": ["IT_03"],
    "placedItems": [
      { "itemId": "IT_02", "roomId": "Bedroom", "pos": [4, 4, 2], "rotation": 0 }
    ],
    "remainingTrashIds": ["TRASH_01"],
    "unpackedBoxCounts": { "BOX_BED": 3 }
  }
  ```
- **Thời điểm tự động lưu (*Auto-save*):** Mỗi khi người chơi thoát ra khỏi 1 căn phòng và khi hoàn thành 1 phòng.

---

## PHẦN 11: TRẢI NGHIỆM NGƯỜI CHƠI MỚI (*ONBOARDING / TUTORIAL*)

Không dùng bảng chữ dài lê thê! Hướng dẫn người chơi tự hiểu trong **2 phút đầu tiên** bằng gợi ý trực quan ngay trên màn hình:
1. **Giây 0–15 (Hành lang):** Hiện 4 phím mờ `[W A S D]` bên cạnh nhân vật. Khi nhân vật di chuyển 2 bước → phím mờ tự biến mất.
2. **Giây 15–30 (Cửa Phòng Tắm — phòng nhỏ nhất):** Cửa Phòng Tắm sáng viền nhẹ, lại gần hiện `[E] Vào Phòng Tắm`.
3. **Giây 30–90 (Trong Phòng Tắm):**
   - Mũi tên nhỏ chỉ vào **Túi rác** → click 1 cái dọn sạch.
   - Mũi tên chỉ vào **Thùng giấy** → click rút ra **Cuộn giấy vệ sinh** → hiện dòng nhỏ `[Chuột phải / R] để xoay` → thả lên kệ tắm.
4. **Giây 90–120 (Dạy Khay mang đi):** Khi gặp món đồ để nhầm phòng đầu tiên (ví dụ *Khăn tắm nằm trong Phòng Ngủ*), hiện mũi tên nhẹ chỉ sang **Khay mang đi** góc phải kèm chú thích *"Đồ phòng khác? Thả vào đây để mang đi nhé!"*.

---

## PHẦN 12: PHẠM VI, PHÂN CÔNG NHÓM 4 NGƯỜI & KIỂM THỬ (*SCOPE, TEAM & QA*)

### 12.1. Phân chia Phạm vi (*In-Scope* vs *Out-of-Scope*)
- **CÓ LÀM trong bản MVP (Đồ án):**
  - 1 Ngôi nhà hoàn chỉnh (Hành lang + 4 Phòng: Ngủ, Khách, Bếp, Tắm).
  - 2 Nhân vật (Nam / Nữ mặc tạp dề), di chuyển `WASD + E`, Zoom Camera mượt 2 nấc (`960×540` ↔ `640×360`), đồng nhất 100% tọa độ.
  - Hệ thống Khối hộp 3D (`2×2` sub-grid), xoay 4 hướng, xếp chồng, treo tường, Khay mang đi, 32 món đồ + 4 thùng giấy + 8 rác.
  - Kiểm tra đúng/sai, ảnh Trước & Sau khi dọn, Lưu/Tải game, Âm thanh đầy đủ.
- **CHƯA LÀM ở bản MVP (*Out-of-Scope* — để mở rộng sau đồ án):**
  - Di chuyển đồ nội thất to (giường, tủ lạnh...).
  - Ngôi nhà #2, #3 (Cô gái họa sĩ, Ông bà già).
  - Cửa hàng mua đồ, thú cưng di chuyển tự do, chế độ Click chuột tự đi (*Click-to-Move*).

### 12.2. Gợi ý Phân công cân đối cho Nhóm 4 người (4–5 tuần)
- **Thành viên 1 — Lập trình Lõi 3D (*Core Gameplay Dev*):** Hệ thống Lưới 3D (`RoomGrid3D`), khối hộp va chạm 3D, kéo–thả, xoay 4 hướng, xếp chồng, sắp xếp đè hình (*Depth Sorting*) và luật kiểm tra Đúng/Sai của phòng.
- **Thành viên 2 — Lập trình Hệ thống & Luồng game (*Systems Dev*):** Nhân vật `WASD`, Cánh cửa + Zoom Camera mượt 2 nấc, Thùng giấy, Khay mang đi, hệ thống Lưu/Tải game JSON và tính năng chụp ảnh Trước & Sau khi dọn.
- **Thành viên 3 — Mỹ thuật Môi trường & Đồ vật (*Environment & Prop Artist*):** Dùng AI + Photopea + Aseprite/Pixelorama tạo gạch sàn/tường 4 phòng, đồ nội thất cố định (1 hướng), 32 món đồ tương tác, 4 thùng giấy & rác, lắp bản đồ `Isometric Tilemap`.
- **Thành viên 4 — Nhân vật, Giao diện UI, Âm thanh & Kiểm thử (*Character/UI/Audio & QA*):** Làm 2 nhân vật Nam/Nữ mặc tạp dề, thiết kế toàn bộ giao diện UI (Menu, Chọn nhân vật, HUD, Khay mang đi, Tờ ghi chú, màn Trước & Sau), xử lý âm thanh ASMR + hiệu ứng hạt/ánh sáng, viết lời thoại ghi chú và chạy 12 kịch bản kiểm thử (`TC01–TC12`).

### 12.3. Rủi ro lớn nhất & Cách phòng tránh (*Risk Matrix*)
1. **Lỗi hình vẽ đè sai thứ tự (*Depth Sorting*):** *Cách né:* Code & test kỹ bằng 6 khối hộp tạm ở Tuần 1–2 trước khi vẽ ảnh thật.
2. **Ảnh AI bị lệch góc Isometric `2:1` hoặc lệch màu:** *Cách né:* Bắt buộc dùng chung 1 **Khung hộp mẫu (`Template`)** và ép chung 1 **Bảng màu (`Palette`)** trong Aseprite/Pixelorama.
3. **Vỡ tiến độ do vẽ quá nhiều đồ:** *Cách né:* Đồ nội thất to cố định **chỉ vẽ 1 hướng duy nhất** (tiết kiệm 40% công vẽ); đồ nhỏ đối xứng (cốc, chậu cây, chai lọ) chỉ cần vẽ 1 ảnh `_Front`.

### 12.4. Bộ Kịch bản Kiểm thử Nghiệm thu (*QA Acceptance Test Cases*)
| Mã | Kịch bản kiểm thử | Kết quả bắt buộc đạt |
|---|---|---|
| `TC01` | Chọn nhân vật Nam / Nữ ở màn hình New Game | Nhân vật đúng giới tính xuất hiện tại Hành lang mặc tạp dề BeOCD |
| `TC02` | Lái nhân vật `WASD` đâm vào tường & góc cửa | Nhân vật dừng mượt, không đi xuyên tường, không kẹt góc |
| `TC03` | Đứng trước 4 cánh cửa bấm `E`, sau đó bấm `Esc` | Camera phóng to mượt vào đúng phòng; bấm `Esc` thu nhỏ mượt về Hành lang |
| `TC04` | Xếp 5 món đồ trong phòng rồi bấm `Esc` ra ngoài | Trên Bản đồ to, cả 5 món đồ giữ nguyên chính xác 100% vị trí & hướng xoay |
| `TC05` | Đặt Cốc lên mặt Bàn làm việc, đặt Sách chồng lên Sách | Tự động nâng đúng độ cao bề mặt, không xuyên mặt bàn, hiển thị đè hình đúng |
| `TC06` | Thử nhấc quyển sách dưới đáy khi trên nó còn sách khác | Bị chặn, rung nhẹ, hiện thông báo nhắc lấy đồ phía trên ra trước |
| `TC07` | Đang cầm món đồ trên chuột rồi bấm `Esc` | Món đồ tự quay về vị trí cũ, không bị biến mất |
| `TC08` | Bỏ đồ nhầm phòng vào Khay mang đi → đi sang phòng khác lấy ra đặt | Số lượng trên Khay giảm đúng, đồ xuất hiện bình thường ở phòng mới |
| `TC09` | Cố đặt đồ vào vùng trước cửa ra vào hoặc ngoài tường | Bóng đỏ báo sai, không cho thả xuống |
| `TC10` | Xếp hết thùng nhưng để Cốc dưới sàn hoặc để Nồi trong Phòng Tắm | Món sai nhấp nháy viền đỏ kèm gợi ý; sửa đúng thì phòng chuyển ✓ xanh |
| `TC11` | Thoát game rồi bấm *Chơi Tiếp (Continue)* | Khôi phục nguyên vẹn 100% vị trí đồ, tiến độ phòng và đồ trong Khay |
| `TC12` | Hoàn thành cả 4/4 phòng | Hiện màn hình tổng kết so sánh ảnh **Trước & Sau khi dọn** + lời cảm ơn |
