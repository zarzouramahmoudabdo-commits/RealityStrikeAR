using System.Collections.Generic;
using UnityEngine;

namespace RealityStrike.Weapons
{
    /// <summary>
    /// Pooled laser beams and hit sparks, both drawn with LineRenderers.
    /// Created automatically on first use. Disabled while nothing is visible.
    /// </summary>
    public sealed class LaserEffects : MonoBehaviour
    {
        private struct ActiveLine
        {
            public LineRenderer line;
            public float startTime;
            public float duration;
            public float baseWidth;
        }

        private const int PrewarmCount = 24;
        private const int MaxActive = 64;

        private static LaserEffects instance;
        private static bool quitting;

        private readonly Stack<LineRenderer> pool = new Stack<LineRenderer>(PrewarmCount);
        private readonly List<ActiveLine> active = new List<ActiveLine>(PrewarmCount);
        private Material material;

        /// <summary>Shared instance. Returns null while the application is quitting.</summary>
        public static LaserEffects Instance
        {
            get
            {
                if (instance == null && !quitting)
                {
                    GameObject go = new GameObject("LaserEffects");
                    instance = go.AddComponent<LaserEffects>();
                }

                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
            quitting = false;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            material = CreateMaterial();

            for (int i = 0; i < PrewarmCount; i++)
            {
                LineRenderer line = CreateLine();
                line.gameObject.SetActive(false);
                pool.Push(line);
            }

            enabled = false;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }

            if (material != null)
            {
                Destroy(material);
            }
        }

        private void OnApplicationQuit()
        {
            quitting = true;
        }

        private void Update()
        {
            float now = Time.time;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                ActiveLine entry = active[i];
                if (entry.line == null)
                {
                    active.RemoveAt(i);
                    continue;
                }

                float progress = (now - entry.startTime) / entry.duration;
                if (progress >= 1f)
                {
                    entry.line.gameObject.SetActive(false);
                    pool.Push(entry.line);
                    active.RemoveAt(i);
                }
                else
                {
                    entry.line.widthMultiplier = entry.baseWidth * (1f - progress);
                }
            }

            if (active.Count == 0)
            {
                enabled = false;
            }
        }

        /// <summary>Shows a laser beam between two world points.</summary>
        public void ShowBeam(Vector3 from, Vector3 to, Color color, float width, float duration)
        {
            LineRenderer line = Acquire(color, width, duration);
            if (line == null)
            {
                return;
            }

            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }

        /// <summary>Shows a small glowing dot where a shot hit a surface.</summary>
        public void ShowSpark(Vector3 point, Vector3 normal, Color color, float size, float duration)
        {
            LineRenderer line = Acquire(color, size, duration);
            if (line == null)
            {
                return;
            }

            // Two almost identical points with round caps render as a view-aligned dot.
            line.SetPosition(0, point);
            line.SetPosition(1, point + normal * 0.002f);
        }

        private LineRenderer Acquire(Color color, float width, float duration)
        {
            if (active.Count >= MaxActive)
            {
                return null;
            }

            LineRenderer line = null;
            while (pool.Count > 0 && line == null)
            {
                line = pool.Pop();
            }

            if (line == null)
            {
                line = CreateLine();
            }

            line.startColor = color;
            line.endColor = color;
            line.widthMultiplier = width;
            line.gameObject.SetActive(true);

            ActiveLine entry;
            entry.line = line;
            entry.startTime = Time.time;
            entry.duration = Mathf.Max(0.01f, duration);
            entry.baseWidth = width;
            active.Add(entry);

            enabled = true;
            return line;
        }

        private LineRenderer CreateLine()
        {
            GameObject go = new GameObject("Line");
            go.transform.SetParent(transform, false);

            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 1f;
            line.endWidth = 1f;
            line.numCapVertices = 6;
            line.alignment = LineAlignment.View;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = material;
            return line;
        }

        private static Material CreateMaterial()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            if (shader == null)
            {
                Debug.LogWarning("[RealityStrike] No unlit shader found for lasers.");
                return null;
            }

            return new Material(shader);
        }
    }
}
