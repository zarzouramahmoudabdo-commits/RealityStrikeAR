using System;
using UnityEngine;
using RealityStrike.Progression;
using RealityStrike.SaveSystem;

namespace RealityStrike.UI
{
    /// <summary>Main menu: play, settings, quit, plus the player's level and XP bar.</summary>
    public sealed class MainMenuScreen : UiScreen
    {
        public event Action PlayRequested;
        public event Action SettingsRequested;
        public event Action QuitRequested;

        private LocalizedLabel levelLabel;
        private UiBar xpBar;

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, UiTheme.Spacing, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "app_title", UiTheme.FontTitle, UiTheme.Cyan, false);
            levelLabel = UiFactory.CreateLabel(column, null, UiTheme.FontSmall, UiTheme.TextDim, false);
            xpBar = UiFactory.CreateBar(column, UiTheme.Green, 18f);
            UiFactory.CreateSpacer(column, 1f);

            UiFactory.CreateButton(column, "menu_play", () => Raise(PlayRequested), UiTheme.Cyan, UiTheme.ButtonHeight);
            UiFactory.CreateButton(column, "menu_settings", () => Raise(SettingsRequested), UiTheme.Magenta, UiTheme.ButtonHeight);
            UiFactory.CreateButton(column, "menu_quit", () => Raise(QuitRequested), UiTheme.Red, UiTheme.ButtonHeight);

            UiFactory.CreateSpacer(column, 1f);
        }

        protected override void OnShown()
        {
            int xp = SaveService.Data.totalXp;
            levelLabel.SetKey("menu_level_fmt", LevelCurve.GetLevel(xp));
            xpBar.SetValue(LevelCurve.GetProgress(xp));
        }

        private static void Raise(Action action)
        {
            if (action != null)
            {
                action();
            }
        }
    }
}
