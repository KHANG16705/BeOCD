// Điểm bắt đầu của phòng ngủ. Awake chuẩn bị phòng, Update điều khiển từng khung hình.
using System;
using BeOCD.Carry;
using BeOCD.DragDrop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BeOCD.WarmOak
{
    [ExecuteAlways]
    public sealed partial class WarmOakDemo : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer preview;
        public SpriteRenderer[] panels;
        public WarmOakRail rack;
        public Drawer[] drawers;
        public Drop[] drops;
        public Drop chair;
        public Drop[] Movable { get; private set; }
        public WarmOakGrid grid;
        public WarmOakGrid.Result Verdict { get; private set; }
        public int HoverZone { get; private set; } = -1;
        public CarryBasket Bag { get; private set; }
        public void SetBasket(CarryBasket shared) => Bag = shared ?? new CarryBasket();
        public Drop HoveredDrop => hoverDrop;
        public int HoveredShirt => hoverShirt;
        private float dwell;
        private int hoverDrawer = -1;
        private const int PPU = 128, Closed = 46, HeldOrder = 3000;
        private static readonly Vector3 Rail = new Vector3(2, 1, 0) / PPU;
        public static Vector3 World(int x, int y) => new Vector3(x - 640, 610 - y, 0) / PPU;
        public static Vector2Int Pixel(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x * PPU) + 640, 610 - Mathf.RoundToInt(p.y * PPU));
        public static Rect SpriteRect(Drop d)
        {
            if (d == null || !d.item || !d.item.sprite)
                return default;
            var tex = d.item.sprite.texture;
            if (!tex)
                return default;
            var pos = Pixel(d.item.transform.position);
            return new Rect(pos.x - d.pivot.x, pos.y + d.pivot.y - tex.height, tex.width, tex.height);
        }
        public static Rect InkRect(Drop d)
        {
            if (d == null || !d.item || !d.item.sprite)
                return default;
            var pos = Pixel(d.item.transform.position);
            if (d.ink.width <= 0 || d.ink.height <= 0)
                return SpriteRect(d);
            return new Rect(pos.x + d.ink.x, pos.y + d.ink.y, d.ink.width, d.ink.height);
        }

        private RoomDrag<Drop, Placement> drag;
        private Drop held => drag?.Item;
        [NonSerialized] private WarmOakDetails details;
        [NonSerialized] private RoomCanvas ui;
        [NonSerialized] private readonly TutorialHintUI tips = new TutorialHintUI();
        private Drop hoverDrop;
        private int hoverShirt = -1, hotFurniture;
        private Vector2Int cursor;
        private Vector3 doorOrigin, press;
        private int priorStep;
        private float progress, drawerProgress;
        private bool doorGrabbed, doorMoved, resetDown, toggleDown, gDown;
        public int Step { get; private set; }
        public int Goal { get; private set; }
        public int ActiveDrawer { get; private set; } = -1;
        public int DrawerGoal { get; private set; } = -1;
        public int Travel { get; private set; }
        public bool Open => Step == 0 && Goal == 0 && !doorGrabbed;
        public bool IsHeld(Drop d) => held == d;
        public bool Interacting => held != null || doorGrabbed || pulling || rack.Active;
        public bool DrawerReady(int index) => index >= 0 && ActiveDrawer == index && DrawerGoal == index && Travel == drawers[index].depth;

        private const int Retracted = 32;
        public int TraySlide { get; private set; }
        private int trayGoal, oldSlide;
        private float slideProgress;
        private bool pulling, trayMoved, keyDown;
        private string message;
        private float until;
        public bool TrayOpen => TraySlide == 0 && trayGoal == 0 && !pulling;

        private void Awake()
        {
            if (!Application.IsPlaying(gameObject))
                return;
            Bag ??= new CarryBasket();
            drag = new RoomDrag<Drop, Placement>(Pixel, ResolvePlacement, PlaceItem, restore: EndPreview, threshold: 0, itemName: d => d.label, itemId: d => d.item.name);
            // The front bed frame occludes wheels parked in the aisle beside the desk.
            transform.Find("Room/FF_BED").GetComponent<SpriteRenderer>().sortingOrder = 1400;
            Movable = new Drop[drops.Length + 1];
            drops.CopyTo(Movable, 0);
            Movable[drops.Length] = chair;
            doorOrigin = panels[0].transform.position;
            foreach (var d in Movable)
            {
                d.Prepare();
                if (string.IsNullOrEmpty(d.suggestion))
                    d.suggestion = d.chair ? grid.surfaces[0].label : grid.surfaces[d.allowed[0]].label;
                d.shadow = NewSprite("Contact " + d.item.name, d.item.sprite, 0);
                d.shadow.color = new Color(.11f, .045f, .10f, .29f);
            }
            details = new WarmOakDetails(this);
            rack.Prepare();
            ui = new RoomCanvas(transform, roomCamera);
            ui.root.name = "Bedroom • 1280 × 720";
            var camPos = roomCamera.transform.position;
            ui.root.position = new Vector3(camPos.x, camPos.y, 0);
            ui.root.GetComponent<Canvas>().sortingOrder = 5000;
            ResetRoom();
        }

        private void OnDestroy()
        {
            ItemGuideUI.ClearGlowCache();
            details?.Dispose();
            rack?.Dispose();
        }

        private Drop FindByName(string id)
        {
            if (string.IsNullOrEmpty(id) || Movable == null)
                return null;
            foreach (var d in Movable)
            {
                if (d.item && d.item.name == id)
                    return d;
            }
            return null;
        }

        private void ClearHover()
        {
            if (hoverDrop != null && hoverDrop != held && !hoverDrop.inBasket)
                hoverDrop.item.color = Color.white;
            hoverDrop = null;
            hotFurniture = 0;
            if (hoverShirt >= 0)
            {
                hoverShirt = -1;
                rack?.SetHover(-1);
            }
        }

        private void SetHover(Drop drop, int shirt)
        {
            if (drop == hoverDrop && shirt == hoverShirt)
                return;
            ClearHover();
            hoverDrop = drop;
            hoverShirt = shirt;
            if (hoverDrop != null && !hoverDrop.inBasket)
                hoverDrop.item.color = ItemGuideUI.HoverTint;
            else if (hoverShirt >= 0)
                rack?.SetHover(hoverShirt);
        }

        private void ToggleGather()
        {
            ClearHover();
            Bag.ToggleGather();
            if (Bag.Collecting)
                tips.ShowOnce("bed_gather", 3.6f,
                    new KeyHint("Bấm món", "Gom vào giỏ"),
                    new KeyHint("G", "Dừng"),
                    new KeyHint("Esc", "Đóng giỏ"));
            else
                tips.Dismiss("bed_gather");
        }

        // Nhà 01 bắt đầu với cửa đóng. Scene thử riêng giữ tủ mở để kiểm tra từng móc.
        bool startClosed;
        public void StartWithClosedWardrobe()
        {
            startClosed = true;
            Goal = Closed;
            SetDoor(Closed);
        }

        private void ResetRoom()
        {
            drag.Cancel();
            rack.Reset();
            Bag?.Clear();
            tips.Reset();
            ClearHover();
            doorGrabbed = false;
            preview.enabled = false;
            Goal = startClosed ? Closed : 0;
            Travel = 0;
            HoverZone = hoverDrawer = -1;
            ActiveDrawer = DrawerGoal = -1;
            drawerProgress = 0;
            details.Hide();
            pulling = false;
            until = 0;
            trayGoal = Retracted;
            SetDoor(Goal);
            foreach (var d in Movable)
            {
                d.inBasket = false;
                d.zone = 0;
                d.location = Pixel(d.start);
                Restore(d);
            }
            TraySlide = -1;
            SetSlide(Retracted);
            DrawUI();
        }

        private void Update()
        {
            if (!Application.IsPlaying(gameObject))
                return;
            bool cancelled = drag.Read(roomCamera) | rack.Read(roomCamera);
            var keys = Keyboard.current;
            bool down = drag.Down;
            bool reset = keys?.rKey.isPressed == true;
            bool toggle = keys?.tKey.isPressed == true;
            bool g = keys?.gKey.isPressed == true;
            bool newReset = reset && !resetDown, newToggle = toggle && !toggleDown, newG = g && !gDown;
            resetDown = reset;
            toggleDown = toggle;
            gDown = g;
            if (newReset)
            {
                ResetRoom();
                return;
            }
            if (cancelled || (drag.EscapeHeld && Interacting))
            {
                Cancel();
                DrawUI();
                return;
            }
            if (drag.EscapePressed && !Interacting)
            {
                ClearHover();
                tips.Dismiss();
                if (Bag.Visible)
                    Bag.SetVisible(false);
                DrawUI();
                return;
            }
            if (rack.Active)
            {
                ClearHover();
                rack.Step();
                if (!rack.Active)
                    tips.Dismiss("bed_rail");
                DrawUI();
                return;
            }
            bool key = keys?.kKey.isPressed == true;
            if (!Interacting)
            {
                if (newG)
                    ToggleGather();
                if (newToggle)
                {
                    ClearHover();
                    ToggleDoor();
                    tips.ShowOnce("bed_door", 3.6f,
                        new KeyHint(new[] { "Kéo cửa", "T" }, "Đóng / mở cửa tủ", orKeys: true));
                }
                if (key && !keyDown)
                {
                    ClearHover();
                    ToggleTray();
                    tips.ShowOnce("bed_tray", 3.5f,
                        new KeyHint(new[] { "Kéo khay", "K" }, "Đóng / mở khay bàn phím", orKeys: true));
                }
            }
            keyDown = key;
            UpdateFurniture();

            if (!drag.Inside)
            {
                if (!down)
                    Cancel();
                DrawUI();
                return;
            }
            Vector3 pointer = drag.World;
            if (pulling)
            {
                ClearHover();
                Pull(Pixel(pointer), down);
                DrawUI();
                return;
            }

            if (doorGrabbed)
            {
                ClearHover();
                DragDoor(pointer, down);
                DrawUI();
                return;
            }
            DragItem(pointer, down);
            if (!Interacting && !drag.Pressed && drag.Point != cursor)
            {
                Drop over = PickDrop(drag.Point, false);
                int shirt = over == null && Open && !BasketUI.OverPanel(Bag, drag.Point) ? rack.PickSlot(drag.Point) : -1;
                SetHover(over, shirt);
                hotFurniture = over == null && shirt < 0 ? HoverFurniture(pointer, drag.Point) : 0;
            }
            cursor = drag.Point;
            DrawUI();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus)
                Cancel();
        }

        private void OnDisable()
        {
            tips.Dismiss();
            Cancel();
            DrawUI();
        }
    }
}
