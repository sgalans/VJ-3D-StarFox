using System;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Plays music and sound effects. The effects are synthesised at start-up so the game has
    /// sound before real audio files are chosen; replace any of the clips with imported ones later.
    /// </summary>
    public class Sfx : MonoBehaviour
    {
        public static Sfx Instance { get; private set; }

        public static AudioClip Laser, EnemyShot, BombLaunch, Explosion, BigExplosion, Hit, ShipHit,
            Roll, Pickup, Checkpoint, Click, Alarm;

        const int Voices = 10;
        const int Rate = 44100;
        AudioSource[] voices;
        int next;
        AudioSource music;

        public static Sfx Create(AudioClip musicClip, float musicVolume = 0.45f)
        {
            var go = new GameObject("Audio");
            var s = go.AddComponent<Sfx>();
            s.Setup(musicClip, musicVolume);
            return s;
        }

        void Setup(AudioClip musicClip, float musicVolume)
        {
            Instance = this;
            if (Laser == null) Generate();

            voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                voices[i] = gameObject.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
                voices[i].spatialBlend = 0f;
            }

            music = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            music.volume = musicVolume;
            music.spatialBlend = 0f;
            if (musicClip != null)
            {
                music.clip = musicClip;
                music.Play();
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (Instance == null || clip == null) return;
            var v = Instance.voices[Instance.next];
            Instance.next = (Instance.next + 1) % Voices;
            v.pitch = pitch;
            v.PlayOneShot(clip, volume);
        }

        public static void SetMusicVolume(float volume)
        {
            if (Instance != null && Instance.music != null) Instance.music.volume = volume;
        }

        // ---------- Synthesis ----------

        static void Generate()
        {
            var rng = new System.Random(7);
            float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);

            Laser = Make("sfx_laser", 0.16f, (t, k) => Square(Mathf.Lerp(1500f, 380f, k), t) * (1f - k) * 0.35f);
            EnemyShot = Make("sfx_enemy_shot", 0.22f, (t, k) => Square(Mathf.Lerp(700f, 180f, k), t) * (1f - k) * 0.3f);
            BombLaunch = Make("sfx_bomb", 0.4f, (t, k) => Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(200f, 600f, k) * t) * (1f - k) * 0.6f);
            Hit = Make("sfx_hit", 0.08f, (t, k) => Noise() * (1f - k) * 0.5f);
            Click = Make("sfx_click", 0.06f, (t, k) => Mathf.Sin(2f * Mathf.PI * 900f * t) * (1f - k) * 0.5f);

            Explosion = MakeLowNoise("sfx_explosion", 0.7f, 0.08f, rng);
            BigExplosion = MakeLowNoise("sfx_big_explosion", 1.6f, 0.03f, rng);
            ShipHit = Make("sfx_ship_hit", 0.35f, (t, k) => (Noise() * 0.5f + Square(110f, t) * 0.5f) * (1f - k) * 0.6f);

            Roll = Make("sfx_roll", 0.6f, (t, k) => Noise() * Mathf.Sin(k * Mathf.PI) * 0.25f);
            Pickup = Make("sfx_pickup", 0.45f, (t, k) =>
            {
                float f = k < 0.33f ? 660f : k < 0.66f ? 880f : 1320f;
                return Mathf.Sin(2f * Mathf.PI * f * t) * (1f - k * 0.5f) * 0.4f;
            });
            Checkpoint = Make("sfx_checkpoint", 0.7f, (t, k) =>
                (Mathf.Sin(2f * Mathf.PI * 784f * t) + (k > 0.4f ? Mathf.Sin(2f * Mathf.PI * 1175f * t) : 0f)) * (1f - k) * 0.3f);
            Alarm = Make("sfx_alarm", 1.2f, (t, k) => Square((k * 6f) % 1f < 0.5f ? 520f : 390f, t) * 0.18f);
        }

        static float Square(float freq, float t) => Mathf.Sin(2f * Mathf.PI * freq * t) >= 0f ? 1f : -1f;

        /// <summary>f(timeSeconds, normalisedProgress) returns a sample in -1..1.</summary>
        static AudioClip Make(string name, float seconds, Func<float, float, float> f)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                data[i] = Mathf.Clamp(f(t, (float)i / n), -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Low-passed noise with an exponential tail: rumbly explosion.</summary>
        static AudioClip MakeLowNoise(string name, float seconds, float smoothing, System.Random rng)
        {
            int n = Mathf.RoundToInt(seconds * Rate);
            var data = new float[n];
            float y = 0f;
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / n;
                float x = (float)(rng.NextDouble() * 2.0 - 1.0);
                y += (x - y) * smoothing;
                data[i] = Mathf.Clamp(y * 4f * Mathf.Pow(1f - k, 2f), -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
