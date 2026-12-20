using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using RealityStrike.Core;

namespace RealityStrike.EditorTools
{
    /// <summary>
    /// Prepares the project for building without any manual Unity Editor work:
    /// Android settings, the main scene (GameManager + GameApp), build settings and the ARCore loader.
    /// All steps are idempotent. Use <see cref="PrepareForBuild"/> as the Cloud Build pre-export method.
    /// </summary>
    public static class ProjectBootstrap
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string XrFolder = "Assets/XR";
        private const string XrAssetPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";
        private const string XrSettingsKey = "com.unity.xr.management.loader_settings";
        private const string ArCoreLoaderType = "UnityEngine.XR.ARCore.ARCoreLoader";

        [InitializeOnLoadMethod]
        private static void AutoRun()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    return;
                }

                EnsureAll();
            };
        }

        /// <summary>Cloud Build pre-export entry point.</summary>
        public static void PrepareForBuild()
        {
            EnsureAll();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("RealityStrike/Prepare Project (Scene + ARCore)")]
        public static void EnsureAll()
        {
            Run("Android settings", AndroidProjectSetup.Apply);
            Run("main scene", EnsureMainScene);
            Run("ARCore loader", EnsureArCoreLoader);
        }

        private static void Run(string stepName, Action step)
        {
            try
            {
                step();
            }
            catch (Exception exception)
            {
                Debug.LogError("[RealityStrike] Step failed (" + stepName + "): " + exception);
            }
        }

        private static void EnsureMainScene()
        {
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory("Assets/Scenes");

                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                GameObject root = new GameObject("GameRoot");
                SceneManager.MoveGameObjectToScene(root, scene);
                root.AddComponent<GameManager>();
                root.AddComponent<GameApp>();

                bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
                if (SceneManager.sceneCount > 1)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }

                if (!saved)
                {
                    Debug.LogError("[RealityStrike] Could not save " + ScenePath);
                    return;
                }

                AssetDatabase.Refresh();
                Debug.Log("[RealityStrike] Created " + ScenePath);
            }

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == ScenePath)
                {
                    if (!scenes[i].enabled)
                    {
                        scenes[i].enabled = true;
                        EditorBuildSettings.scenes = scenes;
                    }

                    return;
                }
            }

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[scenes.Length + 1];
            Array.Copy(scenes, updated, scenes.Length);
            updated[scenes.Length] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = updated;
            Debug.Log("[RealityStrike] Added " + ScenePath + " to build settings.");
        }

        private static void EnsureArCoreLoader()
        {
            const BuildTargetGroup group = BuildTargetGroup.Android;

            XRGeneralSettingsPerBuildTarget perTarget = null;
            EditorBuildSettings.TryGetConfigObject(XrSettingsKey, out perTarget);

            if (perTarget == null)
            {
                if (!AssetDatabase.IsValidFolder(XrFolder))
                {
                    AssetDatabase.CreateFolder("Assets", "XR");
                }

                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, XrAssetPath);
                EditorBuildSettings.AddConfigObject(XrSettingsKey, perTarget, true);
            }

            XRGeneralSettings general = perTarget.SettingsForBuildTarget(group);
            if (general == null)
            {
                general = ScriptableObject.CreateInstance<XRGeneralSettings>();
                general.name = "Android Settings";
                perTarget.SetSettingsForBuildTarget(group, general);
                AssetDatabase.AddObjectToAsset(general, perTarget);
            }

            XRManagerSettings managerSettings = general.AssignedSettings;
            if (managerSettings == null)
            {
                managerSettings = ScriptableObject.CreateInstance<XRManagerSettings>();
                managerSettings.name = "Android Providers";
                general.AssignedSettings = managerSettings;
                AssetDatabase.AddObjectToAsset(managerSettings, perTarget);
            }

            bool alreadyAssigned = false;
            foreach (XRLoader loader in managerSettings.activeLoaders)
            {
                if (loader != null && loader.GetType().Name == "ARCoreLoader")
                {
                    alreadyAssigned = true;
                    break;
                }
            }

            if (alreadyAssigned)
            {
                return;
            }

            bool assigned = XRPackageMetadataStore.AssignLoader(managerSettings, ArCoreLoaderType, group);
            EditorUtility.SetDirty(perTarget);
            EditorUtility.SetDirty(general);
            EditorUtility.SetDirty(managerSettings);
            AssetDatabase.SaveAssets();

            if (assigned)
            {
                Debug.Log("[RealityStrike] ARCore loader enabled for Android.");
            }
            else
            {
                Debug.LogError("[RealityStrike] Could not assign the ARCore loader.");
            }
        }
    }
}
