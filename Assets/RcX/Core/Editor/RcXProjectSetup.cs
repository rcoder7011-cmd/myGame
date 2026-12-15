using System.Collections.Generic;
using System.IO;
using RcX.Core.Constants;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RcX.Core.Editor
{
    /// <summary>
    /// Editor utilities for configuring RcX Android build settings, PlayerSettings,
    /// build scene ordering, and validating Part 1 project readiness inside Unity 6.
    /// </summary>
    public static class RcXProjectSetup
    {
        private static readonly string[] RequiredScenes =
        {
            "Assets/RcX/Scenes/Bootstrap.unity",
            "Assets/RcX/Scenes/MainMenu.unity",
            "Assets/RcX/Scenes/GameSelection.unity"
        };

        [MenuItem("RcX/Setup/Configure Android & Project Settings")]
        public static void ConfigureProjectAndAndroid()
        {
            PlayerSettings.companyName = AppConstants.ApplicationName;
            PlayerSettings.productName = AppConstants.ApplicationName;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppConstants.AndroidPackageId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            ConfigureBuildScenes();

            if (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                {
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                }

                Debug.Log("[RcX Setup] Android target, PlayerSettings, and Build Scenes configured successfully.");
            }
            else
            {
                Debug.LogWarning("[RcX Setup] Android Build Support module is not installed in this Unity Editor. Install it via Unity Hub -> Installs -> Add Modules -> Android Build Support.");
            }

            AssetDatabase.SaveAssets();
        }

        [MenuItem("RcX/Validate/Verify Part 1 Setup")]
        public static void VerifyPart1Setup()
        {
            bool allPassed = true;

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("[RcX Verify] FAIL: Android Build Support module is missing.");
                allPassed = false;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                Debug.LogWarning($"[RcX Verify] Active build target is {EditorUserBuildSettings.activeBuildTarget}, expected Android. Run 'RcX/Setup/Configure Android & Project Settings'.");
                allPassed = false;
            }

            foreach (string scenePath in RequiredScenes)
            {
                if (!File.Exists(scenePath))
                {
                    Debug.LogError($"[RcX Verify] FAIL: Missing scene at '{scenePath}'.");
                    allPassed = false;
                }
            }

            if (allPassed)
            {
                Debug.Log("[RcX Verify] PASS: Part 1 Unity configuration, Android build target, and initial scenes are verified.");
            }
        }

        private static void ConfigureBuildScenes()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (string scenePath in RequiredScenes)
            {
                if (File.Exists(scenePath))
                {
                    scenes.Add(new EditorBuildSettingsScene(scenePath, true));
                }
                else
                {
                    Debug.LogWarning($"[RcX Setup] Scene not found when configuring build settings: {scenePath}");
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
