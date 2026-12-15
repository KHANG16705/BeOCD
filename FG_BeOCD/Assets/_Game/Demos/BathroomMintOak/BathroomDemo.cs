using UnityEngine;
using UnityEngine.InputSystem;
using P = UnityEngine.Vector2Int;
using View = BeOCD.MintOak.BathCabinet.View;
using Result = BeOCD.MintOak.BathGrid.Result;
using Zone = BeOCD.MintOak.BathGrid.Zone;

namespace BeOCD.MintOak
{
    [ExecuteAlways]
    public sealed class BathroomDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer[] items;
        public string[] labels;
        public SpriteRenderer room,tub,panel;
        public readonly BathGrid grid=new BathGrid();
        public readonly BathCabinet cabinet=new BathCabinet();
        public int Held { get; private set; }=-1;
        public Result Verdict { get; private set; }
        public BathGrid.Spot Target { get; private set; }
        public P CabinetTarget { get; private set; }
        public int Row { get; private set; }
        public bool InRoom => cabinet.view==View.Room;
        readonly Sprite[] backdrops=new Sprite[2];
        readonly Color32[][] alpha=new Color32[40][];
        Color32[] tubInk;
        SpriteRenderer guide;
        readonly Sprite[] outlines=new Sprite[30];
        P offset,press;
        bool wasDown,moved;
        Key lastKey;
        GUIStyle caption;

        public static Vector3 World(P p) => new Vector3(p.x-640,360-p.y,0)/128;
        public static P Pixel(Vector3 p) => new P(Mathf.RoundToInt(p.x*128)+640,360-Mathf.RoundToInt(p.y*128));
        public static int Depth(int index,BathGrid.Spot p)
        {
            if(index==BathGrid.Mat)return 1;
            int depth=100+2*(p.u+p.v)+p.z;
            if(p.zone==Zone.Rim||p.zone==Zone.Water)depth+=1400;
            if(p.zone==Zone.Tray || p.zone==Zone.Seat)depth+=1900;
            return depth;
        }

        // URP 2D may batch distinct sprites using the first atlas on a shared material.
        static void Bind(SpriteRenderer renderer)
        {
            if(!renderer || !renderer.sprite)return;
            var properties=new MaterialPropertyBlock();
            renderer.GetPropertyBlock(properties);
            properties.SetTexture("_MainTex",renderer.sprite.texture);
            renderer.SetPropertyBlock(properties);
        }
        void OnEnable()
        {
            foreach(var r in GetComponentsInChildren<SpriteRenderer>())Bind(r);
        }
        void Awake()
        {
            if(!Application.IsPlaying(gameObject))return;
            for(int i=0;i<items.Length;i++)alpha[i]=items[i].sprite.texture.GetPixels32();
            tubInk=tub.sprite.texture.GetPixels32();
            guide=new GameObject("Support outline").AddComponent<SpriteRenderer>();
            guide.transform.SetParent(transform,false);
            guide.sharedMaterial=room.sharedMaterial;
            guide.sortingOrder=3999;
            backdrops[0]=BathCabinet.Backdrop(View.Mirror);
            backdrops[1]=BathCabinet.Backdrop(View.Vanity);
            Refresh();
        }

        void OnDestroy()
        {
            foreach(var sprite in outlines)if(sprite){Destroy(sprite.texture);Destroy(sprite);}
            foreach(var sprite in backdrops)if(sprite){Destroy(sprite.texture);Destroy(sprite);}
        }

        Sprite Outline(int index)
        {
            if(outlines[index])return outlines[index];
            RectInt foot=BathGrid.Foot(index,default);
            int radius=(foot.width+foot.height)/2+2;
            int w=radius*2,h=radius+(radius%2)+2;
            var t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var pixel=new Color32[w*h];
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++)
            {
                float dx=(x-w/2+.5f)*.5f,dy=y-h/2+.5f;
                float margin=Mathf.Max(Mathf.Abs(dx-dy)-foot.width*.5f,Mathf.Abs(dx+dy)-foot.height*.5f);
                if(margin<=1) pixel[y*w+x]=new Color32(255,255,255,margin>-.5f?(byte)255:(byte)55);
            }
            t.SetPixels32(pixel);t.Apply(false,true);
            return outlines[index]=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),128,0,SpriteMeshType.FullRect);
        }

        void Refresh()
        {
            if(guide)guide.enabled=false;
            room.enabled=tub.enabled=InRoom;
            panel.enabled=!InRoom;
            if(!InRoom){panel.sprite=backdrops[(int)cabinet.view-1];Bind(panel);}
            for(int i=0;i<40;i++)
            {
                var r=items[i];
                r.color=Color.white;
                r.enabled=i<30 ? InRoom : cabinet.Visible(i-30);
                if(i<30)
                {
                    r.transform.position=World(BathGrid.Pivot(i,grid.spots[i]));
                    r.sortingOrder=Depth(i,grid.spots[i]);
                }
                else
                {
                    r.transform.position=World(cabinet.position[i-30]);
                    r.sortingOrder=3000+i;
                }
            }
        }

        public int Pick(P point,bool behind=false)
        {
            int picked=-1;
            bool covered=InRoom && point.x>=0 && point.x<1280 && point.y>=0 && point.y<720
                && tubInk[(719-point.y)*1280+point.x].a>0;
            for(int i=0;i<items.Length;i++)
            {
                var r=items[i];
                if(!r.enabled || (covered && !behind && r.sortingOrder<tub.sortingOrder))continue;
                if(picked>=0 && (behind?r.sortingOrder>=items[picked].sortingOrder:r.sortingOrder<items[picked].sortingOrder))continue;
                var d=point-Pixel(r.transform.position);
                var sprite=r.sprite;
                int x=d.x+Mathf.RoundToInt(sprite.pivot.x), y=Mathf.RoundToInt(sprite.pivot.y)-1-d.y;
                int w=sprite.texture.width;
                if(x>=0&&x<w&&y>=0&&y<sprite.texture.height&&alpha[i][y*w+x].a>0)picked=i;
            }
            return picked;
        }

        void End()
        {
            Held=-1;
            moved=false;
            Refresh();
        }
        void OnApplicationFocus(bool focused){if(!focused && Held>=0)End();}
        void OnDisable(){if(Held>=0)End();}

        void Door(View view)
        {
            cabinet.view=view;
            End();
        }

        void Click(P p)
        {
            if(InRoom)
            {
                int h=2*p.y-p.x;
                if(p.x>=751&&p.x<=845&&h>=-403&&h<=-263)Door(View.Mirror);
                else if(p.x>=686&&p.x<=792&&h>=-74&&h<=68)Door(View.Vanity);
            }
            else if(BathCabinet.MirrorTab.Contains(p))Door(View.Mirror);
            else if(BathCabinet.VanityTab.Contains(p))Door(View.Vanity);
            else if(BathCabinet.CloseTab.Contains(p)||p.x<250||p.x>1030||p.y>612)Door(View.Room);
        }

        void Update()
        {
            if(!Application.IsPlaying(gameObject))return;
            var mouse=Mouse.current;
            var keyboard=Keyboard.current;
            bool down=mouse!=null && mouse.leftButton.isPressed;
            bool pressed=down&&!wasDown;
            wasDown=down;
            Key key=keyboard?.escapeKey.isPressed==true?Key.Escape:
                keyboard?.rKey.isPressed==true?Key.R:keyboard?.mKey.isPressed==true?Key.M:
                keyboard?.lKey.isPressed==true?Key.L:Key.None;
            bool typed=key!=lastKey;
            lastKey=key;
            if(typed && key==Key.Escape)
            {
                if(Held>=0)End();else Door(View.Room);
                return;
            }
            if(typed&&key==Key.R){grid.Reset();cabinet.Reset();End();return;}
            if(typed&&Held<0&&(key==Key.L||key==Key.M))
            {
                var next=key==Key.L ? View.Vanity : View.Mirror;
                Door(cabinet.view==next?View.Room:next);
                return;
            }
            if(!down&&Held<0)return;
            if(mouse==null||!roomCamera.pixelRect.Contains(mouse.position.ReadValue()))
            {
                if(!down&&Held>=0)End();
                return;
            }
            var pointer=Pixel(roomCamera.ScreenToWorldPoint(mouse.position.ReadValue()));
            if(pressed&&Held<0)
            {
                Held=Pick(pointer,keyboard?.shiftKey.isPressed==true);
                if(Held<0){Click(pointer);return;}
                press=pointer;
                offset=Pixel(items[Held].transform.position)-pointer;
            }
            if(Held<0)return;
            moved|=(press-pointer).sqrMagnitude>=4;
            if(!moved){if(!down)End();return;}
            var raw=pointer+offset;
            if(InRoom)
            {
                Verdict=grid.Resolve(Held,raw,out var target);
                Target=target;
                if(!guide.enabled){guide.sprite=Outline(Held);Bind(guide);guide.enabled=true;}
                guide.transform.position=World(target.Pixel);
                guide.color=Verdict==Result.Ready?new Color32(76,255,170,255):new Color32(255,70,48,255);
                for(int j=0;j<30;j++)
                {
                    if(j!=Held&&BathGrid.Parent(grid.spots[j].zone)!=Held)continue;
                    var p=grid.Follow(j,Held,target);
                    items[j].transform.position=World(BathGrid.Pivot(j,p));
                    items[j].sortingOrder=j==Held?4000:4001;
                }
            }
            else
            {
                Verdict=cabinet.Resolve(Held-30,raw,items,out int row,out P snapped);
                Row=row;CabinetTarget=snapped;
                items[Held].transform.position=World(Verdict==Result.Edge?raw:snapped);
                items[Held].sortingOrder=4000;
            }
            items[Held].color=Verdict==Result.Ready ? new Color(.66f,1,.76f,.95f) : new Color(1,.38f,.34f,.85f);
            if(down)return;
            if(Verdict==Result.Ready)
            {
                if(InRoom)grid.Commit(Held,Target);
                else { cabinet.position[Held-30]=CabinetTarget; cabinet.row[Held-30]=Row; }
            }
            End();
        }

        void OnGUI()
        {
            if(!Application.IsPlaying(gameObject)||Event.current.type!=EventType.Repaint)return;
            caption ??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=16,fontStyle=FontStyle.Bold};
            var prev=GUI.matrix;
            var color=GUI.color;
            var view=roomCamera.pixelRect;
            GUI.matrix=Matrix4x4.TRS(new Vector3(view.x,Screen.height-view.yMax,0),Quaternion.identity,
                new Vector3(view.width/1280,view.height/720,1));
            void Label(Rect rect,string text,bool selected)
            {
                GUI.color=selected?new Color32(255,202,126,255):new Color32(61,62,76,255);
                GUI.DrawTexture(rect,Texture2D.whiteTexture);
                GUI.color=Color.white;
                caption.normal.textColor=selected?new Color32(54,34,33,255):new Color32(255,240,214,255);
                GUI.Label(rect,text,caption);
            }
            void Tab(RectInt r,string s,bool on)=>Label(new Rect(r.x,r.y,r.width,r.height),s,on);
            if(!InRoom)
            {
                Tab(BathCabinet.MirrorTab,"Tủ gương   [M]",cabinet.view==View.Mirror);
                Tab(BathCabinet.VanityTab,"Tủ lavabo   [L]",cabinet.view==View.Vanity);
                Tab(BathCabinet.CloseTab,"×",false);
            }
            string hint=InRoom?"M  Tủ gương       L  Tủ lavabo       Shift + kéo  Lấy đồ phía sau       R  Đặt lại":
                "Kéo lên kệ hoặc trả về khay chung để đổi tủ       Esc  Đóng";
            if(Held>=0&&moved)
                hint=labels[Held]+"    ·    "+(Verdict==Result.Blocked?"Vướng đồ khác":Verdict!=Result.Ready?"Không đủ chỗ":
                    InRoom?BathGrid.Labels[(int)Target.zone]:Row==0?"Khay chung":Row%2==1?"Kệ trên":"Kệ dưới")+"      Esc  Hủy";
            Label(new Rect(310,642,660,40),hint,false);
            GUI.matrix=prev;GUI.color=color;
        }
    }
}
