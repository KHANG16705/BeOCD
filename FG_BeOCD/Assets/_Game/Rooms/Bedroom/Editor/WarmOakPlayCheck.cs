using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using BeOCD.Carry;
using Drop = BeOCD.WarmOak.WarmOakDemo.Drop;
using Status = BeOCD.WarmOak.WarmOakGrid.Result;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.WarmOak
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class WarmOakPlayCheck
    {
        const string KeyName = "BeOCD.WarmOak.PlayCheck";
        const string Folder = "ArtPreviews/WarmOak36/VolumePlacement/";
        static WarmOakDemo demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            WarmOakScene.Validate();
            EditorSceneManager.OpenScene(WarmOakScene.PathToScene);
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(KeyName, true);
            Register();
        }

        [InitializeOnLoadMethod]
        static void Register()
        {
            if (!Application.isBatchMode || !SessionState.GetBool(KeyName, false)) return;
            timeout = EditorApplication.timeSinceStartup + 150;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > timeout) throw new TimeoutException("Play mode check timed out.");
                if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                    EditorApplication.timeSinceStartup < timeout - 147) return;
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorApplication.EnterPlaymode();
                    return;
                }
                if (!EditorApplication.isPlaying) return;
                if (started) return;
                demo = UnityEngine.Object.FindAnyObjectByType<WarmOakDemo>();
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
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("WarmOak FAIL " + name);
            Debug.Log("WarmOak PASS " + name);
        }

        static void Pointer(Vector3 point, bool down, bool escape = false, bool reset = false, bool toggle = false, bool behind = false, Key key = Key.None)
        {
            Vector2 screen = demo.roomCamera.WorldToScreenPoint(point);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.Update();
            InputState.Change(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left, down), InputUpdateType.Manual);
            InputState.Change(keyboard, escape ? new KeyboardState(Key.Escape) :
                key != Key.None ? new KeyboardState(key) :
                reset ? new KeyboardState(Key.R) : toggle ? new KeyboardState(Key.T) : behind ? new KeyboardState(Key.LeftShift) : new KeyboardState(), InputUpdateType.Manual);
        }

        static IEnumerable TapKey(Key key)
        {
            Pointer(Away, false, key: key); yield return null;
            Pointer(Away, false); yield return null;
        }

        static IEnumerable ClickPoint(Vector3 p)
        {
            Pointer(p, true); yield return null;
            Pointer(p, false); yield return null;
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

        // Pick a solid pixel near the visual center, accounting for off-center pivots and holes.
        static Vector3 Solid(WarmOakDemo.Drop item)
        {
            Vector3 best=Vector3.zero;
            float score=float.MaxValue;
            for(int i=0;i<item.pixels.Length;i++)
            {
                if(item.pixels[i].a<192) continue;
                float x=i%item.width+.5f, y=i/item.width+.5f;
                float dist=Mathf.Abs(x-item.width*.5f)+Mathf.Abs(y-item.pixels.Length/item.width*.5f);
                if(dist>=score) continue;
                score=dist;
                best=new Vector3(x-item.pivot.x,y-item.pivot.y,0)/128;
            }
            return best;
        }

        static Vector3 At(Vector2Int p) => WarmOakDemo.World(p.x,p.y);
        static Drop Item(string id) => demo.drops.Single(d=>d.item.name==id);
        static string Zone(Drop d) => demo.grid.surfaces[d.zone].id;
        static Vector3 Away => WarmOakDemo.World(158,240);
        static bool Expired(double t) => Time.realtimeSinceStartupAsDouble>t+2.0;

        static IEnumerable Drag(Drop item, int x, int y, string target, Status expected=Status.Ready, bool escape=false, Vector2Int? guided=null)
        {
            var r=item.item;
            var sprite=r.sprite;
            var pivot=sprite.pivot;
            var offset=Solid(item);
            var src=item.location;
            int zone=item.zone;
            var point=new Vector2Int(x,y);
            var snapped=guided??WarmOakGrid.Snap(item,point);
            Pointer(At(src)+offset,true); yield return null;
            if(!demo.IsHeld(item)) throw new InvalidOperationException("Missed "+r.name+" at "+src+" on "+Zone(item));
            Pointer(At(point)+offset,true); yield return null;
            if(!demo.preview.enabled || demo.Verdict!=expected || r.transform.position!=At(snapped))
                throw new InvalidOperationException($"{r.name} from {src} expected {expected} at {point} -> {snapped} on {target}, got {demo.Verdict} on {demo.grid.surfaces[demo.HoverZone].id} at {WarmOakDemo.Pixel(r.transform.position)}");
            if(escape) { Pointer(At(point)+offset,true,escape:true); yield return null; }
            Pointer(At(point)+offset,false); yield return null;
            bool accepted=expected==Status.Ready && !escape;
            var final=accepted?snapped:src;
            Verify(!demo.IsHeld(item) && !demo.preview.enabled && r.enabled && r.sprite==sprite &&
                r.sprite.pivot==pivot && r.transform.localScale==Vector3.one &&
                item.location==final && r.transform.position==At(final) &&
                (accepted ? Zone(item)==target : zone==item.zone),
                $"{r.name} {Zone(item)} {final} {(escape ? "Escape" : expected.ToString())}");
        }

        static IEnumerable Drawer(int index)
        {
            var dr=demo.drawers[index];
            bool closing=demo.DrawerReady(index);
            var handle=dr.Handle(closing ? dr.depth : 0);
            Pointer(handle,true); yield return null;
            Pointer(handle,false); yield return null;
            double start=Time.realtimeSinceStartupAsDouble;
            while((closing ? demo.ActiveDrawer>=0 : !demo.DrawerReady(index)) && !Expired(start)) yield return null;
            Verify((closing ? demo.ActiveDrawer<0 : demo.DrawerReady(index)) &&
                demo.drops.Where(d=>demo.grid.surfaces[d.zone].drawer==index).All(d=>d.item.enabled!=closing),
                dr.id+(closing?" closed":" opened"));
        }

        static IEnumerable Toggle()
        {
            int goal=demo.Open ? 46 : 0;
            Pointer(Away,false,toggle:true); yield return null;
            Pointer(Away,false); yield return null;
            double start=Time.realtimeSinceStartupAsDouble;
            while(demo.Step!=goal && !Expired(start)) yield return null;
            Verify(demo.Step==goal,"door step "+goal);
        }

        static IEnumerable Reset()
        {
            Pointer(Away,false,reset:true); yield return null;
            Pointer(Away,false); yield return null;
            Verify(demo.Open && demo.ActiveDrawer<0 && demo.drops.All(d=>d.zone==0 &&
                d.item.enabled && d.item.transform.position==d.start && d.location==WarmOakDemo.Pixel(d.start)), "reset");
        }

        static IEnumerable Slide(bool open,bool drag)
        {
            Vector3 a=WarmOakDemo.World(614,244), b=WarmOakDemo.World(646,260);
            Pointer(open?a:b,true); yield return null;
            if(drag) { Pointer(open?b:a,true); yield return null; }
            Pointer((open==drag)?b:a,false); yield return null;
            double start=Time.realtimeSinceStartupAsDouble;
            while((open ? !demo.TrayOpen : demo.TraySlide!=32) && !Expired(start)) yield return null;
            Verify(open ? demo.TrayOpen : demo.TraySlide==32,"keyboard shelf "+(open?"extended":"retracted"));
        }

        static IEnumerable Insert(int from,int to,bool escape=false)
        {
            var rack=demo.rack;
            var ids=Enumerable.Range(0,8).Select(rack.ShirtAt).ToList();
            var src=At(rack.Hook(from)+new Vector2Int(0,20));
            var dst=to<0 ? Away : At(rack.Hook(to)+new Vector2Int(0,20));
            int id=ids[from];
            Pointer(src,true); yield return null;
            Verify(rack.Active && demo.Interacting,"picked hanging shirt "+from);
            Pointer(dst,true); yield return null;
            Verify(ids.SequenceEqual(Enumerable.Range(0,8).Select(rack.ShirtAt)),"preview never commits");
            if(from==0 && to==7 && !escape) Capture("20_Insertion");
            if(to>=0)
            {
                Verify(WarmOakDemo.Pixel(rack.shirts[id].transform.position)==rack.Hook(to)+new Vector2Int(0,-5),
                    "correct sleeve picked "+from+" to "+to);
                if(!escape)
                {
                    ids.RemoveAt(from);
                    ids.Insert(to,id);
                }
            }
            if(escape) { Pointer(dst,true,escape:true); yield return null; }
            Pointer(dst,false); yield return null;
            Verify(!demo.Interacting && Enumerable.Range(0,8).All(i=>rack.ShirtAt(i)==ids[i] &&
                WarmOakDemo.Pixel(rack.shirts[ids[i]].transform.position)==rack.Hook(i)),
                $"rail insertion {from} to {to}, escape {escape}");
        }

        static IEnumerable SortShirts()
        {
            for(int i=0;i<8;i++)
            {
                int slot=Enumerable.Range(i,8-i).Single(k=>demo.rack.ShirtAt(k)==i);
                if(slot!=i) foreach(var f in Insert(slot,i)) yield return f;
            }
            Verify(Enumerable.Range(0,8).All(i=>demo.rack.ShirtAt(i)==i),"full sorted rail");
        }

        static IEnumerable Arrange(bool reverse)
        {
            foreach(var f in Slide(true,!reverse)) yield return f;
            var data=JObject.Parse(File.ReadAllText(WarmOakScene.Root+"Layout.json"));
            var items=reverse ? demo.drops.Reverse() : demo.drops.AsEnumerable();
            foreach(var d in items)
            {
                var spec=data["items"].Single(t=>(string)t["instanceId"]==d.item.name)["example"];
                var p=spec["pivotPx"];
                string surface=(string)spec["surface"];
                int index=Array.FindIndex(demo.drawers,t=>t.id==surface);
                if(index>=0) foreach(var f in Drawer(index)) yield return f;
                if(!reverse)
                {
                    foreach(var f in Drag(d,158,241,null,Status.Edge)) yield return f;
                    foreach(var f in Drag(d,(int)p[0],(int)p[1],surface,escape:true)) yield return f;
                }
                foreach(var f in Drag(d,(int)p[0]+1,(int)p[1],surface)) yield return f;
                Verify(d.location==new Vector2Int((int)p[0],(int)p[1]),d.item.name+" snaps from 1px away");
                if(!reverse) foreach(var f in Drag(d,157,243,null,Status.Edge)) yield return f;
                if(index>=0) foreach(var f in Drawer(index)) yield return f;
            }
        }

        static IEnumerator Check()
        {
            yield return null;
            Verify(demo && demo.drops.Length==50 && demo.drawers.Length==6,"scene bindings");
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            mouse=InputSystem.AddDevice<Mouse>();
            keyboard=InputSystem.AddDevice<Keyboard>();
            Pointer(Away,false); yield return null;

            Capture("01_Floor");
            var rail=demo.rack;
            Verify(!rail.initial.SequenceEqual(Enumerable.Range(0,8)),"mixed colours at start");
            for(int slot=0;slot<8;slot++)
                foreach(var f in Insert(slot,(slot+1)%8,true)) yield return f;
            foreach(var f in Insert(0,7)) yield return f;
            foreach(var f in Insert(7,3)) yield return f;
            foreach(var f in Insert(2,6,true)) yield return f;
            foreach(var f in Insert(5,-1)) yield return f;
            foreach(var f in Reset()) yield return f;
            Verify(rail.initial.SequenceEqual(Enumerable.Range(0,8).Select(rail.ShirtAt)),"reset shirts");
            var laptop=Item("IT_02");
            // Releasing outside the camera must discard a perfectly valid desk preview.
            var grab=Solid(laptop);
            var source=laptop.location;
            Pointer(At(source)+grab,true);yield return null;
            Pointer(WarmOakDemo.World(532,231)+grab,true);yield return null;
            Verify(demo.IsHeld(laptop)&&demo.Verdict==Status.Ready,"drag session has a valid desk preview");
            Pointer(WarmOakDemo.World(-500,260),false);yield return null;
            Verify(!demo.IsHeld(laptop)&&!demo.preview.enabled&&laptop.location==source&&
                laptop.item.transform.position==At(source)&&laptop.shadow.enabled,"outside release restores laptop and shadow");

            var blue=Item("IT_13_BLUE");
            var jeans=Item("IT_13_JEANS");
            var ssd=Item("BR_03");
            foreach(var f in Drag(laptop,532,231,"Desk")) yield return f;
            foreach(var f in Drag(laptop,628,183,"Desk")) yield return f;
            foreach(var f in Drag(laptop,667,187,null,Status.Edge)) yield return f;
            foreach(var f in Drag(laptop,727,369,"Bed")) yield return f;
            foreach(var f in Drag(laptop,532,231,"Desk",escape:true)) yield return f;
            foreach(var f in Drag(laptop,532,231,"Desk")) yield return f;
            foreach(var f in Drag(Item("BR_02"),537,225,null,Status.Occupied)) yield return f;
            foreach(var f in Drag(Item("BOOT_LOCAL"),550,210,null,Status.WrongSurface)) yield return f;
            foreach(var f in Drag(blue,400,321,"UpperShelf",guided:new Vector2Int(396,323))) yield return f;
            foreach(var f in Drag(blue,460,291,null,Status.Edge)) yield return f;
            foreach(var f in Drag(blue,444,299,"UpperShelf")) yield return f;
            foreach(var f in Drag(jeans,400,356,"LowerShelf")) yield return f;
            foreach(var f in Drag(Item("IT_13_SAGE"),444,299,null,Status.Occupied)) yield return f;
            foreach(var f in Drag(Item("IT_07"),776,262,"Nightstand")) yield return f;
            foreach(var f in Drag(Item("IT_15"),745,260,"Nightstand")) yield return f;
            Capture("12_Choices");
            foreach(var f in Toggle()) yield return f;
            foreach(var f in Drag(Item("IT_13_SAGE"),400,321,null,Status.Locked)) yield return f;
            foreach(var f in Toggle()) yield return f;

            // Open a specific compatible drawer via a short hold, then move the same item
            // to a different drawer and back to an unoccupied spot on the ground.
            Pointer(At(ssd.location)+Solid(ssd),true); yield return null;
            Pointer(demo.drawers[3].Handle(0),true); yield return null;
            double wait=Time.realtimeSinceStartupAsDouble;
            while(!demo.DrawerReady(3) && !Expired(wait)) yield return null;
            Verify(demo.DrawerReady(3),"hover a compatible handle");
            Pointer(WarmOakDemo.World(560,302)+Solid(ssd),false); yield return null;
            Verify(Zone(ssd)=="Desk2","choose second drawer");
            foreach(var f in Drawer(3)) yield return f;
            Verify(!ssd.item.enabled,"stored SSD hidden");
            foreach(var f in Drawer(3)) yield return f;
            Verify(ssd.item.enabled && ssd.location==new Vector2Int(560,302),"SSD keeps chosen position");
            foreach(var f in Drag(ssd,WarmOakDemo.Pixel(ssd.start).x,WarmOakDemo.Pixel(ssd.start).y,"Floor")) yield return f;
            foreach(var f in Drawer(3)) yield return f;
            foreach(var f in Drawer(4)) yield return f;
            foreach(var f in Drag(ssd,560,314,"Desk3")) yield return f;
            foreach(var f in Reset()) yield return f;

            // A loose drop close to a cell must centre on it, including the back row.
            // A second object at that cell must be rejected and stay on the floor.
            foreach(var f in Drawer(0)) yield return f;
            foreach(var f in Drag(Item("BeltNavy"),460,360,"WardrobeTop",guided:new Vector2Int(468,356))) yield return f;
            foreach(var f in Drag(Item("Socks0"),468,356,null,Status.Occupied)) yield return f;
            foreach(var f in Drag(Item("Socks0"),484,364,"WardrobeTop",guided:new Vector2Int(492,368))) yield return f;
            foreach(var f in Drawer(0)) yield return f;
            foreach(var f in Drawer(1)) yield return f;
            foreach(var f in Drag(Item("Towel0"),488,390,"WardrobeBottom",guided:new Vector2Int(496,386))) yield return f;
            foreach(var f in Drag(Item("Briefs0"),464,370,"WardrobeBottom",guided:new Vector2Int(472,374))) yield return f;
            foreach(var f in Reset()) yield return f;

            foreach(var f in Arrange(false)) yield return f;
            foreach(var f in SortShirts()) yield return f;
            Capture("02_Open");
            // Compare the composited rack with the original artwork in the same
            // camera. Only switch off the live layers, never redraw the reference.
            rail.lining.enabled=false;
            foreach(var r in rail.shirts) r.enabled=false;
            Capture("19_OriginalRail");
            rail.lining.enabled=true;
            foreach(var r in rail.shirts) r.enabled=true;
            Verify(File.ReadAllBytes(Folder+"02_Open.png").SequenceEqual(File.ReadAllBytes(Folder+"19_OriginalRail.png")),
                "sorted shirts reproduce the entire original wardrobe rail pixel for pixel");
            for(int i=0;i<demo.drawers.Length;i++)
            {
                foreach(var f in Drawer(i)) yield return f;
                Capture((i+5).ToString("00")+"_"+demo.drawers[i].id);
                foreach(var f in Drawer(i)) yield return f;
            }
            Vector3 handle=demo.panels[0].transform.position+new Vector3(43,-102,0)/128;
            Vector3 half=handle+new Vector3(46,23,0)/128;
            Pointer(handle,true); yield return null;
            Pointer(half,true); yield return null;
            Pointer(half,false); yield return null;
            Verify(demo.Step==23,"slide halfway");
            Capture("03_Half");
            Pointer(half,true); yield return null;
            Pointer(handle+2*(half-handle),true); yield return null;
            Pointer(handle+2*(half-handle),false); yield return null;
            Verify(demo.Step==46,"slide closed");
            Capture("04_Closed");
            Pointer(At(rail.Hook(3)+new Vector2Int(0,20)),true); yield return null;
            Verify(!rail.Active,"no hanger through closed panels");
            Pointer(At(rail.Hook(3)+new Vector2Int(0,20)),false); yield return null;
            wait=Time.realtimeSinceStartupAsDouble;
            while(!demo.Open && !Expired(wait)) yield return null;
            foreach(var f in Toggle()) yield return f;
            Pointer(At(blue.location)+Solid(blue),true); yield return null;
            Verify(!demo.IsHeld(blue),"no grabbing through the door");
            Pointer(At(blue.location)+Solid(blue),false); yield return null;
            wait=Time.realtimeSinceStartupAsDouble;
            while(!demo.Open && !Expired(wait)) yield return null;
            Verify(demo.Open,"tap to reopen");
            foreach(var f in Drawer(0)) yield return f;
            foreach(var f in Toggle()) yield return f;
            Verify(demo.ActiveDrawer<0 && demo.Step==46,"retract drawer before closing wardrobe");
            foreach(var f in Reset()) yield return f;
            foreach(var f in Arrange(true)) yield return f;
            foreach(var f in SortShirts()) yield return f;
            Capture("11_Reverse");
            Verify(File.ReadAllBytes(Folder+"02_Open.png").SequenceEqual(File.ReadAllBytes(Folder+"11_Reverse.png")),
                "identical final render in reverse order");
            // Make a second arrangement with the exact same items. Use the floor temporarily
            // whenever the new position is occupied, just as a player would.
            foreach(var f in Drag(blue,368,553,"Floor")) yield return f;
            foreach(var f in Drag(Item("IT_13_SAGE"),444,299,"UpperShelf")) yield return f;
            foreach(var f in Drag(blue,420,311,"UpperShelf")) yield return f;
            foreach(var f in Drag(Item("IT_07"),456,594,"Floor")) yield return f;
            foreach(var f in Drag(Item("IT_06"),772,262,"Nightstand")) yield return f;
            foreach(var f in Drag(Item("IT_07"),676,184,"Desk")) yield return f;
            foreach(var f in Drag(laptop,503,557,"Floor")) yield return f;
            foreach(var f in Drag(Item("BR_02"),565,211,"Desk")) yield return f;
            foreach(var f in Drag(laptop,623,193,"Desk")) yield return f;
            foreach(var f in Drag(Item("IT_14"),642,568,"Floor")) yield return f;
            foreach(var f in Drag(Item("BR_12"),994,284,"Wall")) yield return f;
            foreach(var f in Drag(Item("IT_14"),918,246,"Wall")) yield return f;
            foreach(var f in Drag(Item("IT_08"),733,349,"Bed")) yield return f;
            foreach(var f in TapKey(Key.Escape)) yield return f;
            Capture("13_Rearranged");

            // Prove all 50 items can move again after placement, without a preassigned target.
            foreach(var d in demo.drops)
            {
                int index=demo.grid.surfaces[d.zone].drawer;
                if(index>=0) foreach(var f in Drawer(index)) yield return f;
                var previous=d.location;
                var zone=Zone(d);
                Vector2Int? free=null;
                for(int y=556;y<=626 && !free.HasValue;y+=8)
                for(int x=370;x<=710;x+=8)
                {
                    var p=WarmOakGrid.Snap(d,new Vector2Int(x,y));
                    if((p-previous).sqrMagnitude<80*80) continue;
                    if(demo.grid.Resolve(demo,d,p,out int z)==Status.Ready && z==0)
                    {
                        free=p;
                        break;
                    }
                }
                if(!free.HasValue) throw new InvalidDataException("No alternate floor spot for "+d.label);
                foreach(var f in Drag(d,free.Value.x,free.Value.y,"Floor")) yield return f;
                foreach(var f in Drag(d,previous.x,previous.y,zone)) yield return f;
                if(index>=0) foreach(var f in Drawer(index)) yield return f;
            }
            Capture("14_RoundTrip");
            Verify(File.ReadAllBytes(Folder+"13_Rearranged.png").SequenceEqual(File.ReadAllBytes(Folder+"14_RoundTrip.png")),
                "all 50 moved to alternate floor positions and back without drift");
            var keyboardItem=Item("IT_04");
            var before=keyboardItem.location;
            foreach(var f in Slide(false,true)) yield return f;
            Verify(keyboardItem.location==before && WarmOakDemo.Pixel(keyboardItem.item.transform.position)==before-new Vector2Int(32,16),
                "keyboard follows retracted shelf");
            Capture("15_TrayIn");
            foreach(var f in Slide(true,false)) yield return f;
            Verify(keyboardItem.location==before && keyboardItem.item.enabled &&
                WarmOakDemo.Pixel(keyboardItem.item.transform.position)==before,"keyboard returns to its grid point");
            foreach(var f in Drag(demo.chair,465,575,"Floor")) yield return f;
            foreach(var f in Drag(demo.chair,490,574,"Floor",escape:true)) yield return f;
            foreach(var f in Drag(demo.chair,685,410,null,Status.WrongSurface)) yield return f;
            Capture("16_Chair");
            foreach(var f in Drag(demo.chair,589,389,"Floor")) yield return f;
            foreach(var f in Drag(Item("PILLOW_LOCAL"),488,393,"Floor")) yield return f;
            foreach(var f in Drag(Item("BR_12"),1014,320,"Wall",guided:new Vector2Int(1014,318))) yield return f;
            Capture("17_ReportedSpots");
            Verify(demo.grid.CanExtend(demo,0) && demo.grid.CanExtend(demo,1),
                "thin cushion clears drawer volume");
            foreach(var f in Drawer(1)) yield return f;
            foreach(var f in Drawer(1)) yield return f;
            foreach(var f in Drag(demo.chair,456,417,null,Status.Occupied)) yield return f;
            foreach(var f in Drag(Item("IT_03"),454,558,"Floor")) yield return f;
            foreach(var f in Drag(laptop,490,578,"Floor")) yield return f;
            var crt=Item("IT_03");
            Vector2Int? both=null;
            for(int y=495;y<=574 && !both.HasValue;y++)
            for(int x=430;x<525;x++)
            {
                var px=new Vector2Int(x,y);
                if(crt.Contains(px) && laptop.Contains(px)) { both=px; break; }
            }
            Verify(both.HasValue && laptop.item.sortingOrder>crt.item.sortingOrder,
                "shared visible pixels allowed for separate volumes");
            Capture("18_Occlusion");
            Pointer(At(both.Value),true,behind:true); yield return null;
            Verify(demo.IsHeld(crt),"Shift picks the rear item through an occluder");
            Pointer(At(both.Value),false,escape:true); yield return null;
            foreach(var f in Drag(laptop,480,569,null,Status.Occupied)) yield return f;
            foreach(var f in Drag(Item("BR_12"),918,246,null,Status.Occupied)) yield return f;
            foreach(var f in Reset()) yield return f;
            Verify(demo.chair.item.transform.position==demo.chair.start && demo.TraySlide==32,"reset chair and tray");

            // Hover highlight & left item guide for loose item and hanging shirt.
            Pointer(At(laptop.location)+Solid(laptop),false); yield return null;
            Verify(demo.HoveredDrop==laptop && laptop.suggestion=="Mặt bàn","hover bedroom laptop");
            Capture("21_HoverItem");
            Pointer(At(rail.Hook(0)+new Vector2Int(0,20)),false); yield return null;
            Verify(demo.HoveredShirt==0,"hover bedroom hanging shirt");
            Capture("22_HoverShirt");
            Pointer(Away,false); yield return null;
            Verify(demo.HoveredDrop==null && demo.HoveredShirt<0,"unhover bedroom");

            // Single-G gather & carry basket in Bedroom.
            foreach(var f in TapKey(Key.G)) yield return f;
            Verify(demo.Bag.Collecting && demo.Bag.Visible,"bedroom G on");
            foreach(var f in ClickPoint(At(demo.chair.location)+Solid(demo.chair))) yield return f;
            Verify(demo.Bag.Count==0 && !demo.chair.inBasket,"chair rejected from basket");
            foreach(var d in new[]{laptop,ssd,blue})
                foreach(var f in ClickPoint(At(d.location)+Solid(d))) yield return f;
            Verify(demo.Bag.Count==3 && laptop.inBasket && !laptop.item.enabled && ssd.inBasket && blue.inBasket,"gather 3 bedroom items");
            Capture("23_Basket");
            foreach(var f in TapKey(Key.B)) yield return f;
            Verify(demo.Bag.Visible,"bedroom B hotkey disabled");
            // Swap slot 0 (laptop) with slot 2 (blue)
            var slot0=At(Vector2Int.RoundToInt(BasketUI.SlotRect(0).center));
            var slot1=At(Vector2Int.RoundToInt(BasketUI.SlotRect(1).center));
            var slot2=At(Vector2Int.RoundToInt(BasketUI.SlotRect(2).center));
            Pointer(slot0,true); yield return null;
            Pointer(slot2,true); yield return null;
            Pointer(slot2,false); yield return null;
            Verify(demo.Bag[2]=="IT_02" && demo.Bag[0]=="IT_13_BLUE","bedroom basket slot swap");
            // Drag laptop from slot 2 onto Desk
            Pointer(slot2,true); yield return null;
            Pointer(At(new Vector2Int(532,231)),true); yield return null;
            Pointer(At(new Vector2Int(532,231)),false); yield return null;
            Verify(!laptop.inBasket && laptop.item.enabled && Zone(laptop)=="Desk" && demo.Bag.Count==2,"bedroom basket to desk");
            // Invalid drop and Esc cancel keep ssd safely in basket
            Pointer(slot1,true); yield return null;
            Pointer(At(new Vector2Int(158,241)),true); yield return null;
            Pointer(At(new Vector2Int(158,241)),false); yield return null;
            Verify(ssd.inBasket && demo.Bag.Count==2,"bedroom invalid drop restores basket");
            Pointer(slot1,true); yield return null;
            Pointer(At(new Vector2Int(532,231)),true); yield return null;
            Pointer(At(new Vector2Int(532,231)),true,escape:true); yield return null;
            Pointer(At(new Vector2Int(532,231)),false); yield return null;
            Verify(ssd.inBasket && demo.Bag.Count==2,"bedroom Esc restores basket");
            foreach(var f in TapKey(Key.G)) yield return f;
            Verify(!demo.Bag.Collecting && !demo.Bag.Visible && demo.Bag.Count==2,"bedroom G hides basket");
            foreach(var f in ClickPoint(At(Vector2Int.RoundToInt(BasketUI.GatherButton.center)))) yield return f;
            Verify(demo.Bag.Collecting && demo.Bag.Visible,"bedroom gather button reopens basket");
            foreach(var f in TapKey(Key.Escape)) yield return f;
            Verify(!demo.Bag.Visible && !demo.Bag.Collecting,"bedroom Esc hides basket");
            foreach(var f in Reset()) yield return f;
            Verify(demo.Bag.Count==0 && !demo.Bag.Visible && !ssd.inBasket && !blue.inBasket,"bedroom reset clears basket");

            Debug.Log("WarmOak PLAY CHECK COMPLETE");
        }
    }
}
