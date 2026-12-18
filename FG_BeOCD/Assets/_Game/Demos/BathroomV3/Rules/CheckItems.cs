// Kiểm tra giấy dự phòng, đồ còn trong giỏ và đồ đã cất đúng tủ.
using Zone = BeOCD.BathV2.BathGrid.Zone;

namespace BeOCD.BathV3
{
    public sealed partial class BathroomV3
    {
        void Inspect()
        {
            Checked = true;
            for (int i = 12; i <= 14; i++)
            {
                Zone z = Grid.spots[i].zone;
                if (z == Zone.Reserve || z == Zone.Paper || z == Zone.Tank)
                    continue;
                Switch(0);
                Notify("Đưa giấy dự phòng lên két hoặc vào tủ trên bồn cầu.", i);
                return;
            }
            for (int i = 0; i < N; i++)
            {
                if (Grid.row[i] > 0 && !Grid.Correct(i))
                {
                    Switch((Grid.row[i] + 1) / 2);
                    Notify("Sai tủ. Đưa món viền đỏ về khay rồi chuyển tủ.", i);
                    return;
                }
            }
            if (Bag.Count > 0)
            {
                Bag.SetVisible(true);
                Notify("Giỏ còn " + Bag.Count + " món. Kéo ra phòng hoặc cất vào tủ.");
                return;
            }
            for (int i = 0; i < N; i++)
            {
                if (close[i] && Grid.row[i] == Room)
                {
                    Switch(0);
                    Notify("Còn " + (28 - Sorted) + " món cần cất. Thử gom " + labels[i] + ".", i);
                    return;
                }
            }
            Notify("Đã cất đủ 28 món và giấy dự phòng. Giỏ trống!");
        }
    }
}
