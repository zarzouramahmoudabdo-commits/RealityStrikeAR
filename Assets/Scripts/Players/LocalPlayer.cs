using UnityEngine;
using RealityStrike.Combat;
using RealityStrike.Core;
using RealityStrike.Weapons;

namespace RealityStrike.Players
{
    /// <summary>
    /// Bundles the local player's health, weapon and shield. Attach to the AR camera
    /// (or a child of it) so the weapon aims where the phone points.
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(WeaponController))]
    [RequireComponent(typeof(ShieldAbility))]
    public sealed class LocalPlayer : MonoBehaviour
    {
        private Health health;
        private WeaponController weapon;
        private ShieldAbility shield;

        public Health Health
        {
            get { return health; }
        }

        public WeaponController Weapon
        {
            get { return weapon; }
        }

        public ShieldAbility Shield
        {
            get { return shield; }
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            weapon = GetComponent<WeaponController>();
            shield = GetComponent<ShieldAbility>();
        }

        private void Start()
        {
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Config != null)
            {
                health.Configure(manager.Config.playerMaxHealth, true);
            }
        }

        /// <summary>Equips a different weapon type from the library.</summary>
        public void EquipWeapon(WeaponType type)
        {
            weapon.SetWeapon(WeaponLibrary.Get(type));
        }

        /// <summary>Resets health, ammo and shield for a new round or respawn.</summary>
        public void ResetForNewRound()
        {
            health.Revive();
            shield.ResetCooldown();
            if (weapon.Weapon != null)
            {
                weapon.SetWeapon(weapon.Weapon);
            }
        }
    }
}
