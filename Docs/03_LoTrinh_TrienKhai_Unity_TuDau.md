# LỘ TRÌNH & HƯỚNG DẪN TRIỂN KHAI UNITY TỪ ĐẦU (CHI TIẾT, DỄ LÀM NHẤT)

> **Nguyên tắc sống còn:** Làm từng bước nhỏ, bước nào chạy ngon bước đó. **Code chạy thông toàn bộ game bằng Khối hộp tạm (*Greybox*) trước → rồi mới thay ảnh đẹp vào sau.**

---

## Giai đoạn 0: Khởi tạo dự án Unity chuẩn cho Pixel Art Isometric (30 phút)

### Bước 0.1: Tạo dự án đúng mẫu
1. Mở **Unity Hub** → chọn **New Project** → chọn mẫu **2D (URP)** *(Universal Render Pipeline — bộ dựng hình 2D hiện đại, hỗ trợ ánh sáng ấm cúng rất đẹp)*.
2. Đặt tên dự án (ví dụ `BeOCD_Unity`) vào thư mục `UnityProject/`.

### Bước 0.2: 5 cài đặt bắt buộc ngay khi vừa mở Unity
1. **Cài đặt Git sạch (nếu làm nhóm):** `Edit → Project Settings → Version Control` chọn `Visible Meta Files`; mục `Asset Serialization` chọn `Force Text`.
2. **Tạo cấu trúc thư mục** trong `Assets/_Game/`:
   - `Scenes/` *(các màn chơi)*
   - `Scripts/` *(code C#)*
   - `Prefabs/` *(khuôn đúc vật thể)*
   - `Data/` *(dữ liệu cấu hình đồ vật & phòng)*
   - `Sprites/` *(hình ảnh 2D)*
   - `Audio/` *(âm thanh)*
3. **Cài đặt chuẩn khi nhập MỌI file ảnh `.png` (Texture Import Settings):**
   - `Texture Type`: **Sprite (2D and UI)**
   - `Pixels Per Unit (PPU)` *(số pixel bằng 1 đơn vị trong Unity)*: **`64`** *(vì 1 ô gạch sàn rộng `64 px` → 1 ô gạch = đúng `1.0` đơn vị Unity, tính toán cực tròn số!)*
   - `Filter Mode` *(chế độ làm mượt ảnh)*: **`Point (no filter)`** *(giữ hạt Pixel Art sắc nét, không bị mờ nhòe)*
   - `Compression` *(nén ảnh)*: **`None`** *(không bị vỡ màu Pixel Art)*
   - Bỏ tích `Generate Mip Maps`.
4. **Thêm Pixel Perfect Camera** *(bộ khóa ống kính giúp hạt pixel không bao giờ bị méo hay rung khi di chuyển)*:
   - Gắn Component `Pixel Perfect Camera` lên `Main Camera`.
   - Điền `Assets Pixels Per Unit = 64`, `Reference Resolution = 640 × 360` *(chia đúng 2 lần của màn Full HD `1920×1080` hoặc `1280×720` — hình Pixel Art hiển thị siêu sắc nét!)*.

---

## Giai đoạn 1: Dựng Bộ Khối Hộp Tạm (*Greybox*) & Bản đồ nhà Isometric (Ngày 1–2)

### Bước 1.1: Vẽ 6 ảnh tạm trong 15 phút (dùng Piskel web hoặc Paint)
Chưa cần đẹp! Chỉ cần đúng kích thước để test:
1. `GB_Tile_Floor.png` (`64 × 32 px`): Hình thoi màu xám nhạt.
2. `GB_Tile_Wall.png` (`64 × 96 px`): Khối chữ nhật nghiêng màu nâu làm tường.
3. `GB_Box_Table.png`: Khối hộp màu xanh lá cỡ `4×2×4` ô con (đại diện Cái bàn).
4. `GB_Box_Small.png`: Khối hộp màu vàng cỡ `1×1×2` ô con (đại diện Cái cốc).
5. `GB_Box_WallItem.png`: Tấm phẳng màu đỏ cỡ `2×1×3` ô con (đại diện Bức tranh).
6. `GB_Player.png` (`32 × 56 px`): Hình trụ/người que màu xanh dương.

### Bước 1.2: Dựng khung Ngôi nhà bằng Unity Isometric Tilemap
1. Trong cửa sổ Hierarchy *(danh sách vật thể)*: chuột phải → `2D Object → Tilemap → Isometric` *(chọn loại Isometric thường, tỷ lệ mặc định của Unity là `Cell Size: X = 1, Y = 0.5` — khớp hoàn hảo tỷ lệ `2:1`!)*.
2. Bên dưới `Grid`, tạo **3 lớp Tilemap** *(3 tờ giấy bóng kính xếp chồng)*:
   - `TM_Floor` *(Sorting Order = 0)*: Tô gạch sàn cho Hành lang + 3 Phòng (Phòng Ngủ, Phòng Khách, Nhà Bếp).
   - `TM_Walls_Back` *(Sorting Order = 10)*: Tô 2 bức tường phía sau của các phòng.
   - `TM_Walls_Collider` *(gắn thêm `TilemapCollider2D` + `CompositeCollider2D`)*: Lớp tàng hình chặn nhân vật không đi xuyên tường.

---

## Giai đoạn 2: Code Nhân vật đi `WASD` + Mở cửa + Zoom Camera vào Phòng (Ngày 3–5)

### Bước 2.1: Di chuyển nhân vật theo góc Isometric
- **Điểm hay bị nhầm của người mới:** Nếu bấm `W` mà cho nhân vật đi thẳng lên trục `Y`, nhân vật sẽ đi chéo cắt qua bức tường thay vì đi song song hành lang!
- **Cách làm đúng:** Gắn script `PlayerController.cs` vào nhân vật, dùng `Rigidbody2D` *(bộ vật lý di chuyển mượt, tự trượt khi chạm tường)* với `Gravity Scale = 0` *(tắt trọng lực vì game nhìn từ trên xuống)*.
  - Đọc phím ngang/dọc (`inputX`, `inputY`) rồi xoay/quy đổi sang vector di chuyển Isometric:
    - Đi ngang theo tường Phải: `(1, 0.5)`
    - Đi ngang theo tường Trái: `(-1, 0.5)`
  - Kết quả: bấm `W/A/S/D` nhân vật chạy dọc theo hành lang và cửa phòng cực kỳ thuận tay!

### Bước 2.2: Cánh cửa & Chuyển đổi giữa "Map to" và "Zoom vào Phòng"
1. Tạo 1 **Prefab** *(khuôn đúc)* tên `RoomDoor` gồm:
   - Hình ảnh cánh cửa (`SpriteRenderer`).
   - 1 vùng cảm biến vô hình (`BoxCollider2D` tích chọn **`Is Trigger`** — *vùng cảm biến cho nhân vật đi xuyên qua nhưng báo tín hiệu cho code biết*).
   - Script `RoomDoor.cs` lưu tham chiếu tới căn phòng tương ứng (`RoomController`).
2. Khi nhân vật bước vào vùng cảm biến → hiện chữ `[E] Vào Phòng Ngủ` phía trên cửa.
3. Khi bấm phím `E`:
   - Gọi `GameManager.EnterRoom(targetRoom)`:
     - Tắt điều khiển `WASD` của nhân vật (nhân vật đứng yên gọn tại cửa).
     - **Zoom Camera mượt** *(dùng hàm `Mathf.Lerp` nội suy từ từ trong 0.4 giây)* di chuyển tâm Camera vào giữa phòng đó và giảm `Orthographic Size` *(độ rộng góc nhìn)* để phóng to căn phòng lên vừa màn hình.
     - Phủ 1 lớp màn đen mờ (`Alpha = 0.6`) lên các phòng bên ngoài để mắt người chơi tập trung 100% vào phòng đang dọn.
     - Bật `UnpackingController.cs` *(bắt đầu điều khiển bằng chuột)*.
4. Khi bấm `Esc` (thoát phòng): Làm ngược lại — Camera kéo xa mượt trở về toàn cảnh ngôi nhà, bật lại `WASD`! **Toàn bộ đồ trong phòng nằm nguyên tại chỗ trong cùng 1 Scene nên đồng nhất 100%.**

---

## Giai đoạn 3: Code Hệ thống Lưới 3D & Khối hộp va chạm 3D (Trái tim của game — Ngày 6–12)

> **Mẹo vàng giúp code siêu dễ:** **KHÔNG dùng vật lý 3D (`Rigidbody 3D`)** để xếp đồ (rất dễ bị văng đồ, xuyên sàn). Hãy dùng **Mảng Lưới 3D thuần toán học (`ItemInstance[,,]`)** — gọn, chính xác tuyệt đối 100% như *Unpacking* gốc!

### Bước 3.1: Tạo khuôn Dữ liệu món đồ bằng `ScriptableObject`
**ScriptableObject** *(tệp dữ liệu cấu hình nằm ngay trong thư mục Unity, bạn có thể bấm chuột phải tạo mới và điền số trực tiếp mà không cần sửa code)*.

Tạo 1 file script `ItemData.cs` chứa các thông tin của 1 món đồ:
- `string itemId` *(mã định danh, ví dụ `"item_mug"`)*
- `string displayName` *(tên hiển thị, ví dụ `"Cốc sứ"`)*
- `string storyNote` *(1 câu ghi chú kỷ niệm nhỏ của khách hàng)*
- `Vector3Int size` *(kích thước khối hộp 3D `(W, D, H)` tính bằng số ô con, ví dụ `(1, 1, 2)`)*
- `Sprite spriteFront` và `Sprite spriteBack` *(chỉ cần 2 ảnh — xoay 4 hướng bằng code `Flip X`!)*
- `PlacementType placementType` *(chọn trong danh sách: `Floor` đặt sàn / `Small` đặt bàn-kệ / `Wall` treo tường / `Rug` lót sàn)*
- `bool canStackOnTop` *(có cho đặt đồ khác lên đỉnh không? Ví dụ Cái bàn = `true`, Cái cốc = `false`)*
- `RoomType[] validRooms` *(danh sách phòng hợp lệ, ví dụ Bếp hoặc Phòng Khách)*
- `AudioClip placeSound` *(âm thanh khi đặt món này xuống)*

👉 **Lợi ích cực lớn:** Sau này muốn thêm 50 món đồ mới, bạn chỉ cần chuột phải → `Create → ItemData` → kéo 2 ảnh vào → gõ `(W, D, H)` là xong, **0 dòng code mới!**

### Bước 3.2: Xây dựng Lưới 3D của từng căn phòng (`RoomGrid3D.cs`)
Mỗi căn phòng có 1 mảng 3 chiều đại diện cho không gian bên trong phòng:
- Ví dụ Phòng Ngủ `6 × 6` ô gạch lớn → lưới con `2×2` sẽ là **`12 × 12` ô ngang/sâu** và **`12` tầng cao** → `ItemInstance[12, 12, 12]`.
- Mỗi ô `(x, y, z)` lưu xem **món đồ nào đang chiếm chỗ ở ô đó** (hoặc `null` nếu trống).

**Các hàm cốt lõi cần viết trong `RoomGrid3D.cs` (rất ngắn gọn, chỉ 4 hàm chính!):**
1. **`GridToWorld(int x, int y, int z)`** *(đổi tọa độ ô hộp 3D ra vị trí hiển thị 2D trên màn hình)*:
   - `worldX = (x - z) * 0.25f` *(vì 1 ô con rộng 32px = 0.5 đơn vị, nửa chiều rộng là 0.25)*
   - `worldY = (x + z) * 0.125f + y * 0.125f` *(nửa chiều dọc 16px = 0.125; mỗi tầng cao 8px = 0.125)*
2. **`GetSurfaceHeightAt(int x, int z, int w, int d)`** *(tìm độ cao bề mặt đỡ bên dưới con trỏ chuột)*:
   - Quét từ tầng cao nhất xuống tầng `0` tại vùng `(x..x+w, z..z+d)`.
   - Nếu gặp đỉnh của 1 món đồ có `canStackOnTop == true` (ví dụ mặt bàn ở tầng `y = 4`) → trả về `4`! Nếu trống trơn → trả về `0` (mặt sàn).
   - 👉 Nhờ hàm này, khi bạn rê cái cốc đi qua cái bàn, **cái cốc tự động nhảy lên đặt khớp trên mặt bàn!**
3. **`CanPlace(ItemData item, int x, int y, int z, int rotation)`** *(kiểm tra va chạm khối hộp 3D)*:
   - Xoay 90° (`rotation = 1` hoặc `3`) thì hoán đổi `W` và `D`.
   - Duyệt toàn bộ các ô trong hộp `(x..x+w-1, y..y+h-1, z..z+d-1)`:
     - Có ô nào vượt ra ngoài kích thước phòng không? → Sai!
     - Có ô nào đã bị món đồ khác chiếm (`grid[ix, iy, iz] != null`) không? → Sai!
     - Đáy hộp có nằm vững trên sàn (`y == 0`) hoặc nằm trọn trên mặt đồ có `canStackOnTop == true` không? → Nếu lơ lửng giữa trời → Sai!
4. **`PlaceItem(...)` và `RemoveItem(...)`**:
   - Ghi nhận (hoặc xóa) món đồ vào tất cả các ô `(ix, iy, iz)` của mảng 3 chiều.

### Bước 3.3: Xử lý "Cái nào vẽ đè lên cái nào" (*Depth Sorting* — Cực kỳ quan trọng!)
Vì đồ vật có hình hộp 3D dài/ngắn và xếp chồng lên nhau, bạn viết thêm 1 hàm nhỏ `SortAllItemsInRoom()` chạy **mỗi khi đặt hoặc nhấc 1 món đồ**:
- So sánh từng cặp 2 món đồ **A** và **B**:
  - **A phải vẽ SAU (đè lên) B** nếu thỏa 1 trong 3 điều kiện:
    1. Đáy của A cao hơn hoặc bằng đỉnh của B (`A.minY >= B.maxY`) — *ví dụ cái cốc nằm trên mặt bàn*.
    2. A nằm hẳn về phía gần màn hình hơn B theo trục X (`A.minX >= B.maxX`) — *ví dụ bàn phía trước giường*.
    3. A nằm hẳn về phía gần màn hình hơn B theo trục Z (`A.minZ >= B.maxZ`).
- Dùng thuật toán sắp xếp theo thứ tự phụ thuộc (**Topological Sort** — *sắp xếp sao cho vật đứng sau luôn vẽ trước, vật đứng trước luôn vẽ sau*, khoảng 35 dòng C#) rồi gán `SpriteRenderer.sortingOrder = 100 + index` cho từng món đồ.
- **Kết quả:** Cốc trên bàn, gối trên giường, sách xếp chồng 4 cuốn, bàn đứng cạnh sofa đều **hiển thị đúng trước/sau 100%, không bao giờ bị lỗi xuyên hình!**

### Bước 3.4: Thùng giấy, Khay chuyển đồ & Kiểm tra hoàn thành phòng
- **Thùng giấy (`CardboardBox.cs`):** Chứa 1 danh sách `List<ItemData>`. Mỗi lần click chuột trái → lấy 1 món ra cho người chơi cầm trên chuột; khi danh sách rỗng → phát hiệu ứng hộp gấp lại biến mất!
- **Khay chuyển đồ (`CarryTrayUI.cs`):** Là 1 danh sách tối đa 4–6 ô ở góc màn hình. Kéo đồ thả vào đây → món đồ tạm ẩn khỏi phòng và lưu vào Khay; khi đi sang phòng khác mở cửa vào → click lấy từ Khay ra đặt vào phòng mới!
- **Kiểm tra phòng (`RoomValidator.cs`):** Khi không còn thùng giấy nào trong phòng, duyệt tất cả đồ vật:
  - Kiểm tra đúng `validRooms` + không chắn vùng cửa + đạt yêu cầu khách hàng.
  - Món nào sai → đổi màu viền/nhấp nháy đỏ nhẹ.
  - Đúng 100% → phát tiếng `Ready.wav`, tóe hiệu ứng hạt lấp lánh, đánh dấu `isCompleted = true`!

---

## Giai đoạn 4: Thay Asset thật & Đánh bóng cảm giác chơi (*Polish / Juice*) (Ngày 13–21)

1. **Làm 1 Phòng mẫu (Phòng Ngủ) trước:** Thay ảnh `GB_Box_*` bằng ảnh Pixel Art thật trong từng file `ItemData` → bấm Play test ngay xem tỷ lệ, màu sắc, bóng đổ, góc nghiêng có ăn khớp không.
2. **Làm nốt Phòng Khách & Nhà Bếp** cho đủ Ngôi nhà #1.
3. **Thêm "gia vị" để game chơi cực cuốn (*Game Feel / Juice*):**
   - **Hiệu ứng thả đồ nảy nhẹ:** Khi đặt đồ xuống, phóng to trục ngang `1.1x` + nén trục dọc `0.9x` rồi bật lại `1.0x` trong `0.15 giây` (nghe tiếng *cộc* kèm nhún nhẹ cực sướng tay!).
   - **Bóng đổ dưới đáy (*Drop Shadow*):** Khi đang cầm đồ lơ lửng trên chuột, vẽ 1 bóng đen mờ nằm sát bề mặt bên dưới để người chơi căn chính xác 100% vị trí thả.
   - **Ánh sáng ấm cúng (URP 2D Light):** Thêm 1 bóng đèn nắng vàng nhẹ xiên qua cửa sổ + ánh sáng ấm phát ra từ đèn bàn / đèn đứng.
   - **Màn hình kết màn "Trước & Sau":** Lúc mới vào nhà, code chụp lén 1 tấm ảnh toàn cảnh ngôi nhà bừa bộn (`ScreenCapture`); lúc dọn xong cả 3 phòng, chụp tấm thứ 2 rồi hiện thanh kéo so sánh **Trước & Sau khi dọn**!

---

## Tóm tắt Tiến độ thực hiện đề xuất (4–5 Tuần gọn gàng cho 1–2 người)

| Tuần | Mục tiêu cần đạt | Sản phẩm kiểm tra được |
|---|---|---|
| **Tuần 1** | Giai đoạn 0 + 1 + 2 | Mở Unity, tạo 6 khối hộp tạm, lái nhân vật `WASD` đi quanh 3 phòng và bấm `E` Zoom Camera mượt vào từng phòng. |
| **Tuần 2** | Giai đoạn 3 (Lưới 3D + Xếp đồ) | Mở thùng giấy, kéo–thả, xoay 4 hướng, đặt đồ lên bàn, xếp chồng 3D, không lỗi đè hình, thoát phòng giữ nguyên vị trí. |
| **Tuần 3** | Giai đoạn 3 (Khay chuyển đồ + Luật đúng/sai + Save) | Chơi trọn vẹn từ đầu tới cuối Ngôi nhà #1 bằng khối hộp tạm (có báo đỏ đặt sai, chuyển đồ liên phòng, hoàn thành nhà). |
| **Tuần 4** | Giai đoạn 4 (Tạo & Thay Asset thật) | Dùng AI + Photopea + Aseprite/Pixelorama làm 28 món đồ + Nhân vật + Gạch tường/sàn và thay vào game. |
| **Tuần 5** | Đánh bóng (Âm thanh, Ánh sáng, UI, Sửa lỗi) | Thêm ASMR đặt đồ, hiệu ứng nhún, đèn 2D, màn hình Trước & Sau, đóng gói bản chơi thử `.exe`. |

---

## 6 lỗi kinh điển người mới hay gặp khi làm game này (và cách né ngay)

1. **Ảnh Pixel Art bị mờ nhòe:** Do quên đổi `Filter Mode` sang `Point (no filter)` hoặc quên tắt `Compression` khi nhập ảnh vào Unity.
2. **Đồ đặt lên bàn bị lơ lửng hoặc lún xuống:** Do lúc xuất ảnh `.png` quên căn đúng **Điểm gốc chân (*Pivot*)** ở góc nhọn đáy hộp 3D.
3. **Bấm chuột vào đồ vật nhưng chọn trượt sang món khác:** Vì không dùng **Collider 2D** để chọn đồ khi phòng có nhiều đồ xếp chồng, hãy ưu tiên kiểm tra theo **thứ tự hiển thị từ trước ra sau** (món nào vẽ đè lên trên cùng thì chuột chạm trúng món đó trước).
4. **Nhân vật đi xuyên tường hoặc kẹt góc cửa:** Nên dùng `CircleCollider2D` *(khung va chạm hình tròn)* nhỏ đặt ngay dưới bàn chân nhân vật thay vì hình vuông — hình tròn giúp nhân vật tự trượt qua góc tường rất mượt!
5. **Quên hoán đổi Rộng (`W`) và Sâu (`D`) khi xoay đồ 90°:** Nếu cái bàn `4×2` xoay ngang mà hộp 3D vẫn giữ `4×2` thay vì đổi thành `2×4`, va chạm sẽ bị lệch ngay!
6. **Tham vẽ hết đồ trước khi code xong:** Luôn hoàn thành **Tuần 1–3 bằng 6 khối hộp tạm** trước — đây là bí quyết giúp bạn không bao giờ bị nản hay phải vẽ lại từ đầu!
