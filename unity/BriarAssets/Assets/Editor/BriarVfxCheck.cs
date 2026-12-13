// Regression check for the VFX generator: writes a text "signature" of every generated prefab
// (all Particle System modules, renderer, material and transform values, without Unity's random IDs).
// Run before and after a change of BriarVfxBuild.cs, then compare the two files: identical = same rendering.
//
//   Unity.exe -batchmode -quit -projectPath unity/BriarAssets -executeMethod BriarVfxCheck.Signature -logFile <log>
//   -> unity/BriarAssets/Logs/vfx-signature.txt   (menu: Briar > VFX > Signature)
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class BriarVfxCheck
{
    const string PrefabDir = "Assets/Briar/VFX/Prefabs";

    [MenuItem("Briar/VFX/Signature (regression check)")]
    public static void Signature()
    {
        var sb = new StringBuilder();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabDir }).OrderBy(g => AssetDatabase.GUIDToAssetPath(g)))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            sb.AppendLine("### " + path);
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true).OrderBy(x => x.name))
            {
                sb.AppendLine($"# {t.name} pos={t.localPosition:F4} rot={t.localEulerAngles:F4} scale={t.localScale:F4}");
                foreach (Component c in t.GetComponents<Component>().Where(c => !(c is Transform)))
                {
                    string json = EditorJsonUtility.ToJson(c, false);
                    json = Regex.Replace(json, "\"(fileID|instanceID|m_GameObject|m_PrefabInstance|m_PrefabAsset|m_CorrespondingSourceObject)\":\\{?[^,}]*\\}?", "");
                    sb.AppendLine($"  {c.GetType().Name}: {json}");
                }
                var r = t.GetComponent<ParticleSystemRenderer>();
                if (r != null && r.sharedMaterial != null)
                {
                    Material m = r.sharedMaterial;
                    sb.AppendLine($"  Material {m.name}: shader={m.shader.name} queue={m.renderQueue} keywords={string.Join(",", m.shaderKeywords.OrderBy(k => k))} " +
                                  $"tex={(m.GetTexture("_BaseMap") ? m.GetTexture("_BaseMap").name : "-")} " +
                                  string.Join(" ", new[] { "_Surface", "_Blend", "_SrcBlend", "_DstBlend", "_ZWrite", "_Cull" }.Select(p => p + "=" + m.GetFloat(p))));
                }
                if (r != null && r.mesh != null) sb.AppendLine($"  Mesh {r.mesh.name}: {r.mesh.vertexCount} verts, bounds {r.mesh.bounds}");
            }
        }
        string file = Path.Combine(Application.dataPath, "..", "Logs", "vfx-signature.txt");
        File.WriteAllText(file, sb.ToString());
        Debug.Log($"[BriarVfx] signature written: {file} ({sb.Length} chars)");
    }
}
