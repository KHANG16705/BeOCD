# Phòng tắm Mint & Warm Oak V2

Mở [Bathroom_V2.html](Bathroom_V2.html) bằng Chrome hoặc Edge. Tệp này chứa sẵn hình ảnh và chạy ngoại tuyến. Đây là bản thử mỹ thuật và thao tác bên ngoài Unity. Thao tác chỉ có hiệu lực trong phiên mở trang.

## Chơi thử

1. Khay chung ban đầu trống. Hai thùng chứa lẫn 25 món. Ba ô ghi “Trong phòng” giúp tìm hũ kem trên kệ, cốc bàn chải trên lavabo và bình xịt ở sàn. Bấm vào ô để làm sáng món, sau đó bấm món trong phòng. Với đồ trong thùng, bấm hoặc kéo vào khay. Sức chứa là 6 món.
2. Chọn **Tủ gương** (M) hoặc **Tủ lavabo** (L), hoặc bấm trực tiếp lên tủ trong phòng. Kéo đồ từ khay lên kệ. Cũng có thể bấm món trong khay rồi bấm vào khoảng trống trên kệ. Kệ bắt lưới ngang 4 px. Không đặt xuyên ống, vượt mép hay đè lên vật khác.
3. Bấm món trên kệ để lấy xuống khay. Chuyển tủ hoặc về phòng, kéo món từ khay trả lại sàn. Esc hủy kéo, bỏ chọn hoặc về phòng. R hoặc **Khui lại** đặt lại toàn bộ. **Xem bản đã xếp** thay thế bố cục đang thử bằng bố cục mẫu.
4. **Kiểm tra** đếm 28 món đúng tủ. Đồ nhầm tủ được viền đỏ khi kiểm tra. Tầng trong tủ được chọn tự do nếu còn chỗ. Giấy dự phòng đặt sai chỗ sẽ được nhắc riêng. Bấm cánh gỗ phía trên bồn cầu để xem bộ ba cuộn trong khoang kín. Hai cuộn đơn có thể nằm trên két hoặc trong khoang mở. Cuộn đang dùng trên giá là chi tiết cố định.
5. Kéo đồ trong phòng theo lưới 2:1. Mỗi bước dịch 4 px ngang và 2 px dọc. Khay gỗ và ghế đẩu mang theo vật đặt trên chúng. Va chạm dùng hộp đáy và chiều cao xấp xỉ. Thảm cho phép đặt vật lên trên.

## Ảnh duyệt

| Trạng thái | 1× | 1920×1080 |
|---|---|---|
| Vừa khui | [Mở](Review/01_Unpacked.png) | [Mở](Review/01_Unpacked_1920x1080.png) |
| Đang phân loại | [Mở](Review/02_Tray.png) | [Mở](Review/02_Tray_1920x1080.png) |
| Đã xếp | [Mở](Review/03_Tidy.png) | [Mở](Review/03_Tidy_1920x1080.png) |
| Tủ gương | [Mở](Review/04_Mirror.png) | [Mở](Review/04_Mirror_1920x1080.png) |
| Tủ lavabo | [Mở](Review/05_Vanity.png) | [Mở](Review/05_Vanity_1920x1080.png) |

[Nhặt đủ sáu món](Review/02a_Collected.png) · [Cửa tủ giấy mở](Review/06_Reserve.png) · [Kiểm tra bằng chuột trong Chrome](Review/Checks.txt)

## Dữ liệu để duyệt trước khi nhập Unity

- [Manifest](Manifest.json) có 40 PNG góc phòng, 16 PNG tủ gương và 12 PNG tủ lavabo. Ba cặp dùng chung trường entity là BT_01 và BTH_23, BT_05 và BTH_05, CL_03 và BTH_19. Tổng cộng 65 vật phẩm. 25 món chỉ có hình cận cảnh dùng bản thu nhỏ khi trả ra phòng trong bản thử. Hình trong thùng là ảnh thu nhỏ. Hình cận cảnh được giữ cùng kích thước giữa khay và kệ.
- [Layout](Layout.json) ghi ba bố cục theo thứ tự vừa khui, đang xếp và đã xếp. Trong assignments, row bằng −2 khi ở phòng, −1 khi ở thùng, 0 khi ở khay, 1–2 khi ở gương, 3–4 khi ở lavabo. models theo thứ tự BTH_01 đến BTH_40, lần lượt ghi nửa đáy u và v, chiều cao, mặt ban đầu, tọa độ u và v, các mặt bổ sung. Khung game 1280×720, gốc lưới (672,318) trước khi dịch lớp phòng lên 38 px nhường chỗ cho khay.
- [Tủ gương mở](Fixtures/Mirror_Open.png) và [tủ lavabo mở](Fixtures/Vanity_Open.png) cùng khung 1280×720. Mặt kệ có biên ngang 370–910, phần ống chiếm x từ 600 đến 688 ở tầng trên của lavabo. Các tệp trong [Fixtures](Fixtures) dùng riêng cho bản V2.
- [Ảnh nguồn và prompt](Source/Prompts.md). Đã kiểm tra 68 PNG vật phẩm khác nhau, nền alpha nhị phân và lề 2 px. Lượt kiểm tra trình duyệt không phải kết quả Play Mode.
