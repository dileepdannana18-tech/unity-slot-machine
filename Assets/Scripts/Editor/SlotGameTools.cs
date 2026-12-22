using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SlotMachine.EditorTools
{
    /// <summary>
    /// Editor helpers: one-click WebGL build and a paytable / RTP report.
    /// The WebGL build is what produces the /Build/WebGL folder required by the brief.
    /// </summary>
    public static class SlotGameTools
    {
        private const string ScenePath = "Assets/Scenes/SlotMachine.unity";
        private const string OutputDirectory = "Build/WebGL";

        [MenuItem("Slot Machine/Build WebGL", priority = 1)]
        public static void BuildWebGLFromMenu()
        {
            bool ok = BuildWebGL();
            EditorUtility.DisplayDialog("Slot Machine",
                ok ? "WebGL build finished in " + OutputDirectory : "WebGL build failed. See the console.",
                "OK");
        }

        /// <summary>Batch mode entry point: -executeMethod SlotMachine.EditorTools.SlotGameTools.BuildWebGLFromCommandLine</summary>
        public static void BuildWebGLFromCommandLine()
        {
            bool ok = BuildWebGL();
            if (!ok) EditorApplication.Exit(1);
        }

        public static bool BuildWebGL()
        {
            EnsureScene();
            ApplyWebGLSettings();

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputDirectory,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[SlotMachine] WebGL build {summary.result}: " +
                      $"{summary.totalSize / (1024 * 1024)} MB in {summary.totalTime}, " +
                      $"{summary.totalErrors} errors.");

            return summary.result == BuildResult.Succeeded;
        }

        [MenuItem("Slot Machine/Print Paytable and RTP", priority = 20)]
        public static void PrintPaytable()
        {
            Debug.Log(PaytableReport());
        }

        private static string PaytableReport()
        {
            var report = Core.SlotGameModel.Simulate(200000, 12345);
            return Core.Paytable.DescribeRtp() +
                   $"\nMonte Carlo, {report.Spins} spins: wagered {report.Wagered}, " +
                   $"won {report.Won}, measured RTP {report.Rtp:P2}";
        }

        /// <summary>
        /// Compression is disabled so the build runs from any plain static file server
        /// (python -m http.server, a GitHub Pages branch) with no extra headers.
        /// </summary>
        private static void ApplyWebGLSettings()
        {
            if (string.IsNullOrEmpty(PlayerSettings.productName)) PlayerSettings.productName = "Lucky Sevens";
            if (string.IsNullOrEmpty(PlayerSettings.companyName)) PlayerSettings.companyName = "Dileep Dannana";

            PlayerSettings.runInBackground = true;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
            PlayerSettings.WebGL.memorySize = 256;
            PlayerSettings.WebGL.dataCaching = true;
        }

        /// <summary>
        /// Creates the scene if it is missing (fresh clone, or a lost file) so the build
        /// never fails just because the scene asset is not there.
        /// </summary>
        private static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath) ?? "Assets/Scenes");
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects,
                UnityEditor.SceneManagement.NewSceneMode.Additive);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.LogWarning($"[SlotMachine] {ScenePath} was missing; created a default scene.");
        }
    }
}
