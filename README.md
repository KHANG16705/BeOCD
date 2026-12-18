# BeOCD (v3.1 / Art v6 — Connected House Isometric & 3-Tier *Unpacking* OCD)

**[Đọc code theo hành động](Docs/06_DocCodeTheoHanhDong.md)** · Tìm file theo phòng, theo dõi một lần kéo laptop và tra cứu cách mở tủ, xếp sách, đi lại trong [Nhà 01](Docs/05_LuongChoi_Nha01.md).

**[Kéo thả dùng chung trong FG_BeOCD](Docs/04_KeoThaDungChung.md)** · Bedroom 36 Warm Oak, Bathroom V3, Kitchen V3 và Living Room 55 · [Kết quả Play Mode bốn phòng](FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/PlayMode.txt)

**[Demo phòng khách 55 món](FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/README.md)** · Tools → BeOCD → Open Living Room 55 · [Asset, lưới và pivot](Docs/02_HuongDan_ThietKe_Asset_Isometric.md#phong-khach) · [Xếp sách Bốn Mùa](Docs/02_HuongDan_ThietKe_Asset_Isometric.md#sach-bon-mua) · [Che khuất](Docs/02_HuongDan_ThietKe_Asset_Isometric.md#khach-che-khuat)

**[Demo phòng bếp V3](FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/README.md)** · Tools → BeOCD → Open Kitchen V3 · 82 ID, giỏ G/B, ba tủ và ba ngăn kéo mở bằng chuột trái.

**Demo phòng tắm V3** · [Gom đồ bằng G và mở giỏ bằng B](FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/README.md) · [Logic giỏ dùng chung](Docs/02_HuongDan_ThietKe_Asset_Isometric.md#gio-v3) · [Tỷ lệ 65 món V3](FG_BeOCD/ArtPreviews/Bathroom_MintOak/08_RealScale/README.md) · [Demo V2 với hai thùng](FG_BeOCD/ArtPreviews/Bathroom_MintOak/05_UnityV2/README.md)

![Bản đồ Chuẩn Ngôi nhà #1 Isometric 2:1](Assets/_Game/Sprites/Rooms/House01_MasterBaseMap.png)

Trò chơi mô phỏng dọn dẹp và giải đố sắp xếp ngăn nắp 2.5D phong cách **Pure Crisp Flat-Shaded 2D *Unpacking* Pixel Art Isometric (`2:1`)** trên PC (Unity `6000.6.0f1` — 2D URP), đồ án môn học nhóm **4 thành viên**.

## Bộ Asset Chuẩn Unity Đã Đóng Gói (`Assets/_Game/` — `244 PNGs`, QA Pass 100%)
Chỉ cần chép nguyên thư mục `Assets/_Game/` vào dự án Unity 2D URP — script [BeOCDAssetAutoImporter.cs](Assets/_Game/Editor/BeOCDAssetAutoImporter.cs) sẽ tự động cấu hình **`PPU = 64`**, **`Filter Mode = Point`**, **`Compression = None`**, tắt Mip Maps và gán chuẩn **`Pivot`** cho toàn bộ 244 sprite:

| Thư mục (`Assets/_Game/`) | Số file | Nội dung chuẩn sản xuất |
|---|---|---|
| `Sprites/Rooms/` | **10 PNG** | Bản đồ Chuẩn Ngôi nhà #1 v6 (`1536×864`, chữ nhật `2:1` chuẩn `26.57°`, tường 1 nét, đủ 5 cửa) + **4 Phòng Zoom Focus 2-Tường Mở** (Ngủ, Khách, Bếp, Tắm) — mỗi ảnh đều có cả bản nền bàn cờ & bản tách nền **RGBA trong suốt** |
| `Sprites/Characters/` | **100 PNG** | **An (Nam)** & **Nhi (Nữ)** đủ **4 hướng Isometric**, khung `48×64 px`, `Pivot = (0.5, 0.0625)` tại `y = 60` (`Sheet 4×6`, `Sheet 4×12` đủ 4 hướng & 96 frame lẻ `Idle / Walk / CarryWalk`) |
| `Sprites/Items_3D/` | **69 PNG** | Toàn bộ vật phẩm đời thực Tầng 2 (`IT_01`–`IT_60` + Ô dù Hành lang `IT_00` + 3 trạng thái Thùng kraft + 5 mẫu Rác/Bụi = ~111 vật thể tương tác trong nhà), chuẩn hộp lưới `32×16 px` |
| `Sprites/CloseUp_OCD/` | **65 PNG** | **7 khung tủ/ngăn kéo `360×240 px`** + **56 món chi tiết** *(8 áo sơ mi treo góc nghiêng 3/4 cao `148 px`, 8 tất lẻ 100% cùng chiều xuống-trái `64 px`, 10 đồ bàn học, 8 sách 4 cỡ `66/86/106/126 px`, 16 bát đĩa & muỗng đũa bếp, 6 món tủ gương phòng tắm)* + **2 sprite trắng *Dynamic Mini-Color Sync*** |
| `Data/` | **4 JSON** | [AssetManifest_BeOCD.json](Assets/_Game/Data/AssetManifest_BeOCD.json) (Manifest tổng hợp) cùng 3 file đặc tả `Characters`, `Items_3D` và `CloseUp_OCD` |
| `Editor/` | **1 C#** | [BeOCDAssetAutoImporter.cs](Assets/_Game/Editor/BeOCDAssetAutoImporter.cs) tự động thiết lập chuẩn Pixel Art khi kéo vào Unity |

## Tài liệu thiết kế dự án (`Docs/`)
- [01_GDD_BeOCD_Isometric.md](Docs/01_GDD_BeOCD_Isometric.md) — **GDD chuẩn sản xuất 12 phần (`v3.1`)**: Nhà liền khối 4 phòng quanh Hành lang trung tâm, ~156 vật thể tương tác, 10 món nhầm phòng, 6 tủ OCD và 16 Test Cases (`TC01–TC16`).
- [02_HuongDan_ThietKe_Asset_Isometric.md](Docs/02_HuongDan_ThietKe_Asset_Isometric.md) — Quy chuẩn kỹ thuật mỹ thuật *Sel-Out*, lưới `64×32` / `32×16`, bảng màu Ngôi nhà #1 và cấu trúc thư mục asset Unity.
- [03_LoTrinh_TrienKhai_Unity_TuDau.md](Docs/03_LoTrinh_TrienKhai_Unity_TuDau.md) — Lộ trình triển khai 4 tuần & kiến trúc Script C# cho nhóm 4 thành viên.

## Quy ước nhánh Git cho nhóm 4 người
- `main`: Bản ổn định, luôn chạy được.
- `dev`: Nhánh ghép chung của cả nhóm.
- `feat/tv1-core`: Lưới 3D Tầng 2, Depth Sorting, RoomValidator & 4 luật `OCDSortValidator`.
- `feat/tv2-systems`: Nhân vật `WASD` 4 hướng, Cửa + Camera 2 nấc (`960×540` ↔ `640×360`), Thùng kraft, Khay mang đi, Cận cảnh Tầng 3, Đồng bộ màu mini & Save JSON.
- `feat/tv3-art-iso`: Map Ngôi nhà #1, 4 phòng Focus & 69 sprite vật phẩm Tầng 2 (`Items_3D/`).
- `feat/tv4-art-ui`: 2 nhân vật An/Nhi 4 hướng, 65 sprite Tầng 3 (`CloseUp_OCD/`), UI tối giản, âm thanh ASMR & QA (`TC01–TC16`).
