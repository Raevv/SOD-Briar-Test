// Builds Briar's asset bundle for the mod (step 4: pipeline test with a procedural mannequin).
//
// Run from the command line (tools/build-assets.ps1):
//   Unity.exe -batchmode -quit -projectPath unity/BriarAssets -executeMethod BriarBuild.BuildAll
// or from the editor menu: Briar > Build All.
//
// What it does:
//   1. ensures a URP pipeline asset is active (so URP shader variants are compiled into the bundle);
//   2. creates "Briar_TestModel": a humanoid skeleton in T-pose + primitive body parts on the bones,
//      a Humanoid Avatar built from that skeleton, and an Animator using it (no controller: the game's
//      own controller and animations are retargeted onto this skeleton at runtime by the mod);
//   3. builds the "briar" AssetBundle for StandaloneWindows64 and copies it to mods/Briar/assets/briar.bundle.
// Later (step 6) the mannequin is replaced by Briar's real FBX from Maya, with the same bundle/prefab names.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class BriarBuild
{
    public const string BundleName = "briar";
    public const string ModelName = "Briar_TestModel";
    private const string Root = "Assets/Briar";
    private static readonly string ModAssetsDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../mods/Briar/assets"));

    [MenuItem("Briar/Build All")]
    public static void BuildAll()
    {
        EnsureFolders();
        EnsureUrp();
        BuildTestModel();
        BuildBriarModel();
        BuildIcons();
        BuildBundle();
    }

    // ------------------------------------------------------------------ Briar (local LoL asset, never versioned)

    public const string BriarModelName = "Briar_Model";
    private const string GlbPath = "Assets/LoL/briar.glb";       // copied from assets-source/ (git-ignored)
    private const string GeneratedDir = "Assets/LoL/Generated";   // git-ignored too

    // Clips put in the bundle, with their loop flag (glTFast marks every clip as looping).
    private static readonly (string name, bool loop)[] BriarClips =
    {
        ("Idle1_Base", true), ("Run_Base", true), ("Run_Fast", true), ("Stunned", true), ("Death", false),
        ("Attack1_A", false), ("Attack2_A", false), ("Attack3_A", false), ("Crit_A", false), ("Crit_B", false),
        ("Spell1_mid", false), ("spell1_short", false), ("Spell2", false), ("Spell3_blast", false), ("spell3_scream", false),
        ("spell4_cast_in", false), ("Spell4_Transform", false), ("KnockUp", false), ("Taunt", false), ("Laugh_Loop", true),
        // R Certain Death: kick + follow-through, dash (loops until the arrival), arrival.
        ("Spell4_Cast_torun0", false), ("spell4_dash_enter", true), ("spell4_dash_exit", false),
        // W Blood Frenzy: frenzied run (loop) and Snack Attack (recast).
        ("Run_Frenzya", true), ("Spell2_Attack", false),
        // E Chilling Scream: charge (0.97 s, LoL charge up to 1 s).
        ("Spell3_Windup", false),
    };

    // Clips played one after the other in LoL, joined into one clip (BriarBuild.Concat). Name used by the mod.
    private static readonly (string joined, string[] parts)[] JoinedClips =
    {
        ("Attack1_AB", new[] { "Attack1_A", "Attack1_B" }),
        ("Attack2_AB", new[] { "Attack2_A", "Attack2_B" }),
        ("Attack3_AB", new[] { "Attack3_A", "Attack3_B" }),
        ("Spell1_MidExit", new[] { "Spell1_mid", "Spell1_Exit" }), // Q Head Rush: leap, then landing
        // W frenzy attacks: strike + recovery. The letter does not give the order: checked in the glb that the
        // end pose of the first part = start pose of the second (0.0 deg), same as Attack1_A -> Attack1_B.
        ("Attack1_Frenzy", new[] { "Attack1_Frenzy_a", "Attack1_Frenzy_b" }),
        ("Attack2_Frenzy", new[] { "Attack2_Frenzy_b", "Attack2_Frenzy_A" }),
        ("Attack3_Frenzy", new[] { "Attack3_Frenzy_b", "Attack3_Frenzy_a" }),
        ("Crit_Frenzy", new[] { "Crit_Frenzy_B", "Crit_Frenzy_A" }),
        // E Chilling Scream release: scream (partial charge) or blast (full charge), then back to idle (LoL clip chain).
        ("Spell3_ScreamToIdle", new[] { "spell3_scream", "Spell3_ToIdle" }),
        ("Spell3_BlastToIdle", new[] { "Spell3_blast", "Spell3_ToIdle" }),
    };

    // assets-source/briar.glb (exported with every submesh, incl. HeadFrenzy and FrenzyDaggers) is copied to
    // Assets/LoL/briar.glb when it differs, so a new export only needs to replace the file in assets-source.
    private static readonly string[] GlbSources = { "../../../assets-source/briar.glb" };

    // W Blood Frenzy look (LoL skin0: initialSubmeshToHide = "HeadFrenzy FrenzyDaggers"; while frenzied the head
    // is swapped and the FrenzyDaggers are added; the ShackleBlades stay, checked in game 2026-12-13).
    // Two copies of the mesh, same submeshes and materials, the hidden ones with no triangles. The mod swaps them.
    public const string MeshNormalName = "Briar_Mesh_Normal", MeshFrenzyName = "Briar_Mesh_Frenzy";
    private static readonly string[] HiddenNormal = { "HeadFrenzy", "FrenzyDaggers" };
    private static readonly string[] HiddenFrenzy = { "HeadBase" }; // ShackleBlades stay (checked in game)

    private static void CopyGlbSource()
    {
        foreach (string rel in GlbSources)
        {
            string src = Path.GetFullPath(Path.Combine(Application.dataPath, rel));
            if (!File.Exists(src)) continue;
            string dst = Path.GetFullPath(Path.Combine(Application.dataPath, "LoL/briar.glb"));
            Directory.CreateDirectory(Path.GetDirectoryName(dst));
            if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(src).Length)
            {
                File.Copy(src, dst, true);
                AssetDatabase.ImportAsset(GlbPath, ImportAssetOptions.ForceUpdate);
                Debug.Log("[BriarBuild] model source: " + src);
            }
            return;
        }
    }

    private static Mesh SaveMeshVariant(Mesh src, Material[] mats, string[] hidden, string name)
    {
        Mesh m = Object.Instantiate(src);
        m.name = name;
        List<string> hid = new List<string>();
        for (int i = 0; i < m.subMeshCount && i < mats.Length; i++)
        {
            string matName = mats[i] != null ? mats[i].name.Replace("Briar_", "") : "";
            if (System.Array.IndexOf(hidden, matName) < 0) continue;
            m.SetTriangles(new int[0], i);
            hid.Add(matName);
        }
        string path = $"{GeneratedDir}/{name}.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        AssetImporter.GetAtPath(path).assetBundleName = BundleName;
        Debug.Log($"[BriarBuild] {name}: {m.subMeshCount} submeshes, hidden: {string.Join(", ", hid)}");
        return m;
    }

    private static void BuildBriarModel()
    {
        CopyGlbSource();
        GameObject glb = AssetDatabase.LoadAssetAtPath<GameObject>(GlbPath);
        if (glb == null) { Debug.Log("[BriarBuild] " + GlbPath + " not found: Briar model skipped (mannequin only)"); return; }
        foreach (string f in new[] { "Assets/LoL", GeneratedDir, GeneratedDir + "/Anim", GeneratedDir + "/Materials" })
        {
            if (!AssetDatabase.IsValidFolder(f)) AssetDatabase.CreateFolder(Path.GetDirectoryName(f).Replace('\\', '/'), Path.GetFileName(f));
        }

        // Animation clips: standalone copies with the right loop flag.
        Object[] sub = AssetDatabase.LoadAllAssetsAtPath(GlbPath);
        int clipCount = 0;
        foreach (var (name, loop) in BriarClips)
        {
            AnimationClip src = sub.OfType<AnimationClip>().FirstOrDefault(c => c.name == name);
            if (src == null) { Debug.LogWarning("[BriarBuild] clip not found in glb: " + name); continue; }
            AnimationClip copy = Object.Instantiate(src);
            copy.name = name;
            AnimationClipSettings s = AnimationUtility.GetAnimationClipSettings(copy);
            s.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(copy, s);
            string path = $"{GeneratedDir}/Anim/{name}.anim";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(copy, path);
            AssetImporter.GetAtPath(path).assetBundleName = BundleName;
            clipCount++;
        }

        // LoL chains several clips for one action (attack = A strike + B recovery, Q = mid leap + exit landing):
        // join them into one clip, so the game plays the whole sequence at about LoL speed.
        foreach (var (joined, parts) in JoinedClips)
        {
            AnimationClip a = sub.OfType<AnimationClip>().FirstOrDefault(c => c.name == parts[0]);
            AnimationClip b = sub.OfType<AnimationClip>().FirstOrDefault(c => c.name == parts[1]);
            if (a == null || b == null) { Debug.LogWarning($"[BriarBuild] cannot join {parts[0]} + {parts[1]}"); continue; }
            AnimationClip ab = Concat(a, b, joined);
            string path = $"{GeneratedDir}/Anim/{ab.name}.anim";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(ab, path);
            AssetImporter.GetAtPath(path).assetBundleName = BundleName;
            clipCount++;
        }

        // Model: the glb hierarchy (skeleton + skinned mesh) with URP/Lit materials holding the glb textures.
        // (The mod replaces them by the game's shader at load time, keeping _BaseMap.)
        GameObject root = (GameObject)Object.Instantiate(glb);
        root.name = BriarModelName;
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null) continue;
                Texture tex = mats[i].mainTexture ?? mats[i].GetTexturePropertyNames().Select(p => mats[i].GetTexture(p)).FirstOrDefault(t => t != null);
                string matPath = $"{GeneratedDir}/Materials/Briar_{mats[i].name}.mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, matPath); }
                m.SetTexture("_BaseMap", tex);
                m.SetColor("_BaseColor", Color.white);
                m.SetFloat("_Smoothness", 0.1f);
                EditorUtility.SetDirty(m);
                AssetImporter.GetAtPath(matPath).assetBundleName = BundleName;
                mats[i] = m;
            }
            r.sharedMaterials = mats;
            if (r is SkinnedMeshRenderer smr)
            {
                smr.updateWhenOffscreen = true; // LoL bounds can be tight
                if (smr.sharedMesh != null && mats.Any(x => x != null && x.name == "Briar_HeadFrenzy"))
                {
                    Mesh normal = SaveMeshVariant(smr.sharedMesh, mats, HiddenNormal, MeshNormalName);
                    SaveMeshVariant(smr.sharedMesh, mats, HiddenFrenzy, MeshFrenzyName);
                    smr.sharedMesh = normal;
                }
            }
        }
        Animator animator = root.GetComponent<Animator>() ?? root.AddComponent<Animator>();
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        // No controller here: the mod gives it the game's "Base Controller" and Briar's clips via EntityModel.

        string prefabPath = $"{GeneratedDir}/{BriarModelName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        AssetImporter.GetAtPath(prefabPath).assetBundleName = BundleName;
        Debug.Log($"[BriarBuild] {prefabPath} saved with {clipCount} clips");
    }

    // ------------------------------------------------------------------ URP

    private static void EnsureUrp()
    {
        if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset) return;
        string rendererPath = Root + "/Settings/Briar_URP_Renderer.asset";
        string assetPath = Root + "/Settings/Briar_URP.asset";
        UniversalRendererData renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, rendererPath);
        }
        UniversalRenderPipelineAsset urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
        if (urp == null)
        {
            urp = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(urp, assetPath);
        }
        GraphicsSettings.defaultRenderPipeline = urp;
        QualitySettings.renderPipeline = urp;
        AssetDatabase.SaveAssets();
        Debug.Log("[BriarBuild] URP pipeline asset created and assigned");
    }

    // ------------------------------------------------------------------ test model

    // Bone name, parent, local position (metres, T-pose, character faces +Z, its left side is -X), Unity human bone.
    private static readonly (string name, string parent, Vector3 pos, string human)[] Skeleton =
    {
        ("Hips", null, new Vector3(0, 0.95f, 0), "Hips"),
        ("Spine", "Hips", new Vector3(0, 0.10f, 0), "Spine"),
        ("Chest", "Spine", new Vector3(0, 0.15f, 0), "Chest"),
        ("Neck", "Chest", new Vector3(0, 0.22f, 0), "Neck"),
        ("Head", "Neck", new Vector3(0, 0.08f, 0), "Head"),

        ("LeftShoulder", "Chest", new Vector3(-0.05f, 0.18f, 0), "LeftShoulder"),
        ("LeftUpperArm", "LeftShoulder", new Vector3(-0.12f, 0, 0), "LeftUpperArm"),
        ("LeftLowerArm", "LeftUpperArm", new Vector3(-0.26f, 0, 0), "LeftLowerArm"),
        ("LeftHand", "LeftLowerArm", new Vector3(-0.24f, 0, 0), "LeftHand"),
        ("RightShoulder", "Chest", new Vector3(0.05f, 0.18f, 0), "RightShoulder"),
        ("RightUpperArm", "RightShoulder", new Vector3(0.12f, 0, 0), "RightUpperArm"),
        ("RightLowerArm", "RightUpperArm", new Vector3(0.26f, 0, 0), "RightLowerArm"),
        ("RightHand", "RightLowerArm", new Vector3(0.24f, 0, 0), "RightHand"),

        ("LeftUpperLeg", "Hips", new Vector3(-0.10f, -0.05f, 0), "LeftUpperLeg"),
        ("LeftLowerLeg", "LeftUpperLeg", new Vector3(0, -0.42f, 0), "LeftLowerLeg"),
        ("LeftFoot", "LeftLowerLeg", new Vector3(0, -0.40f, 0), "LeftFoot"),
        ("LeftToes", "LeftFoot", new Vector3(0, -0.06f, 0.12f), "LeftToes"),
        ("RightUpperLeg", "Hips", new Vector3(0.10f, -0.05f, 0), "RightUpperLeg"),
        ("RightLowerLeg", "RightUpperLeg", new Vector3(0, -0.42f, 0), "RightLowerLeg"),
        ("RightFoot", "RightLowerLeg", new Vector3(0, -0.40f, 0), "RightFoot"),
        ("RightToes", "RightFoot", new Vector3(0, -0.06f, 0.12f), "RightToes"),
    };

    private static void BuildTestModel()
    {
        Material red = SaveMaterial("Briar_Red", new Color(0.62f, 0.05f, 0.10f));
        Material dark = SaveMaterial("Briar_Dark", new Color(0.12f, 0.09f, 0.12f));
        Material skin = SaveMaterial("Briar_Skin", new Color(0.93f, 0.78f, 0.72f));

        GameObject root = new GameObject(ModelName);
        GameObject armature = new GameObject("Armature");
        armature.transform.SetParent(root.transform, false);

        Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        foreach (var b in Skeleton)
        {
            Transform t = new GameObject(b.name).transform;
            t.SetParent(b.parent == null ? armature.transform : bones[b.parent], false);
            t.localPosition = b.pos;
            bones[b.name] = t;
        }

        // Body: primitives on bones (rigid "mannequin"). A real model uses a SkinnedMeshRenderer instead.
        Segment(bones["Hips"], bones["Neck"], 0.17f, red, "Torso");
        Ball(bones["Head"], new Vector3(0, 0.12f, 0), 0.24f, skin, "HeadMesh");
        Ball(bones["Head"], new Vector3(0, 0.20f, -0.04f), 0.26f, red, "Hair");
        foreach (string side in new[] { "Left", "Right" })
        {
            Segment(bones[side + "UpperArm"], bones[side + "LowerArm"], 0.07f, dark, side + "UpperArmMesh");
            Segment(bones[side + "LowerArm"], bones[side + "Hand"], 0.06f, skin, side + "LowerArmMesh");
            Ball(bones[side + "Hand"], new Vector3(side == "Left" ? -0.05f : 0.05f, 0, 0), 0.10f, skin, side + "HandMesh");
            Segment(bones[side + "UpperLeg"], bones[side + "LowerLeg"], 0.09f, dark, side + "UpperLegMesh");
            Segment(bones[side + "LowerLeg"], bones[side + "Foot"], 0.07f, red, side + "LowerLegMesh");
            Segment(bones[side + "Foot"], bones[side + "Toes"], 0.06f, dark, side + "FootMesh");
        }

        Avatar avatar = BuildAvatar(root);
        Animator animator = root.AddComponent<Animator>();
        animator.avatar = avatar;
        animator.applyRootMotion = false;

        string prefabPath = Root + "/" + ModelName + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        AssetImporter.GetAtPath(prefabPath).assetBundleName = BundleName;
        Debug.Log($"[BriarBuild] {prefabPath} saved (avatar human={avatar.isHuman}, valid={avatar.isValid})");
    }

    private static Avatar BuildAvatar(GameObject root)
    {
        List<HumanBone> human = new List<HumanBone>();
        foreach (var b in Skeleton)
        {
            HumanBone hb = new HumanBone { boneName = b.name, humanName = HumanName(b.human) };
            hb.limit.useDefaultValues = true;
            human.Add(hb);
        }
        List<SkeletonBone> skeleton = new List<SkeletonBone>();
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            skeleton.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
        }
        HumanDescription desc = new HumanDescription
        {
            human = human.ToArray(),
            skeleton = skeleton.ToArray(),
            upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f,
            armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0f, hasTranslationDoF = false
        };
        Avatar avatar = AvatarBuilder.BuildHumanAvatar(root, desc);
        avatar.name = ModelName + "_Avatar";
        string path = Root + "/" + avatar.name + ".asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(avatar, path);
        AssetImporter.GetAtPath(path).assetBundleName = BundleName;
        return avatar;
    }

    // Plays clip a then clip b: every curve of b is shifted by a.length. A property animated in only one
    // of the clips keeps its first/last value during the other one.
    private static AnimationClip Concat(AnimationClip a, AnimationClip b, string name)
    {
        AnimationClip res = new AnimationClip { name = name, frameRate = a.frameRate };
        float offset = a.length;
        const float eps = 0.0001f;
        var bindings = AnimationUtility.GetCurveBindings(a).Concat(AnimationUtility.GetCurveBindings(b)).Distinct();
        foreach (EditorCurveBinding bd in bindings)
        {
            AnimationCurve ca = AnimationUtility.GetEditorCurve(a, bd);
            AnimationCurve cb = AnimationUtility.GetEditorCurve(b, bd);
            List<Keyframe> keys = new List<Keyframe>();
            if (ca != null && ca.length > 0) keys.AddRange(ca.keys);
            else if (cb != null && cb.length > 0) keys.Add(new Keyframe(0f, cb.keys[0].value));
            if (cb != null && cb.length > 0)
            {
                foreach (Keyframe k in cb.keys)
                {
                    Keyframe s = k;
                    s.time = k.time + offset + (k.time <= 0f ? eps : 0f);
                    keys.Add(s);
                }
            }
            else if (ca != null && ca.length > 0) keys.Add(new Keyframe(offset + b.length, ca.keys[ca.length - 1].value));
            AnimationUtility.SetEditorCurve(res, bd, new AnimationCurve(keys.ToArray()));
        }
        AnimationClipSettings s2 = AnimationUtility.GetAnimationClipSettings(res);
        s2.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(res, s2);
        Debug.Log($"[BriarBuild] {name} = {a.name} ({a.length:0.00}s) + {b.name} ({b.length:0.00}s) = {res.length:0.00}s");
        return res;
    }

    // "LeftUpperArm" -> "Left UpperArm" style names used by HumanTrait.BoneName.
    private static string HumanName(string compact)
    {
        foreach (string n in HumanTrait.BoneName)
        {
            if (n.Replace(" ", "") == compact) return n;
        }
        throw new System.Exception("Unknown human bone " + compact);
    }

    private static void Segment(Transform from, Transform to, float radius, Material mat, string name)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.name = name;
        g.transform.SetParent(from, false);
        Vector3 local = from.InverseTransformPoint(to.position);
        g.transform.localPosition = local * 0.5f;
        g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, local.normalized);
        g.transform.localScale = new Vector3(radius * 2f, local.magnitude * 0.5f + radius * 0.5f, radius * 2f);
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static void Ball(Transform parent, Vector3 offset, float size, Material mat, string name)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = offset;
        g.transform.localScale = Vector3.one * size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static Material SaveMaterial(string name, Color color)
    {
        string path = Root + "/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(m);
        AssetImporter.GetAtPath(path).assetBundleName = BundleName;
        return m;
    }

    // ------------------------------------------------------------------ spell icons (local LoL assets, never versioned)

    // assets-source/.../hud/icons2d/*.dds -> Assets/LoL/Icons (git-ignored) -> textures in the bundle,
    // named like the file (briarp, briarq...). The mod makes Sprites from them (BriarModel.GetIcon).
    private static readonly string IconsSource = Path.GetFullPath(Path.Combine(Application.dataPath,
        "../../../assets-source/briar/assets/characters/briar/hud/icons2d"));
    private const string IconsDir = "Assets/LoL/Icons";

    private static void BuildIcons()
    {
        if (!Directory.Exists(IconsSource)) { Debug.Log("[BriarBuild] no icons at " + IconsSource + ": skipped"); return; }
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "LoL/Icons"));
        foreach (string src in Directory.GetFiles(IconsSource, "*.dds"))
            File.Copy(src, Path.Combine(Application.dataPath, "LoL/Icons", Path.GetFileName(src)), true);
        AssetDatabase.Refresh();
        int n = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { IconsDir }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter.GetAtPath(path).assetBundleName = BundleName;
            n++;
        }
        Debug.Log($"[BriarBuild] {n} icons added to the bundle from {IconsDir}");
    }

    // ------------------------------------------------------------------ bundle

    private static void BuildBundle()
    {
        AssetDatabase.SaveAssets();
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Build/StandaloneWindows64"));
        Directory.CreateDirectory(outDir);
        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(outDir, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new System.Exception("[BriarBuild] BuildAssetBundles failed");

        Directory.CreateDirectory(ModAssetsDir);
        string dst = Path.Combine(ModAssetsDir, BundleName + ".bundle");
        File.Copy(Path.Combine(outDir, BundleName), dst, true);
        Debug.Log($"[BriarBuild] Bundle built: {dst} ({new FileInfo(dst).Length / 1024} KB), assets: " +
                  string.Join(", ", AssetDatabase.GetAssetPathsFromAssetBundle(BundleName)));
    }

    private static void EnsureFolders()
    {
        foreach (string f in new[] { Root, Root + "/Materials", Root + "/Settings" })
        {
            if (!AssetDatabase.IsValidFolder(f))
            {
                string parent = Path.GetDirectoryName(f).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, Path.GetFileName(f));
            }
        }
    }
}
