using System;
using UnityEngine;
using RealityStrike.Combat;
using RealityStrike.Core;

namespace RealityStrike.Weapons
{
    /// <summary>Outcome of one fired shot, for sound, score and networking code.</summary>
    public readonly struct ShotResult
    {
        public readonly Vector3 origin;
        public readonly Vector3 endPoint;
        public readonly Vector3 normal;
        public readonly bool hitSomething;
        public readonly IDamageable target;
        public readonly float damage;
        public readonly bool killed;

        public ShotResult(Vector3 origin, Vector3 endPoint, Vector3 normal, bool hitSomething,
            IDamageable target, float damage, bool killed)
        {
            this.origin = origin;
            this.endPoint = endPoint;
            this.normal = normal;
            this.hitSomething = hitSomething;
            this.target = target;
            this.damage = damage;
            this.killed = killed;
        }
    }

    /// <summary>
    /// Raycast weapon handler: fire rate, ammo, reloading and visuals.
    /// UI buttons call <see cref="PressFire"/>, <see cref="ReleaseFire"/> and <see cref="Reload"/>.
    /// </summary>
    public sealed class WeaponController : MonoBehaviour
    {
        [Tooltip("Ray origin and direction. Defaults to the main camera.")]
        [SerializeField] private Transform aimOrigin;
        [Tooltip("Optional visual muzzle point. When empty the beam starts near the camera.")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private WeaponType startingWeapon = WeaponType.LaserRifle;
        [Tooltip("Apply damage immediately. Turn off for networked players (the server decides).")]
        [SerializeField] private bool applyDamageLocally = true;
        [SerializeField] private bool reportsToHud = true;
        [SerializeField] private int ownerId = -1;

        private WeaponData weapon;
        private int ammo;
        private float nextFireTime;
        private float reloadStartTime;
        private float reloadEndTime;
        private bool holdingFire;

        /// <summary>Raised after every shot.</summary>
        public event Action<ShotResult> ShotFired;

        /// <summary>Raised when a reload begins.</summary>
        public event Action ReloadStarted;

        /// <summary>Raised when a reload completes.</summary>
        public event Action ReloadFinished;

        /// <summary>Raised when the weapon changes.</summary>
        public event Action<WeaponData> WeaponChanged;

        public WeaponData Weapon
        {
            get { return weapon; }
        }

        public int Ammo
        {
            get { return ammo; }
        }

        public bool IsReloading { get; private set; }

        /// <summary>Reload progress from 0 to 1 (0 when not reloading).</summary>
        public float ReloadProgress
        {
            get
            {
                if (!IsReloading)
                {
                    return 0f;
                }

                float total = Mathf.Max(0.01f, reloadEndTime - reloadStartTime);
                return Mathf.Clamp01((Time.time - reloadStartTime) / total);
            }
        }

        /// <summary>Identifier written into damage events fired by this weapon.</summary>
        public int OwnerId
        {
            get { return ownerId; }
            set { ownerId = value; }
        }

        public bool ApplyDamageLocally
        {
            get { return applyDamageLocally; }
            set { applyDamageLocally = value; }
        }

        private void Start()
        {
            if (aimOrigin == null && Camera.main != null)
            {
                aimOrigin = Camera.main.transform;
            }

            if (weapon == null)
            {
                SetWeapon(WeaponLibrary.Get(startingWeapon));
            }
        }

        private void Update()
        {
            if (IsReloading && Time.time >= reloadEndTime)
            {
                FinishReload();
            }

            if (holdingFire)
            {
                TryFire();
            }
        }

        private void OnDisable()
        {
            holdingFire = false;
        }

        /// <summary>Changes the aim transform (for example when the AR camera is created later).</summary>
        public void SetAimOrigin(Transform origin)
        {
            aimOrigin = origin;
        }

        /// <summary>Equips a weapon with a full magazine and cancels any reload.</summary>
        public void SetWeapon(WeaponData data)
        {
            if (data == null)
            {
                return;
            }

            weapon = data;
            IsReloading = false;
            holdingFire = false;
            ammo = data.magazineSize;
            nextFireTime = 0f;
            PublishAmmo();
            WeaponChanged?.Invoke(data);
        }

        /// <summary>Fire button pressed. Single shot for semi-auto, continuous for automatic weapons.</summary>
        public void PressFire()
        {
            if (weapon == null)
            {
                return;
            }

            if (weapon.automatic)
            {
                holdingFire = true;
            }
            else
            {
                TryFire();
            }
        }

        /// <summary>Fire button released.</summary>
        public void ReleaseFire()
        {
            holdingFire = false;
        }

        /// <summary>Starts a reload unless already reloading or the magazine is full.</summary>
        public void Reload()
        {
            if (weapon == null || IsReloading || ammo >= weapon.magazineSize)
            {
                return;
            }

            IsReloading = true;
            reloadStartTime = Time.time;
            reloadEndTime = Time.time + weapon.reloadSeconds;
            ReloadStarted?.Invoke();
        }

        private void FinishReload()
        {
            IsReloading = false;
            ammo = weapon.magazineSize;
            PublishAmmo();
            ReloadFinished?.Invoke();
        }

        private bool TryFire()
        {
            if (weapon == null || aimOrigin == null || IsReloading || Time.time < nextFireTime)
            {
                return false;
            }

            if (ammo <= 0)
            {
                Reload();
                return false;
            }

            nextFireTime = Time.time + weapon.ShotInterval;
            ammo--;

            Ray ray = new Ray(aimOrigin.position, aimOrigin.forward);
            Vector3 endPoint = ray.origin + ray.direction * weapon.range;
            Vector3 normal = -ray.direction;
            IDamageable target = null;
            bool hit = false;
            bool killed = false;

            RaycastHit info;
            if (Physics.Raycast(ray, out info, weapon.range, hitMask, QueryTriggerInteraction.Ignore))
            {
                hit = true;
                endPoint = info.point;
                normal = info.normal;
                target = info.collider.GetComponentInParent<IDamageable>();

                if (target != null && applyDamageLocally && target.IsAlive)
                {
                    target.TakeDamage(new DamageInfo(weapon.damage, ownerId, info.point, info.normal));
                    killed = !target.IsAlive;
                }
            }

            Vector3 start = muzzle != null ? muzzle.position : aimOrigin.TransformPoint(0.06f, -0.08f, 0.25f);

            LaserEffects effects = LaserEffects.Instance;
            if (effects != null)
            {
                effects.ShowBeam(start, endPoint, weapon.beamColor, weapon.beamWidth, weapon.beamDuration);
                if (hit)
                {
                    effects.ShowSpark(endPoint, normal, weapon.beamColor, weapon.hitSparkSize, weapon.beamDuration * 2f);
                }
            }

            // Avoid constant vibration on automatic weapons; pulse on kills instead.
            if (!weapon.automatic || killed)
            {
                Haptics.Pulse();
            }

            PublishAmmo();
            ShotFired?.Invoke(new ShotResult(start, endPoint, normal, hit, target, weapon.damage, killed));

            if (ammo <= 0)
            {
                Reload();
            }

            return true;
        }

        private void PublishAmmo()
        {
            if (reportsToHud && weapon != null)
            {
                GameEvents.RaiseAmmoChanged(ammo, weapon.magazineSize);
            }
        }
    }
}
