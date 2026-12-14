using System;
using UnityEngine;
using Drop = BeOCD.WarmOak.WarmOakDemo.Drop;

namespace BeOCD.WarmOak
{
    // Coordinates are integer pixels, from the top left. U and V run along the two floor axes.
    [Serializable]
    public sealed class WarmOakGrid
    {
        public const int Pitch = 4; // one cell has diagonals 8 x 4, i.e. 1/16 of 128 x 64
        private const int Width = 1280, Height = 720;
        public enum Result { Ready, WrongSurface, Edge, Occupied, Locked }

        [Serializable]
        public sealed class Surface
        {
            public string id, label;
            public int elevation;
            public int drawer = -1;
            public bool wardrobe;
            public Rect limits;
        }

        public Surface[] surfaces;
        // A box is expressed in the two horizontal room axes and vertical height, in pixels.
        // Touching faces are legal. Neither the renderer, its shadow nor transparent borders
        // contribute any volume.
        [Serializable]
        public struct Solid
        {
            public Rect footprint;
            public float bottom, top;

            public bool Overlaps(Solid b) => bottom<b.top && b.bottom<top && footprint.Overlaps(b.footprint);
        }

        public Solid[] furniture;
        public static Vector2 UV(Vector2Int p) => new Vector2(p.y+p.x*.5f,p.y-p.x*.5f);
        public static Vector2Int Snap(Drop d, Vector2Int raw)
        {
            var origin = new Vector2Int(640,610);
            Vector2 axes = UV(raw+d.anchor-origin);
            int u = Mathf.RoundToInt(axes.x/Pitch)*Pitch;
            int v = Mathf.RoundToInt(axes.y/Pitch)*Pitch;
            return origin + new Vector2Int(u-v,(u+v)/2) - d.anchor;
        }

        public static Rect Foot(Drop d, Vector2Int pivot)
        {
            var box = d.support;
            box.position += UV(pivot);
            return box;
        }

        private static bool Inside(Rect outer, Rect inner) =>
            inner.xMin>=outer.xMin && inner.xMax<=outer.xMax &&
            inner.yMin>=outer.yMin && inner.yMax<=outer.yMax;

        private Solid Volume(Drop d, Vector2Int p, int index, int slide=0)
        {
            var s=surfaces[index];
            var b=Foot(d,p);
            float z=s.elevation;
            if(s.id=="Wall")
            {
                // A wall hanging occupies width along the wall and height above the skirting.
                z=-94-b.yMax;
                b=Rect.MinMaxRect(p.x+d.ink.xMin-94,-94,p.x+d.ink.xMax-94,-91);
            }
            else b.position+=new Vector2(z-slide,z);
            return new Solid { footprint=b,bottom=z,top=z+d.height };
        }

        private bool SupportedByFloor(Drop d,Vector2Int p,Rect b)
        {
            // Main floor plus entry strip. The furniture is checked at its base, not its projection.
            if(b.xMin<546 || b.xMax>930 || b.yMin< -94 || b.yMax>418 ||
                (b.yMax>290 && b.xMin<674)) return false;
            var box=Volume(d,p,0);
            foreach(var part in furniture) if(part.Overlaps(box)) return false;
            return true;
        }

        public bool Fits(Drop item, Vector2Int pivot, int index)
        {
            var s = surfaces[index];
            var b = Foot(item,pivot);
            if (index==0)
            {
                if (!SupportedByFloor(item,pivot,b)) return false;
            }
            else if (!Inside(s.limits,b)) return false;

            var bounds = item.ink;
            bounds.position += pivot;
            if (bounds.xMin<0 || bounds.xMax>Width || bounds.yMin<0 || bounds.yMax>Height) return false;
            // Mask the parts hidden behind the wardrobe and the desk side panel.
            // For a projected box, screen x ranges from Umin-Vmax to Umax-Vmin.
            if (s.id=="Desk" && (b.xMin-b.yMax<478 || b.xMax-b.yMin>706 || bounds.xMin<477)) return false;
            if (s.id=="Nightstand" && (b.xMin-b.yMax<711 || b.xMax-b.yMin>816)) return false;
            // The peg is an actual single hook. Headphones can also rest on flat surfaces.
            if (s.id=="Hook") return Mathf.Abs(pivot.x-669)<=3 && Mathf.Abs(pivot.y-236)<=3;
            if (s.id=="Hutch" && bounds.yMin<31) return false;
            bool shelf = s.id=="UpperShelf" || s.id=="LowerShelf";
            bool wall = s.id=="Wall";
            if (index==0) return true;
            if (!shelf && !wall && s.drawer<0) return true;
            // Upright objects may extend up from the supporting plane. Inside a compartment
            // their silhouettes must also clear the sides, shelf above and front lip.
            foreach (var pixel in item.opaque)
            {
                int x=pivot.x+pixel.x, y=pivot.y+pixel.y;
                float u=y+x*.5f, v=y-x*.5f;
                if (shelf && (x<380 || x>467 || u<s.limits.xMax-35 || u>s.limits.xMax)) return false;
                if (wall && (x<790 || x>1020 || v< -285 || v>(x<954 ? -191 : -100))) return false;
                if (s.drawer>=0 && (u>s.limits.xMax || v>s.limits.yMax)) return false;
            }
            return true;
        }

        public bool Intersects(Drop a, Vector2Int ap, int ai, Drop b, Vector2Int bp, int bi,int slide=0)
        {
            if(a==b) return false;
            // The wheels and seat can slide below an elevated object. The backrest is narrower.
            if (a.chair && bi!=0) return InPath(a,ap,Volume(b,bp,bi,surfaces[bi].id=="Tray"?slide:0));
            if (b.chair && ai!=0) return InPath(b,bp,Volume(a,ap,ai,surfaces[ai].id=="Tray"?slide:0));
            // Separate drawers are never extended together. Their fronts and travel are checked
            // against the floor when opening, not reserved on the ground while closed.
            if(ai!=bi && (surfaces[ai].drawer>=0 || surfaces[bi].drawer>=0)) return false;
            return Volume(a,ap,ai,surfaces[ai].id=="Tray"?slide:0)
                .Overlaps(Volume(b,bp,bi,surfaces[bi].id=="Tray"?slide:0));
        }

        private static bool InPath(Drop d,Vector2Int p,Solid path)
        {
            var b=Foot(d,p);
            if(d.height<=path.bottom || !path.footprint.Overlaps(b)) return false;
            // At keyboard height only the backrest of the chair can touch the sliding board.
            if(d.chair && path.bottom>=50)
                return Rect.MinMaxRect(b.xMax-12,b.yMin+5,b.xMax,b.yMax-5).Overlaps(path.footprint);
            return true;
        }

        private Solid DrawerPath(int i)
        {
            var s=Array.Find(surfaces,t=>t.drawer==i);
            var rect=s.limits;
            rect.position+=Vector2.one*s.elevation;
            rect=Rect.MinMaxRect(rect.xMin-2,rect.yMin-2,rect.xMax+2,rect.yMax+2);
            return new Solid { footprint=rect,bottom=s.elevation-14,top=s.elevation+18 };
        }

        private static Solid TrayPath(int slide) => new Solid {
            footprint=Rect.MinMaxRect(586,-38,644-slide,30), bottom=54,top=75 };

        public bool CanExtend(WarmOakDemo room,int drawer)
        {
            var path=drawer<0 ? TrayPath(0) : DrawerPath(drawer);
            foreach(var d in room.Movable)
                if(d.zone==0 && InPath(d,d.location,path)) return false;
            return true;
        }

        // Below the headboard line the right-hand wall has room for just one picture
        // column. Keep the same height and slide at most four steps to a valid column.
        public Vector2Int GuidePicture(Drop d,Vector2Int p)
        {
            if(p.x<994 || p.x>1030) return p;
            foreach(int i in d.allowed)
            {
                var wall=surfaces[i];
                if(wall.id!="Wall" || !wall.limits.Contains(UV(p+d.anchor)) || Fits(d,p,i)) continue;
                for(int delta=4;delta<=16;delta+=4)
                {
                    var step=new Vector2Int(delta,delta/2);
                    if(Fits(d,p-step,i)) return p-step;
                    if(Fits(d,p+step,i)) return p+step;
                }
            }
            return p;
        }

        // A full keyboard only has a single row of valid anchors on this narrow shelf.
        // Clamp to the nearest complete grid cell on the board before testing occupancy.
        public Vector2Int GuideTray(Drop d,Vector2Int p)
        {
            var center=UV(p+d.anchor);
            foreach(int i in d.allowed)
            {
                var area=surfaces[i];
                if(area.id!="Tray" || !area.limits.Contains(center)) continue;
                var b=Foot(d,p);
                int du=Pitch*Mathf.Clamp(0,Mathf.CeilToInt((area.limits.xMin-b.xMin)/Pitch),
                    Mathf.FloorToInt((area.limits.xMax-b.xMax)/Pitch));
                int dv=Pitch*Mathf.Clamp(0,Mathf.CeilToInt((area.limits.yMin-b.yMin)/Pitch),
                    Mathf.FloorToInt((area.limits.yMax-b.yMax)/Pitch));
                return p+new Vector2Int(du-dv,(du+dv)/2);
            }
            return p;
        }

        public Result Resolve(WarmOakDemo room, Drop d, Vector2Int snapped, out int zone)
        {
            zone=-1;
            var center=UV(snapped+d.anchor);
            // Prefer the visible tray over the scene behind it. Closed drawers are not surfaces.
            for (int i=surfaces.Length-1; i>=1; i--)
            {
                var s=surfaces[i];
                if (!s.limits.Contains(center)) continue;
                if (s.id=="Wall" && snapped.x+d.anchor.x<790) continue;
                if (s.drawer>=0 && !room.DrawerReady(s.drawer)) continue;
                if (s.id=="Tray" && !room.TrayOpen) continue;
                zone=i;
                break;
            }
            if (zone<0) zone=0;
            var area=surfaces[zone];
            if (area.wardrobe && !room.Open) return Result.Locked;
            if (Array.IndexOf(d.allowed,zone)<0) return Result.WrongSurface;
            if (!Fits(d,snapped,zone)) return Result.Edge;
            if(zone==0)
            {
                if(InPath(d,snapped,TrayPath(room.TraySlide))) return Result.Occupied;
                if(room.ActiveDrawer>=0 && InPath(d,snapped,DrawerPath(room.ActiveDrawer))) return Result.Occupied;
            }
            foreach (var other in room.Movable)
                if (Intersects(d,snapped,zone,other,other.location,other.zone,room.TraySlide)) return Result.Occupied;
            return Result.Ready;
        }
    }
}
