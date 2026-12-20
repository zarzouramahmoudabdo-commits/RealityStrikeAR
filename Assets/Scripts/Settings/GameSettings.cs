using UnityEngine;

namespace RealityStrike.Settings
{
    /// <summary>Designer-tunable gameplay configuration stored as a ScriptableObject.</summary>
    [CreateAssetMenu(fileName = "GameSettings", menuName = "RealityStrike/Game Settings")]
    public sealed class GameSettings : ScriptableObject
    {
        [Header("Player")]
        [Min(1f)] public float playerMaxHealth = 100f;
        [Min(0f)] public float respawnDelaySeconds = 3f;
        [Min(0f)] public float shieldDurationSeconds = 5f;
        [Min(0f)] public float shieldCooldownSeconds = 20f;

        [Header("AR Practice")]
        [Min(10f)] public float practiceDurationSeconds = 120f;
        [Min(1)] public int practiceTargetCount = 6;
        [Min(0.5f)] public float arenaRadiusMeters = 1.5f;

        [Header("Solo Survival")]
        [Min(1)] public int firstWaveEnemyCount = 3;
        [Min(0)] public int enemiesAddedPerWave = 2;
        [Min(1f)] public float difficultyGrowthPerWave = 1.12f;
        [Min(0f)] public float timeBetweenWavesSeconds = 4f;

        [Header("Multiplayer")]
        [Min(30f)] public float matchDurationSeconds = 300f;
        [Range(2, 8)] public int maxPlayers = 4;
        public ushort defaultPort = 7777;

        [Header("Scoring")]
        [Min(0)] public int scorePerTarget = 100;
        [Min(0)] public int scorePerDrone = 150;
        [Min(0)] public int scorePerPlayerElimination = 250;
        [Min(0f)] public float xpPerScorePoint = 0.1f;

        private void OnValidate()
        {
            playerMaxHealth = Mathf.Max(1f, playerMaxHealth);
            practiceTargetCount = Mathf.Max(1, practiceTargetCount);
            firstWaveEnemyCount = Mathf.Max(1, firstWaveEnemyCount);
        }
    }
}
