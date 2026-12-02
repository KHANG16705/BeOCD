# QUY TRÌNH CHI TIẾT TRIỂN KHAI GAME BeOCD TỪ SỐ 0 (NHÓM 4 NGƯỜI — 4 TUẦN)

> **Nguyên tắc vàng cho nhóm 4 người:**
> 1. **Code chạy thông toàn bộ 3 Tầng bằng Khối hộp tạm (*Greybox*) trước → rồi mới thay ảnh thật vào sau.**
> 2. **4 người chạy song song ngay từ Ngày 1**, mỗi người test trên 1 Scene nháp riêng để tránh xung đột file `.unity` trên Git.
> 3. Mọi thuật ngữ đều có chú thích dễ hiểu trong dấu ngoặc đơn `(...)`.

---

## NGÀY 0 (KHỞI TẠO MẶT BẰNG CHUNG — 1 ĐẾN 2 GIỜ)

### Bước 0.1: Đồng bộ Unity & GitHub cho cả 4 máy
1. Cả 4 thành viên cài **đúng 1 phiên bản Unity giống hệt nhau: `Unity 6000.6.0f1`** (kèm Visual Studio & Windows Build Support).
2. Tạo dự án **Universal 2D** tên `BeOCD_Unity` tại `d:\LT Game\BeOCD\` (nhớ để trống mục `Source control provider` trong Unity Hub vì đã dùng GitHub).
3. Kiểm tra 2 cài đặt chống lỗi Git trong Unity:
   - `Edit → Project Settings → Version Control → Mode`: **`Visible Meta Files`**
   - `Edit → Project Settings → Editor → Asset Serialization → Mode`: **`Force Text`**
4. Chia nhánh Git: `main` (ổn định) ← `dev` (ghép chung) ← 4 nhánh riêng `feat/tv1-core`, `feat/tv2-systems`, `feat/tv3-art-iso`, `feat/tv4-art-ui`.
5. **Luật chống xung đột Scene:** 4 người dùng 4 Scene nháp riêng (`Dev_TV1_Core`, `Dev_TV2_Systems`, `Dev_TV3_Map`, `Dev_TV4_OCD_UI`). Mọi thứ làm xong lưu thành **Prefab** *(khuôn đúc)* rồi mới ghép vào Scene chính `House_01.unity`.

### Bước 0.2: Khóa cứng Cấu trúc thư mục & Thông số nhập ảnh
- Tạo cấu trúc `Assets/_Game/` gồm: `Audio`, `Data`, `Prefabs`, `Scenes`, `Scripts` (`Core3D/`, `Systems/`, `CloseUpOCD/`, `UI/`), `Sprites`.
- Mọi ảnh `.png` nhập vào Unity phải đặt chuẩn:
  - `Texture Type = Sprite (2D and UI)`, **`Pixels Per Unit (PPU) = 64`**, **`Filter Mode = Point (no filter)`**, **`Compression = None`**, tắt `Generate Mip Maps`.
- Gắn **`Pixel Perfect Camera`** lên `Main Camera`: `Assets PPU = 64`, 2 nấc khung nhìn **`960 × 540`** *(Tầng 1 toàn nhà)* ↔ **`640 × 360`** *(Tầng 2 phóng to phòng)*.

---

## SƠ ĐỒ KIẾN TRÚC CODE (14 FILE SCRIPT C# GỌN GÀNG — CHIA ĐỀU TV1 & TV2)

| Nhóm | File Script (`.cs`) | Phụ trách | Nhiệm vụ duy nhất |
|---|---|---|---|
| **Tầng 2 (3D)** | `ItemData.cs` | TV1 | **ScriptableObject** *(file dữ liệu kéo thả)*: ID, tên, ghi chú, hộp 3D `(W, D, H)`, ảnh `Front/Back`, phòng hợp lệ, âm thanh. |
| **Tầng 2 (3D)** | `ItemInstance.cs` | TV1 | Gắn lên từng đồ 3D ngoài phòng: tọa độ `(x, y, z)`, hướng xoay `(0..3)`, tự `Flip X`, hiệu ứng nhún nhẹ & viền đỏ khi sai. |
| **Tầng 2 (3D)** | `RoomGrid3D.cs` | TV1 | Mảng 3 chiều `ItemInstance[x, y, z]`: đổi tọa độ 3D ↔ 2D, tìm độ cao bề mặt `GetSurfaceHeightAt`, va chạm 3D `CanPlace` và **Sắp xếp đè hình (*Depth Sorting*)**. |
| **Tầng 2 (3D)** | `UnpackingController.cs` | TV1 | Điều khiển chuột Tầng 2: nhặt/thả đồ 3D, xoay `Chuột phải/R`, bóng đổ xanh/đỏ, chặn nhấc đồ bị đè, `Esc` trả về chỗ cũ. |
| **Luật kiểm tra** | `RoomValidator.cs` | TV1 | Kiểm tra đủ 5 điều kiện hoàn thành phòng (hết thùng, hết rác, đúng Tầng 2, xong hết Tủ Tầng 3, không kẹt Khay). |
| **Luật Tầng 3** | `OCDSortValidator.cs` | TV1 | **4 hàm kiểm tra luật OCD siêu gọn:** (1) `CheckColorGroups` *(áo/sách cùng màu đứng liền nhau)*, (2) `CheckHeightOrder` *(sách/chai xếp cao→thấp hoặc thấp→cao)*, (3) `CheckPairs` *(ghép đúng 4 đôi tất)*, (4) `CheckCategorySlots` *(bút/vở/đĩa to–nhỏ/muỗng đũa đúng ngăn)*. |
| **Tầng 1 (Nhà)** | `PlayerController.cs` | TV2 | Lái nhân vật `WASD` theo trục Isometric, `CircleCollider2D` dưới chân trượt tường mượt, đổi animation `Idle / Walk / CarryWalk` + `Flip X`. |
| **Tầng 1 ↔ 2** | `RoomDoor.cs` | TV2 | Vùng cảm biến `Trigger` trước 4 cửa: hiện `[E] Vào Phòng...`, đổi trạng thái cửa & hiện dấu ✓ xanh khi phòng xong. |
| **Tầng 1 ↔ 2** | `CameraZoomController.cs` | TV2 | Chuyển mượt Camera giữa `960×540` (Tầng 1) và `640×360` (Tầng 2) trong `0.4 giây` + làm tối mờ các phòng ngoài. |
| **Tầng 2 (Đồ)** | `CardboardBox.cs` | TV2 | Thùng giấy 3 trạng thái: click rút từng `ItemData` ra chuột, hết đồ biến mất + hạt bụi giấy; kèm click dọn Rác 1 giây. |
| **Liên phòng** | `CarryTrayManager.cs` | TV2 | Khay mang đi (tối đa 6 món) chuyển đồ nhầm phòng xuyên suốt 4 phòng + bật dáng nhân vật ôm Khay. |
| **Tầng 3 (Tủ)** | `CloseUpContainerUI.cs` | TV2 | Mở bảng cận cảnh 2D của từng Hộc tủ/Ngăn kéo (6 tủ `OCD_01..06`), xử lý kéo–thả 2D vào các ô/rãnh, gọi `OCDSortValidator` chấm chuẩn OCD. |
| **Đồng bộ màu** | `MiniColorSyncVisual.cs` | TV2 | **Kỹ thuật ăn tiền:** Khi đóng Tầng 3, tự tô màu 8 áo mini trên Tủ quần áo & 8 gáy sách mini trên Kệ sách Isometric theo đúng thứ tự vừa xếp + tắt lớp ngăn kéo `Messy`! |
| **Hệ thống** | `GameManager.cs` + `SaveSystem.cs` | TV2 | Quản lý trạng thái game, Lưu/Tải JSON cả Tầng 2 lẫn Tầng 3, chụp ảnh **Trước & Sau khi dọn**. |

---

## LỘ TRÌNH THỰC HIỆN SONG SONG 4 TUẦN (NHÓM 4 NGƯỜI)

### TUẦN 1: DỰNG KHUNG 3 TẦNG CHẠY ĐƯỢC BẰNG KHỐI HỘP TẠM (*GREYBOX*)
*Mục tiêu cuối Tuần 1: Đi `WASD` quanh 4 phòng → bấm `E` zoom phòng xếp khối hộp 3D → bấm vào 1 tủ tạm mở ra kéo đổi màu 8 ô áo tạm → đóng lại thấy 8 vệt màu ngoài phòng tự đổi màu theo!*

- **TV3 (làm Ngày 1 đẩy lên `dev` trước):** Vẽ 6 ảnh Greybox tạm + 4 khung `Template 2:1` + chốt 1 Bảng màu chung → dựng khung mặt bằng **Hành lang + 4 Phòng** bằng `Isometric Tilemap` (`Cell Size: X=1, Y=0.5`).
- **TV1:** Viết `ItemData.cs`, `RoomGrid3D.cs` (tọa độ 3D ↔ 2D, `GetSurfaceHeightAt`, `CanPlace`, hoán đổi `W/D` khi xoay) và bản đầu `UnpackingController.cs` (kéo–thả, xoay 4 hướng, xếp chồng khối hộp tạm).
- **TV2:** Viết `PlayerController.cs`, `RoomDoor.cs`, `CameraZoomController.cs` (zoom 2 nấc `960×540` ↔ `640×360`) và khung thử nghiệm `CloseUpContainerUI.cs` + `MiniColorSyncVisual.cs` bằng 8 ô vuông màu tạm.
- **TV4:** Dựng khung UI tạm (*Wireframe*): Main Menu → Chọn Nam/Nữ → HUD 3 tầng → thu thập bộ âm thanh từ dự án cũ + tìm thêm 4 tiếng ASMR (kéo ngăn kéo, móc áo, đồ sứ, mở cửa) + phác thảo 2 nhân vật Nam/Nữ mặc tạp dề.

---

### TUẦN 2: HOÀN THIỆN 100% LUẬT CHƠI + LÀM 1 PHÒNG MẪU THẬT (PHÒNG TẮM)
*Mục tiêu cuối Tuần 2: Toàn bộ cơ chế 3 tầng chạy đủ 100%; riêng **Phòng Tắm** (gồm cả Tầng 2 và Tủ gương Tầng 3 `OCD_06`) chạy bằng **Asset thật 100%** để cả nhóm kiểm định góc nghiêng & màu sắc!*

- **TV1:** Hoàn thiện **Depth Sorting 3D (*Topological Sort*)**, đồ treo tường, 6 tình huống biên (chặn nhấc đồ bị đè, `Esc` trả đồ về chỗ cũ, cấm chặn cửa), `RoomValidator.cs`, và viết trọn bộ **4 luật trong `OCDSortValidator.cs`** (nhóm màu, chiều cao, ghép đôi, đúng ngăn).
- **TV2:** Hoàn thiện `CardboardBox.cs`, dọn rác 1 giây, `CarryTrayManager.cs` (chuyển đồ liên phòng), kết nối đủ khung kéo–thả cho cả **6 loại Tủ/Ngăn kéo Tầng 3**, và `SaveSystem.cs` (Lưu/Tải JSON).
- **TV3:** Làm **Asset thật cho Phòng Tắm** (gạch xanh pastel, tường sứ, Bồn tắm, Lavabo, Máy giặt, Tủ gương `Neat/Messy`, 4 đồ Tầng 2, Thùng giấy, Cửa icon Giọt nước) → thay vào Unity để cả nhóm họp duyệt khóa chuẩn!
- **TV4:** Hoàn thiện **2 Nhân vật Nam & Nữ mặc tạp dề** + **6 món đồ 2D trong Tủ gương Tắm (`OCD_06`)** + giao diện UI Pixel Art ấm cúng.

---

### TUẦN 3: SẢN XUẤT HÀNG LOẠT 3 PHÒNG CÒN LẠI & 5 TỦ OCD — ĐỦ NGÔI NHÀ #1
*Mục tiêu cuối Tuần 3: Chơi trọn vẹn Ngôi nhà #1 (4 phòng, 28 đồ 3D + 48 đồ trong 6 Tủ OCD + 5 món nhầm phòng) bằng **100% Asset thật**!*

- **TV3:** Làm sàn/tường, đồ cố định 1 hướng (kèm `Mini_Shirt_White`, `Mini_BookSpine_White`, miếng `Messy` ngăn kéo) và 24 món đồ Tầng 2 cho **Phòng Ngủ, Phòng Khách, Nhà Bếp** + 8 rác + 3 icon cửa còn lại.
- **TV4:** Làm nốt **42 món đồ 2D phẳng** cho 5 Tủ/Ngăn kéo còn lại (`OCD_01` 8 áo, `OCD_02` 8 tất, `OCD_03` 10 đồ bàn học, `OCD_04` 8 sách, `OCD_05` 16 bát đĩa & muỗng đũa) + gắn trọn bộ âm thanh ASMR (có đổi nhẹ `Pitch 0.95–1.05`).
- **TV1 & TV2:** Nhập đủ dữ liệu 28 `ItemData` + 6 cấu hình Tủ OCD, xếp sẵn trạng thái bừa bộn ban đầu & 5 món nhầm phòng cho nhà vợ chồng Minh & Lan, cài đặt yêu cầu riêng (Khung ảnh cưới & Laptop), Onboarding 2 phút đầu và tính năng chụp ảnh **Trước & Sau**.

---

### TUẦN 4: ĐÁNH BÓNG (*POLISH / JUICE*), KIỂM THỬ `TC01–TC16` & ĐÓNG GÓI `.EXE`
1. **Đánh bóng cảm giác chơi (*Juice*):**
   - Hiệu ứng thả đồ nhún nhẹ `0.15s`, hạt bụi giấy khi khui thùng, tia lấp lánh khi đạt chuẩn OCD & hoàn thành phòng.
   - Đèn **URP 2D Light**: phòng chưa dọn sáng `85%` hơi trầm → dọn xong bật sáng ấm `100%` kèm tia nắng xiên qua cửa sổ!
2. **Kiểm thử nghiệm thu (`TC01–TC16` trong GDD):** TV4 dẫn dắt chạy sạch 16 bài test, kiểm tra kỹ nhất: **đồng bộ màu Tủ quần áo & Kệ sách khi thoát Tầng 3**, lưu/tải JSON không mất đồ, không lỗi đè hình 3D.
3. **Đóng gói & Demo:** Xuất `BeOCD.exe` test trên máy khác + quay video demo 90 giây nổi bật chuỗi: *Chọn nhân vật → Đi mở cửa → Xếp phòng 3D → Mở tủ quần áo xếp dải màu → Đóng tủ thấy tủ ngoài phòng đổi đúng dải màu → Màn Trước & Sau*!

---

## 6 LỖI KINH ĐIỂN NGƯỜI MỚI HAY GẶP (VÀ CÁCH NÉ NGAY)

1. **Ảnh Pixel Art bị mờ:** Quên chỉnh `Filter Mode = Point (no filter)` và `Compression = None` khi nhập ảnh vào Unity.
2. **Đồ Tầng 2 lơ lửng hoặc lún mặt bàn:** Quên đặt **Điểm gốc chân (*Pivot*)** ở góc nhọn đáy hộp 3D cách mép dưới `4 px`.
3. **Bấm chuột Tầng 2 chọn nhầm món đứng sau:** Luôn ưu tiên chọn món có `sortingOrder` lớn nhất *(vẽ trên cùng)* trước.
4. **Quên đổi `W` và `D` khi xoay 90° ở Tầng 2:** Món `2×1` xoay ngang phải đổi hộp va chạm thành `1×2`.
5. **Xung đột file `.unity` giữa 4 người:** Tuyệt đối tuân thủ **4 Scene nháp riêng**, chỉ ghép Prefab vào `House_01.unity`.
6. **Xếp màu ngược chiều ở Tầng 3 bị báo sai oan:** Luôn viết hàm `CheckColorGroups` kiểm tra **tính liền kề của các cụm cùng màu** chứ không ép cứng màu Đỏ phải đứng đầu tiên!
