using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DewInternal;
using Newtonsoft.Json;
using UnityEngine;

// Shared code for LoL champion mods. Registration helpers for constellation stars:
// prefab settings, Dew._allStarTypes, texts (DewLocalization.data.stars), PNG icons, and a backup of the
// bought star levels (the game drops stars it does not know when it loads the profile, before mods load).
namespace SodLol
{
    public static class LolStarSetup
    {
        // Stock star to clone for each tab (same choice as richie's mods): gives valid serialized defaults.
        public static string TemplateFor(StarType t) =>
            t == StarType.Flexible ? "Se_Star_Aurena_F_CR_EarnGold" :
            t == StarType.Imagination ? "Se_Star_I_AdditionalChaosChance" :
            t == StarType.Life ? "Se_Star_L_Armor" : "Se_Star_D_CritChance";

        public static void Configure(StarEffect star, StarType type, int maxLevel, int requiredLevel, int[] price, Sprite icon)
        {
            star.type = type;
            star.maxStarLevel = maxLevel;
            star.requiredLevel = requiredLevel;
            star.price = price != null && price.Length == maxLevel ? (int[])price.Clone() : Enumerable.Repeat(30, maxLevel).ToArray();
            if (icon != null) star.starIcon = icon;
            star.hideOnWorldHealthBar = true;
        }

        // Dew.allStarTypes is built before mods load: the lobby lists stars from it.
        public static void AddStarTypes(IEnumerable<Type> types)
        {
            List<Type> list = StarTypeList();
            foreach (Type t in types)
            {
                list.RemoveAll(x => x.Name == t.Name); // stale copy from a previous load of the mod
                list.Add(t);
            }
        }

        public static void RemoveStarTypes(string prefix)
        {
            try { StarTypeList().RemoveAll(t => t.Name.StartsWith(prefix, StringComparison.Ordinal)); } catch { }
        }

        private static List<Type> StarTypeList()
        {
            IReadOnlyList<Type> _ = Dew.allStarTypes; // make sure it is built
            FieldInfo f = typeof(Dew).GetField("_allStarTypes", BindingFlags.Static | BindingFlags.NonPublic);
            return (List<Type>)f?.GetValue(null) ?? throw new InvalidOperationException("Dew._allStarTypes not found");
        }

        public static StarData Text(string name, string desc, string lore) => new StarData
        {
            name = name,
            lore = lore,
            description = new List<LocaleNode> { new LocaleNode { type = LocaleNodeType.Text, textData = desc } }
        };

        // PNG icons, loaded once from a folder of the mod (never versioned: LoL art, local use only).
        private static readonly Dictionary<string, Sprite> Icons = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        public static Sprite LoadIcon(string folder, string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            string path = Path.Combine(folder, file);
            if (Icons.TryGetValue(path, out Sprite s) && s != null) return s;
            if (!File.Exists(path)) return null;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = Path.GetFileNameWithoutExtension(file) };
            if (!ImageConversion.LoadImage(tex, File.ReadAllBytes(path))) return null;
            tex.hideFlags = HideFlags.HideAndDontSave;
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            s.name = tex.name;
            s.hideFlags = HideFlags.HideAndDontSave;
            Icons[path] = s;
            return s;
        }

        // The game tints star icons with the tab colour (made for its white glyphs): our full-colour LoL icons
        // turn reddish. Call after UI_StarIcon.Setup: full colour (white tint) on the bright parts, the dark
        // background of a locked star is kept. Same idea as richie's mods.
        // The level fill (iconFill and anything under iconFillMask: the game's glow, made for white glyphs) covered
        // the whole icon once the star was at max level: it is now a light translucent veil (FillAlpha) over the
        // icon, which is drawn in full colour underneath (iconBg), dimmed while the star has no level.
        public const float FillAlpha = 0.28f;
        public const float UnboughtBrightness = 0.5f;

        public static void ShowFullColour(UI_StarIcon ui, StarEffect s, float fill = -1f, bool locked = false,
            bool incompatible = false, bool equipped = false)
        {
            if (ui == null || s == null || s.starIcon == null) return;
            if (fill < 0f && ui.iconFillMask != null) fill = ui.iconFillMask.fillAmount;

            // Fill layers: same sprite, translucent white veil (the mask itself only shapes them if it is a Mask).
            var mask = ui.iconFillMask != null ? ui.iconFillMask.GetComponent<UnityEngine.UI.Mask>() : null;
            if (ui.iconFillMask != null)
            {
                ui.iconFillMask.sprite = s.starIcon;
                if (mask == null || mask.showMaskGraphic) SetVeil(ui.iconFillMask);
                foreach (UnityEngine.UI.Image img in ui.iconFillMask.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                {
                    if (img == ui.iconFillMask || IsStatusOverlay(ui, img)) continue;
                    if (img.sprite == null || img == ui.iconFill) img.sprite = s.starIcon;
                    SetVeil(img);
                }
            }
            if (ui.iconFill != null) { ui.iconFill.sprite = s.starIcon; SetVeil(ui.iconFill); }

            // The icon itself, full colour.
            if (ui.iconBg != null)
            {
                ui.iconBg.sprite = s.starIcon;
                float v = locked ? 0.25f : fill > 1e-5f ? 1f : UnboughtBrightness;
                if (incompatible && !equipped) v *= 0.35f;
                ui.iconBg.color = new Color(v, v, v, 1f);
            }
        }

        private static void SetVeil(UnityEngine.UI.Image img)
        {
            img.color = new Color(1f, 1f, 1f, FillAlpha);
        }

        private static bool IsStatusOverlay(UI_StarIcon ui, UnityEngine.UI.Image img)
        {
            foreach (GameObject go in new[] { ui.lockedObject, ui.skillObject, ui.incompatibleObject, ui.equippedObject, ui.skillLockObject })
                if (go != null && img.transform.IsChildOf(go.transform)) return true;
            return false;
        }

        // Debug: the star icon's hierarchy (images, sprites, colours, materials, masks) in the log.
        public static void DumpStarIcon(UI_StarIcon ui, Action<string> log)
        {
            if (ui == null) return;
            Transform root = ui.transform.parent != null ? ui.transform.parent : ui.transform;
            void Walk(Transform t, string indent)
            {
                var sb = new System.Text.StringBuilder(indent + t.name + (t.gameObject.activeSelf ? "" : " (inactive)"));
                foreach (Component c in t.GetComponents<Component>())
                {
                    if (c == null || c is Transform) continue;
                    sb.Append(" [" + c.GetType().Name);
                    if (c is UnityEngine.UI.Image im)
                        sb.Append(" sprite=" + (im.sprite != null ? im.sprite.name : "-") + " col=" + im.color + " type=" + im.type
                            + " fill=" + im.fillAmount.ToString("0.00") + " mat=" + (im.material != null ? im.material.name + "/" + im.material.shader.name : "-")
                            + " en=" + im.enabled + (im == ui.iconFill ? " =iconFill" : im == ui.iconFillMask ? " =iconFillMask" : im == ui.iconBg ? " =iconBg" : ""));
                    if (c is UnityEngine.UI.Mask m) sb.Append(" showGraphic=" + m.showMaskGraphic);
                    sb.Append("]");
                }
                log(sb.ToString());
                foreach (Transform ch in t) Walk(ch, indent + "  ");
            }
            Walk(root, "");
        }

        public static void UnloadIcons()
        {
            foreach (Sprite s in Icons.Values)
            {
                if (s == null) continue;
                UnityEngine.Object.Destroy(s.texture);
                UnityEngine.Object.Destroy(s);
            }
            Icons.Clear();
        }
    }

    // Backup of our star levels and their stardust purchases, in the mod's config folder.
    // At game start DewProfile.Validate removes stars it does not know yet (ours) and refunds their purchases.
    // Restore() puts the levels back and takes back the refunded stardust (purchase records re-added).
    public static class LolStarSave
    {
        private class Purchase { public string item; public int stardust; public long timestamp; }
        private class Data { public Dictionary<string, int> levels = new Dictionary<string, int>(); public List<Purchase> purchases = new List<Purchase>(); }

        private static string _last;

        public static void Restore(string path, string prefix, Action<string> log)
        {
            DewProfile p = DewSave.profileMain;
            if (p == null || !File.Exists(path)) return;
            Data d;
            try { d = JsonConvert.DeserializeObject<Data>(File.ReadAllText(path)) ?? new Data(); }
            catch (Exception e) { log("star save unreadable: " + e.Message); return; }

            int restored = 0, taken = 0;
            foreach (KeyValuePair<string, int> kv in d.levels)
            {
                if (kv.Value <= 0 || !kv.Key.StartsWith(prefix, StringComparison.Ordinal)) continue;
                StarEffect se = DewResources.GetByShortTypeName<StarEffect>(kv.Key);
                if (se == null) continue;
                if (p.newStars.TryGetValue(kv.Key, out DewProfile.StarData cur) && cur.level >= kv.Value) continue;

                // Purchases the game refunded at startup: re-add them and take the stardust back.
                List<Purchase> missing = d.purchases.Where(x => x.item.StartsWith(kv.Key + "|", StringComparison.Ordinal)
                    && !p.stardustPurchases.Any(y => y.item == x.item && y.timestamp == x.timestamp)).ToList();
                int cost = missing.Sum(x => x.stardust);
                if (cost > p.stardust)
                {
                    log($"star {kv.Key}: not restored, {cost} stardust needed, {p.stardust} available");
                    continue;
                }
                foreach (Purchase x in missing)
                {
                    p.stardustPurchases.Add(new DewProfile.PurchaseData(x.item, x.stardust) { timestamp = x.timestamp });
                }
                p.stardust -= cost;
                p.spentStardust += cost;
                taken += cost;
                p.newStars[kv.Key] = new DewProfile.StarData { level = Mathf.Min(kv.Value, se.maxStarLevel) };
                restored++;
            }
            if (restored > 0) log($"stars restored from backup: {restored} (stardust taken back: {taken})");
        }

        // Called regularly: writes the file when our levels or purchases changed.
        public static void SaveIfChanged(string path, string prefix)
        {
            DewProfile p = DewSave.profileMain;
            if (p == null) return;
            var d = new Data();
            foreach (KeyValuePair<string, DewProfile.StarData> kv in p.newStars)
                if (kv.Key.StartsWith(prefix, StringComparison.Ordinal) && kv.Value != null && kv.Value.level > 0) d.levels[kv.Key] = kv.Value.level;
            foreach (DewProfile.PurchaseData x in p.stardustPurchases)
                if (x?.item != null && x.item.StartsWith(prefix, StringComparison.Ordinal)) d.purchases.Add(new Purchase { item = x.item, stardust = x.stardust, timestamp = x.timestamp });
            string json = JsonConvert.SerializeObject(d, Formatting.Indented);
            if (json == _last) return;
            if (_last == null && File.Exists(path) && d.levels.Count == 0) { _last = json; return; } // never overwrite a backup before Restore ran
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, json);
            _last = json;
        }

        public static void Reset() => _last = null;
    }
}
