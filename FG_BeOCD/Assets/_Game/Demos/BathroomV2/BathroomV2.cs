using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using P=UnityEngine.Vector2Int;
using Zone=BeOCD.BathV2.BathGrid.Zone;
using Spot=BeOCD.BathV2.BathGrid.Spot;

namespace BeOCD.BathV2
{
    public sealed class BathroomV2 : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset layout;
        public Sprite[] props,close;
        public string[] ids,labels;
        public Sprite back,tub,mirror,vanity,wall,box;
        public GameObject editPreview;
        public BathGrid Grid {get;private set;}
        public int View {get;private set;}
        public int Held {get;private set;}=-1;
        public string Message {get;private set;}
        public int Sorted {get;private set;}
        public bool Checked {get;private set;}

        const int N=BathGrid.Count,Room=BathGrid.InRoom,Carton=BathGrid.Carton;
        const int Gold=0xffdb9b, Mint=0x9ee2c6, Red=0xff8f78;
        public const int Shift=38;
        static readonly string[] Tabs={"Phòng","Tủ gương   M","Tủ lavabo   L"};
        readonly int[] carton=new int[N];
        readonly string[] keys=new string[N];
        readonly Color32[][] ink=new Color32[N][];
        readonly List<int> order=new List<int>(N);
        readonly Dictionary<int,Rect> hits=new Dictionary<int,Rect>();
        readonly List<int> stacking=new List<int>(N);
        Color32[] bathInk;
        BathCanvas canvas;
        JObject data;
        int selected=-1,lit=-1,hover=-1;
        P press,offset,cursor;
        bool wasDown,moved;
        Key lastKey;
        float until;
        struct Plan
        {
            public int row,x;
            public Spot spot;
            public string error;
        }
        Plan pending;

        public static Vector3 World(P p)=>new Vector3(p.x-640,360-p.y,0)/128;
        static P Pixel(Vector3 p)=>new P(Mathf.RoundToInt(p.x*128)+640,360-Mathf.RoundToInt(p.y*128));
        static Rect Nav(int i)=>new Rect(408+i*157,18,148,40);
        static readonly Rect ResetButton=new Rect(960,19,103,38), TidyButton=new Rect(1074,19,168,38),
            CheckButton=new Rect(1011,628,173,42),Tray=new Rect(302,590,676,126),
            BackButton=new Rect(1106,118,132,38),PaperDoor=new Rect(847,182,82,92);

        void Initialize()
        {
            data=JObject.Parse(layout.text);
            Grid=new BathGrid(data,close);
            var cartons=new List<string>();
            foreach(var set in data["cartons"])foreach(var id in set)cartons.Add((string)id);
            for(int i=0;i<N;i++)
            {
                if(close[i])
                {
                    keys[i]=close[i].name.Substring(0,5);
                    carton[i]=cartons.IndexOf(keys[i]);
                    if(carton[i]<0)throw new InvalidOperationException("No carton for "+keys[i]);
                }
                ink[i]=props[i].texture.GetPixels32();
            }
            bathInk=tub.texture.GetPixels32();
            canvas=new BathCanvas(transform,roomCamera);
        }
        public GameObject BuildPreview()
        {
            Initialize();
            canvas.Begin();
            DrawRoom();
            canvas.End();
            return canvas.root.gameObject;
        }
        void Awake()
        {
            if(editPreview)editPreview.SetActive(false);
            Initialize();
            Reset(false);
        }

        void Reset(bool sorted)
        {
            Grid.Reset();
            if(sorted)
            {
                var sample=data["samples"][2];
                for(int i=0;i<N;i++)
                {
                    if(close[i])
                    {
                        var a=sample["assignments"][keys[i]];
                        Grid.row[i]=(int)a["row"];
                        Grid.slot[i]=(int)a["x"];
                    }
                    else
                    {
                        var p=sample["room"][(i+1).ToString()];
                        var z=Enum.Parse<Zone>((string)p["z"]);
                        Grid.spots[i]=new Spot(z,(int)p["u"],(int)p["v"],Grid.Surface(z).z);
                    }
                }
            }
            Checked=false;
            Switch(0);
        }

        void Switch(int view)
        {
            View=view;
            Message=null;
            selected=Held=hover=lit=-1;
            moved=false;
            Draw();
        }
        void Notify(string message,int highlight=-1)
        {
            Message=message;
            lit=highlight;
            until=Time.unscaledTime+2.4f;
        }

        void Inspect()
        {
            Checked=true;
            for(int i=12;i<=14;i++)
            {
                Zone z=Grid.spots[i].zone;
                if(z==Zone.Reserve||z==Zone.Paper||z==Zone.Tank)continue;
                Switch(0);
                Notify("Đưa giấy dự phòng lên két hoặc vào tủ trên bồn cầu.",i);
                return;
            }
            for(int i=0;i<N;i++)
                if(Grid.row[i]>0&&!Grid.Correct(i))
                {
                    Switch((Grid.row[i]+1)/2);
                    Notify("Sai tủ. Đưa món viền đỏ về khay rồi chuyển tủ.",i);
                    return;
                }
            Notify(Sorted==28?"Đã cất đúng cả 28 món.":"Còn "+(28-Sorted)+" món cần cất.");
        }

        public Rect BoxCell(int i)
        {
            bool left=carton[i]<16;
            int j=left?carton[i]:carton[i]-16,cols=left?4:3,w=252/cols;
            return new Rect((left?52:981)+j%cols*w,205+j/cols*75,w-5,70);
        }
        public Rect Bounds(int i)=>hits.TryGetValue(i,out var r)?r:default;
        void Register(int i,Rect r){hits[i]=r;stacking.Add(i);}
        public int Pick(P p,bool behind=false)
        {
            int result=-1;
            bool underBath=View==0&&p.x>=0&&p.x<1280&&p.y+Shift>=0&&p.y+Shift<720
                &&bathInk[(719-p.y-Shift)*1280+p.x].a>0;
            for(int n=stacking.Count-1;n>=0;n--)
            {
                int i=stacking[n];
                var r=hits[i];
                if(!r.Contains(p))continue;
                if(Grid.row[i]==Room)
                {
                    if(underBath&&Depth(i)<1400&&!behind)continue;
                    var tex=props[i].texture;
                    int x=(int)((p.x-r.x+.5f)*tex.width/r.width);
                    int y=tex.height-1-(int)((p.y-r.y+.5f)*tex.height/r.height);
                    if(x<0||x>=tex.width||y<0||y>=tex.height||ink[i][y*tex.width+x].a<64)continue;
                }
                if(behind&&i==BathGrid.Mat&&result>=0)continue;
                result=i;
                if(!behind||Grid.row[i]!=Room)break;
            }
            return result;
        }

        bool Projecting=>Held>=0&&moved&&pending.row==Room;
        Spot Position(int i)=>Projecting?Grid.Follow(i,Held,pending.spot):Grid.spots[i];
        int Depth(int i)
        {
            var p=Position(i);
            if(Projecting && (i==Held||BathGrid.Parent(p.zone)==Held))return i==Held?4000:4001;
            if(i==BathGrid.Mat)return 1;
            if(p.zone==Zone.Tray||p.zone==Zone.Seat)return 3000;
            if(p.zone==Zone.Rim||p.zone==Zone.Water)return 2000;
            return 100+p.u+p.v+p.z;
        }
        Rect PropRect(int i,Spot p)
        {
            var xy=Grid.Pivot(i,p);
            var sprite=props[i];
            return new Rect(xy.x-Mathf.RoundToInt(sprite.pivot.x),xy.y-Shift+Mathf.RoundToInt(sprite.pivot.y)-sprite.texture.height,
                sprite.texture.width,sprite.texture.height);
        }
        void DrawRoom()
        {
            var layer=new Rect(0,-Shift,1280,720);
            canvas.Image(layer,back);
            canvas.Image(new Rect(846,218-Shift,wall.texture.width,wall.texture.height),wall);
            if(Grid.paperOpen)
            {
                for(int i=0;i<12;i++)
                {
                    canvas.Fill(new Rect(854+4*i,233-Shift+i,4,33),0x603425);
                    canvas.Fill(new Rect(854+4*i,263-Shift+i,4,3),0xf3ac57);
                }
                canvas.Card(new Rect(905,245-Shift,19,43),0xcf7e41,0x743525);
                canvas.Fill(new Rect(911,251-Shift,6,30),Gold);
            }
            order.Clear();
            for(int i=0;i<N;i++)
            {
                if(i==Held&&moved){if(Projecting)order.Add(i);continue;}
                if(Grid.row[i]==Room&&(Grid.spots[i].zone!=Zone.Reserve||Grid.paperOpen))order.Add(i);
            }
            order.Sort((a,b)=>Depth(a)==Depth(b)?a.CompareTo(b):Depth(a).CompareTo(Depth(b)));
            bool bath=false;
            foreach(int i in order)
            {
                if(!bath&&Depth(i)>1400){canvas.Image(layer,tub);bath=true;}
                var p=Position(i);
                var r=PropRect(i,p);
                if(lit==i)canvas.Card(r,0x8f663b,Gold);
                if(Projecting&&i==Held)
                {
                    var f=Grid.Foot(i,p);
                    int a=f.width/2,b=f.height/2;
                    var center=p.Pixel-new P(0,Shift);
                    int color=pending.error==null?0x52ffac:0xff4b39;
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int u=-a;u<=a;u+=2)canvas.Fill(new Rect(center.x+u-b*s,center.y+(u+b*s)/2,3,2),color);
                        for(int v=-b;v<=b;v+=2)canvas.Fill(new Rect(center.x+a*s-v,center.y+(v+a*s)/2,3,2),color);
                    }
                }
                canvas.Image(r,props[i],Projecting&&i==Held?
                    (pending.error==null?new Color(.65f,1,.8f,.9f):new Color(1,.45f,.4f,.9f)):Color.white);
                Register(i,r);
            }
            if(!bath)canvas.Image(layer,tub);
            // Keep the locator visible even when the tub occludes the entire sprite.
            if(lit>=0&&hits.TryGetValue(lit,out var mark))
            {
                foreach(int sign in new[]{-1,1})
                {
                    float x=sign<0?mark.xMin-2:mark.xMax;
                    canvas.Fill(new Rect(x,mark.yMin,2,mark.height),Gold);
                    canvas.Fill(new Rect(sign<0?x:x-3,mark.yMin-2,5,2),Gold);
                    canvas.Fill(new Rect(sign<0?x:x-3,mark.yMax,5,2),Gold);
                }
            }
        }
        void Button(Rect r,string title,bool active=false)
        {
            canvas.Card(r,active?Gold:0x393748,active?0xc38350:0x565367);
            canvas.Label(r,title,15,active?0x442831:0xfff1dd);
        }
        void Boxes()
        {
            for(int side=0;side<2;side++)
            {
                int n=0,x=side==0?37:966;
                for(int i=0;i<N;i++)
                    if(close[i]&&Grid.row[i]<0&&(carton[i]<16)==(side==0))n++;
                if(n==0)continue;
                canvas.Card(new Rect(x,128,277,390),0x32313f,0x494756);
                canvas.Image(new Rect(x+15,139,52,42),box);
                canvas.Label(new Rect(x+65,140,169,27),side==0?"Thùng thứ nhất":"Thùng thứ hai",18);
                canvas.Label(new Rect(x+65,168,169,22),n+" món còn lại",14,Mint);
                for(int i=0;i<N;i++)
                {
                    if(!close[i]||(carton[i]<16)!=(side==0))continue;
                    var cell=BoxCell(i);
                    canvas.Card(cell,0x292835,0x413f50);
                    if(Grid.row[i]==Room)canvas.Label(cell,"Trong\nphòng",12,Gold);
                    if(Grid.row[i]!=Carton||i==Held&&moved)continue;
                    int w=Mathf.RoundToInt(close[i].texture.width*.6f),h=Mathf.RoundToInt(close[i].texture.height*.6f);
                    canvas.Image(new Rect((int)cell.center.x-w/2,(int)cell.center.y-h/2,w,h),close[i]);
                    Register(i,cell);
                }
            }
        }

        public void Draw()
        {
            canvas.Begin();
            hits.Clear();stacking.Clear();
            canvas.Label(new Rect(25,19,198,24),"MINT & WARM OAK",17,Gold);
            canvas.Label(new Rect(25,42,198,18),"PHÒNG TẮM    /    02",12,0xbbb9cc);
            for(int j=0;j<3;j++)Button(Nav(j),Tabs[j],View==j);
            Button(ResetButton,"Khui lại");
            Button(TidyButton,"Xem bản đã xếp");
            if(View==0){DrawRoom();Boxes();}
            else
            {
                canvas.Image(new Rect(0,0,1280,720),View==1?mirror:vanity);
                Button(BackButton,"Về phòng");
            }
            canvas.Card(Tray,0x44303b,0xa86241);
            for(int k=0;k<6;k++)
            {
                int x=BathGrid.TrayX(k);
                canvas.Card(new Rect(x-51,597,102,111),0x30474b,0x78614c);
                canvas.Fill(new Rect(x-45,702,90,2),0x537978);
                canvas.Label(new Rect(x-47,605,22,21),(k+1).ToString(),12,0x96b6ab);
            }
            Sorted=0;int stored=0,count=0;
            for(int i=0;i<N;i++)
            {
                int r=Grid.row[i];
                if(r<0)continue;
                if(Grid.Correct(i))Sorted++;
                if(r==0)count++;
                else if((r+1)/2!=View)continue;
                else stored++;
                if(Held==i&&moved)continue;
                var s=close[i];
                int x=r==0?BathGrid.TrayX(Grid.slot[i]):Grid.slot[i];
                int y=r==0?652-s.texture.height/2:BathGrid.Level(r)-s.texture.height+2;
                var rect=new Rect(x-s.texture.width/2,y,s.texture.width,s.texture.height);
                if(selected==i || lit==i || (Checked&&r>0&&!Grid.Correct(i)))
                    canvas.Card(rect,0x69483e,selected==i?Gold:Red);
                canvas.Image(rect,s);
                Register(i,rect);
            }
            if(View!=0)
            {
                canvas.Label(new Rect(240,451,800,32),View==1?"CHĂM SÓC CÁ NHÂN":"DỤNG CỤ VỆ SINH",16,Gold);
                canvas.Label(new Rect(240,480,800,28),stored+" món trong tủ   ·   "+
                    (View==1?"Mỹ phẩm và đồ dùng cá nhân":"Dụng cụ hai bên ống, chai cao ở tầng dưới"),16);
            }
            canvas.Label(new Rect(118,608,180,28),"KHAY CHUNG",15,Gold);
            canvas.Label(new Rect(118,641,180,30),count+" / 6",21,Mint);
            Button(CheckButton,"Kiểm tra   "+Sorted+"/28");
            string hint=View==0?"Bấm đồ trong thùng để nhặt. Kéo đồ trong phòng hoặc vào khay.":
                "Kéo lên kệ. Bấm món trên kệ để trả về khay. Esc để đóng.";
            if(Sorted==28)hint="Đã xếp đúng tủ cho cả 28 món.";
            if(hover>=0)hint=labels[hover]+(Grid.row[hover]==Room&&close[hover]?"    ·    Bấm để nhặt vào khay":"");
            if(selected>=0)hint=labels[selected]+"    ·    Chọn tủ và bấm lên kệ để đặt.";
            if(Message!=null)hint=Message;
            if(Held>=0&&moved)
            {
                hint=labels[Held]+"    ·    "+(pending.error??(Projecting?BathGrid.Labels[(int)pending.spot.zone]:
                    pending.row==0?"Khay chung":pending.row==Carton?"Trả về thùng":pending.row%2==1?"Kệ trên":"Kệ dưới"));
                if(!Projecting)
                {
                    var s=close[Held]?close[Held]:props[Held];
                    int x=pending.row>0?pending.x:cursor.x;
                    int y=pending.row>0?BathGrid.Level(pending.row):cursor.y+s.texture.height/2;
                    canvas.Fill(new Rect(x-s.texture.width/2,y-2,s.texture.width,3),pending.error==null?Mint:Red);
                    canvas.Image(new Rect(x-s.texture.width/2,y-s.texture.height+2,s.texture.width,s.texture.height),s);
                }
            }
            if(View==0)canvas.Fill(new Rect(317,568,646,22),0x282734);
            canvas.Label(new Rect(220,View==0?568:532,840,22),hint,14,moved&&pending.error!=null?Red:0xffefcf);
            canvas.End();
        }

        Plan Destination(int i,P p)
        {
            if(Tray.Contains(p))
                return new Plan { row=0,x=Mathf.Clamp(Mathf.RoundToInt((p.x-365)/110f),0,5),
                    error=!close[i]?"Món này dùng ngoài phòng":Grid.row[i]!=0&&Grid.Free()<0?"Khay đã đầy":null };
            if(View!=0)
            {
                if(p.y<102||p.y>436||p.x<340||p.x>940)return new Plan{error="Thả lên kệ hoặc khay"};
                int r=2*View-(p.y<BathGrid.Level(2*View-1)+14?1:0);
                int x=BathGrid.Snap(p.x);
                return new Plan{row=r,x=x,error=Grid.ShelfError(i,r,x)};
            }
            if(close[i]&&Grid.row[i]!=Room&&p.y>=128&&p.y<=518&&
                (carton[i]<16?p.x>=37&&p.x<314:p.x>=966&&p.x<1243))
                return new Plan{row=Carton};
            var status=Grid.Resolve(i,p+offset+new P(0,Shift),out var spot);
            return new Plan{row=Room,spot=spot,error=status==BathGrid.Result.Ready?null:
                status==BathGrid.Result.Blocked?"Vướng đồ khác":"Không đủ chỗ"};
        }

        void Apply(int i,Plan plan)
        {
            if(plan.error!=null){Notify(plan.error);return;}
            if(plan.row==Room)Grid.Commit(i,plan.spot);
            else if(plan.row==0)
            {
                if(!Grid.Collect(i,plan.x)){Notify("Khay đầy. Hãy cất bớt đồ vào tủ.");return;}
                Notify(labels[i]+"    ·    Đã vào khay");
            }
            else {Grid.row[i]=plan.row;Grid.slot[i]=plan.x;}
            selected=-1;
        }

        void Press(P p,bool behind)
        {
            Message=null;lit=hover=-1;
            for(int j=0;j<3;j++)if(Nav(j).Contains(p))
            {
                int keep=selected;Switch(j);selected=keep;return;
            }
            if(ResetButton.Contains(p)){Reset(false);return;}
            if(TidyButton.Contains(p)){Reset(true);return;}
            if(CheckButton.Contains(p)){Inspect();return;}
            if(View!=0&&BackButton.Contains(p)){Switch(0);return;}
            if(selected>=0&&View!=0&&p.y>=102&&p.y<436&&p.x>=340&&p.x<940)
            {
                Apply(selected,Destination(selected,p));return;
            }
            Held=Pick(p,behind);
            if(Held>=0)
            {
                press=p;
                offset=Grid.row[Held]==Room?Grid.Pivot(Held,Grid.spots[Held])-p-new P(0,Shift):P.zero;
                return;
            }
            selected=-1;
            if(View!=0)return;
            for(int i=0;i<N;i++)
                if(close[i]&&Grid.row[i]==Room&&BoxCell(i).Contains(p))
                {Notify("Bấm vào "+labels[i]+". Giữ Shift nếu bị che.",i);return;}
            if(PaperDoor.Contains(p))Grid.paperOpen=!Grid.paperOpen;
            else if(new Rect(750,136,96,110).Contains(p))Switch(1);
            else if(new Rect(685,284,109,104).Contains(p))Switch(2);
        }
        void Cancel()
        {
            Held=selected=hover=-1;
            moved=false;
            Message=null;
            Draw();
        }
        void OnApplicationFocus(bool focused){if(!focused&&Held>=0)Cancel();}
        void Update()
        {
            var mouse=Mouse.current;
            var kb=Keyboard.current;
            bool down=mouse!=null&&mouse.leftButton.isPressed;
            bool pressed=down&&!wasDown;
            wasDown=down;
            Key key=kb?.escapeKey.isPressed==true?Key.Escape:kb?.rKey.isPressed==true?Key.R:
                kb?.mKey.isPressed==true?Key.M:kb?.lKey.isPressed==true?Key.L:Key.None;
            bool typed=key!=lastKey;
            lastKey=key;
            if(typed&&key==Key.Escape)
            {
                if(Held>=0||selected>=0)Cancel();else Switch(0);
                return;
            }
            if(typed&&key==Key.R){Reset(false);return;}
            if(typed&&Held<0&&(key==Key.L||key==Key.M))
            {
                int next=key==Key.L?2:1, keep=selected;
                Switch(View==next?0:next);selected=keep;Draw();return;
            }
            bool dirty=false;
            if(Message!=null&&Time.unscaledTime>until){Message=null;lit=-1;dirty=true;}
            if(mouse==null||!roomCamera.pixelRect.Contains(mouse.position.ReadValue()))
            {
                if(!down&&Held>=0)Cancel();else if(dirty)Draw();
                return;
            }
            P p=Pixel(roomCamera.ScreenToWorldPoint(mouse.position.ReadValue()));
            if(pressed){Press(p,kb?.shiftKey.isPressed==true);dirty=true;}
            if(Held>=0)
            {
                moved|=(p-press).sqrMagnitude>=9;
                if(moved)pending=Destination(Held,p);
                if(!down)
                {
                    if(moved)Apply(Held,pending);
                    else if(Grid.row[Held]==0)selected=selected==Held?-1:Held;
                    else if(close[Held])Apply(Held,new Plan{row=0,x=-1});
                    else Notify(labels[Held]+"    ·    Kéo để di chuyển");
                    Held=-1;moved=false;
                }
                dirty=true;
            }
            else if(!pressed&&p!=cursor)
            {
                int i=Pick(p);
                if(i!=hover){hover=i;dirty=true;}
            }
            cursor=p;
            if(dirty)Draw();
        }
    }
}
