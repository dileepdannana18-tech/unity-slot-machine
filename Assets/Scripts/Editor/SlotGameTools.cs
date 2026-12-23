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
        private const string OutputFolder = "Build/WebGL";

        /// <summary>
        /// Folder above Assets/. A relative build path resolves against whatever working
        /// directory the editor was started with, which is how a "successful" build can
        /// land somewhere other than the project. Everything is absolute from here.
        /// </summary>
        private static string ProjectRoot
        {
            get
            {
                var parent = Directory.GetParent(Application.dataPath);
                return parent != null ? parent.FullName : Directory.GetCurrentDirectory();
            }
        }

        private static string OutputDirectory =>
            Path.Combine(ProjectRoot, OutputFolder.Replace('/', Path.DirectorySeparatorChar));

        [MenuItem("Slot Machine/Build WebGL", false, 1)]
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

            Debug.Log($"[SlotMachine] Building WebGL to {OutputDirectory}");

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[SlotMachine] WebGL build {summary.result}: " +
                      $"{summary.totalSize / (1024 * 1024)} MB in {summary.totalTime}, " +
                      $"{summary.totalErrors} errors, output {summary.outputPath}");

            if (summary.result != BuildResult.Succeeded) return false;

            // A build that reports success but leaves no index.html is a silent failure,
            // so check the artefact rather than trusting the result alone.
            string indexPath = Path.Combine(OutputDirectory, "index.html");
            if (File.Exists(indexPath)) return true;

            Debug.LogError($"[SlotMachine] Build reported success but {indexPath} does not exist.");
            return false;
        }

        [MenuItem("Slot Machine/Print Paytable and RTP", false, 20)]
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
        }

        /// <summary>
        /// Creates the scene if it is missing (fresh clone, or a lost file) so the build
        /// never fails just because the scene asset is not there.
        /// </summary>
        private static void EnsureScene()
        {
            string absoluteScenePath = Path.Combine(ProjectRoot,
                ScenePath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(absoluteScenePath)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(absoluteScenePath) ?? ProjectRoot);
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects,
                UnityEditor.SceneManagement.NewSceneMode.Additive);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.LogWarning($"[SlotMachine] {ScenePath} was missing; created a default scene.");
        }
    }
}
