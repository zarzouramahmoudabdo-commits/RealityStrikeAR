using System;
using UnityEngine;
using RealityStrike.Core;
using RealityStrike.SaveSystem;

namespace RealityStrike.Progression
{
    /// <summary>
    /// Applies the result of a finished round to the saved profile: XP, level, statistics,
    /// achievements and cosmetic unlocks. Runs fully offline against local save data.
    /// </summary>
    public static class ProgressionManager
    {
        private const int ParticipationXp = 10;
        private const int XpPerWave = 5;

        /// <summary>Rewards from the most recent round, or null.</summary>
        public static MatchRewards LastRewards { get; private set; }

        /// <summary>Raised after a round has been recorded and saved.</summary>
        public static event Action<MatchRewards> MatchRecorded;

        /// <summary>Current player level.</summary>
        public static int Level
        {
            get { return LevelCurve.GetLevel(SaveService.Data.totalXp); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            LastRewards = null;
            MatchRecorded = null;
        }

        /// <summary>Records a finished round, saves the profile and returns what was earned.</summary>
        public static MatchRewards RecordMatch(MatchSummary summary)
        {
            SaveData data = SaveService.Data;
            MatchRewards rewards = new MatchRewards();
            rewards.levelBefore = LevelCurve.GetLevel(data.totalXp);

            float xpPerPoint = 0.1f;
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Config != null)
            {
                xpPerPoint = manager.Config.xpPerScorePoint;
            }

            int xp = Mathf.Max(0, Mathf.RoundToInt(summary.score * xpPerPoint))
                     + ParticipationXp
                     + Mathf.Max(0, summary.wave) * XpPerWave;
            rewards.xpGained = xp;

            data.totalXp += xp;
            data.matchesPlayed++;
            data.totalScore += summary.score;
            data.totalKills += summary.kills;
            data.totalPlaySeconds += Mathf.Max(0f, summary.durationSeconds);

            switch (summary.mode)
            {
                case GameMode.ArPractice:
                    if (summary.score > data.bestPracticeScore)
                    {
                        data.bestPracticeScore = summary.score;
                        rewards.newBestScore = true;
                    }

                    break;

                case GameMode.SoloSurvival:
                    if (summary.score > data.bestSurvivalScore)
                    {
                        data.bestSurvivalScore = summary.score;
                        rewards.newBestScore = true;
                    }

                    if (summary.wave > data.bestSurvivalWave)
                    {
                        data.bestSurvivalWave = summary.wave;
                    }

                    break;
            }

            rewards.levelAfter = LevelCurve.GetLevel(data.totalXp);

            for (int i = 0; i < CosmeticCatalog.All.Length; i++)
            {
                CosmeticDefinition cosmetic = CosmeticCatalog.All[i];
                if (cosmetic.unlockLevel <= rewards.levelAfter && !data.unlockedCosmetics.Contains(cosmetic.id))
                {
                    data.unlockedCosmetics.Add(cosmetic.id);
                    rewards.newCosmeticIds.Add(cosmetic.id);
                }
            }

            for (int i = 0; i < AchievementCatalog.All.Length; i++)
            {
                AchievementDefinition achievement = AchievementCatalog.All[i];
                if (!data.unlockedAchievements.Contains(achievement.id) && achievement.check(data, summary))
                {
                    data.unlockedAchievements.Add(achievement.id);
                    rewards.newAchievementIds.Add(achievement.id);
                    GameEvents.RaiseToast(achievement.Name);
                }
            }

            SaveService.Save();
            LastRewards = rewards;
            MatchRecorded?.Invoke(rewards);
            return rewards;
        }

        /// <summary>Selects an unlocked cosmetic. Returns false if it is not unlocked.</summary>
        public static bool SelectCosmetic(string id)
        {
            SaveData data = SaveService.Data;
            if (!data.unlockedCosmetics.Contains(id))
            {
                return false;
            }

            data.selectedCosmetic = id;
            SaveService.Save();
            return true;
        }
    }
}
