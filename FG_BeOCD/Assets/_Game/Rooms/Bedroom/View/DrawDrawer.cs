// Vẽ lòng ngăn, vách ngăn, bóng tiếp xúc và mặt trước ngăn kéo.
using UnityEngine;

namespace BeOCD.WarmOak
{
    internal sealed partial class WarmOakDetails
    {
        // Coordinates along the two drawer axes are doubled. Two adjacent
        // values draw a continuous one-pixel trim on a 2:1 diagonal.
        static int OakDivider(int u, int v, int travel, int far, int depth)
        {
            int along = v + 2 * travel - 60;
            int across = u - (u < 76 ? 48 : 104);
            int color = far < 23 || v < 23 ? 0x80432d : 0xa45c38;
            if (far < 12 || v < 12 || u < 4 || v >= depth * 2 - 2)
                return color;
            if ((across >= -10 && across < 2) || (along >= 0 && along < 12))
                color = 0x673022;
            if ((across >= -7 && across < 0) || (along >= 2 && along < 8))
                color = 0x834128;
            if ((across >= 0 && across < 4) || (along >= -2 && along < 2))
                color = 0xcd834a;
            if ((across >= 2 && across < 4) || (along >= -2 && along < 0))
                color = 0xeeb26a;
            return color;
        }

        // Ground each item at the bottom of each opaque column. The moving
        // drawer masks these contact pixels, including behind the front edging.
        void Contact(int index, int travel, int X, int Y, int width, int depth)
        {
            foreach (var item in scene.drops)
            {
                if (item.inBasket || scene.grid.surfaces[item.zone].drawer != index || scene.IsHeld(item))
                    continue;
                int left = item.location.x - item.pivot.x - travel;
                int baseline = item.location.y + item.pivot.y - 1 - travel / 2;
                for (int x = 0; x < item.width; x++)
                {
                    int row = 0;
                    while (row * item.width < item.pixels.Length && item.pixels[row * item.width + x].a < 96)
                    {
                        row++;
                    }
                    if (row * item.width >= item.pixels.Length)
                        continue;
                    for (int n = 0; n < 3; n++)
                    {
                        int px = left + x + (n == 2 ? 1 : 0), py = baseline - row + n + 1;
                        int u = px - X - 2 * (py - Y), v = px - X + 2 * (py - Y);
                        if (u < 5 || u >= 2 * width - 15 || v < 16 || v >= 2 * depth - 3)
                            continue;
                        int along = v + 2 * travel;
                        if ((u >= 48 && u < 52) || (u >= 104 && u < 108) || (along >= 58 && along < 62))
                            continue;
                        inside.Put(px, py, n == 0 ? 0x4d2724 : n == 1 ? 0x673225 : 0x844429);
                    }
                }
            }
        }

        // The far wall stays put. The sides extend one pixel vertically for every two horizontally.
        public void Show(int index, int depth)
        {
            var d = scene.drawers[index];
            int X = d.corner.x, Y = d.corner.y, w = d.width, h = d.height;
            inside.Clear(X - 3, Y - 70);
            face.Clear(X - 3, Y - 70);
            for (int x = 0; x < w + depth; x++)
            {
                int top = (x < w ? -x : x - 2 * w) / 2;
                int rim = x < depth ? x / 2 : depth - x / 2;
                int bottom = rim + h;
                for (int y = top; y < bottom; y++)
                {
                    int u = x - 2 * y, v = x + 2 * y;
                    int col;
                    if (y >= rim)
                    {
                        if (x < depth)
                            col = y == rim || y == bottom - 1 ? 0x492628 :
                                y == rim + 1 ? 0xc87a45 : y == bottom - 3 ? 0x7e432d : 0x854731;
                        else
                        {
                            int a = x - depth, b = y - rim;
                            col = b == 0 || b == h - 1 || a == 0 || a == w - 1 ? 0x522927 :
                                b == 1 ? (d.wardrobe ? 0xd98d48 : 0xffcf82) : b >= h - 3 ? 0xa35935 :
                                d.wardrobe ? 0xb96d3d : 0xe29751;
                            int half = d.wardrobe ? 8 : 5;
                            if (Mathf.Abs(a - w / 2) <= half && b >= 6 && b <= 10)
                                col = b == 6 || b >= 9 || Mathf.Abs(a - w / 2) == half ? 0x522927 :
                                    b == 7 ? 0xffdf91 : 0xd89041;
                        }
                        face.Put(X + x, Y + y, col);
                    }
                    else
                    {
                        col = u >= 2 * w - 3 ? 0xf0ae66 : v < 4 ? 0x3f2225 :
                            v < 16 || u >= 2 * w - 17 ? 0x653324 :
                            v < 20 || u >= 2 * w - 21 ? 0x804229 :
                            u < 5 || v > depth * 2 - 6 ? 0xe7a55b : 0xb36c40;
                        if (d.wardrobe)
                        {
                            // The bottom is eight pixels below the rim. Project the
                            // divider tops and their side faces separately.
                            int far = 2 * w - u;
                            if (far >= 16 && v >= 16)
                                col = OakDivider(u, v, d.depth - depth, far, depth);
                            // The near side and front board cover the bases of their contents.
                            if (y >= rim - 2)
                            {
                                face.Put(X + x, Y + y, y == rim - 1 ? 0xf7b76c : 0x6a3523);
                                continue;
                            }
                        }
                        inside.Put(X + x, Y + y, col);
                    }
                }
            }
            if (d.wardrobe)
                Contact(index, d.depth - depth, X, Y, w, depth);
            // During travel only, clip the hidden part of the contents at the cabinet opening.
            // Fully open items are regular, individually pickable renderers.
            if (depth < d.depth)
            {
                foreach (var a in scene.drops)
                {
                    if (a.inBasket || scene.grid.surfaces[a.zone].drawer != index || scene.IsHeld(a))
                        continue;
                    var pos = a.location;
                    int dx = d.depth - depth, left = pos.x - a.pivot.x - dx, baseline = pos.y + a.pivot.y - dx / 2;
                    for (int i = 0; i < a.pixels.Length; i++)
                    {
                        var c = a.pixels[i];
                        if (c.a == 0)
                            continue;
                        int px = left + i % a.width, py = baseline - 1 - i / a.width;
                        if (px - X + 2 * (py - Y) >= 0)
                            inside.Put(px, py, c);
                    }
                }
            }
            inside.Apply();
            face.Apply();
        }
    }
}
