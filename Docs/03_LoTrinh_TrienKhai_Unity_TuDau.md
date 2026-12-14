# QUY TRÌNH TRIỂN KHAI GAME BeOCD TỪ SỐ 0 (v3.1 — NHÀ LIỀN KHỐI · MẬT ĐỘ UNPACKING · 4 TUẦN)

> **Dự án FG_BeOCD hiện tại** đã có [phòng ngủ Warm Oak](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Scenes/Bedroom_36_WarmOak_Demo.unity). Dùng [chuẩn asset mới](02_HuongDan_ThietKe_Asset_Isometric.md) với ô 128×64 và 128 PPU. Các bước 64 PPU và số lượng dưới đây thuộc lộ trình v3.1.

> **Cập nhật v3.1:** Giữ nguyên kiến trúc **Ngôi nhà #1 liền 1 khối quanh Hành lang trung tâm** và **Hệ thống 3 Tầng Zoom gốc của BeOCD**, kết hợp phong cách mỹ thuật chân thực *Grounded Unpacking Pixel Art*, cơ chế **ẩn tường trước khi Focus (`Cutaway Fade`)**, **viền đỏ báo đặt sai (*Red Outline*)**, kho **60 mã / 88 món Tầng 2 + 10 thùng kraft + 12 rác/bụi** và **56 món Tầng 3 cỡ lớn chuẩn tỷ lệ**.

---

## NGÀY 0: KHỞI TẠO UNITY & ĐỒNG BỘ ASSET (`PPU = 64`)

1. Cài đồng nhất **Unity `6000.6.0f1`** (Universal 2D), bật `Visible Meta Files` & `Force Text`, chia 4 nhánh Git + 4 Scene nháp riêng chống xung đột.
2. Nhập toàn bộ `Assets/_Game/Sprites/` chuẩn: `Sprite (2D and UI)`, **`PPU = 64`**, **`Point (no filter)`**, **`Compression = None`**, tắt Mip Maps.
3. Gắn `Pixel Perfect Camera` (`Assets PPU = 64`): **`960 × 540`** *(Tầng 1 Toàn nhà liền khối)* ↔ **`640 × 360`** *(Tầng 2 Focus 1 phòng)*.
4. Dùng [AssetManifest_BeOCD.json](../Assets/_Game/Data/AssetManifest_BeOCD.json) nạp tự động `Pivot`, hộp 3D `(W, D, H)` và danh mục phòng.

---

## KIẾN TRÚC CODE (14 FILE SCRIPT C# — CHIA ĐỀU TV1 & TV2)

| Nhóm | File Script (`.cs`) | Phụ trách | Nhiệm vụ chính (v3.1) |
|---|---|---|---|
| **Tầng 2 (3D)** | `ItemData.cs` | TV1 | ScriptableObject cho **60 mã đồ Tầng 2**: ID, tên, `(W, D, H)`, `Front/Back`, loại bề mặt đa tầng (`Bed`, `DeskTop`, `UpperShelf`, `TVCubbie`, `UnderSinkCabinet`, `Wall`...), phòng hợp lệ, chất liệu ASMR. |
| **Tầng 2 (3D)** | `ItemInstance.cs` | TV1 | Tọa độ `(x, y, z)`, xoay 4 hướng, nhún nhẹ khi đặt, **nhấp nháy Viền Đỏ (*Unpacking Red Outline*)** khi sai phòng hoặc sai bề mặt. |
| **Tầng 2 (3D)** | `RoomGrid3D.cs` | TV1 | Mảng 3D đa tầng bề mặt, kiểm tra va chạm, xếp chồng hợp lý & **Topological Depth Sorting**. |
| **Tầng 2 (3D)** | `UnpackingController.cs` | TV1 | Kéo–thả 3D, xoay `Phải/R`, **click mở/đóng cánh tủ Lavabo & ngăn kéo Bếp**, chặn nhấc đồ bị đè, `Esc` hoàn tác an toàn. |
| **Luật kiểm tra** | `RoomValidator.cs` & `OCDSortValidator.cs` | TV1 | Kiểm 5 điều kiện hoàn thành phòng (hết 10 thùng, hết 12 rác, 0 món viền đỏ, xong 6 tủ OCD, không kẹt Khay) + 4 hàm chấm OCD Tầng 3 (nhóm màu áo 3/4, ghép 4 đôi tất cùng chiều, chiều cao sách/chai, đúng ngăn). |
| **Tầng 1 (Nhà)** | `PlayerController.cs` & `RoomDoor.cs` | TV2 | Lái An/Nhi (`WASD`, **animation 4 hướng** `Idle / Walk / CarryWalk`) dọc Hành lang nhà liền khối, tương tác 4 cửa (`E`), đổi trạng thái cửa & dấu ✓ xanh. |
| **Camera Focus** | `CameraZoomController.cs` | TV2 | Zoom mượt `960×540` ↔ `640×360`, làm tối mờ 3 phòng ngoài **và tự ẩn tường cắt lửng mặt trước (*Cutaway Auto-Hide*)** của phòng đang Focus. |
| **Thùng & Khay** | `CardboardBox.cs` & `CarryTrayManager.cs` | TV2 | Quản lý **10 thùng kraft** (3 trạng thái `Closed → Open → Biến mất` khi rút món cuối), dọn 12 rác/bụi, **Khay mang đi 6 ô** chuyển 10 món nhầm phòng (kể cả ghép lại chiếc bốt thất lạc!). |
| **Tầng 3 & Sync** | `CloseUpContainerUI.cs` & `MiniColorSyncVisual.cs` | TV2 | Mở bảng cận cảnh 2D `360×240` cho 6 tủ `OCD_01..06`, kéo–thả 56 món cỡ lớn, **Dynamic Mini-Color Sync** cập nhật 8 áo 3/4 & 8 gáy sách ngoài phòng + đóng ngăn kéo `Messy`. |
| **Hệ thống** | `GameManager.cs` + `SaveSystem.cs` | TV2 | Quản lý luồng game, Lưu/Tải JSON toàn bộ 88 món Tầng 2 + 6 tủ Tầng 3 + 10 thùng + Khay, chụp ảnh **Trước & Sau**. |

---

## LỘ TRÌNH THỰC HIỆN SONG SONG 4 TUẦN

- **Tuần 1 — Dựng khung Ngôi nhà #1 liền khối + 3 Tầng chạy thông:**
  - TV3 dựng hoàn chỉnh bản đồ **Ngôi nhà #1 liền 1 khối** trên `Isometric Tilemap` (`Hành lang 8×2` + `4 Phòng`), tường sau `96 px`, vách ngăn cắt lửng `20 px`, đế sàn `8 px` và toàn bộ đồ nội thất cố định đúng hướng chống che khuất.
  - TV1 hoàn thiện `RoomGrid3D` (đa tầng bề mặt) & `UnpackingController`; TV2 dựng `PlayerController` (4 hướng), `RoomDoor`, `CameraZoomController` (kèm `Cutaway Auto-Hide`), `CloseUpContainerUI` & `MiniColorSyncVisual`.
- **Tuần 2 — Hoàn thiện Luật chơi + Phòng mẫu dày đặc (Phòng Ngủ & Phòng Tắm):**
  - TV1 hoàn thiện `Topological Depth Sorting`, hệ thống **Viền Đỏ kiểm lỗi (*Red Outline*)**, 6 tình huống biên và 4 hàm `OCDSortValidator`.
  - TV2 hoàn thiện `CardboardBox` (nhiều thùng/phòng), `CarryTrayManager` và `SaveSystem`.
  - TV3 & TV4 lắp đầy đủ **Phòng Ngủ** (3 thùng kraft, 26 món, `OCD_01` áo 3/4 to `140 px`, `OCD_02` 8 tất cùng chiều, `OCD_03` ngăn bàn học) và **Phòng Tắm** (2 thùng, 16 món, tủ Lavabo mở cánh, `OCD_06`) để kiểm định độ dày đồ đạc & cảm giác *Unpacking*!
- **Tuần 3 — Lắp đủ Phòng Khách, Nhà Bếp & 10 Món Nhầm Phòng (Hoàn thiện Ngôi nhà #1):**
  - Lắp nốt **Phòng Khách** (3 thùng, 24 món, `OCD_04` kệ sách) và **Nhà Bếp** (2 thùng, 22 món, ngăn kéo bếp rút, `OCD_05` tủ bát đĩa & khay muỗng đũa).
  - Bố trí đủ trạng thái bừa ban đầu, 10 món nhầm phòng, 3 yêu cầu riêng của Minh & Lan (Laptop + Bàn phím, Bằng đại học, Console + 2 Tay cầm, Ảnh cưới) và ghép toàn bộ âm thanh ASMR theo chất liệu thật.
- **Tuần 4 — Đánh bóng URP 2D Light, Kiểm thử `TC01–TC16` & Đóng gói `.exe`:**
  - Ánh sáng URP 2D (`88%` trầm khi bừa → `100%` nắng ấm xiên cửa sổ khi xong), bụi giấy kraft, hiệu ứng nhún khi thả đồ, tiếng *ting!* khi hoàn thành tủ OCD.
  - Chạy sạch 16 bài test nghiệm thu `TC01–TC16` & xuất bản chạy thử `BeOCD.exe`.
