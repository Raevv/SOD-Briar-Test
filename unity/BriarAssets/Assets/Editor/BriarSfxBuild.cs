// Briar's sounds -> mods/Briar/assets/briar_sfx.bundle (docs/SFX_GUIDE.md). Batch: tools/build-sfx.ps1.
// Reads docs/sfx/briar_sfx_clips.txt ("<clip>|<path under assets-source/sfx/sounds>"), copies each .wav to
// Assets/LoL/Sounds/<clip>.wav (git-ignored: LoL assets), sets its import, and bundles every AudioClip of the folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BriarSfxBuild
{
    public const string BundleName = "briar_sfx";
    const string SoundDir = "Assets/LoL/Sounds";
    static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));
    static string ClipList => Path.Combine(RepoRoot, "docs", "sfx", "briar_sfx_clips.txt");
    static string SourceDir => Path.Combine(RepoRoot, "assets-source", "sfx", "sounds");
    static string ModAssetsDir => Path.Combine(RepoRoot, "mods", "Briar", "assets");
    static void Log(string m) => Debug.Log("[BriarSfx] " + m);

    public static void BatchBuild()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogError("[BriarSfx] " + e); EditorApplication.Exit(1); }
    }

    [MenuItem("Briar/Build SFX bundle")]
    public static void Build()
    {
        Directory.CreateDirectory(Path.Combine(RepoRoot, "unity", "BriarAssets", SoundDir));
        var assets = new List<string>();
        foreach (string raw in File.ReadAllLines(ClipList))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            string[] p = line.Split('|');
            string src = Path.Combine(SourceDir, p[1].Trim());
            if (!File.Exists(src)) throw new Exception("missing sound: " + src);
            string dst = $"{SoundDir}/{p[0].Trim()}.wav";
            string dstFull = Path.Combine(RepoRoot, "unity", "BriarAssets", dst);
            if (!File.Exists(dstFull) || new FileInfo(dstFull).Length != new FileInfo(src).Length) File.Copy(src, dstFull, true);
            AssetDatabase.ImportAsset(dst, ImportAssetOptions.ForceUpdate);
            SetImport(dst);
            assets.Add(dst);
        }
        // clips removed from the list leave the folder (and the bundle)
        foreach (string f in Directory.GetFiles(Path.Combine(RepoRoot, "unity", "BriarAssets", SoundDir), "*.wav"))
        {
            string a = $"{SoundDir}/{Path.GetFileName(f)}";
            if (!assets.Contains(a)) AssetDatabase.DeleteAsset(a);
        }

        string outDir = Path.Combine(RepoRoot, "unity", "BriarAssets", "Build", "sfx");
        Directory.CreateDirectory(outDir);
        var build = new AssetBundleBuild { assetBundleName = BundleName, assetNames = assets.ToArray() };
        var manifest = BuildPipeline.BuildAssetBundles(outDir, new[] { build }, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new Exception("BuildAssetBundles failed");
        Directory.CreateDirectory(ModAssetsDir);
        string bundle = Path.Combine(ModAssetsDir, BundleName + ".bundle");
        File.Copy(Path.Combine(outDir, BundleName), bundle, true);
        Log($"bundle built: {bundle} ({new FileInfo(bundle).Length / 1024} KB), {assets.Count} clips: " +
            string.Join(", ", assets.Select(Path.GetFileNameWithoutExtension)));
    }

    // Short combat sounds: mono (3D), decompressed when the bundle loads (no decoding at play time, like the game's
    // own SFX), Vorbis in the bundle, loaded with it (no hitch on the first attack).
    static void SetImport(string path)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(path);
        imp.forceToMono = true;
        imp.loadInBackground = false;
        var s = imp.defaultSampleSettings;
        s.loadType = AudioClipLoadType.DecompressOnLoad;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.quality = 0.7f;
        s.preloadAudioData = true;
        s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
        imp.defaultSampleSettings = s;
        imp.SaveAndReimport();
    }
}
