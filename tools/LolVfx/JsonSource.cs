#nullable enable
// Second input format for LolVfx: the "stars-riot-vfx-v1" JSON shipped by richie's Workshop mods
// (Yone/Ezreal/Nasus: assets/star_vfx/stars_lol_vfx.json + textures/<hash>.png). It holds the same LoL
// VfxSystemDefinitionData, already parsed: this adapter rebuilds a ritobin-like Node tree (same field names
// as skin0.py), so Sheet.Write works unchanged. Used for global effects (summoner spells, items, runes).
//
//   dotnet run --project tools/LolVfx -- <stars_lol_vfx.json> Global_SS_Flash --textures assets-source/lol_global/particles
//
// --textures: copies each referenced PNG (named by hash in the mod) to <dir>/<real LoL name>.png, local use only
// (assets-source/ is never versioned).

using System.Globalization;
using System.Text.Json;

static partial class JsonSource
{
    // JSON key -> ritobin field name, for "value" objects ({constant, times, values, probabilityTables}).
    static readonly Dictionary<string, string> Values = new()
    {
        ["rate"] = "rate", ["particleLifetime"] = "particleLifetime",
        ["birthScale"] = "birthScale0", ["scale"] = "scale0",
        ["birthColor"] = "birthColor", ["color"] = "Color",
        ["birthRotation"] = "birthRotation0", ["birthRotationalVelocity"] = "birthRotationalVelocity0",
        ["birthVelocity"] = "birthVelocity", ["birthDrag"] = "birthDrag",
        ["position"] = "EmitterPosition", ["birthAcceleration"] = "worldAcceleration",
        ["birthUVOffset"] = "birthUVOffset", ["particleUvScrollRate"] = "particleUVScrollRate",
        ["birthUvScrollRate"] = "birthUvScrollRate", ["uvScale"] = "uvScale",
    };

    // JSON key -> ritobin field name, for plain values (bool, number).
    static readonly Dictionary<string, string> Plain = new()
    {
        ["single"] = "isSingleParticle", ["blendMode"] = "blendMode", ["pass"] = "pass",
        ["numFrames"] = "numFrames", ["randomStartFrame"] = "isRandomStartFrame",
        ["uniformScale"] = "isUniformScale", ["directionOriented"] = "isDirectionOriented",
        ["localOrientation"] = "isLocalOrientation", ["particleLocalOrientation"] = "particleIsLocalOrientation",
        ["groundLayer"] = "isGroundLayer", ["disableBackfaceCull"] = "disableBackfaceCull",
        ["textureFlipV"] = "TextureFlipV", ["texAddressModeBase"] = "texAddressModeBase",
        ["delay"] = "timeBeforeFirstEmission",
    };

    public static Program.Node Load(string path, string? textureDir, ICollection<string> wanted)
    {
        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = new Program.Node { Name = "<root>" };
        var entries = new Program.Node { Name = "entries" };
        root.Children.Add(entries);
        string jsonDir = Path.GetDirectoryName(Path.GetFullPath(path))!;

        foreach (JsonProperty sys in doc.RootElement.GetProperty("systems").EnumerateObject())
        {
            var sysNode = new Program.Node { Name = "\"DATA/Particles/" + sys.Name + "\"", Type = "VfxSystemDefinitionData" };
            var list = new Program.Node { Name = "complexEmitterDefinitionData" };
            sysNode.Children.Add(list);
            if (sys.Value.TryGetProperty("emitters", out JsonElement emitters))
                foreach (JsonElement e in emitters.EnumerateArray())
                    list.Children.Add(Emitter(e, jsonDir, wanted.Contains(sys.Name) ? textureDir : null));
            entries.Children.Add(sysNode);
        }
        return root;
    }

    static Program.Node Emitter(JsonElement e, string jsonDir, string? textureDir)
    {
        var n = new Program.Node { Type = "VfxEmitterDefinitionData" };
        foreach (JsonProperty p in e.EnumerateObject())
        {
            JsonElement v = p.Value;
            if (v.ValueKind == JsonValueKind.Null) continue;
            if (p.Name == "name") n.Children.Add(Leaf("emitterName", "\"" + v.GetString() + "\""));
            else if (p.Name == "systemLifetime") n.Children.Add(Option("lifetime", v));
            else if (p.Name == "particleLinger") n.Children.Add(Option("particleLinger", v));
            else if (p.Name == "texDiv" && v.ValueKind == JsonValueKind.Array) n.Children.Add(Leaf("texDiv", Vec(v)));
            else if (p.Name == "primitive") n.Children.Add(new Program.Node { Name = "primitive", Type = v.GetString() ?? "" });
            else if (p.Name == "textureSource") n.Children.Add(Leaf("texture", "\"" + v.GetString() + "\""));
            else if (p.Name == "texture" && textureDir != null) CopyTexture(e, jsonDir, textureDir);
            else if (p.Name == "shape") { Program.Node? s = Shape(v); if (s != null) n.Children.Add(s); }
            else if (Values.TryGetValue(p.Name, out string? rv) && v.ValueKind == JsonValueKind.Object) n.Children.Add(Value(rv, v));
            else if (Plain.TryGetValue(p.Name, out string? pv)) n.Children.Add(Leaf(pv, Scalar(v)));
        }
        return n;
    }

    static void CopyTexture(JsonElement e, string jsonDir, string textureDir)
    {
        string? rel = e.GetProperty("texture").GetString();
        string? src = e.TryGetProperty("textureSource", out JsonElement ts) ? ts.GetString() : null;
        if (rel == null || src == null) return;
        string from = Path.Combine(jsonDir, rel);
        string to = Path.Combine(textureDir, Path.GetFileNameWithoutExtension(src).ToLowerInvariant() + ".png");
        if (!File.Exists(from)) { Console.Error.WriteLine("texture missing in the mod: " + from); return; }
        Directory.CreateDirectory(textureDir);
        if (!File.Exists(to)) { File.Copy(from, to); Console.WriteLine("texture: " + to); }
    }

    // VfxShapeSphere / VfxShapeCylinder (radius, flags) as in ritobin; other shapes keep their type (flagged by the sheet).
    static Program.Node? Shape(JsonElement v)
    {
        if (v.ValueKind != JsonValueKind.Object || !v.TryGetProperty("type", out JsonElement t)) return null;
        var s = new Program.Node { Name = "SpawnShape", Type = t.GetString() ?? "" };
        if (v.TryGetProperty("fields", out JsonElement f) && f.ValueKind == JsonValueKind.Object)
            foreach (JsonProperty p in f.EnumerateObject())
                if (p.Value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
                    s.Children.Add(Leaf(p.Name, Scalar(p.Value)));
        return s;
    }

    // {constant, times, values, probabilityTables[{keyTimes, values}]} -> constantValue + dynamics{...}
    static Program.Node Value(string name, JsonElement v)
    {
        var n = new Program.Node { Name = name };
        if (v.TryGetProperty("constant", out JsonElement c) && c.ValueKind == JsonValueKind.Array)
            n.Children.Add(Leaf("constantValue", c.GetArrayLength() == 1 ? Scalar(c[0]) : Vec(c)));
        bool hasTimes = v.TryGetProperty("times", out JsonElement times) && times.ValueKind == JsonValueKind.Array;
        bool hasPt = v.TryGetProperty("probabilityTables", out JsonElement pt) && pt.ValueKind == JsonValueKind.Array;
        if (hasTimes || hasPt)
        {
            var d = new Program.Node { Name = "dynamics" };
            if (hasTimes && v.TryGetProperty("values", out JsonElement values))
            {
                var tn = new Program.Node { Name = "times" };
                foreach (JsonElement x in times.EnumerateArray()) tn.Children.Add(Leaf("", Scalar(x)));
                var vn = new Program.Node { Name = "values" };
                foreach (JsonElement x in values.EnumerateArray())
                    vn.Children.Add(Leaf("", x.ValueKind == JsonValueKind.Array && x.GetArrayLength() == 1 ? Scalar(x[0]) : Vec(x)));
                d.Children.Add(tn);
                d.Children.Add(vn);
            }
            if (hasPt)
            {
                var pn = new Program.Node { Name = "probabilityTables" };
                foreach (JsonElement table in pt.EnumerateArray())
                {
                    var tbl = new Program.Node { Type = "VfxProbabilityTableData" };
                    var kv = new Program.Node { Name = "keyValues" };
                    if (table.TryGetProperty("values", out JsonElement tv))
                        foreach (JsonElement x in tv.EnumerateArray())
                            kv.Children.Add(Leaf("", Scalar(x.ValueKind == JsonValueKind.Array ? x[0] : x)));
                    if (kv.Children.Count > 0) tbl.Children.Add(kv);
                    pn.Children.Add(tbl);
                }
                d.Children.Add(pn);
            }
            n.Children.Add(d);
        }
        return n;
    }

    static Program.Node Option(string name, JsonElement v)
    {
        var n = new Program.Node { Name = name };
        n.Children.Add(Leaf("", Scalar(v)));
        return n;
    }

    static Program.Node Leaf(string name, string value) => new Program.Node { Name = name, Value = value };

    static string Scalar(JsonElement v) => v.ValueKind switch
    {
        JsonValueKind.True => "true",
        JsonValueKind.False => "false",
        JsonValueKind.Number => v.GetDouble().ToString("R", CultureInfo.InvariantCulture),
        _ => v.ToString(),
    };

    static string Vec(JsonElement a) => "{ " + string.Join(", ", a.EnumerateArray().Select(Scalar)) + " }";
}
