using System.Collections.Generic;
using BeOCD.DragDrop;
using UnityEngine;

namespace BeOCD.House01
{
    // Âm thanh 2D đặt trên nhà để không bị ngắt khi camera sảnh tắt.
    public sealed partial class HouseDemo
    {
        const string AudioKey = "BeOCD.SoundEnabled";
        readonly Dictionary<string, AudioClip> sounds = new();
        AudioSource music, effects;
        float nextFoot;
        bool leftFoot;
        readonly HashSet<string> alternate = new();

        System.Action<string> roomCue;

        void InitAudio()
        {
            roomCue = PlayRoomCue;
            if (!FindAnyObjectByType<AudioListener>())
                gameObject.AddComponent<AudioListener>();
            music = gameObject.AddComponent<AudioSource>();
            effects = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = effects.playOnAwake = false;
            music.loop = true;
            music.volume = 0;
            // Giữ trạng thái tắt nếu bản cũ đã tắt cả hai kênh.
            int old = PlayerPrefs.GetInt("BeOCD.Music", 1) | PlayerPrefs.GetInt("BeOCD.Effects", 1);
            music.mute = effects.mute = !Application.isBatchMode && PlayerPrefs.GetInt(AudioKey, old) == 0;
            foreach (var clip in Resources.LoadAll<AudioClip>("HouseAudio"))
                sounds[clip.name] = clip;
            if (sounds.TryGetValue("Daylight", out var track))
            {
                music.clip = track;
                music.Play();
            }
            else Debug.LogWarning("Missing HouseAudio/Daylight");
        }

        void OnEnable()
        {
            if (music) music.UnPause();
            RoomDragInput.Picked += OnPicked;
            RoomDragInput.Dropped += OnDropped;
        }

        void OnDisable()
        {
            RoomDragInput.Picked -= OnPicked;
            RoomDragInput.Dropped -= OnDropped;
            if (effects) effects.Stop();
            if (music) music.Pause();
        }

        void OnPicked(string id) => PlayCue(ItemSound.Family(id) + "Lift", .245f);

        void OnDropped(string id, bool accepted)
        {
            if (!accepted)
            {
                PlayCue("Reject", .26f);
                return;
            }
            // Xen kẽ hai lần chạm để một chồng sách hoặc bát không nghe y hệt nhau.
            var family = ItemSound.Family(id);
            bool second = !alternate.Add(family);
            if (second) alternate.Remove(family);
            PlayCue(family + (second ? "Set" : "Place"), .395f);
        }

        void PlayCue(string name, float level = .37f)
        {
            if (!effects || effects.mute) return;
            if (sounds.TryGetValue(name, out var clip))
                effects.PlayOneShot(clip, level);
        }

        void ToggleAudio()
        {
            music.mute = effects.mute = !music.mute;
            if (!Application.isBatchMode)
            {
                PlayerPrefs.SetInt(AudioKey, music.mute ? 0 : 1);
                PlayerPrefs.Save();
            }
            if (music.mute) effects.Stop();
            else PlayCue("Tap", .28f);
        }

        void AudioPhase(Phase phase)
        {
            switch (phase)
            {
                case Phase.Door: PlayCue("DoorOpen"); break;
                case Phase.Hall when State == Phase.Clean: PlayCue("DoorClose"); break;
                case Phase.Letter: PlayCue("Rustle"); break;
                case Phase.Done: PlayCue("Finale"); break;
            }
        }

        void UpdateAudio()
        {
            bool quiet = State is Phase.Intro or Phase.Speech or Phase.Outro or Phase.Letter or Phase.Done;
            music.volume = Mathf.MoveTowards(music.volume, quiet ? .10f : .20f, Time.unscaledDeltaTime * .42f);
            if ((walking || State == Phase.Stairs) && Time.unscaledTime >= nextFoot)
            {
                leftFoot = !leftFoot;
                PlayCue(leftFoot ? "Step0" : "Step1", .28f);
                nextFoot = Time.unscaledTime + (State == Phase.Stairs ? .26f : .33f);
            }
            if (State == Phase.Clean) Current.AudioChanges(roomCue);
        }

        void PlayRoomCue(string clip) => PlayCue(clip);
    }

    public sealed partial class HouseVisit
    {
        int lastCabinet;
        bool wasBag, wasPaper, wasDone;
        int previousStep, previousTray;
        float slideUntil;
        bool audioReady;

        // So sánh trạng thái sau Update, không phát lặp theo từng khung hình.
        public void AudioChanges(System.Action<string> play)
        {
            int cabinet = living ? living.Grid.Open + 1 : kitchen ? kitchen.View :
                bath ? bath.View : bedroom.DrawerGoal + 1;
            var bag = living ? living.Grid.Bag : kitchen ? kitchen.Bag : bath ? bath.Bag : bedroom.Bag;
            bool paper = bath && bath.Grid.paperOpen;
            if (audioReady)
            {
                if (cabinet != lastCabinet)
                {
                    // Ngăn kéo bếp là 4–6. Khi đóng, chọn âm theo ngăn vừa mở.
                    int view = cabinet == 0 ? lastCabinet : cabinet;
                    bool hinged = bath || (kitchen && (view < 4 || view == 7));
                    if (hinged) play(cabinet == 0 ? "CabinetClose" : "CabinetOpen");
                    else play(cabinet == 0 ? "DrawerClose" : "DrawerOpen");
                }
                else if (paper != wasPaper)
                    play(paper ? "CabinetOpen" : "CabinetClose");
                else if (bag.Visible != wasBag)
                    play("Rustle");
                if (bedroom && (previousStep != bedroom.Step || previousTray != bedroom.TraySlide)
                    && Time.unscaledTime >= slideUntil)
                {
                    play("Slide");
                    slideUntil = Time.unscaledTime + .52f;
                }
                if (!wasDone && Remaining == 0 && !Busy) play("Complete");
            }
            if (!Busy) wasDone = Done;
            wasPaper = paper;
            wasBag = bag.Visible;
            lastCabinet = cabinet;
            if (bedroom)
            {
                previousStep = bedroom.Step;
                previousTray = bedroom.TraySlide;
            }
            audioReady = true;
        }
    }
}
