using System;
using UnityEngine;

namespace RealityStrike.Core
{
    /// <summary>
    /// Lightweight static event hub that decouples gameplay systems from the UI.
    /// Gameplay code calls the Raise methods; UI code subscribes to the events.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GameFlowState> FlowStateChanged;
        public static event Action<int> ScoreChanged;
        public static event Action<float, float> PlayerHealthChanged;
        public static event Action<int, int> AmmoChanged;
        public static event Action<int> WaveChanged;
        public static event Action<float> TimeRemainingChanged;
        public static event Action<string> ToastRequested;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners()
        {
            FlowStateChanged = null;
            ScoreChanged = null;
            PlayerHealthChanged = null;
            AmmoChanged = null;
            WaveChanged = null;
            TimeRemainingChanged = null;
            ToastRequested = null;
        }

        public static void RaiseFlowStateChanged(GameFlowState state)
        {
            FlowStateChanged?.Invoke(state);
        }

        public static void RaiseScoreChanged(int score)
        {
            ScoreChanged?.Invoke(score);
        }

        public static void RaisePlayerHealthChanged(float current, float max)
        {
            PlayerHealthChanged?.Invoke(current, max);
        }

        public static void RaiseAmmoChanged(int current, int magazine)
        {
            AmmoChanged?.Invoke(current, magazine);
        }

        public static void RaiseWaveChanged(int wave)
        {
            WaveChanged?.Invoke(wave);
        }

        public static void RaiseTimeRemainingChanged(float seconds)
        {
            TimeRemainingChanged?.Invoke(seconds);
        }

        public static void RaiseToast(string message)
        {
            ToastRequested?.Invoke(message);
        }
    }
}
