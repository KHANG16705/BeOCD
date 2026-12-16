# Phòng khách Bốn Mùa

Bản duyệt trong 02_FourSeasons gồm 01_Unpacked và 02_Arranged cho toàn phòng, 04_Books và 03_Bookcase cho mặt trước giá sách. Ảnh 1× có kích thước 1280×720. Ảnh 1920×1080 dùng nearest-neighbor 1,5×. Dùng Node.js có pngjs 7 và chạy `node FourSeasons.cjs` để xuất lại.

Giữ hình chiếu 2:1 và ô 128×64 của bản duyệt 01_Review. Inventory.json liệt kê 48 ID, 67 sprite tính cả tư thế. Cặp pivot trong mỗi PNG được đo bằng pixel từ góc trên trái, kể cả khi điểm đỡ nằm ngoài vùng cắt. Trường pixel của mỗi trạng thái là điểm đặt pivot trên khung 1×. Đây là dữ liệu bản vẽ. Chưa có thông số va chạm hoặc giao diện Unity.

- 7 món điện tử gồm console, hai tay cầm, hai hộp game, loa và điều khiển.
- 8 món bàn trà gồm khay, ấm, hai chén, sách mở, hai hộp trò chơi và hộp khăn giấy.
- 5 món vải gồm bốn gối và chăn gấp hoặc vắt.
- 9 món trang trí gồm ba chậu cây và hoa, hai mô hình, ảnh cưới, hai tranh và đồng hồ.
- 3 món cạnh cửa gồm ống mây và hai ô.
- 16 sách BK_01–04 Xuân, 05–08 Hạ, 09–12 Thu, 13–16 Đông. Mỗi bộ từ thấp đến cao theo chiều trái sang phải. Hình cận cảnh dùng chiều cao 66, 86, 106 và 126 pixel. Lúc vừa khui có hai cuốn đặt lẫn trên mỗi tầng. Tám cuốn ở ngoài kệ gồm hai cuốn trên nóc, một ở bàn đèn, một trên bàn trà, một trên sofa và ba dưới sàn.

## Nguồn vẽ

Kế thừa bố cục, hàm vẽ và một số chi tiết từ Raster.cjs và Study.png của bản đã duyệt, xem Prompts.md. Dùng công cụ imagegen tích hợp để tạo Seasons.png. FourSeasons.cjs chia mỗi dải tranh thành bốn gáy sách và vẽ lại hai trạng thái từ cùng một danh mục.

## Prompt imagegen cho tranh gáy sách

Create a single square texture atlas for a pixel art game in the form of four seamless horizontal illustrated seasonal book-spine murals stacked vertically edge-to-edge. The square is divided precisely at 25%,50%,75% of height, each mural a wide 4:1 panorama that fills the full width. All four must be same height. No frames, no dividing gaps, no letters, no text, no badge, no outlines around the pictures, NO book mockups. Every strip is a continuous landscape, full bleed. Authentic chunky hand drawn 16-bit Japanese landscape pixel art at a low native resolution of about 192x192, crisp deliberate pixel clusters, stepped contours with hard edges, richly shaded, limited colors with high contrast graphic silhouettes legible at tiny scale. Charming warm jewel tones for a cozy retro home decorating game. TOP QUARTER, SPRING: dark plum tree branch arches all the way across pink peach sky bearing vivid clusters of pink cherry blossoms, falling petals and fresh light green leaves. SECOND QUARTER, SUMMER: large golden sun rising in butter yellow sky over turquoise sea, pale clouds and a tiny white sailboat, reflections in blue waves. THIRD QUARTER, AUTUMN: a dark elegant sweeping branch with recognizable red and russet maple leaves against a sunny orange and gold sky over ochre forested hills. BOTTOM QUARTER, WINTER: deep indigo blue starry sky, bright snowy mountain peaks, clusters of navy firs in deep snow, tiny pale flakes. Keep it simple and readable with a strong motif per season, no soft shading or gradients.
