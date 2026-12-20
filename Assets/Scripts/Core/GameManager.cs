using UnityEngine;
using RealityStrike.Settings;

namespace RealityStrike.Core
{
    /// <summary>
    /// Persistent application-level manager. Owns the flow state, the selected
    /// mode and global runtime configuration. Contains no gameplay logic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private GameSettings settings;

        /// <summary>Singleton instance, available after Awake.</summary>
        public static GameManager Instance { get; private set; }

        /// <summary>Runtime configuration. Falls back to defaults when no asset is assigned.</summary>
        public GameSettings Config { get; private set; }

        public GameMode CurrentMode { get; private set; } = GameMode.None;
        public GameFlowState State { get; private set; } = GameFlowState.Boot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Config = settings != null ? settings : ScriptableObject.CreateInstance<GameSettings>();

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            UserSettings.ApplyQuality();
            Application.lowMemory += OnLowMemory;
        }

        private void OnDestroy()
        {
            if (Instance != this)
            {
                return;
            }

            Application.lowMemory -= OnLowMemory;
            Time.timeScale = 1f;
            Instance = null;
        }

        /// <summary>Moves the application to a new flow state and notifies listeners.</summary>
        public void SetState(GameFlowState newState)
        {
            if (State == newState)
            {
                return;
            }

            State = newState;
            GameEvents.RaiseFlowStateChanged(newState);
        }

        /// <summary>Selects a mode and moves to the setup (permission/AR check) state.</summary>
        public void StartMode(GameMode mode)
        {
            CurrentMode = mode;
            Time.timeScale = 1f;
            SetState(GameFlowState.Setup);
        }

        /// <summary>Call once the arena is placed and the round begins.</summary>
        public void BeginPlaying()
        {
            Time.timeScale = 1f;
            SetState(GameFlowState.Playing);
        }

        public void Pause()
        {
            if (State != GameFlowState.Playing)
            {
                return;
            }

            Time.timeScale = 0f;
            SetState(GameFlowState.Paused);
        }

        public void Resume()
        {
            if (State != GameFlowState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            SetState(GameFlowState.Playing);
        }

        public void EndGame()
        {
            Time.timeScale = 1f;
            SetState(GameFlowState.GameOver);
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            CurrentMode = GameMode.None;
            SetState(GameFlowState.Menu);
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused)
            {
                return;
            }

            UserSettings.Save();
            Pause();
        }

        private void OnApplicationQuit()
        {
            UserSettings.Save();
        }

        private static void OnLowMemory()
        {
            Resources.UnloadUnusedAssets();
        }
    }
}
