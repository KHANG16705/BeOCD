# 02 · Quy chuẩn asset isometric

[Trang chủ](../README.md) · [Ảnh bốn phòng](01_ThietKeVaCachChoiNha01.md) · [Quy tắc đặt đồ](03_KeoThaVaCham.md)

BeOCD dùng **pixel art 2D, đổ bóng phẳng, chiếu song song 2:1**. Hình có cảm giác khối nhờ mặt trên, hai mặt bên và bóng tiếp xúc. Duyệt sprite ở **1×** trước khi xem toàn cảnh.

## Dựng hình và chọn màu

1. Vẽ đáy theo hai trục xiên, đi 2 pixel ngang cho mỗi pixel dọc. Mép đứng thẳng. Dùng cùng tỷ lệ cho vật ở gần và xa. Ô lớn **128 × 64 px**, ô con **64 × 32 px**.
2. Ánh sáng từ trên trái. Tách mặt sáng, mặt trung gian, mặt khuất và khe tối. Viền khoảng 1 px, dùng màu đậm theo vật liệu. Gỗ chỉ cần vài nét vân ngắn. Vải có nếp gấp, gối bo góc và chùng ở giữa.
3. Dựng cửa và lối đi trước, rồi đặt khối lớn sát tường, chừa chỗ thao tác ở giữa. Mở thử ngăn kéo hết hành trình trước khi thêm ghế, cây hoặc thảm.
4. So vật mới với một vật đã duyệt. Ví dụ máy giặt cao 89 đơn vị, can nước giặt 5 L có đáy 22 × 14 và cao 37. Hãy đo chiều cao thân riêng với phần mặt trên nhìn thấy do góc chiếu.

| Vật liệu | Tối → trung gian → sáng |
| --- | --- |
| Tường và nẹp | `#AC957F` → `#DAC4A7` → `#FFE5BA` |
| Gỗ sồi | `#693328` → `#C57840` → `#E49A56` |
| Gỗ tủ áo | `#331F23` → `#693328` → `#C27846` |
| Đệm xanh chàm | `#25212B` → `#3A5077` → `#62879F` |
| Vải kem | `#E9C08B` → `#F0D3A3` → `#FFE9C2` |

Dùng nền xem phòng `#292731`. Nhấn màu đất nung `#B05244`, vàng mù tạt `#CC9C4A` và rêu `#6C7C60` trên đồ nhỏ. Đối chiếu với [nội thất Warm Oak](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites/Room).

## Đo một món kéo thả

Mở [Layout.json phòng ngủ](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json), tìm `IT_02` để đối chiếu với laptop.

| Trường | Ý nghĩa | Laptop |
| --- | --- | --- |
| `sizePx` | Chiều rộng và cao của PNG | 88 × 74 px |
| `pivotPx` | Điểm neo tính từ góc trái dưới của PNG | (44, 6) |
| `anchorPx` | Độ lệch từ pivot đến điểm căn lưới, trục dọc hướng xuống | (1, −11) |
| `support` | Hai cặp biên đáy trên trục U và V, tính từ pivot | [−30, 9, −32, 9] |
| `heightPx` | Chiều cao vật lý trên mặt đỡ | 47 |
| `allowed` | Mặt đặt hợp lệ | Bàn, giường, sàn |

Tọa độ đặt trên ảnh tính từ **góc trái trên**. Giữ nguyên kích thước, pivot và điểm cầm khi kéo giữa các bề mặt. Bóng và lề trong suốt không chiếm chỗ. Với đồ đổi tư thế, vẽ riêng từng hình đứng, nằm hoặc úp và giữ chung ID. Hình cận cảnh dùng tỷ lệ riêng của giao diện tủ.

## Sửa đúng bộ dữ liệu

| Khu vực | Nguồn đang dùng | Điều cần giữ |
| --- | --- | --- |
| Sảnh và cầu thang | [hall.json](../FG_BeOCD/Assets/_Game/Demos/House01/Data/hall.json) · [cast.json](../FG_BeOCD/Assets/_Game/Demos/House01/Data/cast.json) · [Art](../FG_BeOCD/Assets/_Game/Demos/House01/Art) | Khung nhân vật 96 × 128, chân ở (48, 120). Canh chân giữa các hướng. Vẽ riêng lan can trước để che chân khi lên tầng. |
| Ngủ · Warm Oak | [Layout](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Layout.json) · [Sprites](../FG_BeOCD/Assets/_Game/Demos/BedroomWarmOak/Sprites) | Giữ dáng áo treo nghiêng. Hai kệ đủ chỗ cho ba áo gấp và ba quần gấp. Ngăn trên dành cho thắt lưng và tất, ngăn dưới dành cho đồ lót và khăn. Vẽ đáy, vách và mép trước ngăn tách lớp. |
| Tắm · Mint & Warm Oak | [Manifest V2](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Manifest.json) · [Layout V2](../FG_BeOCD/Assets/_Game/Demos/BathroomV2/Layout.json) · [RoomSetup V3](../FG_BeOCD/Assets/_Game/Demos/BathroomV3/RoomSetup.json) | V3 kế thừa dữ liệu V2. Xem `roomScale` để khớp hình ngoài phòng với thể tích. Tránh đếm hình cận cảnh thành món thứ hai. |
| Bếp · Sage Oak | [Manifest V3](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Manifest.json) · [Sprites](../FG_BeOCD/Assets/_Game/Demos/KitchenV3/Sprites) | Mỗi tủ có đồ mẫu riêng. Giữ các rãnh inox, tư thế đĩa nghiêng, cốc úp, đồ ăn xếp lồng và thành ngăn kín hai bên. |
| Khách · Denim & Walnut | [Inventory](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Inventory.json) · [Sprites](../FG_BeOCD/Assets/_Game/Demos/LivingRoom55/Sprites) | 16 sách có gáy dày 8, sâu 18, cao 28. Tách mép từng kệ, ngăn TV và lưng sofa. Vẽ riêng ấm, chén và khay. |

## Đưa vào Unity

- Với sprite đồ rời ở tỷ lệ phòng, dùng **128 PPU**, Point, Full Rect, Clamp, sRGB, không nén, tắt mipmap. Giữ thiết lập riêng của tấm nhân vật, UI và ảnh cận cảnh. Khi thay PNG cùng ID, giữ file `.meta` để bảo toàn liên kết.
- Ráp thử ở khung 1280 × 720 rồi xem ở 1920 × 1080. Kiểm tra chân đồ trùng mặt đỡ, hình không đổi cỡ khi nhấc, bóng không treo và cạnh trước che đúng phần nằm bên trong.
- Thử cả trạng thái trống, đầy, mở, đóng và đang kéo. Đối chiếu [tủ áo](../FG_BeOCD/ArtPreviews/WarmOak36/VolumePlacement/02_Open.png), [máy giặt](../FG_BeOCD/ArtPreviews/Bathroom_MintOak/07_UnityV3/06_Washer_3x.png), [giá bếp](../FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3) và [lớp che phòng khách](../FG_BeOCD/ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/05_Visibility.png).

## Nguồn tham khảo và bản lưu

- [Pixel Salvaje · Isometric Interiors](https://pixel-salvaje.itch.io/isometric-interiors) và [TinyHouse!](https://pixel-salvaje.itch.io/tinyhouse) là mẫu tham khảo về bố cục, tỷ lệ, độ tương phản và cách chia mảng sáng tối. Dùng sprite BeOCD đã duyệt làm mốc khi vẽ tiếp.
- Khi cần số đo, xem [bảng vật dụng và mặt đỡ](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/Docs/02_HuongDan_ThietKe_Asset_Isometric.md), [đối chiếu kích thước ngoài đời](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/FG_BeOCD/ArtPreviews/Bathroom_MintOak/08_RealScale/README.md) và [bản dựng giá bếp](https://github.com/KHANG16705/BeOCD/blob/f911aa07b45bca07524742c9a293aba1aa0c802e/FG_BeOCD/ArtPreviews/Kitchen_SageOak/08_UnityV3/README.md).
- [Bản lưu nguồn hình và prompt theo phòng](https://github.com/KHANG16705/BeOCD/tree/f911aa07b45bca07524742c9a293aba1aa0c802e/FG_BeOCD/ArtPreviews) giữ các lần duyệt trước. Dữ liệu trong từng thư mục demo ở bảng trên là căn cứ khi sửa game.
