using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using BeOCD.Carry;
using P = UnityEngine.Vector2Int;
using Zone = BeOCD.BathV3.BathGrid.Zone;
using Spot = BeOCD.BathV3.BathGrid.Spot;
using Result = BeOCD.BathV3.BathGrid.Result;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.BathV3
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class BathV3PlayCheck
    {
        const string KeyName = "BeOCD.BathV3.PlayCheck";
        const string Folder = "ArtPreviews/Bathroom_MintOak/07_UnityV3/";
        static BathroomV3 demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(BathroomV3Scene.PathToScene);
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(KeyName, true);
            Register();
        }

        [InitializeOnLoadMethod]
        static void Register()
        {
            if (!Application.isBatchMode || !SessionState.GetBool(KeyName, false)) return;
            timeout = EditorApplication.timeSinceStartup + 180;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > timeout) throw new TimeoutException("Play mode check timed out.");
                if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                    EditorApplication.timeSinceStartup < timeout - 177) return;
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorApplication.EnterPlaymode();
                    return;
                }
                if (!EditorApplication.isPlaying) return;
                if (started) return;
                demo = UnityEngine.Object.FindAnyObjectByType<BathroomV3>();
                if (!demo || !demo.isActiveAndEnabled) return;
                started = true;
                demo.StartCoroutine(Play(Check()));
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                Stop(1);
            }
        }

        static IEnumerator Play(IEnumerator routine)
        {
            while (true)
            {
                try
                {
                    if (!routine.MoveNext()) break;
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    Stop(1);
                    yield break;
                }
                yield return routine.Current;
            }
            Stop(0);
        }

        static void Stop(int code)
        {
            EditorApplication.update -= Tick;
            SessionState.EraseBool(KeyName);
            Debug.Log("BathV3 batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("BathV3 FAIL " + name);
            Debug.Log("BathV3 PASS " + name);
        }

        static void Pointer(Vector3 point, bool down, bool escape = false, Key key = Key.None, bool behind = false)
        {
            Vector2 screen = demo.roomCamera.WorldToScreenPoint(point);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.Update();
            InputState.Change(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left, down), InputUpdateType.Manual);
            InputState.Change(keyboard, escape ? new KeyboardState(Key.Escape) :
                key!=Key.None ? new KeyboardState(key) : behind ? new KeyboardState(Key.LeftShift) : new KeyboardState(), InputUpdateType.Manual);
        }

        static void Capture(string name)
        {
            var cam = demo.roomCamera;
            var old = RenderTexture.active;
            var rect = cam.rect;
            var buffer = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var image = new Texture2D(1280,720,TextureFormat.RGBA32,false);
            try
            {
                cam.targetTexture = buffer;
                cam.rect = new Rect(0,0,1,1);
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = buffer;
                image.ReadPixels(new Rect(0,0,1280,720),0,0);
                image.Apply();
                File.WriteAllBytes(Folder + name + ".png",image.EncodeToPNG());
                if(name.StartsWith("Paper_",StringComparison.Ordinal))
                {
                    const int width=180,height=208,zoom=4;
                    var crop=image.GetPixels(764,720-332,width,height);
                    var enlarged=new Color[width*height*zoom*zoom];
                    for(int y=0;y<height*zoom;y++)
                    for(int x=0;x<width*zoom;x++)
                        enlarged[y*width*zoom+x]=crop[y/zoom*width+x/zoom];
                    var detail=new Texture2D(width*zoom,height*zoom,TextureFormat.RGBA32,false);
                    detail.SetPixels(enlarged);
                    detail.Apply();
                    File.WriteAllBytes(Folder+name+"_4x.png",detail.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(detail);
                }
                if(name=="01_Room")
                {
                    // Magnify the captured native pixels for inspection, without moving the game camera.
                    var detail=new Texture2D(1080,690,TextureFormat.RGBA32,false);
                    var pixels=image.GetPixels32();
                    var enlarged=new Color32[1080*690];
                    for(int y=0;y<690;y++)
                    for(int x=0;x<1080;x++)enlarged[y*1080+x]=pixels[(349+y/3)*1280+497+x/3];
                    detail.SetPixels32(enlarged);
                    detail.Apply();
                    File.WriteAllBytes(Folder+"06_Washer_3x.png",detail.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(detail);
                }
            }
            finally
            {
                cam.targetTexture = null;
                cam.rect = rect;
                RenderTexture.active = old;
                RenderTexture.ReleaseTemporary(buffer);
                UnityEngine.Object.DestroyImmediate(image);
            }
        }

        static BathGrid G=>demo.Grid;
        static void Need(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException(label+" "+demo.Message);
        }
        static void At(P p,bool down,bool escape=false,bool shift=false) =>
            Pointer(BathroomV3.World(p),down,escape:escape,behind:shift);
        static IEnumerable Click(P p)
        {
            At(p,true); yield return null;
            At(p,false); yield return null;
        }
        static IEnumerable Click(int x,int y)=>Click(new P(x,y));
        static P Hit(int i)
        {
            var r=demo.Bounds(i);
            var p=P.RoundToInt(r.center);
            for(int radius=0;radius<=Mathf.CeilToInt(Mathf.Max(r.width,r.height)/2);radius++)
            for(int x=-radius;x<=radius;x++)
            for(int y=-radius;y<=radius;y++)
            {
                if(Mathf.Max(Math.Abs(x),Math.Abs(y))!=radius)continue;
                var q=p+new P(x,y);
                if(demo.Pick(q)==i)return q;
            }
            throw new Exception("No clickable pixels "+demo.ids[i]+" "+r+" at row "+G.row[i]);
        }
        static IEnumerable Drag(int i,P to,bool cancel=false)
        {
            var p=Hit(i);
            At(p,true);yield return null;
            Need(demo.Held==i,"Pick "+demo.ids[i]+" at "+p+" got "+demo.Held);
            At(to,true);yield return null;
            if(cancel){At(to,true,true);yield return null;}
            At(to,false);yield return null;
            Need(demo.Held==-1,"Release "+i);
        }
        static int Id(string s)=>Array.FindIndex(demo.close,a=>a&&a.name.StartsWith(s,StringComparison.Ordinal));
        static IEnumerable Tap(Key key)
        {
            var p=new P(80,80);
            Pointer(BathroomV3.World(p),false,key:key);yield return null;
            At(p,false);yield return null;
        }
        static IEnumerable ResetGame()
        {
            foreach(var f in Click(1190,30))yield return f;
            At(new P(90,90),false);yield return null;
            Need(demo.View==0&&demo.Sorted==0&&demo.Bag.Count==0&&!demo.Bag.Visible,"Reset");
        }
        static void Consistent()
        {
            int count=0;
            for(int i=0;i<BathGrid.Count;i++)
            {
                int slot=demo.Bag.Find(demo.ids[i]);
                Need((G.row[i]==0)==(slot>=0),"Basket state mismatch "+demo.ids[i]);
                Need(G.row[i]!=BathGrid.Carton,"Unexpected carton");
                if(slot>=0)count++;
            }
            Need(count==demo.Bag.Count&&count<=6,"Count mismatch");
        }
        static P Point(Spot p)=>p.Pixel-new P(0,BathroomV3.Shift);
        static IEnumerable RoomMove(int i,Spot target,bool cancel=false)
        {
            var from=G.spots[i];
            var to=Hit(i)+G.Pivot(i,target)-G.Pivot(i,from);
            foreach(var f in Drag(i,to,cancel))yield return f;
        }
        static void SharedBasket()
        {
            var bag=new CarryBasket(2);
            Need(bag.TryStore("bath/comb")&&bag.TryStore("bedroom/sock"),"Store");
            Need(bag.TryStore("bath/comb")&&!bag.TryStore("room/book")&&bag.Count==2,"Idempotent add");
            Need(bag.TryStore("bedroom/sock",0)&&bag[1]=="bath/comb","Swap full");
            Need(bag.Remove("bath/comb")&&!bag.Remove("bath/comb")&&bag[0]=="bedroom/sock","Take once");
            bag.ToggleGather();
            Need(bag.Collecting&&bag.Visible,"ToggleGather on");
            bag.ToggleGather();
            Need(!bag.Collecting&&!bag.Visible,"ToggleGather off");
            Verify(!bag.TryStore("",0)&&!bag.TryStore("book",5),"Shared basket, mixed room keys, duplicate IDs, swap and capacity");
        }

        static void CheckRoomScale()
        {
            var specs=(JObject)JObject.Parse(demo.setup.text)["roomScale"];
            var source=JObject.Parse(demo.layout.text)["models"];
            for(int i=0;i<65;i++)
            {
                var sp=demo.props[i];
                var body=G.Foot(i,G.spots[i]);
                var spec=specs[$"BTH_{i+1:D2}"];
                if(spec==null)continue;
                int h=(int)spec["volume"][2];
                Need(body.width==(int)spec["volume"][0]&&body.height==(int)spec["volume"][1],"Contact patch "+i);
                Need(!G.Collides(i,new Spot(Zone.Floor,100,100,0),16==i?3:16,new Spot(Zone.Floor,100,100,h))
                    &&G.Collides(i,new Spot(Zone.Floor,100,100,0),16==i?3:16,new Spot(Zone.Floor,100,100,h-1)),"Height "+i);
                Need(sp.texture.width==(int)spec["artSizePx"][0]+4&&sp.texture.height==(int)spec["artSizePx"][1]+4&&
                    sp.pixelsPerUnit==128&&sp.texture.mipmapCount==1&&sp.texture.filterMode==FilterMode.Point,"Native resolution "+i);
                var xy=spec["pivotPx"];
                var p=G.Pivot(i,G.spots[i])-new P(0,BathroomV3.Shift);
                var r=demo.Bounds(i);
                Need(r.x+(int)xy[0]==p.x&&r.yMax-(int)xy[1]==p.y,"Contact pixel "+i);
            }
            Verify(specs.Count==39&&(int)source[16][2]==26,"39 native room sizes, contact patches, Z limits, pivots and pixel imports");
        }
        static IEnumerable CheckDetergent()
        {
            const int i=16;
            var washer=G.spots[i];
            var start=demo.Bounds(i);
            Need(washer.zone==Zone.Washer&&start.width==36&&start.height==49,"5 L pack");
            Need(G.Check(i,new Spot(Zone.Washer,12,112,washer.z))==Result.Edge,"Washer edge");
            var floor=new Spot(Zone.Floor,128,148,0);
            Need(G.Check(i,floor)==Result.Ready,"Floor space");
            foreach(var f in RoomMove(i,floor))yield return f;
            Need(G.spots[i].Equals(floor)&&demo.Bounds(i).size==start.size,"Laundry floor drop");
            foreach(var f in RoomMove(i,G.spots[18]))yield return f;
            Need(G.spots[i].Equals(floor),"Blocked by spray");
            foreach(var f in RoomMove(i,washer))yield return f;
            Verify(G.spots[i].Equals(washer)&&demo.Bounds(i)==start,"5 L detergent washer to floor, collision and exact return");
        }

        static IEnumerable CheckPaperCabinet()
        {
            var pack=G.spots[14];
            var first=G.spots[12];var second=G.spots[13];
            Spot Shelf(Zone zone,int u)=>new Spot(zone,u,16,G.Surface(zone).z);
            var left=Shelf(Zone.Paper,216);var right=Shelf(Zone.Paper,232);
            var lower=Shelf(Zone.Paper,224);var upper=Shelf(Zone.Reserve,216);
            Need(!G.paperOpen&&demo.Bounds(14)==default&&G.Check(12,upper)==Result.Blocked,"closed shelf blocked");
            foreach(var f in Click(880,211))yield return f;
            Need(G.paperOpen&&G.Resolve(14,pack.Pixel,out var q)==Result.Ready&&q.Equals(pack),"open and resolve pack");
            foreach(var shelf in new[]{pack,lower})
            foreach(int dx in new[]{-20,0,20})
            foreach(int dy in new[]{-12,0,6})
            {
                var aim=shelf.Pixel+new P(dx,dx/2+dy);
                Need(G.Resolve(14,aim,out var target)==Result.Ready&&target.Equals(shelf),"wrong height near shelf edge");
            }
            foreach(int n in new[]{-1,0,1})
                Need(demo.Pick(Point(pack)+new P(n*12,n*6-6))==14,"pick each visible roll "+n);
            foreach(var f in RoomMove(12,left))yield return f;
            foreach(var f in RoomMove(13,left))yield return f;
            Need(G.spots[12].Equals(left)&&G.spots[13].Equals(second),"roll collision");
            foreach(var f in RoomMove(13,right))yield return f;
            Need(G.spots[13].Equals(right)&&right.Pixel-left.Pixel==new P(16,8),"shelf slope and return");
            At(new P(100,100),false);yield return null;Capture("Paper_Open");
            foreach(var f in RoomMove(14,lower))yield return f;
            Need(G.spots[14].Equals(pack),"pack overlaps occupied shelf");
            foreach(var f in Click(918,246))yield return f;
            Need(!G.paperOpen&&demo.Bounds(14)==default&&demo.Pick(Point(pack))<0,"hidden paper not selectable");
            Hit(12);Hit(13);
            At(new P(100,100),false);yield return null;Capture("Paper_Closed");
            foreach(var f in RoomMove(12,upper))yield return f;
            Need(G.spots[12].Equals(left),"closed door rejects drop");
            foreach(var f in RoomMove(12,first))yield return f;
            foreach(var f in RoomMove(13,second))yield return f;
            foreach(var f in Click(880,258))yield return f;
            Need(!G.paperOpen,"empty cubby is not a door");
            foreach(var f in Click(880,211))yield return f;
            foreach(var f in RoomMove(14,lower,true))yield return f;
            Need(G.spots[14].Equals(pack),"pack escape");
            foreach(var f in RoomMove(14,lower))yield return f;
            foreach(var f in RoomMove(12,upper))yield return f;
            Need(G.spots[14].Equals(lower)&&G.spots[12].Equals(upper),"swap tiers");
            foreach(var f in Tap(Key.G))yield return f;
            foreach(var f in Click(Hit(14)))yield return f;
            Need(demo.Bag.Count==1,"pick pack from lower shelf");
            foreach(var f in Drag(14,Point(lower)+new P(-20,-18)))yield return f;
            Need(demo.Bag.Count==0&&G.spots[14].Equals(lower),"basket to left end of lower shelf");
            foreach(var f in ResetGame())yield return f;
            Verify(!G.paperOpen&&G.spots[14].Equals(pack),"paper cabinet 2:1, all five rolls, swap tiers, hidden door, collision and reset");
        }

        static IEnumerator Check()
        {
            yield return null;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            mouse=InputSystem.AddDevice<Mouse>();
            keyboard=InputSystem.AddDevice<Keyboard>();
            At(new P(100,100),false);yield return null;
            Capture("01_Room");
            CheckRoomScale();
            foreach(var f in CheckDetergent())yield return f;
            SharedBasket();
            var bag=demo.Bag;
            int pairs=0;
            Need(G.row.All(r=>r==BathGrid.InRoom)&&demo.ids.Distinct().Count()==65,"All in room");
            for(int i=0;i<65;i++)
            {
                var p=G.spots[i];
                Need(G.Fits(i,p),"Surface "+demo.ids[i]);
                if(p.zone!=Zone.Reserve)
                {
                    Hit(i);
                    Need(G.Resolve(i,G.Pivot(i,p),out var q)==Result.Ready&&q.Equals(p),"Roundtrip "+demo.ids[i]);
                }
                for(int j=0;j<i;j++)
                {
                    Need(!G.Collides(i,p,j,G.spots[j]),"Overlap "+i+" "+j);
                    pairs++;
                }
            }
            Verify(pairs==2080&&!bag.Visible&&!bag.Collecting,"65 native placements and 2080 volume pairs, basket initially collapsed");
            foreach(var f in CheckPaperCabinet())yield return f;

            int serum=Id("BT_02"),gel=Id("CL_01"),cleaner=Id("CL_04");
            var home=G.spots[serum];
            At(Hit(serum),false);yield return null;
            Need(demo.Hovered==serum,"Hover serum");
            Capture("07_HoverGuide");
            At(new P(100,100),false);yield return null;
            Need(demo.Hovered==-1,"Unhover");
            foreach(var f in Click(Hit(serum)))yield return f;
            Need(bag.Count==0&&!bag.Visible,"Normal click should not collect");
            var free=new Spot(Zone.Floor,120,148,0);
            if(G.Check(serum,free)!=Result.Ready)
                free=new Spot(Zone.Floor,132,136,0);
            Need(G.Check(serum,free)==Result.Ready,"Floor fixture");
            var grip=Hit(serum);
            At(grip,true);yield return null;
            At(grip+G.Pivot(serum,free)-G.Pivot(serum,home),true);yield return null;
            Need(demo.Held==serum,"serum in transit");
            At(new P(-500,200),false);yield return null;
            Verify(demo.Held<0&&G.spots[serum].Equals(home)&&bag.Count==0,"outside release restores serum");
            foreach(var f in RoomMove(serum,free,true))yield return f;
            Need(G.spots[serum].Equals(home),"Esc");
            foreach(var f in RoomMove(serum,G.spots[18]))yield return f;
            Need(G.spots[serum].Equals(home),"Overlap");
            foreach(var f in RoomMove(serum,free))yield return f;
            Need(G.spots[serum].Equals(free),"Floor move");
            foreach(var f in RoomMove(serum,home))yield return f;
            Verify(G.spots[serum].Equals(home),"Normal placement, overlap and Esc rollback");
            foreach(var f in Tap(Key.G))yield return f;
            Need(bag.Collecting&&bag.Visible,"G on");
            foreach(var f in Click(Hit(27)))yield return f;
            Need(bag.Count==0&&G.row[27]==BathGrid.InRoom,"Stool cannot be carried");
            var six=new[]{gel,cleaner,Id("CL_05"),Id("CL_07"),Id("CL_08"),serum};
            foreach(int i in six)
            {
                foreach(var f in Click(Hit(i)))yield return f;
                Need(G.row[i]==0,"Collect "+i);
                Consistent();
            }
            Capture("02_Collect");
            foreach(var f in Click(Hit(Id("BT_03"))))yield return f;
            Verify(bag.Count==6&&G.row[Id("BT_03")]==BathGrid.InRoom&&demo.Message.Contains("đầy"),"G picks six, blocks bulky and seventh, no loss");
            var pickup=Hit(gel);
            At(pickup,true);yield return null;
            At(pickup+new P(2,0),true);yield return null;
            At(pickup,false);yield return null;
            Need(demo.Selected==gel,"2 px movement still selects");
            foreach(var f in Click(Hit(gel)))yield return f;
            At(Hit(gel),true);yield return null;
            At(P.RoundToInt(BasketUI.SlotRect(2).center),true);yield return null;
            At(new P(1800,640),false);yield return null;
            Verify(bag.Count==6&&bag[0]==demo.ids[gel]&&demo.Held<0,"outside release keeps a full basket intact");
            foreach(var f in Drag(gel,P.RoundToInt(BasketUI.SlotRect(1).center)))yield return f;
            Need(bag[1]==demo.ids[gel]&&bag[0]==demo.ids[cleaner],"Full swap");
            foreach(var f in Tap(Key.G))yield return f;
            Need(!bag.Collecting&&!bag.Visible&&bag.Count==6,"G off");
            foreach(var f in Tap(Key.B))yield return f;
            Need(!bag.Visible,"B hotkey disabled");
            foreach(var f in Click(P.RoundToInt(BasketUI.GatherButton.center)))yield return f;
            Verify(bag.Visible&&bag.Collecting&&demo.Bounds(gel).width>0&&bag.Count==6,"Single G hotkey, gather button and slot swap");
            foreach(var f in Tap(Key.L))yield return f;
            Need(demo.View==2&&bag.Visible,"Open vanity");
            foreach(var f in Drag(gel,new P(640,202)))yield return f;
            Need(G.row[gel]==0&&demo.Message.Contains("ống"),"Pipe");
            foreach(var f in Drag(gel,new P(371,364)))yield return f;
            Need(G.row[gel]==0,"Edge");
            foreach(var f in Drag(gel,new P(416,360)))yield return f;
            foreach(var f in Drag(cleaner,new P(416,360)))yield return f;
            Need(G.row[cleaner]==0&&G.row[gel]==4,"Shelf overlap");
            foreach(var f in Click(Hit(serum)))yield return f;
            foreach(var f in Click(472,184))yield return f;
            foreach(var f in Click(1100,632))yield return f;
            Need(!G.Correct(serum)&&demo.Message.Contains("Sai"),"Wrong cabinet");
            foreach(var f in Click(Hit(serum)))yield return f;
            foreach(var f in Tap(Key.M))yield return f;
            foreach(var f in Drag(serum,new P(472,180)))yield return f;
            Verify(G.Correct(serum)&&demo.Sorted==2,"Pipe, edge, overlap, wrong cabinet, transfer via basket");
            Consistent();
            foreach(var f in ResetGame())yield return f;
            foreach(var f in Drag(serum,new P(802,184)))yield return f;
            Need(demo.Selected==serum&&demo.View==1,"Direct cabinet");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(demo.Selected<0&&G.row[serum]==BathGrid.InRoom,"Direct cancel");
            foreach(var f in Tap(Key.Escape))yield return f;
            foreach(var f in Drag(cleaner,new P(750,334)))yield return f;
            Need(demo.View==2&&demo.Selected==cleaner,"Direct to vanity");
            foreach(var f in Click(640,200))yield return f;
            Need(G.row[cleaner]==BathGrid.InRoom&&demo.Selected==cleaner,"Pending invalid click");
            foreach(var f in Click(688,352))yield return f;
            Verify(G.Correct(cleaner)&&bag.Count==0,"Direct to cabinets, cancel, retry and commit");
            foreach(var f in ResetGame())yield return f;
            foreach(var f in Click(880,211))yield return f;
            foreach(var f in Tap(Key.G))yield return f;
            int movable=0;
            for(int i=0;i<65;i++)
            {
                var start=G.spots[i];
                var bounds=demo.Bounds(i);
                int visible=0,total=0;
                // Đo đúng hình đang vẽ. Bộ giấy ở kệ trải thành ba cuộn theo trục 2:1.
                bool row=BathGrid.Unfolded(i,start);
                var tex=demo.props[row?BathGrid.PaperRoll:i].texture;
                for(int n=0;n<(row?3:1);n++)
                for(int y=0;y<tex.height;y++)
                for(int x=0;x<tex.width;x++)
                {
                    if(tex.GetPixel(x,tex.height-1-y).a<.25f)continue;
                    total++;
                    int dx=n*BathGrid.RollWidth;
                    if(demo.Pick(new P((int)bounds.x+x+dx,(int)bounds.y+y+dx/2))==i)visible++;
                }
                if(demo.IsPortable(i))Need(total>0&&visible*4>=total*3,$"Hard to see {demo.ids[i]} {visible}/{total}");
                if(row)Need(visible==total,"All three paper rolls should be fully clickable");
                foreach(var f in Click(Hit(i)))yield return f;
                if(!demo.IsPortable(i))
                {
                    Need(bag.Count==0&&G.row[i]==BathGrid.InRoom,"Large item "+i);
                    continue;
                }
                movable++;
                Need(bag.Count==1&&G.row[i]==0,"Portable "+i);
                Consistent();
                foreach(var f in Drag(i,Point(start)))yield return f;
                Need(bag.Count==0&&G.row[i]==BathGrid.InRoom&&G.spots[i].Equals(start),"Return "+demo.ids[i]);
            }
            Verify(movable==58,"All 58 portable items to bag and exact starting anchor, 7 bulky items stay in room");
            foreach(var f in ResetGame())yield return f;
            var jar=Id("BT_08");
            var rear=new Spot(Zone.Floor,152,204,0);
            foreach(var f in RoomMove(jar,rear))yield return f;
            Need(G.spots[jar].Equals(rear),"Jar behind tub");
            foreach(var f in Tap(Key.G))yield return f;
            var hidden=Point(rear)-new P(0,5);
            Need(demo.Pick(hidden)!=jar&&demo.Pick(hidden,true)==jar,"Shift hit test");
            At(hidden,true,shift:true);yield return null;
            At(hidden,false);yield return null;
            Verify(G.row[jar]==0&&bag.Count==1,"Shift pickup behind tub and at least 75% visible pixels per initial portable item");
            foreach(var f in ResetGame())yield return f;
            foreach(var f in Tap(Key.G))yield return f;
            foreach(var f in Drag(serum,P.RoundToInt(BasketUI.SlotRect(4).center)))yield return f;
            Need(bag[4]==demo.ids[serum],"Manual bag drop");
            foreach(var f in Drag(serum,Point(G.spots[18])))yield return f;
            Need(bag[4]==demo.ids[serum]&&G.row[serum]==0,"Blocked placement keeps slot");
            foreach(var f in Drag(serum,Point(home),true))yield return f;
            Verify(bag[4]==demo.ids[serum]&&G.row[serum]==0,"Manual drop, blocked drop and Esc preserve slot");
            foreach(var f in ResetGame())yield return f;
            foreach(var f in Click(P.RoundToInt(BasketUI.GatherButton.center)))yield return f;
            Need(bag.Collecting,"Collect button");
            foreach(var f in Click(Hit(20)))yield return f;
            Need(bag.Count==1,"Dryer");
            foreach(var f in Tap(Key.L))yield return f;
            foreach(var f in Drag(20,new P(416,350)))yield return f;
            Need(G.row[20]==0,"Room-only prop on shelf");
            foreach(var f in Tap(Key.Escape))yield return f;
            foreach(var f in Drag(20,Point(G.spots[20])))yield return f;
            Verify(bag.Count==0&&G.row[20]==BathGrid.InRoom&&G.spots[20].zone==Zone.Seat,"Room-only dryer returns to stool");
            foreach(var f in ResetGame())yield return f;
            var sample=JObject.Parse(demo.layout.text)["samples"][2]["assignments"];
            var faces=Enumerable.Range(0,65).Where(i=>demo.close[i]).ToArray();
            foreach(int i in faces)
            {
                if(demo.View!=0)foreach(var f in Tap(Key.Escape))yield return f;
                if(!bag.Collecting)foreach(var f in Tap(Key.G))yield return f;
                foreach(var f in Click(Hit(i)))yield return f;
                Need(G.row[i]==0,"Pickup "+i);
                var a=sample[demo.close[i].name.Substring(0,5)];
                int r=(int)a["row"];
                foreach(var f in Tap(G.personal[i]?Key.M:Key.L))yield return f;
                foreach(var f in Drag(i,new P((int)a["x"],BathGrid.Level(r)-20)))yield return f;
                Need(G.Correct(i)&&G.slot[i]==(int)a["x"],"Shelf "+i);
                Consistent();
            }
            foreach(var f in Click(1108,631))yield return f;
            Verify(demo.Sorted==28&&bag.Count==0&&demo.Message.Contains("28"),"28/28 all cabinets, six-slot bag empty");
            Capture("03_Vanity");
            foreach(var f in Tap(Key.M))yield return f;
            Capture("04_Mirror");
            int pads=Id("BT_14");
            At(Hit(pads),false);yield return null;
            Need(demo.Hovered==pads,"Hover long label in mirror");
            Capture("08_CompactGuide");
            var compactTexts=demo.GetComponentsInChildren<UnityEngine.UI.Text>()
                .Where(t=>t.enabled && t.rectTransform.anchoredPosition.x>=ItemGuideUI.CompactCard.x &&
                    (t.text==demo.labels[pads] || t.text=="Tủ gương")).ToArray();
            Need(compactTexts.Length==2 && compactTexts.All(t=>t.resizeTextForBestFit && t.horizontalOverflow==HorizontalWrapMode.Wrap),
                "Compact guide text wraps and fits inside card");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(demo.View==0 && !bag.Visible,"Empty bag auto-collapses on cabinet exit");
            foreach(int i in faces)
            {
                if(demo.View!=(G.personal[i]?1:2))
                    foreach(var f in Tap(G.personal[i]?Key.M:Key.L))yield return f;
                foreach(var f in Click(Hit(i)))yield return f;
                Need(G.row[i]==0,"Pickup shelf "+i);
                foreach(var f in Tap(Key.Escape))yield return f;
                Need(demo.View==0 && bag.Visible && !bag.Collecting,"Non-empty bag stays visible on cabinet exit");
                foreach(var f in Drag(i,Point(G.spots[i])))yield return f;
                Need(G.row[i]==BathGrid.InRoom,"Basket to room "+i);
                Consistent();
            }
            Need(bag.Visible && bag.Count==0,"Empty bag still open in room until Esc");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(!bag.Visible,"Esc closes empty bag in room");
            At(new P(100,100),false);yield return null;
            Capture("05_Return");
            Verify(File.ReadAllBytes(Folder+"01_Room.png").SequenceEqual(File.ReadAllBytes(Folder+"05_Return.png")),
                "All 28 restored pixel-for-pixel");
        }
    }
}
