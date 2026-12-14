// LolVfx: turns a League of Legends VFX system (ritobin text dump, *.py) into the first draft of a
// docs/vfx/<effect>.md sheet, in Shape of Dreams / Unity units.
//
//   dotnet run --project tools/LolVfx -- <skin0.py> <Effect> [<Effect>...] [--out docs/vfx] [--force]
//
// The sheet is then edited by hand and becomes the source of truth: the Unity generator
// (unity/BriarAssets/Assets/Editor/BriarVfxBuild.cs) reads its ```vfx block, never the LoL files.
// An existing sheet is never overwritten without --force.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

static class Program
{
    const float LolToUnity = 0.01f; // 1 LoL unit = 1 cm (briar.glb = LoL mesh / 100, 1.60 m tall)

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        string outDir = "docs/vfx";
        bool force = false;
        string? textureDir = null;
        var pos = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--out") outDir = args[++i];
            else if (args[i] == "--force") force = true;
            else if (args[i] == "--textures") textureDir = args[++i];
            else pos.Add(args[i]);
        }
        if (pos.Count < 2) { Console.Error.WriteLine("usage: LolVfx <skin.py | stars_lol_vfx.json> <Effect>... [--out dir] [--force] [--textures dir]"); return 1; }

        // skin0.py (ritobin text) or the JSON of richie's Workshop mods (JsonSource.cs).
        Node root = pos[0].EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            ? JsonSource.Load(pos[0], textureDir, pos.Skip(1).ToHashSet())
            : Ritobin.Parse(File.ReadAllLines(pos[0]));
        Node entries = root.Child("entries");
        Directory.CreateDirectory(outDir);
        foreach (string effect in pos.Skip(1))
        {
            // Exact system name first (works for any champion), then Briar's prefix, then any "<prefix>_<name>".
            Node sys = entries.Children.FirstOrDefault(c => c.Name.EndsWith("/Particles/" + effect + "\""))
                    ?? entries.Children.FirstOrDefault(c => c.Name.EndsWith("/Particles/Briar_Base_" + effect + "\""))
                    ?? entries.Children.FirstOrDefault(c => c.Name.Contains("/Particles/") && c.Name.EndsWith("_" + effect + "\""));
            if (sys == null) { Console.Error.WriteLine("not found: " + effect); return 2; }
            string full = sys.Name.Trim('"').Split('/').Last();
            string path = Path.Combine(outDir, full + ".md");
            if (File.Exists(path) && !force) { Console.WriteLine("kept (exists): " + path); continue; }
            File.WriteAllText(path, Sheet.Write(full, sys), new UTF8Encoding(false));
            Console.WriteLine("written: " + path);
        }
        return 0;
    }

    // ---------------------------------------------------------------- ritobin text parser
    public class Node
    {
        public string Name = "";   // field name, or map key, or "" for list items
        public string Type = "";   // class name (VfxEmitterDefinitionData...) or value type (f32, vec3...)
        public string Value;       // leaf value text
        public List<Node> Children = new();
        public Node Child(string name) => Children.FirstOrDefault(c => c.Name == name);
        public IEnumerable<Node> All(string name) => Children.Where(c => c.Name == name);
    }

    static class Ritobin
    {
        static readonly Regex Named = new(@"^([A-Za-z0-9_]+|""[^""]*""|0x[0-9a-fA-F]+)\s*(?::\s*([^=]+?))?\s*=\s*(.*)$");

        public static Node Parse(string[] lines)
        {
            var root = new Node { Name = "<root>" };
            var stack = new Stack<Node>();
            stack.Push(root);
            foreach (string raw in lines)
            {
                string l = raw.Trim();
                if (l.Length == 0 || l.StartsWith("#")) continue;
                if (l == "}") { stack.Pop(); continue; }
                Node n = new Node();
                string rest = l;
                var m = Named.Match(l);
                if (m.Success && !l.StartsWith("{"))
                {
                    n.Name = m.Groups[1].Value;
                    n.Type = m.Groups[2].Value.Trim();
                    rest = m.Groups[3].Value.Trim();
                }
                if (rest.EndsWith("{}"))
                {
                    string cls = rest[..^2].Trim();
                    if (cls.Length > 0) n.Type = cls;
                    stack.Peek().Children.Add(n);
                }
                else if (rest.EndsWith("{") )
                {
                    string cls = rest[..^1].Trim();
                    if (cls.Length > 0) n.Type = cls;
                    stack.Peek().Children.Add(n);
                    stack.Push(n);
                }
                else
                {
                    n.Value = rest;
                    stack.Peek().Children.Add(n);
                }
            }
            return root;
        }
    }

    // ---------------------------------------------------------------- LoL value helpers
    static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
    static float[] Vec(string s) => s.Trim().Trim('{', '}').Split(',', StringSplitOptions.RemoveEmptyEntries).Select(F).ToArray();
    static string N(float f) => Math.Round(f, 4).ToString("0.####", CultureInfo.InvariantCulture);
    static string V(IEnumerable<float> v) => string.Join(" ", v.Select(N));

    // A LoL "Value*" (ValueFloat, ValueVector3, ValueColor, Integrated...): constant + optional curve + random tables.
    class LolValue
    {
        public float[] Constant;              // null if absent
        public List<(float t, float[] v)> Curve = new();
        public List<(float min, float max)?> Random = new(); // per component, multiplier range
        public bool HasCurve => Curve.Count > 1;
        public float[] Start => Curve.Count > 0 ? Curve[0].v : Constant;
    }

    static LolValue Val(Node emitter, string name)
    {
        Node n = emitter.Child(name);
        if (n == null) return null;
        var lv = new LolValue();
        Node c = n.Child("constantValue");
        if (c != null) lv.Constant = c.Value.Contains('{') ? Vec(c.Value) : new[] { F(c.Value) };
        Node d = n.Child("dynamics");
        if (d != null)
        {
            var times = d.Child("times")?.Children.Select(x => F(x.Value)).ToList() ?? new();
            var values = d.Child("values")?.Children.Select(x => x.Value.Contains('{') ? Vec(x.Value) : new[] { F(x.Value) }).ToList() ?? new();
            for (int i = 0; i < Math.Min(times.Count, values.Count); i++) lv.Curve.Add((times[i], values[i]));
            Node pt = d.Child("probabilityTables");
            if (pt != null)
                foreach (Node t in pt.Children)
                {
                    var kv = t.Child("keyValues")?.Children.Select(x => F(x.Value)).ToList();
                    lv.Random.Add(kv == null || kv.Count == 0 ? null : (kv.Min(), kv.Max()));
                }
        }
        if (lv.Constant == null && lv.Curve.Count == 0) return null;
        return lv;
    }

    static string Str(Node n, string name) => n.Child(name)?.Value?.Trim('"');
    static bool Flag(Node n, string name) => n.Child(name)?.Value is "true";
    static float? Opt(Node n, string name)
    {
        Node o = n.Child(name);
        if (o == null || o.Children.Count == 0) return null;
        return F(o.Children[0].Value);
    }
    static string Tex(string lolPath) => lolPath == null ? null : Path.GetFileNameWithoutExtension(lolPath).ToLowerInvariant();

    static string RandomText(LolValue v, string[] axes)
    {
        if (v == null || v.Random.Count == 0 || v.Random.All(r => r == null)) return null;
        var parts = new List<string>();
        for (int i = 0; i < v.Random.Count; i++)
            if (v.Random[i] is { } r && !(r.min == 1 && r.max == 1))
                parts.Add((axes.Length > 1 ? axes[Math.Min(i, axes.Length - 1)] + "=" : "") + N(r.min) + ".." + N(r.max));
        return parts.Count == 0 ? null : string.Join(" ", parts);
    }

    static string CurveText(LolValue v, Func<float[], float[]> map) =>
        string.Join(" | ", v.Curve.Select(k => N(k.t) + "=" + V(map(k.v))));

    // ---------------------------------------------------------------- sheet writer
    static class Sheet
    {
        public static string Write(string name, Node sys)
        {
            var emitters = sys.Child("complexEmitterDefinitionData")?.Children ?? new List<Node>();
            var sb = new StringBuilder();
            var data = new StringBuilder();
            float prefabDuration = 0;

            sb.AppendLine($"# {name}");
            sb.AppendLine();
            sb.AppendLine("> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :");
            sb.AppendLine("> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.");
            sb.AppendLine();
            sb.AppendLine("## Résumé");
            sb.AppendLine();
            sb.AppendLine("<!-- DESCRIPTION -->");
            sb.AppendLine();
            sb.AppendLine("## Émetteurs");
            sb.AppendLine();
            sb.AppendLine("| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|");

            data.AppendLine("```vfx");
            data.AppendLine($"effect: {name}");
            data.AppendLine("attach: TODO");
            data.AppendLine("anims:");
            data.AppendLine("scale: 1");

            int idx = 0;
            foreach (Node e in emitters)
            {
                idx++;
                string en = Str(e, "emitterName") ?? ("E" + idx);
                Node prim = e.Child("primitive");
                string mesh = Tex(prim?.Child("mMesh")?.Child("mSimpleMeshName")?.Value?.Trim('"'));
                bool dir = Flag(e, "isDirectionOriented");
                string shape = mesh != null ? "mesh " + mesh : dir ? "stretched" : "quad";
                string tex = Tex(Str(e, "texture"));
                int blendId = int.Parse(e.Child("blendMode")?.Value ?? "0");
                string blend = blendId switch { 1 => "alpha", 4 => "additive", 0 => "alpha", 2 => "premultiplied", 3 => "screen", 5 => "subtract", _ => "alpha" };

                LolValue rate = Val(e, "rate");
                bool single = Flag(e, "isSingleParticle");
                float rateV = rate?.Start?[0] ?? 1;
                float? emitterLife = Opt(e, "lifetime");
                float? linger = Opt(e, "particleLinger");
                LolValue life = Val(e, "particleLifetime");
                float lifeV = life?.Start?[0] ?? 1;

                // size: quads use LoL scale * 0.01 * 2 (LoL scale = half size, to confirm); meshes use the scale as a multiplier.
                LolValue bs = Val(e, "birthScale0");
                bool uniform = Flag(e, "isUniformScale");
                float[] size = bs?.Start ?? new float[] { mesh != null ? 1 : 100, mesh != null ? 1 : 100, 1 };
                if (uniform) size = new[] { size[0], size[0], size[0] };
                float[] sizeU = mesh != null ? size : size.Select(s => s * LolToUnity * 2).ToArray();

                LolValue bc = Val(e, "birthColor");
                float[] col = bc?.Start ?? new float[] { 1, 1, 1, 1 };

                sb.AppendLine($"| {idx} | `{en}` | {(mesh != null ? "maillage `" + mesh + "`" : dir ? "quad étiré (vitesse)" : "quad")} | `{tex}` | {blend} | " +
                              $"{(single ? N(rateV) + " d'un coup" : N(rateV) + "/s")} | {N(lifeV)} | {(mesh != null ? "×" + V(sizeU) : V(sizeU.Take(2)))} | {V(col)} |");

                data.AppendLine();
                data.AppendLine($"emitter: {en}");
                data.AppendLine($"  shape: {shape}");
                data.AppendLine($"  texture: {tex}");
                data.AppendLine($"  blend: {blend}");
                data.AppendLine($"  order: {e.Child("pass")?.Value ?? "0"}");
                // LoL primitives the Unity generator does not reproduce yet: flagged for a human decision.
                string primType = prim?.Type ?? "";
                if (primType is "VfxPrimitiveArbitraryTrail")
                    data.AppendLine("  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)");
                else if (primType is "VfxPrimitiveCameraTrail" or "VfxPrimitiveRay" or "VfxPrimitiveAttachedMesh" or "VfxPrimitivePlanarProjection")
                    data.AppendLine($"  # TODO primitive {primType}: not handled by the generator (drawn as {shape}); see docs/VFX_GUIDE.md §4 and §6.4");
                if (Flag(e, "isGroundLayer")) data.AppendLine("  # TODO isGroundLayer: LoL draws it flat on the ground (decal); orient it with facing: local + rotation");
                if (emitterLife != null) data.AppendLine($"  emitterDuration: {N(emitterLife.Value)}");
                string delay = e.Child("timeBeforeFirstEmission")?.Value;
                if (delay != null && F(delay) > 0) data.AppendLine($"  delay: {N(F(delay))}");
                if (single) data.AppendLine($"  burst: {N(rateV)}");
                else data.AppendLine($"  rate: {N(rateV)}");
                string rr = RandomText(rate, new[] { "" });
                if (rr != null) data.AppendLine($"  countRandom: {rr}");
                data.AppendLine($"  lifetime: {N(lifeV)}");
                string lr = RandomText(life, new[] { "" });
                if (lr != null) data.AppendLine($"  lifetimeRandom: {lr}");
                if (linger != null) data.AppendLine($"  linger: {N(linger.Value)}");

                data.AppendLine($"  size: {V(sizeU)}");
                string sr = RandomText(bs, new[] { "x", "y", "z" });
                if (sr != null) data.AppendLine($"  sizeRandom: {sr}");
                LolValue sc = Val(e, "scale0");
                if (sc != null && sc.HasCurve) data.AppendLine($"  sizeCurve: {CurveText(sc, v => uniform ? new[] { v[0], v[0], v[0] } : v)}");
                else if (sc?.Start != null) data.AppendLine($"  sizeCurve: 0={V(sc.Start)} | 1={V(sc.Start)}");

                data.AppendLine($"  color: {V(col)}");
                string cr = RandomText(bc, new[] { "r", "g", "b", "a" });
                if (cr != null) data.AppendLine($"  colorRandom: {cr}");
                LolValue cc = Val(e, "Color");
                if (cc != null && cc.Curve.Count > 0) data.AppendLine($"  colorCurve: {CurveText(cc, v => v)}");

                // orientation
                string facing = mesh != null || Flag(e, "particleIsLocalOrientation") ? "local" : dir ? "velocity" : "camera";
                if (e.Child("isLocalOrientation")?.Value == "false" && mesh == null && !dir) facing = "camera";
                data.AppendLine($"  facing: {facing}");
                LolValue br = Val(e, "birthRotation0");
                if (br?.Start != null) data.AppendLine($"  rotation: {V(br.Start)}");
                string brr = RandomText(br, new[] { "x", "y", "z" });
                if (brr != null) data.AppendLine($"  rotationRandom: {brr}");
                LolValue spin = Val(e, "birthRotationalVelocity0");
                if (spin?.Start != null) data.AppendLine($"  spin: {V(spin.Start)}");

                // motion
                LolValue vel = Val(e, "birthVelocity");
                if (vel?.Start != null) data.AppendLine($"  velocity: {V(vel.Start.Select(x => x * LolToUnity))}");
                string vr = RandomText(vel, new[] { "x", "y", "z" });
                if (vr != null) data.AppendLine($"  velocityRandom: {vr}");
                LolValue drag = Val(e, "birthDrag");
                if (drag?.Start != null) data.AppendLine($"  drag: {V(drag.Start)}");
                LolValue acc = Val(e, "worldAcceleration");
                if (acc?.Start != null && acc.Start.Any(x => x != 0)) data.AppendLine($"  acceleration: {V(acc.Start.Select(x => x * LolToUnity))}");
                LolValue ep = Val(e, "EmitterPosition");
                Node ss = e.Child("SpawnShape");
                // Legacy shape (type VfxShapeLegacy, or unnamed hash 0xee39916f): emitOffset = a fixed offset added to
                // EmitterPosition (plain vec3 or ValueVector3). Box: Size = spawn volume (approximated by a sphere).
                float[] pos = ep?.Start?.ToArray() ?? new float[] { 0, 0, 0 };
                string posNote = "";
                bool legacy = ss != null && (ss.Type == "VfxShapeLegacy" || ss.Type == "0xee39916f");
                if (legacy)
                {
                    Node eo = ss.Child("emitOffset");
                    float[] o = eo == null ? null : eo.Value != null && eo.Value.Contains('{') ? Vec(eo.Value) : Val(ss, "emitOffset")?.Start?.ToArray();
                    if (o != null && o.Length >= 3 && o.Any(x => x != 0))
                    {
                        for (int i = 0; i < 3; i++) pos[i] += o[i];
                        posNote = $"  # Legacy emitOffset {V(o)}";
                    }
                }
                if (pos.Any(x => x != 0)) data.AppendLine($"  offset: {V(pos.Select(x => x * LolToUnity))}{posNote}");
                if (ss != null && !legacy)
                {
                    if (ss.Type == "VfxShapeBox")
                    {
                        float[] boxSize = ss.Child("Size") != null ? Vec(ss.Child("Size").Value) : null;
                        if (boxSize != null && boxSize.Any(x => x != 0)) data.AppendLine($"  spawn: sphere {N(boxSize.Max() * 0.5f * LolToUnity)}  # Box {V(boxSize)}");
                    }
                    else
                    {
                        string r = ss.Child("radius")?.Value;
                        string radial = ss.Child("flags")?.Value == "1" ? " radial" : "";
                        data.AppendLine(ss.Type switch
                        {
                            "VfxShapeSphere" => $"  spawn: sphere {N(F(r ?? "0") * LolToUnity)}{radial}",
                            "VfxShapeCylinder" => $"  spawn: cylinder {N(F(r ?? "0") * LolToUnity)}{radial}",
                            _ => $"  # TODO spawn {ss.Type}: shape not converted",
                        });
                    }
                }

                // texture handling
                Node td = e.Child("texDiv");
                if (td != null)
                {
                    float[] div = Vec(td.Value);
                    if (div[0] < 1 || div[1] < 1)
                        // e.g. { 0.5, 1 } on scrolling textures: not a sprite sheet. Meaning not confirmed yet.
                        data.AppendLine($"  # TODO texDiv {V(div)} (< 1): not a flipbook, probably UV tiling; check visually (uvScale)");
                    else
                    {
                        string frames = e.Child("numFrames")?.Value ?? N(div[0] * div[1]);
                        data.AppendLine($"  flipbook: {N(div[0])} {N(div[1])} frames={frames}{(Flag(e, "isRandomStartFrame") ? " random" : "")}");
                    }
                }
                LolValue uvo = Val(e, "birthUVOffset");
                if (uvo?.Start != null) data.AppendLine($"  uvOffset: {V(uvo.Start)}");
                // scroll rate = particleUVScrollRate (over life) + birthUvScrollRate (constant per particle). The Briar
                // frenzy trails scroll with the birth rate only (particle rate = 0): reading just the first left them frozen.
                LolValue uvs = Val(e, "particleUVScrollRate");
                LolValue uvb = Val(e, "birthUvScrollRate");
                if (uvb?.Start != null && uvb.Start.Any(x => x != 0))
                {
                    if (uvs == null) uvs = uvb;
                    else
                    {
                        float[] Add(float[] v) => v.Select((x, i) => x + (i < uvb.Start.Length ? uvb.Start[i] : 0)).ToArray();
                        if (uvs.Constant != null) uvs.Constant = Add(uvs.Constant);
                        for (int i = 0; i < uvs.Curve.Count; i++) uvs.Curve[i] = (uvs.Curve[i].t, Add(uvs.Curve[i].v));
                    }
                }
                if (uvs != null)
                {
                    if (uvs.HasCurve) data.AppendLine($"  uvScroll: {CurveText(uvs, v => v)}");
                    else if (uvs.Start != null) data.AppendLine($"  uvScroll: 0={V(uvs.Start)}");
                }
                LolValue uvsc = Val(e, "uvScale");
                if (uvsc?.Start != null) data.AppendLine($"  uvScale: {V(uvsc.Start)}");
                if (Flag(e, "TextureFlipV")) data.AppendLine("  flipV: true");
                if (e.Child("texAddressModeBase")?.Value == "3") data.AppendLine("  wrap: clamp");
                if (e.Child("disableBackfaceCull")?.Value == "true") data.AppendLine("  doubleSided: true");

                // not supported by URP Particles/Unlit: kept for the record and approximated by the generator
                Node er = e.Child("alphaErosionDefinition");
                if (er != null)
                {
                    LolValue drive = Val(er, "erosionDriveCurve");
                    data.AppendLine($"  erosion: {Tex(Str(er, "erosionMapName"))} curve {(drive != null ? CurveText(drive, v => v) : "-")}");
                }
                string mult = Tex(e.Child("textureMult")?.Child("textureMult")?.Value?.Trim('"'));
                if (mult != null) data.AppendLine($"  textureMult: {mult}");

                float end = (single ? 0 : emitterLife ?? 0) + lifeV * (life?.Random.FirstOrDefault()?.max ?? 1);
                prefabDuration = Math.Max(prefabDuration, Math.Max(end, lifeV));
            }

            data.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine($"Durée totale estimée : **{N(prefabDuration)} s**.");
            sb.AppendLine();
            sb.AppendLine("## Conversion et approximations");
            sb.AppendLine();
            sb.AppendLine("<!-- NOTES -->");
            sb.AppendLine();
            sb.AppendLine("## Historique des ajustements");
            sb.AppendLine();
            sb.AppendLine("| Date | Demande | Changement |");
            sb.AppendLine("|---|---|---|");
            sb.AppendLine("| | Version initiale (valeurs LoL converties) | |");
            sb.AppendLine();
            sb.AppendLine("## Données (lues par le générateur Unity)");
            sb.AppendLine();
            sb.Append(data);
            return sb.ToString();
        }
    }
}
