// Điểm bắt đầu của phòng tắm. Awake chuẩn bị dữ liệu, Update nhận thao tác mỗi khung hình.
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using P = UnityEngine.Vector2Int;
using Zone = BeOCD.BathV3.BathGrid.Zone;
using Spot = BeOCD.BathV3.BathGrid.Spot;

using BeOCD.Carry;
using BeOCD.DragDrop;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3 : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset layout, setup;
        public Sprite[] props, close;
        public string[] ids, labels;
        public Sprite back, tub, mirror, vanity, wall, wallOpen;
        public GameObject editPreview;
        public BathGrid Grid { get; private set; }
        public int View { get; private set; }
        RoomDrag<int, Plan> drag;
        public int Held => drag != null && drag.Active ? drag.Item : -1;
        public string Message { get; private set; }
        public int Sorted { get; private set; }
        public bool ShowGroupScore { get; set; } = true;
        public bool Checked { get; private set; }

        public CarryBasket Bag { get; private set; }
        public void SetBasket(CarryBasket shared) => Bag = shared ?? new CarryBasket();
        public bool IsPortable(int i) => !fixedItems.Contains(ids[i]);
        public int Selected { get; private set; } = -1;
        public int Hovered => hover;
        public const int Shift = 38;
        const int N = BathGrid.Count, Room = BathGrid.InRoom, ToMirror = 5, ToVanity = 6;
        const int Gold = 0xffd394, Mint = 0x9be3c8, Red = 0xff9482;
        static readonly string[] Tabs = { "Phòng", "Tủ gương   M", "Lavabo   L" };
        readonly HashSet<string> fixedItems = new HashSet<string>();
        readonly Color32[][] ink = new Color32[N][];
        readonly List<int> order = new List<int>(N);
        readonly Dictionary<int, Rect> hits = new Dictionary<int, Rect>();
        readonly List<int> stacking = new List<int>(N);
        Color32[] bathInk;
        RoomCanvas canvas;
        readonly TutorialHintUI tips = new TutorialHintUI();
        JObject config;
        int lit = -1, hover = -1, hotDoor;
        P cursor;
        bool moved => drag.Moving;
        Key lastKey;
        float until;

        struct Plan : IDropPlan
        {
            public bool Accepted => error == null;
            public int row, x;
            public Spot spot;
            public string error;
        }

        Plan pending => drag.Preview;

        public static Vector3 World(P p) => new Vector3(p.x - 640, 360 - p.y, 0) / 128;
        static P Pixel(Vector3 p) => new P(Mathf.RoundToInt(p.x * 128) + 640, 360 - Mathf.RoundToInt(p.y * 128));
        static Rect Nav(int i) => new Rect(424 + i * 148, 12, 136, 36);
        static readonly Rect ResetButton = new Rect(1139, 16, 112, 34),
            CheckButton = new Rect(1004, 612, 238, 44);

        void Initialize()
        {
            drag = new RoomDrag<int, Plan>(Pixel, Destination, Apply, TapItem, (i, plan) => Notify(plan.error), itemName: i => labels[i], itemId: i => ids[i]);
            Bag ??= new CarryBasket();
            config = JObject.Parse(setup.text);
            // Keep V2's data unchanged. The contact patch is in room axes, not image pixels.
            var room = JObject.Parse(layout.text);
            for (int i = 0; i < N; i++)
            {
                var spec = config["roomScale"][$"BTH_{i + 1:D2}"];
                if (spec == null)
                    continue;
                var model = room["models"][i];
                var size = spec["volume"];
                for (int k = 0; k < 3; k++)
                {
                    int span = (int)size[k];
                    if (span <= 0 || (k < 2 && span % 2 != 0))
                        throw new InvalidOperationException("Invalid volume " + ids[i]);
                    model[k] = k < 2 ? span / 2 : span;
                }
            }
            Grid = new BathGrid(room, close);
            foreach (string id in config["fixedInRoom"])
            {
                fixedItems.Add(id);
            }
            for (int i = 0; i < N; i++)
            {
                ink[i] = props[i].texture.GetPixels32();
            }
            bathInk = tub.texture.GetPixels32();
            canvas = new RoomCanvas(transform, roomCamera);
            Restart();
        }

        public GameObject BuildPreview()
        {
            Initialize();
            return canvas.root.gameObject;
        }

        void Awake()
        {
            if (editPreview)
                editPreview.SetActive(false);
            Initialize();
        }

        void Restart()
        {
            Grid.Reset();
            Bag.Clear();
            tips.Reset();
            for (int i = 0; i < N; i++)
            {
                var entry = config["scatter"][ids[i]];
                if (entry == null && Grid.row[i] == Room)
                    continue;
                if (entry == null)
                    throw new InvalidOperationException("Missing location for " + ids[i]);
                var zone = Enum.Parse<Zone>((string)entry[0]);
                var p = new Spot(zone, (int)entry[1], (int)entry[2], Grid.Surface(zone).z);
                Grid.Commit(i, p);
            }
            Checked = false;
            Switch(0);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && Held >= 0)
                Cancel();
        }

        void OnDisable()
        {
            hotDoor = 0;
            tips.Dismiss();
            if (Held >= 0)
                Cancel();
        }

        void Update()
        {
            if (drag.Read(roomCamera))
            {
                Cancel();
                return;
            }
            var kb = Keyboard.current;
            Key key = kb?.gKey.isPressed == true ? Key.G :
                kb?.mKey.isPressed == true ? Key.M : kb?.lKey.isPressed == true ? Key.L : Key.None;
            bool typed = key != lastKey;
            lastKey = key;
            if (drag.EscapePressed)
            {
                if (Held >= 0 || Selected >= 0)
                    Cancel();
                else if (View != 0)
                    Switch(0);
                else if (Bag.Visible)
                {
                    Selected = hover = lit = -1;
                    Message = null;
                    Bag.SetVisible(false);
                    tips.Dismiss("bath_gather");
                    Draw();
                }
                return;
            }
            if (typed && Held < 0 && key != Key.None)
            {
                if (key == Key.G)
                    ToggleCollect();
                else
                {
                    int next = key == Key.L ? 2 : 1;
                    Navigate(View == next ? 0 : next);
                }
                Draw();
                return;
            }
            UpdatePointer();
        }
    }
}
