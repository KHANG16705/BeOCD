# Phòng bếp · Gỗ sồi & xanh rêu

**Bản đề xuất để duyệt bố cục.** [Sơ đồ tương tác](Layout.html) · [Góc game](Layout.png) · [Khay mở nhìn từ trên](Plan.png). Chọn số trên sơ đồ để xem công năng. Nút lưới hiện ô lớn. Các khối chỉ diễn tả tỷ lệ, chưa phải sprite.

## Một bữa sáng đang dọn dở

Khi bước vào, người chơi thấy hai cốc mèo lẫn trong đĩa, đũa còn ở khay úp và một chiếc chảo trên bàn ăn. Khay kéo hé để người chơi thấy chỗ cất. Sau khi xếp, mặt sơ chế có khoảng đặt thớt, bếp có nồi, cạnh cửa sổ còn ấm và hộp trà. Bàn ăn có thể giữ bát quả, bình hoa và cốc thường theo ý người chơi.

Dựa trên [ảnh mẫu và các bản cập nhật bếp v0.09–0.13 của Pixel Salvaje](https://pixel-salvaje.itch.io/isometric-interiors), [GDD nhà 01](../../../../Docs/01_GDD_BeOCD_Isometric.md), [quy cách vẽ và đặt vật](../../../../Docs/02_HuongDan_ThietKe_Asset_Isometric.md), [phòng ngủ](../../WarmOak36/VolumePlacement/02_Open.png) và [tỷ lệ phòng tắm V3](../../Bathroom_MintOak/08_RealScale/README.md).

- Từ mẫu lấy nhịp tủ cao và tủ thấp, điểm đỏ tủ lạnh, ánh sáng cửa sổ, sàn caro và bàn ăn thấp ở phía trước. Dành vị trí máy giặt trong ảnh cho góc ăn sáng vì trong nhà đã có máy giặt ở phòng tắm.
- Dùng sồi của bàn học, viền nâu mận, tường ngà, ốp xanh rêu nhạt, kính xanh lạnh và thép xám. Tủ đỏ đất #B05244 là mảng đỏ lớn duy nhất. Lặp đỏ bằng vài chi tiết nhỏ. Bát men lam có viền chàm. Sàn caro kem và be rêu ít tương phản là thay đổi đề xuất so với sàn gỗ trong GDD.
- Giữ nét 1 px ở 1×, trục 2 ngang 1 dọc, 4–5 sắc độ mỗi vật liệu, sáng trên trái. Chỉ điểm vân gỗ ngắn, tách bóng khỏi vật. Dành chi tiết cho tay nắm, quai cốc, viền đĩa, hai nam châm và giấy ghi chú trên tủ lạnh.

## Mặt bằng 6 × 5

Quy ước riêng của sơ đồ lấy giao điểm hai vách sau làm gốc. U tăng sang phải và xuống, V sang trái và xuống. X = U − V, Y = (U + V)/2 − Z trước khi cộng gốc hiển thị. 64 đơn vị trên mỗi trục sàn tương ứng một ô lớn 128 × 64 px. Khi ráp thật cần đổi gốc về tọa độ scene. Bám tỷ lệ phòng tắm với 1 đơn vị sàn xấp xỉ 1 cm và Z = chiều cao cm × 89/84,5. Các số dưới là mục tiêu thiết kế, phải so tiếp với sản phẩm mẫu khi vẽ.

| Khu | U | V | Cao độ Z | Chi tiết |
|---|---|---|---|---|
| Tủ lạnh | 4–72 | 0–68 | 184 | Dáng cao khoảng 175 cm, chừa 4 đơn vị đến bồn |
| Rửa | 76–156 | 0–64 | 94 | Chừa gờ, trừ lòng bồn, vòi và ống thoát ở gầm |
| Máy rửa bát | 156–216 | 0–64 | 94 | Mặt bàn nối khu sơ chế |
| Sơ chế | 216–276 | 0–64 | 94 | Khay 4 rãnh kéo tới V=112 |
| Nấu và lò | 276–336 | 0–64 | 94 | Hai vùng nấu, bên trên có hút mùi |
| Đặt nồi | 336–384 | 0–64 | 94 | Kệ gia vị nông trên cao |
| Tủ bát / tủ đồ khô | 76–216 / 216–276 | 0–32 | 154–220 | Hai tầng. Đỉnh thấp hơn mép tường 14 |
| Góc cửa sổ | 0–60 | 100–228 | 94 | Máy nướng, ấm và lò vi sóng. Cửa trượt ở V=236–316 |
| Bàn ăn | 160–280 | 176–248 | 78 | Mặt bàn khoảng 74 cm |
| Hai ghế | 116–156 / 284–324 | 192–232 | 48 | Mặt ngồi khoảng 46 cm. Kéo được từng ghế |

Khoảng từ dãy bếp tới bàn là 176 − 64 = 112. Khi khay kéo hết còn 176 − 112 = 64. Khay cao hơn ghế, cần kiểm tra khối thực của đồ bị kéo vào đường chạy. Hai đầu bàn trống theo chiều ngang của ngăn kéo. Chừa lối vào, không đặt thùng giữa sàn ở trạng thái đầu.

## 48 vật thể riêng

Giữ 20 món theo số lượng IT_36–IT_50 trong GDD. Thêm 12 món cho bản đề xuất. Trong demo riêng cả ba cốc thường đều ở bếp. Khi nối nhà, hai cốc sẽ trở về vị trí nhầm phòng theo GDD. Ghế tính là nội thất. Các cụm đồ ghi chung theo một mã tính là một lần nhấc.

| Nhóm | Số | Món |
|---|---:|---|
| IT_36–41 | 6 | Lò vi sóng, máy nướng bánh, ấm, giấy ăn có đế, nồi gang, chảo |
| IT_42–44 | 7 | 2 chồng đĩa, 2 chồng bát, 3 cốc hoặc ly thường |
| IT_45–50 | 7 | Bộ muối tiêu và dầu, bộ thớt và đế dao, bộ nước rửa và bọt biển, 2 hộp đồ khô, thùng rác, bát trái cây |
| Bổ sung cho bữa sáng | 4 | Nồi cơm điện, phin cà phê, bình nước, giỏ bánh mì |
| Bổ sung cho kệ | 4 | Chai nước mắm, hũ đường, hũ gạo, lọ ớt |
| Bổ sung cho khu rửa và bàn | 4 | Khay úp bát, khăn kẻ, chậu húng, bình hoa |
| OCD_05A | 8 | 2 đĩa lớn, 2 đĩa nhỏ, 2 bát men lam, 2 cốc mèo |
| OCD_05B | 8 | 2 muỗng, 2 nĩa, 2 đôi đũa, 1 dao bếp, 1 vá gỗ |

Chồng bát đĩa là đồ dự trữ độc lập, có dải viền xanh đậm. Tám món lẻ của tủ có họa tiết riêng, dùng hình isometric ngoài phòng và hình cận cảnh chung một ID. Không sinh thêm vật khi mở tủ. Ưu tiên rải đồ ở bàn, khay úp, kệ và mặt bếp. Đồ phải nhặt được từ trạng thái ban đầu, tránh đặt bát đĩa ăn dưới sàn.

## Thao tác đề xuất

1. Kéo tự do, bám 8 × 4 px. Giữ nguyên sprite và pivot trên mọi bề mặt ngoài phòng. Xét đáy, chiều cao và khối nhô như cán chảo. Bóng, lề PNG, hình che nhau trên màn hình không gây va chạm. Shift chọn món bị khuất. Esc trả đúng nguồn.
2. G bật gom, B mở giỏ 6 ô của Bathroom V3. Các món nhỏ có thể nhặt qua giỏ hoặc đưa thẳng đến tủ. Thiết bị lớn, ghế, thùng rác chỉ di chuyển ngoài phòng. Giỏ đầy giữ món tại chỗ. Không có hai bảng đồ hai bên.
3. Tủ bát có hai tầng. Đĩa lớn bên dưới đĩa nhỏ hoặc thành hai chồng riêng. Tầng trên có nhóm cốc và bát. Thử cơ chế xếp chồng riêng cho đĩa đồng tâm, chỉ nhấc chiếc trên cùng. Khay có bốn rãnh cho muỗng, nĩa, đũa và nhóm dao cùng vá. Dùng khung cận cảnh khi cần chọn vị trí nhỏ.
4. Cho xếp đồ vệ sinh ở gầm chậu, tránh ống nước. Khi đóng tủ, vật giữ vị trí tương đối trong tủ. Ưu tiên hai tương tác cận cảnh và ngăn kéo. Dành xếp thực phẩm trong tủ lạnh cho giai đoạn sau.
5. Khi kiểm tra, chỉ rõ nhóm còn thiếu, món nằm sai ngăn hoặc còn trong giỏ. Không bắt người chơi khớp y nguyên ảnh mẫu.

## Thứ tự duyệt

- Đợt đầu dựng hai vách, sàn, cửa sổ, tủ lạnh, toàn dãy bếp, bàn ghế. So cùng nồi, cốc và chai rửa bát để duyệt tỷ lệ. Xuất 1× và 1920 × 1080, thử đóng và mở khay trước khi vẽ cả bộ.
- Đợt sau ráp đủ 48 món ở hai trạng thái đầu và cuối, kiểm tra chân tủ, mép bàn, ngăn cao, vật bị che và hướng tay cầm. Chốt hình rồi mới tách sprite, pivot, vùng đỡ và tạo scene riêng.
