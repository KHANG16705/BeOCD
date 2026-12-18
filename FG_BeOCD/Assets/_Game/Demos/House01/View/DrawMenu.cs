// Vẽ màn hình chính, chọn màn, hướng dẫn và nhận việc.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Menu()
        {
            Back(0, dx: 190);
            Stamp("StairRail", dx: 190);
            Person(Map.ScreenPoint(new V(114, 220)) + new V(190, 0), 0);
            if (State == Phase.Menu)
            {
                ui.Label(new Rect(68, 162, 318, 30), "D Ị C H   V Ụ   D Ọ N   N H À", 16, Honey);
                Pic("Wordmark", new Rect(60, 202, 352, 86));
                ui.Label(new Rect(64, 300, 332, 33), "Mọi thứ về đúng chỗ.", 22, Paper);
                Button(new Rect(79, 365, 298, 55), "play", "Chơi", Honey, 23);
                if (started)
                    Button(new Rect(79, 437, 298, 52), "resume", "Chơi tiếp   ·   " + Completed + "/4", Moss);
                Button(new Rect(79, started ? 506 : 437, 298, 52), "guide", "Cách chơi");
                ui.Label(new Rect(70, 646, 300, 32), "NHÀ  01      /      MINH  &  LAN", 15, Honey);
                return;
            }
            Shade(.07f, .055f, .10f, .72f);
            ui.Card(new Rect(287, 127, 706, 472), Border, Dark);
            ui.Card(new Rect(293, 133, 694, 460), Paper, 0xe0a563);
            string title = State == Phase.Guide ? "Một nhà, bốn phòng" : State == Phase.Order ? "Chọn màn chơi" : "Chọn nhân viên";
            ui.Label(new Rect(300, 168, 680, 48), title, 32, Dark);
            if (State == Phase.Guide)
            {
                ui.Label(new Rect(355, 226, 570, 241),
                    "Bấm cửa hoặc cầu thang để tự đi tới. Bạn cũng có thể dùng WASD hoặc phím mũi tên rồi nhấn E ở gần cửa.\n\nBấm chuột hoặc Space để đọc tiếp. Khi nhân viên rời khung hình, kéo đồ lên các bề mặt vừa chỗ. Không cần xếp đúng bộ.\n\nGiỏ tạm vẫn tính là đồ chưa cất. Rê chuột lên số món còn lại để xem gợi ý. Ra sảnh để đổi phòng.", 18, Dark, true);
                Button(new Rect(520, 499, 240, 53), "menu", "Đã hiểu", Honey);
                return;
            }
            if (State == Phase.Order)
            {
                Button(new Rect(347, 253, 586, 194), "order", "", Moss);
                Pic("Ground", new Rect(363, 271, 201, 158));
                ui.Label(new Rect(556, 287, 357, 51), "01   Đơn hàng bí mật", 24, Dark);
                ui.Label(new Rect(556, 343, 357, 33), "Nhà Minh & Lan   ·   2 tầng, 4 phòng", 17, Dark);
                ui.Label(new Rect(556, 379, 357, 33), "Chọn nhà này   ›", 18, Dark);
                Button(new Rect(520, 499, 240, 53), "menu", "Quay lại");
                return;
            }
            for (int i = 0; i < 2; i++)
            {
                string key = i == 0 ? "An" : "Nhi";
                int x = 370 + 280 * i;
                Button(new Rect(x, 243, 260, 168), key, "", choice == key ? Moss : 0xe5b381);
                Pic(key + "_neutral", new Rect(x + 73, 249, 114, 121));
                ui.Label(new Rect(x, 370, 260, 36), key, 21, Dark);
            }
            ui.Label(new Rect(320, 431, 640, 44), started ? "Nhận lại đơn sẽ bắt đầu lượt mới." : "Bạn có thể dọn bốn phòng theo bất kỳ thứ tự nào.", 17, Dark);
            Button(new Rect(370, 500, 260, 52), "play", "Quay lại");
            Button(new Rect(650, 500, 260, 52), "start", "Nhận đơn", Honey);
        }
    }
}
