// Hiệu ứng viền sáng và ánh vàng nhẹ dùng chung khi di chuột qua cửa tủ, ngăn kéo ở cả 4 phòng.
using UnityEngine;
using P = UnityEngine.Vector2Int;

namespace BeOCD
{
    public static class CabinetHoverUI
    {
        public const int BorderColor = 0xffd391;
        public const int GlowColor = 0xffe9b5;
        const float GlowAlpha = 0.16f;
        const float BorderAlpha = 0.95f;

        // Mặt đứng theo phối cảnh 2:1 (slope = +0.5f hướng xuống-phải như Bếp/Tắm, -0.5f hướng lên-phải như Khách/Ngủ).
        public static void DrawFace(RoomCanvas ui, float left, float top, float width, float height, float slope = 0.5f)
        {
            if (ui == null || width < 4f || height < 4f)
                return;
            int w = Mathf.RoundToInt(width);
            float innerH = Mathf.Max(0f, height - 4f);
            for (int dx = 0; dx < w; dx += 2)
            {
                float seg = Mathf.Min(2f, width - dx);
                float sx = left + dx;
                float sy = top + dx * slope;
                if (innerH > 0f)
                    ui.Fill(new Rect(sx, sy + 2f, seg, innerH), GlowColor, GlowAlpha);
                ui.Fill(new Rect(sx, sy, seg, 2f), BorderColor, BorderAlpha);
                ui.Fill(new Rect(sx, sy + height - 2f, seg, 2f), BorderColor, BorderAlpha);
            }
            ui.Fill(new Rect(left, top, 2f, height), BorderColor, BorderAlpha);
            ui.Fill(new Rect(left + width - 2f, top + (width - 2f) * slope, 2f, height), BorderColor, BorderAlpha);
        }

        public static void DrawCentered(RoomCanvas ui, P center, int halfWidth, int halfHeight, float slope = 0.5f)
        {
            DrawFace(ui, center.x - halfWidth, center.y - halfWidth * slope - halfHeight, halfWidth * 2, halfHeight * 2, slope);
        }

        // Mặt nằm ngang theo trục 2:1 (side = x - 2y, sum = x + 2y), dùng cho khay trượt bàn phím.
        public static void DrawFlat(RoomCanvas ui, int sideMin, int sideMax, int sumMin, int sumMax)
        {
            if (ui == null || sideMax <= sideMin || sumMax <= sumMin)
                return;
            int xMin = (sideMin + sumMin) / 2;
            int xMax = (sideMax + sumMax) / 2;
            for (int x = xMin; x <= xMax; x += 2)
            {
                float y0 = Mathf.Max(x - sideMax, sumMin - x) * 0.5f;
                float y1 = Mathf.Min(x - sideMin, sumMax - x) * 0.5f;
                float h = y1 - y0;
                if (h < 2f)
                    continue;
                if (h > 4f)
                    ui.Fill(new Rect(x, y0 + 2f, 2f, h - 4f), GlowColor, GlowAlpha);
                ui.Fill(new Rect(x, y0, 2f, 2f), BorderColor, BorderAlpha);
                ui.Fill(new Rect(x, y1 - 2f, 2f, 2f), BorderColor, BorderAlpha);
            }
        }
    }
}
