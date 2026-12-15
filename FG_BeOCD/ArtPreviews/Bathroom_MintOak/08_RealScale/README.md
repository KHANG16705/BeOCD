# Tỷ lệ vật dụng phòng tắm V3

[Trước khi chỉnh](Before.png) · [Bản mới 1×](../07_UnityV3/01_Room.png) · [Vùng giặt và lavabo ở 3×](../07_UnityV3/06_Washer_3x.png) · [Kiểm thử Play Mode](../07_UnityV3/PlayMode-results.txt)

![Máy giặt và lavabo sau khi cân lại kích thước](../07_UnityV3/06_Washer_3x.png)

## Mốc đo

Chọn can nước giặt **5 lít**. Máy giặt có cao độ mặt trên Z=89. Mẫu [Bosch cửa trước](https://www.bosch-home.com.vn/vi/experience-bosch/may-giat-bosch-10kg) cao 84,5 cm, rộng 59,8 cm, sâu 59 cm. Vì vậy chiều cao ngoài đời nhân 89/84,5 cho chiều cao Z mục tiêu. Đáy dùng khoảng một đơn vị trên mỗi cm theo U và V, làm tròn theo cặp để tâm nguyên. Một ô lớn vẫn chiếu ra 128×64 px. Chiều cao trên ảnh bao gồm cả mặt trên và phần đáy nhìn nghiêng.

| Món đối chiếu | Mẫu thực tế | Áp dụng trong phòng |
|---|---|---|
| Nước giặt | [Can HDPE 5 L](https://www.abottlestory.com/product/detergent-bottle) cao 35 cm, đáy 20,1 × 12,9 cm | Z=37, đáy 22×14. Tỷ lệ chiều cao với máy giặt là 37/89 ≈ 41,6%, sát với 35/84,5 ≈ 41,4%. |
| Chai rửa tay | [EKOLN 300 ml](https://www.ikea.com/eg/en/p/ekoln-soap-dispenser-beige-60493004/) cao 18 cm | Z=19. Cùng nhóm kích thước với chai dưỡng có vòi bơm. |
| Bình xịt kính và xịt lavabo | [Taylor Davis 500 ml](https://www.taylor-davis.co.uk/product/plastic-packaging/high-quality-plastic-bottles/trigger-spray-bottles/trigger-spray-bottle-500ml/) cao 23,9 cm | Z=25, chừa ngang cho vòi xịt. |
| Cọ bồn cầu | [BOLMEN](https://www.ikea.com/eg/en/p/bolmen-toilet-brush-holder-white-40574435/) cao 36,5 cm | Z=38, cán cao hơn một chút so với can nước giặt. |
| Thùng rác | [TOFTAN 4 L](https://www.ikea.com/se/en/p/toftan-waste-bin-grey-60493966/) cao 27 cm, đường kính 19 cm | Z=28, đáy 20×20. |
| Cân sức khỏe | [HÄLEN](https://www.ikea.com/sg/en/p/haelen-scale-digital-black-80266171/) 30×30×3 cm | Giữ đáy 30×30, hạ Z từ 6 xuống 3. |
| Serum | [Chai 30 ml](https://thepackagingpeople.com.au/pages/size-chart-glass-serum-bottle-with-dropper-lid-1) có thân cao 79 mm | Ước tính Z=11 cả đầu bóp, chừa bề ngang để dễ chọn. |
| Ghế và giỏ đồ giặt | [Ghế BOLMEN](https://www.ikea.com/gb/en/p/bolmen-step-stool-white-70574429/) cao 25 cm. [Giỏ SALUDING](https://www.ikea.com/ma/en/p/saluding-laundry-basket-handmade-bamboo-70503583/) đường kính 40 cm | Giữ mẫu ghế gỗ thấp Z=24 và giỏ đan đáy 40×40 trong phòng. |

Các mẫu trên giúp đối chiếu tỷ lệ giữa nhóm đồ. Kích thước còn lại là ước lượng mỹ thuật theo công dụng và mốc cùng loại. Các món bé như son và chỉ nha khoa được giữ đủ rộng để nhận biết và bấm ở 1×. Thể tích vẫn xấp xỉ hình hộp. Khay và tủ cận cảnh dùng hình chính diện ở tỷ lệ xem riêng.

## 65 vật dụng

Phần hình ngoài phòng tính theo pixel, bỏ đệm trong suốt. 39 kích thước được điều chỉnh in đậm. Pivot tính từ góc dưới trái PNG, đã tính 2 px đệm mỗi mép. Ba số cuối là bề rộng, chiều sâu và chiều cao của khối dùng để kiểm tra va chạm. Các món treo dùng điểm neo trên móc.

| Mã và tên | Trước | V3 hiện tại | Pivot X,Y | U×V×Z |
|---|---|---|---|---|
| BTH_01 · Vịt cao su | 24×20 | **18×15** | 11,4 | 12×12×11 |
| BTH_02 · Khay gỗ bắc bồn | 98×52 | 98×52 | 51,27 | 22×76×5 |
| BTH_03 · Đĩa xà phòng | 24×15 | **20×13** | 12,6 | 10×14×6 |
| BTH_04 · Nước rửa tay | 18×32 | **13×23** | 8,4 | 8×8×19 |
| BTH_05 · Cốc bàn chải | 17×35 | **13×26** | 8,4 | 8×8×22 |
| BTH_06 · Dầu tắm | 17×33 | **14×28** | 9,5 | 10×10×23 |
| BTH_07 · Dầu gội | 15×31 | **13×26** | 8,5 | 8×10×22 |
| BTH_08 · Dầu xả | 14×22 | **12×20** | 8,4 | 8×8×16 |
| BTH_09 · Chồng khăn san hô | 40×31 | 40×31 | 22,10 | 18×28×21 |
| BTH_10 · Chồng khăn kem | 42×27 | 42×27 | 23,10 | 18×28×17 |
| BTH_11 · Khăn xanh treo | 23×40 | 23×40 | 13,35 | 6×22×34 |
| BTH_12 · Khăn vàng treo | 17×30 | 17×30 | 10,27 | 6×16×26 |
| BTH_13 · Giấy vệ sinh | 16×18 | 16×18 | 10,5 | 12×12×13 |
| BTH_14 · Giấy in hoa | 16×18 | 16×18 | 10,5 | 12×12×13 |
| BTH_15 · Bộ ba cuộn giấy | 34×32 | 34×32 | 19,8 | 24×20×24 |
| BTH_16 · Khăn treo lavabo | 21×40 | 21×40 | 12,36 | 6×20×35 |
| BTH_17 · Nước giặt | 23×32 | **32×45** | 18,7 | 22×14×37 |
| BTH_18 · Nước xả vải | 15×28 | **16×30** | 10,5 | 12×10×25 |
| BTH_19 · Bình xịt vệ sinh | 17×32 | **16×29** | 10,5 | 12×8×25 |
| BTH_20 · Cọ bồn cầu | 19×45 | **17×44** | 10,6 | 12×12×38 |
| BTH_21 · Máy sấy tóc | 35×29 | **32×27** | 18,8 | 22×18×19 |
| BTH_22 · Bàn chải tóc | 28×18 | **24×15** | 14,8 | 8×18×7 |
| BTH_23 · Hũ kem dưỡng | 16×14 | **13×11** | 8,4 | 8×8×7 |
| BTH_24 · Túi cá nhân | 35×25 | **33×23** | 18,8 | 14×22×15 |
| BTH_25 · Chậu trầu bà | 60×63 | 60×63 | 32,15 | 32×30×53 |
| BTH_26 · Giỏ đồ giặt | 56×64 | 56×64 | 30,12 | 40×40×53 |
| BTH_27 · Thùng rác | 27×45 | **27×35** | 15,8 | 20×20×28 |
| BTH_28 · Ghế đẩu | 55×47 | 55×47 | 29,16 | 30×30×24 |
| BTH_29 · Thảm chân | 152×77 | 152×77 | 78,42 | 104×56×1 |
| BTH_30 · Dép đi tắm | 41×26 | 41×26 | 22,12 | 20×24×7 |
| BTH_31 · Áo choàng tắm | 45×88 | 45×88 | 24,83 | 8×36×84 |
| BTH_32 · Khăn cuộn xanh | 33×22 | 33×22 | 18,8 | 16×20×14 |
| BTH_33 · Khăn cuộn hồng | 33×22 | 33×22 | 18,8 | 16×20×14 |
| BTH_34 · Khăn mặt vàng | 26×14 | 26×14 | 15,7 | 14×16×6 |
| BTH_35 · Khăn mặt lam | 26×14 | 26×14 | 15,7 | 14×16×6 |
| BTH_36 · Cây gạt nước | 36×32 | 36×32 | 20,30 | 32×8×32 |
| BTH_37 · Chậu nhựa | 48×32 | 48×32 | 26,10 | 30×30×22 |
| BTH_38 · Giỏ đựng đồ tắm | 40×35 | 40×35 | 22,10 | 24×24×26 |
| BTH_39 · Hộp khăn giấy | 32×27 | **31×24** | 17,8 | 14×20×17 |
| BTH_40 · Cân sức khỏe | 48×29 | **54×30** | 29,15 | 30×30×3 |
| BTH_41 · Serum | 12×23 | **8×14** | 6,3 | 6×6×11 |
| BTH_42 · Nước cân bằng | 15×29 | **11×21** | 7,4 | 8×8×18 |
| BTH_43 · Sữa dưỡng | 18×32 | **13×23** | 8,4 | 8×8×19 |
| BTH_44 · Kem đánh răng | 12×23 | **10×20** | 7,4 | 6×8×17 |
| BTH_45 · Chỉ nha khoa | 13×14 | **9×10** | 6,4 | 6×6×7 |
| BTH_46 · Hũ tăm bông | 16×20 | **13×16** | 8,5 | 10×10×11 |
| BTH_47 · Lược bỏ túi | 26×15 | **22×13** | 13,8 | 6×18×2 |
| BTH_48 · Son dưỡng | 8×16 | **6×11** | 5,3 | 4×4×9 |
| BTH_49 · Kem chống nắng | 13×25 | **10×19** | 7,4 | 6×8×16 |
| BTH_50 · Nước tẩy trang | 15×27 | **12×22** | 8,4 | 8×8×18 |
| BTH_51 · Nước hoa | 16×19 | **12×14** | 8,4 | 8×8×10 |
| BTH_52 · Hộp bông tẩy trang | 17×17 | **14×14** | 9,5 | 10×10×10 |
| BTH_53 · Nước súc miệng | 17×30 | **15×27** | 9,5 | 8×12×23 |
| BTH_54 · Sữa rửa mặt | 14×23 | **12×19** | 8,4 | 6×8×16 |
| BTH_55 · Gel tẩy bồn cầu | 18×36 | **16×32** | 10,5 | 12×10×28 |
| BTH_56 · Nước tẩy | 23×35 | **22×33** | 13,6 | 16×12×27 |
| BTH_57 · Nước lau sàn | 24×35 | **24×36** | 14,6 | 18×14×30 |
| BTH_58 · Bình xịt lavabo | 18×32 | **16×29** | 10,5 | 12×8×25 |
| BTH_59 · Chai tẩy cặn | 15×30 | **13×26** | 8,4 | 8×10×22 |
| BTH_60 · Găng tay cao su | 28×21 | 28×21 | 16,11 | 14×22×5 |
| BTH_61 · Bọt biển | 21×16 | **19×14** | 11,6 | 8×12×5 |
| BTH_62 · Bàn chải chà sàn | 27×22 | 27×22 | 15,8 | 10×18×10 |
| BTH_63 · Khăn lau | 26×18 | 26×18 | 15,8 | 14×16×6 |
| BTH_64 · Cuộn túi rác | 23×16 | 23×16 | 13,7 | 10×16×7 |
| BTH_65 · Hộp viên vệ sinh | 22×19 | **20×17** | 12,6 | 10×12×8 |

## Cập nhật trong Unity

- [RoomSetup.json](../../../Assets/_Game/Demos/BathroomV3/RoomSetup.json) giữ phần thay đổi trong `roomScale`. Khóa là mã hình ngoài phòng `BTH_nn`. `volume` sử dụng cả cạnh, còn `models` trong Layout lưu nửa cạnh. Khi khởi tạo, V3 chuyển đổi rồi áp dụng vào bản dữ liệu trong bộ nhớ trước khi tạo lưới. Mục không có thay đổi tiếp tục dùng V2.
- [ImportSprites.ps1](ImportSprites.ps1) tách lại các ô gốc của các bảng Bath, Laundry, Extras và Isometric25 ở kích thước 1×. Riêng thùng rác lấy PNG V2. Chỉ chạy bằng PowerShell 7 trên Windows khi cần xuất lại PNG. Tệp này ghi đè ảnh tương ứng trong [BathroomV3/Room](../../../Assets/_Game/Demos/BathroomV3/Room). Giữ các tệp meta khi thay ảnh.
- [BathroomV3Scene.Build](../../../Assets/_Game/Demos/BathroomV3/Editor/BathroomV3Scene.cs) dựng lại scene bằng Unity batch mode trên bản sao, giữ 128 PPU, Point, không mipmap, không nén. Sau đó chạy [BathV3PlayCheck.Run](../../../Assets/_Game/Demos/BathroomV3/Editor/BathV3PlayCheck.cs). Can phải đặt được trên máy giặt và sàn, bị chặn ở mép hoặc khi đè lên bình xịt, rồi về đúng tọa độ cũ.
