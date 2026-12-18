// Chuẩn bị hình của món đồ và hiện tên khi tương tác.
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private void OnEnable()
        {
            foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            {
                if (r.sprite)
                    BindTexture(r);
            }
        }

        private static void BindTexture(SpriteRenderer r)
        {
            var properties = new MaterialPropertyBlock();
            r.GetPropertyBlock(properties);
            properties.SetTexture("_MainTex", r.sprite.texture);
            r.SetPropertyBlock(properties);
        }

        internal SpriteRenderer NewSprite(string label, Sprite sprite, int order)
        {
            var r = new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(transform, false);
            r.sharedMaterial = preview.sharedMaterial;
            r.sprite = sprite;
            r.sortingOrder = order;
            BindTexture(r);
            return r;
        }

        private void OnGUI()
        {
            if (!Application.IsPlaying(gameObject))
                return;
            if (held == null || HoverZone < 0)
            {
                string text = rack?.Caption ?? drag?.Caption(Time.unscaledTime < until ? message : null);
                if (!string.IsNullOrEmpty(text))
                    GUI.Box(new Rect(Screen.width / 2 - 210, Screen.height - 44, 420, 32), text);
                return;
            }
            caption ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter };
            caption.fontSize = Mathf.Clamp(Screen.height / 48, 12, 22);
            string hint = hoverDrawer >= 0 ? "Giữ để mở ngăn" : Verdict switch
            {
                WarmOakGrid.Result.Ready => grid.surfaces[HoverZone].label,
                WarmOakGrid.Result.Locked => "Mở hết cửa tủ trước (T)",
                WarmOakGrid.Result.WrongSurface => "Chọn bề mặt khác",
                WarmOakGrid.Result.Occupied => "Vướng đồ khác",
                _ => "Không đủ chỗ"
            };
            float width = Mathf.Min(Screen.width - 12, caption.fontSize * 33);
            GUI.Box(new Rect((Screen.width - width) / 2, Screen.height - caption.fontSize * 2.8f, width, caption.fontSize * 2.2f),
                drag.Caption(hint), caption);
        }
    }
}
