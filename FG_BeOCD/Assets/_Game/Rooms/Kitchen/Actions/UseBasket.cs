// Bật chế độ gom, mở giỏ và cất đồ vào giỏ.
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        void GatherMode()
        {
            Cancel();
            Bag.ToggleGather();
            if (Bag.Collecting)
                tips.ShowOnce("kitchen_gather", 3.6f,
                    new KeyHint("Bấm món", "Gom vào giỏ"),
                    new KeyHint("G", "Dừng"),
                    new KeyHint("Esc", "Đóng giỏ"));
            else
                tips.Dismiss("kitchen_gather");
        }

        void Store(int i, int k = -1)
        {
            if (!Portable(i))
            {
                Tell("Vật lớn, chỉ kéo trong phòng");
                return;
            }
            if (!Bag.TryStore(Grid.ids[i], k))
            {
                Tell("Giỏ đầy");
                return;
            }
            Grid.Commit(i, new Spot(Surface.Basket, 0, 0, 0));
            Bag.SetVisible(true);
            Selected = hover = -1;
            Tell(Grid.labels[i] + "   ·   Đã cho vào giỏ");
        }
    }
}
