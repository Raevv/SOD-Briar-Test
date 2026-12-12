// One-shot package setup, run in batchmode:
//   Unity.exe -batchmode -quit -projectPath unity/BriarAssets -executeMethod BriarPackages.AddGltfast
// Adds Unity's official glTF importer (com.unity.cloud.gltfast), latest version compatible with this editor,
// so .glb files placed under Assets/ are imported as models (meshes, skin, materials, animation clips).

using System.Threading;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

public static class BriarPackages
{
    public const string Gltfast = "com.unity.cloud.gltfast";

    public static void AddGltfast()
    {
        AddRequest req = Client.Add(Gltfast);
        while (!req.IsCompleted) Thread.Sleep(200);
        if (req.Status == StatusCode.Success)
            Debug.Log($"[BriarBuild] Package added: {req.Result.name} {req.Result.version}");
        else
            Debug.LogError($"[BriarBuild] Package add failed: {req.Error?.message}");
    }
}
