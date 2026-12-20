using UnityEngine;
using RealityStrike.Settings;

namespace RealityStrike.Core
{
    /// <summary>Vibration feedback wrapper that respects the user's setting.</summary>
    public static class Haptics
    {
        /// <summary>Triggers a device vibration on Android when enabled in settings.</summary>
        public static void Pulse()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (UserSettings.VibrationEnabled)
            {
                Handheld.Vibrate();
            }
#endif
        }
    }
}
