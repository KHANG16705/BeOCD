// Kéo, đẩy và cập nhật vị trí kệ bàn phím.
using UnityEngine;

namespace BeOCD.WarmOak
{
    public sealed partial class WarmOakDemo
    {
        private void SetSlide(float travel)
        {
            slideProgress = Mathf.Clamp(travel, 0, Retracted);
            int step = 2 * Mathf.RoundToInt(slideProgress / 2);
            if (step == TraySlide)
                return;
            TraySlide = step;
            details.SlideTray(step);
            foreach (var d in Movable)
            {
                if (grid.surfaces[d.zone].id == "Tray" && d != held)
                    Restore(d);
            }
        }

        private void ToggleTray()
        {
            if (trayGoal == 0)
            {
                trayGoal = Retracted;
                tips.Dismiss("bed_tray");
            }
            else if (CanOpen(-1))
                trayGoal = 0;
        }

        private void Pull(Vector2Int px, bool down)
        {
            Vector2Int delta = px - Pixel(press);
            float move = (delta.x + delta.y * .5f) / 1.25f;
            trayMoved |= Mathf.Abs(move) > 2;
            if (trayMoved && (move <= 0 || CanOpen(-1)))
                SetSlide(oldSlide - move);
            if (down)
                return;
            pulling = false;
            if (trayMoved)
            {
                trayGoal = TraySlide < Retracted / 2 ? 0 : Retracted;
                if (trayGoal == Retracted)
                    tips.Dismiss("bed_tray");
            }
            else
                ToggleTray();
        }
    }
}
