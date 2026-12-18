// Tìm chỗ trống trong khay, kiểm tra hàng kệ và đồ trong tủ.

namespace BeOCD.BathV3
{
    public sealed partial class BathGrid
    {
        public static int Level(int r) => r == 1 ? 260 : r == 3 ? 239 : 413;
        public static int TrayX(int k) => 365 + 110 * k;

        public int Occupant(int k)
        {
            for (int j = 0; j < Count; j++)
            {
                if (row[j] == 0 && slot[j] == k)
                    return j;
            }
            return -1;
        }

        public int Free()
        {
            for (int k = 0; k < 6; k++)
            {
                if (Occupant(k) < 0)
                    return k;
            }
            return -1;
        }

        public bool Collect(int i, int k = -1)
        {
            if (widths[i] == 0)
                return false;
            if (k < 0)
                k = Free();
            if (k < 0 || k >= 6)
                return false;
            int j = Occupant(k);
            if (j >= 0)
            {
                if (row[i] == 0)
                    slot[j] = slot[i];
                else if ((k = Free()) < 0)
                    return false;
            }
            row[i] = 0;
            slot[i] = k;
            return true;
        }

        public bool Correct(int i) => row[i] > 0 && (row[i] <= 2) == personal[i];

        public string ShelfError(int i, int r, int x)
        {
            int left = x - widths[i] / 2, right = left + widths[i];
            if (r < 1 || r > 4 || widths[i] == 0 || x % Step != 0 || left < 370 || right > 910 || heights[i] > (r == 3 ? 108 : 132))
                return "Vượt mép kệ";
            if (r == 3 && left < 688 && right > 600)
                return "Vướng ống thoát nước";
            for (int j = 0; j < Count; j++)
            {
                if (i == j || row[j] != r)
                    continue;
                int other = slot[j] - widths[j] / 2;
                if (left < other + widths[j] && right > other)
                    return "Vướng món khác";
            }
            return null;
        }
    }
}
