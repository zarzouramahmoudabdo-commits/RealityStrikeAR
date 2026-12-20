using UnityEngine;

namespace RealityStrike.AR
{
    /// <summary>
    /// Root object of the play arena. Draws a simple floor ring so the player can see
    /// the arena bounds, and offers helpers for random positions inside it.
    /// </summary>
    public sealed class ArenaRoot : MonoBehaviour
    {
        private const int RingSegments = 48;

        private float radius = 1.5f;
        private LineRenderer ring;
        private Material ringMaterial;

        public float Radius
        {
            get { return radius; }
        }

        /// <summary>Places the arena and builds its visual ring.</summary>
        public void Initialize(Vector3 position, Quaternion rotation, float arenaRadius)
        {
            radius = Mathf.Max(0.5f, arenaRadius);
            transform.SetPositionAndRotation(position, rotation);
            BuildRing();
        }

        /// <summary>Random point on the arena floor plane, in world space.</summary>
        public Vector3 RandomFloorPoint(float margin)
        {
            Vector2 p = Random.insideUnitCircle * Mathf.Max(0.1f, radius - margin);
            return transform.TransformPoint(new Vector3(p.x, 0f, p.y));
        }

        /// <summary>Clamps a world position to stay inside the arena radius.</summary>
        public Vector3 ClampInside(Vector3 worldPosition, float margin)
        {
            Vector3 local = transform.InverseTransformPoint(worldPosition);
            Vector2 flat = new Vector2(local.x, local.z);
            float max = Mathf.Max(0.1f, radius - margin);
            if (flat.sqrMagnitude > max * max)
            {
                flat = flat.normalized * max;
                local.x = flat.x;
                local.z = flat.y;
            }

            return transform.TransformPoint(local);
        }

        private void OnDestroy()
        {
            if (ringMaterial != null)
            {
                Destroy(ringMaterial);
            }
        }

        private void BuildRing()
        {
            if (ring == null)
            {
                GameObject go = new GameObject("ArenaRing");
                go.transform.SetParent(transform, false);
                ring = go.AddComponent<LineRenderer>();
                ring.useWorldSpace = false;
                ring.loop = true;
                ring.widthMultiplier = 0.02f;
                ring.alignment = LineAlignment.TransformZ;
                ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                ring.receiveShadows = false;
                ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                Shader shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    ringMaterial = new Material(shader);
                    ring.sharedMaterial = ringMaterial;
                }

                ring.startColor = new Color(0.2f, 0.9f, 1f, 0.9f);
                ring.endColor = ring.startColor;
            }

            ring.positionCount = RingSegments;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = (i / (float)RingSegments) * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }
        }
    }
}
