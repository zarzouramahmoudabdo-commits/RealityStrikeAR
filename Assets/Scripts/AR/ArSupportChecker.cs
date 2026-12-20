using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace RealityStrike.AR
{
    /// <summary>Result of the AR readiness check.</summary>
    public enum ArReadiness
    {
        Unknown = 0,
        Checking = 1,
        Ready = 2,
        PermissionDenied = 3,
        Unsupported = 4,
        NeedsInstall = 5
    }

    /// <summary>
    /// Handles camera permission and ARCore availability before the AR session starts.
    /// Call <see cref="Run"/> and listen to <see cref="ReadinessChanged"/>.
    /// </summary>
    public sealed class ArSupportChecker : MonoBehaviour
    {
        [SerializeField] private ARSession session;

        /// <summary>Raised whenever <see cref="Readiness"/> changes.</summary>
        public event Action<ArReadiness> ReadinessChanged;

        public ArReadiness Readiness { get; private set; } = ArReadiness.Unknown;

        private Coroutine routine;

        /// <summary>Assigns the AR session at runtime when it is created by code.</summary>
        public void SetSession(ARSession arSession)
        {
            session = arSession;
        }

        /// <summary>Starts (or restarts) the permission and availability check.</summary>
        public void Run()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(CheckRoutine());
        }

        private IEnumerator CheckRoutine()
        {
            SetReadiness(ArReadiness.Checking);

#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                Permission.RequestUserPermission(Permission.Camera);

                float timeout = 60f;
                while (!Permission.HasUserAuthorizedPermission(Permission.Camera) && timeout > 0f)
                {
                    // The app loses focus while the system dialog is shown.
                    timeout -= Time.unscaledDeltaTime;
                    yield return null;
                }

                if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
                {
                    SetReadiness(ArReadiness.PermissionDenied);
                    routine = null;
                    yield break;
                }
            }
#endif

            if (ARSession.state == ARSessionState.None || ARSession.state == ARSessionState.CheckingAvailability)
            {
                yield return ARSession.CheckAvailability();
            }

            if (ARSession.state == ARSessionState.NeedsInstall)
            {
                yield return ARSession.Install();
            }

            switch (ARSession.state)
            {
                case ARSessionState.Unsupported:
                    SetReadiness(ArReadiness.Unsupported);
                    break;
                case ARSessionState.NeedsInstall:
                    SetReadiness(ArReadiness.NeedsInstall);
                    break;
                default:
                    SetReadiness(ArReadiness.Ready);
                    break;
            }

            routine = null;
        }

        /// <summary>Turns the AR session on or off.</summary>
        public void SetSessionEnabled(bool enable)
        {
            if (session != null)
            {
                session.enabled = enable;
            }
        }

        private void SetReadiness(ArReadiness value)
        {
            if (Readiness == value)
            {
                return;
            }

            Readiness = value;
            ReadinessChanged?.Invoke(value);
        }
    }
}
