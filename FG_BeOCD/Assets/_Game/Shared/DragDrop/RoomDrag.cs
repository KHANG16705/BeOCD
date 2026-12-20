using System;
using UnityEngine;
using UnityEngine.InputSystem;
using P = UnityEngine.Vector2Int;

namespace BeOCD.DragDrop
{
    public interface IDropPlan
    {
        bool Accepted { get; }
    }

    public static class RoomDragInput
    {
        static int consumedFrame = -1;
        public static event Action<string> Picked;
        public static event Action<string, bool> Dropped;
        internal static void NotifyPick(string id) => Picked?.Invoke(id);
        internal static void NotifyDrop(string id, bool accepted) => Dropped?.Invoke(id, accepted);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            consumedFrame = -1;
            Picked = null;
            Dropped = null;
        }

        public static void ConsumePress() => consumedFrame = Time.frameCount;
        public static bool PressConsumed => consumedFrame == Time.frameCount;
    }

    // One session per room. The room owns picking, geometry, presentation and inventory.
    // Resolve only proposes a destination. Commit is the only successful drop path.
    public sealed class RoomDrag<TItem,TPlan> where TPlan : struct, IDropPlan
    {
        readonly Func<Vector3,P> pixel;
        readonly Func<TItem,P,TPlan> resolve;
        readonly Action<TItem,TPlan> commit, reject;
        readonly Action<TItem> click, restore;
        readonly int thresholdSquared;
        bool escapeDown, hasPreview;
        P lastPoint;
        Vector3? worldOffset;

        readonly Func<TItem,string> itemName, itemId;
        string name;
        float showUntil;
        public const float CaptionSeconds=2.1f;

        // All room views use the same name from press through release, including simple taps.
        public string ItemName => Active || Time.unscaledTime<showUntil ? name : null;
        public void Identify(TItem item)
        {
            name=itemName?.Invoke(item);
            showUntil=Time.unscaledTime+CaptionSeconds;
        }
        public string Caption(string detail=null)
        {
            string title=ItemName;
            if(string.IsNullOrEmpty(title))return detail;
            if(string.IsNullOrEmpty(detail))return title;
            return detail.StartsWith(title,StringComparison.Ordinal) ? detail : title+"   ·   "+detail;
        }

        public bool Down { get; private set; }
        public bool Pressed { get; private set; }
        public bool Inside { get; private set; }
        public bool EscapePressed { get; private set; }
        public bool EscapeHeld => escapeDown;
        public bool Shift { get; private set; }
        public Vector3 World { get; private set; }
        public P Point { get; private set; }
        public P Origin { get; private set; }
        public P Delta => Point - Origin;
        public bool PassedThreshold => Delta.sqrMagnitude >= thresholdSquared;
        public bool Active { get; private set; }
        public bool Moving { get; private set; }
        public TItem Item { get; private set; }
        public TPlan Preview { get; private set; }
        public P Offset { get; private set; }
        public Rect Carry(Rect original) => new Rect(original.position + (Vector2)Delta, original.size);

        public RoomDrag(Func<Vector3,P> pixel, Func<TItem,P,TPlan> resolve, Action<TItem,TPlan> commit,
            Action<TItem> click = null, Action<TItem,TPlan> reject = null, Action<TItem> restore = null,
            int threshold = 3, Func<TItem,string> itemName = null, Func<TItem,string> itemId = null)
        {
            if (threshold < 0) throw new ArgumentOutOfRangeException(nameof(threshold));
            this.itemName = itemName;
            this.itemId = itemId;
            this.pixel = pixel ?? throw new ArgumentNullException(nameof(pixel));
            this.resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));
            this.commit = commit ?? throw new ArgumentNullException(nameof(commit));
            this.click = click;
            this.reject = reject;
            this.restore = restore;
            thresholdSquared = threshold * threshold;
        }

        // Read once per Update, before buttons or picking. True means a held item was cancelled.
        public bool Read(Camera camera)
        {
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;
            bool held = mouse != null && mouse.leftButton.isPressed;
            bool escape = keyboard?.escapeKey.isPressed == true;
            EscapePressed = escape && !escapeDown;
            escapeDown = escape;
            Shift = keyboard?.shiftKey.isPressed == true;
            var screen = mouse == null ? Vector2.zero : mouse.position.ReadValue();
            Inside = mouse != null && camera.pixelRect.Contains(screen);
            Pressed = Inside && held && !Down && !escape && !RoomDragInput.PressConsumed;
            if(Pressed || EscapePressed)name=null;
            Down = held;
            if (Inside)
            {
                Vector3 world = camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -camera.transform.position.z));
                world.z = 0;
                World = world;
                Point = pixel(world);
                if (worldOffset.HasValue) Offset = pixel(world + worldOffset.Value) - Point;
                if (Pressed) Origin = Point;
            }
            if (!Active || (!escape && (Inside || Down))) return false;
            Cancel();
            return true;
        }

        public void Begin(TItem item, P anchor)
        {
            if (!Pressed || Active) throw new InvalidOperationException("Begin requires a fresh press");
            Identify(item);
            Active = true;
            Item = item;
            Offset = anchor - Point;
            RoomDragInput.NotifyPick(itemId?.Invoke(item));
        }

        // SpriteRenderer grips can fall between pixels. Add the world offset before rounding
        // to avoid shifting across an isometric grid boundary at half-pixel positions.
        public void BeginWorld(TItem item, Vector3 anchor)
        {
            Begin(item, pixel(anchor));
            worldOffset = anchor - World;
        }

        // Rooms with moving geometry can request a fresh preview even under a stationary pointer.
        // Always re-evaluate on mouse-up, including a release that jumps to a different target.
        public bool Step(bool geometryChanged = false)
        {
            if (!Active || !Inside) return false;
            Moving |= PassedThreshold;
            if (!Moving)
            {
                if (Down) return false;
                var tapped = Detach();
                click?.Invoke(tapped);
                return true;
            }
            if (Down && hasPreview && !geometryChanged && lastPoint == Point) return false;
            Preview = resolve(Item, Point);
            hasPreview = true;
            lastPoint = Point;
            if (!Down)
            {
                var final = Preview;
                var item = Detach();
                Finish(item, final);
            }
            return true;
        }

        // Click-to-place and dragging use exactly the same acceptance rule.
        public void Place(TItem item, P point)
        {
            if (Active) throw new InvalidOperationException("Finish the current drag first");
            Identify(item);
            Finish(item, resolve(item, point));
        }

        void Finish(TItem item, TPlan plan)
        {
            RoomDragInput.NotifyDrop(itemId?.Invoke(item), plan.Accepted);
            if (plan.Accepted) commit(item, plan);
            else
            {
                restore?.Invoke(item);
                reject?.Invoke(item, plan);
            }
        }

        public void Cancel()
        {
            if (!Active) return;
            var item = Detach();
            name=null;
            restore?.Invoke(item);
        }

        // Detach before callbacks so a callback can switch views or reset safely.
        TItem Detach()
        {
            var item = Item;
            showUntil=Time.unscaledTime+CaptionSeconds;
            Item = default;
            Preview = default;
            Offset = default;
            worldOffset = null;
            Active = Moving = hasPreview = false;
            return item;
        }
    }
}
