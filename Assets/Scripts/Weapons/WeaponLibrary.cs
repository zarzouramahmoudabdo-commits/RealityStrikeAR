using UnityEngine;
using RealityStrike.Core;

namespace RealityStrike.Weapons
{
    /// <summary>
    /// Provides weapon definitions. A WeaponData asset placed in Resources/Weapons
    /// named after the WeaponType (for example "Heavy") overrides the built-in defaults,
    /// so the game works without any manually created assets.
    /// </summary>
    public static class WeaponLibrary
    {
        private const int WeaponCount = 4;
        private static WeaponData[] cache;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            cache = null;
        }

        /// <summary>Returns the definition for a weapon type.</summary>
        public static WeaponData Get(WeaponType type)
        {
            if (cache == null)
            {
                cache = new WeaponData[WeaponCount];
            }

            int index = (int)type;
            if (index < 0 || index >= WeaponCount)
            {
                index = 0;
                type = WeaponType.LaserRifle;
            }

            if (cache[index] == null)
            {
                WeaponData fromResources = Resources.Load<WeaponData>("Weapons/" + type);
                cache[index] = fromResources != null ? fromResources : CreateDefault(type);
            }

            return cache[index];
        }

        /// <summary>Returns all weapon definitions in selection order.</summary>
        public static WeaponData[] GetAll()
        {
            WeaponData[] all = new WeaponData[WeaponCount];
            for (int i = 0; i < WeaponCount; i++)
            {
                all[i] = Get((WeaponType)i);
            }

            return all;
        }

        private static WeaponData CreateDefault(WeaponType type)
        {
            WeaponData d = ScriptableObject.CreateInstance<WeaponData>();
            d.name = type.ToString();
            d.weaponType = type;

            switch (type)
            {
                case WeaponType.RapidFire:
                    d.displayNameEn = "Pulse SMG";
                    d.displayNameAr = "رشاش النبضات";
                    d.damage = 8f;
                    d.fireRate = 12f;
                    d.range = 25f;
                    d.reloadSeconds = 2f;
                    d.magazineSize = 40;
                    d.automatic = true;
                    d.beamColor = new Color(0.3f, 1f, 0.4f, 1f);
                    d.beamWidth = 0.012f;
                    d.beamDuration = 0.05f;
                    d.hitSparkSize = 0.05f;
                    break;

                case WeaponType.Precision:
                    d.displayNameEn = "Precision Beam";
                    d.displayNameAr = "شعاع الدقة";
                    d.damage = 70f;
                    d.fireRate = 1f;
                    d.range = 80f;
                    d.reloadSeconds = 2.2f;
                    d.magazineSize = 5;
                    d.automatic = false;
                    d.beamColor = new Color(1f, 0.3f, 0.9f, 1f);
                    d.beamWidth = 0.015f;
                    d.beamDuration = 0.15f;
                    d.hitSparkSize = 0.1f;
                    break;

                case WeaponType.Heavy:
                    d.displayNameEn = "Heavy Cannon";
                    d.displayNameAr = "المدفع الثقيل";
                    d.damage = 45f;
                    d.fireRate = 2f;
                    d.range = 30f;
                    d.reloadSeconds = 3f;
                    d.magazineSize = 10;
                    d.automatic = false;
                    d.beamColor = new Color(1f, 0.55f, 0.1f, 1f);
                    d.beamWidth = 0.05f;
                    d.beamDuration = 0.12f;
                    d.hitSparkSize = 0.16f;
                    break;

                default:
                    d.displayNameEn = "Laser Rifle";
                    d.displayNameAr = "بندقية الليزر";
                    d.damage = 20f;
                    d.fireRate = 4f;
                    d.range = 40f;
                    d.reloadSeconds = 1.6f;
                    d.magazineSize = 20;
                    d.automatic = false;
                    d.beamColor = new Color(0.2f, 0.9f, 1f, 1f);
                    d.beamWidth = 0.02f;
                    d.beamDuration = 0.08f;
                    d.hitSparkSize = 0.08f;
                    break;
            }

            return d;
        }
    }
}
