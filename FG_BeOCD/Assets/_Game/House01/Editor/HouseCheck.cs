using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using static BeOCD.LivingRoom.LivingLayout;
using System.Collections.Generic;
using P = UnityEngine.Vector2Int;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

using BeOCD.Carry;
using BeOCD.LivingRoom;
using BeOCD.BathV3;
using BeOCD.WarmOak;
using KitchenDemo=BeOCD.KitchenV3.KitchenDemo;
using KitchenGrid=BeOCD.KitchenV3.KitchenGrid;
using V=UnityEngine.Vector2;

namespace BeOCD.House01
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class HouseCheck
    {
        public static void BedroomBuild()
        {
            WarmOakScene.Build();
            HouseScene.Build();
        }

        const string KeyName = "BeOCD.House01.PlayCheck";
        const string Folder = "ArtPreviews/House01_Welcome/Unity/";
        static HouseDemo demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(HouseScene.PathToScene);
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(KeyName, true);
            Register();
        }

        [InitializeOnLoadMethod]
        static void Register()
        {
            if (!Application.isBatchMode || !SessionState.GetBool(KeyName, false)) return;
            timeout = EditorApplication.timeSinceStartup + 240;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > timeout) throw new TimeoutException("Play mode check timed out.");
                if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                    EditorApplication.timeSinceStartup < timeout - 237) return;
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorApplication.EnterPlaymode();
                    return;
                }
                if (!EditorApplication.isPlaying) return;
                if (started) return;
                demo = UnityEngine.Object.FindAnyObjectByType<HouseDemo>();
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
            Debug.Log("House01 batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("House01 FAIL " + name);
            Debug.Log("House01 PASS " + name);
        }

        static void At(V point, bool down=false, Key key=Key.None, bool right=false)
        {
            Rect r=demo.ActiveCamera.pixelRect;
            var screen=new V(r.x+point.x*r.width/1280,r.yMax-point.y*r.height/720);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.Update();
            InputState.Change(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left, down).WithButton(MouseButton.Right,right), InputUpdateType.Manual);
            InputState.Change(keyboard,
                key!=Key.None ? new KeyboardState(key) : new KeyboardState(), InputUpdateType.Manual);
        }

        static void Capture(string name,int width=1280,int height=720)
        {
            var cam = demo.ActiveCamera;
            var old = RenderTexture.active;
            var rect = cam.rect;
            var buffer = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var image = new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                cam.targetTexture = buffer;
                cam.rect = new Rect(0,0,1,1);
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = buffer;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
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
        static void Need(bool condition,string what)
        {
            if(!condition)throw new InvalidOperationException(what+"  "+demo.State+"  "+demo.Position);
        }
        static IEnumerable Wait(Func<bool> until,string why,float seconds=9)
        {
            double timeoutAt=Time.realtimeSinceStartupAsDouble+seconds;
            while(!until())
            {
                Need(Time.realtimeSinceStartupAsDouble<timeoutAt,"timeout "+why);
                yield return null;
            }
            yield return null;
        }
        static IEnumerable Await(Phase state)=>Wait(()=>demo.State==state,state.ToString());
        static IEnumerable Click(V p)
        {
            At(p,true);yield return null;At(p);yield return null;
        }
        static IEnumerable Tap(Key key)
        {
            At(V.zero,false,key);yield return null;At(V.zero);yield return null;
        }
        static IEnumerable Drag(V p,V target)
        {
            At(p,true);yield return null;
            Need(demo.Current.Busy,"pick "+p);
            At(target,true);yield return null;At(target);yield return null;
        }
        static P Grip(Rect rect,Func<P,bool> pick)
        {
            P c=P.RoundToInt(rect.center);
            for(int d=0;d<=Math.Max(rect.width,rect.height);d++)
            for(int x=-d;x<=d;x++)foreach(int y in new[]{d-Math.Abs(x),Math.Abs(x)-d})
            {
                P p=c+new P(x,y);
                if(rect.Contains(p)&&pick(p))return p;
            }
            throw new InvalidOperationException("No grip at "+rect);
        }
        static void Navigation()
        {
            var m=demo.Map;
            int count=0;
            for(int f=0;f<2;f++)
            foreach(V p in m.Nodes(f))
            {
                var current=p;
                var path=m.Path(f,p,m.stairs[f],true);
                Need(path.Count>0&&path.Last()==m.stairs[f],"route "+p);
                foreach(V q in path){Need(m.Free(f,current,q),"blocked "+q);current=q;}
                foreach(V d in new[]{V.right,V.left,V.up,V.down})
                {
                    Need(m.Free(f,p,m.Move(f,p,600*d)),"tunnel "+p);
                    count++;
                }
            }
            void Stop(int level,int u,int v,int du,int dv,int x,int y)
                => Need(m.Move(level,new V(u,v),new V(du,dv))==new V(x,y),"contact "+x+" "+y);
            Stop(0,120,160,-200,0,62,160);
            Stop(0,120,216,-200,0,58,216);
            Stop(0,476,130,0,-300,476,63);
            Stop(0,300,200,0,-300,300,123);
            Stop(1,300,200,0,-300,300,156);
            Stop(1,480,180,0,-300,480,62);
            Stop(1,120,180,-200,0,62,180);
            Stop(1,62,180,-10,20,62,200);
            Need(!m.Free(0,new V(48,96),new V(48,240)) && m.Path(0,new V(48,96),new V(48,240),true).Count>2,"detour");
            Need(m.Free(0,new V(62,160),new V(62,200))&&!m.Free(0,new V(61,160),new V(61,200)),"edge +/- 1px");
            Need(!m.Free(0,new V(448,40),new V(448,40))&&!m.Free(1,new V(455,40),new V(455,40)),"narrow gaps");
            Need(m.Path(1,m.stairs[1],new V(305,110),true).Count==0,"unreachable exact destination");
            int doors=0;
            var rooms=JObject.Parse(demo.story.text)["rooms"];
            for(int f=0;f<2;f++)
            foreach(V p in m.Nodes(f))
            foreach(var id in f==0?new[]{"Living","Kitchen"}:new[]{"Bedroom","Bath"})
            {
                V target=HallMap.Pair(rooms[id]["spawn"]);
                var at=p;
                foreach(var q in m.Path(f,p,target,true))
                {
                    Need(m.Free(f,at,q),"blocked door path "+id);
                    at=q;
                }
                Need(at==target,"unreachable door "+id);doors++;
            }
            Verify(count==3256,"814 routes, "+count+" moves, "+doors+" door paths, 7 blockers and wall slide");
        }
        static IEnumerable Enter(int x,int y,string name)
        {
            foreach(var f in Click(new V(x,y)))yield return f;
            foreach(var f in Await(Phase.Speech))yield return f;
            Need(!demo.Current.driver.enabled&&demo.Current.Remaining>0,"fresh room");
            Capture(name+"_Entry");
            foreach(var f in Tap(Key.Space)) yield return f;
            foreach(var f in Tap(Key.Space)) yield return f;
            Need(demo.State==Phase.Speech&&!demo.Current.driver.enabled,"guide before cleaning");
            Capture(name+"_Guide");
            At(new V(1051,87),true);yield return null;yield return null;
            Need(!demo.Current.driver.enabled && demo.State==Phase.Release,"hold final click");
            At(new V(1051,87));
            foreach(var f in Await(Phase.Clean))yield return f;
            Need(!demo.Current.Busy&&demo.Current.driver.enabled,"clean handoff");
            Capture(name+"_Start");
            Verify(true,name+" entered, loose "+demo.Current.Remaining);
        }
        static IEnumerable Leave(int n)
        {
            yield return null;
            Need(demo.Current.Done,"still loose "+string.Join(",",demo.Current.left));
            foreach(var f in Click(new V(272,35)))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            Verify(demo.Completed==n,"completed "+n);
        }
        static void Arrange(LivingDemo demo)
        {
            var data=JObject.Parse(demo.manifest.text);
            var g=new LivingLayout(demo.manifest.text);
            for(int i=0;i<55;i++)g.Items[i].surface=Surface.Bag;
            var failures=new List<string>();
            foreach(var entry in data["states"]["02_Arranged"].Children<JProperty>())
            {
                int i=g.Index(entry.Name);
                var q=entry.Value;
                int u=(int)q["base"][0],v=(int)q["base"][1],z=(int)q["base"][2];
                string pose=(string)q["pose"];
                int d=((int?)q["drawer"]??0)-1;
                if(g.Open>=0 && d!=g.Open)g.Toggle(g.Open);
                if(d>=0 && g.Open!=d)g.Toggle(d);
                P target=Project(u,v,z);
                if(d>=0)target.x+=38;
                if(d>=0)target.y+=19;
                if(pose=="up")target=Project(177,23,30);
                var plan=g.Resolve(i,target,P.zero,g.Book(i)?pose=="flat":(bool?)null);
                if(!plan.Accepted){failures.Add(entry.Name+" invalid");continue;}
                g.Commit(i,plan);
                Spot p=g.Items[i];
                if(p.pose!=pose || Math.Abs(p.u-u-(d>=0?38:0))>6 || Math.Abs(p.v-v)>6 || Math.Abs(p.z-z)>3)
                    failures.Add(entry.Name+" at "+p.surface+" "+p.u+","+p.v+","+p.z);
            }
            Need(failures.Count==0,string.Join(" / ",failures));

            for(int i=0;i<g.Items.Length;i++)
            {
                Need(g.ClearOfFurniture(i,g.Items[i]),"living furniture "+g.ids[i]);
                for(int j=0;j<i;j++)Need(!g.Overlap(i,g.Items[i],j,g.Items[j]),"living collision "+i+"/"+j);
            }
            Verify(g.Seasons()==4,"55 approved destinations through Resolve, no collisions");
            Array.Copy(g.Items,demo.Grid.Items,g.ids.Length);
        }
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
        static IEnumerable Living()
        {
            var d=(LivingDemo)demo.Current.driver;
            var g=d.Grid;
            int i=g.Index("BK_02");
            P Grab(int n){var b=d.Bounds(n);return Grip(new Rect(b.position,b.size),q=>d.Pick(q)==n);}
            var start=g.Items[i];
            V end=Project(28,91,14)-new P(0,14);
            Need(!demo.Current.LetterFound,"no premature book clue");
            At(Grab(i),true);yield return null;
            At(end,true);yield return null;
            At(end,true,Key.Escape);yield return null;
            At(end);yield return null;
            Need(!demo.Current.Busy && g.Items[i].Equals(start),"Esc cancels before leaving");
            Need(demo.Current.LetterFound,"lifting book reveals letter");
            foreach(var f in ReadLetter("Living",true))yield return f;
            foreach(var f in Drag(Grab(i),end))yield return f;
            Need(g.Items[i].surface==Surface.Bottom && g.Items[i].pose=="upright","book insertion");
            foreach(var f in Tap(Key.G))yield return f;
            foreach(var f in Click(Grab(g.Index("BK_05"))))yield return f;
            Need(g.Bag.Count==1,"collect");
            int before=demo.Current.Remaining;
            foreach(var f in Click(new V(270,30)))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            foreach(var f in Click(new V(470,230)))yield return f;
            foreach(var f in Await(Phase.Clean))yield return f;
            Need(demo.Current.LetterRead,"re-entry retains letter");
            Verify(d==demo.Current.driver && g.Bag.Count==1 && before==demo.Current.Remaining && g.Items[i].surface==Surface.Bottom,
                "re-entry retains layout, bag, dialogue state");
            foreach(var f in Tap(Key.G))yield return f;
            g.Bag.Clear();
            Arrange(d);
            yield return null;yield return null;
            Need(demo.Current.Done,"living loose "+string.Join(",",demo.Current.left));
            Need(demo.Stamps==1,"four seasonal shelves");
            At(Grab(i),true);yield return null;
            At(end,true,Key.Escape);yield return null;
            At(end);yield return null;
            Need(!demo.Current.Busy && demo.Stamps==1,"LN06 cancel preserves stamp");
            var book=g.Items[i];
            g.Items[i].surface=Surface.Bag;
            yield return null;
            Need(demo.Stamps==0 && demo.Completed==0,"book removed");
            g.Items[i]=book;
            yield return null;
            Verify(demo.Stamps==1 && demo.Completed==1,"LN06 restore book stamp");
            // Undo a completed room. The holder and its children must not count as stored on the floor.
            var state=g.Items[g.tray];
            g.Items[g.tray].surface=Surface.Floor;
            yield return null;
            Need(demo.Completed==0 && demo.Current.Remaining>1,"tray on floor");
            g.Items[g.tray]=state;
            yield return null;yield return null;
            Capture("Living_Tidy");
        }
        static IEnumerable Kitchen()
        {
            var d=(KitchenDemo)demo.Current.driver;
            var g=d.Grid;
            Need(!demo.Current.LetterFound && demo.Current.Progress==17,"17 pre-stored utensils: "+demo.Current.Progress);
            Verify(demo.Current.Remaining==21&&g.initial.Count(p=>KitchenGrid.Owner(p.s)>0)==38,
                "first kitchen has 21 loose items and 38 pre-stored");
            for(int n=0;n<KitchenGrid.Count;n++)
                Need(g.Error(n,g.current[n])==null,"kitchen start "+g.ids[n]);
            At(Grip(d.Bounds(41),p=>d.Pick(p)==41));yield return null;
            Capture("Kitchen_Spoon");
            foreach(var f in Click(new V(1185,30)))yield return f;
            Need(g.current.SequenceEqual(g.initial)&&demo.Current.Remaining==21,"reset keeps introductory kitchen");
            int[] route={33,6,7,34,35,37,8,9,65,80,81,67,71,68,69,72,73,76,77,79,41,43,44,45,46,47,54,55,56,57,58,59,
                52,53,25,26,5,10,11,14,3,31,19,20,21,23,28,1,2,16,18,24,27,17,30};
            bool checkedKitchenHint=false;
            foreach(int i in route)
            {
                var dest=g.example[i];
                if(g.current[i].Equals(dest))continue;
                int owner=KitchenGrid.Owner(dest.s);
                P from=Grip(d.Bounds(i),p=>d.Pick(p)==i);
                if(owner==0){
                    foreach(var f in Drag(from,dest.Pixel+from-g.current[i].Pixel))yield return f;
                }else{
                    foreach(var f in Drag(from,KitchenDemo.Handle(owner)))yield return f;
                    Need(d.View==owner&&d.Selected==i,"enter storage "+i);
                    var at=dest.rail>=0?d.RailCenter(dest.rail):P.RoundToInt(d.DetailRect(i,dest).center);
                    foreach(var f in Click(at))yield return f;
                    if(owner==4 && !demo.Current.Stamped && !checkedKitchenHint)
                    {
                        checkedKitchenHint=true;
                        foreach(var f in Click(new V(998,34)))yield return f;
                        Need(d.View==4 && demo.RoomHintActive,"kitchen hint click keeps drawer open");
                        foreach(var f in Click(new V(998,34)))yield return f;
                        Need(d.View==4 && !demo.RoomHintActive,"kitchen hint toggle keeps drawer open");
                        demo.Current.FindClue(out _,out var clueTarget);
                        Need(clueTarget.kind==HouseVisit.HintKind.ReturnToRoom && clueTarget.focusRect.width>0f,"kitchen drawer clue highlights close button");
                    }
                    if(g.ids[i]=="KV_05"){
                        Need(d.close[13] && d.close[48] && d.close[52],"pantry close-ups in house prefab");
                        At(new V(90,80));yield return new UnityEngine.WaitForSecondsRealtime(.2f);
                        Capture("Kitchen_Pantry");
                    }
                    foreach(var f in Click(new V(544,145)))yield return f;
                }
                Need(g.current[i].Equals(dest),"kitchen "+i+" expected "+dest+" actual "+g.current[i]);
            }
            Verify(g.current.SequenceEqual(g.example)&&d.Bag.Count==0,"kitchen 82 IDs, mouse-only completion");
            yield return null;Capture("Kitchen_Tidy");
            Need(demo.Current.Stamped && demo.Stamps==2,"21 utensils, stamp without reading");
            foreach(var f in ReadLetter("Kitchen",false))yield return f;
        }
        static IEnumerable ReadLetter(string room,bool hint)
        {
            foreach(var f in Click(new V(780,33)))yield return f;
            foreach(var f in Await(Phase.Letter))yield return f;
            Capture("Letter_"+room);
            foreach(var f in Click(new V(hint?480:655,574)))yield return f;
            foreach(var f in Await(Phase.Clean))yield return f;
            if(hint)Capture("Hint_"+room);
        }
        static IEnumerable SortShirts(WarmOakDemo d,bool reverse)
        {
            for(int i=0;i<8;i++)
            {
                int target=reverse?7-i:i;
                int slot=Enumerable.Range(i,8-i).Single(k=>d.rack.ShirtAt(k)==target);
                if(slot!=i)
                    foreach(var f in Drag(d.rack.Hook(slot)+new P(0,20),d.rack.Hook(i)+new P(0,20)))yield return f;
            }
            yield return null;
            Need(demo.Current.Stamped,"sorted shirts reverse="+reverse);
        }
        static IEnumerable Bedroom()
        {
            var d=(WarmOakDemo)demo.Current.driver;
            V Screen(Vector3 w)=>new V(640+w.x*128,610-w.y*128);
            // Verify Bedroom single-G basket is counted by HouseVisit and Esc closes basket before leaving.
            var sampleItem=d.drops.Single(x=>x.item.name=="IT_02");
            foreach(var f in Tap(Key.G))yield return f;
            Need(d.Bag.Visible && d.Bag.Collecting,"bedroom G opens bag");
            foreach(var f in Click(Screen(sampleItem.item.transform.position+Solid(sampleItem))))yield return f;
            Need(d.Bag.Count==1 && sampleItem.inBasket && demo.Current.left.Contains(sampleItem.label),"bedroom bag counted in HouseVisit");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(demo.State==Phase.Clean && !d.Bag.Visible,"Esc closes bedroom bag before leaving");
            foreach(var f in Tap(Key.G))yield return f;
            var slotCenter=BasketUI.SlotRect(0).center;
            foreach(var f in Drag(slotCenter,Screen(sampleItem.start)))yield return f;
            Need(d.Bag.Count==0 && !sampleItem.inBasket,"bedroom bag unpacks");
            foreach(var f in Tap(Key.G))yield return f;
            foreach(var f in Tap(Key.K))yield return f;
            foreach(var f in Wait(()=>d.TrayOpen,"tray"))yield return f;
            Need(!demo.Current.LetterFound,"wardrobe closed before discovery");
            foreach(var f in Tap(Key.T))yield return f;
            foreach(var f in Wait(()=>d.Open,"wardrobe"))yield return f;
            foreach(var f in ReadLetter("Bedroom",true))yield return f;
            int first=d.rack.ShirtAt(0);
            foreach(var f in Drag(d.rack.Hook(0)+new P(0,20),d.rack.Hook(7)+new P(0,20)))yield return f;
            Verify(d.rack.ShirtAt(7)==first && !d.Interacting,"bedroom hanger insertion");
            foreach(var f in SortShirts(d,false))yield return f;
            foreach(var f in SortShirts(d,true))yield return f;
            Verify(demo.Stamps==3 && demo.Completed<4,"both shirt directions, no early handover");
            var data=JObject.Parse(File.ReadAllText(WarmOakScene.Root+"Layout.json"));
            foreach(var item in d.drops)
            {
                var spec=data["items"].Single(t=>(string)t["instanceId"]==item.item.name)["example"];
                var p=spec["pivotPx"];
                var end=new P((int)p[0],(int)p[1]);
                string surface=(string)spec["surface"];
                int drawer=Array.FindIndex(d.drawers,t=>t.id==surface);
                if(drawer>=0)
                {
                    foreach(var f in Click(Screen(d.drawers[drawer].Handle(0))))yield return f;
                    foreach(var f in Wait(()=>d.DrawerReady(drawer),"drawer"))yield return f;
                }
                var offset=Solid(item);
                foreach(var f in Drag(Screen(item.item.transform.position+offset),Screen(WarmOakDemo.World(end.x+1,end.y)+offset)))yield return f;
                Need(item.location==end && d.grid.surfaces[item.zone].id==surface,"bedroom "+item.item.name+" to "+surface);
                if(drawer>=0)
                {
                    var q=d.drawers[drawer];
                    foreach(var f in Click(Screen(q.Handle(q.depth))))yield return f;
                    foreach(var f in Wait(()=>d.ActiveDrawer<0,"close drawer"))yield return f;
                }
            }
            Verify(d.drops.Length==50,"50 bedroom moves, 1px snap, desk tray and drawers");
            yield return null;Capture("Bedroom_Tidy");
        }

        static IEnumerable Bath()
        {
            var d=(BathroomV3)demo.Current.driver;
            var g=d.Grid;
            Need(demo.Current.hintTargets.Count==demo.Current.left.Count && demo.Current.hintTargets.Count>=4,"bath hint target sync");
            for(int h=0;h<4;h++)
            {
                var ht=demo.Current.hintTargets[h];
                Need(ht.kind==HouseVisit.HintKind.RoomItem && ht.focusRect.width>0f && ht.focusRect.height>0f && ht.sprite,"bath hint target "+h);
            }
            foreach(var f in Click(new V(998,34)))yield return f;
            Need(demo.RoomHintActive,"bath room hint pins on click");
            At(new V(30,90));yield return null;
            Capture("Bath_Hint");
            foreach(var f in Click(new V(998,34)))yield return f;
            Need(!demo.RoomHintActive,"bath room hint toggles off");
            foreach(var f in Tap(Key.M))yield return f;
            Need(d.View==1 && demo.Current.hintTargets[0].kind==HouseVisit.HintKind.ReturnToRoom && demo.Current.hintTargets[0].focusRect.width>0f,"bath cabinet hint points back to room");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(d.View==0,"bath return to room after hint check");
            P Hit(int i)=>Grip(d.Bounds(i),p=>d.Pick(p)==i);
            var sample=JObject.Parse(d.layout.text)["samples"][2]["assignments"];
            foreach(int i in Enumerable.Range(0,65).Where(j=>d.close[j]))
            {
                if(d.View!=0)foreach(var f in Tap(Key.Escape))yield return f;
                if(!d.Bag.Collecting)foreach(var f in Tap(Key.G))yield return f;
                foreach(var f in Click(Hit(i)))yield return f;
                Need(g.row[i]==0,"bath pickup "+i);
                var a=sample[d.close[i].name.Substring(0,5)];
                int r=(int)a["row"];
                foreach(var f in Tap(g.personal[i]?Key.L:Key.M))yield return f;
                foreach(var f in Tap(g.personal[i]?Key.M:Key.L))yield return f;
                foreach(var f in Drag(Hit(i),new P((int)a["x"],BathGrid.Level(r)-20)))yield return f;
                Need(g.row[i]==r,"bath shelf "+i);
            }
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(!d.Bag.Visible,"bath empty bag auto-collapses on cabinet exit");
            foreach(var f in Tap(Key.B))yield return f;
            Need(!d.Bag.Visible,"bath B hotkey disabled");
            Verify(d.Sorted==28 && demo.Current.Remaining==1,"bath cabinets alone do not finish the room");
            foreach(int i in Enumerable.Range(0,g.row.Length).Where(i=>g.row[i]==BathGrid.InRoom &&
                g.spots[i].zone==BathGrid.Zone.Floor && demo.Current.left.Contains(d.labels[i])))
            {
                P from=Hit(i);
                bool found=false;
                foreach(var zone in new[]{BathGrid.Zone.Tank,BathGrid.Zone.Washer})
                {
                    if(found || !g.Allowed(i,zone))continue;
                    var area=g.Surface(zone);
                    for(int u=0;u<area.bounds.xMax&&!found;u+=4)
                    for(int v=0;v<area.bounds.yMax&&!found;v+=4)
                    {
                        var candidate=new BathGrid.Spot(zone,u,v,area.z);
                        if(g.Check(i,candidate)!=BathGrid.Result.Ready)continue;
                        P to=g.Pivot(i,candidate);
                        if(g.Resolve(i,to,out var resolved)!=BathGrid.Result.Ready || resolved.zone!=zone)continue;
                        foreach(var f in Drag(from,from+to-g.Pivot(i,g.spots[i])))yield return f;
                        found=g.spots[i].zone==zone;
                    }
                }
                Need(found,"no surface for "+d.labels[i]);
            }
            yield return null;
            Verify(demo.Current.Done,"bath 28 items, spray, tissues, empty bag. Remaining "+string.Join(",",demo.Current.left));
            Capture("Bath_Tidy");
        }
        static IEnumerable ReturnToBedroom()
        {
            if(demo.Floor==0)
            {
                foreach(var f in Click(new V(1160,661)))yield return f;
                foreach(var f in Await(Phase.Stairs))yield return f;
                foreach(var f in Await(Phase.Hall))yield return f;
            }
            foreach(var f in Click(new V(446,84)))yield return f;
            foreach(var f in Await(Phase.Clean))yield return f;
        }

        static IEnumerable Ending(int expected,int count)
        {
            foreach(var f in Click(new V(1150,184)))yield return f;
            foreach(var f in Await(Phase.Review))yield return f;
            if(count!=2)Capture("Review_"+demo.Stamps);
            foreach(var f in Click(new V(797,582)))yield return f;
            foreach(var f in Await(Phase.Outro))yield return f;
            Verify(demo.MissingRoom==expected && demo.Stamps==count,"ending "+count+"/3 first missing "+expected);
            for(int i=0;i<3;i++)foreach(var f in Tap(Key.Space))yield return f;
            Capture(expected<0?"07_Hug":"07_Notice_"+expected);
            if(expected>=0)
            {
                for(int i=0;i<2;i++)foreach(var f in Tap(Key.Enter))yield return f;
                Capture("07_Angry");
            }
            foreach(var f in Tap(Key.Enter))yield return f;
            if(expected<0)Capture("07_Wink");
            foreach(var f in Tap(Key.Enter))yield return f;
            Need(demo.State==Phase.Exit,"worker exit");
            foreach(var f in Await(Phase.Done))yield return f;
            Capture(expected<0?"08_Done":"08_Caught_"+count);
            if(expected<0)yield break;
            // Editor only. Resume the checkpoint via the menu command between test cases.
            demo.SendMessage("Command","resume");
            foreach(var f in Await(Phase.Hall))yield return f;
        }

        static IEnumerator Check()
        {
            yield return null;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            mouse=InputSystem.AddDevice<Mouse>();keyboard=InputSystem.AddDevice<Keyboard>();
            At(new V(30,90));yield return null;
            Navigation();
            Capture("01_Menu");
            var sources = demo.GetComponents<AudioSource>();
            var track = sources.Single(source => source.loop);
            var fx = sources.Single(source => !source.loop);
            Verify(track.clip && track.clip.name == "Daylight" && track.clip.length > 79 &&
                UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length == 1,
                "looping music and one listener");
            foreach (var f in Click(new V(1222, 54))) yield return f;
            Verify(track.mute && fx.mute, "speaker mutes both channels");
            Capture("01_Muted");
            foreach (var f in Click(new V(1222, 54))) yield return f;
            Verify(!track.mute && !fx.mute && demo.State == Phase.Menu, "speaker unmutes without navigation");
            foreach (var pair in new[] {
                ("BK_08", "Book"), ("Cup0", "Cup"), ("KT_12", "Cup"), ("DS_07", "Cup"),
                ("KT_07", "Plate"), ("DS_04", "Plate"), ("V3_80", "Plate"), ("DS_05", "Ceramic"),
                ("KT_13", "Glass"), ("CT_01", "Metal"), ("CT_05", "Wood"), ("Pillow0", "Fabric"),
                ("Shirt", "Fabric"), ("BTH_13", "Paper"), ("BT_04", "Bottle"), ("Remote", "")
            })
            {
                Need(ItemSound.Family(pair.Item1) == pair.Item2, pair.Item1);
                foreach (var action in new[] { "Lift", "Place", "Set" })
                    Need(Resources.Load<AudioClip>("HouseAudio/" + pair.Item2 + action), pair.Item1 + action);
            }
            foreach (var cue in new[] { "DrawerOpen", "DrawerClose", "CabinetOpen", "CabinetClose",
                "DoorOpen", "DoorClose", "Slide", "Step0", "Step1", "Tap", "Rustle", "Reject" })
                Need(Resources.Load<AudioClip>("HouseAudio/" + cue), cue);
            Verify(true, "material cues, cabinet types and both placement variants");
            foreach(var f in Click(new V(236,390)))yield return f;
            foreach(var f in Click(new V(428,350)))yield return f;
            foreach(var f in Click(new V(818,330)))yield return f;
            yield return null;Capture("02_Choose");
            foreach(var f in Click(new V(781,552)))yield return f;
            Need(demo.State==Phase.Intro&&demo.Player=="Nhi","selected Nhi");
            Capture("03_Intro");
            for(int i=0;i<3;i++)foreach(var f in Tap(Key.Space))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            Capture("04_Hall");Capture("04_Hall_FullHD",1920,1080);
            foreach(var f in Click(new V(788,344)))yield return f;
            At(V.zero,false,Key.LeftArrow);
            foreach(var f in Wait(()=>demo.Position.x==30,"cancel stairs with arrow"))yield return f;
            At(V.zero);yield return null;
            Need(demo.Floor==0 && demo.State==Phase.Hall,"cancel stale action");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(demo.State==Phase.Menu,"pause");
            foreach(var f in Click(new V(236,418)))yield return f;
            Need(demo.State==Phase.Hall && demo.Position.x==30,"resume");
            foreach(var f in Click(demo.Map.ScreenPoint(new V(48,96))))yield return f;
            foreach(var f in Wait(()=>V.Distance(demo.Position,new V(48,96))<1,"go around bench"))yield return f;
            Verify(true,"interrupt stairs, menu/resume, walk around bench");
            foreach(var f in Click(demo.Map.ScreenPoint(new V(120,160))))yield return f;
            foreach(var f in Wait(()=>demo.Position==new V(120,160),"floor click"))yield return f;
            At(V.zero,false,Key.A);
            foreach(var f in Wait(()=>demo.Position.x==62,"bench hit"))yield return f;
            At(V.zero);yield return null;
            Verify(demo.Position==new V(62,160),"keyboard stops at bench");
            foreach(var f in Click(new V(611,69)))yield return f;
            foreach(var f in Click(new V(470,230)))yield return f;
            foreach(var f in Await(Phase.Speech))yield return f;
            Need(demo.Current.driver is LivingDemo,"second door replaces first");
            Capture("Living_Entry");
            for(int i=0;i<2;i++)foreach(var f in Tap(Key.Space))yield return f;
            Need(demo.State==Phase.Speech&&!demo.Current.driver.enabled,"living guide before cleaning");
            Capture("Living_Guide");
            foreach(var f in Tap(Key.Space))yield return f;
            foreach(var f in Await(Phase.Clean))yield return f;
            Capture("Living_Start");
            var living=demo.Current;
            foreach(var f in Living())yield return f;
            foreach(var f in Leave(1))yield return f;
            foreach(var f in Click(new V(82,664)))yield return f;
            foreach(var f in Await(Phase.Menu))yield return f;
            foreach(var f in Click(new V(236,418)))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            Verify(living.LetterRead && demo.Stamps==1,"resume preserves letter and stamp");
            foreach(var f in Enter(611,69,"Kitchen"))yield return f;
            var kitchen=demo.Current;
            foreach(var f in Kitchen())yield return f;
            foreach(var f in Leave(2))yield return f;
            foreach(var f in Click(new V(788,344)))yield return f;
            foreach(var f in Await(Phase.Stairs))yield return f;
            yield return new WaitForSecondsRealtime(.65f);Capture("05_Stairs");
            foreach(var f in Await(Phase.Hall))yield return f;
            Need(demo.Floor==1,"upper");
            foreach(var f in Tap(Key.E))yield return f;
            foreach(var f in Await(Phase.Stairs))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            Need(demo.Floor==0,"return via E");
            foreach(var f in Click(new V(1160,661)))yield return f;
            foreach(var f in Await(Phase.Stairs))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            foreach(var f in Click(new V(704,531)))yield return f;
            foreach(var f in Wait(()=>V.Distance(demo.Position,new V(352,192))<1,"free floor by rail"))yield return f;
            Capture("06_Upper");
            At(V.zero,false,Key.W);
            foreach(var f in Wait(()=>demo.Position.y==156,"rail contact"))yield return f;
            At(V.zero);yield return null;
            Need(demo.State==Phase.Hall&&demo.Floor==1,"do not descend through rail");
            Capture("06_Rail");
            Verify(true,"upper floor click, W stops at stairwell");
            foreach(var f in Enter(446,84,"Bedroom"))yield return f;
            foreach(var f in Bedroom())yield return f;
            var bedroom=(WarmOakDemo)demo.Current.driver;
            foreach(var f in Leave(3))yield return f;
            foreach(var f in Enter(635,83,"Bath"))yield return f;
            Verify(demo.Completed==3 && demo.Stamps==3,"LN01 bathroom still required with three stamps");
            foreach(var f in Bath())yield return f;
            foreach(var f in Await(Phase.Review))yield return f;
            Verify(demo.Completed==4 && !demo.Current.LetterFound && demo.Stamps==3,"4/4 confirmation, no bath letter");
            foreach(var f in Click(new V(480,580)))yield return f;
            foreach(var f in Await(Phase.Clean))yield return f;
            yield return new WaitForSecondsRealtime(1);
            Need(demo.State==Phase.Clean,"one prompt per order");
            foreach(var f in Leave(4))yield return f;
            foreach(var f in ReturnToBedroom())yield return f;
            foreach(var f in Drag(bedroom.rack.Hook(0)+new P(0,20),bedroom.rack.Hook(7)+new P(0,20)))yield return f;
            yield return null;
            Need(demo.Stamps==2 && demo.Current.Done,"untidy colors in tidy room");
            foreach(var f in Leave(4))yield return f;
            // LN03/04. Vary only the committed records. Reuse the same four cleaned rooms.
            var layout=((LivingDemo)living.driver).Grid;
            var grid=((KitchenDemo)kitchen.driver).Grid;
            int bookId=layout.Index("BK_02");
            var book=layout.Items[bookId];
            var spoon=grid.current[41];
            void Stage(bool misplacedBook,bool missingSpoon)
            {
                layout.Items[bookId]=book;
                if(misplacedBook)layout.Items[bookId].surface=Surface.Table;
                grid.current[41]=missingSpoon?new KitchenV3.Spot(KitchenV3.Surface.Table,0,0,0):spoon;
                living.Scan();
                kitchen.Scan();
            }
            Stage(true,true);
            foreach(var f in Ending(0,0))yield return f;
            Stage(false,true);
            foreach(var f in Ending(2,1))yield return f;
            Stage(true,false);
            foreach(var f in Ending(0,1))yield return f;
            Stage(false,false);
            foreach(var f in Ending(2,2))yield return f;
            foreach(var f in Click(new V(1150,184)))yield return f;
            foreach(var f in Await(Phase.Review))yield return f;
            Capture("Review_2");
            foreach(var f in Click(new V(480,580)))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            foreach(var f in ReturnToBedroom())yield return f;
            foreach(var f in SortShirts(bedroom,true))yield return f;
            foreach(var f in Leave(4))yield return f;
            Verify(demo.Stamps==3,"LN05 repair after continuing");
            Stage(true,false);
            foreach(var f in Ending(0,2))yield return f;
            Stage(false,true);
            foreach(var f in Ending(1,2))yield return f;
            Stage(true,true);
            foreach(var f in Ending(0,1))yield return f;
            Stage(false,false);
            Capture("Hall_Delivery");
            foreach(var f in Ending(-1,3))yield return f;
            foreach(var f in Click(new V(510,638)))yield return f;
            foreach(var f in Click(new V(462,330)))yield return f;
            foreach(var f in Click(new V(781,552)))yield return f;
            Verify(demo.State==Phase.Intro && demo.Player=="An" && demo.Completed==0 && demo.Stamps==0,"fresh replay as An");
            for(int j=0;j<3;j++)foreach(var f in Tap(Key.Enter))yield return f;
            foreach(var f in Await(Phase.Hall))yield return f;
            // Walk to the wall on the far side of the stair, then along the back edge.
            At(V.zero,false,Key.W);
            foreach(var f in Wait(()=>demo.Position.y==30,"back wall"))yield return f;
            At(V.zero,false,Key.D);
            foreach(var f in Wait(()=>demo.Position.x==182,"stair side"))yield return f;
            At(V.zero);yield return null;
            Capture("09_StairOcclusion");
            Verify(demo.Position==new V(182,30) && demo.Floor==0,"An blocked by stairs and visible behind foreground");
            foreach(var f in Enter(608,74,"An_Kitchen"))yield return f;
            Verify(demo.Current.Remaining==21&&demo.Completed==0,"clean replay data, alternate first room");
        }
    }
}
