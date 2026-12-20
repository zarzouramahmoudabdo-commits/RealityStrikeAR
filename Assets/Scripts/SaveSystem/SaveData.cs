using System;
using System.Collections.Generic;

namespace RealityStrike.SaveSystem
{
    /// <summary>Serializable player profile. Kept simple so it can later be synced to a cloud backend.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string playerName = "Player";
        public int totalXp;
        public int matchesPlayed;
        public int totalScore;
        public int totalKills;
        public int bestPracticeScore;
        public int bestSurvivalScore;
        public int bestSurvivalWave;
        public float totalPlaySeconds;
        public string selectedCosmetic = "cyan";
        public List<string> unlockedAchievements = new List<string>();
        public List<string> unlockedCosmetics = new List<string> { "cyan" };
    }
}
