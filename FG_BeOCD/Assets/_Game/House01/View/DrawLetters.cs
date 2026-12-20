using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        static readonly int[] yarn = { 0x9b4936,0xcf6852,0xe48d46,0xd9aa41,0x75884b,0x398e84,0x446a9a,0x393e64 };
        static readonly string[] colors = { "Đỏ gạch","San hô","Cam","Vàng mật","Xanh lá","Xanh ngọc","Xanh lam","Chàm" };
        static readonly string[] grooves = { "Muỗng", "Nĩa", "Đôi đũa", "Dao" };

        void ActionButton(Rect r, string id, string label, bool primary)
        {
            if (primary) MenuButton(r, id, label, SunsetMoss, 0x1d3b33, 0x24473e, 0xfff5e6, 0x629688, 18, 12);
            else MenuButton(r, id, label, 0xf5dfbe, 0xa8784c, 0xb8895c, SunsetInk, 0xfff5e6, 18, 12);
        }

        void Envelope(float x, float y, bool done)
        {
            ui.Card(new Rect(x, y, 32, 22), Paper, Border);
            for (int k = 0; k < 5; k++)
            {
                ui.Fill(new Rect(x+2+3*k,y+3+2*k,4,2), SunsetWood);
                ui.Fill(new Rect(x+26-3*k,y+3+2*k,4,2), SunsetWood);
            }
            if (done) Pic("Heart",new Rect(x+10,y+8,13,12));
            else ui.Fill(new Rect(x+13,y+10,6,6),SunsetTerra);
        }

        void HallLetters()
        {
            RoundBox(new Rect(1051,96,215,47),10,Hex(Dark),Hex(0x866551));
            Envelope(1066,109,Stamps == 3);
            ui.Label(new Rect(1103,99,154,41),"Lời nhắn   " + Stamps + "/3",17,Stamps == 3 ? Moss : Honey);
            if (Completed == 4)
            {
                ActionButton(new Rect(1053,161,208,48),"review","Bàn giao  ›",true);
                return;
            }
            int y = 185;
            RoundBox(new Rect(1082,154,184,42+(4-Completed)*28),10,Hex(Dark,.96f),Hex(0x866551));
            ui.Label(new Rect(1093,160,162,24),"PHÒNG CÒN VIỆC",13,Honey);
            for (int i=0;i<visits.Length;i++)
            {
                if (visits[i]?.Done == true) continue;
                ui.Label(new Rect(1093,y,162,28),names[i],16,Paper);
                y += 28;
            }
        }

        void RoomLetterButton()
        {
            if (!Current.LetterFound) return;
            bool done = Current.Stamped;
            var rect = new Rect(702,14,176,40);
            if (!Current.Busy) buttons.Add((rect,"letter"));
            bool hover = rect.Contains(mouse) && !Current.Busy;
            ui.Card(rect,done ? Moss : hover ? Paper : Dark,hover ? Honey : Border);
            Envelope(713,23,done);
            string label = done ? "Đã nhận dấu" : !Current.LetterRead ? "?   Thư của Lan" : "Đọc lại thư";
            ui.Label(new Rect(748,14,121,40),label,15,done || hover ? Dark : Honey);
            if (Time.unscaledTime < toastUntil)
            {
                RoundFill(new Rect(699,62,181,35),9,Hex(SunsetMoss));
                ui.Label(new Rect(699,62,181,35),toast,15,SunsetCream);
            }
            if (Time.unscaledTime >= hintUntil || done || Current.Busy) return;
            string message = Current.FindClue(out V point, out var clueTarget);
            if (clueTarget.kind == HouseVisit.HintKind.RoomItem)
                ItemGuideUI.DrawSpotlight(ui, clueTarget.focusRect, clueTarget.spriteRect, clueTarget.sprite, clueTarget.flipX, Time.unscaledTime);
            else if (clueTarget.kind == HouseVisit.HintKind.BasketSlot ||
                     clueTarget.kind == HouseVisit.HintKind.ClosedBasket ||
                     clueTarget.kind == HouseVisit.HintKind.ReturnToRoom)
                ItemGuideUI.DrawFramePulse(ui, clueTarget.focusRect, Time.unscaledTime, Honey);
            if (point.x >= 0)
            {
                float y = point.y - 36 + Mathf.Round(Mathf.Sin(Time.unscaledTime*6)*3);
                for (int i=0;i<5;i++)
                {
                    ui.Fill(new Rect(point.x-12+2*i,y-2+3*i,24-4*i,7),Dark);
                }
                ui.Fill(new Rect(point.x-6,y-9,12,10),Dark);
                for (int i=0;i<5;i++)
                    ui.Fill(new Rect(point.x-10+2*i,y+3*i,20-4*i,3),Honey);
                ui.Fill(new Rect(point.x-4,y-7,8,8),Honey);
            }
            float top = point.y > 506 ? 80 : 562;
            RoundBox(new Rect(280,top,720,44),12,Hex(Dark,.96f),Hex(Honey));
            ui.Label(new Rect(291,top+2,698,40),message,17,Paper,false,true);
        }

        void DrawLetter()
        {
            var data = LetterData(index);
            bool done = Current.Stamped;
            MenuModalFrame(new Rect(238,80,804,552),(string)data["title"]);
            Envelope(281,119,done);
            RoundBox(new Rect(281,189,102,108),14,Hex(0xf2bd79),Hex(SunsetWood));
            Pic(done ? "Lan_warm" : "Lan_concern",new Rect(284,192,96,102));
            ui.Label(new Rect(403,183,560,31),"LAN    /    " + names[index].ToUpperInvariant(),16,SunsetMoss,true);
            ui.Label(new Rect(403,216,595,82),(string)data["body"],18,SunsetInk,true,true);
            RoundBox(new Rect(276,319,728,168),14,Hex(0xfae8cd),Hex(0xdeb483));
            ui.Label(new Rect(300,327,680,60),(string)data["rule"],17,SunsetInk,true,true);
            if (index == 2)
            {
                for (int i=0;i<8;i++)
                {
                    var x = 298+86*i;
                    RoundFill(new Rect(x,395,81,28),5,Hex(yarn[i]));
                    ui.Label(new Rect(x,395,81,28),(i+1).ToString(),16,i==2 || i==3 ? SunsetInk : SunsetCream);
                    ui.Label(new Rect(x,424,81,23),colors[i],14,SunsetInk);
                }
                ui.Label(new Rect(300,447,680,29),"Trên thanh    " + RailOrder(),16,SunsetMoss);
            }
            else if (index == 1)
            {
                for(int i=0;i<4;i++)
                {
                    int n=Current.cutlery[i], max=i==3?3:6;
                    var r=new Rect(299+i*172,399,163,58);
                    RoundFill(r,10,Hex(n==max ? SunsetMoss : SunsetPlate));
                    ui.Label(r,grooves[i]+"   "+n+"/"+max,16,n==max ? SunsetCream : SunsetInk);
                }
            }
            else
            {
                for (int i=0;i<4;i++)
                {
                    bool full=i<Current.Progress;
                    RoundFill(new Rect(300+172*i,396,161,12),6,Hex(full ? SunsetMoss : 0xdcb68a));
                }
                ui.Label(new Rect(299,419,682,39),Current.Progress+" / 4 tầng đã đủ bộ   ·   Dùng giỏ để đổi chỗ sách.",17,SunsetMoss);
            }
            ui.Label(new Rect(280,495,720,37),done ? "Lan đã xác nhận   ·   "+Stamps+"/3 dấu" : "Lời nhắn của Lan   ·   "+Stamps+"/3 dấu",17,SunsetMoss);
            if (!done) ActionButton(new Rect(344,547,275,52),"hint","Chỉ món cần sửa",false);
            ActionButton(new Rect(done ? 500 : 645,547,285,52),"continue","Tiếp tục dọn  ›",true);
        }

        string RailOrder()
        {
            string order = "";
            for (int i=0;i<8;i++) order += (i==0?"":"   ·   ") + (Current.Shirt(i)+1);
            return order;
        }

        void DrawReview()
        {
            int first = FirstMissing();
            MenuModalFrame(new Rect(233,75,814,570),"Bàn giao nhà   ·   4/4 phòng");
            Pic(first < 0 ? "Lan_warm" : "Lan_concern",new Rect(280,178,96,102));
            ui.Label(new Rect(397,181,590,35),"LỜI NHẮN CỦA LAN    "+Stamps+"/3 DẤU",18,SunsetMoss,true);
            string line = first < 0 ? "Đúng ý chị rồi! Anh Minh sắp về đến cửa, em sẵn sàng chưa?" : (string)LetterData(first)["reminder"];
            ui.Label(new Rect(397,218,587,60),line,18,SunsetInk,true,true);
            int y=300;
            foreach (int id in letterRooms)
            {
                bool done=HasStamp(id);
                RoundBox(new Rect(275,y,730,56),10,Hex(done ? 0xd9e8d5 : 0xf9e4c7),Hex(done ? 0x95b399 : 0xd7a673),1.5f);
                Envelope(292,y+17,done);
                ui.Label(new Rect(342,y,160,56),names[id],17,SunsetInk,true);
                ui.Label(new Rect(506,y,300,56),(string)LetterData(id)["title"],16,SunsetInk,true);
                ui.Label(new Rect(840,y,148,56),done ? "Đã nhận dấu" : "Còn thiếu",16,done ? SunsetMoss : 0x9a4122);
                y+=65;
            }
            ui.Label(new Rect(270,501,740,34),first < 0 ? "Đủ ba dấu để giữ kín bí mật." : "Nếu bàn giao bây giờ, Minh sẽ phát hiện chuyện Lan thuê người dọn.",16,first<0 ? SunsetMoss : 0x88391e);
            ActionButton(new Rect(341,558,280,54),"continue","‹  Dọn tiếp",first>=0);
            ActionButton(new Rect(657,558,280,54),"deliver","Bàn giao  ›",first<0);
        }
    }
}
