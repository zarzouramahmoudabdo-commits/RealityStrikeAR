using System;
using RealityStrike.SaveSystem;
using RealityStrike.Settings;

namespace RealityStrike.Progression
{
    /// <summary>One achievement. The check runs after stats are updated for a finished round.</summary>
    public sealed class AchievementDefinition
    {
        public readonly string id;
        public readonly string nameEn;
        public readonly string nameAr;
        public readonly string descriptionEn;
        public readonly string descriptionAr;
        public readonly Func<SaveData, MatchSummary, bool> check;

        public AchievementDefinition(string id, string nameEn, string nameAr,
            string descriptionEn, string descriptionAr, Func<SaveData, MatchSummary, bool> check)
        {
            this.id = id;
            this.nameEn = nameEn;
            this.nameAr = nameAr;
            this.descriptionEn = descriptionEn;
            this.descriptionAr = descriptionAr;
            this.check = check;
        }

        public string Name
        {
            get { return Localization.Current == AppLanguage.Arabic ? nameAr : nameEn; }
        }

        public string Description
        {
            get { return Localization.Current == AppLanguage.Arabic ? descriptionAr : descriptionEn; }
        }
    }

    /// <summary>The list of achievements in the game.</summary>
    public static class AchievementCatalog
    {
        public static readonly AchievementDefinition[] All =
        {
            new AchievementDefinition("first_match", "First Steps", "الخطوات الأولى",
                "Finish your first round.", "أنهِ أول جولة لك.",
                (d, s) => d.matchesPlayed >= 1),

            new AchievementDefinition("veteran", "Veteran", "محارب قديم",
                "Play 10 rounds.", "العب 10 جولات.",
                (d, s) => d.matchesPlayed >= 10),

            new AchievementDefinition("sharpshooter", "Sharpshooter", "القناص",
                "Destroy 50 targets or drones.", "دمّر 50 هدفاً أو درون.",
                (d, s) => d.totalKills >= 50),

            new AchievementDefinition("exterminator", "Exterminator", "المبيد",
                "Destroy 250 targets or drones.", "دمّر 250 هدفاً أو درون.",
                (d, s) => d.totalKills >= 250),

            new AchievementDefinition("wave_5", "Hold the Line", "الصمود",
                "Reach wave 5 in Solo Survival.", "اوصل للموجة 5 في البقاء الفردي.",
                (d, s) => d.bestSurvivalWave >= 5),

            new AchievementDefinition("wave_10", "Unstoppable", "لا يُقهر",
                "Reach wave 10 in Solo Survival.", "اوصل للموجة 10 في البقاء الفردي.",
                (d, s) => d.bestSurvivalWave >= 10),

            new AchievementDefinition("score_2000", "High Roller", "نقاط عالية",
                "Score 2000 points in one round.", "اجمع 2000 نقطة في جولة واحدة.",
                (d, s) => s.score >= 2000)
        };

        /// <summary>Finds an achievement by id, or null.</summary>
        public static AchievementDefinition Find(string id)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].id == id)
                {
                    return All[i];
                }
            }

            return null;
        }
    }
}
