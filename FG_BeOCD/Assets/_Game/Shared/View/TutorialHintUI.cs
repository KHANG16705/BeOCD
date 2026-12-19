// Gợi ý phím bấm & hướng dẫn ngữ cảnh mờ bán trong suốt, hiện 1 lần rồi tự mờ tắt.
using System.Collections.Generic;
using UnityEngine;

namespace BeOCD
{
    public readonly struct KeyHint
    {
        public readonly string[] keys;
        public readonly string label;
        public readonly bool orKeys;

        public KeyHint(string label)
        {
            keys = null;
            this.label = label;
            orKeys = false;
        }

        public KeyHint(string key, string label)
        {
            keys = string.IsNullOrEmpty(key) ? null : new[] { key };
            this.label = label;
            orKeys = false;
        }

        public KeyHint(string[] keys, string label, bool orKeys = false)
        {
            this.keys = keys;
            this.label = label;
            this.orKeys = orKeys;
        }
    }

    public sealed class TutorialHintUI
    {
        const float FadeIn = 0.14f;
        const float FadeOut = 0.75f;
        const int KeyFontSize = 13;
        const int LabelFontSize = 14;
        const float KeyHeight = 25f;
        const float KeyGap = 4f;
        const float OrGap = 14f;
        const float KeyLabelGap = 8f;
        const float GroupGap = 24f;
        const float PadX = 18f;

        readonly HashSet<string> seen = new HashSet<string>();
        KeyHint[] current;
        string currentId;
        float startTime;
        float hold;
        bool active;

        public bool Active => active && Alpha() > 0.005f;

        public void Reset()
        {
            seen.Clear();
            Dismiss();
        }

        public void Dismiss()
        {
            active = false;
            current = null;
            currentId = null;
        }

        public void Dismiss(string id)
        {
            if (active && currentId == id)
                Dismiss();
        }

        public bool ShowOnce(string id, float holdSeconds, params KeyHint[] items)
        {
            if (string.IsNullOrEmpty(id) || items == null || items.Length == 0 || !seen.Add(id))
                return false;
            currentId = id;
            current = items;
            hold = Mathf.Max(0.5f, holdSeconds);
            startTime = Time.unscaledTime;
            active = true;
            return true;
        }

        public bool Tick()
        {
            if (!active)
                return false;
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed >= FadeIn + hold + FadeOut)
            {
                Dismiss();
                return true;
            }
            return elapsed <= FadeIn + 0.06f || elapsed >= FadeIn + hold - 0.06f;
        }

        float Alpha()
        {
            if (!active || current == null)
                return 0f;
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed < 0f)
                return 0f;
            if (elapsed < FadeIn)
                return Mathf.SmoothStep(0.55f, 1f, elapsed / FadeIn);
            if (elapsed < FadeIn + hold)
                return 1f;
            float outT = (elapsed - FadeIn - hold) / FadeOut;
            if (outT >= 1f)
            {
                Dismiss();
                return 0f;
            }
            return 1f - Mathf.SmoothStep(0f, 1f, outT);
        }

        static float MeasureText(string s, int fontSize)
        {
            if (string.IsNullOrEmpty(s))
                return 0f;
            float units = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == ' ')
                    units += 0.36f;
                else if (c == 'i' || c == 'l' || c == 't' || c == 'f' || c == 'r' || c == 'j' || c == 'I' || c == '1' || c == '.' || c == ',' || c == '·' || c == '/')
                    units += 0.42f;
                else if (c == 'm' || c == 'w' || c == 'M' || c == 'W')
                    units += 0.84f;
                else if (char.IsUpper(c))
                    units += 0.70f;
                else
                    units += 0.58f;
            }
            return Mathf.Ceil(units * fontSize);
        }

        static float KeyWidth(string key) => Mathf.Max(26f, MeasureText(key, KeyFontSize) + 14f);

        static float GroupWidth(KeyHint item)
        {
            float w = 0f;
            if (item.keys != null && item.keys.Length > 0)
            {
                for (int k = 0; k < item.keys.Length; k++)
                {
                    if (k > 0)
                        w += item.orKeys ? OrGap : KeyGap;
                    w += KeyWidth(item.keys[k]);
                }
                if (!string.IsNullOrEmpty(item.label))
                    w += KeyLabelGap;
            }
            if (!string.IsNullOrEmpty(item.label))
                w += MeasureText(item.label, LabelFontSize) + 4f;
            return w;
        }

        public void Draw(RoomCanvas ui, float y = 620f, float height = 44f, float centerX = 640f)
        {
            if (ui == null)
                return;
            float a = Alpha();
            if (a <= 0.005f)
                return;

            float content = 0f;
            for (int i = 0; i < current.Length; i++)
            {
                if (i > 0)
                    content += GroupGap;
                content += GroupWidth(current[i]);
            }
            float width = Mathf.Min(900f, content + PadX * 2f);
            float x = Mathf.Round(centerX - width * 0.5f);
            float top = Mathf.Round(y);

            // Nền mờ bán trong suốt theo tông ấm của game
            ui.Fill(new Rect(x, top + 3f, width, height), 0x0c0810, a * 0.36f);
            ui.Fill(new Rect(x, top, width, height), 0xffd391, a * 0.42f);
            ui.Fill(new Rect(x + 1.5f, top + 1.5f, width - 3f, height - 3f), 0x1c1624, a * 0.72f);
            ui.Fill(new Rect(x + 3f, top + 2f, width - 6f, 2f), 0xfff3dc, a * 0.14f);

            float cx = x + (width - content) * 0.5f;
            float keyTop = top + Mathf.Round((height - KeyHeight) * 0.5f) - 1f;

            for (int i = 0; i < current.Length; i++)
            {
                if (i > 0)
                {
                    ui.Label(new Rect(cx, top, GroupGap, height), "·", 16, 0xffcb76, alpha: a * 0.65f);
                    cx += GroupGap;
                }
                var item = current[i];
                if (item.keys != null && item.keys.Length > 0)
                {
                    for (int k = 0; k < item.keys.Length; k++)
                    {
                        if (k > 0)
                        {
                            if (item.orKeys)
                            {
                                ui.Label(new Rect(cx, top, OrGap, height), "/", 13, 0xffd391, alpha: a * 0.75f);
                                cx += OrGap;
                            }
                            else
                            {
                                cx += KeyGap;
                            }
                        }
                        float kw = KeyWidth(item.keys[k]);
                        ui.Fill(new Rect(cx, keyTop + 2f, kw, KeyHeight), 0x0a070e, a * 0.72f);
                        ui.Fill(new Rect(cx, keyTop, kw, KeyHeight - 1f), 0xffcf82, a * 0.85f);
                        ui.Fill(new Rect(cx + 1.5f, keyTop + 1.5f, kw - 3f, KeyHeight - 4f), 0x342a3d, a * 0.88f);
                        ui.Fill(new Rect(cx + 2.5f, keyTop + 2f, kw - 5f, 1.5f), 0xfff3dc, a * 0.18f);
                        ui.Label(new Rect(cx, keyTop - 1f, kw, KeyHeight - 1f), item.keys[k], KeyFontSize, 0xffe4ad, alpha: a * 0.98f);
                        cx += kw;
                    }
                    if (!string.IsNullOrEmpty(item.label))
                        cx += KeyLabelGap;
                }
                if (!string.IsNullOrEmpty(item.label))
                {
                    float lw = MeasureText(item.label, LabelFontSize) + 4f;
                    ui.Label(new Rect(cx, top, lw, height), item.label, LabelFontSize, 0xfff4e2, alpha: a * 0.94f);
                    cx += lw;
                }
            }
        }
    }
}
