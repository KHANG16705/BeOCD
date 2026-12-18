// Điểm bắt đầu của phòng khách. Awake chuẩn bị phòng, Update nhận thao tác mỗi khung hình.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
        public bool ShowGroupScore { get; set; } = true;
        public LivingLayout Grid { get; private set; }
        public RoomDrag<int, MovePlan> Drag { get; private set; }
        readonly Dictionary<string, Sprite> art = new Dictionary<string, Sprite>();
        SpriteRenderer[] props, drawers, lips;
        SpriteRenderer rim;
        readonly List<SpriteRenderer> furniture = new List<SpriteRenderer>();
        readonly List<Sprite> shelfCovers = new List<Sprite>();
        bool? manual;
        bool right, gDown, bDown;
        string message;
        float until;
        public static Vector3 World(P p) => new Vector3((p.x - 640) / 128f, (360 - p.y) / 128f, 0);
        public static P Pixel(Vector3 w) => new P(Mathf.RoundToInt(w.x * 128 + 640), Mathf.RoundToInt(360 - w.y * 128));

        void Awake()
        {
            if (preview)
                preview.SetActive(false);
            Drag = new RoomDrag<int, MovePlan>(Pixel, (i, p) => Grid.Resolve(i, p, Drag.Offset, manual), Commit,
                reject: (i, plan) => Note("Không đủ chỗ · Đã trả về vị trí cũ"), itemName: i => Grid.labels[i]);
            BuildPreview();
        }

        void Commit(int i, MovePlan plan)
        {
            Grid.Commit(i, plan);
            until = 0;
        }

        void Note(string value)
        {
            message = value;
            until = Time.unscaledTime + 1.6f;
        }

        void OnDisable() => Drag?.Cancel();

        void OnApplicationFocus(bool focused)
        {
            if (!focused)
                Drag?.Cancel();
        }

        void Update()
        {
            bool cancel = Drag.Read(roomCamera);
            bool held = Mouse.current?.rightButton.isPressed == true;
            bool rotate = held && !right;
            right = held;
            var kb = Keyboard.current;
            bool g = kb?.gKey.isPressed == true, b = kb?.bKey.isPressed == true;
            bool collect = g && !gDown, bag = b && !bDown;
            gDown = g;
            bDown = b;
            if (!cancel && !Drag.Active)
            {
                if (collect)
                    Grid.Bag.SetCollecting(!Grid.Bag.Collecting);
                if (bag)
                    Grid.Bag.SetVisible(!Grid.Bag.Visible);
                if (Drag.EscapePressed)
                {
                    if (Grid.Bag.Visible)
                        Grid.Bag.SetVisible(false);
                    else if (Grid.Open >= 0)
                        Grid.Toggle(Grid.Open);
                }
                if (Drag.Pressed)
                    Press(Drag.Point);
            }
            if (Drag.Active)
            {
                DragItem(rotate);
            }
            Render(false);
        }

        GUIStyle label;

        void OnGUI()
        {
            if (Grid == null || Event.current.type != EventType.Repaint)
                return;
            Rect r = roomCamera.pixelRect;
            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(r.x, Screen.height - r.yMax), Quaternion.identity, new Vector3(r.width / 1280, r.height / 720, 1));
            label ??= new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter };
            void Text(Rect area, string text)
            {
                GUI.color = new Color(.11f, .1f, .15f, .91f);
                GUI.DrawTexture(area, Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(area, text, label);
            }
            if (ShowGroupScore)
                Text(new Rect(22, 24, 189, 34), "Bốn Mùa   ·   " + Grid.Seasons() + " / 4");
            Text(new Rect(ShowGroupScore ? 1000 : 472, ShowGroupScore ? 24 : 16, 258, 34),
                (Grid.Bag.Collecting ? "G  Dừng gom" : "G  Gom đồ") + "     B  Giỏ   " + Grid.Bag.Count + "/6");
            if (Grid.Bag.Visible)
                for (int k = 0; k < Grid.Bag.Capacity; k++)
                {
                    Rect slot = new Rect(24, 90 + 90 * k, 98, 86);
                    Text(slot, "");
                    int i = Grid.Index(Grid.Bag[k]);
                    if (i < 0 || Drag.Moving && Drag.Item == i)
                        continue;
                    var texture = art[Grid.Items[i].SpriteName(Grid.ids[i])].texture;
                    float scale = Math.Min(1, 74f / Math.Max(texture.width, texture.height));
                    Vector2 size = new Vector2(texture.width, texture.height) * scale;
                    GUI.DrawTexture(new Rect(slot.center - size / 2, size), texture);
                }
            string detail = Time.unscaledTime < until ? message : Drag.Moving && Grid.Book(Drag.Item) ?
                "Chuột phải để xoay    ·    Esc để hủy" : null;
            string hint = Drag.Caption(detail) ?? (Grid.Open >= 0 ? "Nhấn tay nắm để đóng ngăn" : "Kéo bằng chuột trái    ·    Nhấn tay nắm để mở ngăn");
            Text(new Rect(300, 670, 680, 34), hint);
            GUI.matrix = old;
        }
    }
}
