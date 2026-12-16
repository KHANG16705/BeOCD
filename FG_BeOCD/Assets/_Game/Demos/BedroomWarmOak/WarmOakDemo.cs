using System;
using BeOCD.DragDrop;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BeOCD.WarmOak
{
    [ExecuteAlways]
    public sealed class WarmOakDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class Drawer
        {
            public string id;
            public Vector2Int corner;
            public int width, height, depth;
            public bool wardrobe;
            public Vector3 Handle(int travel) => World(corner.x+width/2+travel,corner.y-width/4+height/2+travel/2);
            public bool Hit(Vector2Int p)
            {
                int x=p.x-corner.x, y=2*(p.y-corner.y)+x;
                return x>=0 && x<width && y>=0 && y<2*height;
            }
        }

        [Serializable]
        public sealed class Drop
        {
            public SpriteRenderer item;
            public Vector3 start;
            public string label;
            public Rect support;
            public int height;
            public bool chair;
            public Vector2Int anchor;
            public int[] allowed;

            [NonSerialized] public Vector2Int location;
            [NonSerialized] public int zone;
            [NonSerialized] public RectInt ink;
            [NonSerialized] public Vector2Int[] opaque;
            [NonSerialized] public Color32[] pixels;
            [NonSerialized] public int width;
            [NonSerialized] public Vector2Int pivot;
            [NonSerialized] public SpriteRenderer shadow;

            public void Prepare()
            {
                var s=item.sprite;
                pivot=Vector2Int.RoundToInt(s.pivot);
                width=s.texture.width;
                pixels=s.texture.GetPixels32();
                var points=new List<Vector2Int>();
                int l=width, r=-width, t=s.texture.height, b=-t;
                for(int i=0;i<pixels.Length;i++)
                {
                    if(pixels[i].a==0) continue;
                    int x=i%width-pivot.x, y=pivot.y-1-i/width;
                    points.Add(new Vector2Int(x,y));
                    l=Math.Min(l,x); r=Math.Max(r,x);
                    t=Math.Min(t,y); b=Math.Max(b,y);
                }
                opaque=points.ToArray();
                ink=new RectInt(l,t,r-l+1,b-t+1);
            }

            public bool Contains(Vector2Int p)
            {
                var pos=Pixel(item.transform.position);
                int x=p.x-pos.x+pivot.x, y=pos.y+pivot.y-p.y-1;
                return x>=0 && x<width && y>=0 && y*width+x<pixels.Length && pixels[y*width+x].a>=64;
            }
        }

        public Camera roomCamera;
        public SpriteRenderer preview;
        public SpriteRenderer[] panels;
        public Drawer[] drawers;
        public Drop[] drops;
        public Drop chair;
        public Drop[] Movable { get; private set; }
        public WarmOakGrid grid;
        public WarmOakGrid.Result Verdict { get; private set; }
        public int HoverZone { get; private set; } = -1;
        private float dwell;
        private int hoverDrawer = -1;
        private const int PPU=128, Closed=46, HeldOrder=3000;
        private static readonly Vector3 Rail=new Vector3(2,1,0)/PPU;
        public static Vector3 World(int x,int y) => new Vector3(x-640,610-y,0)/PPU;
        public static Vector2Int Pixel(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x*PPU)+640,610-Mathf.RoundToInt(p.y*PPU));

        private RoomDrag<Drop,Placement> drag;
        private Drop held => drag?.Item;
        private struct Placement : IDropPlan
        {
            public Vector2Int location;
            public int zone;
            public WarmOakGrid.Result verdict;
            public bool Accepted => verdict==WarmOakGrid.Result.Ready;
        }
        [NonSerialized] private WarmOakDetails details;
        private Vector3 doorOrigin, press;
        private int priorStep;
        private float progress, drawerProgress;
        private bool doorGrabbed, doorMoved, resetDown, toggleDown;
        public int Step { get; private set; }
        public int Goal { get; private set; }
        public int ActiveDrawer { get; private set; }=-1;
        public int DrawerGoal { get; private set; }=-1;
        public int Travel { get; private set; }
        public bool Open => Step==0 && Goal==0 && !doorGrabbed;
        public bool IsHeld(Drop d) => held==d;
        public bool DrawerReady(int index) => index>=0 && ActiveDrawer==index && DrawerGoal==index && Travel==drawers[index].depth;

        private const int Retracted=32;
        public int TraySlide { get; private set; }
        private int trayGoal, oldSlide;
        private float slideProgress;
        private bool pulling, trayMoved, keyDown;
        private string message;
        private float until;
        public bool TrayOpen => TraySlide==0 && trayGoal==0 && !pulling;

        private bool CanOpen(int index)
        {
            if(grid.CanExtend(this,index)) return true;
            message=index<0 ? "Dời vật chắn trước khay bàn phím" : "Dời vật chắn trước ngăn kéo";
            until=Time.unscaledTime+1.6f;
            return false;
        }

        private void SetSlide(float travel)
        {
            slideProgress=Mathf.Clamp(travel,0,Retracted);
            int step=2*Mathf.RoundToInt(slideProgress/2);
            if(step==TraySlide) return;
            TraySlide=step;
            details.SlideTray(step);
            foreach(var d in Movable)
                if(grid.surfaces[d.zone].id=="Tray" && d!=held) Restore(d);
        }

        private void ToggleTray()
        {
            if(trayGoal==0) trayGoal=Retracted;
            else if(CanOpen(-1)) trayGoal=0;
        }

        private void Pull(Vector2Int px,bool down)
        {
            Vector2Int delta=px-Pixel(press);
            float move=(delta.x+delta.y*.5f)/1.25f;
            trayMoved|=Mathf.Abs(move)>2;
            if(trayMoved && (move<=0 || CanOpen(-1))) SetSlide(oldSlide-move);
            if(down) return;
            pulling=false;
            if(trayMoved) trayGoal=TraySlide<Retracted/2 ? 0 : Retracted;
            else ToggleTray();
        }

        private void OnEnable()
        {
            foreach(var r in GetComponentsInChildren<SpriteRenderer>())
                if(r.sprite) BindTexture(r);
        }

        private static void BindTexture(SpriteRenderer r)
        {
            var properties=new MaterialPropertyBlock();
            r.GetPropertyBlock(properties);
            properties.SetTexture("_MainTex",r.sprite.texture);
            r.SetPropertyBlock(properties);
        }

        internal SpriteRenderer NewSprite(string label,Sprite sprite,int order)
        {
            var r=new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform,false);
            r.sharedMaterial=preview.sharedMaterial;
            r.sprite=sprite;
            r.sortingOrder=order;
            BindTexture(r);
            return r;
        }

        private void Awake()
        {
            if(!Application.IsPlaying(gameObject)) return;
            drag=new RoomDrag<Drop,Placement>(Pixel,ResolvePlacement,PlaceItem,restore:EndPreview,threshold:0,itemName:d=>d.label);
            // The front bed frame occludes wheels parked in the aisle beside the desk.
            transform.Find("Room/FF_BED").GetComponent<SpriteRenderer>().sortingOrder=1400;
            Movable=new Drop[drops.Length+1];
            drops.CopyTo(Movable,0);
            Movable[drops.Length]=chair;
            doorOrigin=panels[0].transform.position;
            foreach(var d in Movable)
            {
                d.Prepare();
                d.shadow=NewSprite("Contact "+d.item.name,d.item.sprite,0);
                d.shadow.color=new Color(.11f,.045f,.10f,.29f);
            }
            details=new WarmOakDetails(this);
            ResetRoom();
        }

        private void OnDestroy() { details?.Dispose(); }

        private void ResetRoom()
        {
            drag.Cancel();
            doorGrabbed=false;
            preview.enabled=false;
            Goal=Travel=0;
            HoverZone=hoverDrawer=-1;
            ActiveDrawer=DrawerGoal=-1;
            drawerProgress=0;
            details.Hide();
            pulling=false;
            until=0;
            trayGoal=Retracted;
            SetDoor(0);
            foreach(var d in Movable)
            {
                d.zone=0;
                d.location=Pixel(d.start);
                Restore(d);
            }
            TraySlide=-1;
            SetSlide(Retracted);
        }

        private void Restore(Drop d)
        {
            var area=grid.surfaces[d.zone];
            bool tray=area.id=="Tray";
            int shift=tray ? TraySlide : 0;
            d.item.transform.position=World(d.location.x-shift,d.location.y-shift/2);
            // Sort by the contact point, not by the order in which objects were picked.
            var foot=WarmOakGrid.Foot(d,d.location);
            int depth=Mathf.RoundToInt(foot.center.x+foot.center.y);
            bool behindBed=foot.xMax<=738 && foot.yMin<100;
            int order=d.zone==0 ? (behindBed?500:1000)+depth : area.id=="Bed" ? 1410+depth/10 : area.drawer>=0 ? 380+depth/16 :
                area.wardrobe ? 180+depth/20 : tray ? 65+depth/20 :
                area.id=="Wall" ? 20 : 100+depth/10;
            d.item.sortingOrder=order;
            d.item.color=Color.white;
            d.item.enabled=(area.drawer<0 || DrawerReady(area.drawer)) && shift==0;
            d.shadow.enabled=area.drawer<0 && !d.chair && shift==0;
            d.shadow.transform.position=d.item.transform.position+new Vector3(1,-2,0)/PPU;
            d.shadow.sortingOrder=order-1;
        }

        private void SetDoor(float value)
        {
            progress=Mathf.Clamp(value,0,Closed);
            Step=Mathf.RoundToInt(progress);
            panels[1].transform.position=doorOrigin+Rail*Mathf.Max(0,Step-Closed/2);
            panels[2].transform.position=doorOrigin+Rail*Step;
        }

        private bool OnDoor(Vector3 pointer)
        {
            Vector3 local=(pointer-doorOrigin)*PPU;
            float depth=-local.y+local.x*.5f-24f;
            return local.x>=0 && local.x<48+2*Step && depth>=0 && depth<182;
        }

        private bool WardrobeDrawer => ActiveDrawer>=0 && drawers[ActiveDrawer].wardrobe;
        private void MoveDrawer()
        {
            if(ActiveDrawer<0)
            {
                if(DrawerGoal<0) return;
                ActiveDrawer=DrawerGoal;
            }
            int i=ActiveDrawer;
            int target=DrawerGoal==i ? drawers[i].depth : 0;
            drawerProgress=Mathf.MoveTowards(drawerProgress,target,260f*Time.unscaledDeltaTime);
            int next=2*Mathf.RoundToInt(drawerProgress/2);
            if(next==Travel && next!=0) return;
            Travel=next;
            if(Travel==0 && target==0)
            {
                ActiveDrawer=-1;
                drawerProgress=0;
                details.Hide();
            }
            else if(Travel!=0) details.Show(i,Travel);
            foreach(var d in Movable)
                if(grid.surfaces[d.zone].drawer==i && held!=d) Restore(d);
        }

        private void ToggleDoor()
        {
            if(WardrobeDrawer || (DrawerGoal>=0 && drawers[DrawerGoal].wardrobe)) DrawerGoal=-1;
            Goal=Goal==0 ? Closed : 0;
        }

        private bool Accessible(Drop d)
        {
            var here=grid.surfaces[d.zone];
            return (here.id!="Tray" || TrayOpen) && (!here.wardrobe || Open) && (here.drawer<0 || DrawerReady(here.drawer));
        }

        // A held item never chooses a drawer on its own. Hover the actual handle to open it.
        private void HoverHandle(Vector2Int px)
        {
            int hovered=-1;
            if(trayGoal==Retracted && details.HitTray(px))
            {
                foreach(int index in held.allowed)
                    if(grid.surfaces[index].id=="Tray" && CanOpen(-1)) trayGoal=0;
            }
            if (!details.Hit(px.x,px.y))
            {
                foreach (int index in held.allowed)
                {
                    int i=grid.surfaces[index].drawer;
                    if (i<0 || i==DrawerGoal || (drawers[i].wardrobe && !Open)) continue;
                    if (drawers[i].Hit(px)) { hovered=i; break; }
                }
            }
            if (hovered!=hoverDrawer) { hoverDrawer=hovered; dwell=0; }
            if (hovered<0) return;
            dwell+=Time.unscaledDeltaTime;
            if (dwell>=.28f && CanOpen(hovered)) DrawerGoal=hovered;
        }

        private bool StartPick(Vector2Int px)
        {
            // Hit only visible alpha, with a small tolerance for thin objects such as the headphones.
            bool behind=drag.Shift;
            Drop hit=null;
            for(int radius=0;radius<=2 && hit==null;radius++)
            {
                foreach(var d in Movable)
                {
                    if(!d.item.enabled || !Accessible(d)) continue;
                    if(hit!=null && (behind ? d.item.sortingOrder>=hit.item.sortingOrder :
                        d.item.sortingOrder<=hit.item.sortingOrder)) continue;
                    if(grid.surfaces[d.zone].drawer>=0 && details.Covers(px.x,px.y)) continue;
                    if(d.item.sortingOrder<360 && details.Hit(px.x,px.y)) continue;
                    bool found=false;
                    for(int dx=-radius;dx<=radius && !found;dx++)
                        for(int dy=-radius;dy<=radius;dy++)
                            if(d.Contains(px+new Vector2Int(dx,dy))) { found=true; break; }
                    if(found) hit=d;
                }
            }
            if(hit==null) return false;
            drag.BeginWorld(hit,hit.item.transform.position);
            hit.item.sortingOrder=HeldOrder;
            hit.shadow.enabled=false;
            hoverDrawer=-1;
            details.DrawFootprint(hit.support);
            BindTexture(preview);
            return true;
        }

        private void ClickFurniture(Vector3 pointer,Vector2Int px)
        {
            if(details.Hit(px.x,px.y))
            {
                DrawerGoal=-1;
                return;
            }
            if(details.HitTray(px))
            {
                pulling=true;
                trayMoved=false;
                oldSlide=TraySlide;
                press=pointer;
                return;
            }
            if(OnDoor(pointer))
            {
                if(WardrobeDrawer) { ToggleDoor(); return; }
                press=pointer;
                priorStep=Step;
                doorMoved=false;
                doorGrabbed=true;
                return;
            }
            for(int i=0;i<drawers.Length;i++)
            {
                var dr=drawers[i];
                if(dr.wardrobe && !Open || !dr.Hit(px)) continue;
                if(DrawerGoal==i) DrawerGoal=-1;
                else if(CanOpen(i)) DrawerGoal=i;
                return;
            }
        }

        private void Update()
        {
            if(!Application.IsPlaying(gameObject)) return;
            drag.Read(roomCamera);
            var keys=Keyboard.current;
            bool down=drag.Down;
            bool reset=keys?.rKey.isPressed==true;
            bool toggle=keys?.tKey.isPressed==true;
            bool newReset=reset && !resetDown, newToggle=toggle && !toggleDown;
            resetDown=reset;
            toggleDown=toggle;
            if(newReset) { ResetRoom(); return; }
            if(drag.EscapeHeld) { Cancel(); return; }
            bool key=keys?.kKey.isPressed==true;
            if(held==null && !doorGrabbed && !pulling)
            {
                if(newToggle) ToggleDoor();
                if(key && !keyDown) ToggleTray();
            }
            keyDown=key;
            if(!pulling && slideProgress!=trayGoal)
                SetSlide(Mathf.MoveTowards(slideProgress,trayGoal,180f*Time.unscaledDeltaTime));
            MoveDrawer();
            if(!doorGrabbed && !WardrobeDrawer && progress!=Goal)
                SetDoor(Mathf.MoveTowards(progress,Goal,105f*Time.unscaledDeltaTime));

            if(!drag.Inside)
            {
                if(!down) Cancel();
                return;
            }
            Vector3 pointer=drag.World;
            if(pulling) { Pull(Pixel(pointer),down); return; }

            if(doorGrabbed)
            {
                float along=Vector3.Dot(pointer-press,Rail)/Rail.sqrMagnitude;
                doorMoved|=Mathf.Abs(along)>=1.5f;
                if(doorMoved) SetDoor(priorStep+along);
                if(!down)
                {
                    doorGrabbed=false;
                    Goal=doorMoved ? Step : priorStep<Closed/2 ? Closed : 0;
                }
                return;
            }
            if(held==null)
            {
                if(!drag.Pressed) return;
                var px=drag.Point;
                if(!StartPick(px)) { ClickFurniture(pointer,px); return; }
            }
            if(down) HoverHandle(drag.Point);
            // Drawer and tray geometry can change while holding the pointer still.
            drag.Step(geometryChanged:true);
            if(!drag.Active) return;
            var plan=drag.Preview;
            Verdict=plan.verdict;
            HoverZone=plan.zone;
            bool ok=plan.Accepted;
            var p=plan.location;
            held.item.transform.position=preview.transform.position=World(p.x,p.y);
            preview.enabled=true;
            preview.color=ok ? new Color(.40f,1,.68f) : new Color(1,.29f,.17f);
            held.item.color=ok ? new Color(1,1,1,.89f) : new Color(1,.53f,.51f,.83f);
        }

        private Placement ResolvePlacement(Drop item,Vector2Int pointer)
        {
            var p=WarmOakGrid.Snap(item,pointer+drag.Offset);
            p=grid.GuidePicture(item,p);
            if(TrayOpen) p=grid.GuideTray(item,p);
            var result=grid.Resolve(this,item,p,out int zone);
            return new Placement { location=p,zone=zone,verdict=result };
        }

        private void PlaceItem(Drop item,Placement plan)
        {
            item.location=plan.location;
            item.zone=plan.zone;
            EndPreview(item);
        }

        private void EndPreview(Drop item)
        {
            HoverZone=hoverDrawer=-1;
            Restore(item);
            preview.enabled=false;
        }

        private void Cancel()
        {
            if(pulling)
            {
                pulling=false;
                SetSlide(oldSlide);
            }
            drag?.Cancel();
            if(doorGrabbed)
            {
                doorGrabbed=false;
                Goal=priorStep;
                SetDoor(priorStep);
            }
        }

        private GUIStyle caption;
        private void OnGUI()
        {
            if(!Application.IsPlaying(gameObject)) return;
            if(held==null || HoverZone<0)
            {
                string text=drag?.Caption(Time.unscaledTime<until?message:null);
                if(!string.IsNullOrEmpty(text)) GUI.Box(new Rect(Screen.width/2-210,Screen.height-44,420,32),text);
                return;
            }
            caption ??= new GUIStyle(GUI.skin.box) { alignment=TextAnchor.MiddleCenter };
            caption.fontSize=Mathf.Clamp(Screen.height/48,12,22);
            string hint=hoverDrawer>=0 ? "Giữ để mở ngăn" : Verdict switch
            {
                WarmOakGrid.Result.Ready => grid.surfaces[HoverZone].label,
                WarmOakGrid.Result.Locked => "Mở hết cửa tủ trước (T)",
                WarmOakGrid.Result.WrongSurface => "Chọn bề mặt khác",
                WarmOakGrid.Result.Occupied => "Vướng đồ khác",
                _ => "Không đủ chỗ"
            };
            float width=Mathf.Min(Screen.width-12,caption.fontSize*33);
            GUI.Box(new Rect((Screen.width-width)/2,Screen.height-caption.fontSize*2.8f,width,caption.fontSize*2.2f),
                drag.Caption(hint),caption);
        }

        private void OnApplicationFocus(bool focus) { if(!focus) Cancel(); }
        private void OnDisable() => Cancel();
    }
}
