// Vẽ hội thoại và bảng kết quả.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Dialogue()
        {
            bool room = State == Phase.Speech;
            var lines = room ? script["rooms"][roomID[index]]["lines"] : script[State == Phase.Intro ? "opening" : "closing"];
            var row = lines[line];
            string actor = room ? "$" : (string)row[0];
            string face = room ? "neutral" : (string)row[1];
            string who = actor == "$" ? Player : actor;
            string value = room ? (string)row : (string)row[2];
            string more = line < ((Newtonsoft.Json.Linq.JArray)lines).Count - 1 ? "Tiếp  ›" :
                room ? "Dọn thôi" : State == Phase.Intro ? "Vào nhà" : "Rời đi";
            ui.Card(new Rect(152, 19, 976, 135), Border, Dark);
            ui.Card(new Rect(156, 23, 968, 125), Paper, 0xd4914e);
            ui.Card(new Rect(172, 30, 101, 109), 0xf2bd79, Border);
            Pic(who + "_" + face, new Rect(174, 33, 96, 102));
            ui.Fill(new Rect(293, 36, actor == "$" ? 159 : 84, 30), 0x345e53);
            ui.Label(new Rect(293, 36, actor == "$" ? 159 : 84, 30), who + (actor == "$" ? "  ·  BeOCD" : ""), 17, Paper);
            ui.Label(new Rect(293, 66, 692, 74), value, 18, Dark, true);
            ui.Card(new Rect(995, 57, 114, 48), Honey, Border);
            ui.Label(new Rect(995, 57, 114, 48), more, 17, Dark);
        }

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
