# HƯỚNG DẪN THIẾT KẾ & CHUẨN BỊ ASSET CHO BeOCD (PIXEL ART 3 TẦNG)

> **Mục tiêu:** Giúp TV3 & TV4 dùng **AI kết hợp chỉnh tay** (Photopea + Aseprite / Pixelorama) tạo ra bộ ảnh vừa khớp **Khối hộp 3D Isometric `2:1`** ở Tầng 1–2, vừa sắc nét to rõ ở **Cận cảnh Tủ/Ngăn kéo OCD 2D** ở Tầng 3, đồng bộ 100% như do một họa sĩ duy nhất vẽ.

---

## 1. Năm quy chuẩn mỹ thuật & kỹ thuật BẮT BUỘC PHẢI NHỚ

### 1.1. Tỷ lệ góc nghiêng Isometric `2:1` (cho Tầng 1 & Tầng 2)
- Mọi đường chéo sàn, tường, chân bàn phải đi theo tỷ lệ **2 ngang : 1 dọc** (`■■` rồi xuống/lên `1 px`).
- **Tầng 3 (Cận cảnh Tủ/Ngăn kéo OCD) KHÔNG dùng góc nghiêng!** Tầng 3 vẽ **2D nhìn thẳng hoàn toàn** (nhìn thẳng mặt trước cho Tủ quần áo/Kệ sách/Tủ gương; nhìn thẳng từ trên xuống cho Ngăn kéo tất/Bàn học/Muỗng đũa) → **cực kỳ dễ cho AI tạo ảnh đẹp ngay từ lần đầu!**

### 1.2. Bảng kích thước chuẩn vàng
| Thành phần | Kích thước Pixel chuẩn | Ghi chú |
|---|---|---|
| **Ô gạch sàn lớn (*Macro Tile*)** | **`64 × 32 px`** | Lát sàn, dựng tường, kích thước 1 bước đứng nhân vật (`PPU = 64`) |
| **Ô con đặt đồ Tầng 2 (*Sub-grid*)** | **`32 × 16 px`** | Chia `2×2` từ ô lớn; mỗi bậc chiều cao = **`8 px`** |
| **Tường sau / Tường lửng trước** | Cao **`96 px`** / **`20 px`** | Tường sau treo tranh/cửa sổ; tường trước cắt thấp khỏi che đồ |
| **Nhân vật Nam & Nữ mặc tạp dề** | Cao **`56–64 px`** | Đứng vừa khít 1 ô sàn `64×32 px` |
| **Khung cận cảnh Tủ/Ngăn kéo (Tầng 3)** | Khoảng **`360 × 240 px`** | Phóng to sắc nét trên màn hình `640×360` / `1920×1080` |
| **Đồ li ti trong Tủ/Ngăn kéo (Tầng 3)** | Cỡ **`24–64 px`** | To rõ từng cây bút, họa tiết đôi tất, màu áo, bát đĩa! |

### 1.3. Điểm gốc chân (*Pivot*) & Quy tắc tiết kiệm công vẽ cho nhóm 4 người
- **Pivot đồ Tầng 2:** Góc nhọn đáy dưới cùng của Khối hộp 3D luôn đặt ở chính giữa cạnh dưới ảnh, cách mép dưới **`4 px`**.
- **Đồ nội thất to cố định (*Fixed Furniture* — Giường, Sofa, Tủ, Bàn, Bếp, Lavabo...):** **CHỈ VẼ ĐÚNG 1 HƯỚNG DUY NHẤT** khớp phòng (tiết kiệm 40% công vẽ!).
- **Đồ nhỏ Tầng 2 xoay được:** Đồ tròn/đối xứng (cốc, chậu cây, bình hoa, hộp) chỉ vẽ **1 tấm `Front`**; đồ có mặt trước/sau rõ (laptop, gối, đồng hồ, nồi) chỉ vẽ **2 tấm `Front` + `Back`** rồi Unity tự lật ngang (**`Flip X`**) thành 4 hướng!

### 1.4. Bảng màu chuẩn Ngôi nhà #1 & Hướng ánh sáng (Ép chung 1 Palette!)
- **Viền nét (*Outline*):** Dày đúng `1 px` màu nâu gỗ đậm **`#3B2D26`** (cấm đen tuyền `#000000`, cấm viền mờ bán trong suốt *anti-aliasing*).
- **Hướng ánh sáng duy nhất:** Chiếu từ **Trên-Trái → Dưới-Phải** (mặt trên sáng nhất, mặt trái sáng vừa, mặt phải tối 1 tông).
- **Bảng màu nền dịu (Sàn, Tường, Đồ cố định) vs Màu nổi (Đồ nhặt được):**
  - *Hành lang:* Sàn `#D8B384`, tường `#F3EAD8`.
  - *Phòng Ngủ:* Sàn `#C99A6B`, tường `#F6EFE2`, chăn `#7F9A78`.
  - *Phòng Khách:* Sàn `#A97B56`, tường `#C8D6C5`, sofa `#EAE2D3`.
  - *Nhà Bếp:* Gạch ca-rô `#EFE7D8` / `#FAF6EE`, tủ `#6D8A73`.
  - *Phòng Tắm:* Gạch xanh pastel `#BBD9E2`, tường `#EEF6F8`.
  - *Điểm nhấn (Áo, Sách, Tất, Bút, Đồ nhặt được):* Đỏ đất `#C95B5B`, Cam đất `#D97A54`, Vàng bơ `#E8BE5D`, Xanh rêu `#6D8A73`, Xanh navy `#4A6685`, Kem `#F7F1E5`.

---

## 2. Cách tạo Asset cho 3 tính năng ĐẶC BIỆT của **BeOCD**

### 2.1. Cách làm **Đồng bộ màu trực tiếp (*Dynamic Mini-Color Sync*)** cho Tủ quần áo & Kệ sách
Để khi thoát Tầng 3 ra phòng Isometric thấy ngay **đúng thứ tự màu** người chơi vừa xếp mà không phải vẽ hàng chục tấm ảnh tủ:
1. Vẽ tấm ảnh **Tủ quần áo Isometric (cửa mở)** với thanh treo bên trong **trống trơn**.
2. Vẽ thêm **ĐÚNG 1 TẤM ẢNH NHỎ** `Mini_Shirt_White.png` *(hình 1 chiếc áo treo tí hon cỡ `8×16 px` tô màu trắng sáng có 2 sắc độ xám nhẹ để tạo nếp vải)*.
3. Trong Unity, đặt 8 bản sao của `Mini_Shirt_White` xếp thẳng hàng trên thanh treo tủ → code tự gán màu (`SpriteRenderer.color`) theo đúng 8 chiếc áo người chơi vừa xếp ở Tầng 3!
4. Làm y hệt cho **Kệ sách Phòng Khách**: vẽ kệ sách trống + **1 tấm** `Mini_BookSpine_White.png` (`6×18 px` màu trắng) → đặt 8 cuốn trên kệ, code tự tô màu và co giãn nhẹ chiều cao (`Scale Y`) đúng theo thứ tự sách vừa xếp!

### 2.2. Cách làm **2 Trạng thái Ngăn kéo** & **3 Trạng thái Thùng giấy**
- **Ngăn kéo trên Bàn học, Tủ quần áo (ngăn tất), Bếp, Tủ gương Tắm:**
  - Vẽ phiên bản gốc đồ cố định ở trạng thái **Gọn gàng đóng kín (`Neat`)**.
  - Cắt thêm 1 miếng nhỏ phủ lên đúng vị trí cánh ngăn kéo ở trạng thái **Kéo hé bừa bộn (`Messy`)** (thò nhẹ mép tất/bút/muỗng ra ngoài). Lúc chưa dọn thì bật miếng `Messy` lên; dọn xong Tầng 3 thì tắt miếng `Messy` đi là ngăn kéo lập tức khép phẳng phiu!
- **Thùng giấy chưa khui (4 thùng — 1 mẫu dùng chung, chỉ đổi nhãn dán icon phòng):**
  - `Box_Closed.png` *(đóng kín băng keo)* + `Box_Open.png` *(mở 4 cánh thấy đồ lấp ló)*.

### 2.3. Hai Nhân vật Nam & Nữ mặc tạp dề đồng phục BeOCD (TV4 phụ trách)
- Dùng chung **1 khung thân** (áo sơ mi kem + tạp dề xanh rêu + quần tối + giày nâu), chỉ thay phần đầu & tóc (Nam tóc ngắn / Nữ tóc búi cao).
- Chỉ vẽ **2 hướng chéo** (`DownRight` & `UpRight`) → Unity tự `Flip X` thành 4 hướng!
- 3 động tác tối giản: `Idle` (2 khung), `Walk` (4 khung), `CarryWalk` *(hai tay ôm Khay gỗ)* (4 khung).

---

## 3. Quy trình 4 bước: Tạo bằng AI → Chỉnh thành Pixel Art chuẩn game

1. **Bước 1 — Tạo Khung hộp mẫu (*Template*):** Trong Aseprite / Pixelorama tạo sẵn 4 khung hình hộp Isometric `2:1` mờ (`1×1×2`, `2×2×2`, `4×2×4`, `4×6×3`) để căn khớp 100% với hộp va chạm 3D.
2. **Bước 2 — Tạo ảnh gốc bằng AI (Prompt mẫu chuẩn):**
   - **Prompt cho Đồ Isometric Tầng 2:**
     > *"Cozy pixel art isometric [tên món đồ], strict 2:1 isometric projection, facing bottom-right, warm honey wood and pastel color palette, crisp 1px dark brown outline (#3B2D26), top-left lighting, isolated on pure solid white background, no drop shadow, no floor, clean pixel art game sprite."*
   - **Prompt cho Đồ phẳng Tầng 3 (Áo treo, Tất, Bút, Vở, Bát đĩa, Muỗng đũa, Chai lọ):**
     > *"Cozy flat 2D pixel art game sprite set of [8 folded colorful socks / 8 hanging shirts / kitchen utensils spoon fork chopsticks], straight front-facing orthographic view (NOT isometric), warm pastel colors, crisp 1px dark brown outline (#3B2D26), isolated on pure solid white background, clean game asset."*
3. **Bước 3 — Xử lý ở Photopea.com (miễn phí):** Tách nền trắng → nếu là đồ Isometric hơi lệch góc thì `Ctrl+Alt+T` nắn nhẹ khớp khung mẫu `2:1` → thu nhỏ bằng chế độ **`Nearest Neighbor`** *(cấm chọn Bilinear)*.
4. **Bước 4 — Hoàn thiện ở Aseprite / Pixelorama:** Nạp chung **1 Bảng màu (`Color Palette` 32–48 màu)** → tỉa sạch viền mờ → đặt đúng **Điểm gốc chân (`Pivot`)** → Export `.png`.

---

## 4. Cấu trúc Thư mục Asset chuẩn trong Unity (`Assets/_Game/Sprites/`)

```text
Assets/_Game/Sprites/
├── Greybox/                  # 6 ảnh tạm chạy Tuần 1 (TV3)
├── Tiles/                    # Gạch sàn & tường 4 phòng + 4 cửa có icon (TV3)
├── FixedFurniture/           # Đồ to cố định 1 hướng + miếng ngăn kéo Messy + Mini trắng (TV3)
├── Items_3D/                 # 28 món đồ Isometric Tầng 2 + 4 Thùng + Rác (TV3)
├── CloseUp_OCD/              # Khung 6 tủ/ngăn kéo 2D + 48 món đồ li ti Tầng 3 (TV4)
├── Characters/               # Sprite Sheet Nhân vật Nam & Nữ mặc tạp dề (TV4)
└── UI/                       # Khung giấy yêu cầu, Khay mang đi, Nút gỗ, Icon (TV4)
```

---

## 5. Checklist sản xuất Asset theo từng Tuần (Chia đều TV3 & TV4)

- **Tuần 1:**
  - TV3: 6 ảnh **Greybox** tạm + 4 khung `Template 2:1` + chốt 1 file **Bảng màu (`.pal`/`.gpl`)** chung cho cả nhóm.
  - TV4: Phác thảo 2 nhân vật Nam/Nữ + Khung UI tạm (*Wireframe*).
- **Tuần 2 (1 Phòng Mẫu thật — PHÒNG TẮM):**
  - TV3: Gạch sàn/tường Phòng Tắm + 3 đồ cố định (Bồn tắm, Lavabo, Máy giặt) + Tủ gương (`Neat/Messy`) + 4 đồ Phòng Tắm Tầng 2 + Thùng giấy 2 trạng thái + Cửa icon Giọt nước.
  - TV4: Hoàn thiện **2 Nhân vật Nam & Nữ** + **6 món đồ 2D trong Tủ gương Tắm (`OCD_06`)** + Khung UI Pixel Art thật.
- **Tuần 3 (Hoàn thiện nốt 3 phòng & 5 Tủ OCD còn lại):**
  - TV3: Gạch sàn/tường, đồ cố định 1 hướng (kèm `Mini_Shirt_White`, `Mini_BookSpine_White`, miếng `Messy` ngăn kéo) và 24 món đồ Tầng 2 cho **Phòng Ngủ, Phòng Khách, Nhà Bếp**.
  - TV4: **42 món đồ 2D còn lại** cho `OCD_01` (8 áo), `OCD_02` (8 tất), `OCD_03` (10 đồ bàn học), `OCD_04` (8 sách), `OCD_05` (16 bát đĩa & muỗng đũa) + hoàn thiện UI & Âm thanh.
