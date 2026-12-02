# HƯỚNG DẪN THIẾT KẾ & CHUẨN BỊ ASSET CHO BeOCD (v3.1 — NHÀ LIỀN KHỐI + PHONG CÁCH & MẬT ĐỘ UNPACKING)

> **Mục tiêu:** Quy chuẩn 100% kỹ thuật sản xuất asset cho **BeOCD v3.1**: giữ trọn vẹn **Ngôi nhà #1 liền 1 khối quanh Hành lang trung tâm** (bố cục gốc BeOCD), nâng cấp lên **Mỹ thuật chân thực (*Grounded Realistic Unpacking Pixel Art*)**, mật độ **~150 vật thể đời thực** để phòng luôn đầy đặn sinh động, và chuẩn hóa kích thước to rõ cho **Tầng 3 OCD** (đặc biệt **Áo treo góc nghiêng 3/4 cao `136–144 px`** và **8 chiếc tất cùng chiều**).

---

## 1. Năm quy chuẩn mỹ thuật & kỹ thuật BẮT BUỘC (v3.1)

### 1.1. Phong cách Chân thực (*Grounded Realistic Pixel Art*) & Viền *Sel-Out*
- **KHÔNG dùng phong cách hoạt hình chibi viền nâu/đen dày cộm**, **KHÔNG dùng `#000000`**, **KHÔNG để viền mờ bán trong suốt (*anti-aliasing*)**.
- **Viền *Sel-Out* (Selective Colored Outlines):** Viền mỏng 1 px cùng họ màu đậm hơn chất liệu 1–2 nấc (gỗ óc chó `#4E3C30`, kim loại/đá đen `#312C2A`, gạch men/sứ `#88A0B0`, vách kính `#5F7A74`, vải denim xanh đậm).
- **Ánh sáng cố định:** Trên-Trái → Dưới-Phải có bóng đổ tiếp xúc (*contact shadow*) mềm dưới chân nội thất/thùng/nhân vật và độ tối góc tường (*ambient occlusion*).

### 1.2. Kiến trúc Ghép Ngôi Nhà #1 Liền 1 Khối (KHÔNG Tách Rời, KHÔNG Che Khuất!)
- **Tầng 1 (Toàn nhà liền khối):** Lắp ghép bằng lưới Isometric `64×32` liền mạch quanh Hành lang trung tâm (`8×2` nối trực tiếp Phòng Ngủ `6×6`, Nhà Bếp `6×5`, Phòng Khách `7×5`, Phòng Tắm `4×5`):
  - **2 cạnh bao phía sau toàn ngôi nhà:** Tường cao **`96 px`** có cửa sổ rèm, tranh treo, ổ điện.
  - **Vách ngăn giữa Hành lang với 4 phòng & mép ngoài phía trước:** Tường cắt lửng thấp **`16–20 px`** + cửa đi đặt sát nền + **đế sàn *diorama* dày `8–9 px`** chạy liên tục bao quanh cả khối nhà → nhìn toàn nhà liền khối chắc chắn mà tuyệt đối **không bị vách tường cao chém ngang che phòng sau**.
  - **Bố trí nội thất cố định chống che khuất:** 100% đồ cao (Tủ áo âm, Bàn học có kệ hutch, Kệ sách 4 tầng, Tủ lạnh, Kệ bếp + tủ trên, Kệ TV, Tủ gương, Vách kính tắm) kê sát 2 vách sau của phòng; đồ thấp (Giường, Sofa, Bàn trà, Bàn ăn, Bồn tắm, Thảm) đặt vùng giữa/trước chừa lối đi rộng.
- **Tầng 2 (Khi bấm `E` Focus 1 phòng):** Unity làm tối mờ 3 phòng ngoài và **tự động ẩn 2 cạnh tường lửng mặt trước** của phòng đang Focus → biến căn phòng thành góc nhìn **2-Tường Mở chuẩn *Unpacking*** thoáng 100%!

### 1.3. Bảng kích thước chuẩn vàng (`PPU = 64`, `Point`, `Compression = None`)
| Thành phần | Kích thước Pixel chuẩn | Ghi chú |
|---|---|---|
| **Ô gạch sàn lớn (*Macro Tile*)** | **`64 × 32 px`** | Lát sàn liền mạch, tỷ lệ `2:1` nghiêm ngặt |
| **Ô con đặt đồ Tầng 2 (*Sub-grid*)** | **`32 × 16 px`** | Mỗi bậc chiều cao `H = 1` = `8 px`; `Pivot` đáy giữa + `4 px` |
| **Tường sau / Tường cắt lửng / Đế sàn** | Cao **`96 px`** / **`20 px`** / **`8 px`** | Ghép liền khối không hở khe |
| **Đồ đời thực Tầng 2 (`Items_3D/`)** | **60 mã / 88 món** + **10 Thùng kraft** + **12 Rác** | Đủ dày đặc cho mọi mặt bàn, kệ nhiều tầng, gầm tủ & tường |
| **Nhân vật An & Nhi (`Characters/`)** | **`48 × 64 px / khung`**, **đủ 4 hướng** | Sheet `4×6` (`192×384`) + Sheet `4×12` đủ 4 hướng (`192×768`) + 96 frame lẻ |
| **Khung Cận cảnh Tầng 3 (`CloseUp_OCD/`)** | **`360 × 240 px`** (2D phẳng) | Khung tủ & ngăn kéo đầy đặn |
| **Áo treo góc 3/4 trong Tủ (`OCD_01`)** | **CAO `136–144 px`, RỘNG `~60 px`** | **QUAN TRỌNG:** Chiếm `~75%` chiều cao lòng tủ `360×240` (tuyệt đối KHÔNG vẽ bé `64 px` lọt thỏm!) |
| **8 Chiếc tất đơn lẻ (`OCD_02`)** | **CAO `58–64 px`**, **100% cùng chiều xuống-trái** | Vừa vặn 2 chiếc/ô trong khay `2×2` |
| **Sách / Bút / Bát đĩa / Chai lọ (`OCD_03..06`)** | **CAO `48–118 px`** tùy cỡ | To rõ, đầy đặn trong khung `360×240` |

### 1.4. Bảng màu chuẩn Ngôi nhà #1 (`BeOCD_Palette_House01.gpl` v3.1)
- *Hành lang:* Sàn gỗ sồi ấm `#926948` · Tường taupe `#C6B69E`
- *Phòng Ngủ:* Thảm than chì ấm `#4C4A4E` · Tường taupe `#C6B69E` · Gỗ óc chó `#624A38` · Chăn chàm `#404C66`
- *Phòng Khách:* Thảm than chì / Gỗ óc chó `#4C4A4E / #624A38` · Tường gạch trần `#A86246` · Sofa denim `#527294`
- *Nhà Bếp:* Sàn gỗ sồi mật ong `#B68C62` · Tường trắng ngà `#EAECEE` · Ốp gạch đá đen `#3E4044`
- *Phòng Tắm:* Sàn gạch đá đen mờ `#3E4044` · Tường gạch xanh xám `#CBD6DF` · Sứ trắng `#EEF4F8` · Kính vách tắm `#7EA49A`
- *Điểm nhấn đồ vật:* Bìa kraft `#C29466 / #9A724E`, đất nung `#B05244`, vàng mù tạt `#CC9C4A`, rêu trầm `#6C7C60`, tạp dề `#54624C`.

---

## 2. Quy chuẩn 4 Tính năng Mỹ thuật Đặc thù (v3.1)

1. **Áo treo góc nghiêng 3/4 cỡ lớn (`OCD_01`):** 8 file áo (`Shirt_*.png`) cao **`140 px`** (góc nghiêng ~40° trên móc gỗ, thấy rõ cổ áo, vai, tay áo rủ và nếp vải), khi treo 8 cái cạnh nhau trên thanh tủ `360×240` sẽ gối nhẹ lên nhau cực chân thực và lấp đầy 75% không gian lòng tủ.
2. **8 Chiếc tất đơn lẻ cùng 1 chiều (`OCD_02`):** Cả 8 chiếc (`Sock_*.png`, cao `60 px`) đều hướng mũi tất xuống-trái để khi ghép 4 đôi vào 4 ô ngăn kéo nhìn ngay hàng thẳng lối chuẩn OCD.
3. **Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*):** `Mini_Shirt_White.png` (`10×18 px` dáng áo nghiêng 3/4 trắng sáng) & `Mini_BookSpine_White.png` (`6×18 px` gáy sách trắng sáng) cho code tô `SpriteRenderer.color` + `Scale Y` trên tủ/kệ Isometric ngoài phòng.
4. **Đồ cố định mở được & Thùng kraft chuẩn *Unpacking*:**
   - Kệ bếp (`Neat` ↔ `Messy` rút ngăn kéo dao nĩa), Tủ Lavabo (`Neat` ↔ `Open` mở cánh dưới để cất nước giặt/giấy VS), Tủ gương (`Neat` ↔ `Messy`), Ngăn kéo tất & bàn học (`Neat` ↔ `Messy`).
   - 3 trạng thái thùng kraft (`Box_Closed`, `Box_Open`, `Box_Small_Open`) có biểu tượng vận chuyển & giấy kraft vò nhăn bên trong.

---

## 3. Cấu trúc Thư mục Asset Unity (`Assets/_Game/Sprites/`)

```text
Assets/_Game/Sprites/
├── Tiles/              # Gạch sàn 64x32, Tường 96px/20px, Cửa sổ 2:1, 4 Cửa Đóng/Mở + Icon + 5 RoomBase mẫu
├── FixedFurniture/     # Đồ cố định chân thực (có trạng thái Neat/Messy/Open) + 2 Mini trắng
├── Items_3D/           # 60 mã (88 món) đồ đời thực dày đặc + 3 mẫu Thùng kraft + Rác & Bụi
├── CloseUp_OCD/        # 7 Khung tủ/ngăn kéo 2D 360x240 + 56 món cỡ lớn chuẩn tỷ lệ (Áo 3/4 140px, Tất cùng chiều 60px...)
├── Characters/         # An & Nhi tỷ lệ ~2.5 đầu, ĐỦ 4 HƯỚNG (Sheet 4x6 + Sheet 4x12 + 96 frame lẻ)
└── UI/                 # UI tối giản kiểu Unpacking (Logo, Blueprint Map, Camera, Checklist, Khay 6 ô...)
```
