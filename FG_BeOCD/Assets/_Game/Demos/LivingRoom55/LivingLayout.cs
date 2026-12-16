using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
using BeOCD.DragDrop;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public enum Surface
    {
        Floor, TV, Cubby, Table, Under, End, Seat, Sill, Wall,
        Bottom, Second, Third, Top, Crown,
        LeftTop, LeftBottom, RightTop, RightBottom, Tray, Stand, Bag
    }

    public struct Spot
    {
        public Surface surface;
        public int u, v, z;
        public string pose;
        public Spot(Surface surface,int u,int v,int z,string pose="default")
        {
            this.surface=surface; this.u=u; this.v=v; this.z=z; this.pose=pose;
        }
        public P Pixel => LivingLayout.Project(u,v,z);
        public string SpriteName(string id) => pose=="default" ? id : id+"_"+pose;
    }

    public struct MovePlan : IDropPlan
    {
        public Spot[] next;
        public bool Accepted => next!=null;
        public int slot;
    }

    public sealed class LivingLayout
    {
        public readonly string[] ids,labels;
        public Spot[] Items {get; private set;}
        public readonly int tray, stand;
        public int Open {get; private set;} = -1;
        public readonly BeOCD.Carry.CarryBasket Bag = new BeOCD.Carry.CarryBasket();
        public int Index(string key) => Array.IndexOf(ids,key);
        public bool Book(int i) => ids[i].StartsWith("BK_",StringComparison.Ordinal);
        public static bool Shelf(Surface s) => s>=Surface.Bottom && s<=Surface.Top;
        public static bool Drawer(Surface s) => s>=Surface.LeftTop && s<=Surface.RightBottom;
        public static Surface DrawerAt(int d) => Surface.LeftTop+d;
        public static int DrawerV(int d) => d<2 ? 268 : 128;
        public static int DrawerZ(int d) => d%2==0 ? 31 : 12;
        public static P Handle(int d,bool open) => Project(open?89:50,DrawerV(d)+25,DrawerZ(d)+9);
        public static P Project(int u,int v,int z) => new P(704+u-v,268+(u+v+1)/2-z);
        static P Plane(P p,int z)
        {
            int x=p.x-704, y=p.y-268+z;
            return new P(y+x/2,y-x/2);
        }
        public static int Height(Surface s) => s==Surface.Crown?180:14+41*(s-Surface.Bottom);
        public LivingLayout(string json)
        {
            var data=JObject.Parse(json);
            ids=((JObject)data["catalog"]).Properties().Select(p=>p.Name).ToArray();
            labels=ids.Select(id=>(string)data["labels"][id]??throw new FormatException("Missing name "+id)).ToArray();
            tray=Index("Tray"); stand=Index("Rattan");
            Items=new Spot[ids.Length];
            for(int i=0;i<ids.Length;i++)
            {
                var a=data["states"]["01_Unpacked"][ids[i]];
                int u=(int)a["base"][0],v=(int)a["base"][1],z=(int)a["base"][2];
                Surface s=z switch {
                    0=>Surface.Floor,55 when v>120=>Surface.TV,45=>Surface.Table,
                    46 or 44=>Surface.Seat,57=>Surface.End,80=>Surface.Sill,
                    >=180=>Surface.Crown,_=>Surface.Bottom+(z-14)/41
                };
                Items[i]=new Spot(s,u,v,z,(string)a["pose"]);
            }
        }

        // Half extents along the two floor axes and full height. Sprite shadows never occupy space.
        public (int x,int y,int h) Size(int i,Spot p)
        {
            if(Book(i)) return p.pose=="upright" ? (9,4,28) : (9,14,8);
            return ids[i] switch {
                "Tray"=>(16,25,3), "Teapot"=>(10,10,23), "Cup0" or "Cup1"=>(5,5,12),
                "Basket"=>(12,15,24), "Landscape" or "Photo"=>(4,12,25),
                "Art0" or "Art1"=>(31,3,48), "Clock"=>(17,3,38),
                "Pothos" or "Plant"=>(8,8,43), "Flowers"=>(8,8,34),
                "Pencils"=>(6,6,25), "Lamp"=>(12,12,63),
                "DinoGreen"=>(7,14,30), "DinoOrange"=>(7,14,24),
                "Speaker"=>(10,16,22), "Console"=>(11,21,13),
                "Pillow0" or "Pillow1" or "Pillow2"=>p.surface==Surface.Seat?(9,19,35):(16,20,17),
                "Throw"=>p.pose=="drape"?(7,34,48):(17,28,14),
                "Umbrella0" or "Umbrella1"=>p.pose=="up"?(3,3,72):(5,32,9),
                "Rattan"=>(12,12,40), "Cookies"=>(9,10,9),
                "Remote"=>p.pose=="sideways"?(13,4,4):(5,12,4),
                "Game" or "Movie" or "Music"=>(9,7,4),
                "Die"=>(5,5,10),"Cards"=>(9,7,6),"Charger"=>(6,7,11),
                "Cable"=>(6,7,6),"Headphones"=>(9,9,13),
                _=>(8,6,10)
            };
        }
        public bool Visible(Spot p) => p.surface!=Surface.Bag && (!Drawer(p.surface)||p.surface==DrawerAt(Open) && Open>=0);
        public void Toggle(int d)
        {
            if(d<0||d>3) return;
            Open=Open==d?-1:d;
        }
        public bool Child(int i,Surface s) => (i==tray && s==Surface.Tray)||(i==stand && s==Surface.Stand);
        public bool Overlap(int i,Spot p,int j,Spot q)
        {
            if(p.surface!=q.surface || p.surface==Surface.Bag) return false;
            // The fold comes over the backrest onto the seat behind the cushions.
            if(p.surface==Surface.Seat && (p.pose=="drape" && ids[j].StartsWith("Pillow",StringComparison.Ordinal)
                || q.pose=="drape" && ids[i].StartsWith("Pillow",StringComparison.Ordinal)))
                return Math.Abs(p.v-q.v)<50;
            var a=Size(i,p);var b=Size(j,q);
            return Math.Abs(p.u-q.u)<a.x+b.x && (p.surface==Surface.Wall || Math.Abs(p.v-q.v)<a.y+b.y) &&
                p.z<q.z+b.h && q.z<p.z+a.h;
        }
        bool Free(Spot[] a,int i,Spot p)
        {
            for(int j=0;j<a.Length;j++)
                if(i!=j && Overlap(i,p,j,a[j])) return false;
            return true;
        }
        public int Season(int i) => Book(i)?(int.Parse(ids[i].Substring(3))-1)/4:-1;
        public int Seasons()
        {
            int n=0;
            for(Surface s=Surface.Bottom;s<=Surface.Top;s++)
            {
                int first=-1,count=0;
                for(int j=0;j<ids.Length;j++)
                    if(Items[j].surface==s && Book(j))
                    {
                        if(first<0)first=Season(j);
                        if(first!=Season(j)){ count=0; break; }
                        count++;
                    }
                if(count==4)n++;
            }
            return n;
        }

        // A proposed move includes the entire affected row. Escape and invalid releases discard it.
        Spot[] Lift(int i)
        {
            var a=(Spot[])Items.Clone();
            Spot p=a[i];a[i].surface=Surface.Bag;
            if(!Book(i))return a;
            if(p.pose=="flat")
            {
                for(int j=0;j<a.Length;j++)
                    if(a[j].surface==p.surface && a[j].u==p.u && a[j].v==p.v && a[j].z>p.z &&
                       Book(j) && a[j].pose=="flat") a[j].z-=8;
            }
            else if(Shelf(p.surface))
            {
                int v=p.v;
                while(true)
                {
                    int j=Array.FindIndex(a,q=>q.surface==p.surface && q.pose=="upright" && q.v==v-8);
                    if(j<0)break;
                    a[j].v=v;
                    v-=8;
                }
            }
            return a;
        }
        public MovePlan Store(int i,int slot=-1)
        {
            if(Bag.Count==Bag.Capacity && Items[i].surface!=Surface.Bag || Items.Any(q=>Child(i,q.surface)))return default;
            return new MovePlan{next=Lift(i),slot=slot};
        }
        public void Commit(int i,MovePlan plan)
        {
            if(!plan.Accepted)return;
            if(plan.next[i].surface==Surface.Bag)
            {
                if(!Bag.TryStore(ids[i],plan.slot))return;
            }
            else Bag.Remove(ids[i]);
            Items=plan.next;
        }

        // Each prop or flat stack is a fixed divider. An insertion can move both halves of the row.
        public MovePlan OnShelf(int i,Surface s,int v,bool flat)
        {
            var a=Lift(i);
            if(!Shelf(s))return default;
            int pixelV=v,z=Height(s),lo=17,hi=111;
            var p=new Spot(s,28,v,z,flat?"flat":"upright");
            if(!Book(i))return default;
            if(flat)
            {
                p.v=Math.Clamp(v,lo+14,hi-14);
                foreach(var q in a)
                    if(q.surface==s && q.pose=="flat" && Math.Abs(q.v-v)<=14)
                    {
                        p.u=q.u;p.v=q.v;p.z=Math.Max(p.z,q.z+8);
                    }
                if(p.z+8>z+37 || !Free(a,i,p))return default;
            }
            else
            {
                var row=new List<int>();
                for(int j=0;j<a.Length;j++)
                {
                    var q=a[j];
                    if(q.surface!=s)continue;
                    if(q.pose=="upright"){row.Add(j);continue;}
                    int w=Size(j,q).y;
                    if(q.v<=v)lo=Math.Max(lo,q.v+w);
                    else hi=Math.Min(hi,q.v-w);
                }
                row.RemoveAll(j=>a[j].v<lo || a[j].v>hi);
                row.Sort((l,r)=>a[l].v.CompareTo(a[r].v));
                int index=row.FindAll(j=>a[j].v<v).Count;
                if(hi-lo<8*(row.Count+1))return default;
                if(index>0 && v-a[row[index-1]].v<=12)v=a[row[index-1]].v+8;
                else if(index<row.Count && a[row[index]].v-v<=12)v=a[row[index]].v-8;
                p.v=Math.Clamp(v,lo+4+8*index,hi-4-8*(row.Count-index));
                if(Math.Abs(p.v-pixelV)>16)return default;
                int edge=p.v;
                for(int k=index-1;k>=0;k--)edge=a[row[k]].v=Math.Min(edge-8,a[row[k]].v);
                edge=p.v;
                for(int k=index;k<row.Count;k++)edge=a[row[k]].v=Math.Max(edge+8,a[row[k]].v);
                if(!Free(a,i,p))return default;
            }
            a[i]=p;
            return new MovePlan{next=a};
        }

        public static int Slot(P point) => point.x>=24 && point.x<122 && point.y>=90 && point.y<630 ? (point.y-90)/90 : -1;
        static int Snap(int value,int step=2)=>Mathf.RoundToInt((float)value/step)*step;
        public static bool InsideDrawer(int d,P p)
        {
            var uv=Plane(p,DrawerZ(d)+3);
            return uv.x>=46 && uv.x<=89 && uv.y>=DrawerV(d)-2 && uv.y<=DrawerV(d)+52;
        }
        public MovePlan Resolve(int i,P cursor,P offset,bool? manual)
        {
            if(Bag.Visible && Slot(cursor)>=0)return Store(i,Slot(cursor));
            string id=ids[i];
            bool book=Book(i);
            var target=cursor+offset;
            if(Open>=0 && InsideDrawer(Open,cursor))
            {
                if(!DrawerItem(id))return default;
                int v=DrawerV(Open),z=DrawerZ(Open)+3;
                return Fit(i,DrawerAt(Open),Plane(cursor,z),51,v+3,85,v+47,z,
                    id=="Remote"?"sideways":"default",20);
            }
            if(id=="Art0"||id=="Art1"||id=="Clock")
            {
                int depth=id=="Clock"?6:0;
                int u=cursor.x-704+depth;
                if(u>22 && u<204 && cursor.y<258+u/2)
                {
                    var p=new Spot(Surface.Wall,Snap(u),depth,Snap(268+(u+depth)/2-target.y));
                    var dim=Size(i,p);
                    p.u=Math.Clamp(p.u,Math.Max(38+dim.x, id=="Clock"?62:72),193-dim.x);
                    p.z=Math.Clamp(p.z,16,219-dim.h);
                    return Put(i,p);
                }
            }
            if((id=="Cup0"||id=="Cup1"||id=="Teapot") && Items[tray].surface!=Surface.Bag)
            {
                var t=Items[tray];
                var at=Plane(cursor,t.z+3);
                if(Math.Abs(at.x-t.u)<=19 && Math.Abs(at.y-t.v)<=28)
                    return Fit(i,Surface.Tray,at,t.u-15,t.v-24,t.u+15,t.v+24,t.z+3,"default",12);
            }
            if(id.StartsWith("Umbrella",StringComparison.Ordinal) && Items[stand].surface==Surface.Floor)
            {
                var t=Items[stand];P diff=cursor-t.Pixel;
                if(Math.Abs(diff.x)<=20 && diff.y>=-56 && diff.y<=6)
                {
                    foreach(int sign in new[]{-1,1})
                    {
                        var move=Put(i,new Spot(Surface.Stand,t.u+sign*4,t.v-sign*3,3,"up"));
                        if(move.Accepted)return move;
                    }
                    return default;
                }
            }
            // The visible spine is on the front face, nine units in front of the pivot.
            // Use its two halves as insertion targets even near the right end of the shelf.
            if(book && manual!=true)
            {
                for(int j=0;j<Items.Length;j++)
                {
                    Spot q=Items[j];
                    if(i==j || !Shelf(q.surface) || q.pose!="upright")continue;
                    P delta=cursor-Project(q.u+9,q.v,q.z);
                    if(delta.x < -4 || delta.x>=4 || delta.y+delta.x*.5f < -28 || delta.y+delta.x*.5f>0)continue;
                    int side=delta.x<0?1:-1;
                    int center=Items[i].surface==q.surface ? Lift(i)[j].v : q.v;
                    return OnShelf(i,q.surface,center+side,false);
                }
            }
            int vShelf=732-cursor.x;
            if(vShelf>=14 && vShelf<=114)
            {
                for(Surface s=Surface.Bottom;s<=Surface.Top;s++)
                {
                    int z=Height(s);
                    int dy=cursor.y-Project(28,vShelf,z).y;
                    if(dy < -34 || dy>6)continue;
                    if(book)
                    {
                        bool pile=Items.Where((q,j)=>j!=i && q.surface==s && q.pose=="flat" && Book(j))
                            .Any(q=>Math.Abs(q.v-vShelf)<=14);
                        return OnShelf(i,s,vShelf,manual??pile);
                    }
                    if(Size(i,new Spot(s,25,40,z)).h>37)return default;
                    // Face the green dinosaur into the opening and bring the small props forward.
                    int u=id switch {"DinoGreen" or "Flowers"=>30, "Pencils" or "Landscape"=>28,_=>25};
                    return Fit(i,s,new P(u,vShelf),9,17,38,111,z,"default",12);
                }
            }
            string pose=book ? (manual==true || !manual.HasValue ? "flat":"upright") :
                id switch {"Pillow0" or "Pillow1"=>"flat","Throw"=>"fold","Umbrella0" or "Umbrella1"=>"down",_=>"default"};
            bool floorOnly=id=="Rattan"||pose=="down"||id=="Art0"||id=="Art1"||id=="Clock";
            bool textile=id.StartsWith("Pillow",StringComparison.Ordinal)||id=="Throw";
            if(book && manual!=false)
            {
                for(int j=0;j<Items.Length;j++)
                {
                    Spot q=Items[j];
                    if(i==j||!Book(j)||!Visible(q)||q.pose!="flat"||Shelf(q.surface))continue;
                    var delta=cursor-q.Pixel;
                    if(Math.Abs(delta.x)+2*Math.Abs(delta.y+6)>28)continue;
                    var a=Lift(i);
                    int z=a.Where(r=>r.surface==q.surface&&r.u==q.u&&r.v==q.v&&r.pose=="flat").Max(r=>r.z)+8;
                    if(q.surface==Surface.Under && z+8>35 || q.surface==Surface.Cubby && z+8>46)return default;
                    q.z=z;
                    return Put(i,q);
                }
            }
            if(!floorOnly)
            {
                foreach(var b in boards)
                {
                    if(textile && b.s!=Surface.Seat)continue;
                    if(b.s==Surface.Seat && !(textile||book||DrawerItem(id)))continue;
                    P uv=Plane(cursor,b.z);
                    if(uv.x<b.left-3 || uv.x>b.right+3 || uv.y<b.back-3 || uv.y>b.front+3)continue;
                    if(b.s==Surface.Seat && id=="Throw")
                        return Put(i,new Spot(b.s,250,Math.Clamp(Snap(uv.y),166,284),29,"drape"));
                    if(b.s==Surface.Seat && textile)
                    {
                        // Keep the cushion's base on the seat, clear of the back and both arms.
                        uv.x=Math.Clamp(uv.x,218,234);
                        return Fit(i,b.s,uv,209,131,243,319,b.z,"default",21);
                    }
                    string variant=pose;
                    int h=Size(i,new Spot(b.s,0,0,b.z,variant)).h;
                    if(b.z+h>b.ceiling)return default;
                    return Fit(i,b.s,uv,b.left,b.back,b.right,b.front,b.z,variant,21);
                }
            }
            var floor=Plane(target,0);
            return Fit(i,Surface.Floor,floor,4,4,320,448,0,pose,9);
        }

        static readonly (Surface s,int left,int back,int right,int front,int z,int ceiling)[] boards={
            (Surface.Crown,4,11,40,117,180,300),
            (Surface.TV,4,124,50,322,55,200),
            (Surface.Cubby,18,181,46,265,16,46),
            (Surface.Sill,0,329,16,438,80,210),
            (Surface.Table,100,154,164,296,45,200),
            (Surface.Under,106,160,158,290,16,35),
            (Surface.End,210,380,267,437,57,200),
            (Surface.Seat,201,131,257,319,46,160)
        };
        public static bool DrawerItem(string id) => id is "PadRed" or "PadBlue" or "Remote" or "Headphones"
            or "Charger" or "Cable" or "Game" or "Movie" or "Music" or "Domino" or "Cards" or "Die";
        MovePlan Fit(int i,Surface s,P center,int l,int b,int r,int f,int z,string pose,int tolerance)
        {
            var p=new Spot(s,0,0,z,pose);
            var d=Size(i,p);
            if(r-l<2*d.x || f-b<2*d.y)return default;
            int step=s==Surface.Floor?4:2;
            int u=Math.Clamp(Snap(center.x,step),l+d.x,r-d.x);
            int v=Math.Clamp(Snap(center.y,step),b+d.y,f-d.y);
            if(Math.Abs(center.x-u)>tolerance || Math.Abs(center.y-v)>tolerance)return default;
            int reach=Drawer(s)||s==Surface.Tray?10:0;
            for(int radius=0;radius<=reach;radius++)
            for(int x=-radius;x<=radius;x++)
            for(int y=-radius;y<=radius;y++)
            {
                if(Math.Abs(x)+Math.Abs(y)!=radius)continue;
                p.u=u+x;p.v=v+y;
                if(p.u<l+d.x || p.u>r-d.x || p.v<b+d.y || p.v>f-d.y)continue;
                if(!Free(Items,i,p))continue;
                return Put(i,p);
            }
            return default;
        }

        public bool ClearOfFurniture(int i,Spot p)
        {
            var d=Size(i,p);
            bool Hits(int l,int b,int r,int f)=>p.u+d.x>l&&p.u-d.x<r&&p.v+d.y>b&&p.v-d.y<f;
            if(p.surface==Surface.Floor)
            {
                if(Hits(4,12,38,116)||Hits(4,124,50,322)||Hits(100,154,164,296)||
                   Hits(199,112,294,340)||Hits(210,380,267,437))return false;
                if(d.h>12 && (Hits(49,268,88,318)||Hits(49,128,88,178)))return false;
            }
            if(p.surface==Surface.TV && (Hits(12,167,34,171)||Hits(12,272,34,276)||Hits(18,148,24,294)))return false;
            return true;
        }
        MovePlan Put(int i,Spot p)
        {
            var a=Lift(i);
            if(!ClearOfFurniture(i,p)||!Free(a,i,p))return default;
            Spot src=Items[i];
            for(int j=0;j<a.Length;j++)
            {
                if(!Child(i,a[j].surface))continue;
                if(p.surface==Surface.Under || p.surface==Surface.Cubby || Shelf(p.surface))return default;
                a[j].u+=p.u-src.u;a[j].v+=p.v-src.v;a[j].z+=p.z-src.z;
            }
            a[i]=p;
            return new MovePlan{next=a};
        }
    }
}
