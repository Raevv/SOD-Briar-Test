// Logs what Unity imported from a model file (batchmode diagnostics):
//   Unity.exe -batchmode -quit -projectPath unity/BriarAssets -executeMethod BriarInspect.InspectBriarGlb

using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class BriarInspect
{
    public const string GlbPath = "Assets/LoL/briar.glb";

    public static void InspectBriarGlb()
    {
        AssetDatabase.ImportAsset(GlbPath, ImportAssetOptions.ForceUpdate);
        AssetImporter importer = AssetImporter.GetAtPath(GlbPath);
        Object[] all = AssetDatabase.LoadAllAssetsAtPath(GlbPath);
        GameObject root = AssetDatabase.LoadMainAssetAtPath(GlbPath) as GameObject;

        StringBuilder sb = new StringBuilder($"[BriarBuild] === {GlbPath}: importer={(importer ? importer.GetType().FullName : "none")}, sub-assets={all.Length}\n");
        foreach (var g in all.GroupBy(o => o ? o.GetType().Name : "null")) sb.AppendLine($"  {g.Key}: {g.Count()}");
        if (root == null) { Debug.LogError(sb + "no root GameObject"); return; }

        Renderer[] rs = root.GetComponentsInChildren<Renderer>(true);
        Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds();
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        sb.AppendLine($"root '{root.name}' scale={root.transform.localScale}, bounds size={b.size} center={b.center}");
        sb.AppendLine("components on root: " + string.Join(", ", root.GetComponents<Component>().Select(c => c.GetType().Name)));
        foreach (Animator a in root.GetComponentsInChildren<Animator>(true))
            sb.AppendLine($"Animator '{a.name}': avatar={(a.avatar ? a.avatar.name + " human=" + a.avatar.isHuman : "none")}, controller={(a.runtimeAnimatorController ? a.runtimeAnimatorController.name : "none")}");
        foreach (Animation a in root.GetComponentsInChildren<Animation>(true))
            sb.AppendLine($"Legacy Animation '{a.name}': {a.GetClipCount()} clips");
        foreach (Renderer r in rs)
        {
            string extra = r is SkinnedMeshRenderer s ? $" bones={s.bones.Length} rootBone={(s.rootBone ? s.rootBone.name : "-")} verts={(s.sharedMesh ? s.sharedMesh.vertexCount : 0)}" : "";
            sb.AppendLine($"Renderer {r.GetType().Name} '{r.name}'{extra}: " + string.Join(" | ", r.sharedMaterials.Select(m => m ? $"{m.name} [{m.shader.name}] tex={(m.mainTexture ? m.mainTexture.name + " " + m.mainTexture.width + "x" + m.mainTexture.height : "none")}" : "null")));
        }
        sb.AppendLine("hierarchy (depth <= 3):");
        Append(sb, root.transform, 0, 3);

        AnimationClip[] clips = all.OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToArray();
        sb.AppendLine($"{clips.Length} AnimationClips (legacy={clips.Count(c => c.legacy)}): " +
                      string.Join(", ", clips.Take(20).Select(c => $"{c.name} {c.length:0.00}s{(c.isLooping ? " loop" : "")}")) + (clips.Length > 20 ? ", ..." : ""));
        if (clips.Length > 0)
        {
            var bindings = AnimationUtility.GetCurveBindings(clips[0]);
            sb.AppendLine($"clip '{clips[0].name}' curves={bindings.Length}, sample paths: " + string.Join(", ", bindings.Select(x => x.path).Distinct().Take(6)));
        }
        Debug.Log(sb.ToString());
    }

    private static void Append(StringBuilder sb, Transform t, int depth, int max)
    {
        sb.AppendLine(new string(' ', depth * 2) + "- " + t.name + $" (pos {t.localPosition}, scale {t.localScale})");
        if (depth >= max) return;
        foreach (Transform c in t) Append(sb, c, depth + 1, max);
    }
}
