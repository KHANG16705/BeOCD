using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD.MintOak
{
    // Both doors share a staging tray. Rows 1-2 are the mirror, rows 3-4 the vanity.
    public sealed class BathCabinet
    {
        public enum View { Room, Mirror, Vanity }
        public View view;
        public readonly int[] row=new int[10];
        public readonly P[] position=new P[10];
        public static readonly RectInt MirrorTab=new RectInt(392,76,216,42);
        public static readonly RectInt VanityTab=new RectInt(616,76,216,42);
        public static readonly RectInt CloseTab=new RectInt(842,76,46,42);
        public static int Level(int r) => r==0 ? 568 : (r%2==1 ? 254 : 392);
        public static int HalfWidth(int r) => r==0 ? 322 : (r<=2 ? 226 : 246);

        public BathCabinet() => Reset();
        public void Reset()
        {
            view=View.Room;
            for(int i=0;i<10;i++)
            {
                row[i]=0;
                position[i]=new P(352+64*((i*7+4)%10),Level(0));
            }
        }
        public bool Visible(int i) => view!=View.Room && (row[i]==0 || (row[i]+1)/2==(int)view);
        public int NearestRow(int y)
        {
            if(y>464)return 0;
            return 2*(int)view-(y<304?1:0);
        }

        // Front view uses one depth lane per shelf, measured on the visible ink.
        public BathGrid.Result Resolve(int index,P raw,SpriteRenderer[] sprites,out int r,out P p)
        {
            r=NearestRow(raw.y);
            p=new P(BathGrid.Snap(raw.x),Level(r));
            var s=sprites[30+index].sprite;
            int left=p.x-Mathf.RoundToInt(s.pivot.x)+2, right=left+s.texture.width-4;
            if(raw.y<142||raw.y>602||left<640-HalfWidth(r)||right>640+HalfWidth(r)
                ||s.texture.height-4>(r==0?122:108))return BathGrid.Result.Edge;
            for(int i=0;i<10;i++)
            {
                if(i==index||row[i]!=r)continue;
                var other=sprites[30+i].sprite;
                int x=position[i].x-Mathf.RoundToInt(other.pivot.x)+2;
                if(left<x+other.texture.width-4 && x<right)return BathGrid.Result.Blocked;
            }
            return BathGrid.Result.Ready;
        }

        // Pixel-aligned backing for the opened doors, with the usable lip at Level(row).
        public static Sprite Backdrop(View view)
        {
            bool mirror=view==View.Mirror;
            const int w=1024,h=580,ox=128,oy=60;
            var pixels=new Color32[w*h];
            void Box(int x,int y,int width,int height,int rgb)
            {
                Color32 c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
                for(int j=y;j<y+height;j++)
                for(int i=x;i<x+width;i++) pixels[(h-1-j+oy)*w+i-ox]=c;
            }
            const int line=0x4a292c, dark=0x83442f, wood=0xbb6636, oak=0xe99549, gold=0xffcc7b;
            void Frame(int x,int y,int width,int height,int fill)
            {
                Box(x,y,width,height,line);
                Box(x+2,y+2,width-4,height-4,dark);
                Box(x+3,y+3,width-7,height-8,oak);
                Box(x+4,y+4,width-9,2,gold);
                Box(x+7,y+8,width-14,height-16,wood);
                Box(x+10,y+11,width-20,height-22,line);
                Box(x+12,y+13,width-24,height-26,fill);
            }
            int span=HalfWidth(mirror?1:3);
            int x=640-span-14, width=2*span+28;
            Frame(x,126,width,298,mirror?0x84aba6:0x7e4637);
            for(int i=0;i<2;i++)
            {
                int y=Level(i+1);
                Box(x+14,y-112,width-28,98,mirror?0xb8d4cb:0xab6546);
                Box(x+14,y-14,width-28,14,mirror?0xdbe6ce:0xe8a265);
                Box(x+11,y,width-22,12,line);
                Box(x+12,y+1,width-24,8,mirror?0x507174:wood);
                Box(x+12,y+1,width-24,2,mirror?0xf5f6df:gold);
                if(!mirror) for(int n=0;n<8;n++)Box(x+28+n*58,y-112,2,98,0x955439);
            }
            for(int side=0;side<=1;side++)
            {
                int a=side==0 ? x-108 : x+width;
                Frame(a,133,108,286,mirror?0x83b1bd:0xcf7e42);
                if(mirror)
                    for(int j=0;j<84;j++)
                    {
                        Box(a+12+j,256-j,1,26,0xc2e7e5);
                        Box(a+12+j,291-j,1,6,0xd6f2ea);
                    }
                else Frame(a+18,157,72,235,wood);
                foreach(int y in new[]{164,364})
                {
                    int hinge=side==0?x-9:x+width-9;
                    Box(hinge,y,18,19,line);Box(hinge+2,y+2,14,14,0xb88147);
                    Box(hinge+6,y+1,4,16,gold);
                }
                int k=a+(side==0?18:76);
                Box(k,263,14,22,line);Box(k+2,265,10,17,0xe59b3d);Box(k+3,265,7,4,gold);
            }
            Frame(302,432,676,164,0x396364);
            Box(318,451,644,117,0x4d7977);
            Box(318,568,644,2,0x92c3ab);
            var t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            t.SetPixels32(pixels); t.Apply(false,true);
            return Sprite.Create(t,new Rect(0,0,w,h),new Vector2(0,1),128,0,SpriteMeshType.FullRect);
        }
    }
}
