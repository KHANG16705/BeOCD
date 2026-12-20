using System.Collections.Generic;
using BeOCD.DragDrop;
using UnityEngine;

namespace BeOCD.House01
{
    // Âm thanh 2D đặt trên nhà để không bị ngắt khi camera sảnh tắt.
    public sealed partial class HouseDemo
    {
        const string MusicKey = "BeOCD.Music", EffectsKey = "BeOCD.Effects";
        readonly Dictionary<string, AudioClip> sounds = new();
        AudioSource music, effects;
        float nextFoot;
        bool leftFoot, musicHeld, effectsHeld;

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
            music.mute = !Application.isBatchMode && PlayerPrefs.GetInt(MusicKey, 1) == 0;
            effects.mute = !Application.isBatchMode && PlayerPrefs.GetInt(EffectsKey, 1) == 0;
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

        void OnPicked() => PlayCue("Lift", .30f);
        void OnDropped(bool accepted) => PlayCue(accepted ? "Place" : "Reject", .42f);

        void PlayCue(string name, float level = .55f)
        {
            if (!effects || effects.mute) return;
            if (sounds.TryGetValue(name, out var clip))
                effects.PlayOneShot(clip, level);
        }

        void ToggleAudio(bool background)
        {
            var source = background ? music : effects;
            source.mute = !source.mute;
            if (!Application.isBatchMode)
            {
                PlayerPrefs.SetInt(background ? MusicKey : EffectsKey, source.mute ? 0 : 1);
                PlayerPrefs.Save();
            }
            PlayCue("Tap", .35f);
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
            music.volume = Mathf.MoveTowards(music.volume, quiet ? .14f : .28f, Time.unscaledDeltaTime * .42f);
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
        int lastCabinet, lastCount;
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
                    play(cabinet == 0 ? "DrawerClose" : "DrawerOpen");
                else if (paper != wasPaper)
                    play(paper ? "DrawerOpen" : "DrawerClose");
                else if (bag.Visible != wasBag || bag.Count > lastCount)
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
            lastCount = bag.Count;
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
