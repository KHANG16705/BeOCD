using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using P = UnityEngine.Vector2Int;
using Zone = BeOCD.BathV2.BathGrid.Zone;
using Spot = BeOCD.BathV2.BathGrid.Spot;
using Result = BeOCD.BathV2.BathGrid.Result;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.BathV2
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class BathV2PlayCheck
    {
        const string KeyName = "BeOCD.BathV2.PlayCheck";
        const string Folder = "ArtPreviews/Bathroom_MintOak/05_UnityV2/";
        static BathroomV2 demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(BathroomV2Scene.PathToScene);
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
                demo = UnityEngine.Object.FindAnyObjectByType<BathroomV2>();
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
            Debug.Log("BathV2 batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("BathV2 FAIL " + name);
            Debug.Log("BathV2 PASS " + name);
        }

        static void Pointer(Vector3 point, bool down, bool escape = false, bool reset = false, bool toggle = false, bool behind = false)
        {
            Vector2 screen = demo.roomCamera.WorldToScreenPoint(point);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.Update();
            InputState.Change(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left, down), InputUpdateType.Manual);
            InputState.Change(keyboard, escape ? new KeyboardState(Key.Escape) :
                reset ? new KeyboardState(Key.R) : toggle ? new KeyboardState(Key.M) : behind ? new KeyboardState(Key.LeftShift) : new KeyboardState(), InputUpdateType.Manual);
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
            Pointer(BathroomV2.World(p),down,escape:escape,behind:shift);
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
        static void Validate()
        {
            var manifest=JObject.Parse(File.ReadAllText(BathroomV2Scene.Root+"Manifest.json"));
            foreach(var item in manifest["items"])
            {
                string id=(string)item["id"];
                int index=Array.IndexOf(demo.ids,(string)item["entity"]);
                var s=id.StartsWith("BTH_")?demo.props[index]:demo.close[index];
                var xy=item["pivotPx"];
                Need(s.name.StartsWith(id)&&s.pixelsPerUnit==128&&s.texture.width==(int)item["sizePx"][0]&&
                    s.texture.height==(int)item["sizePx"][1]&&s.texture.mipmapCount==1&&s.texture.filterMode==FilterMode.Point&&
                    (s.pivot-new Vector2((int)xy[0],(int)xy[1])).sqrMagnitude<.00001f,id+" import");
            }
            Verify(demo.ids.Distinct().Count()==65&&demo.close.Count(s=>s)==28&&demo.props.Distinct().Count()==65&&demo.props.All(s=>s)&&manifest["items"].Count()==93,
                "93 native imports, 65 unique entities, dimensions, PPU, point filtering and pivots");
            int pairs=0;
            for(int i=0;i<40;i++)
            {
                var p=G.spots[i];
                Need(G.row[i]==-2&&G.Fits(i,p),"Initial surface "+demo.ids[i]+" "+p.zone);
                if(p.zone!=Zone.Reserve)
                    Need(G.Resolve(i,G.Pivot(i,p),out var q)==Result.Ready&&q.Equals(p),"Start roundtrip "+demo.ids[i]+" -> "+q.zone);
                for(int j=0;j<i;j++){Need(!G.Collides(i,p,j,G.spots[j]),$"Overlap {i+1} and {j+1}");pairs++;}
            }
            Verify(pairs==780,"40 starts, 780 volume pairs");
            int anchors=0,shelves=0;
            for(int i=0;i<BathGrid.Count;i++)
            {
                foreach(Zone z in Enum.GetValues(typeof(Zone)))
                {
                    if(!G.Allowed(i,z))continue;
                    var a=G.Surface(z);
                    for(int u=0;u<=256;u+=4)
                    for(int v=0;v<=320;v+=4)
                    {
                        var p=new Spot(z,u,v,a.z);
                        if(!G.Fits(i,p))continue;
                        Need(a.Contains(G.Foot(i,p)),"Footprint overflow");
                        if(z!=Zone.Paper&&z!=Zone.Reserve)
                            Need(BathGrid.Axes(p.Pixel,p.z)==new P(u,v),"Grid projection mismatch");
                        anchors++;
                    }
                }
                if(!demo.close[i])continue;
                for(int r=1;r<=4;r++)
                for(int x=328;x<=952;x+=4)
                {
                    int l=x-G.widths[i]/2, right=l+G.widths[i];
                    bool ok=l>=370&&right<=910&&!(r==3&&l<688&&right>600);
                    Need(ok==(G.ShelfError(i,r,x)==null),"Pipe/edge error "+i);
                    shelves++;
                }
            }
            Verify(true,$"{anchors} geometric anchors, {shelves} cabinet width and pipe tests");
        }
        static Spot Alternate(int i)
        {
            var home=G.spots[i];
            foreach(var zone in new[]{home.zone,Zone.Floor})
            {
                int z=G.Surface(zone).z;
                for(int d=12;d<=320;d+=4)
                foreach(var direction in new[]{P.up,P.down,P.left,P.right})
                {
                    var p=new Spot(zone,home.u+direction.x*d,home.v+direction.y*d,z);
                    if(G.Resolve(i,G.Pivot(i,p),out var q)==Result.Ready&&q.Equals(p))return p;
                }
                for(int u=68;u<=200;u+=4)
                for(int v=64;v<=200;v+=4)
                {
                    var p=new Spot(zone,u,v,z);
                    if((p.Pixel-home.Pixel).sqrMagnitude<900)continue;
                    if(G.Resolve(i,G.Pivot(i,p),out var q)==Result.Ready&&q.Equals(p))return p;
                }
            }
            throw new Exception("No alternate "+i);
        }
        static IEnumerable RoomDrag(int i,Spot target)
        {
            P to=Hit(i)+G.Pivot(i,target)-G.Pivot(i,G.spots[i]);
            foreach(var f in Drag(i,to))yield return f;
            Need(G.spots[i].Equals(target)&&G.row[i]==-2,"Room drag "+demo.ids[i]+" to "+target.Pixel+" "+target.zone+" got "+G.spots[i].zone);
        }
        static void NativePose(int i,Spot p)
        {
            var s=demo.props[i];
            var r=demo.Bounds(i);
            var anchor=G.Pivot(i,p)-new P(0,BathroomV2.Shift);
            Need(r.width==s.texture.width && r.height==s.texture.height &&
                 r.x+Mathf.RoundToInt(s.pivot.x)==anchor.x && r.yMax-Mathf.RoundToInt(s.pivot.y)==anchor.y,
                 $"Room pose {demo.ids[i]} #{i} {r} pivot {s.pivot} texture {s.texture.width}x{s.texture.height} expected {anchor} {p.zone} row {G.row[i]}");
            Need(demo.Pick(new P((int)r.x,(int)r.y))!=i,"Transparent corner picked "+demo.ids[i]);
        }

        static Spot Support(int i)
        {
            foreach(var zone in new[]{Zone.Basin,Zone.Washer})
            {
                if(!G.Allowed(i,zone))continue;
                var a=G.Surface(zone);
                for(int v=a.bounds.yMax/4*4;v>=a.bounds.yMin;v-=4)
                for(int u=a.bounds.xMax/4*4;u>=a.bounds.xMin;u-=4)
                {
                    var p=new Spot(zone,u,v,a.z);
                    if(G.Resolve(i,G.Pivot(i,p),out var q)==Result.Ready&&q.Equals(p))return p;
                }
            }
            throw new Exception("No support for "+demo.ids[i]);
        }

        // Choose a clear 1x view for the group photo. Visibility is a test preference only.
        static Spot Showcase(int i)
        {
            var s=demo.props[i];
            var best=default(Spot);
            float score=float.MinValue;
            foreach(var zone in new[]{Zone.Basin,Zone.Washer,Zone.Top,Zone.Lower,Zone.Floor})
            for(int u=8;u<=248;u+=4)
            for(int v=8;v<=208;v+=4)
            {
                if(!G.Allowed(i,zone))continue;
                if(zone==Zone.Floor&&(v<72||u<68&&v<144||u<200&&v>176||u<60&&v>152))continue;
                var p=new Spot(zone,u,v,G.Surface(zone).z);
                if(!G.Fits(i,p))continue;
                if(G.Resolve(i,p.Pixel,out var q)!=Result.Ready||!q.Equals(p))continue;
                var x=p.Pixel.x-s.pivot.x+s.texture.width/2f;
                var y=p.Pixel.y-BathroomV2.Shift+s.pivot.y-s.texture.height/2f;
                float gap=float.MaxValue;
                for(int j=0;j<BathGrid.Count;j++)
                {
                    if(j==BathGrid.Mat||G.row[j]!=BathGrid.InRoom)continue;
                    var r=demo.Bounds(j);
                    if(r.width==0)continue;
                    gap=Mathf.Min(gap,Mathf.Max(Mathf.Abs(x-r.center.x)-(r.width+s.texture.width)*.5f,
                        Mathf.Abs(y-r.center.y)-(r.height+s.texture.height)*.5f));
                }
                if(zone!=Zone.Floor&&gap>=-1)gap+=20;
                if(gap>score){score=gap;best=p;}
            }
            Need(score>float.MinValue,"No showcase spot "+demo.ids[i]);
            return best;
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
            Validate();
            foreach(var f in Click(880,211))yield return f;
            Verify(G.paperOpen,"Open reserve cabinet");
            Capture("02_Reserve");
            for(int i=0;i<40;i++)
            {
                var home=G.spots[i];var other=Alternate(i);
                foreach(var f in RoomDrag(i,other))yield return f;
                foreach(var f in RoomDrag(i,home))yield return f;
                Debug.Log("Round trip "+demo.ids[i]);
            }
            foreach(var f in Click(918,215))yield return f;
            At(new P(100,100),false);yield return null;
            Capture("03_Return");
            Verify(!G.paperOpen&&File.ReadAllBytes(Folder+"03_Return.png").SequenceEqual(File.ReadAllBytes(Folder+"01_Room.png")),
                "All 40 room drags and returns match initial pixels");
            // On the rug the rear item must remain selectable even with the mat underneath.
            var bottle=G.spots[3];
            var cup=G.spots[4];
            foreach(var f in RoomDrag(3,new Spot(Zone.Floor,136,160,0)))yield return f;
            foreach(var f in RoomDrag(4,new Spot(Zone.Floor,152,176,0)))yield return f;
            P common=default;
            var rect=demo.Bounds(3);
            for(int x=(int)rect.x;x<rect.xMax;x++)
            for(int y=(int)rect.y;y<rect.yMax;y++)
            {
                var p=new P(x,y);
                if(demo.Pick(p)==4&&demo.Pick(p,true)==3)common=p;
            }
            Need(common!=default,"Overlapping silhouettes on mat");
            At(common,true,shift:true);yield return null;
            Verify(demo.Held==3,"Shift picks occluded bottle above rug");
            At(common,false,true);yield return null;
            foreach(var f in RoomDrag(4,cup))yield return f;
            foreach(var f in RoomDrag(3,bottle))yield return f;
            var old=G.spots[3];
            foreach(var f in Drag(3,Hit(3)+G.spots[4].Pixel-old.Pixel))yield return f;
            Verify(G.spots[3].Equals(old),"Overlapping washbasin objects refused");
            foreach(var f in Drag(3,new P(14,25)))yield return f;
            foreach(var f in Drag(3,Hit(3)+Alternate(3).Pixel-old.Pixel,true))yield return f;
            Verify(G.spots[3].Equals(old),"Invalid drop and Esc restore");
            var paper=G.spots[12];
            foreach(var f in RoomDrag(12,new Spot(Zone.Floor,128,96,0)))yield return f;
            foreach(var f in Click(1100,640))yield return f;
            Verify(demo.Message.Contains("giấy"),"Check flags paper on floor");
            foreach(var f in RoomDrag(12,paper))yield return f;
            var sample=JObject.Parse(demo.layout.text)["samples"][2]["assignments"];
            var faces=Enumerable.Range(0,65).Where(i=>demo.close[i]).ToArray();
            Need(faces.Length==28&&G.Free()==0,"Empty tray start");
            for(int start=0;start<28;start+=6)
            {
                int end=Math.Min(start+6,28);
                for(int j=start;j<end;j++)
                {
                    int i=faces[j];
                    foreach(var f in Click(Hit(i)))yield return f;
                    Need(G.row[i]==0 && G.Occupant(j-start)==i,"Manual pickup "+demo.ids[i]);
                }
                if(start==0)
                {
                    foreach(var f in Click(Hit(faces[6])))yield return f;
                    Verify(G.Free()<0&&G.row[faces[6]]<0,"Seventh object refused");
                    Capture("04_Tray");
                    foreach(var f in Click(720,330))yield return f;
                    Need(demo.View==2,"Lavabo hotspot");
                    int k=Id("BT_01");
                    foreach(var f in Drag(k,new P(640,200)))yield return f;
                    Verify(G.row[k]==0&&demo.Message.Contains("ống"),"Pipe blocked");
                    foreach(var f in Drag(k,new P(408,200)))yield return f;
                    foreach(var f in Click(1100,644))yield return f;
                    Verify(G.row[k]==3&&!G.Correct(k)&&demo.Message.Contains("Sai"),"Wrong cabinet allowed then marked");
                    foreach(var f in Click(Hit(k)))yield return f;
                    foreach(var f in Click(1160,135))yield return f;
                    foreach(var f in Click(793,201))yield return f;
                    Verify(demo.View==1&&G.Free()<0,"Mirror hotspot and tray retained");
                }
                for(int j=start;j<end;j++)
                {
                    int i=faces[j];
                    string key=demo.close[i].name.Substring(0,5);
                    int r=(int)sample[key]["row"],x=(int)sample[key]["x"];
                    foreach(var f in Click(470+157*((r+1)/2),36))yield return f;
                    if(j==0)
                    {
                        foreach(var f in Drag(i,new P(371,230)))yield return f;
                        Verify(G.row[i]==0,"Shelf edge rejected");
                    }
                    if(j==3)
                    {
                        foreach(var f in Drag(i,new P(404,210)))yield return f;
                        Verify(G.row[i]==0,"Shelf overlap refused");
                    }
                    foreach(var f in Drag(i,new P(x+1,BathGrid.Level(r)-22)))yield return f;
                    Need(G.row[i]==r && G.slot[i]==x && G.Correct(i),"Place "+key+" at "+x+" row "+r);
                }
                foreach(var f in Click(470,36))yield return f;
            }
            Verify(demo.Sorted==28&&G.Free()==0,"All 28 collected and sorted with snapped positions");
            foreach(var f in Click(635,35))yield return f;
            Capture("05_Mirror");
            foreach(var f in Click(781,36))yield return f;
            Capture("06_Vanity");
            foreach(var f in Click(1160,133))yield return f;
            foreach(var f in Click(715,344))yield return f;
            Capture("07_Reopen");
            Verify(File.ReadAllBytes(Folder+"06_Vanity.png").SequenceEqual(File.ReadAllBytes(Folder+"07_Reopen.png")),
                "Reopening preserves contents");
            foreach(int i in faces)
            {
                foreach(var f in Click(G.personal[i]?632:786,35))yield return f;
                foreach(var f in Click(Hit(i)))yield return f;
                foreach(var f in Click(450,36))yield return f;
                P anchor=new P(672,392);
                foreach(var f in Drag(i,anchor))yield return f;
                Need(G.row[i]==-2,"Return to room "+i);
                if(i>=40)
                {
                    var start=G.spots[i];
                    NativePose(i,start);
                    if(i==Id("BT_08"))
                    {
                        var hidden=new Spot(Zone.Floor,152,204,0);
                        foreach(var f in RoomDrag(i,hidden))yield return f;
                        var point=hidden.Pixel-new P(0,BathroomV2.Shift+5);
                        Need(demo.Pick(point)!=i&&demo.Pick(point,true)==i,"Jar behind tub");
                        At(point,true,shift:true);yield return null;
                        var dest=point+start.Pixel-hidden.Pixel;
                        At(dest,true,shift:true);yield return null;
                        At(dest,false);yield return null;
                        Verify(G.spots[i].Equals(start),"Shift retrieves cotton jar hidden behind tub");
                    }
                    var support=Support(i);
                    var held=Hit(i);
                    var next=held+support.Pixel-start.Pixel;
                    At(held,true);yield return null;
                    At(next,true);yield return null;
                    Need(demo.Held==i,"Native drag "+i);
                    NativePose(i,support);
                    At(next,false);yield return null;
                    Need(G.spots[i].Equals(support),"Surface drop "+demo.ids[i]);
                    NativePose(i,support);
                    foreach(var f in RoomDrag(i,start))yield return f;
                    NativePose(i,start);
                    var blocked=G.spots[39]; // The scale remains on the floor during cabinet tests.
                    Need(G.Check(i,blocked)==Result.Blocked,"Overlap geometry "+i);
                    foreach(var f in Drag(i,Hit(i)+blocked.Pixel-start.Pixel))yield return f;
                    Need(G.spots[i].Equals(start)&&G.row[i]==BathGrid.InRoom,"Overlap rollback "+i);
                    foreach(var f in Drag(i,Hit(i)+support.Pixel-start.Pixel,true))yield return f;
                    Need(G.spots[i].Equals(start)&&G.row[i]==BathGrid.InRoom,"Escape rollback "+i);
                    Debug.Log("Isometric round trip "+demo.ids[i]+" "+support.zone);
                }
                foreach(var f in Click(Hit(i)))yield return f;
                Need(G.row[i]==0,"Recollect "+i);
                var a=sample[demo.close[i].name.Substring(0,5)];
                int r=(int)a["row"];
                foreach(var f in Click(G.personal[i]?632:786,35))yield return f;
                foreach(var f in Drag(i,new P((int)a["x"],BathGrid.Level(r)-20)))yield return f;
                Need(G.Correct(i),"Restore shelf "+i);
            }
            Verify(demo.Sorted==28,"28 shelf to tray to room round trips and restore");
            foreach(var f in Click(1130,32))yield return f;
            Verify(demo.Sorted==28&&G.spots[12].zone==Zone.Paper,"Tidy preset");
            Capture("08_Tidy");
            Pointer(BathroomV2.World(new P(100,100)),false,reset:true);yield return null;
            Verify(demo.View==0&&demo.Sorted==0&&G.Free()==0,"Reset clears tray and cabinets");
            Verify(true,"25 native drag previews, floor to counter and back, overlap and Esc rollback");
            foreach(int i in Enumerable.Range(40,25).OrderByDescending(i=>demo.props[i].texture.height))
            {
                foreach(var f in Click(Hit(i)))yield return f;
                Need(G.row[i]==0,"Carton to tray "+i);
                var p=Showcase(i);
                foreach(var f in Drag(i,p.Pixel-new P(0,BathroomV2.Shift)))yield return f;
                Need(G.row[i]==BathGrid.InRoom&&G.spots[i].Equals(p),"Group drop "+i);
                NativePose(i,p);
            }
            At(new P(100,100),false);yield return null;
            Capture("09_Isometric25");
            for(int i=40;i<65;i++)
            {
                Hit(i);
                for(int j=0;j<i;j++)Need(!G.Collides(i,G.spots[i],j,G.spots[j]),"Group overlap "+i+" "+j);
            }
            Verify(G.row.All(r=>r==BathGrid.InRoom),"65 simultaneous room props, 25 new items individually clickable and clear");
        }
    }
}
