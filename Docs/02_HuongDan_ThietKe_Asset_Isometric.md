# HƯỚNG DẪN THIẾT KẾ & CHUẨN BỊ ASSET ISOMETRIC 2.5D (PIXEL ART)

> **Mục tiêu của tài liệu này:** Giúp bạn tạo ra bộ hình ảnh (**Asset**) bằng **AI kết hợp chỉnh tay** (Aseprite / Pixelorama / Photopea) sao cho khi kéo vào Unity thì **khớp khít 100% với Khối hộp va chạm 3D**, không bị lệch góc, không bị lơ lửng và giúp bạn **tự code cực kỳ nhàn**.

---

## 1. Năm quy chuẩn kỹ thuật BẮT BUỘC PHẢI NHỚ trước khi vẽ

### 1.1. Tỷ lệ góc nghiêng Isometric `2:1`
- Mọi đường thẳng chạy dọc theo sàn nhà, cạnh bàn, chân tường đều phải tuân theo đúng tỷ lệ: **đi ngang 2 pixel thì đi lên (hoặc xuống) 1 pixel**.
- Nếu AI vẽ bị dốc hơn (`1:1`) hoặc bẹt hơn (`3:1`), khi đặt đồ lên sàn sẽ bị lệch phối cảnh → bắt buộc phải nắn lại ở bước chỉnh sửa.

```text
Minh họa đường chéo 2:1 chuẩn Pixel Art:
        ■■
      ■■
    ■■
  ■■
```

### 1.2. Bảng kích thước chuẩn vàng (đã chốt độ mịn `2×2`)
| Thành phần | Kích thước Pixel chuẩn | Ghi chú dễ nhớ |
|---|---|---|
| **1 Ô gạch sàn lớn (*Macro Tile*)** | **`64 × 32 px`** | Dùng lát sàn, dựng tường, kích thước 1 bước đứng nhân vật |
| **1 Ô con đặt đồ (*Sub-grid*)** | **`32 × 16 px`** | 1 ô gạch sàn chia làm `2 × 2` ô con |
| **1 Tầng chiều cao (*Height Step*)** | **`8 px`** | Cứ tăng 1 bậc chiều cao hộp 3D là nhích ảnh lên trên `8 px` |
| **Tường phía sau (*Back Wall*)** | Cao **`96 px`** (`12` tầng cao) | Đủ chỗ treo tranh, đồng hồ, cửa sổ, kê tủ cao |
| **Tường lửng phía trước (*Cutaway Wall*)** | Cao **`16–24 px`** | Cắt thấp để không che mất đồ đạc & nhân vật bên trong |
| **Chiều cao nhân vật (*Player*)** | Cao khoảng **`56–64 px`** | Cao tương đương 1 cánh cửa nhỏ, thấp hơn tủ quần áo một chút |

### 1.3. Điểm gốc chân (*Pivot* — điểm neo để đặt ảnh vào game)
- **Pivot** *(điểm gốc)* là cái "đinh ghim" để Unity biết phải đặt bức ảnh vào đúng tọa độ nào trên bản đồ.
- **Quy ước duy nhất cho MỌI món đồ 3D:**
  > **Góc nhọn dưới cùng (mũi đáy phía trước) của Khối hộp 3D luôn nằm ở chính giữa cạnh dưới ảnh, cách mép dưới cùng đúng `4 px` (hoặc `8 px`).**
- Chỉ cần giữ đúng 1 quy ước này cho tất cả đồ vật, khi code bạn viết đúng **1 dòng công thức chung**, không bao giờ phải ngồi căn chỉnh tay từng món!

### 1.4. Mẹo giảm mạnh công vẽ cho nhóm 4 người: Đồ cố định chỉ vẽ 1 hướng, đồ xoay chỉ vẽ 2 hướng!
- **Với Đồ nội thất to cố định (*Fixed Furniture* — Giường, Sofa, Tủ lạnh, Bếp, Kệ TV, Bồn tắm, Lavabo, Bàn làm việc...):** Vì người chơi không xoay/di chuyển các món này, bạn **CHỈ CẦN VẼ ĐÚNG 1 HƯỚNG DUY NHẤT** khớp với vị trí đặt trong phòng! *(Tiết kiệm tới 40% công vẽ cho cả dự án!)*
- **Với Đồ tương tác nhỏ/vừa xoay được (*Movable Items*):** Trong góc nhìn Isometric `2:1`, hướng **Trước-Phải** và **Trước-Trái** là hình lật gương ngang của nhau; hướng **Sau-Phải** và **Sau-Trái** cũng là hình lật gương ngang của nhau!
  - Đồ tròn/đối xứng (cốc, chậu cây, chai dầu gội, cuộn giấy, đĩa): **chỉ cần vẽ 1 tấm `Front` duy nhất**.
  - Đồ có mặt trước/sau rõ (laptop, đồng hồ, gối, nồi, sách): **chỉ cần vẽ 2 tấm (`Front` + `Back`)**, vào Unity bật **`Flip X`** *(lật ảnh qua gương theo chiều ngang)* là tự động có đủ **4 hướng xoay**!

### 1.5. Quy tắc màu sắc & Viền (để ảnh AI không bị "lệch tông")
- **Dùng chung 1 Bảng màu (*Color Palette*):** Chọn sẵn 1 bảng màu ấm khoảng **32–48 màu** (ví dụ tải miễn phí trên trang *Lospec.com* các bảng màu tên *Warm Cozy / Wood & Sage*). Mọi ảnh AI sau khi chỉnh xong đều **ép về đúng bảng màu này** → cả căn nhà lập tức trông như do 1 họa sĩ chuyên nghiệp vẽ!
- **Viền (*Outline*):** Dùng màu **nâu đậm / tím than đậm** (không dùng đen tuyền `#000000`) dày đúng `1 px` → nhìn cực kỳ dịu mắt và ấm cúng.
- **Cấm viền mờ (*Anti-aliasing*):** Mép ngoài của ảnh phải hoàn toàn sắc nét (chỉ có 2 trạng thái: trong suốt hoàn toàn `Alpha = 0` hoặc đặc hoàn toàn `Alpha = 255`), không để viền trắng mờ lấm tấm.

---

## 2. Quy trình 4 bước: Tạo ảnh bằng AI → Chỉnh thành Pixel Art chuẩn game

Đây là quy trình dễ nhất cho người mới với bộ công cụ **AI + Photopea (web miễn phí) + Aseprite / Pixelorama**:

### Bước 1: Tạo sẵn bộ "Khung hộp 3D mẫu" (*Template*)
Trước khi vẽ/sửa bất kỳ món đồ nào, bạn mở **Aseprite** (hoặc **Pixelorama**), tạo sẵn 4 file khung lưới hình hộp Isometric `2:1` vẽ bằng nét đỏ mờ ở **Layer dưới cùng** *(lớp nền tham chiếu, lúc xuất ảnh sẽ tắt mắt ẩn đi)*:
- `Template_1x1x2.png` (cho cốc, lọ gia vị, chậu cây nhỏ — đáy `32×16 px`).
- `Template_2x2x2.png` (cho thùng carton, ghế, tủ đầu giường — đáy `64×32 px`).
- `Template_4x2x4.png` (cho bàn làm việc, sofa, kệ TV — đáy `96×48 px` khung bao).
- `Template_4x6x3.png` (cho giường ngủ).

### Bước 2: Tạo ảnh gốc bằng AI (Prompt mẫu chuẩn Isometric)
Khi nhờ AI tạo đồ vật, luôn yêu cầu **nền trắng trơn**, **1 món duy nhất**, **góc Isometric 2:1**, **không đổ bóng nền**:

> **Prompt mẫu cho Đồ nội thất / Đồ nhỏ:**
> *"Cozy pixel art isometric wooden desk, strict 2:1 isometric projection, facing bottom-right, warm pastel wood color palette, clean 1px dark brown outline, game asset sprite, isolated on pure solid white background, no drop shadow, no floor, no extra objects, crisp pixels."*
>
> *(Muốn tạo mặt sau `Back` thì đổi `facing bottom-right` thành `back view facing top-left` hoặc `rear view`).*

> **Prompt mẫu cho Sàn / Tường (Tileset):**
> *"Seamless pixel art isometric wooden plank floor tile, strict 2:1 diamond shape, warm cozy honey wood tone, game tileset asset, isolated on white background, flat top-down isometric lighting."*

### Bước 3: Nắn góc & Thu nhỏ về đúng kích thước bằng Photopea (nếu ảnh AI bị lệch)
1. Mở ảnh AI trên **Photopea.com** (miễn phí, không cần cài).
2. Tách nền trắng bằng công cụ cây đũa thần (*Magic Wand*) → xóa nền thành trong suốt.
3. Đặt file **Khung hộp 3D mẫu** (`Template`) lên trên làm thước đo.
4. Nếu chân bàn hơi lệch góc `2:1`, bấm `Ctrl + Alt + T` → giữ `Ctrl` kéo nhẹ các góc để cạnh đáy song song đúng với khung mẫu.
5. Thu nhỏ ảnh về đúng kích thước thật bằng chế độ **`Nearest Neighbor`** *(thu nhỏ giữ nguyên hạt vuông sắc nét, tuyệt đối không chọn Bilinear/Bicubic vì sẽ làm nhòe ảnh)*.

### Bước 4: Tỉa pixel sạch sẽ & Ép bảng màu trong Aseprite / Pixelorama
1. Mở file ảnh đã thu nhỏ trong **Aseprite** (hoặc **Pixelorama / LibreSprite**).
2. Chọn tính năng **Color Mode → Indexed** *(Chuyển sang chế độ bảng màu cố định)* và nạp **Bảng màu Cozy 32–48 màu** của game → màu sắc lập tức đồng bộ!
3. Dùng bút `1 px` vẽ lại nhanh những chỗ viền bị đứt, xóa các hạt pixel thừa ngoài viền.
4. Căn góc nhọn dưới cùng của vật thể khớp đúng vào **Điểm gốc chân (Pivot)** trên khung mẫu → tắt lớp khung mẫu → **Export ra `.png`**.

---

## 3. Lưu ý đặc biệt cho 3 loại Asset hay gặp khó

### 3.1. Hai Nhân vật Isometric (Nam & Nữ mặc tạp dề đồng phục BeOCD)
- **Tỷ lệ:** Cao khoảng `56–64 px`, rộng chân khoảng `24–32 px` (đứng vừa khít 1 ô gạch sàn `64×32 px`).
- **Mẹo tiết kiệm công cho 2 nhân vật:** Vẽ chung **1 khung thân mặc áo sáng + tạp dề xanh rêu đồng phục BeOCD**, chỉ thay phần **đầu & kiểu tóc** (Nam tóc ngắn gọn / Nữ tóc búi cao)!
- **Số hướng cần vẽ:** Chỉ cần vẽ **2 hướng chéo**:
  1. `DownRight` *(quay mặt đi chéo xuống-phải)* → Unity tự `Flip X` thành `DownLeft`.
  2. `UpRight` *(quay lưng đi chéo lên-phải)* → Unity tự `Flip X` thành `UpLeft`.
- **Đúng 3 bộ động tác tối giản cho bản MVP:**
  - `Idle` *(đứng yên)*: 2 khung hình (thở nhẹ).
  - `Walk` *(đi bộ tay không)*: 4 khung hình (đứng → bước chân trái → đứng → bước chân phải).
  - `CarryWalk` *(đi bộ hai tay ôm Khay đồ)*: 4 khung hình.

### 3.2. Cách thiết kế Asset để PHÂN BIỆT RÕ 4 PHÒNG & THÙNG GIẤY CHƯA KHUI
1. **Phân biệt 4 phòng ngay từ bản đồ to (không cần đọc chữ):**
   - **Phòng Ngủ:** Sàn gỗ vàng ấm + tường kem ấm + icon **Cái giường** gắn trên cửa.
   - **Phòng Khách:** Sàn gỗ nâu trầm + thảm lớn + tường xanh xô thơm (*Sage Green*) nhạt + icon **Cái sofa** trên cửa.
   - **Nhà Bếp:** Sàn gạch vuông ca-rô trắng–kem + tường ốp gạch thẻ trắng + icon **Dao nĩa** trên cửa.
   - **Phòng Tắm:** Sàn gạch men xanh dương nhạt + tường ốp gạch sứ trắng–xanh + icon **Giọt nước** trên cửa.
2. **Thiết kế Thùng giấy chưa khui (*Carton Boxes*):**
   - Vẽ **3 trạng thái hình ảnh**: `Box_Closed.png` *(đóng kín dán băng keo)*, `Box_Open.png` *(mở 4 cánh nắp, thấy đồ lấp ló bên trong)*, và hiệu ứng gấp gọn biến mất khi rỗng.
   - Dán thêm **nhãn icon nhỏ (hoặc dải băng keo màu)** bên hông thùng để người chơi dễ nhận diện nhóm đồ bên trong.
3. **Tường phòng & Cánh cửa (*Cutaway Wall*):**
   - **Tường phía sau (2 mặt tường nhìn thấy mặt trong):** Vẽ đầy đủ chiều cao `96 px`, có chân tường gỗ/gạch.
   - **Tường phía trước / Vách ngăn giữa các phòng:** Vẽ phiên bản **tường lửng (cao `20 px`)** để không che khuất nhân vật và đồ đạc.
   - **Cánh cửa phòng:** Vẽ 2 trạng thái `Door_Closed` *(đóng)* và `Door_Open` *(mở hé)* — chỉ cần vẽ 1 hướng, hướng còn lại tự `Flip X`.

### 3.3. Kệ sách / Tủ mở nhiều tầng (Đặt đồ vào BÊN TRONG)
- Với **cái bàn thường** (chỉ đặt đồ lên mặt trên): Vẽ liền 1 tấm ảnh bình thường.
- Với **kệ mở nhiều tầng** (nếu muốn nhét sách/cốc vào các tầng bên dưới): Tách ảnh làm 2 tấm cùng kích thước:
  - `Shelf_Back.png`: Mặt lưng + các tấm ván đỡ.
  - `Shelf_FrontFrame.png`: 2 thanh cột đứng phía trước.
  - *(Mẹo cho bản MVP Ngôi nhà #1: Bạn có thể chỉ dùng **bàn, kệ TV, mặt tủ, và tường treo** trước để đỡ phải tách lớp kệ nhiều tầng; để sang Ngôi nhà #2 hãy làm kệ mở nhiều tầng!)*

---

## 4. Quy ước đặt tên file & Thư mục (để Code cực nhàn)

```text
Assets/_Game/Sprites/
├── Greybox/                      # 6 ảnh khối hộp tạm dùng cho Giai đoạn 1
│   ├── GB_Tile_Floor.png
│   ├── GB_Tile_Wall.png
│   ├── GB_Box_Table.png
│   ├── GB_Box_Small.png
│   ├── GB_Box_WallItem.png
│   └── GB_Player.png
├── Tiles/                        # Gạch sàn, tường, cửa sổ, cánh cửa thật
│   ├── Tile_Floor_Wood.png
│   ├── Tile_Floor_Kitchen.png
│   ├── Tile_Wall_Cream_Back.png
│   ├── Tile_Wall_Cream_Low.png
│   └── Tile_Door_Closed.png
├── Items/                        # Đồ nội thất & đồ nhỏ (đặt tên đồng nhất!)
│   ├── Item_Desk_Front.png
│   ├── Item_Desk_Back.png
│   ├── Item_Mug_Front.png        # Đồ tròn đối xứng chỉ cần 1 file _Front!
│   └── Item_Painting_Front.png
├── Characters/                   # Nhân vật
│   └── Player_Organizer_Sheet.png
└── UI/                           # Nút bấm, khung giấy nhắn, icon khay mang đồ
```

---

## 5. Checklist Asset theo từng giai đoạn (KHÔNG làm dồn 1 lúc!)

- [ ] **Giai đoạn 1 (Greybox — làm trong 15 phút):** Vẽ đúng **6 tấm ảnh tạm** trong thư mục `Greybox/` để chạy toàn bộ game trước.
- [ ] **Giai đoạn 2 (1 Phòng mẫu — Phòng Ngủ):** Làm thật **1 mẫu gạch sàn + 1 mẫu tường + 1 cánh cửa + 1 nhân vật + 10 món đồ Phòng Ngủ** → đưa vào Unity test tỷ lệ & màu sắc.
- [ ] **Giai đoạn 3 (Hoàn thiện Ngôi nhà #1):** Làm nốt **18 món đồ** của Phòng Khách & Nhà Bếp + **Thùng giấy** + **Túi rác/Bụi** + **Khung giao diện UI**.
