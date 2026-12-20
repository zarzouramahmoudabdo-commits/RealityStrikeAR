using System;
using System.Text;
using UnityEngine;
using RealityStrike.Core;
using RealityStrike.Progression;
using RealityStrike.SaveSystem;
using RealityStrike.Settings;

namespace RealityStrike.UI
{
    /// <summary>End-of-round summary with score, XP, level progress and unlocked achievements.</summary>
    public sealed class GameOverScreen : UiScreen
    {
        public event Action ReplayRequested;
        public event Action MenuRequested;

        private LocalizedLabel scoreLabel;
        private LocalizedLabel detail1;
        private LocalizedLabel detail2;
        private LocalizedLabel bestLabel;
        private LocalizedLabel xpLabel;
        private LocalizedLabel levelUpLabel;
        private LocalizedLabel achievementsLabel;
        private UiBar xpBar;

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, 18f, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "gameover_title", UiTheme.FontTitle, UiTheme.Red, false);
            UiFactory.CreateSpacer(column, 1f);

            scoreLabel = UiFactory.CreateLabel(column, null, UiTheme.FontHeader, UiTheme.Cyan, false);
            detail1 = UiFactory.CreateLabel(column, null, UiTheme.FontBody, UiTheme.TextPrimary, false);
            detail2 = UiFactory.CreateLabel(column, null, UiTheme.FontBody, UiTheme.TextPrimary, false);
            bestLabel = UiFactory.CreateLabel(column, "go_best", UiTheme.FontBody, UiTheme.Orange, false);
            xpLabel = UiFactory.CreateLabel(column, null, UiTheme.FontBody, UiTheme.Green, false);
            xpBar = UiFactory.CreateBar(column, UiTheme.Green, 20f);
            levelUpLabel = UiFactory.CreateLabel(column, "go_levelup", UiTheme.FontHeader, UiTheme.Magenta, false);
            achievementsLabel = UiFactory.CreateLabel(column, null, UiTheme.FontSmall, UiTheme.Orange, false);
            UiFactory.SetSize(achievementsLabel.gameObject, -1f, 200f, -1f, -1f);

            UiFactory.CreateSpacer(column, 1f);
            UiFactory.CreateButton(column, "gameover_replay", () => Raise(ReplayRequested), UiTheme.Green, UiTheme.ButtonHeight);
            UiFactory.CreateButton(column, "gameover_menu", () => Raise(MenuRequested), UiTheme.Cyan, UiTheme.ButtonHeight);
        }

        /// <summary>Fills the screen with the results of the finished round.</summary>
        public void Display(GameMode mode, int score, int kills, int wave, float seconds, MatchRewards rewards)
        {
            scoreLabel.SetKey("go_score", score);

            if (mode == GameMode.SoloSurvival)
            {
                detail1.SetKey("go_wave_kills", wave, kills);
                detail2.gameObject.SetActive(true);
                detail2.SetKey("go_time", FormatTime(seconds));
            }
            else
            {
                detail1.SetKey("go_hits", kills);
                detail2.gameObject.SetActive(false);
            }

            bool hasRewards = rewards != null;
            bestLabel.gameObject.SetActive(hasRewards && rewards.newBestScore);
            xpLabel.gameObject.SetActive(hasRewards);
            xpBar.gameObject.SetActive(hasRewards);
            levelUpLabel.gameObject.SetActive(hasRewards && rewards.LeveledUp);

            bool hasAchievements = hasRewards && rewards.newAchievementIds.Count > 0;
            achievementsLabel.gameObject.SetActive(hasAchievements);

            if (!hasRewards)
            {
                return;
            }

            xpLabel.SetKey("go_xp", rewards.xpGained, rewards.levelAfter);
            xpBar.SetValue(LevelCurve.GetProgress(SaveService.Data.totalXp));

            if (hasAchievements)
            {
                StringBuilder builder = new StringBuilder(Localization.Get("go_achievements"));
                for (int i = 0; i < rewards.newAchievementIds.Count; i++)
                {
                    AchievementDefinition achievement = AchievementCatalog.Find(rewards.newAchievementIds[i]);
                    if (achievement != null)
                    {
                        builder.Append('\n').Append("- ").Append(achievement.Name);
                    }
                }

                achievementsLabel.SetText(builder.ToString());
            }
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (total / 60) + ":" + (total % 60).ToString("00");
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
