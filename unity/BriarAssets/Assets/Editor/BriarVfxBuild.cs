// Generates Briar's VFX prefabs from the sheets docs/vfx/*.md (their ```vfx block is the source of truth),
// then the preview scene Assets/Briar/VFX/VFX_Preview.unity, and preview captures in docs/vfx/previews/.
//
// Menu: Briar > VFX > Generate.  Batchmode: -executeMethod BriarVfxBuild.BatchGenerate (tools/build-vfx.ps1).
// Inputs (never versioned): PNG and .scb from assets-source/briar/assets/characters/briar/skins/base/particles/.
// Outputs (never versioned): everything under Assets/Briar/VFX/ and docs/vfx/previews/.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class BriarVfxBuild
{
    public const string BundleName = "briar_vfx";
    const string Root = "Assets/Briar/VFX";
    const string TexDir = Root + "/Textures";
    const string GenDir = Root + "/Generated";
    const string PrefabDir = Root + "/Prefabs";
    const string ScenePath = Root + "/VFX_Preview.unity";
    const string BundleSrcDir = Root + "/Bundle";
    static string ModAssetsDir => Path.Combine(RepoRoot, "mods", "Briar", "assets");
    const string BriarModelPath = "Assets/LoL/Generated/Briar_Model.prefab";
    const float LolToUnity = 0.01f;
    // LoL mesh particles (swipes) are modelled facing +Z like the converted model, but LoL rotates them by
    // birthRotation Y = -180: in Unity that puts them behind Briar. Verified on the preview captures (2026-12-13).
    const float MeshYawFix = 180f;
    // Life given to LoL "endless" particles (lifetime -1): the mod stops and destroys the effect itself.
    public const float PersistentLife = 3600f;

    static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));
    static string SheetDir => Path.Combine(RepoRoot, "docs", "vfx");
    static string LolDir => Path.Combine(RepoRoot, "assets-source", "briar", "assets", "characters", "briar", "skins", "base", "particles");
    static string PreviewDir => Path.Combine(RepoRoot, "docs", "vfx", "previews");

    static void Log(string m) => Debug.Log("[BriarVfx] " + m);

    // ------------------------------------------------------------------ entry points
    [MenuItem("Briar/VFX/Generate (prefabs + scene)")]
    public static void GenerateMenu() { Generate(); BuildScene(); }

    public static void BatchGenerate()
    {
        try
        {
            Generate();
            BuildScene();
            CheckScene();
            Capture();
            BuildBundle();
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[BriarVfx] FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    public static List<Sheet> Generate()
    {
        foreach (string d in new[] { "Assets/Briar", Root, TexDir, GenDir, GenDir + "/Materials", GenDir + "/Meshes", PrefabDir }) EnsureFolder(d);
        var sheets = Directory.GetFiles(SheetDir, "*.md").Select(Sheet.Load).Where(s => s != null).ToList();
        foreach (Sheet s in sheets) BuildPrefab(s);
        AssetDatabase.SaveAssets();
        Log($"{sheets.Count} prefab(s) generated: {string.Join(", ", sheets.Select(s => s.effect))}");
        return sheets;
    }

    // ------------------------------------------------------------------ sheet parser
    public class Emitter
    {
        public string name;
        public Dictionary<string, string> kv = new Dictionary<string, string>();
        public string Get(string k, string def = null) => kv.TryGetValue(k, out var v) ? v : def;
        public bool Has(string k) => kv.ContainsKey(k);
    }

    // Every key the generator understands. A key outside these lists is reported (warning) instead of being
    // silently ignored: add it here AND handle it in BuildEmitter (docs/VFX_GUIDE.md, "Étendre le générateur").
    public static readonly HashSet<string> HeaderKeys = new HashSet<string> { "effect", "attach", "anims", "scale", "speed", "rootRotation" };
    public static readonly HashSet<string> EmitterKeys = new HashSet<string>
    {
        "shape", "texture", "blend", "order", "emitterDuration", "delay", "burst", "rate", "countRandom",
        "lifetime", "lifetimeRandom", "linger", "size", "sizeRandom", "sizeCurve", "color", "colorRandom", "colorCurve",
        "facing", "rotation", "rotationRandom", "spin", "velocity", "velocityRandom", "drag", "acceleration", "offset", "spawn",
        "flipbook", "uvOffset", "uvScroll", "uvScale", "flipV", "wrap", "doubleSided", "erosion", "textureMult", "ground",
        "trail",
    };
    // Keys copied from LoL for the record but not (fully) reproduced: no warning, see the sheet's notes.
    public static readonly HashSet<string> InfoOnlyKeys = new HashSet<string> { "linger", "acceleration", "erosion" };

    public class Sheet
    {
        public string effect, attach = "caster";
        public string[] anims = new string[0];
        public float scale = 1;
        public float[] rootRotation; // header rootRotation: x y z (degrees), emitters under a rotated "Pivot" child; absent = no pivot
        public List<Emitter> emitters = new List<Emitter>();

        public static Sheet Load(string path)
        {
            if (Path.GetFileName(path).StartsWith("_")) return null; // _TEMPLATE.md and other non-effect files
            string[] lines = File.ReadAllLines(path);
            int start = Array.FindIndex(lines, l => l.Trim() == "```vfx");
            if (start < 0) return null;
            var s = new Sheet();
            float speed = 1;
            Emitter cur = null;
            for (int i = start + 1; i < lines.Length && lines[i].Trim() != "```"; i++)
            {
                string l = lines[i];
                if (l.Trim().Length == 0 || l.Trim().StartsWith("#")) continue;
                int c = l.IndexOf(':');
                if (c < 0) continue;
                string k = l.Substring(0, c).Trim(), v = l.Substring(c + 1).Trim();
                int hash = v.IndexOf(" #", StringComparison.Ordinal);
                if (hash >= 0) v = v.Substring(0, hash).Trim();
                if (k == "emitter") { cur = new Emitter { name = v }; s.emitters.Add(cur); }
                else if (cur != null && l.StartsWith(" "))
                {
                    cur.kv[k] = v;
                    if (!EmitterKeys.Contains(k)) Debug.LogWarning($"[BriarVfx] {Path.GetFileName(path)} / {cur.name}: unknown key '{k}' ignored (add it to BriarVfxBuild)");
                }
                else if (!HeaderKeys.Contains(k)) Debug.LogWarning($"[BriarVfx] {Path.GetFileName(path)}: unknown header key '{k}' ignored");
                else if (k == "effect") s.effect = v;
                else if (k == "attach") s.attach = v;
                else if (k == "anims") s.anims = v.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                else if (k == "scale") s.scale = F(v);
                else if (k == "speed") speed = F(v);
                else if (k == "rootRotation") s.rootRotation = Fs(v);
            }
            if (speed != 1) s.ApplySpeed(speed);
            return s.effect == null ? null : s;
        }

        // speed: k (header) = the whole effect plays k times faster, LoL proportions kept: times / k, rates and
        // per-second speeds x k (curves are over the normalized particle life: unchanged). Absent key: nothing changes.
        void ApplySpeed(float k)
        {
            string Num(float x) => x.ToString("0.####", CultureInfo.InvariantCulture);
            string Vec(string v, float m) => string.Join(" ", Fs(v).Select(x => Num(x * m)));
            foreach (Emitter e in emitters)
            {
                foreach (string key in new[] { "lifetime", "delay", "emitterDuration", "linger" })
                    if (e.kv.TryGetValue(key, out string v) && F(v) > 0) e.kv[key] = Num(F(v) / k);
                foreach (string key in new[] { "rate", "velocity", "spin", "drag" })
                    if (e.kv.TryGetValue(key, out string v)) e.kv[key] = Vec(v, k);
                if (e.kv.TryGetValue("uvScroll", out string uv))
                    e.kv["uvScroll"] = string.Join(" | ", uv.Split('|').Select(p => p.Split('=')).Select(p => p[0].Trim() + "=" + Vec(p[1], k)));
            }
        }
    }

    static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
    static float[] Fs(string s) => s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(F).ToArray();

    // "t=a b c | t=a b c" -> list of (t, values)
    static List<(float t, float[] v)> Curve(string s) =>
        s.Split('|').Select(p => p.Split('=')).Select(p => (F(p[0]), Fs(p[1]))).OrderBy(k => k.Item1).ToList();

    // "x=0.3..1 y=0.7..1" or "0.5..1.5" -> per-axis (min,max)
    static Dictionary<string, (float min, float max)> Ranges(string s)
    {
        var d = new Dictionary<string, (float, float)>();
        if (s == null) return d;
        foreach (string part in s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string axis = part.Contains("=") ? part.Substring(0, part.IndexOf('=')) : "";
            string r = part.Substring(part.IndexOf('=') + 1);
            string[] mm = r.Split(new[] { ".." }, StringSplitOptions.None);
            d[axis] = (F(mm[0]), F(mm[1]));
        }
        return d;
    }

    static ParticleSystem.MinMaxCurve Rand(float v, (float min, float max)? r) =>
        r is { } x ? new ParticleSystem.MinMaxCurve(v * x.min, v * x.max) : new ParticleSystem.MinMaxCurve(v);

    static AnimationCurve AxisCurve(List<(float t, float[] v)> keys, int axis)
    {
        var c = new AnimationCurve(keys.Select(k => new Keyframe(Mathf.Clamp01(k.t), k.v[Mathf.Min(axis, k.v.Length - 1)])).ToArray());
        for (int i = 0; i < c.length; i++) AnimationUtility.SetKeyLeftTangentMode(c, i, AnimationUtility.TangentMode.Linear);
        for (int i = 0; i < c.length; i++) AnimationUtility.SetKeyRightTangentMode(c, i, AnimationUtility.TangentMode.Linear);
        return c;
    }

    // ------------------------------------------------------------------ prefab
    static void BuildPrefab(Sheet s)
    {
        var root = new GameObject(s.effect);
        root.transform.localScale = Vector3.one * s.scale;
        // rootRotation (header): LoL missiles use another frame (forward = LoL Y): the emitters go under a rotated pivot.
        // Absent key: emitters stay direct children (signature unchanged, docs/VFX_GUIDE.md §6.3).
        Transform parent = root.transform;
        if (s.rootRotation != null)
        {
            var pivot = new GameObject("Pivot");
            pivot.transform.SetParent(root.transform, false);
            pivot.transform.localRotation = Quaternion.Euler(s.rootRotation[0], s.rootRotation[1], s.rootRotation.Length > 2 ? s.rootRotation[2] : 0f);
            parent = pivot.transform;
        }
        int rank = 0;
        var orders = s.emitters.Select(e => int.Parse(e.Get("order", "0"))).Distinct().OrderBy(o => o).ToList();
        foreach (Emitter e in s.emitters)
        {
            var go = new GameObject(e.name);
            go.transform.SetParent(parent, false);
            BuildEmitter(s, e, go, orders.IndexOf(int.Parse(e.Get("order", "0"))));
            rank++;
        }
        string path = $"{PrefabDir}/{s.effect}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        AssetImporter.GetAtPath(path).assetBundleName = ""; // preview prefab; the bundle gets stripped copies (BuildBundle)
    }

    static void BuildEmitter(Sheet s, Emitter e, GameObject go, int orderRank)
    {
        var ps = go.AddComponent<ParticleSystem>();
        var r = go.GetComponent<ParticleSystemRenderer>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        string shape = e.Get("shape", "quad");
        bool isMesh = shape.StartsWith("mesh ");
        string facing = e.Get("facing", "camera");
        float life = F(e.Get("lifetime", "1"));
        // LoL particleLifetime -1 = the particle lives as long as its emitter (emitterDuration); with no emitter
        // duration, until the effect is stopped by code (persistent FX). In-game check 2026-12-13 (frenzy daggers).
        if (life < 0) life = e.Has("emitterDuration") && F(e.Get("emitterDuration")) > 0 ? F(e.Get("emitterDuration")) : PersistentLife;
        var lifeR = Ranges(e.Get("lifetimeRandom"));
        float maxLife = life * (lifeR.TryGetValue("", out var lr) ? lr.max : 1);

        // --- main
        var main = ps.main;
        main.duration = Mathf.Max(F(e.Get("emitterDuration", "0")), maxLife, 0.05f);
        // persistent sheet (an emitter with lifetime -1): the emitters that spawn over time keep spawning until stopped
        main.loop = e.Has("rate") && s.emitters.Any(x => F(x.Get("lifetime", "1")) < 0 && !x.Has("emitterDuration"));
        main.playOnAwake = true;
        main.startDelay = F(e.Get("delay", "0"));   // LoL emitter delay (seconds after the effect starts)
        main.startLifetime = lifeR.TryGetValue("", out var lr2) ? new ParticleSystem.MinMaxCurve(life * lr2.min, life * lr2.max) : new ParticleSystem.MinMaxCurve(life);
        main.simulationSpace = isMesh || facing == "local" ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.gravityModifier = 0;
        main.maxParticles = 64;

        float[] size = Fs(e.Get("size", "1 1 1"));
        if (size.Length < 3) size = new[] { size[0], size.Length > 1 ? size[1] : size[0], 1f };
        var sizeR = Ranges(e.Get("sizeRandom"));
        main.startSize3D = true;
        bool stretched = shape == "stretched";
        // stretched billboard: Unity width = X, length = Y (LoL X = length along the motion)
        float sx = stretched ? size[1] : size[0], sy = stretched ? size[0] : size[1];
        main.startSizeX = Rand(sx, sizeR.TryGetValue(stretched ? "y" : "x", out var rx) ? rx : ((float, float)?)null);
        main.startSizeY = Rand(sy, sizeR.TryGetValue(stretched ? "x" : "y", out var ry) ? ry : ((float, float)?)null);
        main.startSizeZ = isMesh ? size[2] : 1f;

        // rotation (LoL -> Unity mirrors X: rotations about Y and Z change sign)
        float[] rot = Fs(e.Get("rotation", "0 0 0"));
        bool randomRot = e.Has("rotationRandom");
        if (isMesh)
        {
            main.startRotation3D = true;
            main.startRotationX = rot[0] * Mathf.Deg2Rad;
            main.startRotationY = (randomRot && Ranges(e.Get("rotationRandom")).ContainsKey("y")) ? new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2) : new ParticleSystem.MinMaxCurve(-(rot[1] + MeshYawFix) * Mathf.Deg2Rad);
            main.startRotationZ = -rot[2] * Mathf.Deg2Rad;
        }
        else if (!stretched)
        {
            main.startRotation = randomRot ? new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2) : new ParticleSystem.MinMaxCurve(rot[0] * Mathf.Deg2Rad);
        }

        // color
        float[] col = Fs(e.Get("color", "1 1 1 1"));
        var colR = Ranges(e.Get("colorRandom"));
        Color c0 = new Color(col[0], col[1], col[2], col[3]);
        if (colR.TryGetValue("a", out var ar))
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(c0.r, c0.g, c0.b, c0.a * ar.min), new Color(c0.r, c0.g, c0.b, Mathf.Clamp01(c0.a * ar.max)));
        else main.startColor = c0;

        // --- emission
        var em = ps.emission;
        em.rateOverTime = 0;
        float count = F(e.Get("burst", e.Get("rate", "1")));
        var countR = Ranges(e.Get("countRandom"));
        if (e.Has("burst"))
        {
            short min = (short)Mathf.Max(1, Mathf.RoundToInt(count * (countR.TryGetValue("", out var cr) ? cr.min : 1)));
            short max = (short)Mathf.Max(min, Mathf.RoundToInt(count * (countR.TryGetValue("", out var cr2) ? cr2.max : 1)));
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, min, max) });
        }
        else em.rateOverTime = count;

        // --- shape / velocity
        var sh = ps.shape;
        sh.enabled = false;
        float[] vel = e.Has("velocity") ? Fs(e.Get("velocity")).Select(v => v * s.scale / s.scale).ToArray() : null;
        var velR = Ranges(e.Get("velocityRandom"));
        string spawn = e.Get("spawn");
        main.startSpeed = 0;
        if (spawn != null)
        {
            string[] p = spawn.Split(' ');
            float radius = p.Length > 1 ? F(p[1]) : 0;
            bool radial = spawn.EndsWith("radial");
            sh.enabled = true;
            sh.radius = Mathf.Max(radius, 0.001f);
            sh.radiusThickness = 1;
            if (p[0] == "sphere") sh.shapeType = ParticleSystemShapeType.Sphere;
            else { sh.shapeType = ParticleSystemShapeType.Circle; sh.rotation = new Vector3(-90, 0, 0); } // horizontal ring
            if (radial && vel != null)
            {
                float speed = new Vector3(vel[0], vel[1], vel[2]).magnitude;
                var vr = velR.Values.Cast<(float min, float max)?>().FirstOrDefault();
                main.startSpeed = Rand(speed, vr);
                vel = null;
            }
        }
        if (vel != null && vel.Any(v => v != 0))
        {
            var vol = ps.velocityOverLifetime;
            vol.enabled = true;
            vol.space = ParticleSystemSimulationSpace.Local;
            vol.x = Rand(-vel[0], velR.TryGetValue("x", out var vx) ? vx : ((float, float)?)null);
            vol.y = Rand(vel[1], velR.TryGetValue("y", out var vy) ? vy : ((float, float)?)null);
            vol.z = Rand(vel[2], velR.TryGetValue("z", out var vz) ? vz : ((float, float)?)null);
            // Unity needs the 3 axes in the same mode ("Particle Velocity curves must all be in the same mode", logged
            // every frame, the module ignored): with a random axis, the constant ones become a two-constant range (min = max).
            if (vol.x.mode != vol.y.mode || vol.y.mode != vol.z.mode)
            {
                ParticleSystem.MinMaxCurve Two(ParticleSystem.MinMaxCurve c) =>
                    c.mode == ParticleSystemCurveMode.Constant ? new ParticleSystem.MinMaxCurve(c.constant, c.constant) : c;
                vol.x = Two(vol.x); vol.y = Two(vol.y); vol.z = Two(vol.z);
            }
        }
        if (e.Has("offset"))
        {
            float[] o = Fs(e.Get("offset"));
            go.transform.localPosition = new Vector3(-o[0], o[1], o[2]);
        }
        // ground: true = LoL decal / ArbitraryQuad laid on the ground: the emitter is turned 90° on X (use with facing: local,
        // the quad then faces the transform: flat). Absent key: nothing changes (signature, docs/VFX_GUIDE.md §6.3).
        if (e.Get("ground") == "true")
        {
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            // Under a rootRotation pivot (LoL missile frame): still flat on the ground of the effect's root (2026-12-14, R).
            if (s.rootRotation != null)
                go.transform.localRotation = Quaternion.Inverse(Quaternion.Euler(s.rootRotation[0], s.rootRotation[1],
                    s.rootRotation.Length > 2 ? s.rootRotation[2] : 0f)) * Quaternion.Euler(90f, 0f, 0f);
        }
        if (e.Has("drag"))
        {
            var lim = ps.limitVelocityOverLifetime;
            lim.enabled = true;
            lim.limit = 1000;
            lim.drag = Fs(e.Get("drag")).Max();
            lim.multiplyDragByParticleSize = false;
            lim.multiplyDragByParticleVelocity = false;
        }
        if (e.Has("spin"))
        {
            float[] sp = Fs(e.Get("spin"));
            var rol = ps.rotationOverLifetime;
            rol.enabled = true;
            rol.z = sp.Select(Mathf.Abs).Max() * Mathf.Deg2Rad;
        }

        // --- size / color over life
        if (e.Has("sizeCurve"))
        {
            var keys = Curve(e.Get("sizeCurve"));
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.separateAxes = true;
            int ax = stretched ? 1 : 0, ay = stretched ? 0 : 1;
            sol.x = new ParticleSystem.MinMaxCurve(1, AxisCurve(keys, ax));
            sol.y = new ParticleSystem.MinMaxCurve(1, AxisCurve(keys, ay));
            sol.z = new ParticleSystem.MinMaxCurve(1, isMesh ? AxisCurve(keys, 2) : AnimationCurve.Constant(0, 1, 1));
        }
        if (e.Has("colorCurve"))
        {
            var keys = Curve(e.Get("colorCurve"));
            if (keys.Count > 8) keys = keys.Take(8).ToList();
            var g = new Gradient();
            g.SetKeys(
                keys.Select(k => new GradientColorKey(new Color(k.v[0], k.v[1], k.v[2]), Mathf.Clamp01(k.t))).ToArray(),
                keys.Select(k => new GradientAlphaKey(k.v[3], Mathf.Clamp01(k.t))).ToArray());
            var col2 = ps.colorOverLifetime;
            col2.enabled = true;
            col2.color = g;
        }

        // --- flipbook
        if (e.Has("flipbook"))
        {
            string[] fb = e.Get("flipbook").Split(' ');
            int tx = (int)F(fb[0]), ty = (int)F(fb[1]);
            int frames = fb.Where(x => x.StartsWith("frames=")).Select(x => int.Parse(x.Substring(7))).DefaultIfEmpty(tx * ty).First();
            var tsa = ps.textureSheetAnimation;
            tsa.enabled = true;
            tsa.numTilesX = tx;
            tsa.numTilesY = ty;
            tsa.frameOverTime = new ParticleSystem.MinMaxCurve(0);
            tsa.startFrame = fb.Contains("random") ? new ParticleSystem.MinMaxCurve(0, frames - 0.01f) : new ParticleSystem.MinMaxCurve(0);
        }

        // --- renderer
        r.sortingFudge = 0;
        r.alignment = facing == "local" || isMesh ? ParticleSystemRenderSpace.Local : ParticleSystemRenderSpace.View;
        if (isMesh)
        {
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = LoadScb(shape.Substring(5).Trim());
        }
        else if (stretched)
        {
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.lengthScale = 1;
            r.velocityScale = 0;
        }
        else r.renderMode = ParticleSystemRenderMode.Billboard;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.sharedMaterial = BuildMaterial(s, e, orderRank);

        // --- trail (LoL VfxPrimitiveArbitraryTrail): the particles are joined into one ribbon, in birth order,
        // drawn with the emitter's material; the particles themselves are not drawn. Width = particle size X.
        // UV scrolling and flipbooks do not apply to the ribbon (texture stretched once along it).
        bool trail = e.Get("trail") == "ribbon";
        if (trail)
        {
            var tr = ps.trails;
            tr.enabled = true;
            tr.mode = ParticleSystemTrailMode.Ribbon;
            tr.ribbonCount = 1;
            tr.textureMode = ParticleSystemTrailTextureMode.Stretch;
            tr.inheritParticleColor = true;
            tr.sizeAffectsWidth = true;
            tr.widthOverTrail = new ParticleSystem.MinMaxCurve(1f);
            tr.dieWithParticles = true;
            main.maxParticles = 1000;
            r.renderMode = ParticleSystemRenderMode.None;
            r.trailMaterial = r.sharedMaterial;
            if (ps.textureSheetAnimation.enabled) { var t2 = ps.textureSheetAnimation; t2.enabled = false; }
        }

        // --- UV scrolling (LoL particleUVScrollRate)
        if (!trail && (e.Has("uvScroll") || e.Has("uvOffset") || e.Has("uvScale") || e.Has("flipV")))
        {
            var uv = go.AddComponent<BriarFxUvScroll>();
            float[] off = e.Has("uvOffset") ? Fs(e.Get("uvOffset")) : new[] { 0f, 0f };
            float[] sc = e.Has("uvScale") ? Fs(e.Get("uvScale")) : new[] { 1f, 1f };
            uv.uvOffset = new Vector2(off[0], off[1]);
            uv.uvScale = new Vector2(sc[0], sc[1]);
            uv.flipV = e.Get("flipV") == "true";
            uv.lifetime = life;
            if (e.Has("uvScroll"))
            {
                var keys = Curve(e.Get("uvScroll"));
                if (keys.Count == 1) keys.Add((1f, keys[0].v));
                uv.scrollU = AxisCurve(keys, 0);
                uv.scrollV = AxisCurve(keys, 1);
            }
        }
    }

    // ------------------------------------------------------------------ materials and textures
    static Material BuildMaterial(Sheet s, Emitter e, int orderRank)
    {
        string path = $"{GenDir}/Materials/{s.effect}_{e.name}.mat";
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
        m.shader = shader;
        m.shaderKeywords = Array.Empty<string>();

        bool additive = e.Get("blend", "alpha") == "additive";
        m.SetFloat("_Surface", 1);                      // transparent
        m.SetFloat("_Blend", additive ? 2 : 0);         // URP BlendMode: Alpha=0, Additive=2
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
        m.SetFloat("_ZWrite", 0);
        m.SetFloat("_Cull", e.Get("doubleSided") == "true" ? 0 : 2);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent + orderRank;
        m.SetColor("_BaseColor", Color.white);

        string tex = e.Get("texture");
        string mult = e.Get("textureMult");
        bool clamp = e.Get("wrap") == "clamp";
        Texture2D t = mult != null ? MultipliedTexture(tex, mult, clamp) : ImportTexture(tex, clamp);
        m.SetTexture("_BaseMap", t);
        EditorUtility.SetDirty(m);
        return m;
    }

    // A LoL file by name: first Briar's particle folder, then anywhere under assets-source/ (effects often reuse
    // textures or meshes of other champions, e.g. aurelionsol_base_r_erosionshapes01).
    static string FindSource(string name, string ext)
    {
        string direct = Path.Combine(LolDir, name + ext);
        if (File.Exists(direct)) return direct;
        string root = Path.Combine(RepoRoot, "assets-source");
        string found = Directory.Exists(root) ? Directory.EnumerateFiles(root, name + ext, SearchOption.AllDirectories).FirstOrDefault() : null;
        if (found != null) Log($"{name}{ext} found outside Briar's particle folder: {found}");
        return found ?? direct;
    }

    static Texture2D ImportTexture(string name, bool clamp)
    {
        string src = FindSource(name, ".png");
        if (!File.Exists(src)) { Debug.LogWarning($"[BriarVfx] missing texture {src}"); return null; }
        string dst = $"{TexDir}/{name}.png";
        string full = Path.Combine(RepoRoot, "unity", "BriarAssets", dst);
        if (!File.Exists(full) || File.GetLastWriteTimeUtc(full) < File.GetLastWriteTimeUtc(src))
        {
            File.Copy(src, full, true);
            AssetDatabase.ImportAsset(dst, ImportAssetOptions.ForceUpdate);
        }
        ConfigureTexture(dst, clamp);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(dst);
    }

    static void ConfigureTexture(string path, bool clamp)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        var wrap = clamp ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
        if (ti.alphaIsTransparency && ti.wrapMode == wrap && ti.textureType == TextureImporterType.Default && ti.sRGBTexture) return;
        ti.textureType = TextureImporterType.Default;
        ti.sRGBTexture = true;
        ti.alphaSource = TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency = true;
        ti.wrapMode = wrap;
        ti.mipmapEnabled = true;
        ti.textureCompression = TextureImporterCompression.CompressedHQ;
        ti.SaveAndReimport();
    }

    // LoL textureMult: second texture multiplied on the first. Baked here into one texture.
    static Texture2D MultipliedTexture(string a, string b, bool clamp)
    {
        string pa = FindSource(a, ".png"), pb = FindSource(b, ".png");
        if (!File.Exists(pa) || !File.Exists(pb)) return ImportTexture(a, clamp);
        var ta = new Texture2D(2, 2); ta.LoadImage(File.ReadAllBytes(pa));
        var tb = new Texture2D(2, 2); tb.LoadImage(File.ReadAllBytes(pb));
        int w = Mathf.Max(ta.width, tb.width), h = Mathf.Max(ta.height, tb.height);
        var o = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                px[y * w + x] = ta.GetPixelBilinear(u, v) * tb.GetPixelBilinear(u, v);
            }
        o.SetPixels(px);
        string dst = $"{GenDir}/{a}_x_{b}.png";
        File.WriteAllBytes(Path.Combine(RepoRoot, "unity", "BriarAssets", dst), o.EncodeToPNG());
        AssetDatabase.ImportAsset(dst, ImportAssetOptions.ForceUpdate);
        ConfigureTexture(dst, clamp);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(dst);
    }

    // ------------------------------------------------------------------ .scb (r3d2Mesh 3.2) -> Mesh asset
    static Mesh LoadScb(string name)
    {
        string src = FindSource(name, ".scb");
        string dst = $"{GenDir}/Meshes/{name}.asset";
        if (!File.Exists(src)) { Debug.LogWarning($"[BriarVfx] missing mesh {src}"); return null; }
        using var br = new BinaryReader(File.OpenRead(src));
        string magic = new string(br.ReadChars(8));
        if (magic != "r3d2Mesh") throw new Exception($"{name}.scb: bad magic {magic}");
        ushort major = br.ReadUInt16(), minor = br.ReadUInt16();
        br.ReadBytes(128);                                 // object name
        int vCount = br.ReadInt32(), fCount = br.ReadInt32();
        uint flags = major >= 3 && minor >= 2 ? br.ReadUInt32() : 0;
        br.ReadBytes(24);                                  // bounding box (unreliable)
        uint vType = major >= 3 && minor >= 2 ? br.ReadUInt32() : 0;
        var pos = new Vector3[vCount];
        for (int i = 0; i < vCount; i++) pos[i] = new Vector3(-br.ReadSingle(), br.ReadSingle(), br.ReadSingle()) * LolToUnity; // mirror X like the model
        if (vType == 1) br.ReadBytes(vCount * 4);         // vertex colors (unused)
        br.ReadBytes(12);                                  // central point
        var verts = new List<Vector3>(); var uvs = new List<Vector2>(); var tris = new List<int>();
        for (int f = 0; f < fCount; f++)
        {
            int i0 = br.ReadInt32(), i1 = br.ReadInt32(), i2 = br.ReadInt32();
            br.ReadBytes(64);                              // material name
            float u0 = br.ReadSingle(), u1 = br.ReadSingle(), u2 = br.ReadSingle();
            float v0 = br.ReadSingle(), v1 = br.ReadSingle(), v2 = br.ReadSingle();
            int b = verts.Count;
            verts.Add(pos[i0]); verts.Add(pos[i1]); verts.Add(pos[i2]);
            uvs.Add(new Vector2(u0, 1 - v0)); uvs.Add(new Vector2(u1, 1 - v1)); uvs.Add(new Vector2(u2, 1 - v2));
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 1); // X mirrored: reverse the winding
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(dst);
        if (existing != null) { EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
        else AssetDatabase.CreateAsset(mesh, dst);
        Log($"mesh {name}: {vCount} verts, {fCount} faces, flags {flags}, bounds {mesh.bounds.min:F2} .. {mesh.bounds.max:F2}");
        return mesh;
    }

    // ------------------------------------------------------------------ preview scene
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.5f);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Sol";
        ground.transform.localScale = new Vector3(2, 1, 2);
        ground.GetComponent<Renderer>().sharedMaterial = SimpleLit("M_Preview_Ground", new Color(0.32f, 0.32f, 0.34f));

        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.13f, 0.14f, 0.17f);
        cam.fieldOfView = 40;
        cam.transform.position = new Vector3(0.8f, 3.2f, -5.2f);
        cam.transform.LookAt(new Vector3(0.8f, 0.8f, 0.6f));

        var preview = new GameObject("VFX Preview").AddComponent<BriarVfxPreview>();
        var fx = new List<GameObject>();
        var sheets = Directory.GetFiles(SheetDir, "*.md").Select(Sheet.Load).Where(x => x != null).ToList();
        // One station per animation of the mod (sheet field "anims"): Briar + a target + every effect linked to
        // that animation, so a whole FX (trail + impact...) plays together. A sheet without "anims" gets its own
        // station, named after the effect (useful while a new effect is not yet linked to an animation).
        var groups = sheets.SelectMany(s => s.anims).Distinct().OrderBy(a => a)
            .Select(a => (name: a, list: sheets.Where(s => s.anims.Contains(a)).ToList()))
            .Concat(sheets.Where(s => s.anims.Length == 0).OrderBy(s => s.effect).Select(s => (name: s.effect, list: new List<Sheet> { s })))
            .ToList();
        float x = 0;
        foreach (var (anim, group) in groups)
        {
            var station = new GameObject("FX " + anim).transform;
            station.position = new Vector3(x, 0, 0);
            Mannequin(station, "Briar");                                  // Briar at the origin, facing +Z
            Transform target = Dummy(station, new Vector3(0, 0, 1.2f));   // target 1.2 m in front of her
            var parts = new List<string>();
            foreach (Sheet s in group)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{s.effect}.prefab");
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                if (s.attach == "target")
                {
                    // impact: on the target, chest height, facing Briar
                    inst.transform.SetParent(target, false);
                    inst.transform.localPosition = new Vector3(0, 0.9f, 0);
                    inst.transform.localRotation = Quaternion.Euler(0, 180, 0);
                }
                else if (s.attach == "targetGround")
                {
                    // ground FX (zone): at the target's feet, facing Briar
                    inst.transform.SetParent(target, false);
                    inst.transform.localRotation = Quaternion.Euler(0, 180, 0);
                }
                else if (s.attach.StartsWith("bone "))
                {
                    // "bone <Name>": in game, on that bone of Briar's model; the preview mannequin has no bones,
                    // so the effect sits where her hands are (R_ = her right = +X here, L_ = -X; others: chest)
                    string bone = s.attach.Substring(5);
                    Transform b = station.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == bone);
                    if (b != null)
                    {
                        // the preview model is Briar's real model: put the FX on the real bone, world scale kept,
                        // and show her frenzy look (HeadFrenzy + FrenzyDaggers, as BriarW.ClientTick does in game)
                        Vector3 world = inst.transform.localScale;
                        inst.transform.SetParent(b, false);
                        Vector3 ls = b.lossyScale;
                        inst.transform.localScale = new Vector3(world.x / ls.x, world.y / ls.y, world.z / ls.z);
                        foreach (Transform t in station.GetComponentsInChildren<Transform>(true))
                            if (t.name == "FrenzyDaggers" || t.name == "HeadFrenzy") t.gameObject.SetActive(true);
                            else if (t.name == "HeadBase") t.gameObject.SetActive(false);
                    }
                    else
                    {
                        Debug.LogWarning($"[BriarVfx] bone '{bone}' not found on the preview model: placed by hand");
                        float side = bone.StartsWith("R_") ? 1 : bone.StartsWith("L_") ? -1 : 0;
                        inst.transform.SetParent(station, false);
                        inst.transform.localPosition = side != 0 ? new Vector3(0.3f * side, 0.95f, 0.25f) : new Vector3(0, 1.1f, 0);
                    }
                }
                else inst.transform.SetParent(station, false);
                fx.Add(inst);
                parts.Add(s.effect.Replace("Briar_Base_", ""));
            }
            Label(station, anim + "\n" + string.Join(" + ", parts), new Vector3(0, 2.4f, 0.6f));
            x += 3.5f;
        }
        preview.effects = fx.ToArray();
        cam.transform.position = new Vector3(x / 2 - 1.25f, 3.0f, -4.6f);
        cam.transform.LookAt(new Vector3(x / 2 - 1.25f, 0.9f, 0.6f));

        EditorSceneManager.SaveScene(scene, ScenePath);
        Log("scene saved: " + ScenePath);
    }

    static Transform Mannequin(Transform parent, string name)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(BriarModelPath);
        GameObject go;
        if (model != null) go = (GameObject)PrefabUtility.InstantiatePrefab(model);
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule); // 1.6 m mannequin
            go.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f);
            go.transform.localPosition = new Vector3(0, 0.8f, 0);
            go.GetComponent<Renderer>().sharedMaterial = SimpleLit("M_Preview_Mannequin", new Color(0.6f, 0.55f, 0.5f));
        }
        go.name = name;
        go.transform.SetParent(parent, false);
        // nose: shows where "forward" (+Z) is
        var nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.name = "Avant (+Z)";
        UnityEngine.Object.DestroyImmediate(nose.GetComponent<Collider>());
        nose.transform.SetParent(parent, false);
        nose.transform.localPosition = new Vector3(0, 0.02f, 0.45f);
        nose.transform.localScale = new Vector3(0.08f, 0.04f, 0.3f);
        nose.GetComponent<Renderer>().sharedMaterial = SimpleLit("M_Preview_Nose", new Color(0.9f, 0.8f, 0.2f));
        return go.transform;
    }

    static Transform Dummy(Transform parent, Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Cible";
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        var holder = new GameObject("Cible (centre au sol)").transform;
        holder.SetParent(parent, false);
        holder.localPosition = pos;
        go.transform.SetParent(holder, false);
        go.transform.localScale = new Vector3(0.6f, 0.85f, 0.6f);
        go.transform.localPosition = new Vector3(0, 0.85f, 0);
        go.GetComponent<Renderer>().sharedMaterial = SimpleLit("M_Preview_Target", new Color(0.35f, 0.45f, 0.6f));
        return holder;
    }

    static void Label(Transform parent, string text, Vector3 pos)
    {
        var go = new GameObject("Nom : " + text);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.characterSize = 0.06f;
        tm.fontSize = 48;
        tm.color = Color.white;
        tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
    }

    static Material SimpleLit(string name, Color c)
    {
        string path = $"{GenDir}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", c);
        return m;
    }

    // ------------------------------------------------------------------ checks and captures
    static void CheckScene()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var p = UnityEngine.Object.FindFirstObjectByType<BriarVfxPreview>();
        if (p == null || p.effects.Length == 0 || p.effects.Any(e => e == null)) throw new Exception("preview scene: effects missing");
        foreach (GameObject fx in p.effects)
            foreach (var r in fx.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (r.sharedMaterial == null || r.sharedMaterial.shader == null || !r.sharedMaterial.shader.isSupported) throw new Exception($"{fx.name}/{r.name}: bad material");
                if (r.sharedMaterial.GetTexture("_BaseMap") == null) Debug.LogWarning($"[BriarVfx] {fx.name}/{r.name}: no texture");
                if (r.renderMode == ParticleSystemRenderMode.Mesh && r.mesh == null) throw new Exception($"{fx.name}/{r.name}: no mesh");
            }
        Log($"scene check OK: {scene.name}, {p.effects.Length} effect(s)");
    }

    static void Capture()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) { Log("no GPU (-nographics): captures skipped"); return; }
        Directory.CreateDirectory(PreviewDir);
        var p = UnityEngine.Object.FindFirstObjectByType<BriarVfxPreview>();
        var cam = Camera.main;
        var rt = new RenderTexture(960, 540, 24);
        var shot = new Texture2D(960, 540, TextureFormat.RGB24, false);
        float[] times = { 0.05f, 0.12f, 0.22f, 0.35f };
        foreach (var tm in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None)) tm.gameObject.SetActive(false); // labels face the front camera only
        cam.targetTexture = rt; cam.Render(); cam.Render();                                  // warm-up (first frame was garbage)
        foreach (Transform station in p.effects.Select(f => f.GetComponentInParent<Transform>().root).Distinct())
        {
            // frame on this FX (one station = one attack animation), from the side
            Vector3 c = station.position + new Vector3(0, 0.9f, 0.6f);
            cam.transform.position = c + new Vector3(3.2f, 1.6f, -1.6f);
            cam.transform.LookAt(c);
            var mine = p.effects.Where(f => f.transform.root == station).ToList();
            foreach (GameObject other in p.effects) other.SetActive(mine.Contains(other));
            // The 4 capture times fit a 0.5 s effect (attacks); longer effects (spells) are spread over their duration.
            var systems = mine.SelectMany(f => f.GetComponentsInChildren<ParticleSystem>(true)).ToList();
            float duration = systems.Where(ps => ps.main.startLifetime.constantMax < PersistentLife).Select(ps => ps.main.startDelay.constantMax + ps.main.startLifetime.constantMax).DefaultIfEmpty(0.5f).Max();
            float stretch = Mathf.Max(1f, duration / 0.5f);
            float[] shots = times.Select(t => t * stretch).ToArray();
            var strip = new Texture2D(960 * times.Length / 2, 540 / 2 * 1, TextureFormat.RGB24, false);
            for (int i = 0; i < shots.Length; i++)
            {
                foreach (var ps in systems)
                {
                    ps.Simulate(shots[i], false, true, false);
                    var uv = ps.GetComponent<BriarFxUvScroll>();
                    if (uv != null) uv.Apply(shots[i]);
                }
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                shot.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                shot.Apply();
                // half-size copy into the strip
                for (int y = 0; y < 270; y++)
                    for (int xx = 0; xx < 480; xx++)
                        strip.SetPixel(i * 480 + xx, y, shot.GetPixel(xx * 2, y * 2));
            }
            strip.Apply();
            string file = Path.Combine(PreviewDir, station.name.Replace(" ", "_") + ".png");
            File.WriteAllBytes(file, strip.EncodeToPNG());
            Log($"capture: {file} (t = {string.Join(", ", shots.Select(t => t.ToString("0.00", CultureInfo.InvariantCulture)))} s)");
        }
        cam.targetTexture = null;
        RenderTexture.active = null;
    }

    // ------------------------------------------------------------------ asset bundle for the mod
    // The game cannot resolve BriarFxUvScroll (a script of this Unity project): the bundle gets copies of the
    // prefabs without it, and its settings go to briar_vfx_uv.txt, read by the mod (BriarVfx.cs), one line per emitter:
    //   prefab|emitter|offU offV|scaleU scaleV|flipV|lifetime|t=u v;t=u v;...
    [MenuItem("Briar/VFX/Build bundle")]
    public static void BuildBundle()
    {
        EnsureFolder(BundleSrcDir);
        var assets = new List<string>();
        var uvLines = new List<string>();
        foreach (string src in Directory.GetFiles(Path.Combine(RepoRoot, "unity", "BriarAssets", PrefabDir), "*.prefab"))
        {
            string name = Path.GetFileNameWithoutExtension(src);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{name}.prefab"));
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var uv in go.GetComponentsInChildren<BriarFxUvScroll>(true))
            {
                var keys = uv.scrollU.keys.Select(k => k.time).Union(uv.scrollV.keys.Select(k => k.time)).OrderBy(t => t)
                    .Select(t => $"{t.ToString(CultureInfo.InvariantCulture)}={uv.scrollU.Evaluate(t).ToString(CultureInfo.InvariantCulture)} {uv.scrollV.Evaluate(t).ToString(CultureInfo.InvariantCulture)}");
                uvLines.Add(string.Join("|", name, uv.name,
                    $"{uv.uvOffset.x.ToString(CultureInfo.InvariantCulture)} {uv.uvOffset.y.ToString(CultureInfo.InvariantCulture)}",
                    $"{uv.uvScale.x.ToString(CultureInfo.InvariantCulture)} {uv.uvScale.y.ToString(CultureInfo.InvariantCulture)}",
                    uv.flipV ? "1" : "0", uv.lifetime.ToString(CultureInfo.InvariantCulture), string.Join(";", keys)));
                UnityEngine.Object.DestroyImmediate(uv);
            }
            string dst = $"{BundleSrcDir}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, dst);
            UnityEngine.Object.DestroyImmediate(go);
            assets.Add(dst);
        }
        string txt = $"{BundleSrcDir}/briar_vfx_uv.txt";
        File.WriteAllText(Path.Combine(RepoRoot, "unity", "BriarAssets", txt), string.Join("\n", uvLines));
        AssetDatabase.ImportAsset(txt, ImportAssetOptions.ForceUpdate);
        assets.Add(txt);

        // Manifest read by the mod (BriarVfx.cs): one line per effect "effect|attach|anim anim...".
        // Lets the mod play any effect by name (console briar_fx_play) without hard-coding it.
        var manifest = Directory.GetFiles(SheetDir, "*.md").Select(Sheet.Load).Where(s => s != null)
            .Select(s => $"{s.effect}|{s.attach}|{string.Join(" ", s.anims)}");
        string man = $"{BundleSrcDir}/briar_vfx_manifest.txt";
        File.WriteAllText(Path.Combine(RepoRoot, "unity", "BriarAssets", man), string.Join("\n", manifest));
        AssetDatabase.ImportAsset(man, ImportAssetOptions.ForceUpdate);
        assets.Add(man);

        string outDir = Path.Combine(RepoRoot, "unity", "BriarAssets", "Build", "vfx");
        Directory.CreateDirectory(outDir);
        var build = new AssetBundleBuild { assetBundleName = BundleName, assetNames = assets.ToArray() };
        var abManifest = BuildPipeline.BuildAssetBundles(outDir, new[] { build }, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (abManifest == null) throw new Exception("BuildAssetBundles failed");
        Directory.CreateDirectory(ModAssetsDir);
        string bundle = Path.Combine(ModAssetsDir, BundleName + ".bundle");
        File.Copy(Path.Combine(outDir, BundleName), bundle, true);
        Log($"bundle built: {bundle} ({new FileInfo(bundle).Length / 1024} KB), {assets.Count} assets, {uvLines.Count} UV-scroll emitters");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
