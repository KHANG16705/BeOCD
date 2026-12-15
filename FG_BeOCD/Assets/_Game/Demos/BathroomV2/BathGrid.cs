using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.BathV2
{
    // Pixel units at 1x. Each 4-unit world step projects to (+/-4,+2) pixels.
    public sealed class BathGrid
    {
        public const int Count=65, Step=4;
        public enum Zone { Floor, Washer, Basin, Top, Lower, Tank, Rail, Side, Water, Rim, Tray, Seat, Hook, Extra, Wall, Paper, Reserve }
        public enum Result { Ready, Edge, Blocked, Wrong }
        public static readonly string[] Labels = {
            "Sàn", "Máy giặt", "Lavabo", "Kệ trên", "Kệ dưới", "Két nước",
            "Thanh treo", "Thanh bên tủ", "Mặt nước", "Hai mép bồn", "Khay gỗ", "Ghế đẩu", "Móc áo", "Kệ khăn", "Móc gạt nước", "Ngăn giấy", "Tủ giấy" };

        public struct Spot
        {
            public Zone zone;
            public int u,v,z;
            public Spot(Zone zone,int u,int v,int z) { this.zone=zone; this.u=u; this.v=v; this.z=z; }
            public P Pixel => zone==Zone.Reserve ? new P(878,272) : zone==Zone.Paper ?
                new P(867+u-204,289+Mathf.RoundToInt((u-204)*.34f)) : Project(u,v,z);
        }

        public readonly struct Area
        {
            public readonly RectInt bounds;
            public readonly int z;
            public Area(int left,int near,int right,int far,int height)
            {
                bounds=new RectInt(left,near,right-left,far-near);
                z=height;
            }
            public bool Contains(RectInt r) => r.xMin>=bounds.xMin && r.xMax<=bounds.xMax &&
                r.yMin>=bounds.yMin && r.yMax<=bounds.yMax;
        }

        // Keep room coordinates independent from crop margins and the pivot on a hanging towel.
        public static P Project(int u,int v,int z) => new P(672+u-v,318+(u+v)/2-z);
        public static P Axes(P p,int z)
        {
            int x=p.x-672,y=p.y-318+z;
            return new P(Snap(y+x*.5f),Snap(y-x*.5f));
        }
        public static int Snap(float x) => Mathf.RoundToInt(x/Step)*Step;

        readonly struct Shape
        {
            public readonly int a,b,h,mask;
            public readonly Zone start;
            public readonly int u,v;
            public Shape(int a,int b,int h,Zone zone,int u,int v,int mask=0)
            {
                this.a=a; this.b=b; this.h=h; this.u=u; this.v=v; start=zone; this.mask=mask|1;
            }
        }
        readonly Shape[] Model=new Shape[Count];
        public bool paperOpen;
        public const int InRoom=-2, Carton=-1, TrayRow=0;
        // A single location record per physical object even when two sprites share its ID.
        public readonly int[] row=new int[Count], slot=new int[Count];
        public readonly int[] widths=new int[Count], heights=new int[Count];
        public readonly bool[] personal=new bool[Count];
        public const int Mat=28, Stool=27, Board=1;
        public readonly Spot[] spots=new Spot[Count];
        public bool Allowed(int i,Zone zone) => (Model[i].mask & (1<<(int)zone))!=0;
        public static int Parent(Zone zone) => zone==Zone.Tray ? Board : zone==Zone.Seat ? Stool : -1;
        public P Offset(int i, Zone zone) => zone==Zone.Floor && Hangs(Model[i].start)
            ? new P(0,Model[i].h-3) : P.zero;
        public P Pivot(int i,Spot p) => p.Pixel-Offset(i,p.zone);
        public RectInt Foot(int i,Spot p)
        {
            var s=Model[i];
            return new RectInt(p.u-s.a,p.v-s.b,s.a*2,s.b*2);
        }

        static bool Hangs(Zone zone) => zone==Zone.Rail||zone==Zone.Side||zone==Zone.Hook||zone==Zone.Wall;

        public BathGrid(Newtonsoft.Json.Linq.JToken layout,Sprite[] close)
        {
            for(int i=0;i<Count;i++)
            {
                if(close[i])
                {
                    widths[i]=close[i].texture.width-4;
                    heights[i]=close[i].texture.height-4;
                    personal[i]=close[i].name.StartsWith("BT_",StringComparison.Ordinal);
                }
                // Native isometric geometry is independent of the cabinet artwork.
                var f=layout["models"][i];
                int mask=0;
                foreach(var key in ((string)f[6]).Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))
                    mask|=1<<(int)Enum.Parse<Zone>(key);
                Model[i]=new Shape((int)f[0],(int)f[1],(int)f[2],Enum.Parse<Zone>((string)f[3]),(int)f[4],(int)f[5],mask);
            }
            Reset();
        }

        public void Reset()
        {
            paperOpen=false;
            for(int pass=0;pass<2;pass++)
            for(int i=0;i<Count;i++)
            {
                var s=Model[i];
                if((Parent(s.start)>=0)!=(pass==1))continue;
                row[i]=i<40 ? InRoom : Carton;
                spots[i]=new Spot(s.start,s.u,s.v,Surface(s.start).z);
            }
        }

        public Area Surface(Zone zone)
        {
            switch(zone)
            {
                case Zone.Hook:return new Area(0,138,8,174,170);
                case Zone.Wall:return new Area(24,0,56,8,119);
                case Zone.Extra:return new Area(0,72,18,136,135);
                case Zone.Reserve:return new Area(200,4,232,28,163);
                case Zone.Paper:return new Area(196,0,232,16,131);
                case Zone.Washer:return new Area(5,66,59,128,89);
                case Zone.Basin:return new Area(68,8,170,50,80);
                case Zone.Top:return new Area(0,74,21,149,171);
                case Zone.Lower:return new Area(0,10,21,72,112);
                case Zone.Tank:return new Area(208,10,241,31,64);
                case Zone.Rail:return new Area(5,267,11,307,120);
                case Zone.Side:return new Area(173,15,179,41,64);
                case Zone.Water:return new Area(52,232,216,272,32);
                case Zone.Rim:return new Area(65,222,211,298,46);
                case Zone.Tray:
                    var b=spots[Board];return new Area(b.u-10,b.v-36,b.u+10,b.v+36,b.z+5);
                case Zone.Seat:
                    var s=spots[Stool];return new Area(s.u-13,s.v-13,s.u+13,s.v+13,s.z+24);
                default:return new Area(0,0,256,320,0);
            }
        }

        static bool Obstacle(RectInt r,int u,int v,int width,int depth) =>
            r.Overlaps(new RectInt(u,v,width,depth));
        public bool Fits(int i,Spot p)
        {
            var surface=Surface(p.zone);
            var r=Foot(i,p);
            if(!Allowed(i,p.zone)||p.z!=surface.z||p.u%Step!=0||p.v%Step!=0||!surface.Contains(r))return false;
            switch(p.zone)
            {
                case Zone.Floor:
                    return !Obstacle(r,0,64,61,66) && !Obstacle(r,65,0,106,54)
                        && !Obstacle(r,202,0,39,74) && !Obstacle(r,36,211,212,97);
                case Zone.Washer:
                    // The lower floating shelf projects over the back corner of the washer.
                    return (p.z+Model[i].h<=106 || !Obstacle(r,0,10,21,62)) &&
                           (p.z+Model[i].h<=130 || !Obstacle(r,0,72,18,64));
                case Zone.Basin:
                    return !Obstacle(r,110,12,37,31) && !Obstacle(r,111,6,14,10);
                case Zone.Water:
                    // Scan lines through the rounded waterline in Tub_Front at z=32,
                    // inset by the duck's 8-unit contact patch on both axes.
                    switch(p.v)
                    {
                        case 240:return p.u>=188;
                        case 244:return p.u>=84;
                        case 248:return p.u>=68 && p.u<=204;
                        case 252:return p.u<=200;
                        case 256:return p.u<=192;
                        case 260:return p.u<=184;
                        case 264:return p.u>=64 && p.u<=96;
                        default:return false;
                    }
                default:return true;
            }
        }

        public bool Collides(int i,Spot p,int j,Spot q)
        {
            if(i==j || i==Mat || j==Mat) return false; // A textile floor covering.
            int lowP=p.z-(Hangs(p.zone) ? Model[i].h : 0);
            int lowQ=q.z-(Hangs(q.zone) ? Model[j].h : 0);
            return lowP<lowQ+Model[j].h && lowQ<lowP+Model[i].h && Foot(i,p).Overlaps(Foot(j,q));
        }

        // Preview is transactional. Test the moving support and every passenger together.
        public Spot Follow(int i,int moving,Spot target)
        {
            if(i==moving) return target;
            var p=spots[i];
            if(Parent(p.zone)==moving)
            {
                var from=spots[moving];
                p.u+=target.u-from.u;p.v+=target.v-from.v;p.z+=target.z-from.z;
            }
            return p;
        }

        public Result Check(int moving,Spot target)
        {
            if(!Allowed(moving,target.zone)) return Result.Wrong;
            if(!Fits(moving,target)) return Result.Edge;
            for(int i=0;i<Count;i++)
            {
                if(i!=moving && (row[i]!=InRoom||Parent(spots[i].zone)!=moving))continue;
                var p=Follow(i,moving,target);
                for(int j=0;j<Count;j++)
                    if(row[j]==InRoom && Collides(i,p,j,Follow(j,moving,target)))return Result.Blocked;
            }
            return Result.Ready;
        }

        // Prefer the visible support at the intended base. Never jump over a blocker
        // into a nearby slot: only guide a few pixels onto thin rails and narrow rims.
        public Result Resolve(int i,P raw,out Spot target)
        {
            float best=float.MaxValue;
            target=default;
            for(int k=Labels.Length-1;k>=0;k--)
            {
                var zone=(Zone)k;
                if(!Allowed(i,zone) || (zone==Zone.Reserve&&!paperOpen))continue;
                Area s=Surface(zone);
                P anchor=raw+Offset(i,zone);
                P uv=Axes(anchor,s.z);
                int u=uv.x,v=uv.y;
                if(zone!=Zone.Floor)
                {
                    var r=s.bounds;
                    var model=Model[i];
                    int minU=Mathf.CeilToInt((r.xMin+model.a)/4f)*4,maxU=Mathf.FloorToInt((r.xMax-model.a)/4f)*4;
                    int minV=Mathf.CeilToInt((r.yMin+model.b)/4f)*4,maxV=Mathf.FloorToInt((r.yMax-model.b)/4f)*4;
                    if(minU>maxU||minV>maxV)continue;
                    u=Mathf.Clamp(u,minU,maxU);
                    v=Mathf.Clamp(v,minV,maxV);
                }
                if(zone==Zone.Paper){u=raw.x<877?204:224;v=8;}
                if(zone==Zone.Reserve){u=216;v=16;}
                var candidate=new Spot(zone,u,v,s.z);
                float dist=(anchor-candidate.Pixel).sqrMagnitude;
                bool guide=zone==Zone.Rim||Hangs(zone)||zone==Zone.Reserve||zone==Zone.Paper;
                if(zone!=Zone.Floor && dist>(guide?18*18:8*8))continue;
                // At a shared pixel, the higher support (e.g. seat) wins over floor.
                float score=zone==Zone.Floor ? 10000 : dist-s.z*.01f;
                if(score>=best)continue;
                target=candidate;best=score;
            }
            return Check(i,target);
        }

        public void Commit(int i,Spot target)
        {
            if(Check(i,target)!=Result.Ready)throw new InvalidOperationException("Invalid bathroom placement");
            for(int j=0;j<Count;j++)if(row[j]==InRoom&&Parent(spots[j].zone)==i)spots[j]=Follow(j,i,target);
            spots[i]=target;
            row[i]=InRoom;
        }

        public static int Level(int r)=>r==1?260:r==3?239:413;
        public static int TrayX(int k)=>365+110*k;
        public int Occupant(int k)
        {
            for(int j=0;j<Count;j++)if(row[j]==0&&slot[j]==k)return j;
            return -1;
        }

        public int Free()
        {
            for(int k=0;k<6;k++)if(Occupant(k)<0)return k;
            return -1;
        }

        public bool Collect(int i,int k=-1)
        {
            if(widths[i]==0)return false;
            if(k<0)k=Free();
            if(k<0||k>=6)return false;
            int j=Occupant(k);
            if(j>=0)
            {
                if(row[i]==0)slot[j]=slot[i];
                else if((k=Free())<0)return false;
            }
            row[i]=0;
            slot[i]=k;
            return true;
        }

        public bool Correct(int i)=>row[i]>0 && (row[i]<=2)==personal[i];
        public string ShelfError(int i,int r,int x)
        {
            int left=x-widths[i]/2,right=left+widths[i];
            if(r<1||r>4||widths[i]==0||x%Step!=0||left<370||right>910||heights[i]>(r==3?108:132))return "Vượt mép kệ";
            if(r==3&&left<688&&right>600)return "Vướng ống thoát nước";
            for(int j=0;j<Count;j++)
            {
                if(i==j||row[j]!=r)continue;
                int other=slot[j]-widths[j]/2;
                if(left<other+widths[j] && right>other)return "Vướng món khác";
            }
            return null;
        }
    }
}
