using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using BeOCD.Carry;
using BeOCD.DragDrop;
using BeOCD.BathV2;
using P=UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset manifest;
        public Sprite[] props,close,tiles;
        public GameObject preview;
        public KitchenGrid Grid {get;private set;}
        public CarryBasket Bag {get;private set;}
        RoomDrag<int,Plan> drag;
        public int Held=>drag!=null&&drag.Active?drag.Item:-1;
        public int View => Grid.Open;
        public string Message {get;private set;}
        public int Selected {get;private set;}=-1;
        const int Light=0xffd391,Good=0xb5dfa6,Bad=0xff9376;
        static readonly Rect Gather=new Rect(32,616,86,52),Basket=new Rect(126,616,86,52),
            Reset=new Rect(1130,14,116,36),Panel=new Rect(1038,146,232,381),
            Detail=new Rect(16,119,566,448),Exit=new Rect(526,129,44,36);
        static Rect Slot(int j)=>new Rect(1049+(j%2)*108,192+j/2*108,102,102);
        static readonly string[] Titles={"","Bình và ly","Bát đĩa","Gia vị và màng bọc","Dụng cụ ăn","Dụng cụ nấu","Đồ vải và miếng lót","Dưới bồn rửa"};
        static readonly Surface[][] Zones={
            Array.Empty<Surface>(),new[]{Surface.CupsA,Surface.DishesA},new[]{Surface.CupsB,Surface.DishesB},
            new[]{Surface.PantryB,Surface.PantryA},new[]{Surface.Tray1,Surface.Tray2,Surface.Tray3,Surface.Tray4},
            new[]{Surface.Tray5,Surface.Tray6,Surface.Tray7},new[]{Surface.Tray8,Surface.Tray9,Surface.Tray10}};
        bool Focus=>View>0&&View<Zones.Length;
        int pressedDoor,hotDoor,dwell,lastItem=-1;
        P lastPick;
        float entered,focusTime=-1;
        float Shade=>Tracking?1f:Mathf.Clamp01((Time.unscaledTime-focusTime)/.14f);
        readonly Dictionary<string,int> index=new Dictionary<string,int>();
        readonly Dictionary<Sprite,Color32[]> pixels=new Dictionary<Sprite,Color32[]>();
        readonly List<(Rect rect,Sprite sprite,int id)> layers=new List<(Rect,Sprite,int)>();
        readonly Rect[] hits=new Rect[Count];
        readonly List<int> order=new List<int>();
        Rect[] tilesAt;
        BathCanvas ui;
        P cursor;
        P press=>drag.Origin;
        bool moving=>drag.Moving;
        int hover=-1;
        Key lastKey;
        float until;
        struct Plan : IDropPlan {
            public Spot p;
            public int slot,open;
            public string error;
            public bool Accepted=>error==null;
        }
        Plan plan=>drag.Preview;
        public static Vector3 World(P p)=>new Vector3(p.x-640,360-p.y,0)/128;
        static P Pixel(Vector3 w)=>new P(Mathf.RoundToInt(w.x*128)+640,360-Mathf.RoundToInt(w.y*128));
        void Awake(){if(preview)preview.SetActive(false);BuildPreview();}
        public GameObject BuildPreview()
        {
            var data=JObject.Parse(manifest.text);
            drag=new RoomDrag<int,Plan>(Pixel,Destination,Apply,TapItem,Reject,itemName:i=>Grid.labels[i]);
            Grid=new KitchenGrid(data);
            Bag=new CarryBasket();
            tilesAt=new Rect[tiles.Length];
            for(int i=0;i<tiles.Length;i++){
                var entry=data["tiles"][i];var p=entry["topLeft"];
                index[(string)entry["name"]]=i;
                tilesAt[i]=new Rect((int)p[0],(int)p[1],tiles[i].texture.width,tiles[i].texture.height);
            }
            foreach(var list in new[]{tiles,props,close})
                foreach(var sprite in list)if(sprite)pixels[sprite]=sprite.texture.GetPixels32();
            ui=new BathCanvas(transform,roomCamera);
            ui.root.gameObject.name="Kitchen • 1280 × 720";
            Draw();
            return ui.root.gameObject;
        }
        public Rect Bounds(int i)=>hits[i];
        void Tile(string name){
            int n=index[name];
            ui.Image(tilesAt[n],tiles[n]);
            layers.Add((tilesAt[n],tiles[n],-1));
        }
        bool Ink(Sprite s,Rect r,P p)
        {
            if(!r.Contains(p))return false;
            int w=s.texture.width,h=s.texture.height;
            int x=(int)((p.x-r.x+.5f)*w/r.width),y=h-1-(int)((p.y-r.y+.5f)*h/r.height);
            return x>=0&&x<w&&y>=0&&y<h&&pixels[s][y*w+x].a>=64;
        }
        bool On(string key,P p){int n=index[key];return Ink(tiles[n],tilesAt[n],p);}
        public int Pick(P p,bool behind=false)
        {
            int first=-1;
            for(int j=layers.Count-1;j>=0;j--){
                var a=layers[j];
                if(!a.rect.Contains(p))continue;
                if(!a.sprite)return a.id;
                if(!Ink(a.sprite,a.rect,p))continue;
                if(!behind)return a.id;
                if(a.id>=0)first=a.id;
            }
            return first;
        }
        Rect RoomRect(int i,Spot spot){
            var s=props[i];var xy=spot.Pixel;
            return new Rect(xy.x-Mathf.RoundToInt(s.pivot.x),xy.y+Mathf.RoundToInt(s.pivot.y)-s.texture.height,s.texture.width,s.texture.height);
        }
        void Register(int i,Rect r,Sprite s){
            hits[i]=r;layers.Add((r,s,i));
        }
        static int Depth(Spot p)=>p.z*1024+p.u+p.v;
        bool Hidden(int i)=>i==Held&&moving;
        void Items(Surface from,Surface to)
        {
            foreach(int i in order){
                var p=Grid.current[i];
                if(p.s<from||p.s>to)continue;
                if(p.rail>=0&&Cabinet(p.s)){
                    var rail=Grid.rails[p.rail];var xy=new Spot(p.s,rail.u,rail.v,p.z).Pixel;
                    ui.Image(new Rect(xy.x-22,xy.y-35,44,40),Art("iso"+Grid.fit[i]));continue;
                }
                var r=RoomRect(i,p);
                if(p.rail>=0){var rail=Grid.rails[p.rail];r=RoomRect(i,new Spot(p.s,rail.u,rail.v,p.z));}
                int half=Grid.size[i].x/2;
                ui.Image(new Rect(p.Pixel.x-half,p.Pixel.y-1,half*2,3),null,new Color(.18f,.09f,.12f,.23f));
                ui.Image(r,props[i],Bag.Collecting&&hover==i?new Color(1,.94f,.6f):Color.white);
                Register(i,r,props[i]);
            }
        }
        void Room(){
            Tile("Shell");Tile("WindowDoor");Tile("Fridge");Tile("Breakfast");
            Items(Surface.Breakfast,Surface.Breakfast);
            Tile("Kitchen");Tile(View==7?"SinkOpen":"SinkClosed");
            int tray=View>=4&&View<=6?View-3:0;
            Tile("Lower"+tray);
            if(tray>0){Items(Surface.Tray1,Surface.Tray10);Tile("Lip"+tray);}
            Items(Surface.Sink,Surface.Landing);
            Tile("Cubbies");
            Items(Surface.DishesA,Surface.DishesB);Items(Surface.PantryA,Surface.PantryA);
            Tile("Divider");
            Items(Surface.CupsA,Surface.CupsB);Items(Surface.PantryB,Surface.PantryB);
            Tile("Canopy");Items(Surface.Spices,Surface.SpicesTop);
            Tile("Upper"+(View<=3?View:0));
            Items(Surface.Floor,Surface.Floor);
            if(Grid.boxB){Tile("BoxB");Items(Surface.BoxB,Surface.BoxB);}
            if(Grid.boxA){Tile("BoxA");Items(Surface.BoxA,Surface.BoxA);}
            Tile("StoolLeft");Items(Surface.LeftSeat,Surface.LeftSeat);
            Tile("Table");Items(Surface.Table,Surface.Table);
            Tile("StoolRight");Items(Surface.RightSeat,Surface.RightSeat);
        }
        // The close views are projections of the same physical spots, never extra copies.
        public Rect Zone(Surface s){
            int owner=Owner(s),j=Array.IndexOf(Zones[owner],s);
            if(owner<4)return new Rect(36,182+184*j,526,174);
            if(owner==6)return j==0?new Rect(36,182,225,358):new Rect(271,182+184*(j-1),291,174);
            int step=owner==4?134:179;
            return new Rect(36+j*step,182,step-10,358);
        }
        public Rect DetailRect(int i,Spot p){
            if(p.rail>=0)return MountedRect(i,p);
            var a=Grid.areas[(int)p.s];var r=Zone(p.s);
            bool lane=Tray(p.s);
            float u=(float)(p.u-a.l)/(a.r-a.l),v=(float)(p.v-a.t)/(a.b-a.t);
            var tex=DetailArt(i).texture;
            float x=r.x+7+u*(r.width-14),y;
            float scale;
            if(lane){
                float sx=(r.width-14)/(a.r-a.l),sy=(r.height-34)/(a.b-a.t);
                scale=Mathf.Min((Grid.size[i].x*sx-2)/tex.width,(Grid.size[i].y*sy-2)/tex.height);
                y=r.y+26+v*(r.height-34)-(p.z-a.z);
            }else{
                // Front view with a shallow shelf depth cue, anchored on the support plane.
                float height=(r.height-48)/(a.roof-a.z);
                y=r.yMax-35+v*30-(p.z-a.z)*height;
                scale=Mathf.Min((Grid.size[i].x+2)*(r.width-14)/(a.r-a.l)/tex.width,
                    (Grid.size[i].z*height+10)/tex.height);
                if(!close[i])scale=Mathf.Min(3,scale);
                if(p.s==Surface.PantryB){
                    // The rolls are seen from above. Two legal rows are at least 8 units apart.
                    float step=(r.height-74)/20f;
                    y=r.y+68+(p.v-8)*step;
                    scale=Mathf.Min(scale,(step*8-2)/tex.height);
                }
            }
            int w=Mathf.RoundToInt(tex.width*scale),h=Mathf.RoundToInt(tex.height*scale);
            if(p.s==Surface.DishesB){
                w=Mathf.RoundToInt(Grid.size[i].x*5.5f);
                h=Mathf.RoundToInt(w*(i<8?.49f:.39f));
            }
            return new Rect(Mathf.Round(x-w/2f),Mathf.Round(y-(lane?h/2f:h)),w,h);
        }
        void Zoom(){
            ui.Image(new Rect(0,0,1280,720),null,new Color(.09f,.055f,.1f,.23f*Shade));
            if(FittedView){FittedPanel();return;}
            ui.Card(Detail,0x703c2b,0x402332);
            ui.Card(new Rect(20,123,558,440),0xc4743c,0xffca79);
            ui.Fill(new Rect(25,128,548,40),0x4a302c);
            ui.Label(new Rect(38,128,478,40),Titles[View],20,Light);
            Button(Exit,"×");
            layers.Add((Detail,null,-1));
            foreach(var s in Zones[View]){
                var r=Zone(s);
                string bg=s==Surface.PantryB?"Bin4":Cabinet(s)?"ShelfBack":View==5?"Bin2":s==Surface.Tray8?"Bin3":"Bin4";
                ui.Image(r,tiles[index[bg]]);
                ui.Label(new Rect(r.x,r.y+4,r.width,23),Grid.names[(int)s],14,0xffe4b1);
            }
            foreach(int i in order){
                var p=Grid.current[i];if(Owner(p.s)!=View)continue;
                var r=DetailRect(i,p);var s=DetailArt(i);
                ui.Image(new Rect(r.x+2,r.y+3,r.width,r.height),s,new Color(.15f,.06f,.08f,.36f));
                ui.Image(r,s,i==hover?new Color(1,.92f,.68f):Color.white);Register(i,r,s);
            }
        }
        void Button(Rect r,string t,bool on=false)
        {
            ui.Card(r,on?Light:r.Contains(cursor)?0x504957:0x393844,on?0xc88040:0x625a64);
            ui.Label(r,t,15,on?0x45261f:0xffefdc);
        }
        void DrawBag(){
            ui.Card(Panel,0x363440,0x796258);
            ui.Label(new Rect(1038,151,232,35),"GIỎ ĐỒ    "+Bag.Count+"/6",16,Light);
            for(int k=0;k<6;k++){
                var r=Slot(k);
                ui.Card(r,0x364948,moving&&!Tracking&&plan.slot==k&&plan.p.s==Surface.Basket?Light:0x698273);
                ui.Label(new Rect(r.x+2,r.y+2,18,18),(k+1).ToString(),12,Good);
                int i=Array.IndexOf(Grid.ids,Bag[k]);
                if(i<0||Hidden(i))continue;
                if(i==Selected)ui.Card(r,0x705449,Light);
                var s=Normal(i);
                ui.Image(IconRect(s,r),s);
                Register(i,r,null);
            }
        }
        void Ghost(int i,Spot p,bool ok)
        {
            Color tint=ok?new Color(.75f,1,.83f,.94f):new Color(1,.39f,.36f,.88f);
            if(Ceramic(Grid.fit[i])&&(plan.open!=0||p.s==Surface.Basket)){
                var s=Normal(i);
                float scale=86f/Mathf.Max(s.texture.width,s.texture.height);
                int w=Mathf.RoundToInt(s.texture.width*scale),h=Mathf.RoundToInt(s.texture.height*scale);
                ui.Image(new Rect(cursor.x-w/2,cursor.y-h/2,w,h),s,tint);return;
            }
            if(p.s==Surface.Basket||plan.open!=0){
                var t=props[i].texture;
                ui.Image(new Rect(cursor.x-t.width/2,cursor.y-t.height/2,t.width,t.height),props[i],tint);return;
            }
            RoomMarker(ui,i,p,ok);
            ui.Image(RoomRect(i,p),props[i],tint);
        }
        void RoomMarker(BathCanvas canvas,int i,Spot p,bool ok){
            int c=ok?0x54e9a7:0xff5549;
            int a=Grid.size[i].x/2,b=Grid.size[i].y/2;
            var center=p.Pixel;
            for(int sign=-1;sign<=1;sign+=2){
                for(int u=-a;u<=a;u+=2)canvas.Fill(new Rect(center.x+u-b*sign,center.y+(u+b*sign)/2,3,2),c);
                for(int v=-b;v<=b;v+=2)canvas.Fill(new Rect(center.x+a*sign-v,center.y+(v+a*sign)/2,3,2),c);
            }
        }
        public static P Handle(int n){
            if(n==7)return new Spot(Surface.Floor,116,64,46).Pixel;
            return n<4?new Spot(Surface.Floor,n==3?246:111+70*(n-1),34,185).Pixel:
                new Spot(Surface.Floor,246,64,74-27*(n-4)).Pixel;
        }
        int Door(P p){
            if(Focus&&(FittedView?FitArea:Detail).Contains(p))return 0;
            for(int n=1;n<=6;n++){
                var delta=p-Handle(n);
                if(Math.Abs(delta.x)<(n<3?35:n==3?30:29)&&Math.Abs(delta.y-delta.x*.5f)<(n<=3?31:13))return n;
            }
            if(View>=4&&View<=6&&On("Lip"+(View-3),p))return View;
            if(View>=1&&View<=3&&On("Upper"+View,p))return View;
            return On(View==7?"SinkOpen":"SinkClosed",p)?7:0;
        }
        void Highlight(int n){
            var p=Handle(n);
            int a=n<3?35:n==3?30:n==7?39:29,b=n<4?31:n==7?39:13;
            for(int k=-1;k<=1;k+=2){
                ui.Fill(new Rect(p.x+k*a,p.y+k*a/2-b,2,b*2),Light);
                for(int x=-a;x<a;x+=2)ui.Fill(new Rect(p.x+x,p.y+x/2+k*b,2,2),Light);
            }
        }
        public bool Sorted(int i){
            var s=Grid.current[i].s;
            if(s==Surface.Basket||s==Surface.BoxA||s==Surface.BoxB)return false;
            if(Owner(Grid.example[i].s)>0)return Owner(s)==Owner(Grid.example[i].s)&&Allowed(i,s);
            return s==Grid.example[i].s||Owner(s)>0&&Allowed(i,s);
        }
        void Controls(){
            Button(Reset,"Chơi lại");
            Button(Gather,"",Bag.Collecting);
            Button(Basket,"",Bag.Visible);
            int c=Bag.Collecting?0x422c29:Light;
            for(int k=0;k<3;k++){
                ui.Fill(new Rect(56+16*k,626,8,8),c);
                ui.Fill(new Rect(58+16*k,639,4,6),c);
                ui.Fill(new Rect(56+16*k,645,8,2),c);
                ui.Fill(new Rect(58+16*k,647,4,2),c);
            }
            ui.Fill(new Rect(54,653,44,4),c);
            c=Bag.Visible?0x422c29:Light;
            ui.Card(new Rect(137,636,33,20),0x785044,c);
            ui.Fill(new Rect(135,634,37,4),c);
            for(int k=0;k<9;k++)ui.Fill(new Rect(144+k,634-k,20-k*2,2),c);
            ui.Label(new Rect(171,622,36,42),Bag.Count+"/6",14,c);
        }
        public void Draw(){
            ui.Begin();layers.Clear();order.Clear();Array.Clear(hits,0,hits.Length);
            for(int i=0;i<Count;i++)if(!Hidden(i)&&Grid.Active(Grid.current[i].s))order.Add(i);
            order.Sort((a,b)=>Depth(Grid.current[a])==Depth(Grid.current[b])?a.CompareTo(b):Depth(Grid.current[a]).CompareTo(Depth(Grid.current[b])));
            Room();
            if(Focus)Zoom();
            if(Grid.Blocker>=0&&Message!=null&&Message.StartsWith("Bị chắn")){
                int blocked=Grid.Blocker;
                if(!Focus||!Detail.Overlaps(hits[blocked]))ui.Image(hits[blocked],props[blocked],new Color(1,.38f,.34f,.95f));
            }
            if(hotDoor>0)Highlight(hotDoor);
            ui.Fill(new Rect(34,14,4,34),Good);
            ui.Label(new Rect(45,10,134,26),"PHÒNG BẾP",18,Light);
            ui.Label(new Rect(46,35,134,14),"SỒI  &  XANH RÊU",11,Good);
            Controls();
            if(Bag.Visible){layers.Add((Panel,null,-1));DrawBag();}
            int done=0,total=0,loose=0;
            for(int i=0;i<Count;i++)if(Owner(Grid.initial[i].s)==0)loose++;
            for(int i=0;i<Count;i++)if(Sorted(i)){
                total++;if(Owner(Grid.initial[i].s)==0)done++;
            }
            ui.Label(new Rect(987,619,265,34),"Đúng nhóm   "+done+"/"+loose+"    ·    Tổng   "+total+"/"+Count,15,total==Count?Good:Light);
            ui.Fill(new Rect(1017,658,212,4),0x504958);ui.Fill(new Rect(1017,658,212*total/Count,4),Good);
            if(Tracking){ui.End();return;}
            if(dragLayer!=null){dragLayer.Begin();dragLayer.End();}
            string hint=Bag.Collecting?"Bấm từng món để gom vào giỏ":
                Focus?"Kéo vào đúng ngăn   ·   Bấm món trong ngăn để cho vào giỏ   ·   Bấm ngoài để đóng":
                "Bấm vào tủ hoặc ngăn kéo để mở   ·   Giữ và kéo món đồ để xếp";
            if(FittedView&&!Bag.Collecting)hint=View==2?"Bát và cốc ở trên   ·   Đĩa lớn bên trái, đĩa nhỏ bên phải":"Thìa   ·   Nĩa   ·   Đũa   ·   Dao ăn     |     Mỗi cột thìa và nĩa chứa hai chiếc";
            if(hover>=0)hint=Grid.labels[hover]+(Grid.Covered(hover)?"   ·   Nhấc món trên trước":"");
            if(Selected>=0)hint=Grid.labels[Selected]+"   ·   Bấm nơi muốn đặt hoặc bấm lại để hủy";
            if(hotDoor>0)hint=(View==hotDoor?"Đóng   ·   ":"Mở   ·   ")+Titles[hotDoor];
            if(Gather.Contains(cursor))hint=Bag.Collecting?"Dừng gom":"Gom đồ vào giỏ";
            if(Basket.Contains(cursor))hint=Bag.Visible?"Đóng giỏ":"Mở giỏ";
            if(Message!=null)hint=Message;
            if(moving){
                hint=DragHint();
                Ghost(Held,plan.p,plan.error==null);
            }
            if(drag.Active || Message!=null)hint=drag.Caption(!moving && drag.Active?null:hint);
            ui.Label(new Rect(200,675,880,30),hint,16,moving&&plan.error!=null?Bad:0xffead0);
            ui.End();
        }
        void Tell(string s){Message=s;until=Time.unscaledTime+RoomDrag<int,Plan>.CaptionSeconds;}
        void Cancel(){drag.Cancel();Selected=hover=turning=-1;Message=null;pressedDoor=dwell=0;}
        bool OpenDoor(int n){
            if(!Grid.Show(n)){Tell("Bị chắn bởi "+Grid.labels[Grid.Blocker]);return false;}
            large=false;
            cachedItem=-1;
            if(Focus){focusTime=Time.unscaledTime;Bag.SetCollecting(false);Bag.SetVisible(true);}
            hover=-1;return true;
        }
        void GatherMode(){Cancel();Bag.SetCollecting(!Bag.Collecting);}
        void BagMode(){Cancel();Bag.SetVisible(!Bag.Visible);}
        void Store(int i,int k=-1){
            if(!Portable(i)){Tell("Vật lớn, chỉ kéo trong phòng");return;}
            if(!Bag.TryStore(Grid.ids[i],k)){Tell("Giỏ đầy");return;}
            Grid.Commit(i,new Spot(Surface.Basket,0,0,0));Bag.SetVisible(true);
            Selected=hover=-1;Tell(Grid.labels[i]+"   ·   Đã cho vào giỏ");
        }
        Plan Destination(int i,P p){
            if(Bag.Visible&&Panel.Contains(p)){
                for(int k=0;k<6;k++)if(Slot(k).Contains(p)){
                    return new Plan{p=new Spot(Surface.Basket,0,0,0),slot=k,
                        error=!Portable(i)?"Vật lớn, chỉ kéo trong phòng":Bag.Count>=6&&Grid.current[i].s!=Surface.Basket?"Giỏ đầy":null};
                }
                return new Plan{open=-1,error="Thả vào ô giỏ"};
            }
            if(Focus&&(FittedView?FitArea:Detail).Contains(p)){
                return FittedView?FitTarget(i,p):StorageTarget(i,p);
            }
            int door=Door(p);
            if(door>0&&door<=6){
                if(Tracking&&door!=View){
                    foreach(var zone in Zones[door])if(Allowed(i,zone))return new Plan{open=door};
                    return new Plan{open=-1,error="Món này không thuộc "+Titles[door]};
                }
                return new Plan{open=door};
            }
            var spot=Grid.Resolve(i,p+drag.Offset);
            return new Plan{p=spot,error=Grid.Error(i,spot)};
        }
        void Reject(int i,Plan dest){Selected=-1;Tell(dest.error);}
        void Apply(int i,Plan dest){
            Selected=-1;
            if(dest.open>0){
                if(OpenDoor(dest.open))Selected=i;
                return;
            }
            if(dest.p.s==Surface.Basket){Store(i,dest.slot);return;}
            Grid.Commit(i,dest.p);
            Bag.Remove(Grid.ids[i]);hover=-1;
        }
        int NextItem(P p){
            if((lastPick-p).sqrMagnitude>9||lastItem<0)return PickTool(p);
            bool next=false;
            for(int j=layers.Count-1;j>=0;j--){
                var a=layers[j];if(!a.rect.Contains(p))continue;
                if(!a.sprite)break;
                if(a.id<0||!Ink(a.sprite,a.rect,p))continue;
                if(next&&a.id!=lastItem)return a.id;
                if(a.id==lastItem)next=true;
            }
            return PickTool(p);
        }
        void Press(P p){
            Message=null;hover=-1;cachedItem=-1;
            if(Gather.Contains(p)){GatherMode();return;}
            if(Basket.Contains(p)){BagMode();return;}
            if(Reset.Contains(p)){Cancel();Grid.Reset();Bag.Clear();Grid.Show(0);large=false;lastItem=-1;return;}
            if(FittedView&&Enlarge.Contains(p)){large=!large;return;}
            if(Focus&&(FittedView?CloseFit:Exit).Contains(p)){Cancel();OpenDoor(0);return;}
            int item=NextItem(p);
            if((item<0||Owner(Grid.current[item].s)>0)&&(pressedDoor=Door(p))>0)return;
            if(Selected>=0&&item==Selected){Cancel();return;}
            if(Selected>=0&&!(Bag.Visible&&Panel.Contains(p))){
                drag.Place(Selected,p);return;
            }
            Selected=-1;
            if(item>=0){
                if(Grid.Covered(item)){drag.Identify(item);Tell("Nhấc món trên cùng trước");return;}
                var source=Grid.current[item];
                drag.Begin(item,source.s==Surface.Basket||Owner(source.s)>0?p:source.Pixel);
                BeginGrip(item);
                return;
            }
            if(View!=0&&!(Focus&&(FittedView?FitArea:Detail).Contains(p))&&!(Bag.Visible&&Panel.Contains(p)))OpenDoor(0);
        }
        void TapItem(int i){
            if(Grid.current[i].s==Surface.Basket)Selected=i;
            else if(Bag.Collecting||Owner(Grid.current[i].s)>0)Store(i);
            else{lastItem=i;lastPick=press;Tell(Grid.labels[i]+"   ·   Kéo để di chuyển, bấm lại để chọn phía sau");}
        }
        void OnDisable(){if(Held>=0||pressedDoor!=0){Cancel();Draw();}}
        void OnApplicationFocus(bool focused){if(!focused&&Grid!=null){Cancel();Draw();}}
        void Update(){
            if(drag.Read(roomCamera)){Cancel();Draw();return;}
            var kb=Keyboard.current;
            bool down=drag.Down,pressed=drag.Pressed;
            Key key=kb?.gKey.isPressed==true?Key.G:
                kb?.bKey.isPressed==true?Key.B:Key.None;
            bool typed=lastKey!=key&&key!=Key.None;lastKey=key;
            if(drag.EscapePressed){
                if(pressedDoor!=0||Selected>=0)Cancel();
                else if(View!=0)OpenDoor(0);
                else if(Bag.Visible)BagMode();
                Draw();return;
            }
            if(typed&&Held<0){
                if(key==Key.G)GatherMode();else if(key==Key.B)BagMode();
                Draw();return;
            }
            bool dirty=!Tracking&&Focus&&Time.unscaledTime-focusTime<.22f;
            if(Message!=null&&Time.unscaledTime>until){Message=null;dirty=true;}
            if(!drag.Inside){
                if(!down&&pressedDoor!=0){Cancel();dirty=true;}
                if(dirty)Draw();return;
            }
            var p=drag.Point;
            bool changed=p!=cursor,tracking=Tracking;
            int previous=View;
            if(pressed){Press(p);dirty=true;}
            if(pressedDoor>0){
                if(drag.PassedThreshold)pressedDoor=0;
                else if(!down){
                    int n=pressedDoor;pressedDoor=0;
                    if(n==View){Cancel();OpenDoor(0);}else OpenDoor(n);
                    dirty=true;
                }
            }
            if(Held>=0){
                if(!down)lastItem=-1;
                bool refreshed=drag.Step();
                if(!down){turning=-1;dwell=0;}
                if(moving){
                    if(refreshed)UpdateTurn();
                    if(dwell!=plan.open){dwell=plan.open;entered=Time.unscaledTime;}
                    if(down&&dwell>0&&View!=dwell&&Time.unscaledTime-entered>.35f){
                        OpenDoor(dwell);entered=Time.unscaledTime;
                    }
                }
                dirty|=!tracking||!Tracking||previous!=View;
            }else if(!pressed&&p!=cursor){
                int i=PickTool(p);dirty=true;hover=i;
            }
            cursor=p;
            hotDoor=Tracking?0:Held>=0||Pick(p)<0?Door(p):0;
            if(dirty)Draw();
            if(Tracking&&(changed||dirty||TurnFrameChanged))DragFeedback();
        }
    }
}
