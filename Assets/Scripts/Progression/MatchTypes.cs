using System.Collections.Generic;
using RealityStrike.Core;

namespace RealityStrike.Progression
{
    /// <summary>Result of a finished round, passed to <see cref="ProgressionManager.RecordMatch"/>.</summary>
    public readonly struct MatchSummary
    {
        public readonly GameMode mode;
        public readonly int score;
        public readonly int kills;
        public readonly int wave;
        public readonly float durationSeconds;

        public MatchSummary(GameMode mode, int score, int kills, int wave, float durationSeconds)
        {
            this.mode = mode;
            this.score = score;
            this.kills = kills;
            this.wave = wave;
            this.durationSeconds = durationSeconds;
        }
    }

    /// <summary>What the player earned from one round. Shown on the game-over screen.</summary>
    public sealed class MatchRewards
    {
        public int xpGained;
        public int levelBefore;
        public int levelAfter;
        public bool newBestScore;
        public readonly List<string> newAchievementIds = new List<string>(4);
        public readonly List<string> newCosmeticIds = new List<string>(2);

        public bool LeveledUp
        {
            get { return levelAfter > levelBefore; }
        }
    }
}
