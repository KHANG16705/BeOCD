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

namespace BeOCD.Kitchen
{
    // Run in a separate Unity batch process, without -quit. No test devices in interactive sessions.
    public static class KitchenPlayCheck
    {
        const string KeyName = "BeOCD.Kitchen.PlayCheck";
        const string Folder = "ArtPreviews/Kitchen_SageOak/04_Unity/";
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
            for(int i=0;i<48;i++){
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
            Verify(pairs==1128&&G.ids.Distinct().Count()==48,title+" 48 sprites, pivots, contact patches, grid and 1128 pairs");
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
            var floor=new Spot(Surface.Floor,356,288,0);
            for(int i=0;i<48;i++){
                var from=G.current[i];
                foreach(var f in Move(i,floor))yield return f;
                Confirm(i,floor);
                foreach(var f in Move(i,from))yield return f;
                Confirm(i,from);
            }
            Verify(true,"Mouse drag and exact round trip for all 48 items");
            foreach(var f in Reset())yield return f;
            int carried=0;
            foreach(var f in Tap(Key.G))yield return f;
            for(int i=0;i<48;i++){
                foreach(var f in Click(Hit(i)))yield return f;
                if(!KitchenGrid.Portable(i)){
                    Need(demo.Bag.Count==0,"nonportable "+i);
                    Confirm(i,G.initial[i]);continue;
                }
                Need(demo.Bag.Count==1&&demo.Bag.Find(G.ids[i])>=0,"store "+i);
                foreach(var f in Move(i,G.initial[i]))yield return f;
                Confirm(i,G.initial[i]);Need(demo.Bag.Count==0,"remove "+i);
                carried++;
            }
            Verify(carried==44,"44 portable items through G and basket to exact starts, 4 room-only");
            foreach(var f in Reset())yield return f;
            int legal=0,invalid=0;
            G.drawer=G.cupboard=true;
            for(int i=0;i<48;i++){
                int options=0;
                for(int k=0;k<G.areas.Length;k++){
                    var s=(Surface)k;var a=G.areas[k];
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
            foreach(var f in Tap(Key.G))yield return f;
            foreach(var f in Click(Hit(32)))yield return f;
            foreach(var f in Click(790,30))yield return f;
            foreach(var f in Drag(32,new P(387,458)))yield return f;
            Verify(KitchenGrid.Dish(G.current[32].s)&&demo.Bag.Count==0,"Basket to chosen non-example shelf position");
            foreach(var f in Reset())yield return f;
            var start=G.current[2];
            foreach(var f in Move(2,floor,true))yield return f;
            Confirm(2,start);
            foreach(var f in Move(2,G.current[18]))yield return f;
            Confirm(2,start);
            foreach(var f in Move(2,new Spot(Surface.Floor,388,280,0)))yield return f;
            Confirm(2,start);
            Verify(true,"Escape, collision and outside floor rollback");
            foreach(var f in Tap(Key.G))yield return f;
            Need(demo.Bag.Collecting&&demo.Bag.Visible,"G");
            foreach(var f in Click(Hit(0)))yield return f;
            Need(demo.Bag.Count==0,"bulky");
            int[] six={32,33,34,35,36,37};
            foreach(int i in six)foreach(var f in Click(Hit(i)))yield return f;
            foreach(var f in Click(Hit(38)))yield return f;
            Verify(demo.Bag.Count==6&&G.current[38].Equals(G.initial[38]),"G picks six, rejects bulky and seventh");
            Capture("02_Bag");
            foreach(var f in Tap(Key.B))yield return f;
            Need(!demo.Bag.Visible&&!demo.Bag.Collecting,"hide");
            foreach(var f in Tap(Key.B))yield return f;
            foreach(var f in Drag(32,Hit(33)))yield return f;
            Verify(demo.Bag.Find(G.ids[32])==1&&demo.Bag.Find(G.ids[33])==0,"B hide and restore, slot swap");
            foreach(var f in Move(32,G.current[18]))yield return f;
            Need(demo.Bag.Count==6&&demo.Bag.Find(G.ids[32])==1,"blocked bag drop");
            foreach(var f in Move(32,floor))yield return f;
            Confirm(32,floor);
            Verify(demo.Bag.Count==5,"Basket to floor with no duplicates");
            foreach(var f in Reset())yield return f;
            foreach(var f in Click(696,198))yield return f;
            Verify(G.cupboard,"Clickable cupboard door");
            foreach(var f in Click(788,384))yield return f;
            Verify(G.drawer,"Clickable drawer face");
            foreach(var f in Click(646,338))yield return f;
            Verify(G.sink,"Clickable under-sink door");
            foreach(var f in Reset())yield return f;
            foreach(var f in Tap(Key.T))yield return f;
            foreach(var f in Tap(Key.K))yield return f;
            foreach(int i in Enumerable.Range(32,16)){
                foreach(var f in Move(i,G.example[i]))yield return f;
                Confirm(i,G.example[i]);
            }
            Verify(G.Covered(32)&&G.Covered(33),"16 direct drops, small plates on large, 4 separate cutlery lanes");
            Capture("03_Open");
            var saved=G.current.ToArray();
            foreach(Key key in new[]{Key.K,Key.T,Key.K,Key.T})foreach(var f in Tap(key))yield return f;
            Verify(G.current.SequenceEqual(saved)&&G.cupboard&&G.drawer,"T and K preserve cabinet contents");
            foreach(var f in Click(790,30))yield return f;
            Capture("04_Dishes");
            Need(demo.View==1,"dish zoom");
            foreach(var f in Click(Hit(34)))yield return f;
            Need(demo.Bag.Count==1&&!G.Covered(32),"remove upper plate");
            foreach(var f in Tap(Key.Escape))yield return f;
            foreach(var f in Move(34,G.example[34]))yield return f;
            Confirm(34,G.example[34]);
            foreach(var f in Click(940,30))yield return f;
            Capture("05_Tray");
            foreach(var f in Click(Hit(40)))yield return f;
            Need(demo.Bag.Count==1,"get spoon");
            foreach(var f in Drag(40,new P(550,320)))yield return f;
            Need(demo.Bag.Count==1,"wrong lane");
            foreach(var f in Drag(40,new P(340,320)))yield return f;
            Verify(demo.Bag.Count==0&&G.current[40].s==Surface.Tray1,"Shared bag and close views, valid and wrong lane");
            foreach(var f in Tap(Key.Escape))yield return f;
            foreach(var f in Tap(Key.B))yield return f;
            foreach(var f in Tap(Key.K))yield return f;
            // Use real input for the complete composition, including removal of both unpacking trays.
            foreach(var f in Move(11,G.example[11]))yield return f;
            Confirm(11,G.initial[11]);
            Verify(demo.Message!=null&&demo.Message.Contains(G.labels[5]),"Pan handle prevents tall mug underneath");
            foreach(int n in new[]{6,7,8,9,10,13,14,11,12,15,2,3,4,17,18,19,20,21,22,24,25,26,27,28,29,30,31,32,23}){
                int j=n-1;
                foreach(var f in Move(j,G.example[j]))yield return f;
                Confirm(j,G.example[j]);
            }
            Verify(!G.boxA&&!G.boxB&&demo.Bag.Count==0,"Entire kitchen arranged via input, both staging trays cleared");
            foreach(var f in Tap(Key.K))yield return f;
            Validate("Interactive result");
            Capture("07_UserMoves");
            foreach(var f in Reset())yield return f;
            foreach(var f in Drag(32,new P(699,198)))yield return f;
            Need(demo.View==1&&demo.Selected==32,"drop on closed door");
            foreach(var f in Tap(Key.Escape))yield return f;
            Confirm(32,G.initial[32]);
            Verify(demo.Selected<0,"Cancel cabinet preview without losing source");
            foreach(var f in Reset())yield return f;
            Array.Copy(G.example,G.current,48);G.boxA=G.boxB=false;
            G.cupboard=G.drawer=true;demo.Draw();
            Validate("Approved layout");
            Need(G.Error(2,new Spot(Surface.Table,272,212,78))!=null,"overhang");
            Need(G.Error(2,new Spot(Surface.Sink,116,28,94))!=null,"sink");
            Need(G.Error(4,new Spot(Surface.Tray1,224,88,70))!=null,"type");
            Need(G.Error(16,new Spot(Surface.PantryB,248,12,189))!=null,"height");
            Need(G.Error(5,new Spot(Surface.Cook,320,24,94))!=null,"pan handle");
            Verify(true,"Table edge, basin, wrong type, headroom, pan handle");
            foreach(var f in Tap(Key.K))yield return f;
            foreach(var f in Tap(Key.T))yield return f;
            Capture("06_After");
            foreach(var f in Reset())yield return f;
        }
    }
}
