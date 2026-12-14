using UnityEngine;
using UnityEngine.InputSystem;

namespace BeOCD
{
    public sealed class Bedroom128DragDemo : MonoBehaviour
    {
        [System.Serializable]
        private sealed class Drop
        {
            public SpriteRenderer Item;
            public Transform Destination;
            public int PlacedOrder;
            [Min(0f)] public float SnapRadiusPixels;
        }

        [SerializeField] private Camera roomCamera;
        [SerializeField] private SpriteRenderer destinationPreview;
        [SerializeField] private Drop[] drops = System.Array.Empty<Drop>();

        private const float DefaultSnapRadiusPixels = 32f;
        private const int HeldOrder = 1000;

        [System.NonSerialized] private Drop held;
        private Vector3 grabOffset;
        private Vector3 origin;
        private int originOrder;
        private bool leftWasDown;

        private void Awake()
        {
            held = null;
            leftWasDown = false;
            destinationPreview.enabled = false;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            bool leftDown = mouse != null && mouse.leftButton.isPressed;
            bool pressed = leftDown && !leftWasDown;
            leftWasDown = leftDown;

            if (mouse == null || Keyboard.current?.escapeKey.isPressed == true)
            {
                CancelDrag();
                return;
            }

            Vector2 screen = mouse.position.ReadValue();
            bool inside = roomCamera.pixelRect.Contains(screen);
            if (!inside)
            {
                if (!leftDown)
                    CancelDrag();
                return;
            }

            float depth = -roomCamera.transform.position.z;
            Vector3 pointer = roomCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
            pointer.z = 0f;

            if (held == null)
            {
                if (pressed)
                    BeginDrag(pointer);
                return;
            }

            float ppu = held.Item.sprite.pixelsPerUnit;
            Vector3 candidate = pointer + grabOffset;
            candidate.x = Mathf.Round(candidate.x * ppu) / ppu;
            candidate.y = Mathf.Round(candidate.y * ppu) / ppu;
            held.Item.transform.position = candidate;

            float snapRadius = held.SnapRadiusPixels > 0f ? held.SnapRadiusPixels : DefaultSnapRadiusPixels;
            float radius = snapRadius / ppu;
            bool canPlace = (candidate - held.Destination.position).sqrMagnitude <= radius * radius;
            destinationPreview.color = canPlace
                ? new Color(0.77f, 1f, 0.8f, 0.6f)
                : new Color(1f, 1f, 1f, 0.35f);

            if (leftDown)
                return;

            if (!canPlace)
            {
                CancelDrag();
                return;
            }

            held.Item.transform.position = held.Destination.position;
            held.Item.sortingOrder = held.PlacedOrder;
            EndDrag();
        }

        private void BeginDrag(Vector3 pointer)
        {
            foreach (var drop in drops)
            {
                if (!drop.Item.enabled || !drop.Item.gameObject.activeInHierarchy || !drop.Item.bounds.Contains(pointer))
                    continue;
                if (held == null || drop.Item.sortingOrder > held.Item.sortingOrder)
                    held = drop;
            }

            if (held == null)
                return;

            origin = held.Item.transform.position;
            originOrder = held.Item.sortingOrder;
            grabOffset = origin - pointer;
            held.Item.sortingOrder = HeldOrder;

            destinationPreview.sprite = held.Item.sprite;
            destinationPreview.transform.position = held.Destination.position;
            destinationPreview.sortingOrder = HeldOrder - 1;
            destinationPreview.color = new Color(1f, 1f, 1f, 0.35f);
            destinationPreview.enabled = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                CancelDrag();
        }

        private void OnDisable()
        {
            CancelDrag();
        }

        private void CancelDrag()
        {
            if (held == null)
                return;

            var item = held.Item;
            EndDrag();
            if (item == null)
                return;

            item.transform.position = origin;
            item.sortingOrder = originOrder;
        }

        private void EndDrag()
        {
            if (destinationPreview != null)
                destinationPreview.enabled = false;
            held = null;
        }
    }
}
