using UnityEngine;

namespace RealityStrike.Audio
{
    /// <summary>
    /// Generates every sound effect in code (no audio files, no licensing issues).
    /// Clips are mono, 22.05 kHz and very short, so memory use is tiny.
    /// </summary>
    public static class ProceduralAudio
    {
        private const int Rate = 22050;
        private const float TwoPi = Mathf.PI * 2f;

        /// <summary>Creates the clip for a sound effect type.</summary>
        public static AudioClip Create(SfxType type)
        {
            switch (type)
            {
                case SfxType.Click: return Click();
                case SfxType.Laser: return Laser();
                case SfxType.Hit: return Hit();
                case SfxType.Shield: return Shield();
                case SfxType.Explosion: return Explosion();
                case SfxType.Reload: return Reload();
                case SfxType.Alert: return Alert();
                default: return Click();
            }
        }

        /// <summary>Creates a seamless 4 second looping ambience (low sci-fi drone).</summary>
        public static AudioClip CreateAmbience()
        {
            float[] d = Buffer(4f);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                // Every frequency completes a whole number of cycles in 4 seconds, so the loop is seamless.
                float a = 0.18f * Mathf.Sin(TwoPi * 55f * t);
                float b = 0.10f * Mathf.Sin(TwoPi * 82.5f * t + 0.3f * Mathf.Sin(TwoPi * 0.5f * t));
                float c = 0.04f * Mathf.Sin(TwoPi * 165f * t) * (0.5f + 0.5f * Mathf.Sin(TwoPi * 0.25f * t));
                d[i] = a + b + c;
            }

            return ToClip("Ambience", d);
        }

        private static AudioClip Laser()
        {
            float[] d = Buffer(0.2f);
            float phase = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float frequency = Mathf.Lerp(1900f, 350f, t);
                phase += TwoPi * frequency / Rate;
                float env = (1f - t) * (1f - t);
                float attack = Mathf.Min(1f, i / (Rate * 0.003f));
                float tone = Mathf.Sin(phase) * 0.7f + Mathf.Sign(Mathf.Sin(phase * 0.5f)) * 0.15f;
                d[i] = tone * env * attack * 0.6f;
            }

            return ToClip("Laser", d);
        }

        private static AudioClip Hit()
        {
            System.Random rng = new System.Random(11);
            float[] d = Buffer(0.14f);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float time = i / (float)Rate;
                float env = (1f - t) * (1f - t) * (1f - t);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float tone = Mathf.Sin(TwoPi * Mathf.Lerp(700f, 300f, t) * time);
                d[i] = (noise * 0.4f + tone * 0.6f) * env * 0.7f;
            }

            return ToClip("Hit", d);
        }

        private static AudioClip Shield()
        {
            float[] d = Buffer(0.45f);
            float phase = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float time = i / (float)Rate;
                phase += TwoPi * Mathf.Lerp(250f, 900f, t) / Rate;
                float tremolo = 0.7f + 0.3f * Mathf.Sin(TwoPi * 18f * time);
                float env = Mathf.Sin(Mathf.PI * t);
                d[i] = Mathf.Sin(phase) * tremolo * env * 0.5f;
            }

            return ToClip("Shield", d);
        }

        private static AudioClip Explosion()
        {
            System.Random rng = new System.Random(29);
            float[] d = Buffer(0.55f);
            float y = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float time = i / (float)Rate;
                float smoothing = Mathf.Lerp(0.6f, 0.04f, t);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                y += smoothing * (noise - y);
                float env = (1f - t) * (1f - t);
                d[i] = (y * 1.6f + Mathf.Sin(TwoPi * 70f * time) * 0.5f) * env * 0.8f;
            }

            return ToClip("Explosion", d);
        }

        private static AudioClip Click()
        {
            float[] d = Buffer(0.06f);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float time = i / (float)Rate;
                float env = (1f - t) * (1f - t);
                d[i] = Mathf.Sin(TwoPi * 1400f * time) * env * 0.5f;
            }

            return ToClip("Click", d);
        }

        private static AudioClip Reload()
        {
            float[] d = Buffer(0.35f);
            for (int i = 0; i < d.Length; i++)
            {
                float time = i / (float)Rate;
                float v = 0f;
                if (time < 0.05f)
                {
                    float k = 1f - time / 0.05f;
                    v += Mathf.Sin(TwoPi * 900f * time) * k * k;
                }

                if (time >= 0.22f && time < 0.28f)
                {
                    float u = time - 0.22f;
                    float k = 1f - u / 0.06f;
                    v += Mathf.Sin(TwoPi * 1500f * u) * k * k;
                }

                d[i] = v * 0.5f;
            }

            return ToClip("Reload", d);
        }

        private static AudioClip Alert()
        {
            float[] d = Buffer(0.3f);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)d.Length;
                float time = i / (float)Rate;
                float frequency = t < 0.5f ? 880f : 660f;
                float local = t < 0.5f ? t * 2f : (t - 0.5f) * 2f;
                float env = Mathf.Sin(Mathf.PI * local);
                d[i] = Mathf.Sin(TwoPi * frequency * time) * env * 0.4f;
            }

            return ToClip("Alert", d);
        }

        private static float[] Buffer(float seconds)
        {
            return new float[Mathf.CeilToInt(seconds * Rate)];
        }

        private static AudioClip ToClip(string name, float[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = Mathf.Clamp(data[i], -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
