using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using P = UnityEngine.Vector2Int;
using Zone = BeOCD.MintOak.BathGrid.Zone;
using View = BeOCD.MintOak.BathCabinet.View;
using Result = BeOCD.MintOak.BathGrid.Result;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.MintOak
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class MintOakPlayCheck
    {
        const string KeyName = "BeOCD.MintOak.PlayCheck";
        const string Folder = "ArtPreviews/Bathroom_MintOak/03_Unity/";
        static BathroomDemo demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(BathroomScene.PathToScene);
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(KeyName, true);
            Register();
        }

        [InitializeOnLoadMethod]
        static void Register()
        {
            if (!Application.isBatchMode || !SessionState.GetBool(KeyName, false)) return;
            timeout = EditorApplication.timeSinceStartup + 120;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > timeout) throw new TimeoutException("Play mode check timed out.");
                if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                    EditorApplication.timeSinceStartup < timeout - 117) return;
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorApplication.EnterPlaymode();
                    return;
                }
                if (!EditorApplication.isPlaying) return;
                if (started) return;
                demo = UnityEngine.Object.FindAnyObjectByType<BathroomDemo>();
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
            Debug.Log("MintOak batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("MintOak FAIL " + name);
            Debug.Log("MintOak PASS " + name);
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

        static P At(int i)=>BathroomDemo.Pixel(demo.items[i].transform.position);
        static void MouseAt(P p,bool down,bool esc=false,bool shift=false) =>
            Pointer(BathroomDemo.World(p),down,escape:esc,behind:shift);

        static IEnumerable Click(int x,int y)
        {
            MouseAt(new P(x,y),true);yield return null;
            MouseAt(new P(x,y),false);yield return null;
        }

        static P Hit(int i,out bool behind)
        {
            var sprite=demo.items[i].sprite;
            var size=sprite.texture;
            P topLeft=At(i)+new P(0,-size.height)+P.Scale(P.RoundToInt(sprite.pivot),new P(-1,1));
            for(int pass=0;pass<2;pass++)
            {
                int best=int.MaxValue;
                P result=default;
                for(int y=2;y<size.height-2;y++)
                for(int x=2;x<size.width-2;x++)
                {
                    P p=topLeft+new P(x,y);
                    int d=(new P(x-size.width/2,y-size.height/2)).sqrMagnitude;
                    if(d<best && demo.Pick(p,pass==1)==i){result=p;best=d;}
                }
                if(best<int.MaxValue){behind=pass==1;return result;}
            }
            throw new InvalidOperationException("No exposed pixel "+demo.items[i].name+" "+At(i));
        }

        static IEnumerable Drag(int i,P to,Result expected=Result.Ready,bool cancel=false)
        {
            P from=At(i),grab=Hit(i,out bool shift);
            var item=demo.items[i];var sprite=item.sprite;
            var end=grab+to-from;
            MouseAt(grab,true,shift:shift);yield return null;
            if(demo.Held!=i)throw new Exception($"Missed {i+1} at {grab}, got {demo.Held}");
            MouseAt(end,true);yield return null;
            if(demo.Verdict!=expected||item.sprite!=sprite||item.transform.localScale!=Vector3.one)
                throw new Exception($"Drag {item.name} to {to}, expected {expected}, got {demo.Verdict}, {At(i)}");
            if(cancel){MouseAt(end,true,true);yield return null;}
            MouseAt(end,false);yield return null;
            var want=cancel||expected!=Result.Ready ? from : to;
            if(demo.Held!=-1||At(i)!=want||sprite!=item.sprite||item.transform.localScale!=Vector3.one)
                throw new Exception($"Drop {item.name} expected {want}, got {At(i)}");
        }

        static void Validate()
        {
            var grid=demo.grid;
            var spec=JObject.Parse(File.ReadAllText(BathroomScene.Root+"Manifest.json"))["items"];
            for(int i=0;i<40;i++)
            {
                var s=demo.items[i].sprite;
                var d=spec[i];
                var pivot=new Vector2((int)d["pivotPx"][0],(int)d["pivotPx"][1]);
                if(demo.items[i].name!=(string)d["id"] || (s.pivot-pivot).sqrMagnitude>1e-6f ||
                    s.texture.width!=(int)d["sizePx"][0] || s.texture.height!=(int)d["sizePx"][1] ||
                    s.texture.filterMode!=FilterMode.Point || s.pixelsPerUnit!=128 || s.texture.mipmapCount!=1)
                    throw new Exception("Import mismatch "+i);
            }
            Verify(true,"40 PNGs, pivots, size and point filtering");
            for(int i=0;i<30;i++)
            {
                var p=grid.spots[i];
                if(!grid.Fits(i,p)||BathGrid.Pivot(i,p)!=At(i))throw new Exception("Foot or pivot "+(i+1)+" "+At(i));
                for(int j=0;j<i;j++)if(BathGrid.Collides(i,p,j,grid.spots[j]))
                    throw new Exception($"Overlap {i+1} with {j+1}");
                if(grid.Resolve(i,At(i),out var again)!=Result.Ready||!again.Equals(p))
                    throw new Exception($"Start snap {i+1} {p.zone} {p.Pixel} resolved {again.zone} {again.Pixel}");
            }
            Verify(true,"30 starting placements and all 435 pairs");
            int hits=0,surfaces=0,edges=0;
            for(int i=0;i<30;i++)
            foreach(Zone z in Enum.GetValues(typeof(Zone)))
            {
                if(!BathGrid.Allowed(i,z))continue;
                var area=grid.Surface(z);
                var box=area.bounds;
                int count=0;
                for(int u=(box.xMin/4)*4-4;u<=box.xMax+4;u+=4)
                for(int v=(box.yMin/4)*4-4;v<=box.yMax+4;v+=4)
                {
                    var p=new BathGrid.Spot(z,u,v,area.z);
                    if(!grid.Fits(i,p)){edges++;continue;}
                    var f=BathGrid.Foot(i,p);
                    if(BathGrid.Axes(p.Pixel,p.z)!=new P(u,v)||f.xMin<box.xMin||f.yMin<box.yMin||
                        f.xMax>box.xMax||f.yMax>box.yMax)throw new Exception("Edge "+i+" "+z);
                    count++;
                }
                if(count==0)throw new Exception("No positions "+(i+1)+" "+z);
                hits+=count;surfaces++;
            }
            Verify(true,$"{surfaces} item/surface pairs, {hits} geometric anchors, {edges} rejected");
            Verify(grid.Check(3,new BathGrid.Spot(Zone.Basin,128,28,80))==Result.Edge &&
                grid.Check(3,new BathGrid.Spot(Zone.Washer,56,116,89))==Result.Edge &&
                grid.Check(7,new BathGrid.Spot(Zone.Top,20,96,171))==Result.Edge,"sink cutout and edges");
            Verify(grid.Check(24,new BathGrid.Spot(Zone.Washer,24,84,89))==Result.Edge &&
                grid.Check(24,new BathGrid.Spot(Zone.Washer,40,84,89))==Result.Blocked,
                "overhead shelf clearance and free side blocked by laundry");
            Verify(grid.Fits(0,new BathGrid.Spot(Zone.Water,152,252,32)) &&
                !grid.Fits(0,new BathGrid.Spot(Zone.Water,152,264,32)) &&
                !grid.Fits(1,new BathGrid.Spot(Zone.Rim,64,260,46)),"curved ends of bath and bridge limits");
            Verify(!BathGrid.Collides(3,new BathGrid.Spot(Zone.Floor,100,100,0),4,
                new BathGrid.Spot(Zone.Floor,116,116,0)) &&
                BathGrid.Collides(3,new BathGrid.Spot(Zone.Floor,100,100,0),4,
                new BathGrid.Spot(Zone.Floor,108,108,0)),"occlusion allowed, physical intersection blocked");
        }

        static P Alternate(int i)
        {
            var g=demo.grid;
            var start=g.spots[i];
            for(int pass=0;pass<2;pass++)
            {
                Zone z=pass==0 ? start.zone : Zone.Floor;
                if(i==BathGrid.Board)z=Zone.Rim;
                var area=g.Surface(z);
                for(int d=12;d<=320;d+=4)
                for(int direction=0;direction<4;direction++)
                {
                    int u=start.u+(direction==0?d:direction==1?-d:0);
                    int v=start.v+(direction==2?d:direction==3?-d:0);
                    var p=new BathGrid.Spot(z,u,v,area.z);
                    P xy=BathGrid.Pivot(i,p);
                    if(g.Resolve(i,xy,out var test)==Result.Ready && test.Equals(p))return xy;
                }
            }
            for(int u=64;u<=192;u+=4)
            for(int v=80;v<=184;v+=4)
            {
                P xy=BathGrid.Project(u,v,0)-BathGrid.Offset(i,Zone.Floor);
                if((xy-At(i)).sqrMagnitude>1200 && g.Resolve(i,xy,out var test)==Result.Ready && test.zone==Zone.Floor)return xy;
            }
            throw new Exception("No alternate spot "+(i+1));
        }

        static IEnumerator Check()
        {
            yield return null;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            mouse=InputSystem.AddDevice<Mouse>();
            keyboard=InputSystem.AddDevice<Keyboard>();
            MouseAt(new P(100,100),false);yield return null;
            Capture("01_Room");
            Validate();
            foreach(var f in Drag(3,At(4),Result.Blocked))yield return f;
            foreach(var f in Drag(5,new P(112,140),Result.Edge))yield return f;
            foreach(var f in Drag(3,Alternate(3),cancel:true))yield return f;
            Verify(true,"collision rollback, invalid drop and Esc");
            for(int i=0;i<30;i++)
            {
                P home=At(i),p=Alternate(i);
                int passenger=i==1?2:i==27?20:-1;
                P old=passenger<0?default:At(passenger);
                foreach(var f in Drag(i,p))yield return f;
                if(passenger>=0)Verify(At(passenger)-old==p-home,"passenger "+passenger);
                foreach(var f in Drag(i,home))yield return f;
                Debug.Log("Round trip "+demo.items[i].name);
            }
            Capture("02_Return");
            Verify(File.ReadAllBytes(Folder+"01_Room.png").SequenceEqual(File.ReadAllBytes(Folder+"02_Return.png")),"30 return trips match original frame");
            P hand=At(3),amber=At(5),teal=At(6);
            foreach(var f in Drag(3,BathGrid.Project(112,112,0)))yield return f;
            foreach(var f in Drag(3,BathGrid.Project(44,112,89)))yield return f;
            foreach(var f in Drag(5,teal,Result.Blocked))yield return f;
            foreach(var f in Drag(5,BathGrid.Project(148,280,51)))yield return f;
            foreach(var f in Drag(6,amber))yield return f;
            Verify(demo.grid.spots[3].zone==Zone.Washer&&demo.grid.spots[5].zone==Zone.Tray&&
                demo.grid.spots[6].zone==Zone.Top,"floor, washer, bath bridge and shelf transfers");
            Capture("07_Transfers");
            foreach(var f in Drag(6,teal))yield return f;
            foreach(var f in Drag(5,amber))yield return f;
            foreach(var f in Drag(3,hand))yield return f;
            // Simultaneous projection, but distinct footprints. Snap a non-grid input.
            var grab=Hit(3,out bool behind);
            var dest=BathGrid.Project(116,112,0);
            MouseAt(grab,true,shift:behind);yield return null;
            MouseAt(grab+dest-hand+P.right,true);yield return null;
            Verify(demo.Verdict==Result.Ready && At(3)==dest,"one-pixel grid correction");
            Capture("08_Snap");
            MouseAt(grab+dest-hand+P.right,false);yield return null;
            foreach(var f in Drag(3,hand))yield return f;
            foreach(var f in Click(790,226))yield return f;
            Verify(demo.cabinet.view==View.Mirror,"open mirror");
            Capture("03_Tray");
            int tested=0;
            foreach(var view in new[]{View.Mirror,View.Vanity})
            {
                var c=new BathCabinet { view=view };
                for(int i=0;i<10;i++)
                for(int r=2*(int)view-1;r<=2*(int)view;r++)
                {
                    var s=demo.items[i+30].sprite;
                    int h=BathCabinet.HalfWidth(r);
                    for(int x=364;x<=916;x+=4)
                    {
                        P raw=new P(x,BathCabinet.Level(r));
                        var verdict=c.Resolve(i,raw,demo.items,out int row,out P snap);
                        int left=x-Mathf.RoundToInt(s.pivot.x)+2, right=left+s.texture.width-4;
                        bool inside=left>=640-h && right<=640+h;
                        if((verdict==Result.Ready)!=inside || snap!=raw || r!=row)
                            throw new Exception("Cabinet shelf boundary "+i+" "+r+" "+x);
                        tested++;
                    }
                }
            }
            Verify(true,$"{tested} shelf positions checked across both cabinets");
            for(int i=0;i<10;i++)
                foreach(var f in Drag(i+30,new P(480+80*(i%5),i<5?254:392)))yield return f;
            Capture("04_Mirror");
            foreach(var f in Drag(30,At(31),Result.Blocked))yield return f;
            foreach(var f in Drag(30,new P(420,254),Result.Edge))yield return f;
            foreach(var f in Drag(30,new P(640,568),cancel:true))yield return f;
            Verify(true,"10 on mirror shelves, reject overlap, overflow and Esc");
            foreach(var f in Click(865,96))yield return f;
            Verify(demo.InRoom,"close mirror");
            foreach(var f in Click(714,360))yield return f;
            Verify(demo.cabinet.view==View.Vanity && !demo.items[30].enabled,"open vanity, hidden mirror items");
            foreach(var f in Click(510,92))yield return f;
            for(int i=0;i<10;i++)
                foreach(var f in Drag(30+i,new P(352+64*i,568)))yield return f;
            foreach(var f in Click(712,98))yield return f;
            for(int i=0;i<10;i++)
                foreach(var f in Drag(30+i,new P(480+80*(i%5),i<5?254:392)))yield return f;
            foreach(var f in Drag(38,At(37),Result.Blocked))yield return f;
            foreach(var f in Drag(39,new P(888,392),Result.Edge))yield return f;
            Capture("05_Vanity");
            foreach(var f in Click(870,98))yield return f;
            foreach(var f in Click(727,358))yield return f;
            Verify(demo.cabinet.view==View.Vanity&&demo.cabinet.row.All(r=>r>=3),"10 transferred and retained");
            Capture("06_Reopen");
            Verify(File.ReadAllBytes(Folder+"06_Reopen.png").SequenceEqual(File.ReadAllBytes(Folder+"05_Vanity.png")),"reopen matches previous frame");
            MouseAt(new P(100,100),false,true);yield return null;
            Verify(demo.InRoom,"Esc closes cabinet");
            Pointer(BathroomDemo.World(new P(100,100)),false,reset:true);yield return null;
            Verify(demo.cabinet.row.All(r=>r==0),"reset tray");
        }
    }
}
