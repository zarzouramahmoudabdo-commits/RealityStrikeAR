using UnityEngine;
using RealityStrike.AI;
using RealityStrike.AR;
using RealityStrike.Combat;
using RealityStrike.Players;
using RealityStrike.Progression;
using RealityStrike.Settings;

namespace RealityStrike.Core
{
    /// <summary>
    /// Solo Survival: endless waves of enemy drones with rising difficulty.
    /// The round ends when the player dies. Survival time is published through
    /// <see cref="GameEvents.TimeRemainingChanged"/> as ELAPSED seconds (count-up).
    /// </summary>
    public sealed class SurvivalModeController : MonoBehaviour
    {
        private enum RoundPhase
        {
            Idle = 0,
            Intermission = 1,
            Spawning = 2
        }

        private const int MaxAlive = 6;
        private const float SpawnInterval = 0.9f;
        private const int WaveClearBonus = 100;

        [SerializeField] private DroneSpawner spawner;

        private LocalPlayer player;
        private ArenaRoot arena;
        private RoundPhase phase = RoundPhase.Idle;
        private bool running;
        private int wave;
        private int score;
        private int kills;
        private float survivalTime;
        private int lastShownSecond = -1;
        private int remainingToSpawn;
        private float spawnTimer;
        private float intermissionEnd;
        private float difficulty = 1f;

        private int firstWaveCount = 3;
        private int enemiesAddedPerWave = 2;
        private float growthPerWave = 1.12f;
        private float betweenWaves = 4f;
        private int scorePerDrone = 150;

        public int Score
        {
            get { return score; }
        }

        public int Kills
        {
            get { return kills; }
        }

        public int Wave
        {
            get { return wave; }
        }

        public float SurvivalSeconds
        {
            get { return survivalTime; }
        }

        public bool IsRunning
        {
            get { return running; }
        }

        /// <summary>Provides the spawner when created from code.</summary>
        public void SetSpawner(DroneSpawner droneSpawner)
        {
            if (spawner != null)
            {
                spawner.DroneDestroyed -= OnDroneDestroyed;
            }

            spawner = droneSpawner;
            if (spawner != null)
            {
                spawner.DroneDestroyed += OnDroneDestroyed;
            }
        }

        private void OnEnable()
        {
            if (spawner != null)
            {
                spawner.DroneDestroyed -= OnDroneDestroyed;
                spawner.DroneDestroyed += OnDroneDestroyed;
            }
        }

        private void OnDisable()
        {
            if (spawner != null)
            {
                spawner.DroneDestroyed -= OnDroneDestroyed;
            }

            UnsubscribePlayer();
        }

        /// <summary>Starts a new survival round in the given arena.</summary>
        public void BeginRound(ArenaRoot targetArena, LocalPlayer localPlayer)
        {
            if (targetArena == null || localPlayer == null || spawner == null)
            {
                return;
            }

            LoadConfig();
            UnsubscribePlayer();

            arena = targetArena;
            player = localPlayer;
            player.ResetForNewRound();
            player.Health.Died += OnPlayerDied;

            spawner.ClearAll();
            spawner.Configure(arena, player.transform, player.Health);

            wave = 0;
            score = 0;
            kills = 0;
            survivalTime = 0f;
            lastShownSecond = -1;
            difficulty = 1f;
            remainingToSpawn = 0;
            running = true;

            GameEvents.RaiseScoreChanged(score);
            GameEvents.RaiseWaveChanged(wave);
            GameEvents.RaiseTimeRemainingChanged(0f);

            GameManager manager = GameManager.Instance;
            if (manager != null)
            {
                manager.BeginPlaying();
            }

            BeginIntermission(2f);
        }

        /// <summary>Restarts the round in the same arena with the same player.</summary>
        public void Restart()
        {
            if (arena != null && player != null)
            {
                BeginRound(arena, player);
            }
        }

        /// <summary>Stops the round without recording results (for example when returning to the menu).</summary>
        public void StopRound()
        {
            running = false;
            phase = RoundPhase.Idle;
            UnsubscribePlayer();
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

            survivalTime += Time.deltaTime;
            int second = Mathf.FloorToInt(survivalTime);
            if (second != lastShownSecond)
            {
                lastShownSecond = second;
                GameEvents.RaiseTimeRemainingChanged(second);
            }

            if (phase == RoundPhase.Intermission)
            {
                if (Time.time >= intermissionEnd)
                {
                    StartWave();
                }
            }
            else if (phase == RoundPhase.Spawning)
            {
                if (remainingToSpawn > 0)
                {
                    spawnTimer -= Time.deltaTime;
                    if (spawnTimer <= 0f && spawner.AliveCount < MaxAlive)
                    {
                        spawner.Spawn(difficulty);
                        remainingToSpawn--;
                        spawnTimer = SpawnInterval;
                    }
                }
                else if (spawner.AliveCount == 0)
                {
                    OnWaveCleared();
                }
            }
        }

        private void StartWave()
        {
            wave++;
            difficulty = Mathf.Pow(growthPerWave, wave - 1);
            remainingToSpawn = firstWaveCount + (wave - 1) * enemiesAddedPerWave;
            spawnTimer = 0f;
            phase = RoundPhase.Spawning;

            GameEvents.RaiseWaveChanged(wave);
            GameEvents.RaiseToast(Localization.Get("hud_wave") + " " + wave);
        }

        private void OnWaveCleared()
        {
            score += WaveClearBonus * wave;
            GameEvents.RaiseScoreChanged(score);
            BeginIntermission(betweenWaves);
        }

        private void BeginIntermission(float delay)
        {
            phase = RoundPhase.Intermission;
            intermissionEnd = Time.time + delay;
        }

        private void OnDroneDestroyed(DroneEnemy drone, DamageInfo info)
        {
            if (!running)
            {
                return;
            }

            kills++;
            score += scorePerDrone;
            GameEvents.RaiseScoreChanged(score);
        }

        private void OnPlayerDied(DamageInfo info)
        {
            EndRound();
        }

        private void EndRound()
        {
            if (!running)
            {
                return;
            }

            running = false;
            phase = RoundPhase.Idle;
            if (spawner != null)
            {
                spawner.ClearAll();
            }

            ProgressionManager.RecordMatch(new MatchSummary(GameMode.SoloSurvival, score, kills, wave, survivalTime));

            GameManager manager = GameManager.Instance;
            if (manager != null)
            {
                manager.EndGame();
            }
        }

        private void UnsubscribePlayer()
        {
            if (player != null && player.Health != null)
            {
                player.Health.Died -= OnPlayerDied;
            }
        }

        private void LoadConfig()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null || manager.Config == null)
            {
                return;
            }

            firstWaveCount = manager.Config.firstWaveEnemyCount;
            enemiesAddedPerWave = manager.Config.enemiesAddedPerWave;
            growthPerWave = manager.Config.difficultyGrowthPerWave;
            betweenWaves = manager.Config.timeBetweenWavesSeconds;
            scorePerDrone = manager.Config.scorePerDrone;
        }
    }
}
