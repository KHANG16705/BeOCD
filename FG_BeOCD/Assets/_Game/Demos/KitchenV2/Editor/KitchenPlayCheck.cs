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

namespace BeOCD.KitchenV2
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class KitchenPlayCheck
    {
        const string KeyName = "BeOCD.KitchenV2.PlayCheck";
        const string Folder = "ArtPreviews/Kitchen_SageOak/06_UnityV2/";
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
            for(int i=0;i<60;i++){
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
            Verify(pairs==1770&&G.ids.Distinct().Count()==60,title+" 60 sprites, pivots, contact patches, grid and 1770 pairs");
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

            var start=G.initial;
            var loaded=Enumerable.Range(0,60).Where(i=>KitchenGrid.Owner(start[i].s)>0).ToArray();
            Need(loaded.Length==12,"twelve samples");
            for(int a=1;a<=6;a++){
                foreach(var f in Reset())yield return f;
                foreach(var f in Click(KitchenDemo.Handle(a)))yield return f;
                Need(demo.View==a&&demo.Bag.Visible,"open "+a);
                At(new P(82,75),false);yield return new WaitForSecondsRealtime(.23f);Capture("Focus"+a);
                foreach(int i in loaded.Where(i=>KitchenGrid.Owner(start[i].s)==a)){
                    var target=P.RoundToInt(demo.DetailRect(i,start[i]).center);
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
                Need(demo.View==0,"exit");
            }
            Verify(true,"30 directed switches and all 12 shelf samples via basket");
            foreach(var f in Click(KitchenDemo.Handle(7)))yield return f;
            Need(demo.View==7,"sink opens");
            foreach(var f in Click(KitchenDemo.Handle(2)))yield return f;
            Need(demo.View==2,"sink closes");
            foreach(var f in Click(95,94))yield return f;
            Need(demo.View==0,"outside click");
            foreach(var f in Reset())yield return f;
            var floor=new Spot(Surface.Floor,356,288,0);
            for(int i=0;i<60;i++){
                if(loaded.Contains(i))continue;
                foreach(var f in Move(i,floor))yield return f;
                Confirm(i,floor);
                foreach(var f in Move(i,start[i]))yield return f;
                Confirm(i,start[i]);
            }
            Verify(true,"48 loose objects dragged with mouse to floor and back");
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(72,641))yield return f;
            Need(demo.Bag.Collecting,"gather icon");
            foreach(int i in new[]{41,43,44,45,46,47,54})
                foreach(var f in Click(Hit(i)))yield return f;
            Need(demo.Bag.Count==6&&G.current[54].Equals(start[54]),"six slots");
            foreach(var f in Click(162,643))yield return f;
            Need(!demo.Bag.Visible,"hide bag");
            foreach(var f in Click(KitchenDemo.Handle(4)))yield return f;
            foreach(var f in Drag(41,new P(206,324)))yield return f;
            Need(G.current[41].s==Surface.Basket,"wrong lane");
            foreach(var f in Drag(41,P.RoundToInt(demo.DetailRect(41,G.example[41]).center)))yield return f;
            Confirm(41,G.example[41]);
            Verify(true,"six-slot limit, wrong lane rollback, correct lane");
            foreach(var f in Reset())yield return f;
            foreach(var f in Drag(52,KitchenDemo.Handle(3)))yield return f;
            Need(demo.Selected==52&&demo.View==3,"drop onto closed cupboard");
            foreach(var f in Click(545,145))yield return f;
            Confirm(52,start[52]);Need(demo.Selected<0,"close restores selection");
            foreach(var f in Drag(52,new P(88,120),true))yield return f;
            Confirm(52,start[52]);
            var obstruction=new Spot(Surface.Floor,248,92,0);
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
            int legal=0,invalid=0;
            
            for(int i=0;i<60;i++){
                int options=0;
                for(int k=0;k<G.areas.Length;k++){
                    var s=(Surface)k;G.Show(KitchenGrid.Owner(s));var a=G.areas[k];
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
            // Complete an actual round with only left-button input. No state injection.
            int[] route={33,6,7,34,35,37,8,9,38,39,41,43,44,45,46,47,54,55,56,57,58,59,
                52,53,25,26,5,10,11,14,3,31,19,20,21,23,28,1,2,16,18,24,27,17,30};
            foreach(int i in route){
                var dest=G.example[i];
                int owner=KitchenGrid.Owner(dest.s);
                if(owner==0){
                    foreach(var f in Move(i,dest))yield return f;
                }else{
                    foreach(var f in Drag(i,KitchenDemo.Handle(owner)))yield return f;
                    Need(demo.View==owner&&demo.Selected==i,"enter "+i);
                    var at=P.RoundToInt(demo.DetailRect(i,dest).center);
                    foreach(var f in Click(at))yield return f;
                    foreach(var f in Click(544,145))yield return f;
                }
                Confirm(i,dest);
            }
            Need(G.current.SequenceEqual(G.example)&&demo.Bag.Count==0,"mouse-only completion");
            Verify(true,"Entire round completed with left mouse alone");
            At(new P(80,85),false);yield return null;
            Validate("Complete");
            Need(Enumerable.Range(0,60).All(i=>demo.Sorted(i)),"completion");
            Need(G.Covered(32)&&G.Covered(29)&&!G.Covered(58),"stack guards");
            Capture("Complete");
            foreach(var f in Click(KitchenDemo.Handle(2)))yield return f;
            At(new P(90,90),false);yield return new WaitForSecondsRealtime(.24f);
            Capture("Stacked");
            foreach(var f in Click(Hit(32)))yield return f;
            Need(demo.Bag.Count==0&&G.Covered(32),"reject lifting bottom plate");
            foreach(var f in Click(Hit(34)))yield return f;
            Need(demo.Bag.Count==1&&!G.Covered(6),"lift top plate");
            Verify(true,"60 sorted and supports locked");
        }
    }
}
