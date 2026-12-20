// Đọc phím, chuột và xử lý lệnh trong sảnh.
using UnityEngine.InputSystem;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void InputFrame()
        {
            var device = Mouse.current;
            var kb = Keyboard.current;
            bool Press(Key k) => kb != null && kb[k].isPressed;
            V screen = device != null ? device.position.ReadValue() : new V(-1, -1);
            var r = ActiveCamera.pixelRect;
            mouse = new V((screen.x - r.x) * 1280 / r.width, (r.yMax - screen.y) * 720 / r.height);
            held = device != null && device.leftButton.isPressed;
            clicked = held && !wasHeld && r.Contains(screen);
            wasHeld = held;
            bool esc = Press(Key.Escape), advance = Press(Key.Space) || Press(Key.Enter), use = Press(Key.E);
            escape = esc && !wasEscape;
            next = advance && !wasNext;
            interact = use && !wasInteract;
            wasEscape = esc;
            wasNext = advance;
            wasInteract = use;
            bool f7 = Press(Key.F7), f8 = Press(Key.F8);
            if (f7 && !musicHeld) ToggleAudio(true);
            if (f8 && !effectsHeld) ToggleAudio(false);
            musicHeld = f7;
            effectsHeld = f8;
        }

        void Command(string id)
        {
            if (id == "music" || id == "effects")
            {
                ToggleAudio(id == "music");
                return;
            }
            if (State != Phase.Hall) PlayCue("Tap", .32f);
            switch (id)
            {
                case "play":
                    Set(Phase.Order);
                    break;
                case "guide":
                    Set(Phase.Guide);
                    break;
                case "order":
                    choice = Player;
                    Set(Phase.Choose);
                    break;
                case "An":
                case "Nhi":
                    choice = id;
                    break;
                case "start":
                    ItemGuideUI.ClearGlowCache();
                    for (int i = 0; i < 4; i++)
                    {
                        if (visits[i] != null)
                        {
                            Destroy(visits[i].root);
                            visits[i] = null;
                        }
                    }
                    Position = new V(65, 253);
                    direction = 0;
                    line = 0;
                    Floor = 0;
                    allDone = hintUntil = toastUntil = roomHintUntil = 0;
                    offered = false;
                    missing = -1;
                    Player = choice;
                    started = true;
                    route.Clear();
                    queued = -1;
                    hallTips.Reset();
                    Set(Phase.Intro);
                    break;
                case "menu":
                    route.Clear();
                    queued = -1;
                    Set(Phase.Menu);
                    break;
                case "resume":
                    Set(Phase.Hall);
                    break;
                case "back":
                    if (!Current.Busy)
                        LeaveRoom();
                    break;
                case "letter":
                    OpenLetter();
                    break;
                case "hint":
                    RevealClue();
                    break;
                case "room_hint":
                    ToggleRoomHint();
                    break;
                case "review":
                    OpenReview();
                    break;
                case "continue":
                    ClosePanel();
                    break;
                case "deliver":
                    Deliver();
                    break;
                case "stairs":
                    Go(StairTarget);
                    break;
                default:
                    Go(System.Array.IndexOf(roomID, id));
                    break;
            }
        }
    }
}
