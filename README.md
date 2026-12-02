# BeOCD (v2.1 — 3-Tier Isometric & OCD Organizing)

![Toàn cảnh Ngôi nhà #1 Isometric](Docs/Images/Concept_01_House01_Overview.jpg)

Trò chơi mô phỏng dọn dẹp và giải đố sắp xếp ngăn nắp 2.5D phong cách **Pixel Art Isometric (`2:1`)** trên PC (Unity `6000.6.0f1` — 2D URP), đồ án môn học nhóm **4 thành viên**.

## Điểm nhấn thiết kế
- **Chủ đề:** Dịch vụ dọn & sắp xếp nhà thuê **BeOCD** (mỗi màn là một ngôi nhà với khách hàng, màu sắc và yêu cầu riêng; bản MVP là nhà vợ chồng trẻ Minh & Lan).
- **Hệ thống 3 Tầng Zoom liền mạch:**
  1. **Tầng 1 — Toàn cảnh Ngôi nhà Isometric (`960×540`):** Lái nhân vật Nam/Nữ mặc tạp dề (`WASD + E`) đi mở cửa 4 phòng & ôm Khay mang đồ nhầm phòng đi trả.
  2. **Tầng 2 — Phóng to Căn phòng Isometric (`640×360`):** Khui thùng giấy, dọn rác, xếp 28 món đồ ngoài phòng bằng **Khối hộp va chạm 3D (*3D Bounding Box*)** trên lưới con `2×2` (`64×32 px` / `32×16 px` / bước cao `8 px`).
  3. **Tầng 3 — Cận cảnh 6 Hộc tủ & Ngăn kéo OCD (2D sắc nét):** Mở Tủ quần áo (xếp áo theo cụm màu), Ngăn kéo tất (ghép 4 đôi tất), Ngăn kéo bàn học (10 văn phòng phẩm), Kệ sách (xếp màu/chiều cao), Tủ bát đĩa & Muỗng đũa bếp, Tủ gương phòng tắm (xếp chiều cao).
- **Đồng bộ trực tiếp (*Dynamic Mini-Color Sync*):** Thoát khỏi cận cảnh Tủ quần áo hoặc Kệ sách, hình ảnh cái tủ ngoài phòng Isometric tự động **tô đúng dải màu theo thứ tự người chơi vừa xếp**!

## Tài liệu dự án (`Docs/`)
- [01_GDD_BeOCD_Isometric.md](Docs/01_GDD_BeOCD_Isometric.md) — **GDD chuẩn sản xuất 12 phần (`v2.1`)** kèm 3 ảnh Concept, 6 tủ OCD, 28 đồ 3D + 48 đồ chi tiết và 16 Test Cases (`TC01–TC16`).
- [02_HuongDan_ThietKe_Asset_Isometric.md](Docs/02_HuongDan_ThietKe_Asset_Isometric.md) — Quy chuẩn kỹ thuật, bảng mã màu Hex, Prompt AI & quy trình chỉnh bằng Photopea + Aseprite/Pixelorama.
- [03_LoTrinh_TrienKhai_Unity_TuDau.md](Docs/03_LoTrinh_TrienKhai_Unity_TuDau.md) — Lộ trình 4 tuần & kiến trúc 14 Script C# cho nhóm 4 người.

## Quy ước nhánh Git cho nhóm 4 người
- `main`: Bản ổn định, luôn chạy được.
- `dev`: Nhánh ghép chung của cả nhóm.
- `feat/tv1-core`: Lưới 3D Tầng 2, Depth Sorting, RoomValidator & 4 luật `OCDSortValidator`.
- `feat/tv2-systems`: Nhân vật `WASD`, Cửa + Camera 2 nấc, Thùng giấy, Khay mang đi, Cận cảnh Tầng 3, Đồng bộ màu mini & Save JSON.
- `feat/tv3-art-iso`: Gạch sàn/tường 4 phòng, đồ cố định 1 hướng, 28 đồ Tầng 2 & Tilemap.
- `feat/tv4-art-ui`: 2 nhân vật Nam/Nữ mặc tạp dề, 48 đồ 2D Tầng 3, UI, âm thanh ASMR & QA (`TC01–TC16`).
