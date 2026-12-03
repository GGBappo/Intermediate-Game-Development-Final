using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds an itch.io HTML5/WebGL distribution. The ZIP contains index.html
/// at the archive root, as required by itch.io.
/// Called from Tools menu or -executeMethod ItchWebGLBuild.BuildForItch.
/// </summary>
public static class ItchWebGLBuild
{
    private const string BuildFolder = "Builds/LastDelivery-WebGL";
    private const string ArchivePath = "Builds/LastDelivery-itchio-WebGL.zip";

    [MenuItem("Tools/Last Delivery/Build WebGL for itch.io")]
    public static void BuildForItch()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled && File.Exists(scene.path))
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
            throw new InvalidOperationException("No enabled scenes in Build Settings.");

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new InvalidOperationException(
                    "Could not switch to WebGL. Install WebGL Build Support in Unity Hub.");
        }

        // itch.io is happiest with ordinary .js/.wasm/.data responses:
        // its CDN handles transfer compression for uncompressed assets.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.dataCaching = true;

        Directory.CreateDirectory("Builds");
        if (Directory.Exists(BuildFolder))
            Directory.Delete(BuildFolder, true);

        BuildReport result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = BuildFolder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });

        if (result == null || result.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException(
                "Unity WebGL build failed. Check Console or Editor.log.");

        string entryPoint = Path.Combine(BuildFolder, "index.html");
        if (!File.Exists(entryPoint))
            throw new FileNotFoundException(
                "WebGL output is missing index.html.", entryPoint);

        if (File.Exists(ArchivePath))
            File.Delete(ArchivePath);

        using (ZipArchive archive = ZipFile.Open(ArchivePath, System.IO.Compression.ZipArchiveMode.Create))
        {
            foreach (string file in Directory.GetFiles(BuildFolder, "*", SearchOption.AllDirectories))
            {
                string entryName = file.Substring(BuildFolder.Length)
                    .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Replace('\\', '/');

                archive.CreateEntryFromFile(file, entryName, System.IO.Compression.CompressionLevel.Optimal);
            }
        }

        Debug.Log($"itch.io WebGL ZIP ready: {Path.GetFullPath(ArchivePath)}");
    }
}
