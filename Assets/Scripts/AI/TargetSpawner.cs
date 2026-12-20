using System;
using System.Collections.Generic;
using UnityEngine;
using RealityStrike.AR;
using RealityStrike.Combat;

namespace RealityStrike.AI
{
    /// <summary>
    /// Creates and recycles practice targets inside the arena. Targets are built from
    /// primitives so no prefab is required.
    /// </summary>
    public sealed class TargetSpawner : MonoBehaviour
    {
        private readonly List<TrainingTarget> targets = new List<TrainingTarget>(16);
        private ArenaRoot arena;

        /// <summary>Raised when any spawned target is destroyed.</summary>
        public event Action<TrainingTarget, DamageInfo> TargetDestroyed;

        /// <summary>Number of targets currently alive.</summary>
        public int AliveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < targets.Count; i++)
                {
                    if (targets[i] != null && targets[i].Health.IsAlive)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Spawns the given number of targets in the arena, reusing inactive ones.</summary>
        public void SpawnTargets(ArenaRoot targetArena, int count)
        {
            arena = targetArena;
            if (arena == null)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                SpawnOne();
            }
        }

        /// <summary>Respawns a single target (used by endless practice).</summary>
        public void SpawnOne()
        {
            if (arena == null)
            {
                return;
            }

            TrainingTarget target = FindInactive();
            if (target == null)
            {
                target = CreateTarget();
            }

            Vector3 floorPoint = arena.RandomFloorPoint(0.2f);
            target.Spawn(floorPoint, UnityEngine.Random.Range(0.3f, 1.4f));
        }

        /// <summary>Hides every target.</summary>
        public void ClearAll()
        {
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null)
                {
                    targets[i].gameObject.SetActive(false);
                }
            }
        }

        private TrainingTarget FindInactive()
        {
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null && !targets[i].gameObject.activeSelf)
                {
                    return targets[i];
                }
            }

            return null;
        }

        private TrainingTarget CreateTarget()
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "TrainingTarget";
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * 0.3f;
            go.AddComponent<Health>();
            TrainingTarget target = go.AddComponent<TrainingTarget>();
            target.Destroyed += OnTargetDestroyed;
            targets.Add(target);
            return target;
        }

        private void OnTargetDestroyed(TrainingTarget target, DamageInfo info)
        {
            TargetDestroyed?.Invoke(target, info);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null)
                {
                    targets[i].Destroyed -= OnTargetDestroyed;
                }
            }
        }
    }
}
