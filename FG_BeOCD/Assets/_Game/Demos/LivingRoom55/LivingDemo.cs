using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BeOCD.DragDrop;
using P = UnityEngine.Vector2Int;
using static BeOCD.LivingRoom.LivingLayout;

namespace BeOCD.LivingRoom
{
    public sealed class LivingDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public Sprite[] sprites;
        public TextAsset manifest;
        public GameObject preview;
        public LivingLayout Grid {get; private set;}
        public RoomDrag<int,MovePlan> Drag {get; private set;}
        readonly Dictionary<string,Sprite> art=new Dictionary<string,Sprite>();
        SpriteRenderer[] props,drawers,lips;
        SpriteRenderer rim;
        readonly List<SpriteRenderer> furniture=new List<SpriteRenderer>();
        readonly List<Sprite> shelfCovers=new List<Sprite>();
        bool? manual;
        bool right,gDown,bDown;
        string message;
        float until;
        public static Vector3 World(P p)=>new Vector3((p.x-640)/128f,(360-p.y)/128f,0);
        public static P Pixel(Vector3 w)=>new P(Mathf.RoundToInt(w.x*128+640),Mathf.RoundToInt(360-w.y*128));
        SpriteRenderer Add(string label,int order,Sprite sprite=null)
        {
            var r=new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform,false);
            r.sortingOrder=order;r.sprite=sprite;
            return r;
        }
        public void BuildPreview()
        {
            Grid=new LivingLayout(manifest.text);
            foreach(Sprite s in sprites)art[s.name]=s;
            void Layer(string name,int order)=>furniture.Add(Add(name,order,art[name]));
            Layer("Room",0);Layer("Trim",520);Layer("Table",1100);Layer("TableFront",1300);
            Layer("Sofa",1700);Layer("SofaFront",2100);Layer("EndTable",2400);
            if(Application.isPlaying)BuildShelfCovers();
            drawers=new SpriteRenderer[4];lips=new SpriteRenderer[4];
            for(int d=0;d<4;d++)
            {
                drawers[d]=Add("Drawer"+d,710,art["Drawer"+d]);
                lips[d]=Add("Lip"+d,890,art["Lip"+d]);
                furniture.Add(drawers[d]);furniture.Add(lips[d]);
            }
            props=Grid.ids.Select(id=>Add(id,1)).ToArray();
            rim=Add("Rim",0,art["Rim"]);
            furniture.Add(rim);
            Render(true);
        }
        // Each shelf hides only the excess pixels from the compartment underneath.
        // Use the room pixels at the same coordinates, before drawing the next row of objects.
        void BuildShelfCovers()
        {
            const int left=598,width=133,height=96;
            for(int row=0;row<4;row++)
            {
                int edge=Height(Surface.Bottom+row)+37;
                int top=268+19+6-edge-36;
                var pixels=art["Room"].texture.GetPixels(left,720-top-height,width,height);
                for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                {
                    int v=742-left-x;
                    int z2=2*(268-top-y)+38+v;
                    if(z2<edge*2 || z2>2*(edge+34))pixels[(height-1-y)*width+x]=Color.clear;
                }
                var tex=new Texture2D(width,height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                tex.SetPixels(pixels);tex.Apply(false);
                var cover=Sprite.Create(tex,new Rect(0,0,width,height),Vector2.up,128,0,SpriteMeshType.FullRect);
                shelfCovers.Add(cover);
                var r=Add("Shelf edge "+row,170+row*100,cover);
                r.transform.position=World(new P(left,top));
                furniture.Add(r);
            }
        }
        void OnDestroy()
        {
            foreach(var s in shelfCovers){Destroy(s.texture);Destroy(s);}
        }
        void Awake()
        {
            if(preview)preview.SetActive(false);
            Drag=new RoomDrag<int,MovePlan>(Pixel,(i,p)=>Grid.Resolve(i,p,Drag.Offset,manual),Commit,
                reject:(i,plan)=>Note("Không đủ chỗ · Đã trả về vị trí cũ"),itemName:i=>Grid.labels[i]);
            BuildPreview();
        }
        void Commit(int i,MovePlan plan)
        {
            Grid.Commit(i,plan);
            until=0;
        }
        void Note(string value){message=value;until=Time.unscaledTime+1.6f;}
        void OnDisable()=>Drag?.Cancel();
        void OnApplicationFocus(bool focused){if(!focused)Drag?.Cancel();}
        public RectInt Bounds(int i)=>Bounds(props[i]);
        static RectInt Bounds(SpriteRenderer r)
        {
            var s=r.sprite;
            P p=Pixel(r.transform.position);
            return new RectInt(p.x-Mathf.RoundToInt(r.flipX?s.rect.width-s.pivot.x:s.pivot.x),p.y-Mathf.RoundToInt(s.rect.height-s.pivot.y),
                (int)s.rect.width,(int)s.rect.height);
        }
        static bool Opaque(SpriteRenderer r,P p)
        {
            if(!r.enabled || !r.sprite)return false;
            var b=Bounds(r);
            if(!b.Contains(p))return false;
            return r.sprite.texture.GetPixel(r.flipX?b.xMax-1-p.x:p.x-b.x,b.yMax-1-p.y).a>.2f;
        }
        public int Pick(P p)
        {
            int slot=Slot(p);
            if(Grid.Bag.Visible && slot>=0)return Grid.Index(Grid.Bag[slot]);
            int best=-1,order=-1;
            for(int i=0;i<props.Length;i++)
            {
                var r=props[i];
                if(!r.enabled || r.sortingOrder<=order)continue;
                if(!Opaque(r,p))continue;
                order=r.sortingOrder;best=i;
            }
            if(best<0)return -1;
            // Resolve the same occluders as the renderer. The basket rim itself selects the basket.
            foreach(var layer in furniture)
                if(layer.sortingOrder>order && Opaque(layer,p))
                {
                    if(layer==rim){best=Grid.stand;order=layer.sortingOrder;}
                    else return -1;
                }
            return best;
        }
        static bool Face(P p,int d,bool open)
        {
            P delta=p-Handle(d,open);
            return Math.Abs(delta.x)<=25 && Math.Abs(delta.y+delta.x*.5f)<=9;
        }
        void Press(P p)
        {
            int i=Pick(p);
            if(Grid.Open>=0 && Face(p,Grid.Open,true) && (i<0 || !Drawer(Grid.Items[i].surface) ||
                (p-Handle(Grid.Open,true)).sqrMagnitude<36))
            {
                Grid.Toggle(Grid.Open);return;
            }
            if(i<0)
            {
                for(int d=0;d<4;d++)
                    if(Face(p,d,false)){Grid.Toggle(d);return;}
                return;
            }
            Drag.Identify(i);until=0;
            var q=Grid.Items[i];
            if(Grid.Bag.Collecting && q.surface!=Surface.Bag)
            {
                var plan=Grid.Store(i);
                if(plan.Accepted)Commit(i,plan);
                else Note("Giỏ đầy hoặc cần lấy đồ bên trong ra trước");
                return;
            }
            manual=null;
            Drag.Begin(i,q.surface==Surface.Bag?p+new P(0,6):q.Pixel);
        }
        void Update()
        {
            bool cancel=Drag.Read(roomCamera);
            bool held=Mouse.current?.rightButton.isPressed==true;
            bool rotate=held && !right;
            right=held;
            var kb=Keyboard.current;
            bool g=kb?.gKey.isPressed==true,b=kb?.bKey.isPressed==true;
            bool collect=g && !gDown, bag=b && !bDown;
            gDown=g;bDown=b;
            if(!cancel && !Drag.Active)
            {
                if(collect)Grid.Bag.SetCollecting(!Grid.Bag.Collecting);
                if(bag)Grid.Bag.SetVisible(!Grid.Bag.Visible);
                if(Drag.EscapePressed)
                {
                    if(Grid.Bag.Visible)Grid.Bag.SetVisible(false);
                    else if(Grid.Open>=0)Grid.Toggle(Grid.Open);
                }
                if(Drag.Pressed)Press(Drag.Point);
            }
            if(Drag.Active)
            {
                int i=Drag.Item;
                if(rotate && Grid.Book(i))
                {
                    var predicted=Grid.Resolve(i,Drag.Point,Drag.Offset,manual);
                    manual=!(manual??((predicted.next??Grid.Items)[i].pose=="flat"));
                }
                Drag.Step(rotate);
            }
            Render(false);
        }

        int Order(Spot p,Spot[] a)
        {
            int depth=p.u+p.v;
            if(Shelf(p.surface))return 80+100*(p.surface-Surface.Bottom)+p.v/2+p.z-Height(p.surface);
            if(p.surface==Surface.Crown)return 521+p.z-180+p.v/4;
            if(Drawer(p.surface))return 720+p.u+(p.v-DrawerV(Grid.Open));
            if(p.surface==Surface.Tray)return Order(a[Grid.tray],a)+1+p.v-a[Grid.tray].v+25;
            if(p.surface==Surface.Stand)return Order(a[Grid.stand],a)+1;
            return p.surface switch {
                Surface.Wall=>525,Surface.Cubby=>510,Surface.TV=>540+p.v/3,
                Surface.Under=>1110+p.v/2,Surface.Table=>1310+depth/2+p.z,
                Surface.Seat=>p.pose=="drape"?2200:1720+depth/2,
                Surface.End=>2410+depth/2+p.z,Surface.Sill=>510,
                _=>p.u>290||p.v>435?3000+depth+p.z:
                    p.u>166 && p.v>330?2150+depth/4+p.z:
                    p.u>165 && p.v>=145?1570+depth/6+p.z:900+depth/4+p.z
            };
        }
        void Render(bool initial)
        {
            bool moving=!initial && Drag.Moving;
            var a=moving && Drag.Preview.Accepted ? Drag.Preview.next:Grid.Items;
            for(int d=0;d<4;d++)drawers[d].enabled=lips[d].enabled=Grid.Open==d;
            for(int i=0;i<a.Length;i++)
            {
                var r=props[i];var q=a[i];
                bool picked=moving && i==Drag.Item;
                bool bad=picked && !Drag.Preview.Accepted;
                if(bad && Grid.Book(i) && manual.HasValue)q.pose=manual.Value?"flat":"upright";
                bool visible=Grid.Visible(q);
                r.enabled=visible||bad;
                if(!r.enabled)continue;
                r.sprite=art[q.SpriteName(Grid.ids[i])];
                r.flipX=!bad && Shelf(q.surface) && Grid.ids[i]=="DinoGreen";
                P pixel=bad?Drag.Point+Drag.Offset:q.Pixel;
                if(!initial && !picked && Grid.Book(i) && (Shelf(q.surface)||q.surface==Surface.Crown))
                {
                    var old=Pixel(r.transform.position);
                    float distance=Vector2.Distance(old,pixel);
                    if(distance<=40 && distance>0)pixel=P.RoundToInt(Vector2.MoveTowards(old,pixel,Math.Max(1,Time.unscaledDeltaTime*95)));
                }
                r.transform.position=World(pixel);
                r.sortingOrder=bad?5000:Order(q,a);
                r.color=bad?new Color(1,.45f,.42f,.86f):picked?new Color(.73f,1,.84f,.94f):Color.white;
            }
            var holder=props[Grid.stand];
            rim.enabled=holder.enabled;
            rim.transform.position=holder.transform.position;
            rim.sortingOrder=holder.sortingOrder+2;
        }
        GUIStyle label;
        void OnGUI()
        {
            if(Grid==null || Event.current.type!=EventType.Repaint)return;
            Rect r=roomCamera.pixelRect;
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(r.x,Screen.height-r.yMax),Quaternion.identity,new Vector3(r.width/1280,r.height/720,1));
            label??=new GUIStyle(GUI.skin.label){fontSize=15,alignment=TextAnchor.MiddleCenter};
            void Text(Rect area,string text)
            {
                GUI.color=new Color(.11f,.1f,.15f,.91f);
                GUI.DrawTexture(area,Texture2D.whiteTexture);GUI.color=Color.white;
                GUI.Label(area,text,label);
            }
            Text(new Rect(22,24,189,34),"Bốn Mùa   ·   "+Grid.Seasons()+" / 4");
            Text(new Rect(1000,24,258,34),(Grid.Bag.Collecting?"G  Dừng gom":"G  Gom đồ")+"     B  Giỏ   "+Grid.Bag.Count+"/6");
            if(Grid.Bag.Visible)
                for(int k=0;k<Grid.Bag.Capacity;k++)
                {
                    Rect slot=new Rect(24,90+90*k,98,86);
                    Text(slot,"");
                    int i=Grid.Index(Grid.Bag[k]);
                    if(i<0 || Drag.Moving && Drag.Item==i)continue;
                    var texture=art[Grid.Items[i].SpriteName(Grid.ids[i])].texture;
                    float scale=Math.Min(1,74f/Math.Max(texture.width,texture.height));
                    Vector2 size=new Vector2(texture.width,texture.height)*scale;
                    GUI.DrawTexture(new Rect(slot.center-size/2,size),texture);
                }
            string detail=Time.unscaledTime<until?message:Drag.Moving && Grid.Book(Drag.Item)?
                "Chuột phải để xoay    ·    Esc để hủy":null;
            string hint=Drag.Caption(detail)??(Grid.Open>=0?"Nhấn tay nắm để đóng ngăn":"Kéo bằng chuột trái    ·    Nhấn tay nắm để mở ngăn");
            Text(new Rect(300,670,680,34),hint);
            GUI.matrix=old;
        }
    }
}
