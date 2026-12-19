// Đổi tọa độ lên màn hình, sắp thứ tự trước sau và vẽ phòng.
using UnityEngine;
using P = UnityEngine.Vector2Int;
using Zone = BeOCD.BathV3.BathGrid.Zone;
using Spot = BeOCD.BathV3.BathGrid.Spot;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        bool Projecting => Held >= 0 && moved && pending.row == Room;
        Spot Position(int i) => Projecting ? Grid.Follow(i, Held, pending.spot) : Grid.spots[i];

        int Depth(int i)
        {
            var p = Position(i);
            if (Projecting && (i == Held || BathGrid.Parent(p.zone) == Held))
                return i == Held ? 4000 : 4001;
            if (i == BathGrid.Mat)
                return 1;
            if (p.zone == Zone.Tray || p.zone == Zone.Seat)
                return 3000;
            if (p.zone == Zone.Rim || p.zone == Zone.Water)
                return 2000;
            return 100 + p.u + p.v + p.z;
        }

        Rect PropRect(int i, Spot p)
        {
            var xy = Grid.Pivot(i, p);
            var sprite = props[i];
            return new Rect(xy.x - Mathf.RoundToInt(sprite.pivot.x), xy.y - Shift + Mathf.RoundToInt(sprite.pivot.y) - sprite.texture.height,
                sprite.texture.width, sprite.texture.height);
        }

        Rect RollRect(Spot p, int n)
        {
            p.u += n * BathGrid.RollWidth;
            return PropRect(BathGrid.PaperRoll, p);
        }

        void DrawPaper(int i, Spot p, Color tint)
        {
            bool pack = BathGrid.Unfolded(i, p);
            int radius = pack ? 1 : 0;
            Rect bounds = default;
            for (int n = -radius; n <= radius; n++)
            {
                int id = pack ? BathGrid.PaperRoll : i;
                var r = pack ? RollRect(p, n) : PropRect(id, p);
                float x = r.center.x, y = r.yMax - props[id].pivot.y;
                canvas.Image(new Rect(x - 7, y - 1, 14, 5), null, new Color(.22f, .07f, .02f, .28f));
                canvas.Image(new Rect(x - 5, y + 2, 10, 2), null, new Color(.22f, .07f, .02f, .35f));
                canvas.Image(r, props[id], tint);
                bounds = n == -radius ? r : Rect.MinMaxRect(bounds.xMin, bounds.yMin, r.xMax, r.yMax);
            }
            Register(i, bounds);
        }

        void DrawRoom()
        {
            var layer = new Rect(0, -Shift, 1280, 720);
            canvas.Image(layer, back);
            var cabinet = Grid.paperOpen ? wallOpen : wall;
            var anchor = BathGrid.CabinetAnchor;
            canvas.Image(new Rect(anchor.x - Mathf.Round(cabinet.pivot.x),
                anchor.y - Shift + Mathf.Round(cabinet.pivot.y) - cabinet.texture.height,
                cabinet.texture.width, cabinet.texture.height), cabinet);
            order.Clear();
            for (int i = 0; i < N; i++)
            {
                if (i == Held && moved)
                {
                    if (Projecting)
                        order.Add(i);
                    continue;
                }
                if (Grid.row[i] == Room && (Grid.spots[i].zone != Zone.Reserve || Grid.paperOpen))
                    order.Add(i);
            }
            order.Sort((a, b) => Depth(a) == Depth(b) ? a.CompareTo(b) : Depth(a).CompareTo(Depth(b)));
            bool bath = false;
            foreach (int i in order)
            {
                if (!bath && Depth(i) > 1400)
                {
                    canvas.Image(layer, tub);
                    bath = true;
                }
                var p = Position(i);
                var r = PropRect(i, p);
                if (lit == i)
                    canvas.Card(r, 0x8f663b, Gold);
                if (Projecting && i == Held)
                {
                    var f = Grid.Foot(i, p);
                    int a = f.width / 2, b = f.height / 2;
                    var center = p.Pixel - new P(0, Shift);
                    int color = pending.error == null ? 0x52ffac : 0xff4b39;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int u = -a; u <= a; u += 2)
                        {
                            canvas.Fill(new Rect(center.x + u - b * s, center.y + (u + b * s) / 2, 3, 2), color);
                        }
                        for (int v = -b; v <= b; v += 2)
                        {
                            canvas.Fill(new Rect(center.x + a * s - v, center.y + (v + a * s) / 2, 3, 2), color);
                        }
                    }
                }
                var tint = Projecting && i == Held
                    ? (pending.error == null ? new Color(.65f, 1, .8f, .9f) : new Color(1, .45f, .4f, .9f))
                    : (hover == i && Held < 0 ? ItemGuideUI.HoverTint : Color.white);
                if (BathGrid.PaperShelf(p.zone))
                {
                    DrawPaper(i, p, tint);
                    continue;
                }
                canvas.Image(r, props[i], tint);
                Register(i, r);
            }
            if (!bath)
                canvas.Image(layer, tub);
            int highlight = Held >= 0 && moved ? (pending.row == ToMirror ? 1 : pending.row == ToVanity ? 2 : 0) : hotDoor;
            if (highlight > 0)
                DrawDoorHighlight(highlight);
            // Keep the locator visible even when the tub occludes the entire sprite.
            if (lit >= 0 && hits.TryGetValue(lit, out var mark))
            {
                foreach (int sign in new[] { -1, 1 })
                {
                    float x = sign < 0 ? mark.xMin - 2 : mark.xMax;
                    canvas.Fill(new Rect(x, mark.yMin, 2, mark.height), Gold);
                    canvas.Fill(new Rect(sign < 0 ? x : x - 3, mark.yMin - 2, 5, 2), Gold);
                    canvas.Fill(new Rect(sign < 0 ? x : x - 3, mark.yMax, 5, 2), Gold);
                }
            }
        }
    }
}
