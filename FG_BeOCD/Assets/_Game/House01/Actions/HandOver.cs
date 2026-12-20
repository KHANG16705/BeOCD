using System.Collections.Generic;
using BeOCD.DragDrop;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BeOCD.House01
{
    public sealed partial class HouseDemo
    {
        // Thứ tự phát hiện của Minh khác thứ tự cửa phòng ở sảnh.
        static readonly int[] letterRooms = { 0, 2, 1 };
        int missing = -1;
        bool offered;
        float hintUntil, toastUntil, roomHintUntil;
        string toast;
        public bool RoomHintActive => Time.unscaledTime < roomHintUntil;
        public int Stamps => (HasStamp(0) ? 1 : 0) + (HasStamp(2) ? 1 : 0) + (HasStamp(1) ? 1 : 0);
        public int MissingRoom => missing;
        bool HasStamp(int id) => visits[id]?.Stamped == true;
        JToken LetterData(int id) => script["letters"][roomID[id]];
        JArray Closing => (JArray)script[missing < 0 ? "closing" : "caught"];

        int FirstMissing()
        {
            foreach (int id in letterRooms)
                if (!HasStamp(id)) return id;
            return -1;
        }

        string MissingNames()
        {
            var result = new List<string>();
            foreach (int id in letterRooms)
                if (!HasStamp(id)) result.Add(names[id]);
            return string.Join("  ·  ", result);
        }

        void UpdateLetters()
        {
            bool found = Current.LetterFound, stamp = Current.Stamped;
            Current.Scan();
            if (stamp != Current.Stamped || found != Current.LetterFound)
            {
                hintUntil = 0;
                if (Current.Stamped || !found)
                    PlayCue(Current.Stamped ? "Stamp" : "Letter", .27f);
                toast = Current.Stamped ? "Đã nhận dấu  ·  " + Stamps + "/3" :
                    stamp ? "Cần xếp lại  ·  " + Stamps + "/3" : "Có thư của Lan!";
                toastUntil = Time.unscaledTime + 2.4f;
            }
        }

        void OpenLetter()
        {
            if (State != Phase.Clean || Current.Busy || !Current.LetterFound) return;
            Current.LetterRead = true;
            Current.driver.enabled = false;
            hintUntil = toastUntil = roomHintUntil = 0;
            Set(Phase.Letter);
        }

        void ToggleRoomHint()
        {
            if (State != Phase.Clean || Current == null || Current.Done || Current.Busy) return;
            RoomDragInput.ConsumePress();
            roomHintUntil = Time.unscaledTime < roomHintUntil ? 0 : Time.unscaledTime + 5f;
        }

        void RevealClue()
        {
            if (State != Phase.Letter) return;
            hintUntil = Time.unscaledTime + 9f;
            ClosePanel();
        }

        void OpenReview()
        {
            if (Completed != 4 || (State != Phase.Clean && State != Phase.Hall)) return;
            if (Current != null) Current.driver.enabled = false;
            offered = true;
            roomHintUntil = 0;
            route.Clear();
            queued = -1;
            Set(Phase.Review);
        }

        void ClosePanel()
        {
            // Đợi nhả phím trước khi trả điều khiển cho phòng.
            Set(Current == null ? Phase.Hall : Phase.Release);
        }

        void Deliver()
        {
            if (State != Phase.Review) return;
            foreach (var visit in visits) visit?.Scan();
            if (Completed != 4) { ClosePanel(); return; }
            missing = FirstMissing();
            if (Current != null) LeaveRoom();
            Floor = 0;
            line = 0;
            Set(Phase.Outro);
        }
    }
}
