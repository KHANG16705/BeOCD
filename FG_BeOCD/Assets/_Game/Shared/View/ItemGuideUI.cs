// Màu làm sáng khi rê chuột, thẻ xem trước và hiệu ứng chiếu sáng gợi ý dùng chung cho cả bốn phòng.
using System.Collections.Generic;
using UnityEngine;

namespace BeOCD
{
    public static class ItemGuideUI
    {
        public static readonly Color HoverTint = new Color(1f, 0.94f, 0.6f, 1f);
        public static readonly Rect FullCard = new Rect(40, 234, 204, 212);
        public static readonly Rect CompactCard = new Rect(1062, 514, 208, 78);

        const int CardBg = 0x34333e, CardBorder = 0x766353, ArtBg = 0x39504d, Light = 0xffd391, Good = 0xb5dfa6;
        const int GlowOuter = 0xffe28f, GlowInner = 0xfff5c8, CornerBright = 0xfff0b2, CornerShadow = 0x3a2824;

        readonly struct GlowPack
        {
            public readonly Texture2D outline;
            public readonly Texture2D fill;
            public readonly int width;
            public readonly int height;

            public GlowPack(Texture2D outline, Texture2D fill, int width, int height)
            {
                this.outline = outline;
                this.fill = fill;
                this.width = width;
                this.height = height;
            }
        }

        static readonly Dictionary<Sprite, GlowPack> glowCache = new Dictionary<Sprite, GlowPack>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ClearGlowCache()
        {
            foreach (var pair in glowCache)
            {
                ReleaseTexture(pair.Value.outline);
                ReleaseTexture(pair.Value.fill);
            }
            glowCache.Clear();
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        static void RegisterEditorCleanup()
        {
            UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnPlayModeChanged(UnityEditor.PlayModeStateChange state)
        {
            if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode)
                ClearGlowCache();
        }
#endif

        static void ReleaseTexture(Texture2D tex)
        {
            if (!tex)
                return;
            if (Application.isPlaying)
                Object.Destroy(tex);
            else
                Object.DestroyImmediate(tex);
        }

        static GlowPack GetGlowPack(Sprite sprite)
        {
            if (!sprite)
                return default;
            if (glowCache.TryGetValue(sprite, out var cached))
            {
                if (cached.width == 0 || (cached.outline && cached.fill))
                    return cached;
                ReleaseTexture(cached.outline);
                ReleaseTexture(cached.fill);
                glowCache.Remove(sprite);
            }
            var tex = sprite.texture;
            if (!tex || !tex.isReadable)
            {
                glowCache[sprite] = default;
                return default;
            }
            var r = sprite.rect;
            int rx = Mathf.RoundToInt(r.x), ry = Mathf.RoundToInt(r.y);
            int sw = Mathf.RoundToInt(r.width), sh = Mathf.RoundToInt(r.height);
            if (rx < 0 || ry < 0 || sw <= 0 || sh <= 0 || rx + sw > tex.width || ry + sh > tex.height)
            {
                glowCache[sprite] = default;
                return default;
            }
            Color[] src;
            try
            {
                src = tex.GetPixels(rx, ry, sw, sh);
            }
            catch
            {
                glowCache[sprite] = default;
                return default;
            }

            var solid = new bool[sw * sh];
            var fillPixels = new Color32[sw * sh];
            for (int k = 0; k < src.Length; k++)
            {
                bool opaque = src[k].a >= 0.25f;
                solid[k] = opaque;
                fillPixels[k] = opaque ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            }

            int ow = sw + 4, oh = sh + 4;
            var outPixels = new Color32[ow * oh];
            for (int oy = 0; oy < oh; oy++)
            {
                int sy = oy - 2;
                for (int ox = 0; ox < ow; ox++)
                {
                    int sx = ox - 2;
                    if (sx >= 0 && sx < sw && sy >= 0 && sy < sh && solid[sy * sw + sx])
                        continue;
                    int minD2 = 99;
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        int ny = sy + dy;
                        if (ny < 0 || ny >= sh)
                            continue;
                        int row = ny * sw;
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            int nx = sx + dx;
                            if (nx < 0 || nx >= sw || !solid[row + nx])
                                continue;
                            int d2 = dx * dx + dy * dy;
                            if (d2 < minD2)
                                minD2 = d2;
                        }
                    }
                    if (minD2 == 1)
                        outPixels[oy * ow + ox] = new Color32(255, 252, 224, 255);
                    else if (minD2 == 2)
                        outPixels[oy * ow + ox] = new Color32(255, 240, 174, 225);
                    else if (minD2 <= 5)
                        outPixels[oy * ow + ox] = new Color32(255, 218, 122, 120);
                }
            }

            var fillTex = new Texture2D(sw, sh, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            fillTex.SetPixels32(fillPixels);
            fillTex.Apply(false, true);

            var outTex = new Texture2D(ow, oh, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            outTex.SetPixels32(outPixels);
            outTex.Apply(false, true);

            var pack = new GlowPack(outTex, fillTex, sw, sh);
            glowCache[sprite] = pack;
            return pack;
        }

        static Rect Expand(Rect r, float pad) =>
            new Rect(r.x - pad, r.y - pad, r.width + pad * 2f, r.height + pad * 2f);

        static void DrawCorner(RoomCanvas ui, float cx, float cy, int dx, int dy, float arm, float alpha)
        {
            float hx = dx > 0 ? cx : cx - arm;
            float hy = dy > 0 ? cy : cy - 2f;
            float vx = dx > 0 ? cx : cx - 2f;
            float vy = dy > 0 ? cy : cy - arm;
            ui.Fill(new Rect(hx - 1f, hy - 1f, arm + 2f, 4f), CornerShadow, 0.6f * alpha);
            ui.Fill(new Rect(vx - 1f, vy - 1f, 4f, arm + 2f), CornerShadow, 0.6f * alpha);
            ui.Fill(new Rect(hx, hy, arm, 2f), CornerBright, alpha);
            ui.Fill(new Rect(vx, vy, 2f, arm), CornerBright, alpha);
        }

        public static void DrawSpotlight(RoomCanvas ui, Rect focusRect, Rect spriteRect, Sprite sprite, bool flipX, float time)
        {
            if (ui == null || focusRect.width <= 0f || focusRect.height <= 0f)
                return;
            float pulse = 0.5f + 0.5f * Mathf.Sin(time * 5.2f);
            float hw = Mathf.Max(26f, focusRect.width + 8f);
            float hh = Mathf.Max(26f, focusRect.height + 8f);
            var halo = new Rect(
                Mathf.Round(focusRect.center.x - hw * 0.5f),
                Mathf.Round(focusRect.center.y - hh * 0.5f),
                Mathf.Round(hw),
                Mathf.Round(hh));

            ui.Fill(Expand(halo, 3f), GlowOuter, 0.13f + 0.09f * pulse);
            ui.Fill(halo, GlowInner, 0.18f + 0.12f * pulse);

            if (sprite && spriteRect.width > 0f && spriteRect.height > 0f)
            {
                var pack = GetGlowPack(sprite);
                var glowUv = flipX ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f);
                if (pack.outline)
                {
                    float padX = pack.width > 0 ? spriteRect.width * 2f / pack.width : 2f;
                    float padY = pack.height > 0 ? spriteRect.height * 2f / pack.height : 2f;
                    var outRect = new Rect(spriteRect.x - padX, spriteRect.y - padY,
                        spriteRect.width + padX * 2f, spriteRect.height + padY * 2f);
                    ui.Tile(outRect, pack.outline, glowUv, new Color(1f, 0.96f, 0.74f, 0.82f + 0.18f * pulse));
                }
                var t = sprite.texture;
                if (t && t.width > 0 && t.height > 0)
                {
                    var s = sprite.rect;
                    var uv = flipX
                        ? new Rect((s.x + s.width) / t.width, s.y / t.height, -s.width / t.width, s.height / t.height)
                        : new Rect(s.x / t.width, s.y / t.height, s.width / t.width, s.height / t.height);
                    ui.Tile(spriteRect, t, uv, Color.white);
                }
                if (pack.fill)
                    ui.Tile(spriteRect, pack.fill, glowUv, new Color(1f, 0.98f, 0.85f, 0.26f + 0.20f * pulse));
            }

            float arm = Mathf.Clamp(Mathf.Round(Mathf.Min(halo.width, halo.height) * 0.28f), 5f, 10f);
            float alpha = 0.82f + 0.18f * pulse;
            DrawCorner(ui, halo.xMin - 1f, halo.yMin - 1f, 1, 1, arm, alpha);
            DrawCorner(ui, halo.xMax + 1f, halo.yMin - 1f, -1, 1, arm, alpha);
            DrawCorner(ui, halo.xMin - 1f, halo.yMax + 1f, 1, -1, arm, alpha);
            DrawCorner(ui, halo.xMax + 1f, halo.yMax + 1f, -1, -1, arm, alpha);
        }

        public static void DrawFramePulse(RoomCanvas ui, Rect rect, float time, int accent = Light)
        {
            if (ui == null || rect.width <= 0f || rect.height <= 0f)
                return;
            float pulse = 0.5f + 0.5f * Mathf.Sin(time * 5.2f);
            float borderAlpha = 0.78f + 0.22f * pulse;
            ui.Fill(Expand(rect, 3f), GlowOuter, 0.16f + 0.12f * pulse);
            ui.Fill(rect, GlowInner, 0.14f + 0.12f * pulse);
            ui.Fill(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, 2f), accent, borderAlpha);
            ui.Fill(new Rect(rect.x - 1f, rect.yMax - 1f, rect.width + 2f, 2f), accent, borderAlpha);
            ui.Fill(new Rect(rect.x - 1f, rect.y - 1f, 2f, rect.height + 2f), accent, borderAlpha);
            ui.Fill(new Rect(rect.xMax - 1f, rect.y - 1f, 2f, rect.height + 2f), accent, borderAlpha);
        }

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
