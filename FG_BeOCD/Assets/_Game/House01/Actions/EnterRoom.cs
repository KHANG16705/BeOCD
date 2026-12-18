// Vào phòng và trở ra sảnh, giữ trạng thái của từng phòng trong lượt chơi.
namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void EnterRoom(int id)
        {
            index = id;
            queued = -1;
            line = 0;
            hallCamera.gameObject.SetActive(false);
            bool first = visits[id] == null;
            if (first)
                visits[id] = new HouseVisit(rooms[id]);
            else
                Current.root.SetActive(true);
            Set(first ? Phase.Speech : Phase.Release);
        }

        void LeaveRoom()
        {
            Current.Scan();
            Current.driver.enabled = false;
            Current.root.SetActive(false);
            Position = spawn[index];
            direction = index % 2;
            index = -1;
            hallCamera.gameObject.SetActive(true);
            if (Completed == 4)
            {
                Floor = 0;
                line = 0;
                Set(Phase.Outro);
            }
            else
                Set(Phase.Hall);
        }
    }
}
