using System.Collections.Generic;
using BeOCD.BathV2;
using UnityEngine;
using P=UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        bool Tracking=>Focus&&moving&&Held>=0;
        BathCanvas dragLayer;
        Sprite DetailArt(int i)=>close[i]?close[i]:props[i];
        Sprite gripSprite;
        Rect grip;
        public Rect CarriedRect=>drag.Carry(grip);
        public bool HasStoragePreview=>Tracking&&plan.error==null&&plan.open==0&&Owner(plan.p.s)==View;
        public Spot PreviewSpot=>plan.p;

        static Rect IconRect(Sprite s,Rect slot){
            float scale=Mathf.Min(2f,86f/Mathf.Max(s.texture.width,s.texture.height));
            int w=Mathf.RoundToInt(s.texture.width*scale),h=Mathf.RoundToInt(s.texture.height*scale);
            return new Rect(slot.center.x-w/2,slot.center.y-h/2,w,h);
        }
        void BeginGrip(int i){
            var source=Grid.current[i];
            grip=hits[i];
            if(source.s==Surface.Basket){
                gripSprite=Normal(i);
                grip=IconRect(gripSprite,grip);
                if(!grip.Contains(press))grip.center=press;
            }else if(Owner(source.s)==View&&Focus){
                if(source.rail>=0&&Ceramic(Grid.fit[i])){
                    // A lifted dish returns to its free pose. Keep the relative grip point.
                    var anchor=Rect.PointToNormalized(grip,press);
                    gripSprite=Normal(i);
                    grip=IconRect(gripSprite,grip);
                    grip.position=(Vector2)press-Vector2.Scale(anchor,grip.size);
                    grip.position=P.RoundToInt(grip.position);
                }else gripSprite=source.rail>=0?Art(Grid.fit[i]):DetailArt(i);
            }else gripSprite=props[i];
        }

        // Only expand the pick point inside the same compartment, after exact alpha picking.
        int PickTool(P p){
            int exact=Pick(p);
            if(exact>=0||!Focus||!(FittedView?FitArea:Detail).Contains(p))return exact;
            int rail=FittedView?RailAt(p):-1;
            int best=10,result=-1;
            for(int j=layers.Count-1;j>=0;j--){
                var a=layers[j];
                if(!a.sprite)continue;
                if(a.id<0)break;
                var q=Grid.current[a.id];
                if(Owner(q.s)!=View||(FittedView?q.rail!=rail:!Zone(q.s).Contains(p)))continue;
                if(p.x<a.rect.xMin-3||p.x>=a.rect.xMax+3||p.y<a.rect.yMin-3||p.y>=a.rect.yMax+3)continue;
                for(int x=-3;x<=3;x++)for(int y=-3;y<=3;y++){
                    int d=x*x+y*y;
                    if(d<best&&Ink(a.sprite,a.rect,p+new P(x,y))){result=a.id;best=d;}
                }
            }
            return result;
        }

        // No inventory change is possible during a drag. Commit still checks the live grid.
        readonly List<(Spot spot,Vector2 center)> places=new List<(Spot,Vector2)>(64);
        Surface cachedZone;
        int cachedItem=-1;
        string rejected;
        void BuildPlaces(int i,Surface s){
            cachedItem=i;cachedZone=s;places.Clear();
            rejected="Không vừa ngăn";
            if(!Allowed(i,s)){rejected=Tray(s)?"Sai ngăn dụng cụ":"Sai tầng tủ";return;}
            var a=Grid.areas[(int)s];
            int halfU=Grid.size[i].x/2,halfV=Grid.size[i].y/2;
            int left=(a.l+halfU+3)/4*4,right=(a.r-halfU)/4*4;
            for(int u=left;u<=right;u+=4)
            for(int v=(a.t+halfV+3)/4*4;v<=a.b-halfV;v+=4){
                var q=Grid.Place(i,s,u,v);
                var error=Grid.Error(i,q);
                if(error!=null){rejected=error;continue;}
                places.Add((q,DetailRect(i,q).center));
            }
            // Two tools share these bins. On entry leave room for the partner.
            // Inside the bin all legal 4-unit positions remain available.
            if(Grid.current[i].s!=s&&(s==Surface.Tray5||s==Surface.Tray6||s==Surface.Tray7||s==Surface.Tray10)){
                bool bothEdges=places.Count>1&&places[0].spot.u==left&&places[places.Count-1].spot.u==right;
                if(bothEdges)for(int k=places.Count-1;k>=0;k--){
                    int u=places[k].spot.u;
                    if(u!=left&&u!=right)places.RemoveAt(k);
                }
            }
        }
        Plan StorageTarget(int i,P p){
            foreach(var s in Zones[View]){
                if(!Zone(s).Contains(p))continue;
                if(cachedItem!=i||cachedZone!=s)BuildPlaces(i,s);
                if(places.Count==0)return new Plan{open=-1,error=rejected};
                Vector2 aim=p;
                if(moving&&Grid.current[i].s==s)aim+=grip.center-(Vector2)press;
                float best=float.PositiveInfinity;
                Spot target=default;
                foreach(var pair in places){
                    float score=(pair.center-aim).sqrMagnitude;
                    if(score<best){target=pair.spot;best=score;}
                }
                // One canvas pixel of hysteresis on the previous valid cell.
                if(moving&&plan.error==null&&plan.p.s==s){
                    Vector2 prev=DetailRect(i,plan.p).center;
                    if((prev-aim).sqrMagnitude<=best+2*Vector2.Distance(prev,DetailRect(i,target).center))
                        target=plan.p;
                }
                return new Plan{p=target};
            }
            return new Plan{open=-1,error="Thả vào trong ngăn"};
        }
        void Outline(Rect r,int color){
            dragLayer.Fill(new Rect(r.x,r.y,r.width,2),color);
            dragLayer.Fill(new Rect(r.x,r.yMax-2,r.width,2),color);
            dragLayer.Fill(new Rect(r.x,r.y,2,r.height),color);
            dragLayer.Fill(new Rect(r.xMax-2,r.y,2,r.height),color);
        }
        void DragFeedback(){
            if(dragLayer==null){
                dragLayer=new BathCanvas(transform,roomCamera);
                dragLayer.root.gameObject.name="Kitchen • Drag";
                dragLayer.root.GetComponent<Canvas>().sortingOrder=2;
            }
            dragLayer.Begin();
            bool valid=plan.error==null;
            var q=plan.p;
            if(HasStoragePreview){
                if(q.rail>=0)DrawRailPreview(q);
                else{
                    var r=DetailRect(Held,q);
                    dragLayer.Image(r,DetailArt(Held),new Color(.74f,1,.83f,.85f));
                    Outline(r,0x78ecb0);
                }
            }else if(!valid&&FittedView&&RailAt(cursor)>=0){
                MarkRail(Grid.rails[RailAt(cursor)],Bad);
            }else if(q.s==Surface.Basket)Outline(Slot(plan.slot),valid?Good:Bad);
            else if(plan.open==0)RoomMarker(dragLayer,Held,q,valid);
            else if(plan.open>0){
                var point=Handle(plan.open);
                Outline(new Rect(point.x-22,point.y-11,44,22),Light);
            }
            var carried=CarriedRect;
            bool overTarget=HasStoragePreview&&DetailRect(Held,q).Contains(carried.center);
            var tint=HasStoragePreview?new Color(1,1,1,overTarget?.16f:.48f):
                valid||!(FittedView?FitArea:Detail).Contains(cursor)?Color.white:new Color(1,.54f,.44f,.9f);
            // On the dish rack the carried sprite itself turns into the preview.
            if(!TurningDish)dragLayer.Image(carried,gripSprite,tint);
            dragLayer.Label(new Rect(200,675,880,30),DragHint(),16,valid?0xffead0:Bad);
            dragLayer.End();
        }
        string DragHint(){
            var q=plan.p;
            string destination=plan.error;
            if(destination==null){
                if(plan.open>0)destination="Giữ để mở hoặc thả rồi chọn vị trí";
                else if(q.s==Surface.Basket)destination="Giỏ đồ";
                else if(TurningDish)destination=q.s==Surface.DishesB?"Thả để dựng đĩa":"Thả để úp vào giá";
                else if(HasStoragePreview&&q.rail>=0)
                    destination=q.z>Grid.rails[q.rail].z?"Thả để xếp lồng":"Thả vào rãnh trống";
                else if(HasStoragePreview&&q.z>Grid.areas[(int)q.s].z)destination="Thả lên khăn bên dưới";
                else destination=Grid.names[(int)q.s];
            }
            return Grid.labels[Held]+"   ·   "+destination;
        }
    }
}