# Phòng khách 55 món

**Tài liệu lưu bản duyệt 03.** Khi sửa demo, xem [bộ Unity 55 món](../06_Unity55/README.md) và [quy cách asset hiện tại](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md#phong-khach). Bản 05 dùng `LivingRoom55Shelf.cjs`. Bố cục và tên món trong [Inventory.json của demo](../../../Assets/_Game/Demos/LivingRoom55/Inventory.json) đã được hiệu chỉnh sau kiểm thử.

Bản duyệt 03_LivingRoom55 dùng lại hình chiếu và khung phòng đã duyệt trong Raster.cjs. Chạy `node LivingRoom55.cjs` với pngjs 7 để xuất lại. Không cần Unity. Các ảnh mang tên 01 và 02 là hai cảnh 1280×720 ở 1× cùng bản 1920×1080 phóng 1,5× nearest-neighbor. Hai trục ở 1× là (64, 32) và (−64, 32), gốc sau sàn (704, 268). 03 ghép bốn ảnh mở riêng từng ngăn, phóng 2× để xem hình. 04 cho xem đủ 55 món ở cùng mức phóng 2×. Hai ảnh bổ sung chỉ phục vụ duyệt, không phải màn hình trong game.

Inventory.json chứa ID, tư thế, kích thước, điểm neo và tọa độ của hai bố cục. Điểm neo PNG tính từ trên trái theo pixel. Tư thế khác nhau có thể có khung bao khác nhau. Đồ cất trong ngăn có stored=true và số drawer, không vẽ đè lên mặt ngăn đóng. Đồ trong phòng giữ cùng kích thước giữa hai trạng thái khi không đổi tư thế.

- 16 cuốn có gáy nhũ. BK_01–04 xanh lá, BK_05–08 đỏ cam, BK_09–12 nâu đất, BK_13–16 xanh lam. Từ trên xuống lần lượt là Hạ, Xuân, Thu nằm ngang, Đông. Chọn thứ tự này để khớp mẫu.
- 6 món trên giá gồm cây rủ, hai mô hình, ảnh phong cảnh, ống bút và giỏ mây.
- 6 món bàn trà gồm khay, ấm, hai chén, bánh và hoa.
- 4 món sofa gồm ba gối, một chăn. 3 món treo tường gồm hai tranh, một đồng hồ.
- 3 món cạnh cửa gồm ống mây và hai ô. 3 món trang trí gồm ảnh cưới, đèn, cây. 2 món điện tử gồm máy console và loa.
- 12 món phụ kiện. Trái trên gồm hai tay cầm và remote. Trái dưới gồm tai nghe, dây và củ sạc. Phải trên gồm ba hộp đĩa. Phải dưới gồm hộp domino, bài, xúc xắc.

## Nguồn vẽ

Dùng ảnh mẫu của người dùng để đối chiếu bố cục. Dùng lại nét và một số chi tiết trong Study.png và Seasons.png của phòng, xem Prompts.md và FourSeasons.md. Atlas55.png là nguồn vẽ bổ sung tạo bằng imagegen tích hợp, với prompt bên dưới. Bộ vẽ pixel trong dự án tách và ráp sprite theo lưới. Chưa tích hợp gameplay, chưa thử va chạm.

Create one production sprite atlas of exactly NINE separate illustrated inventory items for an original cozy isometric pixel art home game, arranged on a perfectly regular 3-column by 3-row SQUARE contact sheet on solid flat hot-magenta #ff00ff. No labels, no lines, no UI, NO ground shadows. The nine objects must be fully separate, with empty space around each. Each object is centered on its exact square cell and occupies ~76% cell width. Soft golden light from top left. Authentic crisp hand clustered pixel art, exact 2:1 isometric perspective viewed from above at 30 degrees with parallel axes, 1 pixel dark plum selective outlines at 64px per object native resolution and detailed warm flat cel shaded highlights, no smooth gradients. No text. TOP row from left: (1) a little carved amber wooden picture frame standing on a table with a cream mat around a picture of green hills under blue sky, picture facing viewer's right, (2) a little rectangular woven golden wicker storage basket with dark cutout handhold, open top empty, front facing viewer's right, (3) adorable detailed terracotta and ivory stegosaurus dinosaur toy figurine with little triangular plates, side-on, facing left. MIDDLE row from left: (4) navy blue over-ear headphones folded resting flat with brass accents, (5) ivory saucer with six little golden chocolate chip cookies, (6) a coiled black phone charging cable tied with a tiny brown leather strap, visible silver USB plug. BOTTOM row from left: (7) cobalt blue double stick game controller with colorful tiny buttons, (8) tomato red double stick game controller of the same design, (9) open small dark green domino box with ivory domino tiles with black pips fitted inside. No stray props. Use solid hot pink backdrop.
