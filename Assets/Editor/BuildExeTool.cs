using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildExeTool
{
    private const string OutputDir = "Builds/RocketStar";
    private const string ExeName = "Rocket star.exe";

    [MenuItem("Build/Build Windows EXE (with FMOD Check)")]
    public static void BuildWindows64()
    {
        // 1. Refresh FMOD banks into StreamingAssets before building
        try
        {
            FMODUnity.EventManager.RefreshBanks();
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("[BuildExeTool] FMOD RefreshBanks warning: " + ex.Message);
        }

        // 2. Verify StreamingAssets contains Master.bank & Master.strings.bank
        string saDir = Path.Combine(Application.dataPath, "StreamingAssets");
        string masterBank = Path.Combine(saDir, "Master.bank");
        string stringsBank = Path.Combine(saDir, "Master.strings.bank");
        if (!File.Exists(masterBank) || !File.Exists(stringsBank))
        {
            Debug.LogWarning("[BuildExeTool] Master.bank / Master.strings.bank not found in Assets/StreamingAssets before build. FMOD BuildProcessor may copy them during preprocess.");
        }

        // 3. Collect enabled Build Settings scenes
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && File.Exists(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[BuildExeTool] No enabled scenes in EditorBuildSettings!");
            return;
        }

        Directory.CreateDirectory(OutputDir);
        string exePath = Path.Combine(OutputDir, ExeName);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string buildSa = Path.Combine(OutputDir, "Rocket star_Data/StreamingAssets");
            bool hasBanks = File.Exists(Path.Combine(buildSa, "Master.bank")) &&
                            File.Exists(Path.Combine(buildSa, "Master.strings.bank"));
            Debug.Log($"[BuildExeTool] BUILD SUCCEEDED! Output: {Path.GetFullPath(exePath)} | Size: {report.summary.totalSize / (1024 * 1024)} MB | FMOD Banks OK: {hasBanks}");

            if (!Application.isBatchMode)
            {
                EditorUtility.RevealInFinder(exePath);
            }
        }
        else
        {
            Debug.LogError($"[BuildExeTool] BUILD FAILED: {report.summary.result} (Errors: {report.summary.totalErrors})");
        }
    }
}
