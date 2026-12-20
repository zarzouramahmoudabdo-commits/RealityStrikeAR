using System;
using UnityEngine;
using RealityStrike.Core;

namespace RealityStrike.Combat
{
    /// <summary>
    /// Player shield ability with a cooldown. Durations come from GameSettings when
    /// a GameManager exists, otherwise from the built-in defaults.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class ShieldAbility : MonoBehaviour
    {
        private const float DefaultDuration = 5f;
        private const float DefaultCooldown = 20f;

        private Health health;
        private float readyTime;

        /// <summary>Raised when the shield is activated successfully.</summary>
        public event Action Activated;

        /// <summary>True when the ability can be used right now.</summary>
        public bool IsReady
        {
            get { return Time.time >= readyTime && health != null && health.IsAlive && !health.IsShielded; }
        }

        /// <summary>Seconds left before the ability can be used again.</summary>
        public float CooldownRemaining
        {
            get { return Mathf.Max(0f, readyTime - Time.time); }
        }

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        /// <summary>Tries to activate the shield. Returns false while on cooldown.</summary>
        public bool TryActivate()
        {
            if (!IsReady)
            {
                return false;
            }

            float duration = DefaultDuration;
            float cooldown = DefaultCooldown;
            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Config != null)
            {
                duration = manager.Config.shieldDurationSeconds;
                cooldown = manager.Config.shieldCooldownSeconds;
            }

            health.ActivateShield(duration);
            readyTime = Time.time + duration + cooldown;
            Haptics.Pulse();
            Activated?.Invoke();
            return true;
        }

        /// <summary>Clears the cooldown (used on respawn and new rounds).</summary>
        public void ResetCooldown()
        {
            readyTime = 0f;
        }
    }
}
