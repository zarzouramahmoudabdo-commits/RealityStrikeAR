using System;
using System.Collections.Generic;
using UnityEngine;

namespace RealityStrike.SaveSystem
{
    /// <summary>
    /// Single access point for the player profile. Loads lazily on first use.
    /// Swap the backend with <see cref="UseStore"/> (for example a cloud store later).
    /// </summary>
    public static class SaveService
    {
        private const string FileName = "save.json";

        private static ISaveStore store;
        private static SaveData data;

        /// <summary>Raised after each save attempt.</summary>
        public static event Action Saved;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            store = null;
            data = null;
            Saved = null;
        }

        /// <summary>The current profile (loaded on first access).</summary>
        public static SaveData Data
        {
            get
            {
                EnsureLoaded();
                return data;
            }
        }

        /// <summary>Replaces the storage backend and forces a reload.</summary>
        public static void UseStore(ISaveStore newStore)
        {
            store = newStore;
            data = null;
        }

        /// <summary>Writes the profile through the active backend.</summary>
        public static void Save()
        {
            EnsureLoaded();
            store.Save(data);
            Saved?.Invoke();
        }

        private static void EnsureLoaded()
        {
            if (store == null)
            {
                store = new LocalFileSaveStore(FileName);
            }

            if (data == null)
            {
                data = store.Load() ?? new SaveData();
                if (data.unlockedAchievements == null)
                {
                    data.unlockedAchievements = new List<string>();
                }

                if (data.unlockedCosmetics == null)
                {
                    data.unlockedCosmetics = new List<string>();
                }

                if (!data.unlockedCosmetics.Contains("cyan"))
                {
                    data.unlockedCosmetics.Add("cyan");
                }
            }
        }
    }
}
