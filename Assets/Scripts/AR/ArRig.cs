using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace RealityStrike.AR
{
    /// <summary>
    /// Builds the whole AR rig from code: ARSession, XR Origin, AR camera (with background and
    /// pose driver), plane and raycast managers, plane visualisation, support checker and
    /// placement controller. The session starts disabled; enable it with the checker.
    /// </summary>
    public sealed class ArRig : MonoBehaviour
    {
        private Material planeMaterial;
        private bool planeVisuals;

        public ARSession Session { get; private set; }
        public XROrigin Origin { get; private set; }
        public Camera ArCamera { get; private set; }
        public ARPlaneManager PlaneManager { get; private set; }
        public ARRaycastManager RaycastManager { get; private set; }
        public ArSupportChecker Checker { get; private set; }
        public ArPlacementController Placement { get; private set; }

        /// <summary>Creates every AR object. Safe to call once; later calls do nothing.</summary>
        public void Build(float arenaRadius)
        {
            if (ArCamera != null)
            {
                return;
            }

            BuildSession();
            BuildOrigin();

            Checker = gameObject.AddComponent<ArSupportChecker>();
            Checker.SetSession(Session);

            Placement = gameObject.AddComponent<ArPlacementController>();
            Placement.Configure(RaycastManager, PlaneManager, ArCamera, arenaRadius);
        }

        /// <summary>Shows or hides the detected plane meshes (including planes found later).</summary>
        public void SetPlaneVisuals(bool visible)
        {
            planeVisuals = visible;
            if (PlaneManager == null)
            {
                return;
            }

            foreach (ARPlane plane in PlaneManager.trackables)
            {
                MeshRenderer meshRenderer = plane.GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                {
                    meshRenderer.enabled = visible;
                }
            }
        }

        private void OnDestroy()
        {
            if (PlaneManager != null)
            {
                PlaneManager.trackablesChanged.RemoveListener(OnPlanesChanged);
            }

            if (planeMaterial != null)
            {
                Destroy(planeMaterial);
            }
        }

        private void BuildSession()
        {
            GameObject go = new GameObject("AR Session");
            Session = go.AddComponent<ARSession>();
            go.AddComponent<ARInputManager>();
            // Stay off until the permission and availability check has passed.
            Session.enabled = false;
        }

        private void BuildOrigin()
        {
            // Everything is assembled while the hierarchy is inactive so components start with their final settings.
            GameObject originGo = new GameObject("XR Origin");
            originGo.SetActive(false);
            Origin = originGo.AddComponent<XROrigin>();

            GameObject offset = new GameObject("Camera Offset");
            offset.transform.SetParent(originGo.transform, false);

            GameObject cameraGo = new GameObject("AR Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(offset.transform, false);

            ArCamera = cameraGo.AddComponent<Camera>();
            ArCamera.clearFlags = CameraClearFlags.SolidColor;
            ArCamera.backgroundColor = Color.black;
            ArCamera.nearClipPlane = 0.1f;
            ArCamera.farClipPlane = 20f;

            cameraGo.AddComponent<AudioListener>();
            cameraGo.AddComponent<ARCameraManager>();
            cameraGo.AddComponent<ARCameraBackground>();

            TrackedPoseDriver driver = cameraGo.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(MakeAction("Position", "Vector3",
                "<XRHMD>/centerEyePosition", "<HandheldARInputDevice>/devicePosition"));
            driver.rotationInput = new InputActionProperty(MakeAction("Rotation", "Quaternion",
                "<XRHMD>/centerEyeRotation", "<HandheldARInputDevice>/deviceRotation"));
            driver.trackingStateInput = new InputActionProperty(MakeAction("Tracking State", "Integer",
                "<XRHMD>/trackingState", "<HandheldARInputDevice>/trackingState"));

            Origin.Origin = originGo;
            Origin.CameraFloorOffsetObject = offset;
            Origin.Camera = ArCamera;

            PlaneManager = originGo.AddComponent<ARPlaneManager>();
            PlaneManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            PlaneManager.trackablesChanged.AddListener(OnPlanesChanged);

            RaycastManager = originGo.AddComponent<ARRaycastManager>();

            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                planeMaterial = new Material(shader);
                planeMaterial.color = new Color(0.2f, 0.9f, 1f, 0.18f);
            }

            originGo.SetActive(true);
        }

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            foreach (ARPlane plane in args.added)
            {
                Decorate(plane);
            }
        }

        private void Decorate(ARPlane plane)
        {
            if (plane == null || plane.GetComponent<ARPlaneMeshVisualizer>() != null)
            {
                return;
            }

            // The visualizer requires a MeshFilter and adds it automatically.
            plane.gameObject.AddComponent<ARPlaneMeshVisualizer>();

            MeshRenderer meshRenderer = plane.GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                meshRenderer = plane.gameObject.AddComponent<MeshRenderer>();
            }

            meshRenderer.sharedMaterial = planeMaterial;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            meshRenderer.enabled = planeVisuals;
        }

        private static InputAction MakeAction(string actionName, string expectedControl, string first, string second)
        {
            InputAction action = new InputAction(actionName, InputActionType.Value, null, null, null, expectedControl);
            action.AddBinding(first);
            action.AddBinding(second);
            return action;
        }
    }
}
