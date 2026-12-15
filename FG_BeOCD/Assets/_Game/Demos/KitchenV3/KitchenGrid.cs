using System;
using Newtonsoft.Json.Linq;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.KitchenV3
{
    public enum Surface
    {
        Floor, Breakfast, Sink, Prep, Cook, Landing, Table, LeftSeat, RightSeat,
        DishesA, DishesB, CupsA, CupsB, PantryA, PantryB, Spices, SpicesTop,
        Tray1, Tray2, Tray3, Tray4, Tray5, Tray6, Tray7, Tray8, Tray9, Tray10, BoxA, BoxB, Basket
    }

    public readonly struct Spot
    {
        public readonly Surface s;
        public readonly int u,v,z,rail;
        public Spot(Surface s,int u,int v,int z,int rail=-1){this.rail=rail;this.s=s;this.u=u;this.v=v;this.z=z;}
        public P Pixel => new P(608+u-v,302+(u+v)/2-z);
        public override string ToString() => $"{s} {u},{v},{z} [{rail}]";
    }

    public sealed class KitchenGrid
    {
        public const int Count=82;
        public readonly struct Area
        {
            public readonly int l,t,r,b,z,roof;
            public Area(int l,int t,int r,int b,int z=0,int roof=1000)
            {this.l=l;this.t=t;this.r=r;this.b=b;this.z=z;this.roof=roof;}
            public bool Intersects(Area a) => l<a.r && r>a.l && t<a.b && b>a.t && z<a.roof && roof>a.z;
            public bool Inside(Area a)=>l>=a.l&&r<=a.r&&t>=a.t&&b<=a.b&&z>=a.z&&roof<=a.roof;
        }
        public readonly Spot[] current=new Spot[Count], initial=new Spot[Count], example=new Spot[Count];
        public readonly string[] ids=new string[Count], labels=new string[Count];
        public readonly Vector3Int[] size=new Vector3Int[Count];
        public readonly Area[] areas=new Area[(int)Surface.Basket];
        public readonly string[] names={"Sàn","Quầy sáng","Bồn rửa","Sơ chế","Bếp từ","Quầy cạnh bếp","Bàn ăn","Ghế trái","Ghế phải",
            "Bình và hũ","Đĩa","Ly","Bát và cốc","Dầu và gia vị","Cuộn bọc","Kệ gia vị","Kệ trên",
            "Muỗng","Nĩa","Đũa","Dao","Phới","Muỗng và vá","Kẹp và vá thủng","Găng lò","Khăn","Miếng lót","Khay gỗ","Khay gỗ"};
        public int Open {get;private set;}
        public int Blocker {get;private set;}=-1;
        public bool boxA=true,boxB=true;
        static readonly Area[] Fixed={
            new Area(4,0,72,68),new Area(76,0,384,64),new Area(0,100,60,228),
            new Area(160,176,280,248),new Area(116,192,156,232),new Area(284,192,324,232)};
        static Spot Read(JToken p)=>new Spot(Enum.Parse<Surface>((string)p["surface"]),(int)p["uv"][0],(int)p["uv"][1],(int)p["baseZ"],(int?)p["slot"]??-1);
        // Each rail belongs to a 4-unit grid anchor. Fine channels can share an anchor.
        // Actual contacts use the machined channel edges, never the projected sprite bounds.
        public sealed class Rail {
            public Surface surface;
            public string kind;
            public int u,v,w,d,z,x,y,step,depth;
            public Spot At(int level=0)=>new Spot(surface,(u+2)/4*4,(v+2)/4*4,z+3*level,id);
            public int id;
        }
        public readonly Rail[] rails;
        public readonly string[] fit=new string[Count];
        public static bool Fitted(Surface s)=>Owner(s)==2||Owner(s)==4;
        public bool Matches(int i,Rail r)=>r.kind=="bowl"?fit[i]=="green"||fit[i]=="blue":fit[i]==r.kind;
        public int Occupant(int n,int level,int skip=-1){
            for(int j=0;j<Count;j++)
                if(j!=skip&&current[j].rail==n&&current[j].z==rails[n].z+level*3)return j;
            return -1;
        }
        public Spot Fit(int i,int n){
            var r=rails[n];
            return r.At(r.depth==2&&Occupant(n,0,i)>=0?1:0);
        }
        public KitchenGrid(JObject data)
        {
            rails=data["slots"].ToObject<Rail[]>();
            for(int n=0;n<rails.Length;n++)rails[n].id=n;
            for(int k=0;k<areas.Length;k++){
                var a=data["surfaces"][((Surface)k).ToString()];
                areas[k]=new Area((int)a[0],(int)a[1],(int)a[2],(int)a[3],(int)a[4],a is JArray arr&&arr.Count>5?(int)a[5]:1000);
            }
            for(int i=0;i<Count;i++){
                var m=data["items"][i];
                fit[i]=(string)m["fit"]; ids[i]=(string)m["id"]; labels[i]=(string)m["name"];
                var a=m["volume"]; size[i]=new Vector3Int((int)a[0],(int)a[1],(int)a[2]);
                initial[i]=Read(m["before"]); example[i]=Read(m["after"]);
            }
            Reset();
        }
        public void Reset(){
            Array.Copy(initial,current,Count);
            Open=0;Blocker=-1;
            boxA=boxB=true;
        }
        public static bool Cabinet(Surface s)=>s>=Surface.DishesA&&s<=Surface.PantryB;
        public static bool Tray(Surface s)=>s>=Surface.Tray1&&s<=Surface.Tray10;
        public static int Owner(Surface s)
        {
            if(s==Surface.DishesA||s==Surface.CupsA)return 1;
            if(s==Surface.DishesB||s==Surface.CupsB)return 2;
            if(s==Surface.PantryA||s==Surface.PantryB)return 3;
            return !Tray(s)?0:s<=Surface.Tray4?4:s<=Surface.Tray7?5:6;
        }
        static int Stack(int i){
            if(i==6||i==7||i>=32&&i<=35||i>=60&&i<=63||i==80||i==81)return 1;
            if(i==8||i==9||i==36||i==37||i==64||i==65)return 2;
            return i==29||i==58?3:0;
        }
        public static bool Portable(int i)=>i!=0&&i!=18&&i!=20&&i!=28;
        public static bool Allowed(int i,Surface s)
        {
            switch(s){
                case Surface.Basket:return Portable(i);
                case Surface.Floor:return true;
                case Surface.Cook:return i==4||i==5;
                case Surface.DishesA:return i==22||i==21||i==26||i==25||i==16||i==17;
                case Surface.CupsA:return i>=10&&i<=12||i==21||i==38||i==39;
                case Surface.DishesB:return Stack(i)==1;
                case Surface.CupsB:return Stack(i)==2||i==38||i==39||i==10||i==11;
                case Surface.PantryA:return i==13||i==24||i==25||i==27||i==53||i==17;
                case Surface.PantryB:return i==48||i==52;
                case Surface.Spices:case Surface.SpicesTop:return i==30||i==24||i==25||i==27||i==17||i==53;
                case Surface.Tray1:return i==40||i==41||i>=66&&i<=69;
                case Surface.Tray2:return i==42||i==43||i>=70&&i<=73;
                case Surface.Tray3:return i==44||i==45||i>=74&&i<=77;
                case Surface.Tray4:return i==46||i==78||i==79;
                case Surface.Tray5:return i==49||i==56;
                case Surface.Tray6:return i==47||i==50;
                case Surface.Tray7:return i==54||i==55;
                case Surface.Tray8:return i==51;
                case Surface.Tray9:return Stack(i)==3;
                case Surface.Tray10:return i==57||i==59;
                default:return i!=18;
            }
        }
        public bool Active(Surface s)=>Owner(s)>0?Open==Owner(s):s==Surface.BoxA?boxA:s==Surface.BoxB?boxB:s!=Surface.Basket;
        public Area Body(int i,Spot p){
            if(p.rail>=0){
                var r=rails[p.rail];
                int h=r.surface==Surface.DishesB?r.d:size[i].z;
                return new Area(r.u-r.w/2,r.v-r.d/2,r.u-r.w/2+r.w,r.v-r.d/2+r.d,p.z,p.z+h);
            }
            var v=size[i];
            return new Area(p.u-v.x/2,p.v-v.y/2,p.u+v.x/2,p.v+v.y/2,p.z,p.z+v.z);
        }
        // The pan's elevated handle is a separate solid, never part of its contact patch.
        static Area Handle(Spot p)=>new Area(p.u-3,p.v-29,p.u+3,p.v-13,p.z+4,p.z+8);
        public bool Collides(int i,Spot a,int j,Spot b)
        {
            if(a.s==Surface.Basket||b.s==Surface.Basket)return false;
            // A closed tray occupies the inside of the base unit, not the aisle.
            if(Tray(a.s)!=Tray(b.s)&&(!Active(a.s)||!Active(b.s)))return false;
            var x=Body(i,a);var y=Body(j,b);
            return x.Intersects(y)||i==5&&Handle(a).Intersects(y)||j==5&&x.Intersects(Handle(b));
        }
        public bool Covered(int i){
            var p=current[i];
            if(p.rail>=0)return p.z==rails[p.rail].z&&Occupant(p.rail,1)>=0;
            if(Stack(i)==0||p.s==Surface.Basket)return false;
            for(int j=0;j<Count;j++){
                var q=current[j];
                if(p.s==q.s&&p.u==q.u&&p.v==q.v&&q.z>p.z)return true;
            }
            return false;
        }
        public static int Snap(float f)=>Mathf.RoundToInt(f/4f)*4;
        public static P Axes(P p,int z){
            float x=(p.x-608)*.5f,y=p.y-302+z;
            return new P(Snap(y+x),Snap(y-x));
        }
        public Spot Place(int i,Surface s,int u,int v)
        {
            int z=areas[(int)s].z;
            if(Stack(i)>0)for(int j=0;j<Count;j++){
                var t=current[j];
                if(i!=j&&Stack(i)==Stack(j)&&t.s==s&&t.u==u&&t.v==v&&size[j].x>=size[i].x)
                    z=Math.Max(z,t.z+size[j].z);
            }
            return new Spot(s,u,v,z);
        }
        // Swept envelope of one mechanism, including the full extension of the drawer.
        static Area Sweep(int n){
            if(n<=3){int u=76+(n-1)*70;return new Area(u,32,u+(n==3?60:70),68,155,218);}
            if(n==7)return new Area(77,64,155,102,7,87);
            int z=61-(n-4)*27;
            return new Area(217,64,275,113,z,z+25);
        }
        static bool Obstructs(int n,int i,Spot p,Area body){
            if(n==0||p.s==Surface.Basket||Owner(p.s)>0)return false;
            var a=Sweep(n);
            return body.Intersects(a)||i==5&&Handle(p).Intersects(a);
        }
        public bool Show(int n){
            if(n<0||n>7)throw new ArgumentOutOfRangeException(nameof(n));
            Blocker=-1;
            if(n!=0)for(int i=0;i<Count;i++){
                if(Obstructs(n,i,current[i],Body(i,current[i]))){Blocker=i;return false;}
            }
            Open=n;return true;
        }
        public string Error(int i,Spot p)
        {
            if(p.s==Surface.Basket)return "Dùng ô giỏ";
            if(!Active(p.s)&&!current[i].Equals(p))return "Hãy mở tủ hoặc ngăn kéo";
            if(!Allowed(i,p.s))return Tray(p.s)?"Sai rãnh dụng cụ":"Không hợp bề mặt";
            if(Fitted(p.s)){
                if(p.rail<0||p.rail>=rails.Length)return "Cần chọn rãnh";
                var r=rails[p.rail];
                if(p.s!=r.surface||!Matches(i,r))return "Sai loại hoặc cỡ";
                int level=(p.z-r.z)/3;
                if(level<0||level>=r.depth||!p.Equals(r.At(level)))return "Vượt vách ngăn";
                int bottom=Occupant(p.rail,0,i);
                if(level>0&&(bottom<0||fit[bottom]!=fit[i]))return "Thiếu món cùng loại bên dưới";
                if(Occupant(p.rail,level,i)>=0)return "Rãnh đã đầy";
            }else if(p.rail>=0)return "Sai vị trí";
            var a=areas[(int)p.s];var body=Body(i,p);
            if(p.u%4!=0||p.v%4!=0||!body.Inside(a)||i==5&&!Handle(p).Inside(a))return "Vượt mép hoặc quá cao";
            if(p.rail<0&&p.z!=a.z){
                bool supported=false;
                for(int j=0;j<Count;j++){
                    var q=current[j];
                    if(j!=i&&q.s==p.s&&q.u==p.u&&q.v==p.v&&q.z+size[j].z==p.z&&
                        Stack(i)!=0&&Stack(j)==Stack(i)&&size[j].x>=size[i].x&&size[j].y>=size[i].y)supported=true;
                }
                if(!supported)return "Thiếu điểm tựa";
            }
            if(Obstructs(Open,i,p,body))return "Vướng cửa tủ";
            if(p.s==Surface.Floor){
                foreach(var f in Fixed)if(body.Intersects(f)||i==5&&Handle(p).Intersects(f))return "Vướng nội thất";
                foreach(var s in Boxes)if(Active(s)){
                    var b=areas[(int)s];var frame=new Area(b.l-2,b.t-2,b.r+2,b.b+2,0,15);
                    if(body.Intersects(frame)||i==5&&Handle(p).Intersects(frame))return "Vướng khay";
                }

            }
            if(p.s==Surface.Sink&&(body.Intersects(new Area(90,9,141,50))||body.Intersects(new Area(112,1,132,10))))return "Vướng chậu rửa";
            for(int j=0;j<Count;j++)if(j!=i&&Collides(i,p,j,current[j]))return "Vướng "+labels[j];
            return null;
        }
        static readonly Surface[] Boxes={Surface.BoxA,Surface.BoxB};
        public void Commit(int i,Spot p)
        {
            if(Covered(i))throw new InvalidOperationException("Lift the top item first");
            if(p.s!=Surface.Basket&&Error(i,p)!=null)throw new InvalidOperationException("Illegal placement "+p);
            current[i]=p;
            boxA=Array.Exists(current,x=>x.s==Surface.BoxA);
            boxB=Array.Exists(current,x=>x.s==Surface.BoxB);
        }
        public Spot Resolve(int i,P raw)
        {
            // Pick the frontmost real surface before checking for collisions. A blocked
            // tabletop must never silently send the item to the floor behind it.
            int best=int.MaxValue;Spot target=default;
            for(int n=0;n<areas.Length;n++){
                var s=(Surface)n;if(!Active(s)||Owner(s)!=0)continue;
                var a=areas[n];var uv=Axes(raw,a.z);
                int u=uv.x,v=uv.y;
                if(n!=0){
                    if(u<a.l||u>a.r||v<a.t||v>a.b)continue;
                    
                    int left=(a.l+size[i].x/2+3)/4*4,right=(a.r-size[i].x/2)/4*4;
                    int back=(a.t+size[i].y/2+3)/4*4,front=(a.b-size[i].y/2)/4*4;
                    if(left<=right&&back<=front){
                        int x=Mathf.Clamp(u,left,right),y=Mathf.Clamp(v,back,front);
                        if(Math.Abs(x-u)<=4&&Math.Abs(y-v)<=4){u=x;v=y;}
                    }
                }
                if(Stack(i)>0){
                    for(int j=0;j<Count;j++){
                        var basis=current[j];
                        if(j==i||Stack(i)!=Stack(j)||basis.s!=s||size[i].x>size[j].x)continue;
                        var above=new Spot(s,basis.u,basis.v,basis.z+size[j].z);
                        if((raw-above.Pixel).sqrMagnitude<=36){u=basis.u;v=basis.v;break;}
                    }
                }
                var p=Place(i,s,u,v);
                int distance=(p.Pixel-raw).sqrMagnitude;
                int score=n==0?100000:distance*4-a.z;

                if(score<best){best=score;target=p;}
            }
            return target;
        }
    }
}