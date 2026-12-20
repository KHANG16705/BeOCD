// Điểm bắt đầu của phòng khách. Awake chuẩn bị phòng, Update nhận thao tác mỗi khung hình.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BeOCD.Carry;
using BeOCD.DragDrop;
using P = UnityEngine.Vector2Int;

namespace BeOCD.LivingRoom
{
    public sealed partial class LivingDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public Sprite[] sprites;
        public TextAsset manifest;
        public GameObject preview;
        bool showGroupScore = true;
        public bool ShowGroupScore
        {
            get => showGroupScore;
            set
            {
                showGroupScore = value;
                if (ui != null)
                    DrawUI();
            }
        }
        public LivingLayout Grid { get; private set; }
        public RoomDrag<int, MovePlan> Drag { get; private set; }
        public int Hovered => hover;
        public Sprite SpriteOf(int i) => props != null && i >= 0 && i < props.Length ? props[i].sprite : null;
        public bool Flipped(int i) => props != null && i >= 0 && i < props.Length && props[i].flipX;
        public bool VisibleProp(int i) => props != null && i >= 0 && i < props.Length && props[i].enabled;
        CarryBasket pendingBag;
        public void SetBasket(CarryBasket shared)
        {
            pendingBag = shared;
            Grid?.SetBasket(shared);
        }
        readonly Dictionary<string, Sprite> art = new Dictionary<string, Sprite>();
        SpriteRenderer[] props, drawers, lips;
        SpriteRenderer rim;
        readonly List<SpriteRenderer> furniture = new List<SpriteRenderer>();
        readonly List<Sprite> shelfCovers = new List<Sprite>();
        RoomCanvas ui;
        readonly TutorialHintUI tips = new TutorialHintUI();
        bool? manual;
        bool right, gDown;
        int hover = -1, hotDrawer = -1;
        P cursor;
        string message;
        float until;
        public static Vector3 World(P p) => new Vector3((p.x - 640) / 128f, (360 - p.y) / 128f, 0);
        public static P Pixel(Vector3 w) => new P(Mathf.RoundToInt(w.x * 128 + 640), Mathf.RoundToInt(360 - w.y * 128));

        void Awake()
        {
            if (preview)
                preview.SetActive(false);
            Drag = new RoomDrag<int, MovePlan>(Pixel, (i, p) => Grid.Resolve(i, p, Drag.Offset, manual), Commit,
                reject: (i, plan) => Note("Không đủ chỗ · Đã trả về vị trí cũ"), itemName: i => Grid.labels[i], itemId: i => Grid.ids[i]);
            BuildPreview();
            if (pendingBag != null)
                Grid.SetBasket(pendingBag);
            ui = new RoomCanvas(transform, roomCamera);
            ui.root.name = "Living • 1280 × 720";
            var camPos = roomCamera.transform.position;
            ui.root.position = new Vector3(camPos.x, camPos.y, 0);
            ui.root.GetComponent<Canvas>().sortingOrder = 6000;
            DrawUI();
        }

        void Commit(int i, MovePlan plan)
        {
            Grid.Commit(i, plan);
            hover = -1;
            until = 0;
        }

        void ToggleGather()
        {
            hover = hotDrawer = -1;
            Grid.Bag.ToggleGather();
            if (Grid.Bag.Collecting)
                tips.ShowOnce("living_gather", 3.6f,
                    new KeyHint("Bấm món", "Gom vào giỏ"),
                    new KeyHint("G", "Dừng"),
                    new KeyHint("Esc", "Đóng giỏ"));
            else
                tips.Dismiss("living_gather");
        }

        void ToggleDrawer(int d)
        {
            Grid.Toggle(d);
            if (Grid.Open >= 0)
                tips.ShowOnce("living_drawer", 3.8f,
                    new KeyHint(new[] { "Tay nắm", "Esc" }, "Đóng ngăn kéo", orKeys: true));
            else
                tips.Dismiss("living_drawer");
        }

        void Note(string value)
        {
            message = value;
            until = Time.unscaledTime + 1.6f;
        }

        void OnDisable()
        {
            hover = hotDrawer = -1;
            tips.Dismiss();
            Drag?.Cancel();
            if (Grid != null)
            {
                Render(false);
                if (ui != null)
                    DrawUI();
            }
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                hover = hotDrawer = -1;
                Drag?.Cancel();
            }
        }

        void Update()
        {
            bool cancel = Drag.Read(roomCamera);
            bool held = Mouse.current?.rightButton.isPressed == true;
            bool rotate = held && !right;
            right = held;
            var kb = Keyboard.current;
            bool g = kb?.gKey.isPressed == true;
            bool collect = g && !gDown;
            gDown = g;
            if (cancel)
                hover = hotDrawer = -1;
            if (!cancel && !Drag.Active)
            {
                if (collect)
                    ToggleGather();
                if (Drag.EscapePressed)
                {
                    hover = hotDrawer = -1;
                    if (Grid.Open >= 0)
                        ToggleDrawer(Grid.Open);
                    else if (Grid.Bag.Visible)
                    {
                        Grid.Bag.SetVisible(false);
                        tips.Dismiss("living_gather");
                    }
                }
                if (Drag.Pressed)
                {
                    hover = hotDrawer = -1;
                    Press(Drag.Point);
                }
                else if (Drag.Inside && Drag.Point != cursor)
                {
                    hover = Pick(Drag.Point);
                    hotDrawer = HoverDrawer(Drag.Point, hover);
                    if (hotDrawer >= 0 && Grid.Open == hotDrawer)
                        hover = -1;
                }
            }
            if (Drag.Active)
            {
                hover = hotDrawer = -1;
                DragItem(rotate);
            }
            if (Drag.Inside)
                cursor = Drag.Point;
            Render(false);
            DrawUI();
        }

        void DrawUI()
        {
            if (ui == null || Grid == null)
                return;
            ui.Begin();
            if (hotDrawer >= 0 && !Drag.Active)
                CabinetHoverUI.DrawCentered(ui, LivingLayout.Handle(hotDrawer, Grid.Open == hotDrawer), 25, 9, -0.5f);
            if (ShowGroupScore)
            {
                ui.Card(new Rect(22, 24, 189, 34), 0x363440, 0x796258);
                ui.Label(new Rect(22, 24, 189, 34), "Bốn Mùa   ·   " + Grid.Seasons() + " / 4", 15, 0xffd391);
            }
            BasketUI.DrawGatherButton(ui, Grid.Bag, cursor);
            if (Grid.Bag.Visible)
            {
                int targetSlot = Drag.Moving && BasketUI.OverPanel(Grid.Bag, Drag.Point) ? BasketUI.SlotAt(Grid.Bag, Drag.Point) : -1;
                BasketUI.DrawPanel(ui, Grid.Bag, id =>
                {
                    int idx = Grid.Index(id);
                    if (idx < 0)
                        return default;
                    return new BasketUI.SlotView(art[Grid.Items[idx].SpriteName(Grid.ids[idx])], null, false, Drag.Moving && Drag.Item == idx);
                }, targetSlot);
            }
            if (hover >= 0 && !Drag.Active)
            {
                var q = Grid.Items[hover];
                var sprite = art[q.SpriteName(Grid.ids[hover])];
                ItemGuideUI.Draw(ui, sprite, Grid.labels[hover], Grid.suggestions[hover]);
            }
            string detail = Time.unscaledTime < until ? message : null;
            string hint = Drag.Active || Time.unscaledTime < until ? Drag.Caption(detail) : null;
            if (string.IsNullOrEmpty(hint))
            {
                if (BasketUI.OverGather(cursor))
                    hint = Grid.Bag.Collecting ? "Dừng gom" : "Gom đồ vào giỏ";
                else if (hover >= 0)
                    hint = Grid.labels[hover];
                else if (hotDrawer >= 0)
                    hint = (Grid.Open == hotDrawer ? "Đóng   ·   " : "Mở   ·   ") + "Ngăn kéo " + (hotDrawer + 1);
                else if (!string.IsNullOrEmpty(Drag.ItemName))
                    hint = Drag.ItemName;
            }
            int hintColor = Drag.Moving && !Drag.Preview.Accepted ? 0xff9376 : 0xffead0;
            if (!string.IsNullOrEmpty(hint))
                ui.Label(new Rect(200, 675, 880, 30), hint, 16, hintColor);
            tips.Draw(ui, y: 620f, height: 44f);
            ui.End();
        }
    }
}
