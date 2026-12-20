using UnityEngine;
using RealityStrike.AI;
using RealityStrike.AR;
using RealityStrike.Combat;
using RealityStrike.Progression;

namespace RealityStrike.Core
{
    /// <summary>
    /// AR practice mode: timed round where destroyed targets respawn and add score.
    /// Call <see cref="BeginRound"/> after the arena is placed.
    /// </summary>
    public sealed class PracticeModeController : MonoBehaviour
    {
        [SerializeField] private TargetSpawner spawner;

        private ArenaRoot arena;
        private float timeRemaining;
        private int score;
        private int hits;
        private int targetCount = 6;
        private float duration = 120f;
        private int scorePerTarget = 100;
        private bool running;
        private int lastShownSecond = -1;

        public int Score
        {
            get { return score; }
        }

        /// <summary>Number of targets destroyed this round.</summary>
        public int Hits
        {
            get { return hits; }
        }

        public bool IsRunning
        {
            get { return running; }
        }

        /// <summary>Provides the spawner when created from code.</summary>
        public void SetSpawner(TargetSpawner targetSpawner)
        {
            if (spawner != null)
            {
                spawner.TargetDestroyed -= OnTargetDestroyed;
            }

            spawner = targetSpawner;
            if (spawner != null)
            {
                spawner.TargetDestroyed += OnTargetDestroyed;
            }
        }

        private void OnEnable()
        {
            if (spawner != null)
            {
                spawner.TargetDestroyed -= OnTargetDestroyed;
                spawner.TargetDestroyed += OnTargetDestroyed;
            }
        }

        private void OnDisable()
        {
            if (spawner != null)
            {
                spawner.TargetDestroyed -= OnTargetDestroyed;
            }
        }

        /// <summary>Starts a new round inside the given arena.</summary>
        public void BeginRound(ArenaRoot targetArena)
        {
            if (targetArena == null || spawner == null)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager != null && manager.Config != null)
            {
                duration = manager.Config.practiceDurationSeconds;
                targetCount = manager.Config.practiceTargetCount;
                scorePerTarget = manager.Config.scorePerTarget;
            }

            arena = targetArena;
            score = 0;
            hits = 0;
            timeRemaining = duration;
            lastShownSecond = -1;
            running = true;

            spawner.ClearAll();
            spawner.SpawnTargets(arena, targetCount);

            GameEvents.RaiseScoreChanged(score);
            GameEvents.RaiseTimeRemainingChanged(timeRemaining);
            if (manager != null)
            {
                manager.BeginPlaying();
            }
        }

        /// <summary>Restarts the round in the same arena.</summary>
        public void Restart()
        {
            if (arena != null)
            {
                BeginRound(arena);
            }
        }

        /// <summary>Stops the round and removes targets without ending the application flow.</summary>
        public void StopRound()
        {
            running = false;
            if (spawner != null)
            {
                spawner.ClearAll();
            }
        }

        private void Update()
        {
            if (!running)
            {
                return;
            }

            timeRemaining -= Time.deltaTime;
            int second = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
            if (second != lastShownSecond)
            {
                lastShownSecond = second;
                GameEvents.RaiseTimeRemainingChanged(second);
            }

            if (timeRemaining <= 0f)
            {
                running = false;
                if (spawner != null)
                {
                    spawner.ClearAll();
                }

                ProgressionManager.RecordMatch(new MatchSummary(GameMode.ArPractice, score, hits, 0, duration));

                GameManager manager = GameManager.Instance;
                if (manager != null)
                {
                    manager.EndGame();
                }
            }
        }

        private void OnTargetDestroyed(TrainingTarget target, DamageInfo info)
        {
            if (!running)
            {
                return;
            }

            hits++;
            score += scorePerTarget;
            GameEvents.RaiseScoreChanged(score);
            spawner.SpawnOne();
        }
    }
}
