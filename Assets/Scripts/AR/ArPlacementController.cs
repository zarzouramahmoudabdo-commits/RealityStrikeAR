using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace RealityStrike.AR
{
    /// <summary>
    /// Detects horizontal planes, shows a placement indicator at the screen centre and
    /// places the arena when <see cref="ConfirmPlacement"/> is called (UI button) or the
    /// screen is tapped while <see cref="TapToPlace"/> is true.
    /// </summary>
    public sealed class ArPlacementController : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private Camera arCamera;
        [SerializeField] private float arenaRadius = 1.5f;

        private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>(8);

        private GameObject indicator;
        private Material indicatorMaterial;
        private Pose lastPose;
        private bool hasValidPose;
        private bool placementActive;
        private ArenaRoot arena;

        /// <summary>When true, tapping the screen confirms placement.</summary>
        public bool TapToPlace { get; set; }

        /// <summary>Raised when the arena has been placed.</summary>
        public event Action<ArenaRoot> ArenaPlaced;

        /// <summary>Raised when a valid surface becomes available or is lost.</summary>
        public event Action<bool> SurfaceAvailabilityChanged;

        public ArenaRoot Arena
        {
            get { return arena; }
        }

        public bool HasValidSurface
        {
            get { return hasValidPose; }
        }

        /// <summary>Provides scene references when the AR rig is created from code.</summary>
        public void Configure(ARRaycastManager raycast, ARPlaneManager planes, Camera camera, float radius)
        {
            raycastManager = raycast;
            planeManager = planes;
            arCamera = camera;
            arenaRadius = radius;
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
        }

        private void OnDisable()
        {
            EnhancedTouchSupport.Disable();
            SetIndicatorVisible(false);
        }

        private void OnDestroy()
        {
            if (indicatorMaterial != null)
            {
                Destroy(indicatorMaterial);
            }
        }

        /// <summary>Starts the placement phase: planes visible, indicator following the view centre.</summary>
        public void BeginPlacement()
        {
            if (arena != null)
            {
                Destroy(arena.gameObject);
                arena = null;
            }

            placementActive = true;
            hasValidPose = false;
            SetPlanesVisible(true);
        }

        /// <summary>Stops placement, hides the indicator and planes.</summary>
        public void EndPlacement()
        {
            placementActive = false;
            SetIndicatorVisible(false);
            SetPlanesVisible(false);
        }

        /// <summary>Removes the placed arena.</summary>
        public void ClearArena()
        {
            if (arena != null)
            {
                Destroy(arena.gameObject);
                arena = null;
            }
        }

        /// <summary>Places the arena at the current indicator pose. Returns false when no surface is available.</summary>
        public bool ConfirmPlacement()
        {
            if (!placementActive || !hasValidPose)
            {
                return false;
            }

            if (arena == null)
            {
                GameObject go = new GameObject("Arena");
                arena = go.AddComponent<ArenaRoot>();
            }

            // Keep the arena upright and facing the player.
            Vector3 toCamera = arCamera != null ? arCamera.transform.position - lastPose.position : Vector3.back;
            toCamera.y = 0f;
            Quaternion rotation = toCamera.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(toCamera.normalized, Vector3.up)
                : Quaternion.identity;

            arena.Initialize(lastPose.position, rotation, arenaRadius);
            EndPlacement();
            ArenaPlaced?.Invoke(arena);
            return true;
        }

        private void Update()
        {
            if (!placementActive || raycastManager == null || arCamera == null)
            {
                return;
            }

            UpdateIndicator();

            if (TapToPlace && hasValidPose && Touch.activeTouches.Count > 0)
            {
                Touch touch = Touch.activeTouches[0];
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    ConfirmPlacement();
                }
            }
        }

        private void UpdateIndicator()
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            bool found = false;

            if (raycastManager.Raycast(center, Hits, TrackableType.PlaneWithinPolygon))
            {
                for (int i = 0; i < Hits.Count; i++)
                {
                    ARPlane plane = planeManager != null ? planeManager.GetPlane(Hits[i].trackableId) : null;
                    if (plane == null || plane.alignment == PlaneAlignment.HorizontalUp)
                    {
                        lastPose = Hits[i].pose;
                        found = true;
                        break;
                    }
                }
            }

            if (found != hasValidPose)
            {
                hasValidPose = found;
                SurfaceAvailabilityChanged?.Invoke(found);
            }

            if (found)
            {
                EnsureIndicator();
                indicator.transform.SetPositionAndRotation(lastPose.position, Quaternion.Euler(0f, lastPose.rotation.eulerAngles.y, 0f));
                indicator.transform.localScale = new Vector3(arenaRadius * 2f, 0.005f, arenaRadius * 2f);
            }

            SetIndicatorVisible(found);
        }

        private void EnsureIndicator()
        {
            if (indicator != null)
            {
                return;
            }

            indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            indicator.name = "PlacementIndicator";
            Collider col = indicator.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                indicatorMaterial = new Material(shader);
                indicatorMaterial.color = new Color(0.2f, 0.9f, 1f, 0.35f);
                indicator.GetComponent<Renderer>().sharedMaterial = indicatorMaterial;
            }
        }

        private void SetIndicatorVisible(bool visible)
        {
            if (indicator != null && indicator.activeSelf != visible)
            {
                indicator.SetActive(visible);
            }
        }

        private void SetPlanesVisible(bool visible)
        {
            if (planeManager == null)
            {
                return;
            }

            planeManager.enabled = true;
            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(visible);
            }
        }
    }
}
