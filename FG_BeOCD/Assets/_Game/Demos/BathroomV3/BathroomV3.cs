using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using P=UnityEngine.Vector2Int;
using Zone=BeOCD.BathV2.BathGrid.Zone;
using Spot=BeOCD.BathV2.BathGrid.Spot;

using BeOCD.BathV2;
using BeOCD.Carry;
using BeOCD.DragDrop;

namespace BeOCD.BathV3
{
    public sealed class BathroomV3 : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset layout,setup;
        public Sprite[] props,close;
        public string[] ids,labels;
        public Sprite back,tub,mirror,vanity,wall;
        public GameObject editPreview;
        public BathGrid Grid {get;private set;}
        public int View {get;private set;}
        RoomDrag<int,Plan> drag;
        public int Held => drag!=null&&drag.Active?drag.Item:-1;
        public string Message {get;private set;}
        public int Sorted {get;private set;}
        public bool Checked {get;private set;}

        public CarryBasket Bag {get; private set;}
        public bool IsPortable(int i) => !fixedItems.Contains(ids[i]);
        public int Selected {get;private set;}=-1;
        public const int Shift=38;
        const int N=BathGrid.Count,Room=BathGrid.InRoom,ToMirror=5,ToVanity=6;
        const int Gold=0xffd394,Mint=0x9be3c8,Red=0xff9482;
        static readonly string[] Tabs={"Phòng","Tủ gương   M","Lavabo   L"};
        readonly HashSet<string> fixedItems=new HashSet<string>();
        readonly Color32[][] ink=new Color32[N][];
        readonly List<int> order=new List<int>(N);
        readonly Dictionary<int,Rect> hits=new Dictionary<int,Rect>();
        readonly List<int> stacking=new List<int>(N);
        Color32[] bathInk;
        BathCanvas canvas;
        JObject config;
        int lit=-1,hover=-1;
        P cursor;
        bool moved=>drag.Moving;
        Key lastKey;
        float until;
        struct Plan : IDropPlan
        {
            public bool Accepted=>error==null;
            public int row,x;
            public Spot spot;
            public string error;
        }
        Plan pending=>drag.Preview;

        public static Vector3 World(P p)=>new Vector3(p.x-640,360-p.y,0)/128;
        static P Pixel(Vector3 p)=>new P(Mathf.RoundToInt(p.x*128)+640,360-Mathf.RoundToInt(p.y*128));
        static Rect Nav(int i)=>new Rect(424+i*148,12,136,36);
        static readonly Rect ResetButton=new Rect(1139,16,112,34),
            GatherButton=new Rect(34,612,126,44), BagButton=new Rect(168,612,122,44),
            CheckButton=new Rect(1004,612,238,44), Tray=new Rect(302,590,676,126),
            PaperDoor=new Rect(847,182,82,92);

        // Follow the diagonal door faces, keeping the horizontal countertop accessible.
        static bool OnDoor(P p,int left,int top,int width,int height)
        {
            int dx=p.x-left,dy=p.y-top-dx/2;
            return dx>=0&&dx<width&&dy>=0&&dy<height;
        }
        static bool OnMirror(P p)=>OnDoor(p,750,140,85,66);
        static bool OnVanity(P p)=>OnDoor(p,686,275,106,62);

        void Initialize()
        {
            drag=new RoomDrag<int,Plan>(Pixel,Destination,Apply,TapItem,(i,plan)=>Notify(plan.error),itemName:i=>labels[i]);
            Bag=new CarryBasket();
            config=JObject.Parse(setup.text);
            // Keep V2's data unchanged. The contact patch is in room axes, not image pixels.
            var room=JObject.Parse(layout.text);
            for(int i=0;i<N;i++)
            {
                var spec=config["roomScale"][$"BTH_{i+1:D2}"];
                if(spec==null)continue;
                var model=room["models"][i];
                var size=spec["volume"];
                for(int k=0;k<3;k++)
                {
                    int span=(int)size[k];
                    if(span<=0||(k<2&&span%2!=0))throw new InvalidOperationException("Invalid volume "+ids[i]);
                    model[k]=k<2?span/2:span;
                }
            }
            Grid=new BathGrid(room,close);
            foreach(string id in config["fixedInRoom"])fixedItems.Add(id);
            for(int i=0;i<N;i++)ink[i]=props[i].texture.GetPixels32();
            bathInk=tub.texture.GetPixels32();
            canvas=new BathCanvas(transform,roomCamera);
            Restart();
        }

        public GameObject BuildPreview()
        {
            Initialize();
            return canvas.root.gameObject;
        }

        void Awake()
        {
            if(editPreview)editPreview.SetActive(false);
            Initialize();
        }

        void Restart()
        {
            Grid.Reset();
            Bag.Clear();
            for(int i=0;i<N;i++)
            {
                var entry=config["scatter"][ids[i]];
                if(entry==null && Grid.row[i]==Room)continue;
                if(entry==null)throw new InvalidOperationException("Missing location for "+ids[i]);
                var zone=Enum.Parse<Zone>((string)entry[0]);
                var p=new Spot(zone,(int)entry[1],(int)entry[2],Grid.Surface(zone).z);
                Grid.Commit(i,p);
            }
            Checked=false;
            Switch(0);
        }

        void Switch(int view, int selected=-1)
        {
            View=view;
            Selected=selected;
            Message=null;
            drag.Cancel();
            hover=lit=-1;
            if(view!=0)
            {
                Bag.SetCollecting(false);
                Bag.SetVisible(true);
            }
            Draw();
        }
        void Notify(string message,int highlight=-1)
        {
            Message=message;
            lit=highlight;
            until=Time.unscaledTime+RoomDrag<int,Plan>.CaptionSeconds;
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
            if(Bag.Count>0)
            {
                Bag.SetVisible(true);
                Notify("Giỏ còn "+Bag.Count+" món. Kéo ra phòng hoặc cất vào tủ.");
                return;
            }
            for(int i=0;i<N;i++)
                if(close[i]&&Grid.row[i]==Room)
                {
                    Switch(0);
                    Notify("Còn "+(28-Sorted)+" món cần cất. Thử gom "+labels[i]+".",i);
                    return;
                }
            Notify("Đã cất đủ 28 món và giấy dự phòng. Giỏ trống!");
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
                else if(Bag.Collecting&&hover==i&&!moved)
                    canvas.Card(r,0x394849,IsPortable(i)?Mint:Red);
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
            bool over=r.Contains(cursor);
            canvas.Card(r,active?Gold:over?0x454456:0x353441,active?0xc88952:over?Gold:0x575467);
            canvas.Label(r,title,15,active?0x472d26:0xfff1dd);
        }

        public void Draw()
        {
            canvas.Begin();
            hits.Clear();
            stacking.Clear();
            if(View==0)DrawRoom();
            else canvas.Image(new Rect(0,0,1280,720),View==1?mirror:vanity);
            canvas.Fill(new Rect(33,17,4,31),Mint);
            canvas.Label(new Rect(44,11,135,25),"PHÒNG TẮM",18,Gold);
            canvas.Label(new Rect(44,34,165,18),"MINT & WARM OAK    /    V3",11,Mint);
            for(int j=0;j<3;j++)Button(Nav(j),Tabs[j],View==j);
            Button(ResetButton,"Chơi lại");
            Button(GatherButton,Bag.Collecting?"G   Dừng gom":"G   Gom đồ",Bag.Collecting);
            Button(BagButton,"B   Giỏ  "+Bag.Count+"/"+Bag.Capacity,Bag.Visible);
            if(Bag.Visible)
            {
                canvas.Card(Tray,0x343340,0x766154);
                for(int k=0;k<Bag.Capacity;k++)
                {
                    int x=BathGrid.TrayX(k);
                    bool target=Held>=0&&moved&&pending.row==0&&pending.x==k;
                    canvas.Card(new Rect(x-51,597,102,111),0x30474b,target?Gold:0x577273);
                    canvas.Label(new Rect(x-48,600,20,20),(k+1).ToString(),11,0x99c9bf);
                }
            }

            Sorted=0;
            for(int i=0;i<N;i++)
            {
                int row=Grid.row[i];
                if(row==Room)continue;
                if(Grid.Correct(i))Sorted++;
                if(row==0?!Bag.Visible:(row+1)/2!=View)continue;
                if(Held==i&&moved)continue;
                var s=close[i]?close[i]:props[i];
                int x=row==0?BathGrid.TrayX(Bag.Find(ids[i])):Grid.slot[i];
                int y=row==0?652-s.texture.height/2:BathGrid.Level(row)-s.texture.height+2;
                var rect=new Rect(x-s.texture.width/2,y,s.texture.width,s.texture.height);
                if(Selected==i||(Checked&&row>0&&!Grid.Correct(i)))
                    canvas.Card(rect,0x69483e,Selected==i?Gold:Red);
                canvas.Image(rect,s);
                Register(i,row==0?new Rect(x-51,597,102,111):rect);
            }
            if(View!=0)
            {
                canvas.Label(new Rect(230,451,820,33),View==1?"MỸ PHẨM & CHĂM SÓC CÁ NHÂN":"DỤNG CỤ VỆ SINH",17,Gold);
                canvas.Label(new Rect(230,486,820,24),View==1?"Chọn kệ trên hoặc kệ dưới":"Chừa chỗ cho ống nước ở giữa kệ trên",14,Mint);
            }
            Button(CheckButton,"Kiểm tra    "+Sorted+" / 28");
            canvas.Fill(new Rect(1014,664,218,4),0x494758);
            canvas.Fill(new Rect(1014,664,(int)(218f*Sorted/28),4),Mint);
            string hint=View==0?"Kéo đồ để xếp   ·   Nhấn G rồi bấm từng món để gom vào giỏ":
                "Kéo từ giỏ lên kệ   ·   Bấm để lấy xuống   ·   Esc về phòng";
            if(Bag.Collecting)hint="Đang gom   ·   Bấm món muốn nhặt   ·   Shift để nhặt đồ bị che";
            else if(View==0&&Bag.Visible)hint="Kéo món ra sàn hoặc chọn tủ để cất đồ";
            if(hover>=0)
            {
                hint=labels[hover];
                if(Grid.row[hover]==Room&&Bag.Collecting)
                    hint+=IsPortable(hover)?"   ·   Bấm để gom":"   ·   Chỉ kéo trong phòng";
                else if(Grid.row[hover]==0)
                    hint+=close[hover]?(Grid.personal[hover]?"   ·   Tủ gương":"   ·   Tủ lavabo"):"   ·   Dùng ngoài phòng";
            }
            if(Selected>=0)hint=labels[Selected]+(View==0?"   ·   Chọn tủ hoặc kéo từ giỏ ra sàn":"   ·   Bấm lên kệ để đặt   ·   Esc để hủy");
            if(Message!=null)hint=Message;
            if(Held>=0&&moved)
            {
                int row=pending.row;
                hint=labels[Held]+"    ·    "+(pending.error??(Projecting?BathGrid.Labels[(int)pending.spot.zone]:
                    row==0?"Giỏ đồ":row==ToMirror?"Mở tủ gương":row==ToVanity?"Mở tủ lavabo":
                    row%2==1?"Kệ trên":"Kệ dưới"));
                if(!Projecting)
                {
                    var s=close[Held]?close[Held]:props[Held];
                    bool shelf=row>=1&&row<=4;
                    int x=shelf?pending.x:cursor.x;
                    int y=shelf?BathGrid.Level(row):cursor.y+s.texture.height/2;
                    canvas.Fill(new Rect(x-s.texture.width/2,y-2,s.texture.width,3),pending.error==null?Mint:Red);
                    canvas.Image(new Rect(x-s.texture.width/2,y-s.texture.height+2,s.texture.width,s.texture.height),s);
                }
            }
            if(View!=0&&Selected>=0&&Grid.row[Selected]==Room)
            {
                var icon=close[Selected];
                canvas.Image(new Rect(178-icon.texture.width/2,510-icon.texture.height/2,icon.texture.width,icon.texture.height),icon);
            }
            if(View==0&&hover>=0&&Grid.row[hover]==Room&&close[hover]&&!Bag.Collecting&&Held<0&&Message==null)
                hint=labels[hover]+"   ·   Kéo đến cánh tủ hoặc nhấn G để gom";
            if(drag.Active || Message!=null)hint=drag.Caption(!moved && drag.Active?null:hint);
            int hintY=Bag.Visible?568:620;
            if(Bag.Visible&&View==0)canvas.Fill(new Rect(306,574,668,16),0x282734);
            canvas.Label(new Rect(306,hintY,668,26),hint,15,moved&&pending.error!=null?Red:Bag.Collecting?Mint:0xffefcf);
            if(Bag.Collecting&&hover>=0&&Grid.row[hover]==Room&&!moved)
            {
                // A small pickup indicator follows the pointer without covering the item.
                int x=cursor.x+13,y=cursor.y+8;
                canvas.Card(new Rect(x,y,16,16),0x282734,IsPortable(hover)?Mint:Red);
                canvas.Fill(new Rect(x+4,y+7,8,2),IsPortable(hover)?Mint:Red);
                if(IsPortable(hover))canvas.Fill(new Rect(x+7,y+4,2,8),Mint);
            }
            canvas.End();
        }

        Plan Destination(int i,P p)
        {
            if(Bag.Visible&&Tray.Contains(p))
                return new Plan { row=0,x=Mathf.Clamp(Mathf.RoundToInt((p.x-365)/110f),0,Bag.Capacity-1),
                    error=!IsPortable(i)?"Vật lớn, chỉ kéo trong phòng":Grid.row[i]!=0&&Bag.Count>=Bag.Capacity?"Giỏ đầy":null };
            if(View!=0)
            {
                if(!close[i])return new Plan{error="Món này dùng ngoài phòng"};
                if(p.y<102||p.y>436||p.x<340||p.x>940)return new Plan{error="Thả lên kệ hoặc giỏ"};
                int r=2*View-(p.y<BathGrid.Level(2*View-1)+14?1:0);
                int x=BathGrid.Snap(p.x+drag.Offset.x);
                return new Plan{row=r,x=x,error=Grid.ShelfError(i,r,x)};
            }
            if(close[i]&&(OnMirror(p)||OnVanity(p)))
                return new Plan{row=OnMirror(p)?ToMirror:ToVanity};
            var status=Grid.Resolve(i,p+drag.Offset+new P(0,Shift),out var spot);
            return new Plan{row=Room,spot=spot,error=status==BathGrid.Result.Ready?null:
                status==BathGrid.Result.Blocked?"Vướng đồ khác":"Không đủ chỗ"};
        }

        void Collect(int i,int slot=-1)
        {
            if(!IsPortable(i)){Notify("Vật lớn, chỉ kéo trong phòng.");return;}
            if(!Bag.TryStore(ids[i],slot)){Notify("Giỏ đầy. Hãy cất bớt đồ.");return;}
            Grid.row[i]=0;
            Bag.SetVisible(true);
            Selected=hover=-1;
            Notify(labels[i]+"   ·   Đã cho vào giỏ");
        }

        void Apply(int i,Plan plan)
        {
            if(plan.row==0){Collect(i,plan.x);return;}
            // Opening a cabinet is a preview. Only the subsequent shelf click commits.
            if(plan.row==ToMirror||plan.row==ToVanity)
            {
                Switch(plan.row==ToMirror?1:2,i);
                return;
            }
            if(plan.row==Room)Grid.Commit(i,plan.spot);
            else {Grid.row[i]=plan.row;Grid.slot[i]=plan.x;}
            Bag.Remove(ids[i]);
            Selected=hover=-1;
        }

        void ToggleCollect()
        {
            if(View!=0)Switch(0);
            Selected=hover=lit=-1;
            Message=null;
            Bag.SetCollecting(!Bag.Collecting);
        }
        void ToggleBag()
        {
            Selected=hover=lit=-1;
            Message=null;
            Bag.SetVisible(!Bag.Visible);
        }
        void Navigate(int view)
        {
            int keep=view!=0&&Selected>=0&&close[Selected]?Selected:-1;
            Switch(view,keep);
        }
        void Press(P p,bool behind)
        {
            Message=null;lit=hover=-1;
            for(int j=0;j<3;j++)
                if(Nav(j).Contains(p)){Navigate(j);return;}
            if(ResetButton.Contains(p)){Restart();return;}
            if(CheckButton.Contains(p)){Inspect();return;}
            if(GatherButton.Contains(p)){ToggleCollect();return;}
            if(BagButton.Contains(p)){ToggleBag();return;}
            if(Selected>=0&&View!=0&&p.y>=102&&p.y<=436&&p.x>=340&&p.x<=940)
            {
                drag.Place(Selected,p);
                return;
            }
            int i=Pick(p,behind);
            if(i>=0)
            {
                P anchor=Grid.row[i]==Room?Grid.Pivot(i,Grid.spots[i])-new P(0,Shift):
                    Grid.row[i]>0?new P(Grid.slot[i],p.y):p;
                drag.Begin(i,anchor);
                return;
            }
            if(View==0)
            {
                if(OnMirror(p)){Navigate(1);return;}
                if(OnVanity(p)){Navigate(2);return;}
                if(PaperDoor.Contains(p))Grid.paperOpen=!Grid.paperOpen;
            }
            Selected=-1;
        }
        void TapItem(int i)
        {
            if(Grid.row[i]==0)
            {
                if(!close[i]&&View!=0)Notify("Bấm Phòng để đặt món này ra ngoài.");
                else Selected=Selected==i?-1:i;
            }
            else if(Grid.row[i]>0||Bag.Collecting)Collect(i);
            else Notify(labels[i]+(IsPortable(i)?"   ·   Kéo để xếp hoặc nhấn G để gom":"   ·   Kéo để di chuyển"));
        }
        void Cancel()
        {
            drag.Cancel();
            Selected=hover=lit=-1;
            Message=null;
            Draw();
        }
        void OnApplicationFocus(bool focused){if(!focused&&Held>=0)Cancel();}
        void OnDisable(){if(Held>=0)Cancel();}
        static bool OverButton(P p)=>ResetButton.Contains(p)||GatherButton.Contains(p)||BagButton.Contains(p)
            ||CheckButton.Contains(p)||Nav(0).Contains(p)||Nav(1).Contains(p)||Nav(2).Contains(p);
        void Update()
        {
            if(drag.Read(roomCamera)){Cancel();return;}
            var kb=Keyboard.current;
            Key key=kb?.gKey.isPressed==true?Key.G:
                kb?.bKey.isPressed==true?Key.B:kb?.mKey.isPressed==true?Key.M:kb?.lKey.isPressed==true?Key.L:Key.None;
            bool typed=key!=lastKey;
            lastKey=key;
            if(drag.EscapePressed)
            {
                if(Held>=0||Selected>=0)Cancel();
                else if(View!=0)Switch(0);
                else if(Bag.Visible){ToggleBag();Draw();}
                return;
            }
            if(typed&&Held<0&&key!=Key.None)
            {
                if(key==Key.G)ToggleCollect();
                else if(key==Key.B)ToggleBag();
                else
                {
                    int next=key==Key.L?2:1;
                    Navigate(View==next?0:next);
                }
                Draw();
                return;
            }
            bool dirty=false;
            if(Message!=null&&Time.unscaledTime>until){Message=null;lit=-1;dirty=true;}
            if(!drag.Inside){if(dirty)Draw();return;}
            P p=drag.Point;
            if(drag.Pressed){Press(p,drag.Shift);dirty=true;}
            if(drag.Active)dirty|=drag.Step();
            else if(!drag.Pressed&&p!=cursor)
            {
                int i=Pick(p);
                if(i!=hover||Bag.Collecting&&i>=0){hover=i;dirty=true;}
                if(OverButton(cursor)||OverButton(p))dirty=true;
            }
            cursor=p;
            if(dirty)Draw();
        }
    }
}
