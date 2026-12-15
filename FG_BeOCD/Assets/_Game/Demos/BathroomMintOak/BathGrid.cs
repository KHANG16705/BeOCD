using System;
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.MintOak
{
    // Pixel units at 1x. Each 4-unit world step projects to (+/-4,+2) pixels.
    public sealed class BathGrid
    {
        public const int Count=30, Step=4;
        public enum Zone { Floor, Washer, Basin, Top, Lower, Tank, Rail, Side, Water, Rim, Tray, Seat }
        public enum Result { Ready, Edge, Blocked, Wrong }
        public static readonly string[] Labels = {
            "Sàn", "Máy giặt", "Lavabo", "Kệ trên", "Kệ dưới", "Két nước",
            "Thanh treo", "Thanh bên tủ", "Mặt nước", "Hai mép bồn", "Khay gỗ", "Ghế đẩu" };

        public struct Spot
        {
            public Zone zone;
            public int u,v,z;
            public Spot(Zone zone,int u,int v,int z) { this.zone=zone; this.u=u; this.v=v; this.z=z; }
            public P Pixel => Project(u,v,z);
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

        const int Wet=1<<8, Bridge=1<<9, Bars=(1<<6)|(1<<7), Laundry=1<<1, Counter=1<<2,
            Shelf=(1<<3)|(1<<4), Tank=1<<5, Plank=1<<10, Seat=1<<11;
        const int Toiletries=Laundry|Counter|Shelf|Plank|Seat, Linen=Laundry|Shelf;
        // Half extents on both isometric axes, height, starting surface and legal surfaces.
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
        static readonly Shape[] Model={
            new Shape(8,8,15,Zone.Water,88,256,Wet|Toiletries),
            new Shape(11,38,5,Zone.Rim,148,260,Bridge),
            new Shape(5,8,8,Zone.Tray,148,256,Toiletries),
            new Shape(7,7,27,Zone.Basin,80,36,Toiletries),
            new Shape(6,6,30,Zone.Basin,100,36,Toiletries),
            new Shape(6,6,28,Zone.Top,12,104,Toiletries),
            new Shape(6,6,26,Zone.Lower,12,36,Toiletries),
            new Shape(6,6,17,Zone.Lower,12,20,Toiletries),
            new Shape(9,14,21,Zone.Top,12,132,Linen),
            new Shape(9,14,17,Zone.Floor,136,144,Linen),
            new Shape(3,11,34,Zone.Rail,8,296,Bars),
            new Shape(3,8,26,Zone.Rail,8,276,Bars),
            new Shape(6,6,13,Zone.Tank,216,20,Tank|Laundry|Shelf|Seat),
            new Shape(6,6,13,Zone.Tank,232,20,Tank|Laundry|Shelf|Seat),
            new Shape(12,10,24,Zone.Floor,180,100,Laundry|Seat),
            new Shape(3,10,35,Zone.Side,176,28,Bars),
            new Shape(9,8,26,Zone.Washer,28,112,Laundry),
            new Shape(6,6,23,Zone.Washer,32,92,Laundry),
            new Shape(7,6,28,Zone.Washer,48,92,Laundry),
            new Shape(7,7,39,Zone.Floor,248,12),
            new Shape(12,10,20,Zone.Seat,216,164,Laundry|Counter|Seat),
            new Shape(5,10,9,Zone.Basin,164,28,Laundry|Counter|Shelf|Seat),
            new Shape(6,6,10,Zone.Top,12,88,Toiletries),
            new Shape(8,11,17,Zone.Lower,8,60,Laundry|Counter|Shelf|Seat),
            new Shape(16,15,53,Zone.Floor,20,284,Laundry),
            new Shape(20,20,53,Zone.Floor,40,156),
            new Shape(10,10,39,Zone.Floor,232,108),
            new Shape(15,15,24,Zone.Floor,216,164),
            new Shape(52,28,1,Zone.Floor,132,164),
            new Shape(10,12,7,Zone.Floor,92,116)
        };

        public const int Mat=28, Stool=27, Board=1;
        public readonly Spot[] spots=new Spot[Count];
        public static bool Allowed(int i,Zone zone) => (Model[i].mask & (1<<(int)zone))!=0;
        public static int Parent(Zone zone) => zone==Zone.Tray ? Board : zone==Zone.Seat ? Stool : -1;
        public static P Offset(int i, Zone zone) => zone==Zone.Floor && (Model[i].mask & Bars)!=0
            ? new P(0,Model[i].h-3) : P.zero;
        public static P Pivot(int i,Spot p) => p.Pixel-Offset(i,p.zone);
        public static RectInt Foot(int i,Spot p)
        {
            var s=Model[i];
            return new RectInt(p.u-s.a,p.v-s.b,s.a*2,s.b*2);
        }

        public BathGrid() => Reset();
        public void Reset()
        {
            // Parents are evaluated first since their tops move with them.
            for(int pass=0;pass<2;pass++)
            for(int i=0;i<Count;i++)
            {
                var s=Model[i];
                if((Parent(s.start)>=0)!=(pass==1)) continue;
                spots[i]=new Spot(s.start,s.u,s.v,Surface(s.start).z);
            }
        }

        public Area Surface(Zone zone)
        {
            switch(zone)
            {
                case Zone.Washer:return new Area(5,66,59,128,89);
                case Zone.Basin:return new Area(68,8,170,50,80);
                case Zone.Top:return new Area(0,74,21,149,171);
                case Zone.Lower:return new Area(0,10,21,72,112);
                case Zone.Tank:return new Area(208,12,241,30,64);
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
                    return p.z+Model[i].h<=106 || !Obstacle(r,0,10,21,62);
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

        public static bool Collides(int i,Spot p,int j,Spot q)
        {
            if(i==j || i==Mat || j==Mat) return false; // A textile floor covering.
            int lowP=p.z-(p.zone==Zone.Rail||p.zone==Zone.Side ? Model[i].h : 0);
            int lowQ=q.z-(q.zone==Zone.Rail||q.zone==Zone.Side ? Model[j].h : 0);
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
                if(i!=moving && Parent(spots[i].zone)!=moving)continue;
                var p=Follow(i,moving,target);
                for(int j=0;j<Count;j++)
                    if(Collides(i,p,j,Follow(j,moving,target)))return Result.Blocked;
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
                if(!Allowed(i,zone))continue;
                Area s=Surface(zone);
                P anchor=raw+Offset(i,zone);
                P uv=Axes(anchor,s.z);
                int u=uv.x,v=uv.y;
                if(zone!=Zone.Floor)
                {
                    var r=s.bounds;
                    var model=Model[i];
                    u=Mathf.Clamp(u,Mathf.CeilToInt((r.xMin+model.a)/4f)*4,Mathf.FloorToInt((r.xMax-model.a)/4f)*4);
                    v=Mathf.Clamp(v,Mathf.CeilToInt((r.yMin+model.b)/4f)*4,Mathf.FloorToInt((r.yMax-model.b)/4f)*4);
                }
                var candidate=new Spot(zone,u,v,s.z);
                float dist=(anchor-candidate.Pixel).sqrMagnitude;
                bool guide=zone==Zone.Rim||zone==Zone.Rail||zone==Zone.Side;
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
            for(int j=0;j<Count;j++)if(Parent(spots[j].zone)==i)spots[j]=Follow(j,i,target);
            spots[i]=target;
        }
    }
}
