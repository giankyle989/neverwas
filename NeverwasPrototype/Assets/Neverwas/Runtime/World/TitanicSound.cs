using System;
using UnityEngine;

namespace Neverwas
{
    // Original, non-musical Foley. No microphone, files, device settings or simulation clock.
    internal sealed class TitanicSound : IDisposable
    {
        internal enum Sound { Wind, Water, Room, China, Knock, Step, Breath, Stroke, Pencil, Rumble }
        const int Rate = 24000;
        readonly AudioSource bed, action;
        readonly AudioClip[] clips = new AudioClip[10];
        readonly AudioSource voice;
        AudioClip next;
        bool muted, paused;

        public TitanicSound(GameObject owner)
        {
            bed = owner.AddComponent<AudioSource>();
            action = owner.AddComponent<AudioSource>();
            voice = owner.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.volume = .77f;
            bed.loop = true;
            bed.playOnAwake = action.playOnAwake = false;
            foreach (Sound s in Enum.GetValues(typeof(Sound))) clips[(int)s] = Make(s);
        }

        static AudioClip Make(Sound s)
        {
            var noise = new System.Random(314 + (int)s);
            float length = (int)s <= (int)Sound.Room ? 6 : s == Sound.Rumble ? 3 : 1.4f;
            float[] wave = new float[(int)(length * Rate)];
            float slow = 0, fast = 0;
            for (int i = 0; i < wave.Length; i++)
            {
                float t = (float)i / Rate;
                float n = (float)noise.NextDouble() * 2 - 1;
                slow += .018f * (n - slow);
                fast += .21f * (n - fast);
                float air = fast - slow;
                float wash = Mathf.Sin(t * Mathf.PI / length);
                float Struck(float at, float hz, float decay)
                {
                    float x = t - at;
                    if (x < 0) return 0;
                    return Mathf.Exp(-x * decay) * (.5f * Mathf.Sin(6.283185f * hz * x) +
                        .26f * Mathf.Sin(13.69f * hz * x) + .22f * n);
                }
                wave[i] = s switch
                {
                    Sound.Wind => (.22f * slow + .053f * air) * (.75f + .24f * Mathf.Sin(t * 3.14f)),
                    Sound.Room => .056f * slow + .009f * air,
                    Sound.Water => .23f * slow + .083f * air * wash,
                    Sound.China => .27f * (Struck(0,1740,15)+Struck(.14f,2160,14)+Struck(.33f,1730,9)),
                    Sound.Knock => .55f * (Struck(0,119,26)+Struck(.21f,127,27)+Struck(.48f,117,20)),
                    Sound.Step => .26f * Struck(.01f,85,24) + .17f * air * Mathf.Exp(-t * 13),
                    Sound.Breath => .12f * air * wash * wash,
                    Sound.Stroke => .34f * Struck(0,97,18) + (.34f * slow + .16f * air) * wash,
                    Sound.Pencil => .11f * (n - fast) * wash * Mathf.Sin(t * 22),
                    _ => slow * .64f * wash
                };
            }
            var clip = AudioClip.Create(s.ToString(), wave.Length, 1, Rate, false);
            clip.SetData(wave,0);
            return clip;
        }

        public void Ambience(Sound? sound)
        {
            var clip = sound.HasValue ? clips[(int)sound.Value] : null;
            if (bed.clip == clip) return;
            bed.Stop();
            bed.clip = clip;
            if (clip) bed.Play();
        }
        public void Play(Sound s) { if (!muted) action.PlayOneShot(clips[(int)s]); }
        // When two calls land on the same second, keep both captions up and
        // let one caller finish before the other. A cut discards the queue.
        public void Call(string name)
        {
            if (muted || name == null) return;
            var clip = Resources.Load<AudioClip>("TitanicCalls/" + name);
            if (!clip) { Debug.LogError("Missing Titanic call " + name); return; }
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            Debug.Log("Titanic call " + name + (voice.isPlaying ? " queued" : " starts"));
#endif
            if (voice.isPlaying) next = clip;
            else { voice.clip = clip; voice.Play(); }
        }

        public void Update()
        {
            if (!paused && !muted && next && !voice.isPlaying)
            {
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
                Debug.Log("Titanic call " + next.name + " follows");
#endif
                voice.clip = next;
                next = null;
                voice.Play();
            }
        }

        public void Stop()
        {
            next = null;
            voice.Stop();
            action.Stop();
        }
        public void Mute(bool value)
        {
            bed.mute = voice.mute = action.mute = muted = value;
            if (muted) Stop();
        }
        public void Pause(bool value)
        {
            paused = value;
            if (value) { voice.Pause(); bed.Pause(); action.Pause(); }
            else { voice.UnPause(); bed.UnPause(); action.UnPause(); }
        }
        public void Dispose()
        {
            bed.Stop();
            Stop();
            foreach (var clip in clips) UnityEngine.Object.Destroy(clip);
        }
    }
}
