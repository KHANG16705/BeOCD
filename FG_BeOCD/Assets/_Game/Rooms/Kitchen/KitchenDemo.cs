// Điểm bắt đầu của bếp. Awake chuẩn bị phòng, Update nhận thao tác mỗi khung hình.
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using BeOCD.Carry;
using BeOCD.DragDrop;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public TextAsset manifest;
        public Sprite[] props, close, tiles;
        public GameObject preview;
        public bool ShowGroupScore { get; set; } = true;
        public KitchenGrid Grid { get; private set; }
        public CarryBasket Bag { get; private set; }
        RoomDrag<int, Plan> drag;
        public int Held => drag != null && drag.Active ? drag.Item : -1;
        public int View => Grid.Open;
        public string Message { get; private set; }
        public int Selected { get; private set; } = -1;
        const int Light = 0xffd391, Good = 0xb5dfa6, Bad = 0xff9376;
        static readonly Rect Reset = new Rect(1130, 14, 116, 36),
            Detail = new Rect(16, 119, 566, 448), Exit = new Rect(526, 129, 44, 36);
        static readonly string[] Titles = { "", "Bình và ly", "Bát đĩa", "Gia vị và màng bọc", "Dụng cụ ăn", "Dụng cụ nấu", "Đồ vải và miếng lót", "Dưới bồn rửa" };
        static readonly Surface[][] Zones =
        {
            Array.Empty<Surface>(),
            new[] { Surface.CupsA, Surface.DishesA },
            new[] { Surface.CupsB, Surface.DishesB },
            new[] { Surface.PantryB, Surface.PantryA },
            new[] { Surface.Tray1, Surface.Tray2, Surface.Tray3, Surface.Tray4 },
            new[] { Surface.Tray5, Surface.Tray6, Surface.Tray7 },
            new[] { Surface.Tray8, Surface.Tray9, Surface.Tray10 }
        };
        bool Focus => View > 0 && View < Zones.Length;
        public Rect FocusBounds => Focus ? (FittedView ? FitArea : Detail) : default;
        public Rect FocusCloseButton => Focus ? (FittedView ? CloseFit : Exit) : default;
        int pressedDoor, hotDoor, dwell, lastItem = -1;
        P lastPick;
        float entered, focusTime = -1;
        float Shade => Tracking ? 1f : Mathf.Clamp01((Time.unscaledTime - focusTime) / .14f);
        readonly Dictionary<string, int> index = new Dictionary<string, int>();
        readonly Dictionary<Sprite, Color32[]> pixels = new Dictionary<Sprite, Color32[]>();
        readonly List<(Rect rect, Sprite sprite, int id)> layers = new List<(Rect, Sprite, int)>();
        readonly Rect[] hits = new Rect[Count];
        readonly List<int> order = new List<int>();
        Rect[] tilesAt;
        RoomCanvas ui;
        readonly TutorialHintUI tips = new TutorialHintUI();
        P cursor;
        P press => drag.Origin;
        bool moving => drag.Moving;
        int hover = -1;
        Key lastKey;
        float until;

        struct Plan : IDropPlan
        {
            public Spot p;
            public int slot, open;
            public string error;
            public bool Accepted => error == null;
        }

        Plan plan => drag.Preview;
        public static Vector3 World(P p) => new Vector3(p.x - 640, 360 - p.y, 0) / 128;
        static P Pixel(Vector3 w) => new P(Mathf.RoundToInt(w.x * 128) + 640, 360 - Mathf.RoundToInt(w.y * 128));

        void Awake()
        {
            if (preview)
                preview.SetActive(false);
            BuildPreview();
        }

        public void SetBasket(CarryBasket shared) => Bag = shared ?? new CarryBasket();

        public GameObject BuildPreview()
        {
            var data = JObject.Parse(manifest.text);
            drag = new RoomDrag<int, Plan>(Pixel, Destination, Apply, TapItem, Reject, itemName: i => Grid.labels[i], itemId: i => Grid.ids[i]);
            Grid = new KitchenGrid(data);
            Bag ??= new CarryBasket();
            tilesAt = new Rect[tiles.Length];
            for (int i = 0; i < tiles.Length; i++)
            {
                var entry = data["tiles"][i];
                var p = entry["topLeft"];
                index[(string)entry["name"]] = i;
                tilesAt[i] = new Rect((int)p[0], (int)p[1], tiles[i].texture.width, tiles[i].texture.height);
            }
            foreach (var list in new[] { tiles, props, close })
            {
                foreach (var sprite in list)
                {
                    if (sprite)
                        pixels[sprite] = sprite.texture.GetPixels32();
                }
            }
            MeasureShelfArt();
            ui = new RoomCanvas(transform, roomCamera);
            ui.root.gameObject.name = "Kitchen • 1280 × 720";
            Draw();
            return ui.root.gameObject;
        }

        void OnDisable()
        {
            tips.Dismiss();
            if (Held >= 0 || pressedDoor != 0)
            {
                Cancel();
                Draw();
            }
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && Grid != null)
            {
                Cancel();
                Draw();
            }
        }

        void Update()
        {
            if (drag.Read(roomCamera))
            {
                Cancel();
                Draw();
                return;
            }
            var kb = Keyboard.current;
            bool down = drag.Down, pressed = drag.Pressed;
            Key key = kb?.gKey.isPressed == true ? Key.G : Key.None;
            bool typed = lastKey != key && key != Key.None;
            lastKey = key;
            if (drag.EscapePressed)
            {
                if (pressedDoor != 0 || Selected >= 0)
                    Cancel();
                else if (View != 0)
                    OpenDoor(0);
                else if (Bag.Visible)
                {
                    Cancel();
                    Bag.SetVisible(false);
                    tips.Dismiss("kitchen_gather");
                }
                Draw();
                return;
            }
            if (typed && Held < 0)
            {
                if (key == Key.G)
                    GatherMode();
                Draw();
                return;
            }
            UpdatePointer(down, pressed);
        }
    }
}
