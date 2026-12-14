# Phòng tắm Mint & Warm Oak · Bản duyệt 01

Bản này dùng để duyệt màu, tỷ lệ, bố cục và độ đa dạng của đồ vật trước khi tách sprite cho Unity. Hướng bố cục tham khảo phòng tắm trong [Isometric Interiors của Pixel Salvaje](https://pixel-salvaje.itch.io/isometric-interiors). Màu gỗ, hướng nhìn và nét viền lấy theo [phòng ngủ Warm Oak](../../WarmOak36/VolumePlacement/02_Open.png).

![Bản ráp 1×](Bathroom_MintOak_1x.png)

## Các ảnh cần so

| Ảnh | Cách xem |
| --- | --- |
| [1× · 1280×720](Bathroom_MintOak_1x.png) | Mở ở 100% để xem kích thước pixel gốc. |
| [1920×1080 · Cùng khung](Bathroom_MintOak_1920x1080.png) | Phóng 1,5× bằng nearest-neighbor. Một số hàng và cột pixel sẽ dày hơn hàng bên cạnh. |
| [1920×1080 · Cận cảnh 2×](Bathroom_MintOak_Detail_2x.png) | Mỗi pixel gốc thành khối 2×2, giảm khoảng nền quanh phòng. Dùng bản này để soi nét. |
| [Lưới 2×](Bathroom_MintOak_Grid_2x.png) | Các nét vàng đánh dấu 20 ô sàn chính, kể cả phần sau vật thể. |

## Bố cục và màu

- Tường trái đặt cửa gỗ, thanh treo khăn, máy giặt, giỏ mây và hai kệ lệch tầng. Khăn và chai lọ tạo các cụm màu nhỏ.
- Tường phải đặt lavabo, tủ gương, ô thông gió và bồn cầu. Phần giữa sàn chừa chỗ đứng trước lavabo và máy giặt.
- Bồn tắm ở tiền cảnh có khay gỗ, xà phòng và vịt vàng. Ghế đẩu đặt bên phải bồn. Cây xanh cân bằng mảng gỗ cạnh cửa.
- Hai mặt tường dùng xanh bạc hà `#ADD3CC` và `#98C2BB`. Gạch ốp màu kem `#F1EDDD` và `#DEDFD2`. Dùng gỗ ấm ở nẹp, cánh tủ, nắp bồn cầu và khay.

## Hệ tọa độ ở 1×

Sàn 4×5 ô hình thoi 128×64 px, góc sau (672, 318). Mỗi bước dọc hai trục sàn dịch (+64, +32) hoặc (−64, +32) px. Tường cao 216 px. Mạch gạch chia nhỏ sàn để trang trí. Dùng ô lớn trên ảnh lưới khi đối chiếu kích thước căn phòng.

[ReviewLayout.json](Source/ReviewLayout.json) ghi bốn góc sàn, vùng cắt và điểm neo ảnh của 15 cụm. Các khung hình chiếu có thể che nhau. Khi đưa vào game cần khai báo riêng đáy tiếp xúc, chiều cao, bề mặt đỡ và khoảng mở cửa. Bóng và khung bao sprite không tham gia kiểm tra va chạm.

## Phạm vi và nguồn

Hiện có các vật dụng đại diện. Vịt, khay, đồ trên lavabo và một số phụ kiện vẫn được vẽ chung với nội thất. Chưa tách bộ 30 món kéo thả và 10 món cận cảnh, chưa tạo trạng thái đóng mở hoặc scene Unity.

- [Ảnh nguồn nội thất](Source/Fixtures.png) và [ảnh nguồn phụ kiện](Source/Accessories.png)
- [Hai prompt ImageGen tích hợp và ảnh tham chiếu](Source/Prompts.md)
- [Mã ráp ảnh](Source/Render.cjs) chạy bằng Node.js với `pngjs` phiên bản 7. Từ thư mục này, chạy `node .\Source\Render.cjs` để xuất lại bốn ảnh và tệp bố cục. Lệnh ghi đè các bản xuất cùng tên.

