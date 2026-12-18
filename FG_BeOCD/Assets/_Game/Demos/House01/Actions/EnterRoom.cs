// Chuyển lời thoại, vào phòng và quay lại sảnh.
using Newtonsoft.Json.Linq;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Advance()
        {
            line++;
            if (State == Phase.Intro && line >= ((JArray)script["opening"]).Count)
                Set(Phase.Hall);
            else if (State == Phase.Speech && line >= ((JArray)script["rooms"][roomID[index]]["lines"]).Count)
                Set(Phase.Release);
            else if (State == Phase.Outro && line >= ((JArray)script["closing"]).Count)
                Set(Phase.Exit);
            timer = 0;
        }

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
