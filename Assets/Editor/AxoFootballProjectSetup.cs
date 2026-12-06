#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

namespace AxoFootball.Editor
{
    public static class AxoFootballProjectSetup
    {
        private const string Scenes = "Assets/Scenes";
        [MenuItem("AxoFootball/Setup Project and Create Starter Scenes")]
        public static void Setup()
        {
            Directory.CreateDirectory(Scenes);
            PlayerSettings.productName = "AxoFootball";
            PlayerSettings.companyName = "AxoCraft Studio";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.axocraft.axofootball");
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.axocraft.axofootball");

            CreateScene("AxoFootballMenu", true);
            CreateScene("AxoFootballMatch", false);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(Scenes + "/AxoFootballMenu.unity", true),
                new EditorBuildSettingsScene(Scenes + "/AxoFootballMatch.unity", true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("AxoFootball starter scenes created. Add AxoFootballMainMenu to the menu scene and AxoFootballStadiumBuilder + match systems to the match scene.");
        }

        // Called by GitHub Actions after Unity opens the project in batch mode.
        public static void BuildAndroid()
        {
            Setup();
            Directory.CreateDirectory("Build");
            string[] scenes =
            {
                Scenes + "/AxoFootballMenu.unity",
                Scenes + "/AxoFootballMatch.unity"
            };
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Build/AxoFootball.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("AxoFootball Android build failed: " + report.summary.result);
            Debug.Log("AxoFootball APK created at Build/AxoFootball.apk");
        }

        private static void CreateScene(string name, bool menu)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject systems = new GameObject("AxoFootball Systems");
            if (menu) systems.AddComponent<AxoFootballMainMenu>();
            else
            {
                systems.AddComponent<AxoFootballStadiumBuilder>();
                systems.AddComponent<AxoFootballMatchPresentation>();
                Camera camera = Camera.main;
                if (camera != null) camera.transform.position = new Vector3(0f, 42f, -58f);
            }
            EditorSceneManager.SaveScene(scene, Scenes + "/" + name + ".unity");
        }
    }
}
#endif