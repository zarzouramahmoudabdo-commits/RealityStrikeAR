using System;
using UnityEngine;

namespace RealityStrike.Settings
{
    /// <summary>Supported interface languages.</summary>
    public enum AppLanguage
    {
        English = 0,
        Arabic = 1
    }

    /// <summary>Graphics quality presets exposed to the player.</summary>
    public enum QualityPreset
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Player preferences persisted with PlayerPrefs. Setters raise <see cref="Changed"/>;
    /// call <see cref="Save"/> to flush to disk (done automatically on pause/quit).
    /// </summary>
    public static class UserSettings
    {
        private const string MasterKey = "rs.volume.master";
        private const string SfxKey = "rs.volume.sfx";
        private const string MusicKey = "rs.volume.music";
        private const string VibrationKey = "rs.vibration";
        private const string LanguageKey = "rs.language";
        private const string QualityKey = "rs.quality";

        /// <summary>Raised whenever any setting changes.</summary>
        public static event Action Changed;

        public static float MasterVolume
        {
            get { return PlayerPrefs.GetFloat(MasterKey, 1f); }
            set { SetFloat(MasterKey, value); }
        }

        public static float SfxVolume
        {
            get { return PlayerPrefs.GetFloat(SfxKey, 1f); }
            set { SetFloat(SfxKey, value); }
        }

        public static float MusicVolume
        {
            get { return PlayerPrefs.GetFloat(MusicKey, 0.6f); }
            set { SetFloat(MusicKey, value); }
        }

        public static bool VibrationEnabled
        {
            get { return PlayerPrefs.GetInt(VibrationKey, 1) == 1; }
            set
            {
                PlayerPrefs.SetInt(VibrationKey, value ? 1 : 0);
                Changed?.Invoke();
            }
        }

        public static AppLanguage Language
        {
            get
            {
                int fallback = Application.systemLanguage == SystemLanguage.Arabic
                    ? (int)AppLanguage.Arabic
                    : (int)AppLanguage.English;
                return (AppLanguage)PlayerPrefs.GetInt(LanguageKey, fallback);
            }
            set
            {
                PlayerPrefs.SetInt(LanguageKey, (int)value);
                Changed?.Invoke();
            }
        }

        public static QualityPreset Quality
        {
            get { return (QualityPreset)PlayerPrefs.GetInt(QualityKey, (int)QualityPreset.Medium); }
            set
            {
                PlayerPrefs.SetInt(QualityKey, (int)value);
                ApplyQuality();
                Changed?.Invoke();
            }
        }

        /// <summary>Applies the selected quality preset to Unity's quality levels.</summary>
        public static void ApplyQuality()
        {
            int count = QualitySettings.names.Length;
            if (count <= 0)
            {
                return;
            }

            float t = (int)Quality / 2f;
            int level = Mathf.Clamp(Mathf.RoundToInt(t * (count - 1)), 0, count - 1);
            QualitySettings.SetQualityLevel(level, true);
        }

        /// <summary>Flushes preferences to disk.</summary>
        public static void Save()
        {
            PlayerPrefs.Save();
        }

        private static void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            Changed?.Invoke();
        }
    }
}
