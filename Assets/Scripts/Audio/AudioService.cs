using UnityEngine;
using RealityStrike.Settings;

namespace RealityStrike.Audio
{
    /// <summary>Sound effects available in the game.</summary>
    public enum SfxType
    {
        Click = 0,
        Laser = 1,
        Hit = 2,
        Shield = 3,
        Explosion = 4,
        Reload = 5,
        Alert = 6
    }

    /// <summary>
    /// Plays procedural sound effects and the background ambience.
    /// Created automatically on first use and kept between scenes.
    /// Volumes follow <see cref="UserSettings"/> (master x effects / master x music).
    /// </summary>
    public sealed class AudioService : MonoBehaviour
    {
        private const int VoiceCount = 8;
        private const float AmbienceGain = 0.5f;

        private static AudioService instance;
        private static bool quitting;

        private AudioSource[] voices;
        private AudioSource ambience;
        private AudioClip[] clips;
        private int nextVoice;

        /// <summary>Shared instance. Returns null while the application is quitting.</summary>
        public static AudioService Instance
        {
            get
            {
                if (instance == null && !quitting)
                {
                    GameObject go = new GameObject("AudioService");
                    instance = go.AddComponent<AudioService>();
                }

                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
            quitting = false;
        }

        /// <summary>Plays a sound effect. Safe to call at any time.</summary>
        public static void Play(SfxType type, float pitch = 1f, float volume = 1f)
        {
            AudioService service = Instance;
            if (service != null)
            {
                service.PlayInternal(type, pitch, volume);
            }
        }

        /// <summary>Starts the looping background ambience.</summary>
        public static void StartAmbience()
        {
            AudioService service = Instance;
            if (service != null && service.ambience != null && !service.ambience.isPlaying)
            {
                service.ApplyVolumes();
                service.ambience.Play();
            }
        }

        /// <summary>Stops the background ambience.</summary>
        public static void StopAmbience()
        {
            if (instance != null && instance.ambience != null)
            {
                instance.ambience.Stop();
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            int count = System.Enum.GetValues(typeof(SfxType)).Length;
            clips = new AudioClip[count];
            for (int i = 0; i < count; i++)
            {
                clips[i] = ProceduralAudio.Create((SfxType)i);
            }

            voices = new AudioSource[VoiceCount];
            for (int i = 0; i < VoiceCount; i++)
            {
                voices[i] = CreateSource("Voice" + i, false);
            }

            ambience = CreateSource("Ambience", true);
            ambience.clip = ProceduralAudio.CreateAmbience();
            ApplyVolumes();
        }

        private void OnEnable()
        {
            UserSettings.Changed += ApplyVolumes;
        }

        private void OnDisable()
        {
            UserSettings.Changed -= ApplyVolumes;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void OnApplicationQuit()
        {
            quitting = true;
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            GameObject go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void PlayInternal(SfxType type, float pitch, float volume)
        {
            int index = (int)type;
            if (clips == null || index < 0 || index >= clips.Length || clips[index] == null)
            {
                return;
            }

            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % VoiceCount;
            voice.clip = clips[index];
            voice.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            voice.volume = Mathf.Clamp01(volume) * UserSettings.MasterVolume * UserSettings.SfxVolume;
            voice.Play();
        }

        private void ApplyVolumes()
        {
            if (ambience != null)
            {
                ambience.volume = UserSettings.MasterVolume * UserSettings.MusicVolume * AmbienceGain;
            }
        }
    }
}
