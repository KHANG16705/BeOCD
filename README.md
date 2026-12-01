# BeOCD

Trò chơi mô phỏng dọn dẹp và giải đố sắp xếp không gian 2.5D phong cách **Pixel Art Isometric (`2:1`)** trên PC (Unity 2D URP) — đồ án môn học nhóm 4 thành viên.

## Điểm nhấn thiết kế
- **Chủ đề:** Dịch vụ dọn & sắp xếp nhà thuê **BeOCD** (mỗi màn là một ngôi nhà với khách hàng, màu sắc và yêu cầu khác nhau).
- **Lối chơi kết hợp:** Điều khiển nhân vật Nam/Nữ mặc tạp dề (`WASD + E`) đi mở cửa từng phòng → Camera phóng to mượt (`960×540` ↔ `640×360`) vào chế độ sắp xếp bằng chuột kiểu *Unpacking* → thoát ra ngoài đồng nhất 100% tọa độ đồ vật.
- **Kỹ thuật lõi:** Đồ 2D gắn **Khối hộp va chạm 3D (*3D Bounding Box*)** trên lưới con `2×2` (ô gạch sàn `64×32 px`, ô con `32×16 px`, bước chiều cao `8 px`), hỗ trợ xếp chồng, treo tường, Khay mang đồ liên phòng và sắp xếp đè hình (*Depth Sorting*).
- **Phạm vi bản đầu (MVP):** Ngôi nhà #1 (Vợ chồng Minh & Lan) gồm Hành lang + 4 Phòng (Phòng Ngủ, Phòng Khách, Nhà Bếp, Phòng Tắm), 32 món đồ tương tác, 4 thùng giấy và 8 rác.

## Tài liệu dự án (`Docs/`)
- [01_GDD_BeOCD_Isometric.md](Docs/01_GDD_BeOCD_Isometric.md) — Tài liệu Thiết kế Game (GDD chuẩn 12 phần).
- [02_HuongDan_ThietKe_Asset_Isometric.md](Docs/02_HuongDan_ThietKe_Asset_Isometric.md) — Quy chuẩn & quy trình tạo Asset Pixel Art Isometric `2:1`.
- [03_LoTrinh_TrienKhai_Unity_TuDau.md](Docs/03_LoTrinh_TrienKhai_Unity_TuDau.md) — Quy trình triển khai Unity chi tiết từ số 0 cho nhóm 4 người.

## Quy ước nhánh Git cho nhóm 4 người
- `main`: Bản ổn định, luôn chạy được.
- `dev`: Nhánh ghép việc chung của cả nhóm.
- `feat/tv1-grid3d`: Lưới 3D, khối hộp va chạm, xoay/xếp chồng, Depth Sorting, kiểm tra phòng.
- `feat/tv2-player-cam`: Nhân vật `WASD`, cánh cửa, Camera Zoom 2 nấc, Thùng giấy, Khay mang đi, Save/Load.
- `feat/tv3-art-map`: Gạch sàn/tường, đồ cố định, 32 món đồ, Tilemap.
- `feat/tv4-ui-audio`: 2 nhân vật Nam/Nữ, giao diện UI, âm thanh ASMR, kiểm thử QA (`TC01–TC12`).
