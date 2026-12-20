using System;
using UnityEngine;
using RealityStrike.AR;
using RealityStrike.Combat;
using RealityStrike.Core;
using RealityStrike.Weapons;

namespace RealityStrike.AI
{
    /// <summary>
    /// Enemy training drone. Chases the player inside the arena, circles at close range
    /// and fires a red laser after a short visible wind-up. Stats scale with difficulty.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class DroneEnemy : MonoBehaviour
    {
        private enum DroneState
        {
            Moving = 0,
            WindUp = 1
        }

        private const float BaseHealth = 40f;
        private const float BaseSpeed = 0.5f;
        private const float BaseDamage = 6f;
        private const float BaseAttackInterval = 2.2f;
        private const float PreferredDistance = 1.6f;
        private const float AttackRange = 6f;
        private const float WindUpSeconds = 0.5f;

        private static readonly Color NormalColor = new Color(0.7f, 0.2f, 1f, 1f);
        private static readonly Color WindUpColor = new Color(1f, 0.15f, 0.15f, 1f);
        private static readonly Color HitColor = Color.white;

        private Health health;
        private Material material;
        private ArenaRoot arena;
        private Transform playerTransform;
        private IDamageable playerTarget;
        private DroneState state;
        private float stateEndTime;
        private float nextAttackTime;
        private float strafeSign = 1f;
        private float hoverHeight = 1f;
        private float phase;
        private float flashEndTime;
        private bool flashing;
        private float speed = BaseSpeed;
        private float damage = BaseDamage;
        private float attackInterval = BaseAttackInterval;
        private float hitChance = 0.3f;

        /// <summary>Raised when the drone is destroyed (after it has been deactivated).</summary>
        public event Action<DroneEnemy, DamageInfo> Destroyed;

        public Health Health
        {
            get { return health; }
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            health.Damaged += OnDamaged;
            health.Died += OnDied;

            Renderer drawer = GetComponent<Renderer>();
            if (drawer != null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    material = new Material(shader);
                    material.color = NormalColor;
                    drawer.sharedMaterial = material;
                }
            }
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.Damaged -= OnDamaged;
                health.Died -= OnDied;
            }

            if (material != null)
            {
                Destroy(material);
            }
        }

        /// <summary>Prepares the drone for a new life and activates it.</summary>
        /// <param name="arenaRoot">Arena the drone must stay inside.</param>
        /// <param name="player">Transform of the player's head (the AR camera).</param>
        /// <param name="target">Damage receiver of the player.</param>
        /// <param name="difficultyLevel">1 = easiest. Scales health, speed, damage and accuracy.</param>
        /// <param name="spawnPosition">World position to start from (height is adjusted automatically).</param>
        public void Initialize(ArenaRoot arenaRoot, Transform player, IDamageable target,
            float difficultyLevel, Vector3 spawnPosition)
        {
            arena = arenaRoot;
            playerTransform = player;
            playerTarget = target;

            float d = Mathf.Max(1f, difficultyLevel);
            speed = BaseSpeed * Mathf.Min(d, 2.5f);
            damage = BaseDamage * Mathf.Min(d, 3f);
            attackInterval = Mathf.Max(0.9f, BaseAttackInterval / Mathf.Min(d, 2f));
            hitChance = Mathf.Clamp(0.3f + 0.08f * (d - 1f), 0.3f, 0.75f);
            hoverHeight = UnityEngine.Random.Range(0.6f, 1.4f);
            strafeSign = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            phase = UnityEngine.Random.value * Mathf.PI * 2f;

            state = DroneState.Moving;
            flashing = false;
            SetColor(NormalColor);
            nextAttackTime = Time.time + UnityEngine.Random.Range(1f, 2f);

            health.Configure(BaseHealth * d, true);

            if (arena != null)
            {
                spawnPosition.y = arena.transform.position.y + hoverHeight;
            }

            transform.position = spawnPosition;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (arena == null || playerTransform == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            float now = Time.time;
            phase += dt * 2.5f;

            Vector3 position = transform.position;
            Vector3 toPlayer = playerTransform.position - position;
            Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
            float distance = flat.magnitude;
            Vector3 direction = distance > 0.001f ? flat / distance : transform.forward;

            if (state == DroneState.WindUp)
            {
                if (now >= stateEndTime)
                {
                    Fire();
                    state = DroneState.Moving;
                    nextAttackTime = now + attackInterval;
                    if (!flashing)
                    {
                        SetColor(NormalColor);
                    }
                }
            }
            else
            {
                Vector3 move;
                if (distance > PreferredDistance)
                {
                    move = direction * speed;
                }
                else
                {
                    move = Vector3.Cross(Vector3.up, direction) * (strafeSign * speed * 0.6f);
                }

                position += move * dt;
                position = arena.ClampInside(position, 0.1f);

                if (now >= nextAttackTime && distance <= AttackRange)
                {
                    state = DroneState.WindUp;
                    stateEndTime = now + WindUpSeconds;
                    if (!flashing)
                    {
                        SetColor(WindUpColor);
                    }
                }
            }

            float targetY = arena.transform.position.y + hoverHeight + Mathf.Sin(phase) * 0.05f;
            position.y = Mathf.MoveTowards(position.y, targetY, dt);
            transform.position = position;

            if (toPlayer.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(toPlayer);
            }

            if (flashing && now >= flashEndTime)
            {
                flashing = false;
                SetColor(state == DroneState.WindUp ? WindUpColor : NormalColor);
            }
        }

        private void Fire()
        {
            if (playerTarget == null || playerTransform == null || !playerTarget.IsAlive)
            {
                return;
            }

            Vector3 aim = playerTransform.position + Vector3.down * 0.1f;
            bool hit = UnityEngine.Random.value <= hitChance;
            Vector3 end = hit ? aim : aim + UnityEngine.Random.insideUnitSphere * 0.6f;

            LaserEffects effects = LaserEffects.Instance;
            if (effects != null)
            {
                effects.ShowBeam(transform.position, end, WindUpColor, 0.015f, 0.12f);
            }

            if (hit)
            {
                Vector3 normal = (transform.position - aim).normalized;
                playerTarget.TakeDamage(new DamageInfo(damage, -1, aim, normal));
                Haptics.Pulse();
            }
        }

        private void OnDamaged(DamageInfo info)
        {
            flashing = true;
            flashEndTime = Time.time + 0.08f;
            SetColor(HitColor);
        }

        private void OnDied(DamageInfo info)
        {
            gameObject.SetActive(false);
            Destroyed?.Invoke(this, info);
        }

        private void SetColor(Color color)
        {
            if (material != null)
            {
                material.color = color;
            }
        }
    }
}
