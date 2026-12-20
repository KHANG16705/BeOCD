// Vẽ chân dung, tên người nói, nội dung và nút tiếp tục.
using UnityEngine;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        void Dialogue()
        {
            bool room = State == Phase.Speech;
            var lines = room ? script["rooms"][roomID[index]]["lines"] : State == Phase.Intro ? script["opening"] : Closing;
            var row = lines[line];
            string actor = (string)row[0];
            string face = (string)row[1];
            string who = actor == "$" ? Player : actor;
            string value = (string)row[2];
            string cue = State == Phase.Outro ? (string)row[3] : null;
            if (value == "$clue") value = (string)LetterData(missing)["caught"];
            string more = line < ((Newtonsoft.Json.Linq.JArray)lines).Count - 1 ? "Tiếp  ›" :
                room ? "Dọn thôi" : State == Phase.Intro ? "Vào nhà" : "Rời đi";
            ui.Card(new Rect(152, 19, 976, 135), Border, Dark);
            ui.Card(new Rect(156, 23, 968, 125), Paper, 0xd4914e);
            ui.Card(new Rect(172, 30, 101, 109), 0xf2bd79, Border);
            Pic(who + "_" + face, new Rect(174, 33, 96, 102));
            if (cue == "angry") Anger(185, 38);
            if (cue == "wink") Wink();
            ui.Fill(new Rect(293, 36, actor == "$" ? 159 : 84, 30), cue == "angry" ? 0x9f3928 : 0x345e53);
            ui.Label(new Rect(293, 36, actor == "$" ? 159 : 84, 30), who + (actor == "$" ? "  ·  BeOCD" : ""), 17, Paper);
            ui.Label(new Rect(293, 66, 692, 74), value, 18, Dark, true);
            ui.Card(new Rect(995, 57, 114, 48), Honey, Border);
            ui.Label(new Rect(995, 57, 114, 48), more, 17, Dark);
        }
    }
}
