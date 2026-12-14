using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class BedroomLaptopDrag : MonoBehaviour
{
    [SerializeField] private Camera roomCamera;
    [SerializeField] private Transform dropPoint;

    private const float PixelsPerUnit = 64f;
    private const float SnapRadius = 12f / PixelsPerUnit;
    private const int DragOrder = 1000;
    private const int DeskOrder = 190;

    private SpriteRenderer spriteRenderer;
    private Vector3 grabOffset;
    private Vector3 startPosition;
    private int startOrder;
    private bool dragging;
    private bool leftWasDown;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (roomCamera != null && dropPoint != null)
            return;

        Debug.LogError("Assign Room Camera and Drop Point.", this);
        enabled = false;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        bool leftDown = mouse != null && mouse.leftButton.isPressed;
        bool leftPressed = leftDown && !leftWasDown;
        leftWasDown = leftDown;

        if (mouse == null || Keyboard.current?.escapeKey.isPressed == true)
        {
            CancelDrag();
            return;
        }

        Vector2 screen = mouse.position.ReadValue();
        bool insideCamera = roomCamera.pixelRect.Contains(screen);
        float depth = transform.position.z - roomCamera.transform.position.z;
        Vector3 pointer = roomCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
        pointer.z = transform.position.z;

        if (!dragging)
        {
            if (!insideCamera || !leftPressed ||
                !spriteRenderer.bounds.Contains(pointer))
                return;

            startPosition = transform.position;
            startOrder = spriteRenderer.sortingOrder;
            grabOffset = startPosition - pointer;
            spriteRenderer.sortingOrder = DragOrder;
            dragging = true;
        }

        Vector3 candidate = pointer + grabOffset;
        if (insideCamera)
        {
            candidate.x = Mathf.Round(candidate.x * PixelsPerUnit) / PixelsPerUnit;
            candidate.y = Mathf.Round(candidate.y * PixelsPerUnit) / PixelsPerUnit;
            transform.position = candidate;
        }

        if (leftDown)
            return;

        if (insideCamera && (candidate - dropPoint.position).sqrMagnitude <= SnapRadius * SnapRadius)
        {
            transform.position = dropPoint.position;
            spriteRenderer.sortingOrder = DeskOrder;
            dragging = false;
        }
        else
        {
            CancelDrag();
        }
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
        if (!dragging)
            return;

        transform.position = startPosition;
        spriteRenderer.sortingOrder = startOrder;
        dragging = false;
    }
}
