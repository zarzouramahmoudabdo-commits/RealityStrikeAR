using System.Collections.Generic;
using UnityEngine;

namespace RealityStrike.Core
{
    /// <summary>
    /// Simple GameObject pool used for projectiles, laser beams and effects
    /// to avoid runtime allocations and garbage collection spikes.
    /// </summary>
    public sealed class GameObjectPool
    {
        private readonly GameObject prefab;
        private readonly Transform parent;
        private readonly Stack<GameObject> inactive;

        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="parent">Parent transform for pooled instances.</param>
        /// <param name="prewarm">Number of instances created up front.</param>
        public GameObjectPool(GameObject prefab, Transform parent, int prewarm)
        {
            this.prefab = prefab;
            this.parent = parent;
            inactive = new Stack<GameObject>(Mathf.Max(prewarm, 4));

            if (prefab == null)
            {
                return;
            }

            for (int i = 0; i < prewarm; i++)
            {
                GameObject instance = Object.Instantiate(prefab, parent);
                instance.SetActive(false);
                inactive.Push(instance);
            }
        }

        /// <summary>Gets an active instance placed at the given pose, or null if no prefab is set.</summary>
        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (prefab == null)
            {
                return null;
            }

            GameObject instance = null;
            while (inactive.Count > 0 && instance == null)
            {
                instance = inactive.Pop();
            }

            if (instance == null)
            {
                instance = Object.Instantiate(prefab, parent);
            }

            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
            return instance;
        }

        /// <summary>Returns an instance to the pool.</summary>
        public void Release(GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            instance.SetActive(false);
            instance.transform.SetParent(parent, false);
            inactive.Push(instance);
        }
    }
}
