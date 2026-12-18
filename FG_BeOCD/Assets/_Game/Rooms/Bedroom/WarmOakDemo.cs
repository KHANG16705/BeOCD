// Điểm bắt đầu của phòng ngủ. Awake chuẩn bị phòng, Update điều khiển từng khung hình.
using System;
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
        private float dwell;
        private int hoverDrawer = -1;
        private const int PPU = 128, Closed = 46, HeldOrder = 3000;
        private static readonly Vector3 Rail = new Vector3(2, 1, 0) / PPU;
        public static Vector3 World(int x, int y) => new Vector3(x - 640, 610 - y, 0) / PPU;
        public static Vector2Int Pixel(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x * PPU) + 640, 610 - Mathf.RoundToInt(p.y * PPU));

        private RoomDrag<Drop, Placement> drag;
        private Drop held => drag?.Item;
        [NonSerialized] private WarmOakDetails details;
        private Vector3 doorOrigin, press;
        private int priorStep;
        private float progress, drawerProgress;
        private bool doorGrabbed, doorMoved, resetDown, toggleDown;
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
            drag = new RoomDrag<Drop, Placement>(Pixel, ResolvePlacement, PlaceItem, restore: EndPreview, threshold: 0, itemName: d => d.label);
            // The front bed frame occludes wheels parked in the aisle beside the desk.
            transform.Find("Room/FF_BED").GetComponent<SpriteRenderer>().sortingOrder = 1400;
            Movable = new Drop[drops.Length + 1];
            drops.CopyTo(Movable, 0);
            Movable[drops.Length] = chair;
            doorOrigin = panels[0].transform.position;
            foreach (var d in Movable)
            {
                d.Prepare();
                d.shadow = NewSprite("Contact " + d.item.name, d.item.sprite, 0);
                d.shadow.color = new Color(.11f, .045f, .10f, .29f);
            }
            details = new WarmOakDetails(this);
            rack.Prepare();
            ResetRoom();
        }

        private void OnDestroy()
        {
            details?.Dispose();
            rack?.Dispose();
        }

        private void ResetRoom()
        {
            drag.Cancel();
            rack.Reset();
            doorGrabbed = false;
            preview.enabled = false;
            Goal = Travel = 0;
            HoverZone = hoverDrawer = -1;
            ActiveDrawer = DrawerGoal = -1;
            drawerProgress = 0;
            details.Hide();
            pulling = false;
            until = 0;
            trayGoal = Retracted;
            SetDoor(0);
            foreach (var d in Movable)
            {
                d.zone = 0;
                d.location = Pixel(d.start);
                Restore(d);
            }
            TraySlide = -1;
            SetSlide(Retracted);
        }

        private void Update()
        {
            if (!Application.IsPlaying(gameObject))
                return;
            drag.Read(roomCamera);
            rack.Read(roomCamera);
            var keys = Keyboard.current;
            bool down = drag.Down;
            bool reset = keys?.rKey.isPressed == true;
            bool toggle = keys?.tKey.isPressed == true;
            bool newReset = reset && !resetDown, newToggle = toggle && !toggleDown;
            resetDown = reset;
            toggleDown = toggle;
            if (newReset)
            {
                ResetRoom();
                return;
            }
            if (drag.EscapeHeld)
            {
                Cancel();
                return;
            }
            if (rack.Active)
            {
                rack.Step();
                return;
            }
            bool key = keys?.kKey.isPressed == true;
            if (held == null && !doorGrabbed && !pulling)
            {
                if (newToggle)
                    ToggleDoor();
                if (key && !keyDown)
                    ToggleTray();
            }
            keyDown = key;
            UpdateFurniture();

            if (!drag.Inside)
            {
                if (!down)
                    Cancel();
                return;
            }
            Vector3 pointer = drag.World;
            if (pulling)
            {
                Pull(Pixel(pointer), down);
                return;
            }

            if (doorGrabbed)
            {
                DragDoor(pointer, down);
                return;
            }
            DragItem(pointer, down);
        }

        private GUIStyle caption;

        private void OnApplicationFocus(bool focus)
        {
            if (!focus)
                Cancel();
        }

        private void OnDisable() => Cancel();
    }
}
