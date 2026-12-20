using UnityEngine;

namespace RealityStrike.Progression
{
    /// <summary>XP to level conversion. Level 1 needs 0 XP, level 2 needs 100, then +60 more each level.</summary>
    public static class LevelCurve
    {
        public const int MaxLevel = 50;

        /// <summary>Total XP needed to reach the given level.</summary>
        public static int XpToReach(int level)
        {
            int n = Mathf.Clamp(level, 1, MaxLevel) - 1;
            return 100 * n + 30 * n * (n - 1);
        }

        /// <summary>Level reached with the given total XP.</summary>
        public static int GetLevel(int totalXp)
        {
            int xp = Mathf.Max(0, totalXp);
            int level = 1;
            while (level < MaxLevel && xp >= XpToReach(level + 1))
            {
                level++;
            }

            return level;
        }

        /// <summary>Progress inside the current level from 0 to 1 (1 at max level).</summary>
        public static float GetProgress(int totalXp)
        {
            int xp = Mathf.Max(0, totalXp);
            int level = GetLevel(xp);
            if (level >= MaxLevel)
            {
                return 1f;
            }

            int start = XpToReach(level);
            int end = XpToReach(level + 1);
            return Mathf.Clamp01((xp - start) / (float)(end - start));
        }
    }
}
