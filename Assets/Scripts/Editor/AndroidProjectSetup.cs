using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace RealityStrike.EditorTools
{
    /// <summary>
    /// Applies the Android/AR project configuration automatically when the project
    /// opens (including in Unity Cloud Build) and on demand from the menu.
    /// All operations are idempotent.
    /// </summary>
    public static class AndroidProjectSetup
    {
        public const string BundleId = "com.zarzour.realitystrikear";
        private const string CompanyName = "Zarzour";
        private const string ProductName = "RealityStrikeAR";

        [InitializeOnLoadMethod]
        private static void AutoApply()
        {
            EditorApplication.delayCall += Apply;
        }

        /// <summary>Entry point usable as a Cloud Build pre-export method.</summary>
        public static void ConfigureForCloudBuild()
        {
            Apply();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("RealityStrike/Apply Android Settings")]
        public static void Apply()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);

            // ARCore requires Android 7.0 (API 24) or newer.
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.Android.forceInternetPermission = true;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

            if (PlayerSettings.Android.bundleVersionCode < 1)
            {
                PlayerSettings.Android.bundleVersionCode = 1;
            }

            EnableBothInputSystems();
            Debug.Log("[RealityStrike] Android project settings applied.");
        }

        /// <summary>
        /// Sets the active input handler to "Both" (2) so the Input System package works.
        /// Unity may require an editor restart the first time this value changes.
        /// </summary>
        private static void EnableBothInputSystems()
        {
            try
            {
                Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets == null || assets.Length == 0)
                {
                    return;
                }

                SerializedObject serialized = new SerializedObject(assets[0]);
                SerializedProperty handler = serialized.FindProperty("activeInputHandler");
                if (handler != null && handler.intValue != 2)
                {
                    handler.intValue = 2;
                    serialized.ApplyModifiedProperties();
                    Debug.Log("[RealityStrike] Active Input Handler set to Both. Restart may be required.");
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("[RealityStrike] Could not set Input Handler: " + exception.Message);
            }
        }
    }
}
