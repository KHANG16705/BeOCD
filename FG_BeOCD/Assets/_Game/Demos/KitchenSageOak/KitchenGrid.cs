using System;
using Newtonsoft.Json.Linq;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.Kitchen
{
    public enum Surface
    {
        Floor, Breakfast, Sink, Prep, Cook, Landing, Table, LeftSeat, RightSeat,
        DishesA, DishesB, CupsA, CupsB, PantryA, PantryB, Spices, SpicesTop,
        Tray1, Tray2, Tray3, Tray4, BoxA, BoxB, Basket
    }

    public readonly struct Spot
    {
        public readonly Surface s;
        public readonly int u,v,z;
        public Spot(Surface s,int u,int v,int z){this.s=s;this.u=u;this.v=v;this.z=z;}
        public P Pixel => new P(608+u-v,302+(u+v)/2-z);
        public override string ToString() => $"{s} {u},{v},{z}";
    }

    public sealed class KitchenGrid
    {
        public const int Count=48;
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
            "Tủ bát trái","Tủ bát phải","Kệ cốc trái","Kệ cốc phải","Tủ khô dưới","Tủ khô trên","Kệ gia vị","Kệ trên",
            "Rãnh muỗng","Rãnh nĩa","Rãnh đũa","Rãnh dao và vá","Khay gỗ","Khay gỗ"};
        public bool cupboard,drawer,sink;
        public bool boxA=true,boxB=true;
        static readonly Area[] Fixed={
            new Area(4,0,72,68),new Area(76,0,384,64),new Area(0,100,60,228),
            new Area(160,176,280,248),new Area(116,192,156,232),new Area(284,192,324,232)};
        static Spot Read(JToken p)=>new Spot(Enum.Parse<Surface>((string)p["surface"]),(int)p["uv"][0],(int)p["uv"][1],(int)p["baseZ"]);
        public KitchenGrid(JObject data)
        {
            for(int k=0;k<areas.Length;k++){
                var a=data["surfaces"][((Surface)k).ToString()];
                areas[k]=new Area((int)a[0],(int)a[1],(int)a[2],(int)a[3],(int)a[4],a is JArray arr&&arr.Count>5?(int)a[5]:1000);
            }
            for(int i=0;i<Count;i++){
                var m=data["items"][i];
                ids[i]=(string)m["id"]; labels[i]=(string)m["name"];
                var a=m["volume"]; size[i]=new Vector3Int((int)a[0],(int)a[1],(int)a[2]);
                initial[i]=Read(m["before"]); example[i]=Read(m["after"]);
            }
            Reset();
        }
        public void Reset(){
            Array.Copy(initial,current,Count);
            cupboard=drawer=sink=false;
            boxA=boxB=true;
        }
        public static bool Dish(Surface s)=>s>=Surface.DishesA&&s<=Surface.CupsB;
        public static bool Cabinet(Surface s)=>s>=Surface.DishesA&&s<=Surface.PantryB;
        public static bool Tray(Surface s)=>s>=Surface.Tray1&&s<=Surface.Tray4;
        public static bool Plate(int i)=>i>=32&&i<36;
        public static bool Portable(int i)=>i!=0&&i!=18&&i!=20&&i!=28;
        public static bool Allowed(int i,Surface s)
        {
            if(s==Surface.Basket)return Portable(i);
            if(s==Surface.Floor)return true;
            if(i==18)return false;
            if(s==Surface.Cook)return i==4||i==5;
            if(Tray(s))return i>=40&&(int)s==(int)Surface.Tray1+Math.Min(3,(i-40)/2);
            if(Dish(s))return i>=6&&i<=12||i>=32&&i<40||i==21||i==22;
            if(s==Surface.PantryA||s==Surface.PantryB||s==Surface.Spices||s==Surface.SpicesTop)
                return i==13||i==16||i==17||i>=24&&i<=27||i==30||i==31||i==21||i>=10&&i<=12;
            return true;
        }
        public bool Active(Surface s)=>Cabinet(s)?cupboard:Tray(s)?drawer:s==Surface.BoxA?boxA:s==Surface.BoxB?boxB:s!=Surface.Basket;
        public Area Body(int i,Spot p){
            var v=size[i];
            return new Area(p.u-v.x/2,p.v-v.y/2,p.u+v.x/2,p.v+v.y/2,p.z,p.z+v.z);
        }
        // The pan's elevated handle is a separate solid, never part of its contact patch.
        static Area Handle(Spot p)=>new Area(p.u-3,p.v-29,p.u+3,p.v-13,p.z+4,p.z+8);
        public bool Collides(int i,Spot a,int j,Spot b)
        {
            if(a.s==Surface.Basket||b.s==Surface.Basket)return false;
            var x=Body(i,a);var y=Body(j,b);
            return x.Intersects(y)||i==5&&Handle(a).Intersects(y)||j==5&&x.Intersects(Handle(b));
        }
        public bool Covered(int i){
            var p=current[i];
            if(!Plate(i)||p.s==Surface.Basket)return false;
            for(int j=32;j<36;j++){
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
            if(Plate(i))for(int j=32;j<36;j++){
                var t=current[j];
                if(i!=j&&t.s==s&&t.u==u&&t.v==v&&size[j].x>=size[i].x)
                    z=Math.Max(z,t.z+size[j].z);
            }
            return new Spot(s,u,v,z);
        }
        static bool HitsDoor(Area body,int x,int y,int right,int end,int z,int height)=>
            body.Intersects(new Area(x,y,right,end,z,z+height));
        static bool Hinges(Area a,int which)
        {
            if(which==1)return HitsDoor(a,76,32,79,64,155,62)||HitsDoor(a,146,32,151,64,155,62)||
                HitsDoor(a,216,32,221,64,155,62)||HitsDoor(a,274,32,277,64,155,62);
            if(which==2)return HitsDoor(a,217,64,275,113,61,25);
            return HitsDoor(a,77,64,80,101,7,80)||HitsDoor(a,152,64,155,101,7,80);
        }
        public bool Toggle(int which)
        {
            bool open=which==1?cupboard:which==2?drawer:sink;
            if(!open)for(int j=0;j<Count;j++){
                var q=current[j];
                if(q.s!=Surface.Basket&&!Tray(q.s)&&Hinges(Body(j,q),which))return false;
            }
            if(which==1)cupboard=!open;else if(which==2)drawer=!open;else sink=!open;
            return true;
        }
        public string Error(int i,Spot p)
        {
            if(!Active(p.s))return "Hãy mở tủ hoặc ngăn kéo";
            if(!Allowed(i,p.s))return Tray(p.s)?"Sai rãnh dụng cụ":"Không hợp bề mặt";
            var a=areas[(int)p.s];var body=Body(i,p);
            if(p.u%4!=0||p.v%4!=0||!body.Inside(a)||i==5&&!Handle(p).Inside(a))return "Vượt mép hoặc quá cao";
            if(p.z!=Place(i,p.s,p.u,p.v).z&&!Covered(i))return "Thiếu điểm tựa";
            if(p.s==Surface.Floor){
                foreach(var f in Fixed)if(body.Intersects(f)||i==5&&Handle(p).Intersects(f))return "Vướng nội thất";
                foreach(var s in Boxes)if(Active(s)){
                    var b=areas[(int)s];var frame=new Area(b.l-2,b.t-2,b.r+2,b.b+2,0,15);
                    if(body.Intersects(frame)||i==5&&Handle(p).Intersects(frame))return "Vướng khay";
                }
                if(drawer&&Hinges(body,2)||sink&&Hinges(body,3))return "Vướng cánh tủ";
            }
            if(p.s==Surface.Sink&&(body.Intersects(new Area(90,9,141,50))||body.Intersects(new Area(112,1,132,10))))return "Vướng chậu rửa";
            for(int j=0;j<Count;j++)if(j!=i&&Collides(i,p,j,current[j]))return "Vướng "+labels[j];
            return null;
        }
        static readonly Surface[] Boxes={Surface.BoxA,Surface.BoxB};
        public void Commit(int i,Spot p)
        {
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
                var s=(Surface)n;if(!Active(s))continue;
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
                if(Plate(i)){
                    for(int j=32;j<36;j++){
                        var basis=current[j];
                        if(j==i||basis.s!=s||size[i].x>size[j].x)continue;
                        var above=new Spot(s,basis.u,basis.v,basis.z+size[j].z);
                        if((raw-above.Pixel).sqrMagnitude<=36){u=basis.u;v=basis.v;break;}
                    }
                }
                var p=Place(i,s,u,v);
                int distance=(p.Pixel-raw).sqrMagnitude;
                int score=n==0?100000:distance*4-a.z;
                if(Tray(s)&&Allowed(i,s))score-=40;
                if(score<best){best=score;target=p;}
            }
            return target;
        }
    }
}
