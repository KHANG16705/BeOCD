// Bắt đầu ở Awake, sau đó đọc Update và LateUpdate để theo dõi các bước của Nhà 01.
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public enum Phase
    {
        Menu, Guide, Order, Choose, Intro, Hall, Stairs, Door, Speech, Release, Clean, Letter, Review, Outro, Exit, Done
    }

    [DefaultExecutionOrder(-500)]
    public sealed partial class HouseDemo : MonoBehaviour
    {
        public Camera hallCamera;
        public TextAsset story, hall, cast;
        public Texture2D[] art;
        public GameObject[] rooms;

        public Phase State { get; private set; }
        public int Floor { get; private set; }
        public V Position { get; private set; }
        public string Player { get; private set; } = "An";
        public HallMap Map { get; private set; }
        public HouseVisit Current => index < 0 ? null : visits[index];
        public Camera ActiveCamera => Current?.camera ?? hallCamera;
        public int Completed
        {
            get
            {
                int n = 0;
                foreach (var room in visits)
                {
                    if (room != null && room.Done)
                        n++;
                }
                return n;
            }
        }

        readonly HouseVisit[] visits = new HouseVisit[4];
        readonly Dictionary<string, Texture2D> textures = new();
        readonly Dictionary<string, Rect> layers = new();
        readonly string[] roomID = { "Living", "Kitchen", "Bedroom", "Bath" };
        readonly V[] spawn = new V[4];
        readonly Rect[] labels = new Rect[4];
        readonly string[] names = new string[4];
        readonly List<(Rect area, string id)> buttons = new();
        readonly TutorialHintUI hallTips = new();
        JObject script, plan, model;
        RoomCanvas ui;
        Canvas overlay;
        V mouse;
        bool clicked, escape, next, interact, held, wasHeld, wasEscape, wasNext, wasInteract, walking, started;
        int index = -1, line, direction, queued = -1;
        string choice = "An";
        List<V> route = new();
        float timer, allDone;
        const int StairTarget = 4;

        void Awake()
        {
            script = JObject.Parse(story.text);
            plan = JObject.Parse(hall.text);
            model = JObject.Parse(cast.text);
            Map = new HallMap(plan, model);
            foreach (var t in art)
            {
                textures.Add(t.name, t);
            }
            foreach (var p in ((JObject)plan["layers"]).Properties())
            {
                layers[p.Name] = new Rect(HallMap.Pair(p.Value), new V((int)p.Value[2], (int)p.Value[3]));
            }
            for (int i = 0; i < 4; i++)
            {
                var data = script["rooms"][roomID[i]];
                spawn[i] = HallMap.Pair(data["spawn"]);
                names[i] = (string)data["label"];
                var p = layers[roomID[i] + "Closed"].position;
                labels[i] = new Rect(p.x - 6, p.y - 32, 134, 36);
            }
            ui = new RoomCanvas(transform, hallCamera);
            ui.root.name = "Nhà 01 • Giao diện";
            overlay = ui.root.GetComponent<Canvas>();
            overlay.sortingOrder = 30000;
            InitArt();
            InitAudio();
            Set(Phase.Menu);
        }

        void Set(Phase phase)
        {
            AudioPhase(phase);
            State = phase;
            timer = 0;
            walking = false;
            buttons.Clear();
            if (phase == Phase.Hall)
                hallTips.ShowOnce("hall_move", 4.8f,
                    new KeyHint(new[] { "W", "A", "S", "D" }, "Di chuyển"),
                    new KeyHint("E", "Tương tác"),
                    new KeyHint("Chuột trái", "Bấm sàn / cửa"));
            else
                hallTips.Dismiss();
        }

        // Mỗi khung hình chỉ xử lý trạng thái hiện tại. Xem EnterRoom.cs để theo dõi lúc đổi phòng.
        void Update()
        {
            float dt = Mathf.Min(.05f, Time.unscaledDeltaTime);
            timer += dt;
            InputFrame();
            if (clicked)
            {
                for (int i = buttons.Count - 1; i >= 0; i--)
                {
                    if (buttons[i].area.Contains(mouse))
                    {
                        Command(buttons[i].id);
                        return;
                    }
                }
            }
            switch (State)
            {
                case Phase.Order:
                case Phase.Guide:
                case Phase.Choose:
                    if (escape)
                        Set(Phase.Menu);
                    break;
                case Phase.Intro:
                case Phase.Speech:
                case Phase.Outro:
                    if (next || clicked)
                        AdvanceDialogue();
                    break;
                case Phase.Hall:
                    Walk(dt);
                    break;
                case Phase.Stairs:
                    if (timer >= 1.85f)
                    {
                        Floor = 1 - Floor;
                        Position = Map.stairs[Floor];
                        direction = Floor == 1 ? 3 : 0;
                        Set(Phase.Hall);
                    }
                    break;
                case Phase.Door:
                    if (timer >= .46f)
                        EnterRoom(queued);
                    break;
                case Phase.Release:
                    // The last dialogue press must be up before RoomDrag reads a frame.
                    if (!held && !wasNext && !wasEscape)
                    {
                        Current.driver.enabled = true;
                        Set(Phase.Clean);
                    }
                    break;
                case Phase.Letter:
                case Phase.Review:
                    if (escape) ClosePanel();
                    break;
                case Phase.Clean:
                    if (escape && !Current.Busy && !Current.InDetail)
                        LeaveRoom();
                    break;
                case Phase.Exit:
                    if (timer >= 1.55f)
                    {
                        started = false;
                        Set(Phase.Done);
                    }
                    break;
            }
        }

        // Đếm đồ sau khi phòng xử lý xong thao tác thả trong Update.
        void LateUpdate()
        {
            if (State == Phase.Clean)
            {
                UpdateLetters();
            }
            if (!offered && (State == Phase.Clean || State == Phase.Hall))
            {
                if (Completed == 4 && !held && !next)
                {
                    allDone += Mathf.Min(.05f, Time.unscaledDeltaTime);
                    if (allDone >= .65f) OpenReview();
                }
                else allDone = 0;
            }
            UpdateAudio();
            var cam = ActiveCamera;
            var p = cam.transform.position;
            ui.root.position = new Vector3(p.x, p.y, 0);
            if (overlay.worldCamera != cam)
                overlay.worldCamera = cam;
            buttons.Clear();
            ui.Begin();
            Paint();
            ui.End();
        }
    }
}
