using System;
using UnityEngine;
using RealityStrike.Core;

namespace RealityStrike.Combat
{
    /// <summary>
    /// Health and temporary shield for any damageable object.
    /// The component keeps itself disabled except while a shield is active,
    /// so it costs nothing per frame for targets and drones.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [Tooltip("When true, health changes are forwarded to the HUD through GameEvents.")]
        [SerializeField] private bool reportsToHud;

        private float current;
        private float shieldEndTime;
        private bool shieldActive;
        private bool initialized;

        /// <summary>Raised for each damage event that actually reduced health.</summary>
        public event Action<DamageInfo> Damaged;

        /// <summary>Raised with (current, max) whenever health changes.</summary>
        public event Action<float, float> HealthChanged;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action<DamageInfo> Died;

        /// <summary>Raised after <see cref="Revive"/>.</summary>
        public event Action Revived;

        /// <summary>Raised with true when a shield starts and false when it ends.</summary>
        public event Action<bool> ShieldChanged;

        public float Current
        {
            get { return current; }
        }

        public float Max
        {
            get { return maxHealth; }
        }

        public bool IsAlive
        {
            get { return current > 0f; }
        }

        public bool IsShielded
        {
            get { return shieldActive; }
        }

        /// <summary>Remaining shield time in seconds (0 when no shield).</summary>
        public float ShieldRemaining
        {
            get { return shieldActive ? Mathf.Max(0f, shieldEndTime - Time.time) : 0f; }
        }

        private void Awake()
        {
            EnsureInitialized();
            enabled = false;
        }

        private void Update()
        {
            if (shieldActive && Time.time >= shieldEndTime)
            {
                EndShield();
            }
        }

        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            current = maxHealth;
        }

        /// <summary>Sets the maximum health, optionally refilling to full.</summary>
        public void Configure(float newMax, bool fill)
        {
            EnsureInitialized();
            maxHealth = Mathf.Max(1f, newMax);
            current = fill ? maxHealth : Mathf.Min(current, maxHealth);
            PublishState();
        }

        /// <summary>Re-sends the current health to listeners (call when a HUD becomes ready).</summary>
        public void PublishState()
        {
            EnsureInitialized();
            HealthChanged?.Invoke(current, maxHealth);
            if (reportsToHud)
            {
                GameEvents.RaisePlayerHealthChanged(current, maxHealth);
            }
        }

        /// <inheritdoc />
        public void TakeDamage(DamageInfo info)
        {
            EnsureInitialized();
            if (!IsAlive || info.amount <= 0f || shieldActive)
            {
                return;
            }

            current = Mathf.Max(0f, current - info.amount);
            Damaged?.Invoke(info);
            PublishState();

            if (current <= 0f)
            {
                EndShield();
                Died?.Invoke(info);
            }
        }

        /// <summary>Restores health (never above max). Ignored when dead.</summary>
        public void Heal(float amount)
        {
            EnsureInitialized();
            if (!IsAlive || amount <= 0f)
            {
                return;
            }

            current = Mathf.Min(maxHealth, current + amount);
            PublishState();
        }

        /// <summary>Brings a dead object back with full health.</summary>
        public void Revive()
        {
            EnsureInitialized();
            current = maxHealth;
            EndShield();
            Revived?.Invoke();
            PublishState();
        }

        /// <summary>Makes the object immune to damage for the given number of seconds.</summary>
        public void ActivateShield(float seconds)
        {
            if (!IsAlive || seconds <= 0f)
            {
                return;
            }

            shieldEndTime = Time.time + seconds;
            if (!shieldActive)
            {
                shieldActive = true;
                enabled = true;
                ShieldChanged?.Invoke(true);
            }
        }

        private void EndShield()
        {
            if (!shieldActive)
            {
                return;
            }

            shieldActive = false;
            enabled = false;
            ShieldChanged?.Invoke(false);
        }
    }
}
