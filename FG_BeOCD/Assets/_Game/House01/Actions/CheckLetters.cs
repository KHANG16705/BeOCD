// Mỗi HouseVisit giữ duy nhất một lời nhắn. Chỉ chấm lại khi thao tác đã kết thúc.
using BeOCD.KitchenV3;
using BeOCD.LivingRoom;
using UnityEngine;
using KS = BeOCD.KitchenV3.Surface;
using LS = BeOCD.LivingRoom.Surface;

namespace BeOCD.House01
{
    public sealed partial class HouseVisit
    {
        public bool LetterFound { get; private set; }
        public bool LetterRead { get; set; }
        public bool Stamped { get; private set; }
        public int Progress { get; private set; }
        public readonly int[] cutlery = new int[4];
        static readonly string[] utensils = { "muỗng", "nĩa", "đũa", "dao" };
        static readonly string[] seasons = { "xuân", "hạ", "thu", "đông" };
        readonly int[] shelfMasks = new int[4];
        int reverseMatches, forwardMatches;
        public int Shirt(int slot) => bedroom.rack.ShirtAt(slot);

        void DiscoverLetter()
        {
            if (LetterFound || bath) return;
            if (living)
            {
                if (living.Drag.Active && living.Grid.Book(living.Drag.Item))
                    LetterFound = true;
                else if (living.Grid.Bag.Count > 0)
                    for (int i = 0; i < living.Grid.Items.Length; i++)
                        if (living.Grid.Book(i) && living.Grid.Items[i].surface == LS.Bag)
                            LetterFound = true;
            }
            else if (kitchen) LetterFound = kitchen.View == 4;
            else if (bedroom) LetterFound = bedroom.Open;
        }

        void ScoreLetter()
        {
            if (bath) return;
            if (living)
            {
                Progress = living.Grid.Seasons();
                Stamped = Progress == 4;
            }
            else if (bedroom)
            {
                reverseMatches = forwardMatches = 0;
                for (int slot = 0; slot < 8; slot++)
                {
                    if (Shirt(slot) == slot) forwardMatches++;
                    if (Shirt(slot) == 7 - slot) reverseMatches++;
                }
                Progress = Mathf.Max(forwardMatches, reverseMatches);
                Stamped = Progress == 8;
            }
            else if (kitchen)
            {
                System.Array.Clear(cutlery, 0, cutlery.Length);
                for (int i = 0; i < kitchen.Grid.current.Length; i++)
                {
                    KS target = kitchen.Grid.example[i].s;
                    if (target >= KS.Tray1 && target <= KS.Tray4 && kitchen.Grid.current[i].s == target)
                        cutlery[target - KS.Tray1]++;
                }
                Progress = cutlery[0] + cutlery[1] + cutlery[2] + cutlery[3];
                Stamped = cutlery[0] == 6 && cutlery[1] == 6 && cutlery[2] == 6 && cutlery[3] == 3;
            }
            LetterFound |= Stamped;
        }

        // Trả về tên món và điểm trên màn hình. Nếu món đang khuất, chỉ dẫn cách mở nơi chứa.
        public string FindClue(out Vector2 point) => FindClue(out point, out _);

        public string FindClue(out Vector2 point, out HintTarget target)
        {
            point = new Vector2(-1, -1);
            target = default;
            if (Stamped || bath) return "";
            if (bedroom)
            {
                if (!bedroom.Open) return "Nhấn T để mở hết tủ áo.";
                bool reverse = reverseMatches > forwardMatches;
                for (int i = 0; i < 8; i++)
                {
                    int id = reverse ? 7 - i : i;
                    if (Shirt(i) == id) continue;
                    int j = i + 1;
                    while (j < 8 && Shirt(j) != id) j++;
                    point = bedroom.rack.Hook(j);
                    var sr = bedroom.rack.ShirtRect(j);
                    target = new HintTarget(bedroom.rack.labels[id], HintKind.RoomItem, sr, sr, bedroom.rack.SlotSprite(j));
                    return bedroom.rack.labels[id] + "  ·  Kéo từ móc " + (j + 1) + " về móc " + (i + 1) + " (từ trái sang).";
                }
            }
            if (kitchen)
            {
                var g = kitchen.Grid;
                for (int i = 0; i < g.current.Length; i++)
                {
                    KS targetSurface = g.example[i].s, actual = g.current[i].s;
                    if (targetSurface < KS.Tray1 || targetSurface > KS.Tray4 || actual == targetSurface) continue;
                    string label = g.labels[i] + "  ›  Rãnh " + utensils[targetSurface - KS.Tray1];
                    if (actual == KS.Basket)
                    {
                        target = BasketTarget(g.labels[i], kitchen.Bag, g.ids[i]);
                        return label + "  ·  Lấy từ giỏ.";
                    }
                    if (kitchen.View != 0)
                    {
                        if (kitchen.View == 4 && actual >= KS.Tray1 && actual <= KS.Tray4)
                        {
                            var r4 = kitchen.Bounds(i);
                            if (r4.width > 0f && r4.height > 0f)
                            {
                                point = r4.center;
                                target = new HintTarget(g.labels[i], HintKind.RoomItem, r4, r4, null);
                            }
                            return label + "  ·  Chuyển sang rãnh đúng.";
                        }
                        var closeRect = kitchen.FocusCloseButton;
                        if (closeRect.width > 0f)
                            target = new HintTarget(g.labels[i], HintKind.ReturnToRoom, closeRect);
                        return label + "  ·  Đóng tủ để tìm món bên ngoài.";
                    }
                    var r = kitchen.Bounds(i);
                    if (r.width > 0f && r.height > 0f)
                    {
                        point = r.center;
                        target = new HintTarget(g.labels[i], HintKind.RoomItem, r, r, kitchen.props[i]);
                    }
                    return label + (actual == KS.BoxA || actual == KS.BoxB ? "  ·  Trong thùng." : "  ·  Mở khay dụng cụ ăn.");
                }
            }
            if (living)
            {
                var g = living.Grid;
                System.Array.Clear(shelfMasks, 0, 4);
                for (int i = 0; i < g.Items.Length; i++)
                {
                    if (!g.Book(i)) continue;
                    var at = g.Items[i].surface;
                    if (!LivingLayout.Shelf(at))
                    {
                        if (at == LS.Bag)
                        {
                            target = BasketTarget(g.labels[i], g.Bag, g.ids[i]);
                            return g.labels[i] + "  ·  Lấy từ giỏ và xếp vào kệ cùng mùa.";
                        }
                        if (LivingLayout.Drawer(at)) return g.labels[i] + "  ·  Tìm trong ngăn tủ TV.";
                        var b = living.VisibleProp(i) ? living.Bounds(i) : default;
                        var r = new Rect(b.x, b.y, b.width, b.height);
                        if (r.width > 0f && r.height > 0f)
                        {
                            point = r.center;
                            target = new HintTarget(g.labels[i], HintKind.RoomItem, r, r, living.SpriteOf(i), living.Flipped(i));
                        }
                        return g.labels[i] + "  ·  Đưa lên kệ cùng mùa.";
                    }
                    shelfMasks[at - LS.Bottom] |= 1 << g.Season(i);
                }
                for (int s = 0; s < 4; s++)
                {
                    int mask = shelfMasks[s];
                    if ((mask & (mask - 1)) == 0) continue;
                    // Gom một cuốn thuộc nhóm ít nhất trong ngăn lẫn, tránh phá bộ đã đúng.
                    int chosen = -1, best = 17;
                    for (int i = 0; i < g.Items.Length; i++)
                    {
                        if (g.Items[i].surface != LS.Bottom + s || !g.Book(i)) continue;
                        int count = 0;
                        for (int j = 0; j < g.Items.Length; j++)
                            if (g.Items[j].surface == g.Items[i].surface && g.Book(j) && g.Season(j) == g.Season(i)) count++;
                        if (count < best) { chosen = i; best = count; }
                    }
                    var b = living.VisibleProp(chosen) ? living.Bounds(chosen) : default;
                    var r = new Rect(b.x, b.y, b.width, b.height);
                    if (r.width > 0f && r.height > 0f)
                    {
                        point = r.center;
                        target = new HintTarget(g.labels[chosen], HintKind.RoomItem, r, r, living.SpriteOf(chosen), living.Flipped(chosen));
                    }
                    return "Kệ " + (s+1) + " từ dưới  ·  Chuyển " + g.labels[chosen] + " về nhóm mùa " + seasons[g.Season(chosen)] + ".";
                }
            }
            return "Xem lại các nhóm chưa đủ số lượng.";
        }
    }
}
