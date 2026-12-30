using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor.Build;

namespace AnswerBook.Editor
{
    public static class BuildTools
    {
        private const string ScenePath = "Assets/Scenes/Game.unity";
        private const string ApkPath = "/Users/bytedance/WorkSpace/CodeSpace/ByteDance/pico-assistant/answer-book-unity/Builds/answerbook.apk";

        public static void BuildSceneAndPreviews()
        {
            SetupProject();
            AnswerBookSceneBuilder.BuildScene();
            System.Environment.SetEnvironmentVariable("AB_PREVIEW_MODE", "0");
            AnswerBookSceneBuilder.RenderPreview();
            System.Environment.SetEnvironmentVariable("AB_PREVIEW_MODE", "1");
            AnswerBookSceneBuilder.RenderPreview();
        }

        public static void BuildGame()
        {
            SetupProject();
            AnswerBookSceneBuilder.BuildScene();
            SetupIcon();
            BuildApk(ScenePath, ApkPath);
        }

        public static void SetupProject()
        {
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            PlayerSettings.SplashScreen.show = false;
            TuneResourceTextures();
            AssetDatabase.SaveAssets();
        }

        private static void TuneResourceTextures()
        {
            AssetDatabase.Refresh();
            int changed = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/AnswerBook" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                bool dirty = false;
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
                if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && !imp.alphaIsTransparency)
                {
                    imp.alphaIsTransparency = true;
                    dirty = true;
                }
                if (dirty) { imp.SaveAndReimport(); changed++; }
            }
            if (changed > 0) Debug.Log("AB_BUILD tuned textures=" + changed);
        }

        private static void SetupIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/icon.png");
            if (icon == null) { Debug.LogWarning("AB_BUILD icon missing"); return; }
            try
            {
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon });
                Debug.Log("AB_BUILD icon set");
            }
            catch (Exception e) { Debug.LogWarning("AB_BUILD icon failed " + e.Message); }
        }

        private static void BuildApk(string scenePath, string apkPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(apkPath));
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            Debug.Log("AB_BUILD start scene=" + scenePath + " apk=" + apkPath);
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("AB_BUILD result=" + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
