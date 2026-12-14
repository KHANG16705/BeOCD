# Bộ asset Modular v6

Mở project Unity tại `FG_BeOCD/`. Bộ phòng ngủ mẫu nằm trong `Assets/_Game/` của project. Các file cùng tên ở thư mục `Assets/` ngoài project là nguồn art cũ để đối chiếu.

## Thêm sprite

1. Đặt PNG dưới `Assets/_Game/Sprites/`. Mỗi PNG chứa một sprite. Bộ nhân vật dùng các frame lẻ `48×64`.
2. Thêm một mục vào `sprites` trong `Data/ModularV6.json`. Ví dụ, với PNG `48×27` và mốc ở giữa, cao 4 px tính từ đáy:

   ```json
   {"id":"IT_04","relativePath":"Items_3D/01_Bedroom/IT_04_Keyboard_Mouse.png","sizePx":[48,27],"pivotPx":[24,4],"boxSubGrid":[2,1,1]}
   ```

   Giữ ID duy nhất và đúng hoa thường của đường dẫn. `pivotPx` tính từ góc trái dưới của canvas PNG. `boxSubGrid` tùy chọn cho đồ kéo thả và ghi theo thứ tự rộng, sâu, cao. Các trạng thái của cùng vật phải đặt mốc vào cùng điểm vật lý trên hình. Cửa và ngăn tủ dùng mốc chung; thùng mở và đóng có canvas rộng khác nhau nhưng cùng tọa độ mốc.
3. Đợi Unity import rồi chạy **Tools → BeOCD → Validate Modular v6 Assets**. Menu kiểm tra ảnh đã khai báo, kích thước, chế độ nhập, PPU và pivot thực tế. Khi sửa manifest, Unity nhập lại các PNG phụ thuộc. Đưa cả PNG và `.meta` vào Git.

Importer áp dụng 64 PPU, Point, Full Rect, không mipmap và không nén. Kích thước tối đa 2048 px mỗi cạnh. Asset thêm vào `Sprites/` cần khai báo trước khi dùng.

## Tọa độ phòng mẫu

- `roomRect`, `hallRect`, `clearRect`, `footprint` và `surfaces.rect` đều là `[x, z, width, depth]` theo ô con. Cận trên không bao gồm trong vùng. Phòng ngủ là `12×12` ô con. Cửa ở cạnh `minZ` và dành `2×2` ô con.
- Theo quy ước GDD, từ ô con sang tọa độ Unity, dùng `worldX = (x - z) * 0.25` và `worldY = (x + z + height) * 0.125`. Mỗi ô lớn gồm `2×2` ô con. `height` của mặt đỡ tính theo bậc 8 px.
- Dữ liệu mẫu dùng góc `(x,z)` nhỏ nhất của footprint làm mốc mặt đất của nội thất. Ghép biến thể bằng cùng mốc. Footprint và độ cao mặt đỡ của phòng mẫu là số liệu khởi đầu để ráp và playtest.
- `slotsPx` của cận cảnh ghi `[left, top, width, height]` theo pixel tính từ góc trái trên của nền tủ `360×240`. Các cặp tất được tham chiếu bằng ID.

Gameplay có thể nạp `ModularV6.json` qua một tham chiếu `TextAsset` trong Inspector, truyền `TextAsset.text` vào `BeOCDAssetManifest.Parse` và tra metadata bằng `TryGetSprite`. Gán các tham chiếu `Sprite` trong prefab hoặc dữ liệu Unity của gameplay. Scene mẫu mặc định vẫn là `SampleScene`.
