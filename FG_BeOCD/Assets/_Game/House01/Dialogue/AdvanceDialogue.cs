// Chuyển câu và kết thúc từng đoạn hội thoại của Nhà 01.
using Newtonsoft.Json.Linq;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void AdvanceDialogue()
        {
            PlayCue("Tap", .24f);
            line++;
            if (State == Phase.Intro && line >= ((JArray)script["opening"]).Count)
                Set(Phase.Hall);
            else if (State == Phase.Speech && line >= ((JArray)script["rooms"][roomID[index]]["lines"]).Count)
                Set(Phase.Release);
            else if (State == Phase.Outro && line >= Closing.Count)
                Set(Phase.Exit);
            timer = 0;
        }
    }
}
