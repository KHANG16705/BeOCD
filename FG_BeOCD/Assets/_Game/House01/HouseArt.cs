// Chuẩn bị hình ảnh và vẽ nhân vật khi người chơi bước vào phòng.
using UnityEngine;
using V = UnityEngine.Vector2;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        V frame, feet;
        Texture2D shadow;
        int actorHeight;
        static readonly Rect Full = new Rect(0, 0, 1, 1);
        static V Round(V p) => new V(Mathf.Round(p.x), Mathf.Round(p.y));

        void InitArt()
        {
            frame = HallMap.Pair(model["frame"]);
            feet = HallMap.Pair(model["feet"]);
            actorHeight = (int)model["height"];
            shadow = new Texture2D(40, 18, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < 18; y++)
            {
                for (int x = 0; x < 40; x++)
                {
                    shadow.SetPixel(x, y, Mathf.Pow((x - 19.5f) / 19, 2) + Mathf.Pow((y - 8.5f) / 8.5f, 2) <= 1 ?
                                        new Color32(64, 35, 48, 81) : Color.clear);
                }
            }
            shadow.Apply();
            InitMenuArt();
        }

        void OnDestroy()
        {
            ItemGuideUI.ClearGlowCache();
            DisposeMenuArt();
            if (shadow)
                Destroy(shadow);
            foreach (var v in visits)
            {
                if (v != null && v.root)
                    Destroy(v.root);
            }
        }

        static Color Tint(float alpha) => new Color(1, 1, 1, alpha);
        void Pic(string name, Rect area, float alpha = 1) => ui.Tile(area, textures[name], Full, Tint(alpha));

        void Stamp(string name, float dy = 0, float alpha = 1, float dx = 0)
        {
            Rect r = layers[name];
            r.x += dx;
            r.y += Mathf.Round(dy);
            Pic(name, r, alpha);
        }

        bool Hit(string name, V p)
        {
            Rect r = layers[name];
            if (!r.Contains(p))
                return false;
            return textures[name].GetPixel((int)(p.x - r.x), (int)r.height - 1 - (int)(p.y - r.y)).a > .5f;
        }

        void DrawRoom()
        {
            var data = script["rooms"][roomID[index]];
            V p = HallMap.Pair(data["entry"]);
            if (index == 2)
                Pic("Threshold", new Rect(p.x - 70, p.y - 38, 140, 92));
            if (State == Phase.Speech)
            {
                // Cover the legacy cabinet controls while the room is locked for dialogue.
                if (index == 1 || index == 3)
                {
                    ui.Fill(new Rect(0, 0, 1280, 55), 0x292731);
                    ui.Fill(new Rect(0, 600, 292, 120), 0x292731);
                    ui.Fill(new Rect(976, 600, 304, 120), 0x292731);
                    ui.Fill(new Rect(0, 672, 1280, 48), 0x292731);
                    if (index == 3)
                        ui.Fill(new Rect(292, 572, 684, 148), 0x292731);
                }
                Person(p, index == 0 ? 1 : 0, false, (float)data["entryScale"]);
                if (index == 3)
                {
                    // Replay just the near lip and tap from the live bathroom foreground.
                    var tub = Current.root.GetComponentInChildren<BathV3.BathroomV3>().tub.texture;
                    var clip = new Rect(437, 347, 110, 83);
                    var uv = new Rect(clip.x / 1280, 1 - (clip.yMax + BathV3.BathroomV3.Shift) / 720, clip.width / 1280, clip.height / 720);
                    ui.Tile(clip, tub, uv, Color.white);
                }
                Dialogue();
            }
            else if (State == Phase.Clean)
                RoomBar();
        }
    }
}
