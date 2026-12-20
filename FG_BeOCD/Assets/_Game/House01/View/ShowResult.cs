// Hiện kết quả, phản ứng của Minh và cái nháy mắt của Lan.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Anger(float x, float y)
        {
            float dy = Mathf.Round(2*Mathf.Sin(timer*17));
            for (int i = 0; i < 4; i++)
            {
                int sx = i%2==0 ? -1 : 1, sy = i<2 ? -1 : 1;
                float px = x+12+sx*4, py = y+12+sy*4+dy;
                ui.Fill(new Rect(px+(sx<0 ? -6:0),py,9,3),0xe3472c);
                ui.Fill(new Rect(px,py+(sy<0 ? -6:0),3,9),0xe3472c);
            }
        }

        void Wink()
        {
            // Mắt trái trên ảnh chân dung Lan_warm 96 × 102.
            if (timer > .8f && timer % 2.5f > .35f) return;
            ui.Fill(new Rect(228,84,9,10),0xffc28e);
            ui.Fill(new Rect(228,89,8,2),0x643120);
            ui.Fill(new Rect(226,87,4,2),0x643120);
            Pic("Heart",new Rect(180,39,23,21));
        }

        void Result()
        {
            bool happy = missing < 0;
            ui.Tile(ScreenRect,menuSky,Full,Color.white);
            Shade(.11f,.065f,.13f,.62f);
            RoundBox(new Rect(250,42,780,638),24,Hex(SunsetPlum),Hex(SunsetWood),3);
            ui.Label(new Rect(280,76,720,32),"NHÀ 01    /    ĐÃ DỌN 4/4 PHÒNG",19,Honey);
            if (happy)
            {
                for (int i=0;i<32;i++)
                {
                    float a=i*2.4f;
                    V p=Round(new V(640+Mathf.Cos(a)*(190+i%4*35),240+Mathf.Sin(a)*(115+i%5*10)));
                    if(p.y<118 || p.y>370) continue;
                    int color=i%3==0?Honey:i%3==1?Moss:SunsetTerra;
                    ui.Fill(new Rect(p.x-6,p.y-2,12,4),color);
                    ui.Fill(new Rect(p.x-2,p.y-6,4,12),color);
                }
            }
            Pic(Player+(happy?"_wink":"_neutral"),new Rect(520,117,240,255));
            ui.Label(new Rect(270,385,740,64),happy?"Giữ kín bí mật!":"Bí mật bị lộ!",43,happy?Honey:0xff9975);
            ui.Label(new Rect(270,453,740,40),(happy?"Bàn giao thành công":"Đã dọn 4/4 phòng")+"   ·   "+Stamps+"/3 dấu",22,Paper);
            ui.Label(new Rect(273,509,734,57),happy?"“Lần đầu đi dọn nhà mà kiêm luôn giao hàng…”":"Còn thiếu dấu ở "+MissingNames(),18,happy?Moss:Honey,false,true);
            ActionButton(new Rect(403,604,220,51),"order","Chơi lại",true);
            ActionButton(new Rect(657,604,220,51),"menu","Về menu",false);
        }
    }
}
