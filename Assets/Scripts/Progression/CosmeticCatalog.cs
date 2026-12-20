using UnityEngine;
using RealityStrike.Settings;

namespace RealityStrike.Progression
{
    /// <summary>A beam colour theme unlocked by reaching a level.</summary>
    public sealed class CosmeticDefinition
    {
        public readonly string id;
        public readonly string nameEn;
        public readonly string nameAr;
        public readonly int unlockLevel;
        public readonly Color color;

        public CosmeticDefinition(string id, string nameEn, string nameAr, int unlockLevel, Color color)
        {
            this.id = id;
            this.nameEn = nameEn;
            this.nameAr = nameAr;
            this.unlockLevel = unlockLevel;
            this.color = color;
        }

        public string Name
        {
            get { return Localization.Current == AppLanguage.Arabic ? nameAr : nameEn; }
        }
    }

    /// <summary>The list of unlockable cosmetics. The first one is always available.</summary>
    public static class CosmeticCatalog
    {
        public static readonly CosmeticDefinition[] All =
        {
            new CosmeticDefinition("cyan", "Cyan", "سماوي", 1, new Color(0.2f, 0.9f, 1f, 1f)),
            new CosmeticDefinition("crimson", "Crimson", "قرمزي", 3, new Color(1f, 0.2f, 0.3f, 1f)),
            new CosmeticDefinition("emerald", "Emerald", "زمردي", 5, new Color(0.2f, 1f, 0.5f, 1f)),
            new CosmeticDefinition("violet", "Violet", "بنفسجي", 8, new Color(0.7f, 0.3f, 1f, 1f)),
            new CosmeticDefinition("gold", "Gold", "ذهبي", 12, new Color(1f, 0.8f, 0.2f, 1f))
        };

        /// <summary>Finds a cosmetic by id, or the default one when not found.</summary>
        public static CosmeticDefinition Find(string id)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].id == id)
                {
                    return All[i];
                }
            }

            return All[0];
        }
    }
}
