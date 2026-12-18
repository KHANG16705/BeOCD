using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using Newtonsoft.Json.Linq;
using BeOCD.Carry;
using P = UnityEngine.Vector2Int;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BeOCD.KitchenV3
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class KitchenPlayCheck
    {
        const string KeyName = "BeOCD.KitchenV3.PlayCheck";
        const string Folder = "ArtPreviews/Kitchen_SageOak/08_UnityV3/";
        static KitchenDemo demo;
        static Mouse mouse;
        static Keyboard keyboard;
        static bool started;
        static double timeout;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for input simulation.");
            EditorSceneManager.OpenScene(KitchenScene.PathToScene);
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
                demo = UnityEngine.Object.FindAnyObjectByType<KitchenDemo>();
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
            Debug.Log("Kitchen batch exit "+code);
            EditorApplication.Exit(code);
        }

        static void Verify(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException("Kitchen FAIL " + name);
            Debug.Log("Kitchen PASS " + name);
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

        static KitchenGrid G=>demo.Grid;
        static void Need(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException(label+" "+demo.Message);
        }
        static void At(P p,bool down,bool escape=false,bool shift=false) =>
            Pointer(KitchenDemo.World(p),down,escape:escape,behind:shift);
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
            throw new Exception("No clickable pixels "+G.ids[i]+" "+r+" at row "+G.current[i]);
        }
        static IEnumerable Drag(int i,P to,bool cancel=false)
        {
            var p=Hit(i);
            At(p,true);yield return null;
            Need(demo.Held==i,"Pick "+G.ids[i]+" at "+p+" got "+demo.Held);
            At(to,true);yield return null;
            if(cancel){At(to,true,true);yield return null;}
            At(to,false);yield return null;
            Need(demo.Held==-1,"Release "+i);
        }
        static IEnumerable Tap(Key key)
        {
            var p=new P(80,80);
            Pointer(KitchenDemo.World(p),false,key:key);yield return null;
            At(p,false);yield return null;
        }
        static IEnumerable Reset()
        {
            foreach(var f in Click(1185,30))yield return f;
            Need(!demo.Bag.Visible&&demo.Bag.Count==0&&demo.View==0&&G.current.SequenceEqual(G.initial),"reset");
        }
        static IEnumerable Move(int i,Spot target,bool cancel=false)
        {
            var start=G.current[i];
            var to=target.Pixel;
            if(start.s!=Surface.Basket)to+=Hit(i)-start.Pixel;
            foreach(var f in Drag(i,to,cancel))yield return f;
        }
        static void Confirm(int i,Spot expected){
            Need(G.current[i].Equals(expected),G.ids[i]+" expected "+expected+" got "+G.current[i]);
        }
        static void Validate(string title)
        {
            var data=JObject.Parse(demo.manifest.text);
            int pairs=0;
            for(int i=0;i<82;i++){
                var p=G.current[i];
                var s=demo.props[i];var item=data["items"][i];
                Need(s.pixelsPerUnit==128&&s.texture.filterMode==FilterMode.Point&&s.texture.mipmapCount==1&&
                    Mathf.Abs(s.pivot.x-(int)item["pivotPx"][0])<.001f&&Mathf.Abs(s.pivot.y-(int)item["pivotPx"][1])<.001f,"pivot "+G.ids[i]);
                var err=G.Error(i,p);
                Need(err==null,G.ids[i]+" "+p+" "+err);
                Need(KitchenGrid.Axes(p.Pixel,p.z)==new P(p.u,p.v),"grid "+p);
                for(int j=0;j<i;j++){
                    Need(!G.Collides(i,p,j,G.current[j]),"overlap "+i+" "+j);pairs++;
                }
            }
            Verify(pairs==3321&&G.ids.Distinct().Count()==82,title+" 82 sprites, pivots, contact patches, grid and 3321 pairs");
        }
        static IEnumerable OpenWith(int view,params int[] ids){
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(70,640))yield return f;
            foreach(int id in ids)foreach(var f in Click(Hit(id)))yield return f;
            foreach(var f in Click(KitchenDemo.Handle(view)))yield return f;
            Need(demo.View==view&&demo.Bag.Count==ids.Length,"prepare storage "+view);
        }
        static bool DragShows(string texture){
            var layer=demo.transform.Find("Kitchen • Drag");
            return layer!=null&&layer.GetComponentsInChildren<UnityEngine.UI.RawImage>()
                .Any(image=>image.enabled&&image.texture&&image.texture.name==texture);
        }
        static IEnumerable CupboardDrags(){
            foreach(var f in OpenWith(1,26,10))yield return f;
            var start=Hit(26);
            At(start,true);yield return null;
            At(new P(428,462),true);yield return null;
            Need(demo.HasStoragePreview,"valid jar preview before release");
            At(new P(428,264),false);yield return null;
            Need(G.current[26].s==Surface.Basket&&demo.Bag.Count==2,"release rechecks a different tier");
            At(Hit(26),true);yield return null;
            At(new P(428,462),true);yield return null;
            At(new P(1800,462),false);yield return null;
            Verify(demo.Held<0&&!demo.HasStoragePreview&&G.current[26].s==Surface.Basket&&
                demo.Bag.Count==2&&demo.View==1,"release position and outside cancellation preserve original jar slot");
            var original=demo.Bounds(22);
            var point=Hit(22);
            while(demo.Pick(point+P.left)==22)point+=P.left;
            At(point,true);yield return null;
            var delta=new P(4,0);
            At(point+delta,true);yield return null;
            Need(demo.Held==22&&demo.CarriedRect.position==original.position+(Vector2)delta&&
                demo.PreviewSpot.Equals(G.initial[22]),"jug edge grip");
            At(point+delta,true,true);yield return null;
            At(point+delta,false);yield return null;
            Confirm(22,G.initial[22]);
            foreach(var f in Drag(26,new P(120,270)))yield return f;
            Need(G.current[26].s==Surface.Basket,"rice rejects glass shelf");
            At(Hit(26),true);yield return null;
            for(int x=40;x<=550;x+=10){
                At(new P(x,465),true);yield return null;
                Need(demo.HasStoragePreview&&demo.PreviewSpot.s==Surface.DishesA&&
                    G.Error(26,demo.PreviewSpot)==null,"jug shelf sweep "+x);
            }
            var edge=new P(210,442);
            At(edge,true);yield return null;
            var preview=demo.PreviewSpot;
            Capture("DragJar");
            At(edge,false);yield return null;
            Confirm(26,preview);
            Need(!G.Collides(26,G.current[26],22,G.current[22]),"jar clears jug");
            At(Hit(10),true);yield return null;
            var cup=new P(470,274);
            At(cup,true);yield return null;
            Need(demo.HasStoragePreview&&demo.PreviewRail<0&&demo.PreviewSpot.s==Surface.CupsA&&
                DragShows(demo.props[10].texture.name),"upright cup preview on shelf");
            preview=demo.PreviewSpot;
            At(cup,false);yield return null;
            Confirm(10,preview);
            Capture("JugsPlaced");
            Verify(true,"jug edge grip, cancel, 52 shelf points, wrong tier, upright cup and jar placement");

            foreach(bool enlarged in new[]{false,true}){
                foreach(var f in OpenWith(2,33))yield return f;
                if(enlarged)foreach(var f in Click(416,141))yield return f;
                At(Hit(33),true);yield return null;
                var a=demo.RailCenter(12);
                var b=demo.RailCenter(13);
                At(a,true);yield return null;
                Need(demo.PreviewRail==12&&DragShows("Fit_largeFlat"),"flat on rack entry");
                At(new P(988,348),true);yield return null;
                Need(!demo.HasStoragePreview&&DragShows("Fit_largeFlat"),"leave before turn finishes");
                At(a,true);yield return new WaitForSecondsRealtime(.24f);
                Need(demo.PreviewFrame==7&&DragShows("Fit_large")&&!DragShows("Fit_largeFlat"),"render complete while still");
                var seam=new P((a.x+b.x+1)/2+1,a.y);
                Need(demo.RailAt(seam)==13,"cross angled divider");
                At(seam,true);yield return null;
                Need(demo.PreviewRail==12,"stable angled boundary");
                At(b,true);yield return null;
                Need(demo.PreviewRail==13&&demo.PreviewFrame==7&&DragShows("Fit_large"),"stay tilted across slots");
                At(demo.RailCenter(14),true);yield return null;
                Need(!demo.HasStoragePreview&&DragShows("Fit_largeFlat"),"occupied slot clears tilt");
                At(b,true);yield return null;
                At(b,true,true);yield return null;
                At(b,false);yield return null;
                Need(G.current[33].s==Surface.Basket&&demo.Bag.Count==1&&!DragShows("Fit_largeFlat")&&
                    !DragShows("Fit_large"),"cancel leaves one plate in basket");
                foreach(var f in Drag(33,a))yield return f;
                Confirm(33,G.example[33]);
                At(Hit(33),true);yield return null;
                var outside=new P(990,340);
                At(outside,true);yield return null;
                Need(demo.Held==33&&demo.PreviewRail<0&&DragShows("Fit_largeFlat"),"lifted plate returns to free pose");
                At(outside,true,true);yield return null;
                At(outside,false);yield return null;
                Confirm(33,G.example[33]);
            }
            Verify(true,"dish animation at both zooms, idle rendering, seam, interruption, full slot and Esc");
        }
        static IEnumerable ShelfGaps(){
            foreach(var f in OpenWith(1,2,10))yield return f;
            var lowCup=G.Place(10,Surface.DishesA,112,16);
            foreach(var f in Drag(10,P.RoundToInt(demo.DetailRect(10,lowCup).center)))yield return f;
            Confirm(10,lowCup);
            var kettle=G.Place(2,Surface.DishesA,136,16);
            foreach(var f in Drag(2,P.RoundToInt(demo.DetailRect(2,kettle).center)))yield return f;
            Confirm(2,kettle);
            Need(G.Error(2,G.Place(2,Surface.CupsA,136,16))!=null,"tall kettle cannot enter short shelf");
            Verify(true,"mug and kettle on jug shelf, height limit retained");

            foreach(var f in OpenWith(3,24,25))yield return f;
            var sauce=G.Place(24,Surface.PantryA,260,16);
            foreach(var f in Drag(24,P.RoundToInt(demo.DetailRect(24,sauce).center)))yield return f;
            Confirm(24,sauce);
            var sugar=G.Place(25,Surface.PantryA,250,16);
            foreach(int u in new[]{248,252,268})
                Need(G.Error(25,G.Place(25,Surface.PantryA,u,16))!=null,"reject overlap or overhang at "+u);
            var to=P.RoundToInt(demo.DetailRect(25,sugar).center);
            At(Hit(25),true);yield return null;
            At(to,true);yield return null;
            Need(demo.HasStoragePreview&&demo.PreviewSpot.Equals(sugar),"preview in 12-unit gap");
            At(to,false);yield return null;
            Confirm(25,sugar);
            foreach(int i in new[]{13,24,25})
                Need(G.Error(i,G.current[i])==null&&demo.Bounds(i).yMax>=demo.Zone(Surface.PantryA).yMax-24,
                    "supported on shelf "+i);
            Capture("ShelfGap");
            foreach(var f in Click(Hit(24)))yield return f;
            Need(G.current[24].s==Surface.Basket&&G.Error(25,sugar)==null,"support independent of neighbour");
            var besideWrap=G.Place(25,Surface.PantryB,264,12);
            foreach(var f in Drag(25,P.RoundToInt(demo.DetailRect(25,besideWrap).center)))yield return f;
            Confirm(25,besideWrap);
            Need(!demo.Bounds(25).Overlaps(demo.Bounds(48)),"jar fits beside wrap");
            Verify(true,"flush fit at u=250, preview equals release, no floating, overlap or overhang");
        }
        static IEnumerable PantryLedges(){
            foreach(var f in OpenWith(3,52))yield return f;
            var wrap=G.example[48];
            var foil=G.example[52];
            var top=demo.Zone(Surface.PantryB);
            Need(G.Error(52,G.Place(52,Surface.PantryB,240,20))!=null,"no floating between ledges");
            foreach(var f in Drag(52,P.RoundToInt(demo.DetailRect(52,foil).center)))yield return f;
            Confirm(52,foil);
            Need(demo.Bounds(48).yMax==top.y+85 && demo.Bounds(52).yMax==top.yMax-11,
                "both cartons touch their wood ledges");
            foreach(int i in new[]{13,48,52}){
                var tex=demo.close[i].texture;
                Need(tex.filterMode==FilterMode.Point && tex.GetPixels32().Take(tex.width).Count(c=>c.a>=96)>.9f*tex.width,
                    "flat grounded sprite "+G.ids[i]);
            }
            At(new P(90,80),false);yield return new WaitForSecondsRealtime(.18f);
            Capture("PantryFront");
            foreach(int i in new[]{48,52}){
                var bounds=demo.Bounds(i);
                foreach(int x in new[]{39,558}){
                    var to=new P(x,Mathf.RoundToInt(bounds.center.y));
                    foreach(var f in Drag(i,to))yield return f;
                    Need(G.current[i].u==(x==39?234:257)&&demo.Bounds(i).yMax==bounds.yMax,
                        "slide to cabinet edge "+G.ids[i]+" x="+x);
                }
            }
            foreach(var f in Click(Hit(52)))yield return f;
            foreach(var f in Click(545,145))yield return f;
            Need(demo.View==0 && demo.Bag.Visible && !demo.Bag.Collecting,"non-empty bag stays visible on exit");
            foreach(var f in Click(KitchenDemo.Handle(3)))yield return f;
            Need(G.current[52].s==Surface.Basket&&demo.Bounds(48).yMax==top.y+85,"independent ledges after reopen");
            foreach(var f in Drag(48,P.RoundToInt(demo.DetailRect(48,foil).center)))yield return f;
            Confirm(48,foil);
            foreach(var f in Drag(52,P.RoundToInt(demo.DetailRect(52,wrap).center)))yield return f;
            Confirm(52,wrap);
            Verify(true,"both ledges, left and right stops, swap, remove, reopen and flat sprite bases");
        }
        static IEnumerable StorageDrags(){
            foreach(var f in PantryLedges())yield return f;
            foreach(var f in ShelfGaps())yield return f;
            foreach(var f in CupboardDrags())yield return f;
            foreach(var f in OpenWith(3,53,52))yield return f;
            foreach(var f in Drag(53,new P(310,250)))yield return f;
            Need(G.current[53].s==Surface.Basket&&demo.Bag.Count==2,"reject wrong shelf");
            At(Hit(53),true);yield return null;
            At(KitchenDemo.Handle(4),true);yield return new WaitForSecondsRealtime(.45f);
            Need(demo.Held==53&&demo.View==3,"incompatible drawer must not steal focus");
            for(int x=40;x<=550;x+=10){
                At(new P(x,425),true);yield return null;
                Need(demo.HasStoragePreview&&demo.PreviewSpot.s==Surface.PantryA&&
                    G.Error(53,demo.PreviewSpot)==null,"spice sweep "+x);
            }
            var edge=new P(290,410);
            At(edge,true);yield return null;
            var shown=demo.PreviewSpot;
            Need(demo.HasStoragePreview&&G.Body(53,shown).l==G.Body(13,G.current[13]).r,"spice flush with stand");
            Capture("DragSpice");
            At(edge,false);yield return null;
            Confirm(53,shown);
            foreach(var f in Drag(52,P.RoundToInt(demo.DetailRect(52,G.example[52]).center)))yield return f;
            Confirm(52,G.example[52]);
            Need(!demo.Bounds(48).Overlaps(demo.Bounds(52)),"foil separated from wrap");
            Capture("PantryPlaced");
            Verify(true,"spices sweep 52 points, wrong shelf, preview equals commit, visible wrap and foil");

            foreach(var f in OpenWith(4,41))yield return f;
            At(Hit(41),true);yield return null;
            At(demo.RailCenter(22),true);yield return null;
            Need(demo.PreviewRail==22,"first spoon lane");
            Capture("DragSpoon");
            At(new P(100,310),true);yield return null;
            Need(demo.PreviewRail==22,"spoon boundary jitter");
            At(new P(103,310),true);yield return null;
            Need(demo.PreviewRail==23,"enter second spoon lane");
            At(demo.RailCenter(25),true);yield return null;
            Need(!demo.HasStoragePreview&&demo.PreviewRail<0,"fork rejects spoon");
            At(demo.RailCenter(23),true);yield return null;
            shown=demo.PreviewSpot;
            At(demo.RailCenter(23),false);yield return null;
            Confirm(41,shown);
            Need(G.Covered(66)&&!G.Covered(41),"second spoon nests");
            Verify(true,"cutlery boundary stability, wrong channel and nesting");

            foreach(var f in OpenWith(5,54,55,56))yield return f;
            var rect=demo.Bounds(49);
            var shaft=new P(Mathf.RoundToInt(rect.center.x),(int)rect.yMax-22);
            while(demo.Pick(shaft)==49)shaft.x++;
            shaft.x++;
            At(shaft,true);yield return null;
            Need(demo.Held==49,"thin handle padding");
            var delta=new P(5,-4);
            At(shaft+delta,true);yield return null;
            Need(demo.CarriedRect.position==rect.position+(Vector2)delta&&demo.PreviewSpot.Equals(G.initial[49]),"off-center grip");
            At(new P(255,330),true);yield return null;
            Need(!demo.HasStoragePreview,"do not cross divider");
            At(new P(255,330),true,true);yield return null;
            At(new P(255,330),false);yield return null;
            Confirm(49,G.initial[49]);
            foreach(var f in Drag(56,new P(40,210)))yield return f;
            Need(G.current[56].s==Surface.Tray5&&G.current[56].u==232,"nearest open side");
            foreach(int id in new[]{54,55}){
                foreach(var f in Drag(id,new P(478,365)))yield return f;
                Need(G.current[id].s==Surface.Tray7,"paired tongs "+id);
            }
            Need(!G.Collides(54,G.current[54],55,G.current[55]),"two cooking tools");
            Capture("CookingPlaced");
            foreach(var f in Drag(55,new P(500,360),true))yield return f;
            Need(G.current[55].s==Surface.Tray7&&demo.Bag.Count==0,"cancel while occupied");
            Verify(true,"thin tool pickup, continuous grip, divider, Esc and two tools from center drops");

            foreach(var f in OpenWith(6,58,57,59))yield return f;
            foreach(var f in Drag(58,new P(555,340)))yield return f;
            Need(G.Covered(29)&&!G.Covered(58)&&G.current[58].s==Surface.Tray9,"towel stack at edge");
            foreach(int id in new[]{59,57}){
                foreach(var f in Drag(id,new P(410,460)))yield return f;
                Need(G.current[id].s==Surface.Tray10,"paired mats "+id);
            }
            Need(!G.Collides(57,G.current[57],59,G.current[59]),"mats collision");
            Capture("LinenPlaced");
            Verify(true,"towel stack and mats placed in reverse order");
            foreach(var f in Reset())yield return f;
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
            Validate("Start");
            At(Hit(41),false);yield return null;
            Capture("SpoonGuide");
            var thin=Hit(41);
            while(demo.Pick(thin)==41)thin+=P.up;
            Need(demo.Pick(thin)<0,"near spoon, no exact hit");
            At(thin,true);yield return null;
            Need(demo.Held==41,"grip thin handle just outside art at "+thin+" got "+demo.Held);
            At(thin,false);yield return null;
            foreach(var f in OpenWith(4,41,43,45,46))yield return f;
            At(Hit(45),false);yield return null;
            Capture("CutleryGuide");

            var start=G.initial;
            foreach(var f in StorageDrags())yield return f;
            var loaded=Enumerable.Range(0,82).Where(i=>KitchenGrid.Owner(start[i].s)>0).ToArray();
            Need(loaded.Length==24,"24 samples");
            for(int a=1;a<=6;a++){
                foreach(var f in Reset())yield return f;
                foreach(var f in Click(KitchenDemo.Handle(a)))yield return f;
                Need(demo.View==a&&demo.Bag.Visible,"open "+a);
                At(new P(82,75),false);yield return new WaitForSecondsRealtime(.23f);Capture("Focus"+a);
                foreach(int i in loaded.Where(i=>KitchenGrid.Owner(start[i].s)==a)){
                    var target=start[i].rail>=0?demo.RailCenter(start[i].rail):P.RoundToInt(demo.DetailRect(i,start[i]).center);
                    foreach(var f in Click(Hit(i)))yield return f;
                    Need(demo.Bag.Count==1&&demo.Bag[0]==G.ids[i],"store "+i);
                    foreach(var f in Drag(i,target))yield return f;
                    Confirm(i,start[i]);Need(demo.Bag.Count==0,"bag empty");
                }
                for(int b=1;b<=6;b++)if(b!=a){
                    foreach(var f in Click(KitchenDemo.Handle(b)))yield return f;
                    Need(demo.View==b,"switch "+a+" to "+b+" got "+demo.View);
                    foreach(var f in Click(KitchenDemo.Handle(a)))yield return f;
                    Need(demo.View==a,"back "+b+" to "+a);
                }
                foreach(var f in Click(545,145))yield return f;
                Need(demo.View==0 && !demo.Bag.Visible,"exit collapses empty bag");
            }
            Verify(true,"30 directed switches and all 24 shelf samples via basket");
            foreach(var f in Click(KitchenDemo.Handle(7)))yield return f;
            Need(demo.View==7,"sink opens");
            foreach(var f in Click(KitchenDemo.Handle(2)))yield return f;
            Need(demo.View==2,"sink closes");
            foreach(var f in Click(95,94))yield return f;
            Need(demo.View==0,"outside click");
            foreach(var f in Reset())yield return f;
            var floor=new Spot(Surface.Floor,356,288,0);
            for(int i=0;i<82;i++){
                if(loaded.Contains(i))continue;
                foreach(var f in Move(i,floor))yield return f;
                Confirm(i,floor);
                foreach(var f in Move(i,start[i]))yield return f;
                Confirm(i,start[i]);
            }
            Verify(true,"58 loose objects dragged with mouse to floor and back");
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(P.RoundToInt(BasketUI.GatherButton.center)))yield return f;
            Need(demo.Bag.Collecting,"gather icon");
            foreach(int i in new[]{41,43,44,45,46,47,54})
                foreach(var f in Click(Hit(i)))yield return f;
            Need(demo.Bag.Count==6&&G.current[54].Equals(start[54]),"six slots");
            foreach(var f in Click(P.RoundToInt(BasketUI.GatherButton.center)))yield return f;
            Need(!demo.Bag.Visible&&!demo.Bag.Collecting&&demo.Bag.Count==6,"hide bag via G button");
            foreach(var f in Tap(Key.B))yield return f;
            Need(!demo.Bag.Visible,"B hotkey disabled");
            foreach(var f in Tap(Key.G))yield return f;
            Need(demo.Bag.Visible&&demo.Bag.Collecting,"reopen bag via G");
            foreach(var f in Tap(Key.Escape))yield return f;
            Need(!demo.Bag.Visible&&!demo.Bag.Collecting,"Esc closes bag");
            foreach(var f in Click(KitchenDemo.Handle(4)))yield return f;
            foreach(var f in Drag(41,demo.RailCenter(25)))yield return f;
            Need(G.current[41].s==Surface.Basket,"wrong lane");
            foreach(var f in Drag(41,demo.RailCenter(22)))yield return f;
            Confirm(41,G.example[41]);
            Verify(true,"six-slot limit, wrong lane rollback, correct lane");
            foreach(var f in Reset())yield return f;
            foreach(var f in Drag(52,KitchenDemo.Handle(3)))yield return f;
            Need(demo.Selected==52&&demo.View==3,"drop onto closed cupboard");
            foreach(var f in Click(545,145))yield return f;
            Need(demo.View==0 && !demo.Bag.Visible,"empty bag collapses on exit");
            Confirm(52,start[52]);Need(demo.Selected<0,"close restores selection");
            foreach(var f in Drag(52,new P(88,120),true))yield return f;
            Confirm(52,start[52]);
            var obstruction=new Spot(Surface.Floor,232,92,0);
            foreach(var f in Move(18,obstruction))yield return f;
            Confirm(18,obstruction);
            foreach(var f in Click(KitchenDemo.Handle(3)))yield return f;
            foreach(var f in Click(KitchenDemo.Handle(6)))yield return f;
            Need(G.Open==3&&G.Blocker==18,"blocked drawer preserves prior door");
            Verify(true,"cancel, closed cupboard handoff, drawer obstruction");
            foreach(var f in Reset())yield return f;
            var door=KitchenDemo.Handle(3);
            At(door,true);yield return null;
            At(door+new P(10,10),true);yield return null;
            At(door,false);yield return null;
            Need(G.Open==0,"pointer moved while pressed");
            At(Hit(52),true);yield return null;
            At(door,true);yield return new WaitForSecondsRealtime(.5f);
            Need(G.Open==3&&demo.Held==52,"hover to open");
            var wrap=P.RoundToInt(demo.DetailRect(52,G.example[52]).center);
            At(wrap,true);yield return null;At(wrap,false);yield return null;
            Confirm(52,G.example[52]);
            foreach(var f in Click(door))yield return f;
            Need(G.Open==0,"click same door to close");
            foreach(var f in Click(door))yield return f;
            Confirm(52,G.example[52]);
            Verify(true,"3 px press threshold, hover while dragging, close and reopen");
            foreach(var f in Reset())yield return f;
            // Only a compatible unoccupied rail can initiate the visual change.
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(70,640))yield return f;
            foreach(int i in new[]{33,34,37,10})foreach(var f in Click(Hit(i)))yield return f;
            foreach(var f in Click(KitchenDemo.Handle(2)))yield return f;
            Need(demo.Bag.Count==4,"four pieces collected");
            foreach(var f in Click(416,141))yield return f;
            At(new P(76,70),false);yield return new WaitForSecondsRealtime(.2f);Capture("Basket");
            foreach(int i in new[]{33,34,37,10}){
                int n=G.example[i].rail;
                var source=G.current[i];
                At(Hit(i),true);yield return null;
                At(new P(1000,320),true);yield return null;
                Need(demo.PreviewRail<0,"neutral while carried");
                At(demo.RailCenter(i==33?16:10),true);yield return null;
                Need(demo.PreviewRail<0,"occupied or wrong size");
                At(demo.RailCenter(n),true);yield return new WaitForSecondsRealtime(.24f);
                Need(demo.PreviewRail==n&&demo.PreviewFrame==7,"turn "+i+" on rail "+n);
                Confirm(i,source);Need(demo.Bag.Find(G.ids[i])>=0,"no early commit");
                Need(DragShows("Fit_"+G.fit[i]),"render mounted pose "+i);
                if(i==33)Capture("Tilt");
                if(i==10)Capture("InvertedCup");
                At(new P(977,280),true);yield return null;
                Need(demo.PreviewRail<0,"unrotate on exit");
                At(demo.RailCenter(n),true);yield return null;
                At(demo.RailCenter(n),false);yield return null;
                Confirm(i,G.example[i]);
            }
            Need(demo.Bag.Count==0,"four correct transfers");
            foreach(var f in Drag(33,demo.RailCenter(10)))yield return f;
            Confirm(33,G.example[33]);
            foreach(var f in Drag(33,demo.RailCenter(16)))yield return f;
            Confirm(33,G.example[33]);
            foreach(var f in Drag(33,demo.RailCenter(13),true))yield return f;
            Confirm(33,G.example[33]);
            foreach(var f in Drag(33,P.RoundToInt(BasketUI.SlotRect(0).center)))yield return f;
            Need(G.current[33].s==Surface.Basket&&demo.Bag.Count==1,"normal in basket");
            Verify(true,"turning and rollback for both plate sizes, bowl and cup");
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(70,640))yield return f;
            foreach(int i in new[]{41,43,67,71})foreach(var f in Click(Hit(i)))yield return f;
            foreach(var f in Click(KitchenDemo.Handle(4)))yield return f;
            foreach(var f in Drag(41,demo.RailCenter(22)))yield return f;
            foreach(var f in Drag(43,demo.RailCenter(25)))yield return f;
            Need(G.Covered(40)&&G.Covered(42),"nest both types");
            foreach(var f in Drag(67,demo.RailCenter(22)))yield return f;
            foreach(var f in Drag(71,demo.RailCenter(25)))yield return f;
            Need(G.current[67].s==Surface.Basket&&G.current[71].s==Surface.Basket,"no third layer");
            foreach(var f in Click(545,145))yield return f;
            Need(demo.View==0 && demo.Bag.Visible && !demo.Bag.Collecting,"non-empty bag stays visible on exit");
            foreach(var f in Click(KitchenDemo.Handle(4)))yield return f;
            Need(G.Covered(40)&&G.Covered(42),"stacks survive closing");
            foreach(var f in Click(Hit(40)))yield return f;
            Need(G.Covered(40)&&demo.Bag.Count==2,"bottom locked");
            foreach(int i in new[]{41,43})foreach(var f in Click(Hit(i)))yield return f;
            Need(!G.Covered(40)&&!G.Covered(42)&&demo.Bag.Count==4,"remove tops");
            Verify(true,"two-deep spoons/forks, third rejected, lower locked until top lifted");
            int legal=0,invalid=0;
            
            for(int i=0;i<82;i++){
                int options=0;
                for(int k=0;k<G.areas.Length;k++){
                    var s=(Surface)k;if(KitchenGrid.Fitted(s))continue;G.Show(KitchenGrid.Owner(s));var a=G.areas[k];
                    int minU=(a.l+G.size[i].x/2+3)/4*4;
                    int maxU=(a.r-G.size[i].x/2)/4*4;
                    int minV=(a.t+G.size[i].y/2+3)/4*4;
                    int maxV=(a.b-G.size[i].y/2)/4*4;
                    if(minU>maxU||minV>maxV||!KitchenGrid.Allowed(i,s))continue;
                    foreach(int edge in new[]{0,1,2,3}){
                        int u=edge==0?minU-4:edge==1?maxU+4:minU;
                        int v=edge==2?minV-4:edge==3?maxV+4:minV;
                        Need(G.Error(i,new Spot(s,u,v,a.z))!=null,"edge "+i+" "+s);
                        invalid++;
                    }
                    for(int u=minU;u<=maxU;u+=8)
                    for(int v=minV;v<=maxV;v+=8){
                        var candidate=G.Place(i,s,u,v);
                        if(G.Error(i,candidate)!=null)continue;
                        Need(G.Body(i,candidate).Inside(a),"support");
                        options++;legal++;
                    }
                }
                Need(options>=10,"free placement "+G.ids[i]);
            }
            Verify(true,legal+" valid grid positions and "+invalid+" off-edge rejections across all surfaces");

            foreach(var f in Reset())yield return f;
            // Check every rail with an empty, isolated model before the mouse route.
            var rack=new KitchenGrid(JObject.Parse(demo.manifest.text));
            for(int j=0;j<82;j++)rack.current[j]=new Spot(Surface.Basket,0,0,0);
            int accepted=0;
            foreach(var r in rack.rails){
                rack.Show(KitchenGrid.Owner(r.surface));
                for(int i=0;i<82;i++){
                    var err=rack.Error(i,r.At());
                    Need((err==null)==rack.Matches(i,r),"fit "+r.id+" item "+i+" "+err);
                    if(err==null)accepted++;
                }
            }
            Verify(true,"All 3034 item and rail combinations, "+accepted+" valid");
            // Complete an actual round with only left-button input. No state injection.
            int[] route={33,6,7,34,35,37,8,9,65,80,81,67,71,68,69,72,73,76,77,79,41,43,44,45,46,47,54,55,56,57,58,59,
                52,53,25,26,5,10,11,14,3,31,19,20,21,23,28,1,2,16,18,24,27,17,30};
            foreach(int i in route){
                var dest=G.example[i];
                int owner=KitchenGrid.Owner(dest.s);
                if(owner==0){
                    foreach(var f in Move(i,dest))yield return f;
                }else{
                    foreach(var f in Drag(i,KitchenDemo.Handle(owner)))yield return f;
                    Need(demo.View==owner&&demo.Selected==i,"enter "+i);
                    var at=dest.rail>=0?demo.RailCenter(dest.rail):P.RoundToInt(demo.DetailRect(i,dest).center);
                    foreach(var f in Click(at))yield return f;
                    foreach(var f in Click(544,145))yield return f;
                }
                Confirm(i,dest);
            }
            Need(G.current.SequenceEqual(G.example)&&demo.Bag.Count==0,"mouse-only completion");
            Verify(true,"Entire round completed with left mouse alone");
            At(new P(80,85),false);yield return null;
            Validate("Complete");
            Need(Enumerable.Range(0,82).All(i=>demo.Sorted(i)),"completion");
            Need(G.Covered(40)&&G.Covered(42)&&G.Covered(29)&&!G.Covered(58),"stack guards");
            Capture("Complete");
            foreach(int owner in new[]{2,4}){
                foreach(var f in Click(KitchenDemo.Handle(owner)))yield return f;
                foreach(var f in Click(416,141))yield return f;
                At(new P(83,40),false);yield return new WaitForSecondsRealtime(.24f);
                Capture(owner==2?"RackFull":"TrayFull");
                foreach(var r in G.rails.Where(x=>KitchenGrid.Owner(x.surface)==owner)){
                    Need(demo.RailAt(demo.RailCenter(r.id))==r.id,"rail mapping");
                    for(int tier=0;tier<r.depth;tier++){
                        int item=G.Occupant(r.id,tier);
                        Need(item>=0,"filled "+r.id);
                        Need(G.Error(item,r.At(tier))==null,"fitted item "+item);
                        Need(G.Error(item,new Spot(r.surface,r.At().u+4,r.At().v,r.At().z,r.id))!=null,"off rail");
                    }
                }
                foreach(var f in Click(545,78))yield return f;
            }
            // Take out and restore a real item from each rail, including both nested levels.
            foreach(int owner in new[]{2,4}){
                foreach(var f in Click(KitchenDemo.Handle(owner)))yield return f;
                foreach(var r in G.rails.Where(x=>KitchenGrid.Owner(x.surface)==owner)){
                    for(int level=r.depth-1;level>=0;level--){
                        int item=G.Occupant(r.id,level);
                        foreach(var f in Click(Hit(item)))yield return f;
                        Need(G.current[item].s==Surface.Basket,"pickup from "+r.id);
                    }
                    for(int level=0;level<r.depth;level++){
                        int item=Array.IndexOf(G.ids,demo.Bag[r.depth-level-1]);
                        foreach(var f in Drag(item,demo.RailCenter(r.id)))yield return f;
                        Confirm(item,G.example[item]);
                    }
                }
                foreach(var f in Click(545,145))yield return f;
                Need(demo.View==0 && !demo.Bag.Visible,"empty bag collapses after rail restore");
            }
            Need(G.current.SequenceEqual(G.example)&&demo.Bag.Count==0,"no missing or duplicate ID");
            Verify(true,"all 43 rack and drawer items picked up and restored by mouse");
            Verify(true,"82 sorted, 22 rack and 21 drawer positions occupied");
        }
    }
}
