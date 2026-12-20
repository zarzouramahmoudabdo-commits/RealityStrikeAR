using System;
using UnityEngine;
using RealityStrike.Core;

namespace RealityStrike.UI
{
    /// <summary>Lets the player choose AR Practice or Solo Survival.</summary>
    public sealed class ModeSelectScreen : UiScreen
    {
        public event Action<GameMode> ModeChosen;
        public event Action BackRequested;

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, UiTheme.Spacing, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "mode_select_title", UiTheme.FontHeader, UiTheme.Cyan, false);
            UiFactory.CreateSpacer(column, 1f);

            UiFactory.CreateButton(column, "mode_practice", () => Choose(GameMode.ArPractice), UiTheme.Cyan, UiTheme.ButtonHeight);
            UiFactory.CreateLabel(column, "mode_practice_desc", UiTheme.FontSmall, UiTheme.TextDim, false);

            UiFactory.CreateButton(column, "mode_survival", () => Choose(GameMode.SoloSurvival), UiTheme.Magenta, UiTheme.ButtonHeight);
            UiFactory.CreateLabel(column, "mode_survival_desc", UiTheme.FontSmall, UiTheme.TextDim, false);

            UiFactory.CreateSpacer(column, 1f);
            UiFactory.CreateButton(column, "common_back", () =>
            {
                if (BackRequested != null)
                {
                    BackRequested();
                }
            }, UiTheme.Orange, UiTheme.ButtonHeight);
        }

        private void Choose(GameMode mode)
        {
            if (ModeChosen != null)
            {
                ModeChosen(mode);
            }
        }
    }
}
