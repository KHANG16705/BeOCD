// Màu làm sáng khi rê chuột và thẻ xem trước món đồ dùng chung cho cả bốn phòng.
using UnityEngine;

namespace BeOCD
{
    public static class ItemGuideUI
    {
        public static readonly Color HoverTint = new Color(1f, 0.94f, 0.6f, 1f);
        public static readonly Rect FullCard = new Rect(40, 234, 204, 212);
        public static readonly Rect CompactCard = new Rect(1062, 514, 208, 78);

        const int CardBg = 0x34333e, CardBorder = 0x766353, ArtBg = 0x39504d, Light = 0xffd391, Good = 0xb5dfa6;

        public static void Draw(RoomCanvas ui, Sprite sprite, string label, string suggestion, bool compact = false)
        {
            if (ui == null || !sprite)
                return;
            var card = compact ? CompactCard : FullCard;
            ui.Card(card, CardBg, CardBorder);
            var art = compact ? new Rect(card.x + 6, card.y + 6, 58, 66) : new Rect(card.x + 8, card.y + 8, 188, 128);
            ui.Fill(art, ArtBg);
            float sw = sprite.rect.width, sh = sprite.rect.height;
            float scale = Mathf.Min(4f, (art.width - 10) / sw, (art.height - 10) / sh);
            int w = Mathf.RoundToInt(sw * scale), h = Mathf.RoundToInt(sh * scale);
            ui.Image(new Rect(art.center.x - w / 2, art.center.y - h / 2, w, h), sprite);
            float x = compact ? art.xMax + 4 : card.x + 6;
            float width = card.xMax - x - (compact ? 4 : 6);
            float y = compact ? card.y + 6 : art.yMax + 6;
            if (!string.IsNullOrEmpty(label))
                ui.Label(new Rect(x, y, width, compact ? 38 : 32), label, compact ? 14 : 18, Light, fit: true);
            if (!string.IsNullOrEmpty(suggestion))
                ui.Label(new Rect(x, y + (compact ? 38 : 32), width, compact ? 28 : 26), suggestion, compact ? 12 : 13, Good, fit: true);
        }
    }
}
