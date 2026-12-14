using UnityEngine;

namespace BeOCD.WarmOak
{
    // Small procedural surfaces in the same 2:1 projection as the sprite art.
    // Coordinates here are in the 1280x720 frame, y down. No asset resampling.
    internal sealed class WarmOakDetails
    {
        private sealed class Plane
        {
            public readonly Texture2D texture;
            public readonly SpriteRenderer view;
            public readonly Color32[] colors;
            public readonly int w,h;
            public int x,y;

            public Plane(WarmOakDemo scene, string name, int order, int width, int height)
            {
                w=width; h=height;
                texture = new Texture2D(w,h,TextureFormat.RGBA32,false)
                    { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp, name=name };
                colors = new Color32[w*h];
                var sprite=Sprite.Create(texture,new Rect(0,0,w,h),Vector2.up,128,0,SpriteMeshType.FullRect);
                view=scene.NewSprite(name,sprite,order);
            }

            public void Clear(int left,int top)
            {
                x=left; y=top;
                System.Array.Clear(colors,0,colors.Length);
                view.transform.position=WarmOakDemo.World(x,y);
            }

            public void Put(int px,int py,Color32 color)
            {
                int col=px-x,row=py-y;
                if (col>=0 && col<w && row>=0 && row<h) colors[(h-1-row)*w+col]=color;
            }

            public void Put(int px,int py,int hex)
            {
                Put(px,py,new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255));
            }

            public void Apply()
            {
                texture.SetPixels32(colors);
                texture.Apply(false);
                view.enabled=true;
            }

            public bool Covers(int px,int py)
            {
                int col=px-x,row=py-y;
                return view.enabled && col>=0 && col<w && row>=0 && row<h && colors[(h-1-row)*w+col].a>0;
            }

            public void Dispose()
            {
                Object.Destroy(view.sprite);
                Object.Destroy(texture);
            }
        }

        readonly Plane fittings, inside, face, tray;
        readonly WarmOakDemo scene;
        readonly Texture2D marker;
        readonly Sprite outline;

        public WarmOakDetails(WarmOakDemo demo)
        {
            scene=demo;
            marker=new Texture2D(160,112,TextureFormat.RGBA32,false) {filterMode=FilterMode.Point};
            outline=Sprite.Create(marker,new Rect(0,0,160,112),Vector2.one*.5f,128,0,SpriteMeshType.FullRect);
            demo.preview.sprite=outline;
            fittings=new Plane(demo,"Headphone hook",50,174,105);
            tray=new Plane(demo,"Sliding keyboard shelf",55,206,144);
            inside=new Plane(demo,"Open drawer",360,150,130);
            face=new Plane(demo,"Drawer front",450,150,130);
            fittings.Clear(520,190);
            for(int x=667;x<682;x++)
            for(int y=192;y<203;y++)
            {
                int r=(x-675)*(x-675)+(y-197)*(y-197);
                if (r<25) fittings.Put(x,y,r>=13?0x512b24:y<197?0xffdb8c:0xba7238);
            }
            fittings.Apply();
            Hide();
        }

        public bool HitTray(Vector2Int p) => tray.Covers(p.x,p.y);

        // The shelf runs along the near desk edge's normal. The desktop occludes the
        // back of the board and its contents, leaving an open slot and the pull exposed.
        public void SlideTray(int slide)
        {
            tray.Clear(500,174);
            for(int x=520;x<=683;x++)
            for(int y=185;y<=295;y++)
            {
                int side=x-2*y, front=x+2*y+slide*2;
                if(side<56 || side>191 || front<1058 || front>1172 || x+2*y<1068) continue;
                bool pull=side>=107 && side<=141;
                int col=side<=57 || side>=190 || front>=1171 ? 0x462328 :
                    front>=1160 ? (pull ? (front<1163 || front>=1169 ? 0x532623 :
                        front<=1165 ? 0xffd184 : 0xc77b3c) : front<1163 ? 0xb26233 : 0x824026) :
                    front>=1157 ? 0xffcf82 : side<62 || side>=186 ? 0xe29a55 :
                    x+2*y<1082 ? 0x763721 : x+2*y<1092 ? 0x9d5231 :
                    (front==1120 && side>93 && side<119 || front==1142 && side>148 && side<161) ?
                    0xad5b32 : 0xc27846;
                tray.Put(x,y,col);
            }
            if(slide!=0)
            {
                foreach(var a in scene.drops)
                {
                    if(scene.grid.surfaces[a.zone].id!="Tray" || scene.IsHeld(a)) continue;
                    int left=a.location.x-a.pivot.x-slide, baseline=a.location.y+a.pivot.y-slide/2;
                    for(int i=0;i<a.pixels.Length;i++)
                    {
                        var c=a.pixels[i];
                        if(c.a==0) continue;
                        int x=left+i%a.width,y=baseline-1-i/a.width;
                        if(x+2*y>=1068) tray.Put(x,y,c);
                    }
                }
            }
            tray.Apply();
        }

        public void DrawFootprint(Rect rect)
        {
            var pixels=new Color32[marker.width*marker.height];
            for(int i=0;i<pixels.Length;i++)
            {
                float x=i%marker.width-80, y=55-i/marker.width;
                float u=y+x*.5f, v=y-x*.5f;
                float margin=Mathf.Min(Mathf.Min(u-rect.xMin,rect.xMax-u),Mathf.Min(v-rect.yMin,rect.yMax-v));
                if(margin>=-2) pixels[i]=new Color32(255,255,255,(byte)(margin<=0?255:90));
            }
            marker.SetPixels32(pixels);
            marker.Apply(false);
        }

        public void Dispose()
        {
            tray.Dispose(); fittings.Dispose(); inside.Dispose(); face.Dispose();
            Object.Destroy(outline);
            Object.Destroy(marker);
        }
        public void Hide() { inside.view.enabled=face.view.enabled=false; }
        public bool Covers(int x,int y) => face.Covers(x,y);
        public bool Hit(int x,int y) => Covers(x,y) || inside.Covers(x,y);

        // The far wall stays put. The sides extend one pixel vertically for every two horizontally.
        public void Show(int index,int depth)
        {
            var d=scene.drawers[index];
            int X=d.corner.x,Y=d.corner.y,w=d.width,h=d.height;
            inside.Clear(X-3,Y-70);
            face.Clear(X-3,Y-70);
            for(int x=0;x<w+depth;x++)
            {
                int top=(x<w ? -x : x-2*w)/2;
                int rim=x<depth ? x/2 : depth-x/2;
                int bottom=rim+h;
                for(int y=top;y<bottom;y++)
                {
                    int u=x-2*y,v=x+2*y;
                    int col;
                    if(y>=rim)
                    {
                        if(x<depth)
                            col=y==rim || y==bottom-1 ? 0x492628 :
                                y==rim+1 ? 0xc87a45 : y==bottom-3 ? 0x7e432d : 0x854731;
                        else
                        {
                            int a=x-depth,b=y-rim;
                            col=b==0 || b==h-1 || a==0 || a==w-1 ? 0x522927 :
                                b==1 ? 0xffcf82 : b>=h-3 ? 0xa35935 :
                                d.wardrobe ? 0xb96d3d : 0xe29751;
                            int half=d.wardrobe ? 8 : 5;
                            if(Mathf.Abs(a-w/2)<=half && b>=6 && b<=10)
                                col=b==6 || b>=9 || Mathf.Abs(a-w/2)==half ? 0x522927 :
                                    b==7 ? 0xffdf91 : 0xd89041;
                        }
                        face.Put(X+x,Y+y,col);
                    }
                    else
                    {
                        col=u>=2*w-3 ? 0xf0ae66 : v<4 ? 0x3f2225 :
                            v<16 || u>=2*w-17 ? 0x653324 :
                            v<20 || u>=2*w-21 ? 0x804229 :
                            u<5 || v>depth*2-6 ? 0xe7a55b : 0xb36c40;
                        inside.Put(X+x,Y+y,col);
                    }
                }
            }
            // During travel only, clip the hidden part of the contents at the cabinet opening.
            // Fully open items are regular, individually pickable renderers.
            if(depth<d.depth)
            {
                foreach(var a in scene.drops)
                {
                    if(scene.grid.surfaces[a.zone].drawer!=index || scene.IsHeld(a)) continue;
                    var pos=a.location;
                    int dx=d.depth-depth, left=pos.x-a.pivot.x-dx, baseline=pos.y+a.pivot.y-dx/2;
                    for(int i=0;i<a.pixels.Length;i++)
                    {
                        var c=a.pixels[i];
                        if(c.a==0) continue;
                        int px=left+i%a.width, py=baseline-1-i/a.width;
                        if(px-X+2*(py-Y)>=0) inside.Put(px,py,c);
                    }
                }
            }
            inside.Apply(); face.Apply();
        }
    }
}
