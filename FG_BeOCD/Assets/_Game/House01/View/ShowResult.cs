// Hiện kết quả sau khi hoàn tất đơn hàng.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Result()
        {
            for (int i = 0; i < 40; i++)
            {
                float a = i * 2.4f;
                V p = Round(new V(640 + Mathf.Cos(a) * (226 + i % 4 * 36), 311 + Mathf.Sin(a) * (174 + i % 5 * 15)));
                int c = i % 3 == 0 ? Honey : i % 3 == 1 ? Moss : 0xe27858;
                if (p.y > 106 && p.y < 467)
                {
                    ui.Fill(new Rect(p.x - 6, p.y - 2, 12, 4), c);
                    ui.Fill(new Rect(p.x - 2, p.y - 6, 4, 12), c);
                }
            }
            ui.Label(new Rect(250, 67, 780, 40), "ĐƠN  01     /     ĐÃ BÀN GIAO   4 / 4   PHÒNG", 18, Honey);
            Pic(Player + "_wink", new Rect(496, 147, 288, 306));
            ui.Label(new Rect(170, 479, 940, 68), (string)script["final"], 44, Honey);
            ui.Label(new Rect(175, 545, 930, 38), "“Lần đầu đi dọn nhà mà kiêm luôn giao hàng…”", 20, Paper);
            Button(new Rect(407, 612, 214, 55), "order", "Chơi lại", Honey);
            Button(new Rect(659, 612, 214, 55), "menu", "Về menu");
        }
    }
}
