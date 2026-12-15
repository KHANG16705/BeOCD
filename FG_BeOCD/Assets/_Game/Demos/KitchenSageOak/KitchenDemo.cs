using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using BeOCD.Carry;
using BeOCD.BathV2;
using P=UnityEngine.Vector2Int;
using static BeOCD.Kitchen.KitchenGrid;

namespace BeOCD.Kitchen
{
    public sealed class KitchenDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset manifest;
        public Sprite[] props,close,tiles;
        public Sprite shelf,tray;
        public GameObject preview;
        public KitchenGrid Grid {get;private set;}
        public CarryBasket Bag {get;private set;}
        public int Held {get;private set;}=-1;
        public int View {get;private set;}
        public string Message {get;private set;}
        public int Selected {get;private set;}=-1;
        const int Light=0xffd391,Good=0xb5dfa6,Bad=0xff9376;
        static readonly Rect Gather=new Rect(32,628,124,42),Basket=new Rect(166,628,119,42),
            Reset=new Rect(1130,14,116,36),Panel=new Rect(1038,146,232,381),
            Detail=new Rect(204,94,840,486);
        static Rect Tab(int i)=>new Rect(278+i*148,12,140,38);
        static Rect Slot(int j)=>new Rect(1049+(j%2)*108,192+j/2*108,102,102);
        static readonly string[] Titles={"Phòng","Tủ bát   T","Khay kéo   K","Soi tủ bát","Soi khay"};
        readonly Dictionary<string,int> index=new Dictionary<string,int>();
        readonly Dictionary<Sprite,Color32[]> pixels=new Dictionary<Sprite,Color32[]>();
        readonly List<(Rect rect,Sprite sprite,int id)> layers=new List<(Rect,Sprite,int)>();
        readonly Rect[] hits=new Rect[Count];
        readonly List<int> order=new List<int>();
        Rect[] tilesAt;
        BathCanvas ui;
        P cursor,press,offset;
        bool moving,wasDown;
        int hover=-1;
        Key lastKey;
        float until;
        struct Plan {public Spot p;public int slot,open;public string error;}
        Plan plan;
        public static Vector3 World(P p)=>new Vector3(p.x-640,360-p.y,0)/128;
        static P Pixel(Vector3 w)=>new P(Mathf.RoundToInt(w.x*128)+640,360-Mathf.RoundToInt(w.y*128));
        void Awake(){if(preview)preview.SetActive(false);BuildPreview();}
        public GameObject BuildPreview()
        {
            var data=JObject.Parse(manifest.text);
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
                var r=RoomRect(i,p);
                int half=Grid.size[i].x/2;
                ui.Image(new Rect(p.Pixel.x-half,p.Pixel.y-1,half*2,3),null,new Color(.18f,.09f,.12f,.23f));
                ui.Image(r,props[i],Bag.Collecting&&hover==i?new Color(1,.94f,.6f):Color.white);
                Register(i,r,props[i]);
            }
        }
        void Room(){
            Tile("Shell");Tile("WindowDoor");Tile("Fridge");Tile("Breakfast");
            Items(Surface.Breakfast,Surface.Breakfast);
            Tile("Kitchen");Tile(Grid.sink?"SinkOpen":"SinkClosed");
            if(Grid.drawer){Tile("TrayOpen");Items(Surface.Tray1,Surface.Tray4);Tile("TrayLipOpen");}
            else Tile("TrayClosed");
            Items(Surface.Sink,Surface.Landing);
            Tile("Cubbies");
            if(Grid.cupboard){Items(Surface.DishesA,Surface.DishesB);Items(Surface.PantryA,Surface.PantryA);}
            Tile("Divider");
            if(Grid.cupboard){Items(Surface.CupsA,Surface.CupsB);Items(Surface.PantryB,Surface.PantryB);}
            Tile("Canopy");Items(Surface.Spices,Surface.SpicesTop);
            Tile(Grid.cupboard?"CupboardOpen":"CupboardClosed");
            Items(Surface.Floor,Surface.Floor);
            if(Grid.boxB){Tile("BoxB");Items(Surface.BoxB,Surface.BoxB);}
            if(Grid.boxA){Tile("BoxA");Items(Surface.BoxA,Surface.BoxA);}
            Tile("StoolLeft");Items(Surface.LeftSeat,Surface.LeftSeat);
            Tile("Table");Items(Surface.Table,Surface.Table);
            Tile("StoolRight");Items(Surface.RightSeat,Surface.RightSeat);
        }
        // The close views are projections of the same physical spots, never extra copies.
        static float ShelfX(Surface s)=>s==Surface.DishesA||s==Surface.CupsA?464:785;
        static float LaneX(Surface s)=>Detail.x+1.5f*(106+116*((int)s-(int)Surface.Tray1));
        Rect DetailRect(int i,Spot p){
            var a=Grid.areas[(int)p.s];var tex=(close[i]?close[i]:props[i]).texture;
            bool lane=Tray(p.s);
            float scale=lane?1.45f:close[i]?1.04f:2.5f;
            float x=lane?LaneX(p.s)+(p.u-(a.l+a.r)*.5f)*10:ShelfX(p.s)+(p.u-(a.l+a.r)*.5f)*4.45f;
            float y=lane?Detail.y+225+(p.v-88)*6:Detail.y+(p.s==Surface.DishesA||p.s==Surface.DishesB?414:204)
                +Mathf.Clamp((p.v-16)*.7f,-7,1)-(p.z-a.z)*4;
            int w=Mathf.RoundToInt(tex.width*scale),h=Mathf.RoundToInt(tex.height*scale);
            return new Rect(Mathf.Round(x-w/2f),Mathf.Round(y-(lane?h/2f:h)),w,h);
        }
        void Zoom(){
            ui.Image(Detail,View==1?shelf:tray);
            foreach(int i in order){
                var p=Grid.current[i];
                if(View==1?!Dish(p.s):!Tray(p.s))continue;
                var r=DetailRect(i,p);
                var s=close[i]?close[i]:props[i];ui.Image(r,s);Register(i,r,s);
            }
            if(View==2)for(int k=0;k<4;k++)ui.Label(new Rect(LaneX(Surface.Tray1+k)-75,93,150,32),Grid.names[(int)Surface.Tray1+k],16,Light);
            ui.Label(new Rect(220,560,804,36),View==1?"Bát và cốc ở trên   ·   Đặt đĩa nhỏ lên đĩa lớn":"Kéo dụng cụ vào đúng rãnh",17,Light);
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
                ui.Card(r,0x364948,moving&&plan.slot==k&&plan.p.s==Surface.Basket?Light:0x698273);
                ui.Label(new Rect(r.x+2,r.y+2,18,18),(k+1).ToString(),12,Good);
                int i=Array.IndexOf(Grid.ids,Bag[k]);
                if(i<0||Hidden(i))continue;
                if(i==Selected)ui.Card(r,0x705449,Light);
                var s=View>0&&close[i]?close[i]:props[i];
                float scale=Mathf.Min(2f,86f/Mathf.Max(s.texture.width,s.texture.height));
                int w=Mathf.RoundToInt(s.texture.width*scale),h=Mathf.RoundToInt(s.texture.height*scale);
                ui.Image(new Rect(r.center.x-w/2,r.center.y-h/2,w,h),s);
                Register(i,r,null);
            }
        }
        void Ghost(int i,Spot p,bool ok)
        {
            Color tint=ok?new Color(.75f,1,.83f,.94f):new Color(1,.39f,.36f,.88f);
            int c=ok?0x54e9a7:0xff5549;
            if(p.s==Surface.Basket||plan.open>0){
                var t=props[i].texture;
                ui.Image(new Rect(cursor.x-t.width/2,cursor.y-t.height/2,t.width,t.height),props[i],tint);return;
            }
            if(View>0){ui.Image(DetailRect(i,p),close[i]?close[i]:props[i],tint);return;}
            int a=Grid.size[i].x/2,b=Grid.size[i].y/2;
            var center=p.Pixel;
            for(int sign=-1;sign<=1;sign+=2){
                for(int u=-a;u<=a;u+=2)ui.Fill(new Rect(center.x+u-b*sign,center.y+(u+b*sign)/2,3,2),c);
                for(int v=-b;v<=b;v+=2)ui.Fill(new Rect(center.x+a*sign-v,center.y+(v+a*sign)/2,3,2),c);
            }
            ui.Image(RoomRect(i,p),props[i],tint);
        }
        public void Draw()
        {
            ui.Begin();layers.Clear();order.Clear();Array.Clear(hits,0,hits.Length);
            for(int i=0;i<Count;i++)if(!Hidden(i)&&Grid.Active(Grid.current[i].s))order.Add(i);
            order.Sort((a,b)=>Depth(Grid.current[a])==Depth(Grid.current[b])?a.CompareTo(b):Depth(Grid.current[a]).CompareTo(Depth(Grid.current[b])));
            if(View==0)Room();else Zoom();
            ui.Fill(new Rect(34,14,4,34),Good);
            ui.Label(new Rect(45,10,134,26),"PHÒNG BẾP",18,Light);
            ui.Label(new Rect(46,35,134,14),"SỒI  &  XANH RÊU",11,Good);
            for(int j=0;j<5;j++)Button(Tab(j),Titles[j],j==0?View==0:j==1?Grid.cupboard:j==2?Grid.drawer:View==j-2);
            Button(Reset,"Chơi lại");
            Button(Gather,Bag.Collecting?"G   Dừng gom":"G   Gom đồ",Bag.Collecting);
            Button(Basket,"B   Giỏ   "+Bag.Count+"/6",Bag.Visible);
            if(Bag.Visible)DrawBag();
            int done=0;
            for(int i=32;i<Count;i++)if(i<40?Dish(Grid.current[i].s):Tray(Grid.current[i].s))done++;
            ui.Label(new Rect(1000,624,246,32),"Bát đĩa & dụng cụ     "+done+" / 16",15,done==16?Good:Light);
            ui.Fill(new Rect(1017,658,212,4),0x504958);ui.Fill(new Rect(1017,658,212*done/16,4),Good);
            string hint=Bag.Collecting?"Bấm từng món để gom   ·   Shift để chọn món bị che":
                View==0?"Kéo để xếp   ·   G để gom   ·   B mở giỏ   ·   T mở tủ   ·   K kéo khay":
                "Kéo từ giỏ hoặc bấm món để lấy xuống   ·   Esc về phòng";
            if(hover>=0)hint=Grid.labels[hover]+(Grid.Covered(hover)?"   ·   Nhấc đĩa trên trước":Bag.Collecting&&!Portable(hover)?"   ·   Vật lớn, chỉ kéo trong phòng":"");
            if(Selected>=0)hint=Grid.labels[Selected]+"   ·   Bấm nơi muốn đặt hoặc Esc để hủy";
            if(Message!=null)hint=Message;
            if(moving){
                hint=Grid.labels[Held]+"   ·   "+(plan.error??(plan.open>0?"Chọn vị trí trong tủ":plan.p.s==Surface.Basket?"Giỏ đồ":Grid.names[(int)plan.p.s]));
                Ghost(Held,plan.p,plan.error==null);
            }
            ui.Label(new Rect(260,675,760,30),hint,16,moving&&plan.error!=null?Bad:0xffead0);
            ui.End();
        }
        void Tell(string s){Message=s;until=Time.unscaledTime+2.1f;}
        void Cancel(){Held=Selected=hover=-1;moving=false;Message=null;}
        void ZoomTo(int v,int chosen=-1){
            Cancel();
            if(v!=0){
                if(!(v==1?Grid.cupboard:Grid.drawer)&&!Grid.Toggle(v)){Tell("Có đồ chắn cửa");return;}
                Bag.SetCollecting(false);Bag.SetVisible(true);
            }
            View=v;Selected=chosen;
        }
        void Toggle(int n){
            Cancel();View=0;
            if(!Grid.Toggle(n))Tell("Dời món chắn cửa trước");
        }
        void GatherMode(){Cancel();View=0;Bag.SetCollecting(!Bag.Collecting);}
        void BagMode(){Cancel();Bag.SetVisible(!Bag.Visible);}
        void Store(int i,int k=-1){
            if(!Portable(i)){Tell("Vật lớn, chỉ kéo trong phòng");return;}
            if(!Bag.TryStore(Grid.ids[i],k)){Tell("Giỏ đầy");return;}
            Grid.Commit(i,new Spot(Surface.Basket,0,0,0));Bag.SetVisible(true);
            Selected=hover=-1;Tell(Grid.labels[i]+"   ·   Đã cho vào giỏ");
        }
        Spot DetailTarget(int i,P p){
            Surface s;
            if(View==1){
                s=p.y<Detail.y+225?Surface.CupsA:Surface.DishesA;
                if(p.x>Detail.center.x)s++;
            }else s=Surface.Tray1+Mathf.Clamp(Mathf.RoundToInt((p.x-LaneX(Surface.Tray1))/174),0,3);
            var a=Grid.areas[(int)s];
            // Keep free placement along both physical axes. Favor the nearest legal grid point.
            int best=int.MaxValue;Spot target=default;
            int halfU=Grid.size[i].x/2,halfV=Grid.size[i].y/2;
            for(int u=(a.l+halfU+3)/4*4;u<=a.r-halfU;u+=4)
            for(int v=(a.t+halfV+3)/4*4;v<=a.b-halfV;v+=4){
                var q=Grid.Place(i,s,u,v);
                var r=DetailRect(i,q);
                int score=Mathf.RoundToInt((r.center-(Vector2)p).sqrMagnitude);
                if(Grid.Error(i,q)!=null)score+=Tray(s)?12000:2600;
                // Leave a column for the wider ladle, even when the knife is dropped in the middle.
                if(s==Surface.Tray4&&i==46&&u!=260)score+=4000;
                if(s==Surface.Tray4&&i==47&&u!=268)score+=4000;
                if(score<best){target=q;best=score;}
            }
            return best==int.MaxValue?new Spot(s,0,0,0):target;
        }
        Plan Destination(int i,P p){
            if(Bag.Visible&&Panel.Contains(p)){
                int k=0;for(int j=0;j<6;j++)if(Slot(j).Contains(p))k=j;
                return new Plan{p=new Spot(Surface.Basket,0,0,0),slot=k,
                    error=!Portable(i)?"Vật lớn, chỉ kéo trong phòng":Bag.Count>=6&&Grid.current[i].s!=Surface.Basket?"Giỏ đầy":null};
            }
            if(View!=0){
                var q=DetailTarget(i,p);
                bool inside=new Rect(308,129,633,388).Contains(p);
                if(View==2)inside=new Rect(275,174,700,297).Contains(p);
                return new Plan{p=q,error=inside?Grid.Error(i,q):"Thả vào ngăn hoặc giỏ"};
            }
            if(!Grid.cupboard&&On("CupboardClosed",p)&&Allowed(i,Surface.DishesA))
                return new Plan{open=1};
            if(!Grid.drawer&&On("TrayClosed",p)&&i>=40)return new Plan{open=2};
            var spot=Grid.Resolve(i,p+offset);
            return new Plan{p=spot,error=Grid.Error(i,spot)};
        }
        void Apply(int i,Plan dest){
            if(dest.error!=null){Tell(dest.error);return;}
            if(dest.open>0){ZoomTo(dest.open,i);return;}
            if(dest.p.s==Surface.Basket){Store(i,dest.slot);return;}
            Grid.Commit(i,dest.p);
            Bag.Remove(Grid.ids[i]);Selected=hover=-1;
        }
        void Press(P p,bool behind){
            Message=null;hover=-1;
            for(int j=0;j<5;j++)if(Tab(j).Contains(p)){
                if(j==0)ZoomTo(0);
                else if(j<3)Toggle(j);
                else ZoomTo(View==j-2?0:j-2,Selected);
                return;
            }
            if(Gather.Contains(p)){GatherMode();return;}
            if(Basket.Contains(p)){BagMode();return;}
            if(Reset.Contains(p)){Cancel();Grid.Reset();Bag.Clear();View=0;return;}
            if(Selected>=0&&Bag.Visible&&Panel.Contains(p)&&Pick(p)!=Selected)Selected=-1;
            if(Selected>=0&&!(Bag.Visible&&Panel.Contains(p))){
                offset=P.zero;Apply(Selected,Destination(Selected,p));return;
            }
            int item=Pick(p,behind);
            if(item>=0){
                if(Grid.Covered(item)){Tell("Nhấc đĩa trên cùng trước");return;}
                Held=item;press=p;
                offset=Grid.current[item].s==Surface.Basket||View!=0?P.zero:Grid.current[item].Pixel-p;
                return;
            }
            Selected=-1;
            if(View!=0)return;
            if(On(Grid.cupboard?"CupboardOpen":"CupboardClosed",p))Toggle(1);
            else if(On(Grid.drawer?"TrayLipOpen":"TrayClosed",p))Toggle(2);
            else if(On(Grid.sink?"SinkOpen":"SinkClosed",p))Toggle(3);
        }
        void Release(){
            int i=Held;Held=-1;
            if(moving)Apply(i,plan);
            else if(Grid.current[i].s==Surface.Basket)Selected=Selected==i?-1:i;
            else if(Bag.Collecting||View!=0)Store(i);
            else Tell(Grid.labels[i]+"   ·   Giữ và kéo để di chuyển");
            moving=false;
        }
        void OnApplicationFocus(bool focused){if(!focused&&Held>=0){Cancel();Draw();}}
        void Update(){
            var mouse=Mouse.current;var kb=Keyboard.current;
            bool down=mouse!=null&&mouse.leftButton.isPressed;
            bool pressed=down&&!wasDown;wasDown=down;
            Key key=kb?.escapeKey.isPressed==true?Key.Escape:kb?.gKey.isPressed==true?Key.G:
                kb?.bKey.isPressed==true?Key.B:kb?.tKey.isPressed==true?Key.T:kb?.kKey.isPressed==true?Key.K:Key.None;
            bool typed=lastKey!=key&&key!=Key.None;lastKey=key;
            if(typed&&key==Key.Escape){
                if(Held>=0||Selected>=0)Cancel();
                else if(View!=0)ZoomTo(0);
                else if(Bag.Visible)BagMode();
                Draw();return;
            }
            if(typed&&Held<0){
                if(key==Key.G)GatherMode();
                if(key==Key.B)BagMode();
                if(key==Key.T)Toggle(1);
                if(key==Key.K)Toggle(2);
                Draw();return;
            }
            bool dirty=false;
            if(Message!=null&&Time.unscaledTime>until){Message=null;dirty=true;}
            if(mouse==null||!roomCamera.pixelRect.Contains(mouse.position.ReadValue())){
                if(!down&&Held>=0){Cancel();dirty=true;}
                if(dirty)Draw();return;
            }
            var p=Pixel(roomCamera.ScreenToWorldPoint(mouse.position.ReadValue()));
            if(pressed){Press(p,kb?.shiftKey.isPressed==true);dirty=true;}
            if(Held>=0){
                moving|=(p-press).sqrMagnitude>=9;
                if(moving)plan=Destination(Held,p);
                if(!down)Release();
                dirty=true;
            }else if(!pressed&&p!=cursor){
                int i=Pick(p,kb?.shiftKey.isPressed==true);
                dirty|=i!=hover||cursor.y<60||p.y<60||cursor.y>620||p.y>620;
                hover=i;
            }
            cursor=p;
            if(dirty)Draw();
        }
    }
}
