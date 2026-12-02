# TÀI LIỆU THIẾT KẾ GAME (GDD v2.1 — CHUẨN 12 PHẦN)
# TÊN GAME: BeOCD

| Thông tin tài liệu | Chi tiết |
|---|---|
| **Tên dự án** | **BeOCD** *(Trò chơi dọn dẹp & giải đố sắp xếp ngăn nắp 2.5D Isometric)* |
| **Phiên bản tài liệu** | `v2.1` — Tài liệu sống (*Living Document — cập nhật xuyên suốt quá trình làm game*) |
| **Bối cảnh phát triển** | Đồ án môn học — Nhóm **4 thành viên** |
| **Nền tảng & Công cụ** | PC (Windows) — **Unity 2D (URP)** *(Unity `6000.6.0f1` — bộ dựng hình 2D có ánh sáng ấm cúng)* |
| **Ngôn ngữ trong game** | **Tiếng Việt 100%** |
| **Phạm vi bản đầu (MVP)** | **MVP** *(phiên bản hoàn chỉnh gọn nhẹ đầu tiên)*: **Ngôi nhà #1 hoàn chỉnh** (1 Hành lang + 4 Phòng + ~28 đồ Isometric ngoài phòng + **6 Hộc tủ/Ngăn kéo OCD cận cảnh** với ~48 món đồ chi tiết) |

### Lịch sử phiên bản (*Version History*)
| Phiên bản | Ngày | Nội dung thay đổi chính |
|---|---|---|
| `v1.0` | 30/11/2026 | Chuyển đổi sang ý tưởng **BeOCD** — Toàn bộ Isometric 2.5D (`2:1`), chủ đề Dịch vụ dọn nhà thuê, Khối hộp va chạm 3D. |
| `v2.0` | 01/12/2026 | Nâng cấp GDD chuẩn 12 phần cho nhóm 4 người; chốt 4 phòng (thêm Phòng Tắm), 2 nhân vật Nam/Nữ mặc tạp dề, đồ nội thất to cố định, Camera 2 nấc (`960×540` ↔ `640×360`). |
| `v2.1` | 02/12/2026 | **Nâng cấp Hệ thống 3 Tầng Zoom** (Nhà Isometric → Phòng Isometric 3D → **Cận cảnh 6 Tủ/Ngăn kéo OCD** xếp màu, ghép đôi tất, xếp cỡ bát đĩa & bút vở), bổ sung **Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*)** khi thoát tủ, chèn 3 ảnh Concept & Bảng màu Hex chuẩn. |

> **Quy ước đọc tài liệu:** Mọi thuật ngữ chuyên ngành làm game đều có giải thích ngắn bằng tiếng Việt đời thường ngay bên cạnh trong dấu ngoặc đơn `(...)`.

---

## PHẦN 1: TÓM TẮT ĐIỀU HÀNH (*EXECUTIVE SUMMARY*)

### 1.1. Câu giới thiệu cốt lõi (*Elevator Pitch*)
**BeOCD** là trò chơi mô phỏng dọn dẹp và giải đố sắp xếp 2.5D phong cách **Pixel Art Isometric** *(tranh điểm ảnh góc chiếu xiên 2:1)* mang tính thư giãn. Người chơi vào vai nhân viên dịch vụ dọn nhà thuê **BeOCD**, lái nhân vật đi mở cửa từng phòng đang bừa bộn, khui thùng giấy, mang đồ bị để nhầm về đúng phòng, xếp đồ ngoài phòng bằng **Khối hộp va chạm 3D** *(3D Bounding Box)*, và đặc biệt **mở cận cảnh từng tủ quần áo, ngăn kéo tất, ngăn kéo bàn học, tủ bếp, tủ phòng tắm** để sắp xếp chi tiết theo màu sắc, kích cỡ và cặp đôi chuẩn "OCD" — rồi bước ra ngoài thấy toàn bộ căn nhà và cả dải màu trong tủ bừng sáng ngăn nắp ngay trước mắt.

### 1.2. Ba Trụ cột Thiết kế (*Design Pillars*)
1. **Ngăn nắp chuẩn OCD cực đã tay (*OCD Tactile Satisfaction*):** Vừa đã tay khi xếp đồ 3D ngoài phòng, vừa thỏa mãn tột độ khi mở tủ xếp áo *đỏ ra đỏ – xanh ra xanh*, ghép đôi tất, xếp đĩa to dưới – đĩa nhỏ trên, kèm âm thanh **ASMR** *(âm thanh đặt đồ chân thực nghe thư giãn)*.
2. **Thuần thư giãn, không áp lực (*Zero-Stress Cozy*):** Không đếm giờ, không phạt tiền, không thua cuộc (*Game Over*).
3. **Đồng nhất & Kể chuyện qua đồ vật (*Consistency & Environmental Storytelling*):** Mọi món đồ ngoài phòng giữ nguyên 100% vị trí khi thu nhỏ Camera; màu sắc bạn xếp trong tủ quần áo / kệ sách **tự động hiện đúng thứ tự màu đó** ngay khi thoát ra ngoài phòng!

### 1.3. Điểm khác biệt (*USP — Unique Selling Proposition*) & Tham chiếu (*Reference*)
- **Tham chiếu:** Lấy cảm hứng từ độ sâu xếp đồ 3D của ***Unpacking*** và sự thỏa mãn sắp xếp theo màu/cỡ/cặp của ***A Little to the Left***.
- **3 Điểm khác biệt riêng của BeOCD:**
  1. **Hệ thống 3 Tầng Zoom liền mạch:** Toàn cảnh Nhà Isometric (`WASD + E`) → Phóng to Phòng Isometric (Khối hộp 3D) → Mở cận cảnh Ngăn kéo/Tủ OCD (2D sắc nét, dễ nhìn từng cây bút, chiếc tất, màu áo).
  2. **Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*):** Thoát khỏi cận cảnh Tủ quần áo hay Kệ sách, hình ảnh cái tủ ngoài phòng Isometric lập tức **tô đúng dải màu theo thứ tự người chơi vừa xếp**!
  3. **Cơ chế nhân vật chuyển đồ liên phòng & Dịch vụ dọn nhà đa khách hàng:** Ôm **Khay mang đi** *(Carry Tray)* chạy qua hành lang trả đồ bị vứt nhầm phòng cho từng gia đình khách hàng khác nhau.

### 1.4. Đối tượng người chơi (*Target Audience*)
- Người chơi PC phổ thông, học sinh/sinh viên, dân văn phòng (15–35 tuổi) thích game nhẹ nhàng (*Cozy Game*) và giải đố ngăn nắp.
- Thời lượng chơi dự kiến cho Ngôi nhà #1 (MVP): **20–30 phút**.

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
   [Chọn Nhân vật: Nam / Nữ mặc tạp dề] ──▶ [Bảng Đơn Hàng: Nhà #1]
                                                     │
                                                     ▼
                                     [TẦNG 1: Đi lại toàn nhà (Explore)]
                                         │        ▲               │
                             (Bấm E ở cửa)│       │(Esc)          │(Xong 4/4 phòng)
                                         ▼        │               ▼
                                 [TẦNG 2: Phòng Isometric]   [Màn Tổng Kết:
                                   (Khối hộp 3D ngoài)        Trước & Sau]
                                         │        ▲
                          (Click mở tủ / │        │(Esc / Đóng tủ
                           ngăn kéo hé)  ▼        │ + Đồng bộ màu!)
                                 [TẦNG 3: Cận cảnh Tủ /
                                   Ngăn kéo OCD 2D]
```

### 2.2. Ba tầng Vòng lặp chơi (*Micro / Core / Meta Loop*)
- **Vòng lặp Vi mô (*Micro Loop* — 2–5 giây):** Kéo món đồ → Xoay (ở Tầng 2) hoặc xếp đúng màu/cặp/ô (ở Tầng 3) → Thả xuống nghe tiếng *cộc/sột soạt* + hiệu ứng nhún nhẹ.
- **Vòng lặp Chính (*Core Loop* — 5–8 phút/phòng):** Lái nhân vật tới cửa bấm `E` → Dọn rác, khui thùng, xếp đồ ngoài phòng 3D, bỏ đồ nhầm phòng vào Khay mang đi → Click mở từng Tủ/Ngăn kéo đang hé bừa bộn để xếp chi tiết chuẩn OCD → Đóng tủ thấy tủ ngoài phòng gọn đẹp đúng dải màu → Hoàn thành phòng → Thoát ra hành lang thấy phòng bừng sáng.
- **Vòng lặp Dài hạn (*Meta Loop*):** Hoàn thành 4/4 phòng của khách hàng #1 → Xem ảnh so sánh **Trước & Sau khi dọn** + Lời cảm ơn → Mở khóa khách hàng tiếp theo (sau MVP).

---

## PHẦN 3: CƠ CHẾ CHƠI CHI TIẾT (*GAMEPLAY MECHANICS & SYSTEMS*)

### 3.1. Bảng Điều khiển (*Input Mapping*)

| Tầng / Chế độ | Phím / Chuột | Hành động |
|---|---|---|
| **Tầng 1 — Đi lại (*Explore*)** | `W / A / S / D` hoặc Mũi tên | Di chuyển nhân vật dọc theo hành lang Isometric |
| **Tầng 1 — Đi lại (*Explore*)** | `E` | Mở cửa vào phòng (khi đứng trong vùng cửa) / Đọc tờ giấy yêu cầu |
| **Tầng 1 — Đi lại (*Explore*)** | `Tab` | Bật/Tắt nhanh Tờ giấy yêu cầu & Tiến độ 4 phòng |
| **Tầng 2 — Phòng 3D (*Room*)** | `Chuột trái` | Khui thùng giấy / Nhặt–thả đồ 3D / Dọn rác nhanh / **Click tủ–ngăn kéo để mở Tầng 3** |
| **Tầng 2 — Phòng 3D (*Room*)** | `Chuột phải` hoặc `R` | Xoay món đồ đang cầm theo **4 hướng** *(90° mỗi lần)* |
| **Tầng 3 — Cận cảnh Tủ (*OCD*)** | `Chuột trái` | Kéo–thả xếp áo theo màu, ghép đôi tất, xếp bút/vở/bát/đĩa/muỗng/chai lọ vào đúng ô |
| **Tầng 3 — Cận cảnh Tủ (*OCD*)** | `Chuột phải` hoặc `R` | Xoay ngang/dọc đồ trong ngăn kéo (như vở, thước, khăn gấp nếu cần) |
| **Tầng 2 & Tầng 3** | `Esc` hoặc nút `[Đóng / Ra ngoài]` | Từ Tầng 3 → Đóng tủ về Tầng 2 (đồng bộ màu/trạng thái); Từ Tầng 2 → Thu nhỏ Camera về Tầng 1 |
| **Mọi lúc** | `P` | Mở menu Tạm dừng (*Pause*) |

### 3.2. Máy Trạng thái Trò chơi (*Game State Machine*)
1. `EXPLORE` *(Tầng 1)*: Nhận `WASD`, `E`, `Tab`. Camera ở mức rộng `960×540`.
2. `TRANSITION_ZOOM`: Khóa phím `0.4 giây` khi Camera zoom mượt giữa Tầng 1 và Tầng 2.
3. `ROOM_3D_IDLE` & `ROOM_3D_HOLDING` *(Tầng 2)*: Dùng chuột xếp đồ Khối hộp 3D ngoài phòng, mở thùng, dọn rác, thả đồ nhầm phòng vào Khay, hoặc click vào Tủ/Ngăn kéo để mở Tầng 3.
4. `CLOSEUP_OCD_IDLE` & `CLOSEUP_OCD_HOLDING` *(Tầng 3)*: Mở bảng cận cảnh 2D của 1 hộc tủ/ngăn kéo cụ thể; tạm khóa tương tác bên ngoài phòng; khi đóng lại sẽ chạy kiểm tra luật OCD + cập nhật hình ảnh tủ ở Tầng 2.
5. `HOUSE_COMPLETE`: Kích hoạt khi cả 4/4 phòng hoàn thành → hiện màn tổng kết Trước & Sau.

### 3.3. Hệ thống Khối hộp va chạm 3D ở Tầng 2 (*3D Bounding Box Grid*)
- **Lưới 2 tầng (độ mịn `2×2`):**
  - **Ô sàn lớn (*Macro Tile*):** `64 × 32 pixel` (lát sàn, dựng tường, cửa, đường đi nhân vật).
  - **Ô con đặt đồ (*Sub-grid*):** `32 × 16 pixel` (chia mỗi ô lớn thành `2×2`).
  - **Bước chiều cao (*Height Step*):** `8 pixel` mỗi tầng `y`.
- **Công thức đổi tọa độ 3D `(x, y, z)` sang màn hình 2D** *(với Unity `PPU = 64`)*:
  - `worldX = (x - z) * 0.25`
  - `worldY = (x + z) * 0.125 + y * 0.125`
- **Quy tắc đồ cố định & đồ di chuyển:**
  - **Đồ nội thất to cố định (*Fixed Furniture*):** Giường, Sofa, Tủ quần áo, Bàn làm việc, Kệ sách, Tủ lạnh, Bếp, Tủ bếp, Bàn ăn, Lavabo, Bồn tắm, Máy giặt — đặt cố định sẵn, người chơi **không nhấc đi**, dùng bề mặt trên của chúng để xếp đồ 3D (Tầng 2) và click vào ngăn kéo/cánh tủ để mở cận cảnh (Tầng 3).

### 3.4. Hệ thống Cận cảnh Tủ/Ngăn kéo & Đồng bộ màu ở Tầng 3 (*Close-Up OCD & Visual Sync*)
Mỗi Ngôi nhà #1 có **6 Hộc tủ / Ngăn kéo OCD** chi tiết. Khi người chơi xếp xong và bấm đóng cận cảnh:
- **Với Tủ mở / Kệ hở (Tủ quần áo & Kệ sách) — Kỹ thuật *Dynamic Mini-Color Sync*:**
  - Trên tủ quần áo Isometric ở Tầng 2 gắn sẵn **8 miếng áo mini màu trắng**; trên Kệ sách Isometric gắn sẵn **8 gáy sách mini màu trắng**.
  - Khi đóng Tầng 3, code đọc chính xác danh sách màu người chơi vừa xếp (ví dụ `[Đỏ, Đỏ, Vàng, Vàng, Xanh, Xanh, Trắng, Trắng]`) rồi **tô lại màu (`SpriteRenderer.color`) lên đúng 8 ô mini ngoài phòng**!
  - 👉 Dù người chơi thích xếp *Đỏ trước – Xanh sau* hay *Xanh trước – Đỏ sau*, thoát ra ngoài **tủ Isometric hiện đúng y hệt thứ tự màu họ vừa xếp!**
- **Với Ngăn kéo kín / Tủ bếp & Tủ tắm — Kỹ thuật *State Sprite Swap*:**
  - *Chưa dọn:* Ngăn kéo bị **kéo hé lửng ra** thấy đồ (tất, bút, muỗng đũa) thò lộn xộn ra ngoài + có dấu chấm tròn vàng nhỏ gợi ý bấm vào.
  - *Đã dọn chuẩn OCD:* Thoát Tầng 3 ra, ngăn kéo **khép kín phẳng phiu** (hoặc tủ kính lộ chồng bát đĩa thẳng tắp) + lóe tia lấp lánh ✓ xanh!

### 3.5. Quy tắc xử lý các Tình huống biên (*Edge Cases*)
| Tình huống biên (*Edge Case*) | Quy tắc xử lý chính thức của BeOCD |
|---|---|
| **1. Nhấc món đồ đang có đồ khác đè lên trên** *(ở Tầng 2)* | **CHẶN KHÔNG CHO NHẤC.** Đồ rung nhẹ + hiện nhắc *"Hãy lấy đồ phía trên ra trước nhé!"*. |
| **2. Đang cầm đồ trên chuột mà bấm `Esc` thoát phòng / đóng tủ** | Món đồ **TỰ QUAY VỀ VỊ TRÍ CŨ** (trong phòng, trong thùng, hoặc trong hộc tủ) — không bao giờ bị mất đồ. |
| **3. Khay mang đi (*Carry Tray*) đầy** *(tối đa **6 món**)* | Chặn thêm đồ, báo *"Khay đang đầy (6/6), hãy mang sang phòng khác đặt bớt nhé!"*. |
| **4. Đặt đồ Tầng 2 vào vùng mở cửa phòng (`2×2` ô con trước cửa)** | Bóng đổ chuyển đỏ, không cho đặt để nhân vật luôn mở cửa đi qua được. |
| **5. Mở Tủ/Ngăn kéo Tầng 3 khi tay đang cầm đồ ở Tầng 2** | Tạm không cho mở tủ bằng cú click đó (phải thả món đang cầm xuống hoặc bỏ vào Khay trước rồi mới click mở tủ). |
| **6. Xếp áo màu ngược chiều (Xanh trước – Đỏ sau thay vì Đỏ trước – Xanh sau)** | **VẪN HỢP LỆ 100%!** Luật nhóm màu chỉ kiểm tra *"tất cả áo cùng màu có đứng liền kề thành 1 cụm không bị xen kẽ không"* — tôn trọng sáng tạo của người chơi! |

### 3.6. Luật Kiểm tra Hoàn thành Phòng (*Room Validation Rules*)
Một phòng chuyển sang **Hoàn thành (✓ Xanh)** khi thỏa đủ **5 điều kiện**:
1. Đã khui hết **Thùng giấy** trong phòng.
2. Đã dọn sạch **Rác / Vết bẩn** trong phòng.
3. **100% đồ ngoài phòng (Tầng 2)** nằm đúng phòng hợp lệ, đúng bề mặt (cốc không vứt dưới sàn, tranh dính tường) và đạt yêu cầu riêng của khách.
4. **100% Hộc tủ / Ngăn kéo OCD (Tầng 3)** trong phòng đạt chuẩn ngăn nắp (đúng nhóm màu / đúng cặp đôi / đúng cỡ / đúng khay).
5. Không còn đồ nào của phòng đó nằm kẹt trong Khay mang đi.

---

## PHẦN 4: CỐT TRUYỆN, THẾ GIỚI & NHÂN VẬT (*NARRATIVE & CHARACTERS*)

### 4.1. Hai Nhân vật người chơi (*Playable Characters*)
Người chơi chọn 1 trong 2 nhân viên dịch vụ **BeOCD** mặc đồng phục **áo sơ mi kem + tạp dề xanh rêu có túi trước**:
- **An (Nam):** Tóc nâu cắt gọn, nhanh nhẹn.
- **Nhi (Nữ):** Tóc nâu búi cao gọn gàng, dịu dàng.

![Minh họa Concept 2 nhân vật Nam và Nữ mặc tạp dề đồng phục BeOCD](Images/Concept_03_Characters_Uniform.jpg)
*(Ảnh minh họa Concept — sẽ chuẩn hóa thành Sprite Sheet Pixel Art ở Tuần 2)*

### 4.2. Hồ sơ Khách hàng #1 (Bản MVP — Ngôi nhà #1)
- **Khách hàng:** **Vợ chồng anh Minh & chị Lan** (27–28 tuổi, dân văn phòng bận rộn, cả tuần tăng ca nên phòng bày bừa đồ cá nhân, tủ quần áo rối tung màu sắc, ngăn kéo tất/bút/bếp lộn xộn và còn 4 thùng đồ mới mua chưa kịp khui).
- **Tờ giấy nhắn dán ở Hành lang:**
  1. *"Cảm ơn tiệm BeOCD! Tụi mình bận quá nên nhà cửa thành bãi chiến trường, cả mấy cái tủ và ngăn kéo cũng rối tung hết rồi."*
  2. *"Nhờ bạn dọn giúp cả 4 phòng: xếp gọn đồ bên ngoài, mang mấy món tụi mình bỏ nhầm phòng về đúng chỗ, và **mở từng tủ/ngăn kéo đang hé ra xếp lại chuẩn OCD** giúp tụi mình nhé!"*
  3. *"Nhắn nhỏ: Đặt giúp **Khung ảnh cưới** lên Kệ TV (hoặc Tủ đầu giường) và **Laptop** lên Bàn làm việc nhé!"*

### 4.3. Khách hàng mở rộng (Sau MVP)
- **Ngôi nhà #2 — Cô gái trẻ độc thân (Thảo, họa sĩ minh họa):** Phong cách Pastel sáng, nhiều ngăn kéo màu vẽ, cọ theo cỡ, tranh treo tường.
- **Ngôi nhà #3 — Ông bà lớn tuổi (Ông Tâm & Bà Hoa):** Phong cách Vintage gỗ trầm cổ điển, tủ ấm chén trà, hộp thuốc chia ngăn, đồ chơi của chú mèo già.

---

## PHẦN 5: THIẾT KẾ MÀN CHƠI (*LEVEL DESIGN — NGÔI NHÀ #1*)

### 5.1. Tổng quan Mặt bằng Ngôi nhà #1 (1 Hành lang + 4 Phòng)

![Minh họa Concept Toàn cảnh Ngôi nhà #1 Isometric 4 phòng và Hành lang](Images/Concept_01_House01_Overview.jpg)
*(Ảnh minh họa Concept — Tầng 1: Toàn cảnh Ngôi nhà #1 với 4 phòng phân biệt rõ qua màu sàn/tường, nối bởi Hành lang trung tâm có 4 cánh cửa gỗ)*

![Minh họa Concept Góc nhìn Zoom Phòng Ngủ chế độ Unpacking](Images/Concept_02_Bedroom_UnpackingZoom.jpg)
*(Ảnh minh họa Concept — Tầng 2: Camera phóng to sát vào Phòng Ngủ, các phòng khác làm tối mờ, thùng giấy đóng/mở và đồ xếp trên mặt bàn/giường/tường)*

### 5.2. Cách phân biệt trực quan 4 Phòng & Thùng giấy chưa khui
| Phòng | Kích thước (Ô sàn lớn `64×32`) | Gạch sàn & Tường | Đồ cố định nhận diện (*Landmark*) | Biểu tượng cửa | Hộc tủ / Ngăn kéo OCD (Tầng 3) |
|---|---|---|---|---|---|
| **Hành lang** | `8 × 2` ô | Gỗ sồi sáng + tường kem | Thảm cửa + Bảng ghi chú | Cửa chính | Không |
| **1. Phòng Ngủ** | `6 × 6` ô | Gỗ mật ong + tường kem ấm | Giường, Tủ quần áo, Bàn học | Icon **Giường** | **Tủ #1:** Tủ quần áo (xếp màu)<br>**Tủ #2:** Ngăn kéo tất (ghép đôi)<br>**Tủ #3:** Ngăn kéo Bàn học |
| **2. Phòng Khách** | `7 × 5` ô | Gỗ nâu trầm + thảm kem + tường xanh xô thơm | Sofa, Bàn trà, Kệ TV, Kệ sách | Icon **Sofa** | **Tủ #4:** Kệ sách (xếp màu / chiều cao) |
| **3. Nhà Bếp** | `6 × 5` ô | Gạch ca-rô trắng–kem + tường gạch thẻ trắng | Tủ lạnh, Bếp, Kệ bếp, Bàn ăn | Icon **Dao nĩa** | **Tủ #5:** Tủ bát đĩa & Ngăn kéo muỗng đũa |
| **4. Phòng Tắm** | `4 × 5` ô | Gạch men xanh pastel + tường gạch sứ trắng | Bồn tắm, Lavabo, Máy giặt, Tủ gương | Icon **Giọt nước** | **Tủ #6:** Tủ gương Phòng Tắm (xếp chiều cao) |

**Thùng giấy chưa khui (*Carton Boxes* — 4 thùng, 1 thùng/phòng):**
- Có **nhãn dán icon phòng** / **dải băng keo màu** bên hông để gợi ý đồ bên trong.
- Có **3 trạng thái**: `Box_Closed` *(đóng kín băng keo)* → `Box_Open` *(mở 4 cánh thấy đồ lấp ló)* → tự gấp gọn biến mất khi rút món cuối.

---

## PHẦN 6: BẢNG DỮ LIỆU ĐỐI TƯỢNG (*MASTER ITEM DATA TABLE — NGÔI NHÀ #1*)

*(Tổng cộng **~76 món đồ**: **28 món Isometric ngoài phòng ở Tầng 2** + **48 món chi tiết bên trong 6 Tủ/Ngăn kéo OCD ở Tầng 3** + 4 Thùng giấy + 8 Rác)*

### 6.1. Nhóm A — 28 Món đồ Isometric ngoài phòng (Tầng 2 — Khối hộp 3D)
*(Kích thước hộp 3D tính theo ô con `32×16 px` và tầng cao `8 px`)*:

| Mã ID | Tên món đồ | Hộp 3D `(W×D×H)` | Loại đặt | Phòng hợp lệ | Vị trí ban đầu (Bừa / Thùng) | Ghi chú câu chuyện |
|---|---|---|---|---|---|---|
| `IT_01` | Gối ngủ (×2) | `2×1×1` | Trên Giường | Ngủ | 1 sàn Ngủ, 1 nhầm ở **Khách** | *"Gối bông êm của chị Lan"* |
| `IT_02` | Laptop làm việc | `2×2×1` | Trên Bàn LV | Ngủ | Thùng Ngủ | *"Dán đầy giấy nhớ deadline"* *(Yêu cầu khách)* |
| `IT_03` | Tai nghe chụp tai | `1×1×1` | Bàn / Kệ | Ngủ, Khách | Nhầm trên bàn **Bếp** | *"Anh Minh đeo cày game khuya"* |
| `IT_04` | Đèn ngủ đầu giường | `1×1×2` | Tủ đầu giường | Ngủ | Thùng Ngủ | *"Ánh đèn vàng dịu mắt"* |
| `IT_05` | Đồng hồ báo thức | `1×1×1` | Bàn / Tủ đầu giường | Ngủ | Sàn Ngủ | *"Đặt báo thức 6:30, 6:35, 6:40"* |
| `IT_06` | Tranh phong cảnh | `2×1×3` | Treo tường | Ngủ, Khách | Thùng Ngủ | *"Kỷ niệm chuyến đi Đà Lạt"* |
| `IT_07` | Chậu cây mini (×2) | `1×1×2` | Bàn / Kệ / Sàn | Ngủ, Khách, Bếp | Thùng Khách & Bếp | *"Sen đá dễ sống, ít cần tưới"* |
| `IT_08` | Khung ảnh cưới | `1×1×2` | Kệ TV / Tủ đầu giường | Khách, Ngủ | Thùng Khách | *"Ảnh cưới Minh & Lan"* *(Yêu cầu khách)* |
| `IT_09` | Gối tựa Sofa (×2) | `1×1×1` | Trên Sofa | Khách | 1 sàn Khách, 1 nhầm ở **Ngủ** | *"Gối màu xanh rêu hợp tường"* |
| `IT_10` | Điều khiển TV | `1×1×1` | Bàn trà / Kệ TV | Khách | Sàn Khách | *"Luôn trốn mất khi cần tìm"* |
| `IT_11` | Loa Bluetooth | `1×1×1` | Bàn / Kệ TV | Khách, Ngủ | Thùng Khách | *"Mở nhạc Lofi cuối tuần"* |
| `IT_12` | Đồng hồ treo tường | `2×1×2` | Treo tường | Khách, Bếp | Thùng Khách | *"Tiếng tích tắc êm tai"* |
| `IT_13` | Bình hoa thủy tinh | `1×1×2` | Bàn trà / Bàn ăn | Khách, Bếp | Thùng Khách | *"Vừa mới mua hôm qua"* |
| `IT_14` | Hộp khăn giấy | `1×1×1` | Bàn trà / Bàn ăn | Khách, Bếp | Sàn Khách | *"Hộp gỗ bọc giấy ăn"* |
| `IT_15` | Nồi nấu canh | `2×2×2` | Bếp / Kệ bếp | Bếp | Thùng Bếp | *"Nồi gang nấu canh chua"* |
| `IT_16` | Chảo chống dính | `2×2×1` | Bếp / Kệ bếp | Bếp | Sàn Bếp | *"Làm trứng ốp la buổi sáng"* |
| `IT_17` | Ấm đun siêu tốc | `1×1×2` | Kệ bếp | Bếp | Sàn Bếp | *"Cứu tinh buổi sáng vội"* |
| `IT_18` | Bộ hũ gia vị | `1×1×1` | Kệ bếp / Bàn ăn | Bếp | Thùng Bếp | *"Muối, tiêu, đường phèn"* |
| `IT_19` | Thớt gỗ | `2×1×1` | Kệ bếp | Bếp | Thùng Bếp | *"Thớt gỗ nghiến chắc tay"* |
| `IT_20` | Cốc đôi mèo béo (×2) | `1×1×2` | Bàn / Kệ bếp | Bếp | 1 ở Bếp, 1 nhầm ở **Ngủ** | *"Cốc đôi in hình mèo béo"* |
| `IT_21` | Khăn tắm gấp (×2) | `2×1×1` | Kệ tắm / Máy giặt | Tắm | 1 thùng Tắm, 1 nhầm ở **Ngủ** | *"Khăn cotton mới giặt thơm"* |
| `IT_22` | Chai nước giặt | `1×1×2` | Cạnh Máy giặt | Tắm | Sàn Tắm | *"Mùi nắng mai dịu nhẹ"* |
| `IT_23` | Bộ hộp Skincare | `1×1×2` | Lavabo / Bàn Ngủ | Tắm, Ngủ | Nhầm trên bàn **Khách** | *"Bộ dưỡng da tối của chị Lan"* |
| `IT_24` | Gương tròn treo tường | `2×1×2` | Treo tường | Tắm | Thùng Tắm | *"Treo phía trên Lavabo"* |

*(5 món bỏ **nhầm phòng** được tô đậm để kích thích di chuyển nhân vật bằng Khay mang đi!)*

### 6.2. Nhóm B — 6 Hộc tủ & Ngăn kéo OCD chi tiết (Tầng 3 — Tổng 48 món đồ nhỏ 2D)

| Mã Tủ | Vị trí | Nội dung bên trong (48 món) | Luật kiểm tra "Chuẩn BeOCD" | Đồng bộ khi thoát ra Tầng 2 |
|---|---|---|---|---|
| **`OCD_01`** | **Tủ quần áo** *(Phòng Ngủ)* | **8 chiếc áo** treo trên thanh (2 Đỏ đất, 2 Vàng bơ, 2 Xanh rêu, 2 Xanh navy) đang treo xen kẽ rối tung. | Các áo **cùng màu phải đứng liền kề nhau** thành từng cụm (thứ tự các cụm màu tùy người chơi chọn!). | **Dynamic Mini-Color Sync:** 8 vệt áo mini trên tủ Isometric ngoài phòng tự tô **đúng thứ tự màu** vừa xếp! |
| **`OCD_02`** | **Ngăn kéo Tất** *(Phòng Ngủ)* | **8 chiếc tất (4 đôi)** khác màu/họa tiết nằm vương vãi trong 4 ô khay. | **Ghép đúng 2 chiếc cùng đôi** nằm chung vào cùng 1 ô chia ngăn (`4/4 đôi khớp`). | Ngăn kéo đang hé lửng → tự **khép phẳng phiu gọn gàng** + dấu ✓. |
| **`OCD_03`** | **Ngăn kéo Bàn học** *(Phòng Ngủ)* | **10 món:** 4 cây bút màu, 2 quyển vở, 1 thước kẻ, 1 cục tẩy, 1 kéo, 1 dây sạc cuộn. | Xếp hết vào **đúng khu khay chia ngăn** (ngăn bút thẳng hàng, ngăn vở, ngăn phụ kiện nhỏ), không nằm đè chồng lên nhau. | Ngăn kéo bàn học đang kéo hé → **khép kín gọn gàng** + dấu ✓. |
| **`OCD_04`** | **Kệ sách** *(Phòng Khách)* | **8 cuốn sách** (4 cỡ cao–thấp & 4 tông màu bìa) đang xếp lộn xộn nghiêng ngả. | Xếp thẳng đứng theo **1 trong 2 kiểu đều hợp lệ**: (a) **Thứ tự chiều cao** (cao → thấp hoặc thấp → cao), HOẶC (b) **Gom cùng màu bìa** cạnh nhau! | **Dynamic Mini-Color Sync:** 8 gáy sách mini trên Kệ Isometric tự cập nhật **đúng màu & độ cao** vừa xếp! |
| **`OCD_05`** | **Tủ bát đĩa & Ngăn kéo Bếp** *(Nhà Bếp)* | **Tủ trên (8 món):** 2 đĩa to, 2 đĩa nhỏ, 2 bát con, 2 cốc.<br>**Ngăn kéo dưới (8 món):** 2 muỗng, 2 nĩa, 2 đôi đũa, 2 dao/vá. | **Tủ trên:** Đĩa to dưới – đĩa nhỏ trên, tách riêng chồng đĩa / chồng bát / hàng cốc.<br>**Ngăn dưới:** Xếp đúng nhóm vào 4 rãnh chia muỗng – nĩa – đũa – dao. | Cửa tủ bếp & ngăn kéo đang hé → khép gọn / tủ kính hiện **bát đĩa xếp thẳng tắp** + dấu ✓. |
| **`OCD_06`** | **Tủ gương** *(Phòng Tắm)* | **6 món:** 4 chai lọ (Sữa tắm, Dầu gội, Sữa rửa mặt, Kem dưỡng — 4 chiều cao khác nhau) + 1 cốc bàn chải + 1 hộp kem đánh răng. | 4 chai lọ xếp thẳng hàng theo **thứ tự chiều cao** (cao → thấp hoặc thấp → cao) + cốc bàn chải & kem đánh răng đặt gọn ngăn dưới. | Cánh tủ gương hé mở → **khép gọn sáng bóng** + dấu ✓. |

---

## PHẦN 7: GIAO DIỆN NGƯỜI DÙNG & TRẢI NGHIỆM (*UI / UX & WIREFRAMES*)

### 7.1. Phác thảo bố cục 3 Tầng màn hình (*Wireframes*)

**Tầng 1 (Đi lại toàn nhà `960×540`):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│ [Nhà #1: Minh & Lan]                                   [Cài đặt ⚙]  │
│ [Tiến độ: 1/4 Phòng ✓]                                               │
│                      (Toàn cảnh 4 Phòng Isometric                    │
│                       + Nhân vật + Cửa có Icon)                      │
│ [Tab: Giấy yêu cầu 📋]                    [Khay mang đi: 2/6 🧺]     │
└──────────────────────────────────────────────────────────────────────┘
```

**Tầng 2 (Phóng to 1 Phòng `640×360`):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│ [← Ra ngoài (Esc)]  [PHÒNG NGỦ — 1 thùng · 2 rác · 3 tủ cần dọn]     │
│                                                       ┌────────────┐ │
│             (Camera Zoom sát Phòng Ngủ,               │ KHAY MANG  │ │
│              tủ cần dọn có chấm vàng nhỏ)             │  ĐI (2/6)  │ │
│                                                       │ [Nồi] [Cốc]│ │
│                                                       └────────────┘ │
│  [Tên món đồ + 1 câu ghi chú] | Trái: Lấy/Đặt · Phải/R: Xoay         │
└──────────────────────────────────────────────────────────────────────┘
```

**Tầng 3 (Cận cảnh Tủ / Ngăn kéo OCD — ví dụ Tủ Quần Áo):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│                   ┌──────────────────────────────────────┐           │
│                   │ [TỦ QUẦN ÁO]         [Đóng tủ (Esc)] │           │
│                   │  Gợi ý: Xếp áo cùng màu đứng cạnh nhau│          │
│                   │  ══════════════════════════════════  │           │
│                   │  [Đỏ][Đỏ][Vàng][Vàng][Xanh][Xanh]... │           │
│                   │                                      │           │
│                   │          [Trạng thái: ✓ Đạt chuẩn!]  │           │
│                   └──────────────────────────────────────┘           │
└──────────────────────────────────────────────────────────────────────┘
```

### 7.2. Phản hồi trực quan (*Visual Feedback*)
- **Tủ/Ngăn kéo chưa dọn ở Tầng 2:** Hơi hé mở + hiện chấm tròn vàng nhỏ nhấp nháy nhẹ (*indicator*) để người chơi biết có thể click mở Tầng 3.
- **Tầng 2 cầm đồ:** Bóng đổ **Xanh lá nhạt** (đặt được) / **Đỏ nhạt** (bị chặn); thả xuống nhún nhẹ `0.15 giây`.
- **Tầng 3 đạt chuẩn OCD:** Thanh tiêu đề tủ bật sáng ✓ xanh + phát tiếng chuông gió *ting!* cực sướng tai.

---

## PHẦN 8: ĐỊNH HƯỚNG MỸ THUẬT (*ART DIRECTION*)

*(Chi tiết kỹ thuật vẽ, Prompt AI & cách chỉnh bằng Photopea/Aseprite xem tại [02_HuongDan_ThietKe_Asset_Isometric.md](file:///d:/LT%20Game/BeOCD/Docs/02_HuongDan_ThietKe_Asset_Isometric.md))*

- **Phong cách:** **Modern Cozy Pixel Art Isometric `2:1`** *(tối giản ấm cúng kiểu IKEA/MUJI)*.
- **Viền nét & Ánh sáng:** Viền `1 px` nâu gỗ đậm **`#3B2D26`** (cấm đen tuyền); ánh nắng chiếu cố định từ **Trên-Trái → Dưới-Phải** (mặt trên sáng nhất, mặt trái sáng vừa, mặt phải tối 1 tông).
- **Phân cấp thị giác (*Visual Hierarchy*):** Sàn, tường & đồ cố định dùng tông dịu/nhạt; 28 đồ tương tác + thùng + rác dùng màu tươi & độ tương phản cao hơn để dễ nhận diện ngay.
- **Bảng màu chuẩn Ngôi nhà #1 (Mã Hex):**
  - *Hành lang:* Sàn gỗ sồi `#D8B384` · Tường kem `#F3EAD8`
  - *Phòng Ngủ:* Sàn mật ong `#C99A6B` · Tường kem ấm `#F6EFE2` · Chăn olive `#7F9A78`
  - *Phòng Khách:* Sàn nâu ấm `#A97B56` · Tường xanh xô thơm `#C8D6C5` · Sofa kem `#EAE2D3`
  - *Nhà Bếp:* Gạch ca-rô `#EFE7D8` / `#FAF6EE` · Tủ bếp xanh rêu `#6D8A73`
  - *Phòng Tắm:* Gạch men xanh pastel `#BBD9E2` · Tường gạch sứ trắng `#EEF6F8`
  - *Điểm nhấn đồ vật:* Cam đất `#D97A54`, Vàng bơ `#E8BE5D`, Đỏ đất `#C95B5B`, Xanh navy `#4A6685`, Thùng giấy `#C4935E`.

---

## PHẦN 9: ĐỊNH HƯỚNG ÂM THANH (*AUDIO DIRECTION*)

| Nhóm | Sự kiện | Mô tả âm thanh (*ASMR*) |
|---|---|---|
| **Nhạc nền (*BGM*)** | Xuyên suốt game | Acoustic / Piano Lofi ấm dịu (`HomeLoop.ogg`), giảm nhẹ âm lượng `-20%` khi mở cận cảnh Tầng 3 để nghe rõ tiếng ASMR. |
| **Di chuyển & Cửa** | Bước chân, Mở cửa gỗ | Tiếng bước chân êm, tiếng mở tay nắm cửa. |
| **Xếp đồ Tầng 2** | Đặt gỗ / sứ / vải, Khui thùng, Xoay | Tiếng *cộc*, *cạch*, *bụp êm*, rọc băng keo — tự đổi cao độ (`Pitch 0.95–1.05`). |
| **Xếp tủ Tầng 3 (OCD)** | Trượt ngăn kéo, Móc áo trượt trên thanh, Bát đĩa chạm nhau, Bút đặt vào khay | Âm thanh kéo ngăn kéo gỗ *rẹt*, móc áo *leng keng* nhẹ, tiếng *ting!* giòn tan khi xếp đúng chuẩn OCD. |

---

## PHẦN 10: YÊU CẦU KỸ THUẬT & HỆ THỐNG LƯU GAME (*TECHNICAL SPECS & SAVE*)

- **Engine:** Unity `6000.6.0f1` (2D URP), mục tiêu **60 FPS**.
- **2 Nấc Camera Pixel Perfect (`PPU = 64`):**
  - *Tầng 1 (Toàn nhà):* `960 × 540` (phóng `2×` trên 1080p).
  - *Tầng 2 (Trong phòng):* `640 × 360` (phóng `3×` trên 1080p).
  - *Tầng 3 (Cận cảnh Tủ/Ngăn kéo):* Hiển thị bằng **UI Overlay Canvas sắc nét** ngay trên màn hình Tầng 2 (không cần đổi Scene!).
- **Cấu trúc file Lưu game (`save_house01.json`):**
  ```json
  {
    "selectedCharacter": "Female",
    "completedRooms": ["Bathroom"],
    "carryTrayItemIds": ["IT_03"],
    "placedItems3D": [
      { "itemId": "IT_02", "roomId": "Bedroom", "pos": [4, 4, 2], "rotation": 0 }
    ],
    "closeUpContainers": {
      "OCD_01": { "isCompleted": true, "slotItemIds": ["SHIRT_R1","SHIRT_R2","SHIRT_Y1","SHIRT_Y2","SHIRT_G1","SHIRT_G2","SHIRT_B1","SHIRT_B2"] }
    },
    "remainingTrashIds": ["TRASH_01"],
    "unpackedBoxCounts": { "BOX_BED": 2 }
  }
  ```

---

## PHẦN 11: TRẢI NGHIỆM NGƯỜI CHƠI MỚI (*ONBOARDING / TUTORIAL*)

Hướng dẫn trực quan trong **2 phút đầu tiên** (không dùng hộp thoại dài):
1. **Hành lang:** Hiện 4 phím mờ `[W A S D]` bên nhân vật; đi 2 bước tự tắt. Cửa **Phòng Tắm** sáng nhẹ kèm `[E] Vào Phòng Tắm`.
2. **Phòng Tắm (Tầng 2):** Mũi tên chỉ vào Túi rác (click dọn) → chỉ vào Thùng giấy (click rút đồ + nhắc `Chuột phải / R` xoay).
3. **Mở Tủ đầu tiên (Tầng 3):** Chấm vàng nhấp nháy trên **Tủ gương Phòng Tắm** kèm chữ nhỏ *"Bấm để mở tủ xếp gọn"* → vào Tầng 3 hiện 1 dòng gợi ý ngắn *"Xếp 4 chai theo chiều cao"*.
4. **Dạy Khay mang đi:** Khi gặp món nhầm phòng đầu tiên (*Khăn tắm ở Phòng Ngủ*), mũi tên chỉ sang Khay mang đi góc phải.

---

## PHẦN 12: PHẠM VI, PHÂN CÔNG NHÓM 4 NGƯỜI, KIỂM THỬ & NHẬT KÝ (*SCOPE, TEAM & QA*)

### 12.1. Phân chia Phạm vi (*In-Scope* vs *Out-of-Scope*)
- **CÓ LÀM (MVP Đồ án):** Ngôi nhà #1 (4 phòng + Hành lang), 2 nhân vật Nam/Nữ mặc tạp dề, Hệ thống 3 Tầng Zoom (28 đồ Isometric 3D + 6 Hộc tủ/Ngăn kéo OCD 48 món), Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*) trên Tủ quần áo & Kệ sách, Khay mang đi, Trước & Sau, Lưu JSON, Âm thanh ASMR.
- **CHƯA LÀM (Mở rộng sau đồ án):** Di chuyển nội thất to, Ngôi nhà #2 & #3, Click chuột tự đi (*Click-to-Move*), thú cưng chạy tự do.

### 12.2. Phân công cân đối cho Nhóm 4 người (4 tuần)
- **Thành viên 1 — Lập trình Lõi 3D & Luật OCD (*Core Logic Dev*):** Lưới 3D Tầng 2 (`RoomGrid3D`), khối hộp va chạm, xoay 4 hướng, sắp xếp đè hình (*Depth Sorting*), kiểm tra đúng/sai phòng + bộ luật kiểm tra OCD Tầng 3 (`OCDSortValidator`: nhóm màu, ghép đôi, chiều cao, đúng ngăn).
- **Thành viên 2 — Lập trình Hệ thống, Camera & Tầng 3 (*Systems Dev*):** Nhân vật `WASD`, Cánh cửa + Zoom Camera 2 nấc, Thùng giấy, Khay mang đi, hệ thống mở/kéo–thả khung Cận cảnh Tầng 3 (`CloseUpContainer`), **Đồng bộ màu mini (`MiniColorSyncVisual`)**, Lưu/Tải JSON và chụp ảnh Trước & Sau.
- **Thành viên 3 — Mỹ thuật Môi trường & Đồ Isometric (*Environment & Iso Artist*):** Gạch sàn/tường 4 phòng, đồ nội thất cố định 1 hướng (kèm 2 trạng thái ngăn kéo hé/đóng + vệt áo/sách mini màu trắng), 28 món đồ Tầng 2, 4 thùng giấy, 8 rác, lắp bản đồ `Isometric Tilemap`.
- **Thành viên 4 — Mỹ thuật Nhân vật, Đồ Cận cảnh Tầng 3, UI, Âm thanh & QA (*2D Art/UI/Audio & QA*):** 2 nhân vật Nam/Nữ mặc tạp dề, vẽ/tạo **48 món đồ 2D phẳng trong 6 Tủ/Ngăn kéo Tầng 3** (áo, tất, bút, vở, sách, bát đĩa, muỗng đũa, chai lọ — góc nhìn thẳng rất nhanh!), giao diện UI, âm thanh ASMR và chạy 16 kịch bản kiểm thử (`TC01–TC16`).

### 12.3. Bộ Kịch bản Kiểm thử Nghiệm thu (*QA Test Cases*)
| Mã | Kịch bản kiểm thử | Kết quả bắt buộc đạt |
|---|---|---|
| `TC01` | Chọn nhân vật Nam / Nữ ở New Game | Đúng nhân vật mặc tạp dề BeOCD xuất hiện tại Hành lang |
| `TC02` | Lái `WASD` đâm vào tường & góc cửa | Dừng mượt, không xuyên tường, không kẹt góc |
| `TC03` | Bấm `E` ở 4 cửa phòng và bấm `Esc` thoát | Camera zoom mượt `960×540` ↔ `640×360` |
| `TC04` | Xếp đồ Tầng 2 rồi bấm `Esc` ra ngoài | Toàn bộ đồ giữ nguyên 100% vị trí & hướng xoay trên Bản đồ to |
| `TC05` | Đặt Cốc lên Bàn, Sách chồng Sách (Tầng 2) | Tự nâng đúng độ cao, Depth Sorting đúng không xuyên hình |
| `TC06` | Nhấc đồ đang bị đè ở trên / Bấm `Esc` khi đang cầm đồ | Bị chặn nhấc; bấm `Esc` đồ tự về chỗ cũ không mất |
| `TC07` | Thả đồ nhầm phòng vào Khay (max 6) → sang phòng khác đặt | Chuyển đồ mượt, nhân vật đổi dáng ôm Khay khi Khay > 0 |
| `TC08` | Mở **Tủ quần áo (`OCD_01`)** xếp áo `[Xanh, Xanh, Đỏ, Đỏ, Vàng, Vàng, Trắng, Trắng]` rồi đóng tủ | Báo ✓ đạt chuẩn OCD **VÀ** tủ quần áo Isometric ngoài phòng hiện **đúng dải màu Xanh → Đỏ → Vàng → Trắng**! |
| `TC09` | Mở **Tủ quần áo (`OCD_01`)** xếp xen kẽ `[Đỏ, Xanh, Đỏ]` | Không đạt chuẩn OCD, hiện gợi ý gom áo cùng màu cạnh nhau |
| `TC10` | Mở **Ngăn kéo Tất (`OCD_02`)** ghép đúng 4 đôi tất | Đạt chuẩn ✓, đóng lại thấy ngăn kéo ngoài phòng khép phẳng phiu |
| `TC11` | Mở **Ngăn kéo Bàn học (`OCD_03`)** xếp đủ 10 món đúng ngăn | Đạt chuẩn ✓, ngăn kéo bàn học ngoài phòng khép gọn |
| `TC12` | Mở **Kệ sách (`OCD_04`)** xếp theo chiều cao HOẶC theo màu | Cả 2 kiểu đều đạt ✓, gáy sách mini ngoài phòng đồng bộ đúng thứ tự |
| `TC13` | Mở **Tủ & Ngăn kéo Bếp (`OCD_05`)** xếp đĩa to dưới–nhỏ trên & đúng khay muỗng đũa | Đạt chuẩn ✓ (đặt đĩa to lên trên đĩa nhỏ bị báo sai!) |
| `TC14` | Mở **Tủ gương Tắm (`OCD_06`)** xếp 4 chai theo chiều cao + bàn chải | Đạt chuẩn ✓, cánh tủ gương khép gọn |
| `TC15` | Thoát game rồi mở lại bằng *Chơi Tiếp (Continue)* | Khôi phục nguyên vẹn cả đồ 3D Tầng 2, trạng thái & thứ tự màu 6 tủ Tầng 3, và đồ trong Khay |
| `TC16` | Hoàn thành 4/4 phòng (cả Tầng 2 lẫn Tầng 3) | Hiện màn hình tổng kết **Trước & Sau khi dọn** + lời cảm ơn |

### 12.4. Nhật ký Lỗi & Ý tưởng tương lai (*Known Bugs & Future Ideas — cập nhật khi code*)
- **Bugs đang theo dõi *(sẽ điền khi bắt đầu Tuần 1)*:** *(Chưa có)*
- **Ý tưởng mở rộng sau đồ án:** Ngôi nhà #2 (Họa sĩ Thảo), Ngôi nhà #3 (Ông bà Tâm & Hoa có mèo chạy quanh nhà), Chế độ chụp ảnh tự do *Photo Mode*, Chế độ *Click-to-Move*.
