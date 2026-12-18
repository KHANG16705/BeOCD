// Chọn món dưới chuột, kể cả khi có nhiều món che nhau.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        bool Ink(Sprite s, Rect r, P p)
        {
            if (!r.Contains(p))
                return false;
            int w = s.texture.width, h = s.texture.height;
            int x = (int)((p.x - r.x + .5f) * w / r.width), y = h - 1 - (int)((p.y - r.y + .5f) * h / r.height);
            return x >= 0 && x < w && y >= 0 && y < h && pixels[s][y * w + x].a >= 64;
        }

        bool On(string key, P p)
        {
            int n = index[key];
            return Ink(tiles[n], tilesAt[n], p);
        }

        public int Pick(P p, bool behind = false)
        {
            int first = -1;
            for (int j = layers.Count - 1; j >= 0; j--)
            {
                var a = layers[j];
                if (!a.rect.Contains(p))
                    continue;
                if (!a.sprite)
                    return a.id;
                if (!Ink(a.sprite, a.rect, p))
                    continue;
                if (!behind)
                    return a.id;
                if (a.id >= 0)
                    first = a.id;
            }
            return first;
        }

        int NextItem(P p)
        {
            if ((lastPick - p).sqrMagnitude > 9 || lastItem < 0)
                return PickTool(p);
            bool next = false;
            for (int j = layers.Count - 1; j >= 0; j--)
            {
                var a = layers[j];
                if (!a.rect.Contains(p))
                    continue;
                if (!a.sprite)
                    break;
                if (a.id < 0 || !Ink(a.sprite, a.rect, p))
                    continue;
                if (next && a.id != lastItem)
                    return a.id;
                if (a.id == lastItem)
                    next = true;
            }
            return PickTool(p);
        }

        void Press(P p)
        {
            Message = null;
            cachedItem = -1;
            if (Gather.Contains(p))
            {
                GatherMode();
                return;
            }
            if (Basket.Contains(p))
            {
                BagMode();
                return;
            }
            if (Reset.Contains(p))
            {
                Cancel();
                Grid.Reset();
                Bag.Clear();
                Grid.Show(0);
                large = false;
                lastItem = -1;
                return;
            }
            if (FittedView && Enlarge.Contains(p))
            {
                large = !large;
                return;
            }
            if (Focus && (FittedView ? CloseFit : Exit).Contains(p))
            {
                Cancel();
                OpenDoor(0);
                return;
            }
            int item = NextItem(p);
            if ((item < 0 || Owner(Grid.current[item].s) > 0) && (pressedDoor = Door(p)) > 0)
                return;
            if (Selected >= 0 && item == Selected)
            {
                Cancel();
                return;
            }
            if (Selected >= 0 && !(Bag.Visible && Panel.Contains(p)))
            {
                drag.Place(Selected, p);
                return;
            }
            Selected = -1;
            if (item >= 0)
            {
                if (Grid.Covered(item))
                {
                    drag.Identify(item);
                    Tell("Nhấc món trên cùng trước");
                    return;
                }
                var source = Grid.current[item];
                drag.Begin(item, source.s == Surface.Basket || Owner(source.s) > 0 ? p : source.Pixel);
                BeginGrip(item);
                return;
            }
            if (View != 0 && !(Focus && (FittedView ? FitArea : Detail).Contains(p)) && !(Bag.Visible && Panel.Contains(p)))
                OpenDoor(0);
        }

        void TapItem(int i)
        {
            if (Grid.current[i].s == Surface.Basket)
                Selected = i;
            else if (Bag.Collecting || Owner(Grid.current[i].s) > 0)
                Store(i);
            else
            {
                lastItem = i;
                lastPick = press;
                Tell(Grid.labels[i] + "   ·   Kéo để di chuyển, bấm lại để chọn phía sau");
            }
        }

        // Nếu chỉ bấm thì xử lý tay nắm. Khi kéo qua ngưỡng, chuyển sang di chuyển đồ.
        private void UpdatePointer(bool down, bool pressed)
        {
            bool dirty = !Tracking && Focus && Time.unscaledTime - focusTime < .22f;
            if (Message != null && Time.unscaledTime > until)
            {
                Message = null;
                dirty = true;
            }
            if (!drag.Inside)
            {
                if (!down && pressedDoor != 0)
                {
                    Cancel();
                    dirty = true;
                }
                if (dirty)
                    Draw();
                return;
            }
            var p = drag.Point;
            bool changed = p != cursor, tracking = Tracking;
            int previous = View;
            if (pressed)
            {
                Press(p);
                hover = -1;
                dirty = true;
            }
            if (pressedDoor > 0)
            {
                if (drag.PassedThreshold)
                    pressedDoor = 0;
                else if (!down)
                {
                    int n = pressedDoor;
                    pressedDoor = 0;
                    if (n == View)
                    {
                        Cancel();
                        OpenDoor(0);
                    }
                    else
                        OpenDoor(n);
                    dirty = true;
                }
            }
            if (Held >= 0)
            {
                DragItem(down);
                dirty |= !tracking || !Tracking || previous != View;
            }
            else if (!pressed && p != cursor)
            {
                int i = PickTool(p);
                dirty = true;
                hover = i;
            }
            cursor = p;
            hotDoor = Tracking ? 0 : Held >= 0 || Pick(p) < 0 ? Door(p) : 0;
            if (dirty)
                Draw();
            if (Tracking && (changed || dirty || TurnFrameChanged))
                DragFeedback();
        }
    }
}
