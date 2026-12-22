using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine.Audio
{
    /// <summary>
    /// Plays the short sound effects that ship in Resources/Sounds. One source handles
    /// one-shots, a second loops the reel whirr while the reels are moving.
    /// </summary>
    public sealed class AudioManager
    {
        private readonly AudioSource _oneShot;
        private readonly AudioSource _loop;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        public bool IsMuted { get; private set; }

        public AudioManager(GameObject host)
        {
            _oneShot = host.AddComponent<AudioSource>();
            _oneShot.playOnAwake = false;

            _loop = host.AddComponent<AudioSource>();
            _loop.playOnAwake = false;
            _loop.loop = true;
            _loop.volume = 0.35f;

            foreach (string name in new[] { "click", "lever", "reel_spin", "reel_stop", "win", "jackpot" })
            {
                var clip = Resources.Load<AudioClip>("Sounds/" + name);
                if (clip != null) _clips[name] = clip;
                else Debug.LogWarning($"[AudioManager] Missing clip Resources/Sounds/{name}");
            }
        }

        public void Play(string name, float volume = 1f)
        {
            if (IsMuted) return;
            if (!_clips.TryGetValue(name, out AudioClip clip)) return;
            _oneShot.PlayOneShot(clip, volume);
        }

        public void StartLoop(string name)
        {
            if (!_clips.TryGetValue(name, out AudioClip clip)) return;
            _loop.clip = clip;
            if (!IsMuted) _loop.Play();
        }

        public void StopLoop()
        {
            _loop.Stop();
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            if (IsMuted) _loop.Stop();
        }
    }
}
