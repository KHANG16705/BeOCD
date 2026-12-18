using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using BeOCD.Carry;
using static BeOCD.LivingRoom.LivingLayout;
using System.Collections.Generic;
using P = UnityEngine.Vector2Int;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.LivingRoom
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class LivingCheck
    {
        const string KeyName = "BeOCD.LivingRoom.PlayCheck";
        const string Folder = "ArtPreviews/LivingRoom_DenimWalnut/06_Unity55/";
        static LivingDemo demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(LivingScene.PathToScene);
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
                demo = UnityEngine.Object.FindAnyObjectByType<LivingDemo>();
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
            Debug.Log("Living batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("Living FAIL " + name);
            Debug.Log("Living PASS " + name);
        }

        static void Pointer(Vector3 point, bool down, bool escape = false, Key key = Key.None, bool right = false)
        {
            Vector2 screen = demo.roomCamera.WorldToScreenPoint(point);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.Update();
            InputState.Change(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left, down).WithButton(MouseButton.Right,right), InputUpdateType.Manual);
            InputState.Change(keyboard, escape ? new KeyboardState(Key.Escape) :
                key!=Key.None ? new KeyboardState(key) : new KeyboardState(), InputUpdateType.Manual);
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


        static LivingLayout G=>demo.Grid;
        static void Need(bool ok,string reason)
        {
            if(!ok)throw new InvalidOperationException("Living FAIL "+reason);
        }
        static void At(P p,bool held=false,bool right=false,Key key=Key.None)=>
            Pointer(LivingDemo.World(p),held,key:key,right:right);
        static IEnumerable Click(P p)
        {
            At(p,true);yield return null;
            At(p);yield return null;
        }
        static P Grip(int i)
        {
            var b=demo.Bounds(i);
            var c=P.RoundToInt(b.center);
            for(int d=0;d<=Math.Max(b.height,b.width);d++)
            for(int x=-d;x<=d;x++)
            foreach(int y in new[]{d-Math.Abs(x),Math.Abs(x)-d})
            {
                P p=c+new P(x,y);
                if(b.Contains(p)&&demo.Pick(p)==i)return p;
            }
            throw new Exception("No visible pixels "+G.ids[i]);
        }
        static IEnumerable Move(string name,P dest,Surface s,bool rotate=false)
        {
            int i=G.Index(name);
            var from=G.Items[i].surface==Surface.Bag?P.RoundToInt(BasketUI.SlotRect(G.Bag.Find(name)).center):Grip(i);
            At(from,true);yield return null;
            Need(demo.Drag.Active && demo.Drag.Item==i,"grab "+name+" "+from);
            At(dest,true);yield return null;
            if(rotate){At(dest,true,true);yield return null;}
            Need(demo.Drag.Moving && demo.Drag.Preview.Accepted,"preview "+name+" "+dest);
            At(dest);yield return null;
            Need(G.Items[i].surface==s,name+" ended on "+G.Items[i].surface+" expected "+s);
        }
        static void Validate(LivingLayout g)
        {
            var errors=new List<string>();
            for(int i=0;i<55;i++)
            {
                Spot p=g.Items[i];
                var size=g.Size(i,p);
                if(!g.ClearOfFurniture(i,p))errors.Add(g.ids[i]+" intersects furniture");
                if(p.surface==Surface.Floor && (p.u<size.x+4 || p.v<size.y+4 || p.u+size.x>320 || p.v+size.y>448))
                    errors.Add(g.ids[i]+" off floor");
                if(Shelf(p.surface) && (p.u-size.x<9 || p.u+size.x>38 || p.v-size.y<17 ||
                    p.v+size.y>111 || p.z+size.h>Height(p.surface)+37))errors.Add(g.ids[i]+" off shelf");
                for(int j=0;j<i;j++)
                    if(g.Overlap(i,p,j,g.Items[j]))errors.Add(g.ids[i]+" overlaps "+g.ids[j]);
            }
            Need(errors.Count==0,string.Join(", ",errors));
        }
        static void Rules()
        {
            var g=new LivingLayout(demo.manifest.text);
            var books=Enumerable.Range(0,55).Where(g.Book).ToArray();
            Verify(books.Length==16 && g.ids.Distinct().Count()==55,"55 IDs and 16 books");
            foreach(int i in books)g.Items[i].surface=Surface.Bag;
            foreach(int i in books)
            {
                var s=Surface.Bottom+g.Season(i);
                bool flat=g.Season(i)==1;
                var p=g.OnShelf(i,s,75,flat);
                Need(p.Accepted,"group book "+g.ids[i]);
                g.Commit(i,p);
                Validate(g);
            }
            Verify(g.Seasons()==4,"4 seasons with standing rows and mixed shelf order");
            int lifted=g.Index("BK_06");
            Need(!g.OnShelf(books[0],Surface.Second,75,true).Accepted,"reject fifth book");
            g.Commit(lifted,g.Store(lifted));
            Verify(g.Items[g.Index("BK_08")].z==71,"remove middle book from stack");
            foreach(int i in books)g.Items[i].surface=Surface.Bag;
            for(int k=0;k<11;k++)
            {
                int i=books[k];
                var p=g.OnShelf(i,Surface.Top,68,false);
                Need(p.Accepted,"insert "+k);
                g.Commit(i,p);Validate(g);
            }
            Verify(!g.OnShelf(books[11],Surface.Top,68,false).Accepted,"full shelf blocks insertion");
            g=new LivingLayout(demo.manifest.text);
            foreach(int i in books)
            {
                Need(g.OnShelf(i,Surface.Bottom,58,true).Accepted && g.OnShelf(i,Surface.Bottom,58,false).Accepted,
                    "two orientations "+g.ids[i]);
            }
            int t=g.tray,c=g.Index("Cup0");
            var a=g.Items[t];
            g.Commit(c,g.Resolve(c,Project(a.u,a.v,a.z+3),P.zero,null));
            Need(g.Items[c].surface==Surface.Tray,"cup on tray");
            (int,int,int) Relative()=> (g.Items[c].u-g.Items[t].u,g.Items[c].v-g.Items[t].v,g.Items[c].z-g.Items[t].z);
            var relative=Relative();
            var move=g.Resolve(t,Project(72,96,0),P.zero,null);
            Need(move.Accepted,"move tray");
            g.Commit(t,move);
            Verify(Relative()==relative,"cup transported by tray");
        }
        static void Arrange()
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
            Validate(g);
            Verify(g.Seasons()==4,"55 approved destinations through Resolve, no collisions");
            Array.Copy(g.Items,G.Items,g.ids.Length);
        }
        static void CheckSides(int d)
        {
            var back=demo.sprites.Single(s=>s.name=="Drawer"+d).texture;
            var near=demo.sprites.Single(s=>s.name=="Lip"+d).texture;
            for(int u=50;u<85;u++)
                for(int h=1;h<=8;h++)
                {
                    P right=Project(u,DrawerV(d)+3,DrawerZ(d)+h);
                    P left=Project(u,DrawerV(d)+50,DrawerZ(d)+h);
                    Need(back.GetPixel(right.x,719-right.y).a>.9f,"gap on far rail "+d);
                    Need(near.GetPixel(left.x,719-left.y).a>.9f,"gap on near rail "+d);
                }
        }

        static void CheckVisible(string id,float fraction)
        {
            int i=G.Index(id);
            var r=demo.GetComponentsInChildren<SpriteRenderer>().Single(r=>r.name==id);
            RectInt b=demo.Bounds(i);
            int total=0,visible=0;
            foreach(P p in b.allPositionsWithin)
            {
                int x=r.flipX?b.xMax-p.x-1:p.x-b.x;
                if(r.sprite.texture.GetPixel(x,b.yMax-p.y-1).a<=.2f)continue;
                total++;
                if(demo.Pick(p)==i)visible++;
            }
            Need(visible>=fraction*total && total>0,id+" visible "+visible+"/"+total);
        }

        static void CheckSofaOrders()
        {
            var layout = new LivingLayout(demo.manifest.text);
            int[] items = { layout.Index("Pillow0"), layout.Index("Pillow1"), layout.Index("Pillow2"), layout.Index("Throw") };
            int[] positions = { 292, 224, 158, 224 };
            for (int i = 0; i < layout.Items.Length; i++)
                if (layout.Items[i].surface == Surface.Seat || items.Contains(i))
                    layout.Items[i].surface = Surface.Bag;
            int count = 0;
            void PlaceNext(int placed)
            {
                if (placed == items.Length)
                {
                    Validate(layout);
                    count++;
                    return;
                }
                var before = (Spot[])layout.Items.Clone();
                for (int k = 0; k < items.Length; k++)
                {
                    int i = items[k];
                    if (layout.Items[i].surface != Surface.Bag) continue;
                    var plan = layout.Resolve(i, Project(224, positions[k], 46), P.zero, null);
                    Need(plan.Accepted && plan.next[i].surface == Surface.Seat, "sofa insertion " + layout.ids[i]);
                    layout.Commit(i, plan);
                    PlaceNext(placed + 1);
                    Array.Copy(before, layout.Items, before.Length);
                }
            }
            PlaceNext(0);
            Verify(count == 24, "all 24 sofa placement orders");
        }

        static IEnumerable CheckSofa()
        {
            CheckSofaOrders();
            // Start with the red cushion on the right. Clear the book and remote like a player.
            var before = G.Items;
            int blanket = G.Index("Throw");
            var middle = Project(224, 224, 46);
            Need(!G.Resolve(blanket, middle, P.zero, null).Accepted && G.Items == before, "book and remote block the blanket");
            G.Bag.SetVisible(true);
            yield return null;
            foreach (var f in Move("BK_15", P.RoundToInt(BasketUI.SlotRect(0).center), Surface.Bag)) yield return f;
            foreach (var f in Move("Remote", P.RoundToInt(BasketUI.SlotRect(1).center), Surface.Bag)) yield return f;
            G.Bag.SetVisible(false);
            yield return null;

            foreach (var f in Move("Pillow1", Project(220, 224, 46), Surface.Seat)) yield return f;
            foreach (var f in Move("Pillow0", Project(226, 292, 46), Surface.Seat)) yield return f;
            foreach (var f in Move("Throw", middle, Surface.Seat)) yield return f;
            var folded = G.Items[blanket];
            Need(folded.pose == "fold" && folded.z == 46, "blanket folded on seat");
            Need(demo.GetComponentsInChildren<SpriteRenderer>().Single(r => r.name == "Throw").sprite.name == "Throw_fold",
                "same folded sprite as on floor");
            Validate(G);
            foreach (var id in new[] { "Pillow0", "Pillow1", "Pillow2", "Throw" })
            {
                int i = G.Index(id);
                var p = G.Items[i];
                var d = G.Size(i, p);
                Need(p.surface == Surface.Seat && p.z == 46 && p.u - d.x >= 201 && p.u + d.x <= 257 &&
                    p.v - d.y >= 131 && p.v + d.y <= 319, "fully supported " + id);
                CheckVisible(id, .60f);
            }
            Capture("Sofa");

            // Leave the blanket in place, then bring the middle cushion back from the bag.
            G.Bag.SetVisible(true);
            yield return null;
            foreach (var f in Move("Pillow1", P.RoundToInt(BasketUI.SlotRect(2).center), Surface.Bag)) yield return f;
            foreach (var f in Move("Pillow1", Project(234, 224, 46), Surface.Seat)) yield return f;
            G.Bag.SetVisible(false);
            yield return null;
            Need(G.Items[blanket].Equals(folded), "cushion fits beside folded blanket");
            Validate(G);
            var placed = G.Items;
            At(Grip(blanket), true); yield return null;
            var end = Project(220, 298, 46);
            At(end, true); yield return null;
            Need(demo.Drag.Preview.Accepted && demo.Drag.Preview.next[blanket].pose == "fold" &&
                demo.Drag.Preview.next[G.Index("Pillow0")].v != placed[G.Index("Pillow0")].v, "preview makes room for blanket");
            At(end, true, key: Key.Escape); yield return null;
            At(P.zero); yield return null;
            Need(G.Items == placed && !demo.Drag.Active, "Esc restores all four items");
            At(Grip(blanket), true); yield return null;
            At(Project(292, 268, 46), true); yield return null;
            At(Project(292, 268, 46)); yield return null;
            Verify(G.Items == placed && !demo.Drag.Active, "three cushions and folded blanket, reject backrest");

            G.Bag.Clear();
            Array.Copy(before, G.Items, before.Length);
            yield return null;
        }

        static IEnumerator Check()
        {
            yield return null;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            mouse=InputSystem.AddDevice<Mouse>();keyboard=InputSystem.AddDevice<Keyboard>();
            At(new P(110,70));yield return null;
            Verify(demo.sprites.Length==93 && demo.sprites.All(s=>s && s.pixelsPerUnit==128 &&
                s.texture.filterMode==FilterMode.Point && s.texture.mipmapCount==1),"93 imported sprites incl. trim and drawer layers");
            Capture("01_Start");
            Validate(G);Rules();
            var state=G.Items;
            for(int i=0;i<55;i++)
            {
                P p=Grip(i);
                foreach(var f in Click(p))yield return f;
                Need(!string.IsNullOrWhiteSpace(G.labels[i]) && demo.Drag.Caption()==G.labels[i],"tap caption "+G.ids[i]);
                At(p,true);yield return null;
                Need(demo.Drag.Active && demo.Drag.Item==i,"button down "+G.ids[i]);
                At(new P(1060,460),true);yield return null;
                Need(demo.Drag.Moving,"threshold "+G.ids[i]);
                At(new P(1060,460),true,key:Key.Escape);yield return null;
                Need(!demo.Drag.Active && G.Items==state,"cancel "+G.ids[i]);
                At(p);yield return null;
            }
            Verify(true,"55 named taps, pixel picks, drags and Esc rollbacks");
            foreach (var f in CheckSofa()) yield return f;
            P shelf=Project(28,91,14)-new P(0,14);
            foreach(var f in Move("BK_02",shelf,Surface.Bottom))yield return f;
            Need(G.Items[G.Index("BK_02")].pose=="upright","automatic upright");
            Need(Math.Abs(G.Items[G.Index("BK_02")].v-G.Items[G.Index("BK_01")].v)==8,"tight insertion");
            P pile=Project(28,85,55)-new P(0,5);
            foreach(var f in Move("BK_10",pile,Surface.Second))yield return f;
            Need(G.Items[G.Index("BK_10")].z==63,"auto stack");
            foreach(var f in Move("BK_16",Project(28,62,96)-new P(0,10),Surface.Third,true))yield return f;
            Verify(G.Items[G.Index("BK_16")].pose=="flat","RMB override, auto row insertion and stacking");
            yield return new WaitForSecondsRealtime(.25f);Capture("02_Shelf");
            state=G.Items;
            At(Grip(G.Index("BK_01")),true);yield return null;
            At(shelf,true);yield return null;
            At(new P(1210,600));yield return null;
            Verify(G.Items==state,"invalid release rolls back entire preview");
            int flowers=G.Index("Flowers");
            At(Grip(flowers));yield return null;
            Need(demo.Hovered==flowers && G.suggestions[flowers]=="Bàn trà","hover flowers");
            Capture("06_HoverGuide");
            At(new P(110,70));yield return null;
            Need(demo.Hovered==-1,"unhover living");
            At(new P(1020,100),key:Key.G);yield return null;
            At(new P(1020,100));yield return null;
            foreach(var f in Click(Grip(G.Index("BK_05"))))yield return f;
            Need(G.Bag.Count==1,"G collect");
            At(new P(1020,100),key:Key.B);yield return null;
            Need(G.Bag.Visible,"B hotkey disabled");
            At(new P(1020,100));yield return null;
            At(new P(1020,100),key:Key.G);yield return null;
            Need(!G.Bag.Visible&&!G.Bag.Collecting,"G hides basket");
            At(new P(1020,100));yield return null;
            foreach(var f in Click(P.RoundToInt(BasketUI.GatherButton.center)))yield return f;
            Need(G.Bag.Visible&&G.Bag.Collecting,"Gather button reopens basket");
            foreach(var f in Move("BK_05",Project(28,85,55)-new P(0,12),Surface.Second))yield return f;
            At(new P(1020,100),key:Key.G);yield return null;
            At(new P(1020,100));yield return null;
            Verify(G.Bag.Count==0&&!G.Bag.Visible&&!G.Bag.Collecting,"Single G collect, reopen and drag to stack");
            var layout=JObject.Parse(demo.manifest.text)["states"]["02_Arranged"];
            for(int d=0;d<4;d++)
            {
                foreach(var f in Click(Handle(d,false)))yield return f;
                Need(G.Open==d,"open "+d);
                var names=G.ids.Where(k=>(int?)layout[k]["drawer"]==d+1).ToArray();
                Need(names.Length==3,"drawer inventory");
                foreach(var name in names)
                {
                    var q=layout[name]["base"];
                    var p=Project((int)q[0]+38,(int)q[1],(int)q[2]);
                    foreach(var f in Move(name,p,DrawerAt(d)))yield return f;
                    Validate(G);
                }
                CheckSides(d);
                Capture("03_Drawer"+d);
                foreach(var f in Click(Handle(d,true)))yield return f;
                Need(G.Open==-1,"close "+d);
                foreach(var f in Click(Handle(d,false)))yield return f;
                Need(G.Open==d,"reopen "+d);
                foreach(var name in names)Grip(G.Index(name));
                foreach(var f in Click(Handle(d,true)))yield return f;
                Verify(G.Open==-1,"drawer "+(d+1)+" with 3 persistent items");
            }
            Validate(G);
            // Re-open a loaded drawer and remove an item via the normal input path.
            foreach(var f in Click(Handle(3,false)))yield return f;
            foreach(var f in Move("Die",Project(238,424,57),Surface.End))yield return f;
            Verify(G.Items[G.Index("Die")].surface==Surface.End,"retrieve item from closed and reopened drawer");
            foreach(var f in Click(Handle(3,true)))yield return f;
            Arrange();
            yield return new WaitForSecondsRealtime(.55f);
            Capture("04_Arranged");
            int book=G.Index("BK_02");
            var target=G.Items[book];
            var original=G.Items;
            foreach(int side in new[]{-1,1})
            {
                var plan=G.Resolve(G.Index("BK_05"),Project(target.u+9,target.v,target.z+14)+new P(side*2,0),P.zero,null);
                Need(plan.Accepted && plan.next[book].v-plan.next[G.Index("BK_05")].v==side*8,"left and right of spine");
            }
            Verify(G.Items==original,"insert either side without committing preview");
            // Reproduce the foreground overlaps from the in-game screenshot.
            foreach(var name in new[]{"Pillow0","Pillow1","Pillow2"})CheckVisible(name,.70f);
            int green=G.Index("DinoGreen");
            var crown=G.Items[green].Pixel;
            int orange=G.Index("DinoOrange");
            G.Bag.SetVisible(true);
            yield return null;
            foreach(var f in Move("DinoOrange",P.RoundToInt(BasketUI.SlotRect(0).center),Surface.Bag))yield return f;
            foreach(var f in Move("DinoGreen",Project(28,82,55)-new P(0,10),Surface.Second))yield return f;
            foreach(var f in Move("DinoOrange",crown,Surface.Crown))yield return f;
            G.Bag.SetVisible(false);
            yield return null;
            Validate(G);
            CheckVisible("DinoGreen",.99f);
            foreach(var id in new[]{"Art0","Art1"})
            {
                int j=G.Index(id);
                var p=G.Items[j];
                var move=G.Resolve(j,Project(45,0,p.z),P.zero,null);
                Need(move.Accepted,"left wall limit");
                G.Commit(j,move);
            }
            yield return null;
            Validate(G);
            Capture("05_Visibility");
            CheckVisible("Art0",1f);CheckVisible("Art1",1f);
            Verify(true,"wall frames, dinosaur head, sofa cushions, solid drawer rails");
            Verify(true,"Living room play mode complete");
        }
    }
}
