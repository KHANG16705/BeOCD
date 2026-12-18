// Gom từng món, bật chế độ gom và mở giỏ.

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        void Collect(int i, int slot = -1)
        {
            if (!IsPortable(i))
            {
                Notify("Vật lớn, chỉ kéo trong phòng.");
                return;
            }
            if (!Bag.TryStore(ids[i], slot))
            {
                Notify("Giỏ đầy. Hãy cất bớt đồ.");
                return;
            }
            Grid.row[i] = 0;
            Bag.SetVisible(true);
            Selected = hover = -1;
            Notify(labels[i] + "   ·   Đã cho vào giỏ");
        }

        void ToggleCollect()
        {
            if (View != 0)
                Switch(0);
            Selected = hover = lit = -1;
            Message = null;
            Bag.SetCollecting(!Bag.Collecting);
        }

        void ToggleBag()
        {
            Selected = hover = lit = -1;
            Message = null;
            Bag.SetVisible(!Bag.Visible);
        }
    }
}
