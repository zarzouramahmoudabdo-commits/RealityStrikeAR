using UnityEngine;
using RealityStrike.Core;
using RealityStrike.Settings;

namespace RealityStrike.Weapons
{
    /// <summary>Configurable weapon definition. Create assets via the Assets/Create menu.</summary>
    [CreateAssetMenu(fileName = "WeaponData", menuName = "RealityStrike/Weapon Data")]
    public sealed class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public WeaponType weaponType = WeaponType.LaserRifle;
        public string displayNameEn = "Laser Rifle";
        public string displayNameAr = "بندقية الليزر";

        [Header("Combat")]
        [Min(0.1f)] public float damage = 20f;
        [Tooltip("Shots per second.")]
        [Min(0.1f)] public float fireRate = 4f;
        [Min(1f)] public float range = 40f;
        [Min(0.1f)] public float reloadSeconds = 1.6f;
        [Min(1)] public int magazineSize = 20;
        [Tooltip("When true, holding the fire button keeps shooting.")]
        public bool automatic;

        [Header("Visuals")]
        public Color beamColor = new Color(0.2f, 0.9f, 1f, 1f);
        [Min(0.001f)] public float beamWidth = 0.02f;
        [Min(0.01f)] public float beamDuration = 0.08f;
        [Min(0.001f)] public float hitSparkSize = 0.08f;

        /// <summary>Seconds between two shots.</summary>
        public float ShotInterval
        {
            get { return 1f / Mathf.Max(0.1f, fireRate); }
        }

        /// <summary>Name in the currently selected interface language.</summary>
        public string LocalizedName
        {
            get { return Localization.Current == AppLanguage.Arabic ? displayNameAr : displayNameEn; }
        }

        private void OnValidate()
        {
            damage = Mathf.Max(0.1f, damage);
            fireRate = Mathf.Max(0.1f, fireRate);
            range = Mathf.Max(1f, range);
            reloadSeconds = Mathf.Max(0.1f, reloadSeconds);
            magazineSize = Mathf.Max(1, magazineSize);
        }
    }
}
