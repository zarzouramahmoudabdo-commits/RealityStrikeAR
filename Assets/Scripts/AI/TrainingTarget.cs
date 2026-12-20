using System;
using UnityEngine;
using RealityStrike.Combat;

namespace RealityStrike.AI
{
    /// <summary>
    /// Practice target: floating sphere with health, a flash on hit and a small bobbing motion.
    /// Raises <see cref="Destroyed"/> when its health reaches zero.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class TrainingTarget : MonoBehaviour
    {
        private static readonly Color NormalColor = new Color(1f, 0.35f, 0.25f, 1f);
        private static readonly Color HitColor = Color.white;

        private Health health;
        private Renderer targetRenderer;
        private Material material;
        private Vector3 basePosition;
        private float phase;
        private float bobHeight = 0.05f;
        private float flashEndTime;
        private bool flashing;

        /// <summary>Raised when the target is destroyed. Passes this target and the killing damage.</summary>
        public event Action<TrainingTarget, DamageInfo> Destroyed;

        public Health Health
        {
            get { return health; }
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            health.Damaged += OnDamaged;
            health.Died += OnDied;
            health.Configure(60f, true);

            targetRenderer = GetComponent<Renderer>();
            if (targetRenderer != null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    material = new Material(shader);
                    material.color = NormalColor;
                    targetRenderer.sharedMaterial = material;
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

        /// <summary>Places the target and starts its idle motion.</summary>
        public void Spawn(Vector3 position, float height)
        {
            basePosition = position + Vector3.up * height;
            transform.position = basePosition;
            phase = UnityEngine.Random.value * Mathf.PI * 2f;
            health.Revive();
            SetColor(NormalColor);
            gameObject.SetActive(true);
        }

        private void Update()
        {
            phase += Time.deltaTime * 2f;
            transform.position = basePosition + Vector3.up * (Mathf.Sin(phase) * bobHeight);

            if (flashing && Time.time >= flashEndTime)
            {
                flashing = false;
                SetColor(NormalColor);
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
            Destroyed?.Invoke(this, info);
            gameObject.SetActive(false);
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
