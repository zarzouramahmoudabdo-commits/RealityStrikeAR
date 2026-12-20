using System;
using UnityEngine;

namespace RealityStrike.UI
{
    /// <summary>Pause overlay: resume, restart the round or return to the main menu.</summary>
    public sealed class PauseScreen : UiScreen
    {
        public event Action ResumeRequested;
        public event Action RestartRequested;
        public event Action MenuRequested;

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, UiTheme.Spacing, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "pause_title", UiTheme.FontTitle, UiTheme.Cyan, false);
            UiFactory.CreateSpacer(column, 1f);
            UiFactory.CreateButton(column, "common_resume", () => Raise(ResumeRequested), UiTheme.Green, UiTheme.ButtonHeight);
            UiFactory.CreateButton(column, "common_restart", () => Raise(RestartRequested), UiTheme.Orange, UiTheme.ButtonHeight);
            UiFactory.CreateButton(column, "gameover_menu", () => Raise(MenuRequested), UiTheme.Red, UiTheme.ButtonHeight);
            UiFactory.CreateSpacer(column, 1f);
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
