using System;
using System.Collections.Generic;
using UnityEngine;
using RealityStrike.AR;
using RealityStrike.Combat;

namespace RealityStrike.AI
{
    /// <summary>Creates and recycles enemy drones. Drones are built from primitives (no prefab needed).</summary>
    public sealed class DroneSpawner : MonoBehaviour
    {
        private readonly List<DroneEnemy> drones = new List<DroneEnemy>(12);
        private ArenaRoot arena;
        private Transform playerTransform;
        private IDamageable playerTarget;

        /// <summary>Raised when any drone is destroyed.</summary>
        public event Action<DroneEnemy, DamageInfo> DroneDestroyed;

        /// <summary>Number of drones currently active.</summary>
        public int AliveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < drones.Count; i++)
                {
                    if (drones[i] != null && drones[i].gameObject.activeSelf)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Sets the arena and the player the drones will attack.</summary>
        public void Configure(ArenaRoot arenaRoot, Transform player, IDamageable target)
        {
            arena = arenaRoot;
            playerTransform = player;
            playerTarget = target;
        }

        /// <summary>Spawns one drone on the arena rim. Returns null when not configured.</summary>
        public DroneEnemy Spawn(float difficulty)
        {
            if (arena == null || playerTransform == null)
            {
                return null;
            }

            DroneEnemy drone = FindInactive();
            if (drone == null)
            {
                drone = CreateDrone();
            }

            float angle = UnityEngine.Random.value * Mathf.PI * 2f;
            float rim = Mathf.Max(0.3f, arena.Radius - 0.2f);
            Vector3 local = new Vector3(Mathf.Cos(angle) * rim, 0f, Mathf.Sin(angle) * rim);
            drone.Initialize(arena, playerTransform, playerTarget, difficulty, arena.transform.TransformPoint(local));
            return drone;
        }

        /// <summary>Deactivates every drone.</summary>
        public void ClearAll()
        {
            for (int i = 0; i < drones.Count; i++)
            {
                if (drones[i] != null)
                {
                    drones[i].gameObject.SetActive(false);
                }
            }
        }

        private DroneEnemy FindInactive()
        {
            for (int i = 0; i < drones.Count; i++)
            {
                if (drones[i] != null && !drones[i].gameObject.activeSelf)
                {
                    return drones[i];
                }
            }

            return null;
        }

        private DroneEnemy CreateDrone()
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "DroneEnemy";
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * 0.25f;
            go.AddComponent<Health>();
            DroneEnemy drone = go.AddComponent<DroneEnemy>();
            drone.Destroyed += OnDroneDestroyed;
            drones.Add(drone);
            return drone;
        }

        private void OnDroneDestroyed(DroneEnemy drone, DamageInfo info)
        {
            DroneDestroyed?.Invoke(drone, info);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < drones.Count; i++)
            {
                if (drones[i] != null)
                {
                    drones[i].Destroyed -= OnDroneDestroyed;
                }
            }
        }
    }
}
