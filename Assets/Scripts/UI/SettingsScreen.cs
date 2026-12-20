using System;
using UnityEngine;
using UnityEngine.UI;
using RealityStrike.Core;
using RealityStrike.Settings;

namespace RealityStrike.UI
{
    /// <summary>Language, volume, vibration and graphics quality.</summary>
    public sealed class SettingsScreen : UiScreen
    {
        public event Action BackRequested;

        private Button english;
        private Button arabic;
        private readonly Button[] quality = new Button[3];

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, 14f, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "settings_title", UiTheme.FontHeader, UiTheme.Cyan, false);

            UiFactory.CreateLabel(column, "settings_language", UiTheme.FontSmall, UiTheme.TextDim, true);
            RectTransform languageRow = UiFactory.CreateHorizontal("LanguageRow", column, 20f, 0, TextAnchor.MiddleCenter);
            UiFactory.SetSize(languageRow.gameObject, -1f, UiTheme.RowHeight, -1f, -1f);
            english = AddRowButton(languageRow, "lang_en", () => SetLanguage(AppLanguage.English));
            arabic = AddRowButton(languageRow, "lang_ar", () => SetLanguage(AppLanguage.Arabic));

            AddSlider(column, "settings_master_volume", UserSettings.MasterVolume, v => UserSettings.MasterVolume = v);
            AddSlider(column, "settings_sfx_volume", UserSettings.SfxVolume, v => UserSettings.SfxVolume = v);
            AddSlider(column, "settings_music_volume", UserSettings.MusicVolume, v => UserSettings.MusicVolume = v);

            UiFactory.CreateToggle(column, "settings_vibration", UserSettings.VibrationEnabled, on =>
            {
                UserSettings.VibrationEnabled = on;
                if (on)
                {
                    Haptics.Pulse();
                }
            }, UiTheme.Green);

            UiFactory.CreateLabel(column, "settings_quality", UiTheme.FontSmall, UiTheme.TextDim, true);
            RectTransform qualityRow = UiFactory.CreateHorizontal("QualityRow", column, 16f, 0, TextAnchor.MiddleCenter);
            UiFactory.SetSize(qualityRow.gameObject, -1f, UiTheme.RowHeight, -1f, -1f);
            string[] keys = { "quality_low", "quality_medium", "quality_high" };
            for (int i = 0; i < quality.Length; i++)
            {
                QualityPreset preset = (QualityPreset)i;
                quality[i] = AddRowButton(qualityRow, keys[i], () => SetQuality(preset));
            }

            UiFactory.CreateSpacer(column, 1f);
            UiFactory.CreateButton(column, "common_back", () =>
            {
                UserSettings.Save();
                if (BackRequested != null)
                {
                    BackRequested();
                }
            }, UiTheme.Orange, UiTheme.ButtonHeight);
        }

        protected override void OnShown()
        {
            Refresh();
        }

        private static Button AddRowButton(RectTransform row, string key, Action onClick)
        {
            Button button = UiFactory.CreateButton(row, key, onClick, UiTheme.Cyan, UiTheme.RowHeight);
            UiFactory.SetSize(button.gameObject, -1f, UiTheme.RowHeight, 1f, -1f);
            return button;
        }

        private static void AddSlider(RectTransform column, string key, float value, Action<float> onChanged)
        {
            UiFactory.CreateLabel(column, key, UiTheme.FontSmall, UiTheme.TextDim, true);
            UiFactory.CreateSlider(column, value, onChanged, UiTheme.Cyan);
        }

        private void SetLanguage(AppLanguage language)
        {
            Localization.SetLanguage(language);
            Refresh();
        }

        private void SetQuality(QualityPreset preset)
        {
            UserSettings.Quality = preset;
            Refresh();
        }

        private void Refresh()
        {
            UiStyle.SetSelected(english, UserSettings.Language == AppLanguage.English);
            UiStyle.SetSelected(arabic, UserSettings.Language == AppLanguage.Arabic);
            for (int i = 0; i < quality.Length; i++)
            {
                UiStyle.SetSelected(quality[i], (int)UserSettings.Quality == i);
            }
        }
    }
}
