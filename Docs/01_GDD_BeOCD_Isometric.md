# TÀI LIỆU THIẾT KẾ GAME (GDD v3.1 — CHUẨN 12 PHẦN)
# TÊN GAME: BeOCD

| Thông tin tài liệu | Chi tiết |
|---|---|
| **Tên dự án** | **BeOCD** *(Trò chơi dọn dẹp & giải đố sắp xếp ngăn nắp 2.5D Isometric)* |
| **Phiên bản tài liệu** | `v3.1` — **Khôi phục trọn vẹn bố cục Ngôi nhà liền khối + Lối chơi 3 Tầng gốc của BeOCD**, kết hợp **Mỹ thuật chân thực (*Grounded Unpacking Pixel Art*)** và **Mật độ đồ vật dày đặc chuẩn *Unpacking* (~150 vật thể tương tác)** |
| **Bối cảnh phát triển** | Đồ án môn học — Nhóm **4 thành viên** |
| **Nền tảng & Công cụ** | PC (Windows) — **Unity 2D (URP)** *(Unity `6000.6.0f1` — Pixel Perfect Camera + URP 2D Light)* |
| **Ngôn ngữ trong game** | **Tiếng Việt 100%** |
| **Phạm vi bản đầu (MVP)** | **Ngôi nhà #1 liền 1 khối hoàn chỉnh** (1 Hành lang trung tâm `8×2` nối liền 4 Phòng + **60 mã / 88 món đồ đời thực Isometric ở Tầng 2** + **10 Thùng các-tông kraft nhồi giấy** + **12 Rác/Bụi/Đồ bẩn** + **6 Hộc tủ/Ngăn kéo OCD cận cảnh 2D với 56 món to rõ ở Tầng 3**) |

### Lịch sử phiên bản (*Version History*)
| Phiên bản | Ngày | Nội dung thay đổi chính |
|---|---|---|
| `v1.0` | 30/11/2026 | Khởi tạo ý tưởng **BeOCD** — Toàn bộ Isometric 2.5D (`2:1`), Dịch vụ dọn nhà thuê, Khối hộp va chạm 3D. |
| `v2.0` | 01/12/2026 | Chốt 4 phòng + Hành lang liền khối, 2 nhân vật An/Nhi mặc tạp dề, Camera 2 nấc (`960×540` ↔ `640×360`). |
| `v2.1` | 02/12/2026 | Hệ thống 3 Tầng Zoom + 6 Hộc tủ OCD Tầng 3 + Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*). |
| `v3.0` | 02/12/2026 | Chuyển định hướng mỹ thuật sang phong cách chân thực kiểu ***Unpacking*** (*Sel-Out*, chất liệu đời thực), thêm áo treo góc 3/4, tất cùng chiều và nhân vật đủ 4 hướng. |
| **`v3.1`** | **02/12/2026** | **Chuẩn hóa hoàn chỉnh sau nghiên cứu sâu *Unpacking (Witch Beam)*:** (1) **Khôi phục 100% bố cục Ngôi nhà #1 liền 1 khối quanh Hành lang trung tâm** (KHÔNG tách rời 4 phòng); chỉ ẩn tường lửng mặt trước (*Cutaway Fade*) khi Zoom Focus Tầng 2 để đạt tầm nhìn thoáng sạch như *Unpacking*; (2) **Tăng mạnh mật độ đồ vật Tầng 2 từ thưa thớt lên 60 mã / 88 món đời thực + 10 thùng kraft (2–3 thùng/phòng) + 12 rác/bụi + 10 món nhầm phòng**, buộc người chơi thực sự phải dọn dẹp, phân loại, xếp chồng và quy hoạch không gian; (3) **Bổ sung cơ chế viền đỏ kiểm lỗi (*Unpacking Red Outline*)** & đồ thất lạc cặp đôi liên phòng (1 chiếc giày/bốt ở phòng này, chiếc kia ở phòng khác!); (4) **Khóa cứng tỷ lệ Tầng 3:** Áo treo góc nghiêng 3/4 cao **`136–144 px`** (chiếm `~75%` lòng tủ `360×240`, to rõ ôm kín thanh treo), 8 chiếc tất đơn lẻ **cùng 1 chiều xuống-trái** (`56–64 px`). |

---

## PHẦN 1: TÓM TẮT ĐIỀU HÀNH (*EXECUTIVE SUMMARY*)

### 1.1. Câu giới thiệu cốt lõi (*Elevator Pitch*)
**BeOCD** là trò chơi mô phỏng dọn dẹp và giải đố sắp xếp 2.5D phong cách **Grounded Realistic Pixel Art Isometric** *(điểm ảnh chân thực ấm cúng kiểu Unpacking)*. Người chơi vào vai nhân viên dịch vụ dọn nhà thuê **BeOCD** (An hoặc Nhi), lái nhân vật đi lại tự do dọc **Hành lang trung tâm của một Ngôi nhà liền khối 4 phòng**, mở cửa từng căn phòng đang ngập trong **10 thùng các-tông kraft chưa khui**, rác bụi và hàng chục món đồ đời thực vương vãi. Người chơi vừa phải **dọn rác, khui thùng, mở ngăn kéo/cánh tủ, trả 10 món nhầm phòng qua Khay mang đi**, sắp xếp dày đặc và gọn gàng **88 món đồ 3D** lên bàn, kệ nhiều tầng, hộc tủ và tường — vừa mở cận cảnh **6 Hộc tủ/Ngăn kéo OCD 2D** để xếp áo treo góc nghiêng 3/4 theo màu, ghép đôi tất cùng chiều, xếp sách/bút/bát đĩa/chai lọ chuẩn mực — rồi bước ra Hành lang ngắm toàn bộ căn nhà bừng sáng ngăn nắp.

### 1.2. Ba Trụ cột Thiết kế (*Design Pillars*)
1. **Giàu đồ đạc & Dọn dẹp thật sự đã tay (*Dense Unpacking Tactile Satisfaction*):** Không bao giờ để phòng trống trải lưa thưa. Mỗi phòng có **2–3 thùng giấy + 15–25 món đồ đời thực + đồ bày bừa sẵn**, tạo cảm giác biến một bãi chiến trường ngổn ngang thành không gian sống đầy đặn, ấm cúng, có hồn.
2. **Thư giãn nhưng có chiều sâu quy hoạch (*Zero-Stress Spatial Puzzle*):** Không đếm giờ, không Game Over; dùng **viền đỏ nhẹ (*Red Outline*)** khi món đồ đặt sai phòng hoặc vô lý (để máy nướng bánh trong phòng tắm, vứt bằng tốt nghiệp dưới sàn, để đồ nặng đè lên cốc thủy tinh) để khơi gợi người chơi tự sắp xếp lại hợp lý.
3. **Liên kết liền mạch 3 Tầng & Kể chuyện qua vật dụng (*3-Tier Connected House & Storytelling*):** Toàn bộ 4 phòng kết nối vật lý quanh 1 Hành lang chung; mọi vị trí đồ ngoài phòng và dải màu bạn xếp trong Tủ quần áo / Kệ sách Tầng 3 đều **đồng bộ 100%** khi thu nhỏ Camera ra toàn nhà!

### 1.3. Học hỏi chuyên sâu từ ***Unpacking (Witch Beam)*** & Điểm khác biệt của **BeOCD**
Qua nghiên cứu kỹ thiết kế của ***Unpacking***, **BeOCD** kế thừa **5 tinh hoa cốt lõi**:
1. **Nhịp khui thùng (*Box-by-Box Pacing*):** Mỗi phòng có `2–3` thùng các-tông kraft (thùng to & thùng nhỏ nhồi giấy vò nhăn), rút từng món ra xếp; thùng chỉ tự gấp gọn biến mất khi đã rút món cuối cùng → tạo cột mốc tiến độ cực sướng tay.
2. **Bề mặt đa tầng & Kho chứa mở được (*Multi-Tier Surfaces & Openable Storage*):** Mọi khoảng không gian đều dùng được — mặt bàn, **2 tầng kệ hutch phía trên bàn học**, **hộc dưới kệ TV**, **kệ gầm bàn trà**, **4 tầng kệ sách**, **tủ bếp trên & ngăn kéo rút ra**, **khoang gầm dưới tủ Lavabo mở cánh được**, **thành bồn tắm**, **nóc máy giặt** và **tường treo tranh/poster/đồng hồ/gương**.
3. **Mật độ sinh hoạt dày dặn kể chuyện (*Lived-in Clutter Storytelling*):** Thay vì vài món đại diện, mỗi căn phòng chứa trọn vẹn thói quen của chủ nhà — từ cây PC cũ, bàn phím cơ, console + 2 tay cầm + đĩa game, board game, gấu bông lợn hồng, thảm yoga, tạ tay, đôi bốt da bị thất lạc mỗi chiếc một phòng, đến lò vi sóng, máy nướng bánh, hộp trà/ngũ cốc, cuộn giấy vệ sinh dự phòng.
4. **Kiểm tra hợp lệ mềm kèm Viền Đỏ (*Soft Semantic Zoning + Red Outline*):** Cho phép người chơi tự do sáng tạo cách bày trí miễn đúng logic phòng & bề mặt; chỉ báo viền đỏ ở những món thật sự bất hợp lý khi kiểm tra hoàn thành phòng.
5. **Mỹ thuật chân thực (*Sel-Out* & Chất liệu thật):** Màu sắc trầm ấm tự nhiên, nét viền mảnh cùng họ màu chất liệu (*Sel-Out*), không nét viền hoạt hình đen dày.

**Và giữ nguyên 3 Điểm khác biệt độc quyền của BeOCD:**
1. **Ngôi nhà liền khối có Nhân vật đi lại (`WASD + E`):** An / Nhi đi bộ dọc Hành lang trung tâm, ôm Khay mang đi chuyển đồ nhầm phòng giữa 4 phòng thực sự.
2. **Tầng 3 Cận cảnh 6 Hộc tủ / Ngăn kéo OCD 2D:** Giải đố chuyên sâu theo màu sắc (áo góc 3/4), ghép đôi (tất cùng chiều), kích cỡ (sách, bát đĩa, chai lọ) và chia ngăn (bút vở, muỗng đũa).
3. **Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*):** Đóng Tầng 3 xong, dải màu áo 3/4 trong Tủ quần áo & gáy sách trên Kệ sách ngoài phòng Isometric lập tức cập nhật khớp 100%!

---

## PHẦN 2: LUỒNG TRÒ CHƠI & VÒNG LẶP (*GAME FLOW & CORE LOOPS*)

### 2.1. Sơ đồ luồng màn hình (*Screen Flow Diagram*)
```text
[Mở Game — Main Menu] ──▶ [Cài đặt (Âm lượng, Màn hình)]
   ├──▶ [Chơi Tiếp (Continue)] ──────────────────────┐
   └──▶ [Chơi Mới (New Game)]                        │
           ▼                                         ▼
   [Chọn Nhân vật: An (Nam) / Nhi (Nữ)] ──▶ [Bảng Đơn Hàng: Nhà #1]
                                                     │
                                                     ▼
                                     [TẦNG 1: Đi lại Toàn nhà liền khối (960×540)]
                                         │        ▲               │
                             (Bấm E ở cửa│       │(Esc)           │(Xong 4/4 phòng)
                              phòng)     ▼       │                ▼
                                 [TẦNG 2: Zoom Focus 1 Phòng   [Màn Tổng Kết:
                                  (Ẩn tường trước + 3D Box      So sánh Ảnh
                                   chuẩn Unpacking 640×360)]    Trước & Sau]
                                         │        ▲
                          (Click hộc tủ /│        │(Esc / Đóng tủ
                           ngăn kéo hé)  ▼        │ + Đồng bộ màu!)
                                 [TẦNG 3: Cận cảnh Tủ /
                                   Ngăn kéo OCD 2D]
```

### 2.2. Ba tầng Vòng lặp chơi
- **Vòng lặp Vi mô (2–5 giây):** Dọn rác / Mở thùng kraft rút đồ / Mở cánh tủ & ngăn kéo → Xoay 4 hướng (`Phải/R`) → Đặt lên bàn/kệ/tường nghe tiếng ASMR theo chất liệu thật (gỗ, sứ, nhựa, vải, giấy kraft, kim loại) + hiệu ứng nhún nhẹ.
- **Vòng lặp Chính (8–12 phút/phòng):** Lái An/Nhi tới cửa phòng bấm `E` → Camera zoom sát & ẩn tường cắt mặt trước → Dọn rác/bụi, gom đồ nhầm phòng bỏ vào Khay mang đi (tối đa 6 món/lượt), khui hết `2–3` thùng kraft, sắp xếp ~20–25 món đồ vào đúng bề mặt đa tầng (sửa các món báo viền đỏ nếu có) → Click mở các hộc tủ OCD Tầng 3 xếp chuẩn → Đóng tủ thấy dải màu đồng bộ & phòng sáng bừng ✓ xanh → Ra hành lang mang đồ trong Khay trả phòng kế tiếp.
- **Vòng lặp Dài hạn:** Hoàn thành 4/4 phòng Nhà #1 (cả Tầng 2 lẫn Tầng 3) → Xem màn so sánh **Trước & Sau khi dọn** + Lời cảm ơn của Minh & Lan → Mở khóa khách hàng tiếp theo (sau MVP).

---

## PHẦN 3: CƠ CHẾ CHƠI CHI TIẾT (*GAMEPLAY MECHANICS & SYSTEMS*)

### 3.1. Bảng Điều khiển (*Input Mapping*)
| Tầng / Chế độ | Phím / Chuột | Hành động |
|---|---|---|
| **Tầng 1 — Đi lại Toàn nhà** | `W / A / S / D` hoặc Mũi tên | Di chuyển nhân vật An/Nhi dọc Hành lang liền khối (**đủ 4 hướng Isometric**) |
| **Tầng 1 — Đi lại Toàn nhà** | `E` | Mở cửa & Zoom Focus vào phòng / Đọc bảng ghi chú đơn hàng ở Hành lang |
| **Tầng 1 & 2** | `Tab` | Bật/Tắt nhanh Tờ giấy yêu cầu & Bảng tiến độ 4 phòng (số thùng còn, số rác còn, số tủ OCD còn) |
| **Tầng 2 — Focus 1 Phòng 3D** | `Chuột trái` | Khui thùng kraft / Nhặt–thả đồ 3D / Dọn rác nhanh / **Click mở–đóng cánh tủ Lavabo & ngăn kéo Bếp** / **Click hộc tủ OCD mở Tầng 3** |
| **Tầng 2 — Focus 1 Phòng 3D** | `Chuột phải` hoặc `R` | Xoay món đồ đang cầm theo **4 hướng** (`90°`) |
| **Tầng 3 — Cận cảnh OCD 2D** | `Chuột trái` / `Phải (R)` | Kéo–thả xếp áo treo 3/4 theo màu, ghép đôi tất cùng chiều, xếp sách/bút/bát đĩa/chai lọ |
| **Tầng 2 & Tầng 3** | `Esc` hoặc nút `[Đóng / Ra ngoài]` | Tầng 3 → Tầng 2 (chấm OCD + đồng bộ màu); Tầng 2 → Tầng 1 (thu nhỏ ra Toàn nhà liền khối) |

### 3.2. Hệ thống Khối hộp va chạm 3D (`RoomGrid3D`) & Kiểm tra Viền Đỏ (*Unpacking Validation*)
- **Lưới 2 tầng (`PPU = 64`):** Ô sàn lớn `64 × 32 px`; Ô con đặt đồ `32 × 16 px`; bước cao `H = 1` bằng `8 px`.
  - `worldX = (x - z) * 0.25`, `worldY = (x + z) * 0.125 + y * 0.125`.
- **Hệ thống Bề mặt đa tầng (*Multi-Tier Placement Zones*):**
  - Mỗi món đồ nội thất cố định định nghĩa nhiều vùng đặt hợp lệ theo độ cao `y` & loại bề mặt (`Floor`, `Bed`, `DeskTop`, `UpperShelf`, `UnderDesk`, `TVTop`, `TVCubbie`, `CoffeeTableTop`, `CoffeeTableLower`, `SofaSeat`, `KitchenCounter`, `StoveBurner`, `UpperDishShelf`, `UnderSinkCabinet`, `BathtubRim`, `VanityTop`, `ToiletTank`, `WasherTop`, `Wall`).
  - Cho phép **xếp chồng hợp lý** (sách chồng sách, đĩa chồng đĩa, hộp board game chồng nhau, cốc đặt trên đế lót ly) và **chặn xếp vô lý** (đồ nặng đè lên cốc/chậu cây, chặn lối mở cửa `2×2`).
- **Phản hồi Viền Đỏ (*Red Outline Check*):** Khi đã khui hết thùng và dọn hết rác trong phòng, nếu còn bất kỳ món nào đặt sai phòng hoặc sai loại bề mặt (ví dụ để giày trên giường, để nồi dưới sàn, để đồ nhà tắm ở phòng khách), hệ thống làm **nhấp nháy viền đỏ nhẹ** quanh các món đó kèm thanh nhắc ở đáy màn hình.
- **6 Tình huống biên (*Edge Cases*):**
  1. Nhấc đồ đang bị đồ khác đè lên trên → Chặn nhấc + rung nhẹ.
  2. Bấm `Esc` khi tay đang cầm đồ → Tự trả món đồ về đúng vị trí cũ (không bao giờ mất đồ).
  3. Khay mang đi đầy (`6/6`) → Chặn thêm + nhắc mang sang phòng khác đặt bớt.
  4. Đặt đồ vào vùng mở cửa (`2×2` trước cửa) → Bóng đỏ chặn đặt.
  5. Click vào hộc tủ Tầng 3 khi tay đang cầm đồ Tầng 2 → Bỏ qua cú mở tủ để tránh mất thao tác.
  6. Xếp áo màu hoặc sách ngược chiều ở Tầng 3 → **Vẫn hợp lệ 100%** miễn đúng cụm cùng màu liền kề hoặc đúng thứ tự chiều cao tăng/giảm dần.

### 3.3. Luật Kiểm tra Hoàn thành Phòng (5 điều kiện)
Một phòng bật **✓ Xanh hoàn thành** trên cửa Hành lang khi thỏa đủ:
1. Đã khui hết **100% Thùng giấy kraft** trong phòng (`2–3` thùng/phòng).
2. Đã dọn sạch **100% Rác / Bụi / Vết bẩn** trong phòng.
3. **100% đồ ngoài phòng (Tầng 2)** không còn viền đỏ (nằm đúng phòng hợp lệ, đúng loại bề mặt, đạt yêu cầu riêng của khách hàng).
4. **100% Hộc tủ / Ngăn kéo OCD (Tầng 3)** trong phòng đạt chuẩn ngăn nắp.
5. Không còn món đồ thuộc phòng đó nằm kẹt trong Khay mang đi.

---

## PHẦN 4: CỐT TRUYỆN, THẾ GIỚI & NHÂN VẬT (*NARRATIVE & CHARACTERS*)

### 4.1. Hai Nhân vật người chơi (*Grounded Cozy Proportions — Đủ 4 Hướng*)
- Tỷ lệ **~2.5 đầu gọn gàng chân thực** hòa hợp 100% với nội thất thật kiểu *Unpacking* (viền *Sel-Out* mềm, màu sắc trầm ấm tự nhiên).
- Đồng phục **BeOCD**: Áo sơ mi trắng ngà xắn tay, tạp dề canvas xanh rêu trầm (`#54624C`) có túi trước và dây chéo thắt nơ sau lưng, quần jean than chì (`#3A3C42`), giày sneaker nâu đậm.
  - **An (Nam):** Tóc nâu hạt dẻ cắt gọn (`Player_Male_Sheet.png` `4×6` + `Player_Male_4Dir_Sheet.png` **đủ 4 hướng** `4×12` + 48 frame lẻ trong `Male/Frames/`).
  - **Nhi (Nữ):** Tóc nâu hạt dẻ búi cao buộc dây cam đất trầm (`Player_Female_Sheet.png` `4×6` + `Player_Female_4Dir_Sheet.png` **đủ 4 hướng** `4×12` + 48 frame lẻ trong `Female/Frames/`).

### 4.2. Hồ sơ Khách hàng #1 (MVP — Căn hộ của vợ chồng Minh & Lan)
- **Bối cảnh:** Minh (lập trình viên, mê game console & board game) và Lan (họa sĩ thiết kế, thích yoga, đọc sách, trồng cây và sưu tầm đồ gốm) vừa dọn về căn hộ 4 phòng mới nhưng bận chạy dự án nên **10 thùng giấy còn chất đống**, quần áo giày dép lẫn lộn giữa các phòng (thậm chí **1 chiếc bốt da vứt ở Phòng Ngủ, chiếc còn lại lạc sang Phòng Khách!**), rác bụi chưa quét và cả **6 tủ/ngăn kéo đều đang hé bừa bộn**.
- **Tờ giấy nhắn dán ở Bảng ghi chú Hành lang:**
  1. *"Cảm ơn dịch vụ BeOCD! Tụi mình mới chuyển nhà mà tăng ca cả tuần nên đồ đạc vẫn còn trong **10 thùng giấy** và vứt lung tung hết cả 4 phòng."*
  2. *"Nhờ bạn dọn sạch rác, khui hết thùng, gom mấy món bị vứt nhầm phòng (hình như chiếc bốt của mình và bộ skincare của Lan cũng bị thất lạc phòng khác!) về đúng chỗ, và **mở cả 6 tủ/ngăn kéo đang hé** xếp lại chuẩn OCD nhé!"*
  3. *"Nhắn riêng: Xếp giúp **Laptop & Bàn phím** lên Bàn làm việc, **Bằng đại học** treo tường Phòng Ngủ, **Máy chơi game + 2 Tay cầm** vào Kệ TV Phòng Khách, và đặt **Khung ảnh cưới** ở vị trí dễ nhìn nhất nhé!"*

---

## PHẦN 5: THIẾT KẾ MÀN CHƠI & MẶT BẰNG NGÔI NHÀ LIỀN KHỐI (*LEVEL DESIGN*)

### 5.1. Mặt bằng Tổng thể Ngôi nhà #1 (LIỀN 1 KHỐI QUANH HÀNH LANG TRUNG TÂM!)
Khôi phục 100% bố cục **Ngôi nhà liền 1 khối** (giống `Concept_01_House01_Overview.jpg`), KHÔNG tách rời thành 4 phòng rời rạc:

```text
                ┌─────────────────────────┬────────────────────────┐
                │   1. PHÒNG NGỦ (6×6)    │    3. NHÀ BẾP (6×5)    │
                │  (Tường sau 96px + Cửa  │  (Tường sau 96px gạch  │
                │   sổ rèm + Tủ âm tường) │   thẻ + Cửa sổ bếp)    │
                └──────┬────[Cửa Ngủ]─────┴───[Cửa Bếp]────┬───────┘
                       │     HÀNH LANG TRUNG TÂM (8×2)     │  ◀── An / Nhi đi WASD
                ┌──────┴────[Cửa Khách]───┬───[Cửa Tắm]────┴───────┐
                │  2. PHÒNG KHÁCH (7×5)   │   4. PHÒNG TẮM (4×5)   │
                │  (Tường trái 96px gạch  │  (Vách kính tắm + Sàn  │
                │   trần + Cửa sổ rèm)    │   đá đen mờ)           │
                └─────────────────────────┴────────────────────────┘
```

### 5.2. Cơ chế Kiến trúc Chống Che Khuất (Khi ở Tầng 1 & Khi Focus Tầng 2)
1. **Ở Tầng 1 (Toàn nhà liền khối `960×540`):**
   - Chỉ **2 mặt tường bao phía sau của toàn ngôi nhà** dựng tường cao `96 px` có cửa sổ, rèm, tranh treo, ổ điện.
   - **Toàn bộ vách ngăn giữa các phòng với Hành lang** và **mép ngoài mặt trước** dùng **tường cắt lửng thấp gọn (`16–20 px`)** kèm **ô cửa thấp gọn đặt phẳng sát lối đi** + **phần đế sàn *diorama* dày `8 px`** chạy liên tục bao quanh cả ngôi nhà → nhìn cả 4 phòng lẫn Hành lang trung tâm đều rõ ràng, không bị vách tường cao chém ngang che mất phòng sau!
   - Toàn bộ đồ nội thất cao (Tủ áo âm tường, Bàn học có kệ hutch, Kệ sách 4 tầng, Tủ lạnh, Kệ bếp + tủ bát trên, Kệ TV, Tủ gương, Vách kính tắm) kê sát **2 vách sau của từng phòng**.
2. **Ở Tầng 2 (Khi bấm `E` Zoom Focus vào 1 phòng `640×360`):**
   - Camera phóng to vừa khít căn phòng đó; 3 phòng ngoài và Hành lang tối mờ đi (`dim 25%`).
   - **Tự động ẩn hoàn toàn 2 tường cắt lửng mặt trước (*Cutaway Auto-Hide*)** của phòng đang Focus → căn phòng mở toang 100% đúng chuẩn cấu trúc **2-Tường Mở** của ***Unpacking***, thao tác kéo–thả hàng chục món đồ nhỏ cực kỳ thoáng và chính xác!

### 5.3. Bảng tổng hợp 5 Khu vực Ngôi nhà #1 (Mật độ cao chuẩn *Unpacking*)
| Khu vực | Kích thước (`64×32`) | Sàn & Tường (Grounded Palette) | Đồ cố định (*Fixed Furniture*) | Thùng kraft & Mật độ đồ Tầng 2 | Hộc tủ OCD (Tầng 3) |
|---|---|---|---|---|---|
| **Hành lang** | `8 × 2` ô | Sàn gỗ sồi ấm (`#926948`) · Tường taupe (`#C6B69E`) | Cửa chính, Thảm chùi chân, Bảng ghi chú đơn hàng, Kệ giày nhỏ | 1 Ô dù + 1 Vết bụi cửa | Không |
| **1. Phòng Ngủ** | `6 × 6` ô | Thảm than chì ấm (`#4C4A4E`) · Tường taupe + Cửa sổ rèm lá + Tủ cửa trượt âm tường | Giường gỗ óc chó chăn chàm, Tủ đầu giường, Bàn học có kệ hutch 2 tầng, Ghế xoay xanh, Tủ quần áo âm | **3 Thùng kraft** (2 to, 1 nhỏ) · **26 món đồ** + 3 Rác/Bụi | **`OCD_01`:** Tủ áo (8 áo góc 3/4 to)<br>**`OCD_02`:** Ngăn tất (8 chiếc cùng chiều)<br>**`OCD_03`:** Ngăn bàn học (10 món) |
| **2. Phòng Khách** | `7 × 5` ô | Sàn thảm than chì / gỗ óc chó (`#624A38`) · Tường taupe (vòm cửa) + Tường gạch trần (`#A86246`) có cửa sổ rèm cuộn | Kệ TV gỗ óc chó + TV (có hộc dưới), Sofa vải denim xanh (`#527294`), Bàn trà 2 tầng gỗ sồi, Kệ sách 4 tầng, Bàn góc cạnh sofa | **3 Thùng kraft** (2 to, 1 nhỏ) · **24 món đồ** + 3 Rác/Bụi | **`OCD_04`:** Kệ sách (8 cuốn 4 cỡ × 4 màu) |
| **3. Nhà Bếp** | `6 × 5` ô | Sàn gỗ sồi mật ong (`#B68C62`) · Tường trắng ngà (`#EAECEE`) + Gạch ốp đá đen (`#3E4044`) | Hệ tủ bếp gỗ–đá (bếp từ 4 vùng, bồn rửa inox, máy rửa bát, ngăn kéo rút), Tủ bát đĩa trên 2 tầng, Tủ lạnh inox, Bàn ăn + 2 Ghế | **2 Thùng kraft** (1 to, 1 nhỏ) · **22 món đồ** + 3 Rác/Bụi | **`OCD_05`:** Tủ bát đĩa & Khay muỗng đũa bếp (16 món) |
| **4. Phòng Tắm** | `4 × 5` ô | Sàn gạch vuông đá đen mờ (`#3E4044`) · Tường gạch men xanh xám (`#CBD6DF`) + Vách kính tắm (`#7EA49A`) | Bồn tắm sứ + Vòi sen & Vách kính, Bồn cầu sứ + Giá giấy VS, Tủ Lavabo mở cánh dưới, Máy giặt cửa trước, Tủ gương viền đen | **2 Thùng kraft** (1 to, 1 nhỏ) · **16 món đồ** + 2 Rác/Bụi | **`OCD_06`:** Tủ gương Phòng Tắm (4 chai 4 cỡ + bàn chải + kem đánh răng) |

---

## PHẦN 6: BẢNG DỮ LIỆU ĐỐI TƯỢNG ĐẦY ĐẶN (*MASTER ITEM DATA TABLE v3.1 — ~150 VẬT THỂ*)

*(Tổng cộng **~156 vật thể tương tác**: **60 mã / 88 món Isometric Tầng 2** + **10 Thùng kraft** + **12 Rác/Bụi** + **56 món chi tiết trong 6 Tủ OCD Tầng 3** — đảm bảo 100% các mặt bàn, kệ, tủ và tường đều đầy đặn, có chiều sâu dọn dẹp chuẩn Unpacking!)*

### 6.1. Nhóm A — 60 Mã / 88 Món Đồ Đời Thực Tầng 2 (`Items_3D/` — Khối hộp 3D)

#### A1. Phòng Ngủ (`IT_01` – `IT_18` · 18 mã / 26 món)
| Mã ID | Tên món đồ (SL) | Hộp 3D `(W×D×H)` | Vị trí đặt chuẩn | Trạng thái Bừa ban đầu (Bắt buộc dọn!) |
|---|---|---|---|---|
| `IT_01` | Gối ngủ xanh chàm (**×2**) | `2×1×1` | Đầu Giường (2 gối song song ngay ngắn) | 1 vứt sàn Ngủ, 1 **nhầm ở Phòng Khách** |
| `IT_02` | Laptop làm việc (dán sticky note) | `2×2×1` | Mặt Bàn học *(Yêu cầu khách)* | Thùng Ngủ #1 |
| `IT_03` | Cây PC cổ điển & Màn hình | `2×2×2` | Góc Bàn / Hốc tủ âm tường | Sàn trước tủ Ngủ |
| `IT_04` | Bàn phím cơ + Chuột không dây | `2×1×1` | Mặt Bàn học (trước Laptop/Màn hình) | Thùng Ngủ #1 |
| `IT_05` | Tai nghe chụp tai phòng thu | `1×1×1` | Bàn học / Kệ TV | **Nhầm trên Bàn ăn Nhà Bếp** |
| `IT_06` | Đèn bàn kẹp kim loại | `1×1×2` | Góc trái Bàn học / Tủ đầu giường | Thùng Ngủ #1 |
| `IT_07` | Đồng hồ báo thức hai chuông | `1×1×1` | Tủ đầu giường | Vứt sàn cạnh giường |
| `IT_08` | Gấu bông lợn hồng (linh vật) | `1×1×2` | Trên Giường / Kệ hutch trên | Vứt trên sàn gần cửa |
| `IT_09` | Thảm tập Yoga cuộn tím | `2×1×1` | Kệ hutch trên / Góc sàn Ngủ | Vứt ngang giữa sàn |
| `IT_10` | Cặp tạ tay xanh lá | `1×1×1` | Dưới gầm bàn học / Góc sàn | Thùng Ngủ #2 |
| `IT_11` | Túi đeo chéo vải canvas xanh | `1×1×2` | Cạnh bàn học / Móc tường | Vứt sàn Ngủ |
| `IT_12` | Bốt da đỏ buộc dây (**×2 chiếc tách rời!**) | `1×1×1` | Xếp đôi ngay ngắn trước tủ quần áo | 1 chiếc ở Ngủ, **1 chiếc nhầm ở Phòng Khách!** |
| `IT_13` | Chồng quần áo gấp gọn (**×3**) | `2×1×1` | Kệ hutch / Trong hốc tủ âm | 2 trong Thùng Ngủ #2, 1 vứt sàn |
| `IT_14` | Bằng tốt nghiệp đóng khung | `2×1×2` | Treo tường Ngủ *(Yêu cầu khách)* | Thùng Ngủ #3 |
| `IT_15` | Ống cắm bút & Kéo bàn học | `1×1×1` | Góc Bàn học | Thùng Ngủ #1 |
| `IT_16` | Chồng sách vở học tập (**×3**) | `1×1×1` | Kệ hutch bàn học / Tủ đầu giường | 2 trong Thùng Ngủ #3, 1 vứt sàn |
| `IT_17` | Mũ lưỡi trai & Hộp phụ kiện | `1×1×1` | Kệ hutch trên / Trong tủ | Thùng Ngủ #2 |
| `IT_18` | Giỏ đựng đồ giặt bẩn vải bố | `2×2×2` | Góc phòng cạnh tủ quần áo | Sàn Ngủ (chất bừa cạnh giường) |

#### A2. Phòng Khách (`IT_19` – `IT_35` · 17 mã / 24 món)
| Mã ID | Tên món đồ (SL) | Hộp 3D `(W×D×H)` | Vị trí đặt chuẩn | Trạng thái Bừa ban đầu |
|---|---|---|---|---|
| `IT_19` | Máy chơi game Console & 2 Tay cầm | `2×2×1` | Hộc dưới Kệ TV *(Yêu cầu khách)* | Thùng Khách #1 |
| `IT_20` | Chồng hộp đĩa game / DVD (**×2**) | `1×1×2` | Hộc Kệ TV / Tầng dưới Kệ sách | Thùng Khách #1 |
| `IT_21` | Bộ sách bìa cứng dựng đứng (**×3**) | `2×1×2` | Kệ sách 4 tầng / Bàn góc | 2 Thùng Khách #2, 1 vứt sàn |
| `IT_22` | Sách mở & Sổ lò xo ghi chép | `2×1×1` | Mặt Bàn trà | Vứt chéo trên Bàn trà |
| `IT_23` | Chồng hộp Board Game (**×2**) | `2×2×2` | Kệ gầm Bàn trà / Kệ dưới Bàn góc | 1 sàn Khách, 1 Thùng Khách #2 |
| `IT_24` | Chăn dệt thổ cẩm gấp gọn | `2×1×1` | Gấp gọn góc Sofa | Vứt sàn trước Sofa |
| `IT_25` | Gối tựa Sofa đất nung (**×2**) | `1×1×1` | Cân xứng 2 đầu Sofa denim | 1 sàn Khách, 1 **nhầm ở Phòng Ngủ** |
| `IT_26` | Điều khiển TV | `1×1×1` | Mặt Bàn trà / Kệ TV | Vứt dưới sàn cạnh Sofa |
| `IT_27` | Loa Bluetooth vải xanh–gỗ | `1×1×1` | Mặt Kệ TV / Bàn góc | Thùng Khách #1 |
| `IT_28` | Chậu sen đá & Trầu bà rủ (**×3**) | `1×1×2` | Nóc Kệ sách, Bệ cửa sổ, Bàn góc | Thùng Khách #3 & Thùng Bếp #2 |
| `IT_29` | Mô hình khủng long & tượng sưu tầm (**×2**) | `1×1×1` | Mặt Kệ TV / Kệ sách | Thùng Khách #3 |
| `IT_30` | Tranh nghệ thuật & Poster đóng khung (**×2**) | `2×1×3` | Treo tường gạch trần / Tường taupe | Thùng Khách #3 |
| `IT_31` | Khung ảnh cưới Minh & Lan | `1×1×2` | Kệ TV / Kệ sách *(Yêu cầu khách)* | Thùng Khách #1 |
| `IT_32` | Ống mây đựng ô dù | `1×1×3` | Góc vòm cửa Khách / Hành lang | Sàn Khách |
| `IT_33` | Hộp khăn giấy gỗ óc chó | `1×1×1` | Mặt Bàn trà / Bàn ăn | Sàn Khách |
| `IT_34` | Bộ đế lót ly & Bình trà nhỏ | `1×1×1` | Mặt Bàn trà | Thùng Khách #2 |
| `IT_35` | Đồng hồ treo tường khung gỗ | `2×1×2` | Treo tường Khách / Bếp | Thùng Khách #3 |

#### A3. Nhà Bếp (`IT_36` – `IT_50` · 15 mã / 22 món)
| Mã ID | Tên món đồ (SL) | Hộp 3D `(W×D×H)` | Vị trí đặt chuẩn | Trạng thái Bừa ban đầu |
|---|---|---|---|---|
| `IT_36` | Lò vi sóng mặt đen–inox | `2×2×2` | Kệ bếp trên / Mặt kệ bếp | Thùng Bếp #1 |
| `IT_37` | Máy nướng bánh mì retro kem | `1×1×1` | Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_38` | Ấm đun siêu tốc inox | `1×1×2` | Mặt Kệ bếp | Vứt dưới sàn Bếp |
| `IT_39` | Cuộn giấy ăn đứng đế gỗ | `1×1×2` | Mặt Kệ bếp / Bàn ăn | Thùng Bếp #1 |
| `IT_40` | Nồi gang nấu canh đất nung | `2×2×2` | Bếp từ / Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_41` | Chảo chống dính tay gỗ | `2×2×1` | Bếp từ / Mặt Kệ bếp | Vứt dưới sàn Bếp |
| `IT_42` | Chồng đĩa sứ viền xanh (**×2**) | `2×2×1` | Tủ kệ bát trên | Thùng Bếp #2 |
| `IT_43` | Chồng bát ăn cơm men lam (**×2**) | `1×1×2` | Tủ kệ bát trên | Thùng Bếp #2 |
| `IT_44` | Cốc gốm & Ly thủy tinh (**×3**) | `1×1×2` | Tủ kệ bát trên / Bàn ăn | 1 ở Bếp, **1 nhầm ở Ngủ**, **1 nhầm ở Khách** |
| `IT_45` | Giá lọ muối–tiêu & Chai dầu ô-liu | `1×1×2` | Mặt Kệ bếp (cạnh bếp từ) | Thùng Bếp #2 |
| `IT_46` | Thớt gỗ & Đế cắm dao bếp | `2×1×2` | Mặt Kệ bếp | Thùng Bếp #1 |
| `IT_47` | Nước rửa bát & Miếng bọt biển | `1×1×1` | Cạnh Bồn rửa inox | Sàn Bếp |
| `IT_48` | Hộp ngũ cốc, Hũ trà & Lọ cà phê (**×2**) | `1×1×2` | Kệ bếp trên / Nóc tủ lạnh | Thùng Bếp #2 |
| `IT_49` | Thùng rác mini đạp chân | `1×1×2` | Gầm / Cạnh Kệ bếp | Sàn giữa Bếp |
| `IT_50` | Bát hoa quả tươi | `2×2×1` | Giữa Bàn ăn | Bàn ăn Bếp |

#### A4. Phòng Tắm (`IT_51` – `IT_60` · 10 mã / 16 món) + 10 Thùng Kraft + 12 Rác/Bụi
| Mã ID | Tên món đồ (SL) | Hộp 3D `(W×D×H)` | Vị trí đặt chuẩn | Trạng thái Bừa ban đầu |
|---|---|---|---|---|
| `IT_51` | Cuộn giấy vệ sinh đơn (**×2**) | `1×1×1` | Giá giấy VS / Nóc két bồn cầu | Thùng Tắm #1 |
| `IT_52` | Chồng 3 cuộn giấy vệ sinh dự phòng | `1×1×2` | **Bên trong tủ dưới Lavabo** / Cạnh bồn cầu | Thùng Tắm #1 |
| `IT_53` | Khăn tắm xanh treo thanh inox | `2×1×2` | Treo tường cạnh Lavabo | Thùng Tắm #2 |
| `IT_54` | Chồng khăn tắm cotton gấp (**×2**) | `2×1×1` | Nóc Máy giặt / Kệ tắm | 1 Thùng Tắm #2, **1 nhầm ở Phòng Ngủ** |
| `IT_55` | Cốc bàn chải & Tuýp kem đánh răng | `1×1×2` | Mặt Lavabo | Sàn Tắm |
| `IT_56` | Cặp dầu gội & dầu xả | `1×1×2` | Thành Bồn tắm | Sàn Tắm |
| `IT_57` | Khay sữa tắm, Xà phòng & Skincare (**×2**) | `1×1×2` | Mặt Lavabo / Thành bồn tắm | 1 sàn Tắm, **1 nhầm trên Bàn trà Khách** |
| `IT_58` | Chai xịt tẩy rửa & Can nước giặt (**×2**) | `1×1×2` | **Trong tủ gầm Lavabo** / Cạnh Máy giặt | Sàn Tắm |
| `IT_59` | Gương treo tường viền đen & Thảm chân tắm | `2×1×3` | Treo trên Lavabo & trải trước Bồn tắm | Thùng Tắm #2 |
| `IT_60` | Lược chải tóc & Máy sấy tóc | `1×1×1` | Mặt Lavabo / Trong tủ Lavabo | **Nhầm trên Bàn học Phòng Ngủ** |
| *(Hệ thống)* | **10 Thùng kraft** (`Box_Closed`, `Box_Open`, `Box_Small_Open`) + **12 Rác & Bụi** | `2×2×2` / `1×1×1` | Khui hết & dọn sạch 100% | Rải đều 4 phòng & cửa Hành lang |

> **Tổng cộng 10 Món NHẦM PHÒNG** (buộc người chơi dùng Khay mang đi chạy liên phòng ít nhất 2 lượt): Gối ngủ #2 *(Khách)*, Bốt da chiếc #2 *(Khách)*, Tai nghe *(Bếp)*, Gối Sofa #2 *(Ngủ)*, Cốc #2 *(Ngủ)*, Cốc #3 *(Khách)*, Khăn tắm #2 *(Ngủ)*, Khay Skincare *(Khách)*, Máy sấy tóc *(Ngủ)*, Chậu cây bếp *(Khách)*.

### 6.2. Nhóm B — 6 Hộc tủ & Ngăn kéo OCD Cận cảnh 2D (Tầng 3 — Tổng 56 món to rõ)
| Mã Tủ | Vị trí | Nội dung (56 món) & **Quy chuẩn kích thước khóa cứng trong khung `360×240`** | Luật kiểm tra OCD & Đồng bộ |
|---|---|---|---|
| **`OCD_01`** | **Tủ quần áo** *(Ngủ)* | **8 chiếc áo sơ mi treo góc nghiêng 3/4** (2 Đỏ đất, 2 Vàng mù tạt, 2 Xanh rêu, 2 Xanh navy) — **CAO `136–144 px`, RỘNG `~60 px`** (chiếm `~75%` chiều cao lòng tủ, treo gối lớp đầy đặn kín thanh ngang!) | Gom áo cùng màu đứng liền kề → **Dynamic Mini-Color Sync** tô đúng 8 áo 3/4 mini trong tủ âm tường ngoài phòng! |
| **`OCD_02`** | **Ngăn kéo Tất** *(Ngủ)* | **8 chiếc tất đơn lẻ 100% QUAY CÙNG 1 CHIỀU** (mũi tất hướng xuống-trái, **CAO `58–64 px`** vừa đầy 4 ô khay `2×2`: 2 sọc đỏ, 2 chấm bi vàng, 2 gân rêu, 2 quả trám navy) | Ghép đúng 2 chiếc cùng mẫu vào cùng 1 ô (`4/4` đôi) → ngăn kéo tất đóng kín gọn gàng! |
| **`OCD_03`** | **Ngăn kéo Bàn học** *(Ngủ)* | **10 món đầy đặn:** 4 bút màu (`76 px`), 2 quyển vở (`84 px`), 1 thước gỗ (`92 px`), 1 cục tẩy (`42 px`), 1 kéo (`72 px`), 1 dây cáp cuộn (`56 px`) | Xếp đúng 3 khu khay chia ngăn (bút/thước, vở, phụ kiện), không đè chồng |
| **`OCD_04`** | **Kệ sách** *(Khách)* | **8 cuốn sách** (**4 cỡ cao `64 / 82 / 100 / 118 px`** × 4 tông màu gáy thực tế, đứng đầy đặn trên mặt kệ `360×240`) | Xếp thẳng theo **chiều cao** HOẶC **cùng màu** → đồng bộ màu & độ cao ra kệ sách Isometric! |
| **`OCD_05`** | **Tủ bát đĩa & Khay bếp** *(Bếp)* | **Tủ trên (8 món):** 2 đĩa to (`76 px`), 2 đĩa nhỏ (`56 px`), 2 bát con (`58 px`), 2 cốc mèo (`54 px`).<br>**Khay dưới (8 món):** 2 muỗng, 2 nĩa, 2 đôi đũa, 1 dao bếp, 1 vá gỗ (`88–104 px` dài dọc 4 rãnh khay) | Đĩa to dưới – đĩa nhỏ trên, tách riêng đĩa/bát/cốc; 4 rãnh muỗng–nĩa–đũa–dao; đóng ngăn kéo bếp ngoài phòng! |
| **`OCD_06`** | **Tủ gương** *(Tắm)* | **6 món đầy đặn:** 4 chai lọ (**4 chiều cao rõ rệt `48 / 64 / 80 / 96 px`**) + 1 cốc bàn chải (`62 px`) + 1 hộp kem đánh răng (`76×32 px`) | 4 chai xếp đúng thứ tự chiều cao + cốc bàn chải & kem đánh răng ngăn dưới; đóng cánh tủ gương! |

---

## PHẦN 7 – 12: GIAO DIỆN, MỸ THUẬT *SEL-OUT*, ÂM THANH ASMR, UNITY & QA (`TC01–TC16`)

- **UI tối giản kiểu *Unpacking*:** Thanh góc trên-trái gồm **Checklist**, **Camera Trước–Sau**, **Bản đồ mặt bằng (*Floorplan*)**; góc trên-phải gồm **Zoom**, **Cài đặt ⚙**; góc phải trong phòng gồm **Khay mang đi 6 ô bằng gỗ óc chó** + nút Xoay (`R`) / Ra ngoài (`Esc`).
- **Mỹ thuật chuẩn Pure Crisp Flat-Shaded 2D *Unpacking* Pixel Art (*Sel-Out*):** Sử dụng bảng màu Ngôi nhà #1 (Mục 1.4 trong [02_HuongDan_ThietKe_Asset_Isometric.md](02_HuongDan_ThietKe_Asset_Isometric.md)) — tuyệt đối không dùng đen tuyền `#000000`, không viền hoạt hình dày, không nền bán trong suốt mờ.
- **Kỹ thuật Unity `6000.6.0f1` (2D URP):** `PPU = 64`, `Filter Mode = Point`, `Compression = None`, 2 nấc Camera `960×540` (Toàn nhà liền khối) ↔ `640×360` (Focus 1 phòng tự ẩn tường trước), nạp đủ 60 mã đồ + 6 tủ OCD từ [AssetManifest_BeOCD.json](../Assets/_Game/Data/AssetManifest_BeOCD.json).
- **Kiểm thử nghiệm thu (`TC01–TC16`):** Kiểm đủ di chuyển 4 hướng dọc Hành lang nhà liền khối, zoom ẩn tường trước khi vào phòng, khui hết 10 thùng kraft, nhặt/trả đủ 10 món nhầm phòng (kể cả ghép lại chiếc bốt thất lạc!), cảnh báo viền đỏ khi đặt sai, mở/đóng cánh tủ Lavabo & ngăn kéo Bếp, xếp 6 tủ OCD Tầng 3 với đồng bộ màu áo 3/4 & sách, lưu/tải JSON và chụp ảnh Trước–Sau.
