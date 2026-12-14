using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BriarMod;
using DewInternal;
using Mirror;
using SodLol;
using UnityEngine;

// Briar's loadout (2026-12-13): Movement = Flash or Ghost (lobby loadout picker), and her constellation stars.
// Generic code lives in mods/Shared (namespace SodLol); here: the type names (unique to this mod), the
// registration, the Flexible star "start with Blood Frenzy" and the test commands.

public sealed class St_Briar_Flash : LolFlashTrigger
{
    public override void OnFlashed(Hero hero, Vector3 from, Vector3 to) => BriarLoadout.PlayFlashFx(this, hero, from, to);
}
public sealed class St_Briar_Ghost : LolGhostTrigger { }

// Every Briar star: only offered to Hero_Briar (the game hides stars whose heroType is another hero).
public abstract class BriarStarEffect : LolStarEffect
{
    public override Type heroType => typeof(Hero_Briar);
}

public sealed class Se_Star_Briar_D_LethalTempo : BriarStarEffect { public override string StarKey => "LethalTempo"; }
public sealed class Se_Star_Briar_D_Conqueror : BriarStarEffect { public override string StarKey => "Conqueror"; }
public sealed class Se_Star_Briar_D_InfinityEdge : BriarStarEffect { public override string StarKey => "InfinityEdge"; }
public sealed class Se_Star_Briar_D_RuinedKing : BriarStarEffect { public override string StarKey => "RuinedKing"; }
public sealed class Se_Star_Briar_D_Statikk : BriarStarEffect { public override string StarKey => "Statikk"; }
public sealed class Se_Star_Briar_D_SeryldasGrudge : BriarStarEffect { public override string StarKey => "SeryldasGrudge"; }
public sealed class Se_Star_Briar_D_TrinityForce : BriarStarEffect { public override string StarKey => "TrinityForce"; }
public sealed class Se_Star_Briar_L_Bloodthirster : BriarStarEffect { public override string StarKey => "Bloodthirster"; }
public sealed class Se_Star_Briar_L_SteraksGage : BriarStarEffect { public override string StarKey => "SteraksGage"; }
public sealed class Se_Star_Briar_L_DeathsDance : BriarStarEffect { public override string StarKey => "DeathsDance"; }
public sealed class Se_Star_Briar_L_ForceOfNature : BriarStarEffect { public override string StarKey => "ForceOfNature"; }
public sealed class Se_Star_Briar_I_EssenceReaver : BriarStarEffect { public override string StarKey => "EssenceReaver"; }
public sealed class Se_Star_Briar_I_PhaseRush : BriarStarEffect { public override string StarKey => "PhaseRush"; }
public sealed class Se_Star_Briar_I_GatheringStorm : BriarStarEffect { public override string StarKey => "GatheringStorm"; }
public sealed class Se_Star_Briar_I_Collector : BriarStarEffect { public override string StarKey => "Collector"; }

// Flexible: start the run with the Blood Frenzy memory (level = star level).
public sealed class Se_Star_Briar_F_BloodFrenzy : BriarStarEffect
{
    public override string StarKey => "BloodFrenzyStart";
    protected override LolStarLogic CreateLogic() => new BriarFrenzyStartLogic();
}

// Flexible: start the run with the Chilling Scream memory (level = star level), like Blood Frenzy above (2026-12-14).
public sealed class Se_Star_Briar_F_ChillingScream : BriarStarEffect
{
    public override string StarKey => "ChillingScreamStart";
    protected override LolStarLogic CreateLogic() => new BriarScreamStartLogic();
}

namespace BriarMod
{
    internal sealed class BriarFrenzyStartLogic : LolStarLogic
    {
        private static readonly HashSet<Hero> Given = new HashSet<Hero>();

        public override void OnAttach()
        {
            Given.RemoveWhere(h => h == null);
            if (!Given.Contains(hero)) runtime.StartCoroutine(Give());
        }

        private IEnumerator Give()
        {
            yield return new WaitForSeconds(1f); // the hero's skills are set up after the stars
            if (hero == null || !NetworkServer.active || BriarRegistry.WPrefab == null || !Given.Add(hero)) yield break;
            if (hero.Skill.W is St_Briar_W || hero.Skill.E is St_Briar_W) { BriarLog.Info("Blood Frenzy star: already has the memory"); yield break; }
            DewPlayer owner = hero.owner;
            St_Briar_W w = Dew.CreateSkillTrigger(BriarRegistry.WPrefab, hero.position, Mathf.Max(1, level), owner);
            if (hero.Skill.W == null) hero.Skill.EquipSkill(HeroSkillLocation.W, w, ignoreCanReplace: true);
            else if (hero.Skill.E == null) hero.Skill.EquipSkill(HeroSkillLocation.E, w, ignoreCanReplace: true);
            // else: stays on the ground next to Briar, to pick up
            BriarLog.Info($"Blood Frenzy star: memory level {w.level} given ({(hero.Skill.W == w ? "W" : hero.Skill.E == w ? "E" : "dropped")})");
        }

        public override string Describe() => Given.Contains(hero) ? "memory given" : "pending";
    }

    internal sealed class BriarScreamStartLogic : LolStarLogic
    {
        private static readonly HashSet<Hero> Given = new HashSet<Hero>();

        public override void OnAttach()
        {
            Given.RemoveWhere(h => h == null);
            if (!Given.Contains(hero)) runtime.StartCoroutine(Give());
        }

        private IEnumerator Give()
        {
            yield return new WaitForSeconds(1f); // the hero's skills are set up after the stars
            if (hero == null || !NetworkServer.active || BriarRegistry.EPrefab == null || !Given.Add(hero)) yield break;
            if (hero.Skill.W is St_Briar_E || hero.Skill.E is St_Briar_E) { BriarLog.Info("Chilling Scream star: already has the memory"); yield break; }
            St_Briar_E e = Dew.CreateSkillTrigger(BriarRegistry.EPrefab, hero.position, Mathf.Max(1, level), hero.owner);
            if (hero.Skill.E == null) hero.Skill.EquipSkill(HeroSkillLocation.E, e, ignoreCanReplace: true);
            else if (hero.Skill.W == null) hero.Skill.EquipSkill(HeroSkillLocation.W, e, ignoreCanReplace: true);
            // else: stays on the ground next to Briar, to pick up
            BriarLog.Info($"Chilling Scream star: memory level {e.level} given ({(hero.Skill.E == e ? "E" : hero.Skill.W == e ? "W" : "dropped")})");
        }

        public override string Describe() => Given.Contains(hero) ? "memory given" : "pending";
    }

    internal static class BriarLoadout
    {
        public const string FlashName = "St_Briar_Flash";
        public const string GhostName = "St_Briar_Ghost";
        public const string StarPrefix = "Se_Star_Briar_";
        public const uint FlashAssetId = 0x42524909;
        public const uint GhostAssetId = 0x4252490A;
        public const uint FirstStarAssetId = 0x42524910; // + index in Stars (17 ids)

        // Star type -> catalogue key (null = Briar-specific star, its text is below).
        public static readonly (Type type, string key)[] Stars =
        {
            (typeof(Se_Star_Briar_D_LethalTempo), "LethalTempo"), (typeof(Se_Star_Briar_D_Conqueror), "Conqueror"),
            (typeof(Se_Star_Briar_D_InfinityEdge), "InfinityEdge"), (typeof(Se_Star_Briar_D_RuinedKing), "RuinedKing"),
            (typeof(Se_Star_Briar_D_Statikk), "Statikk"), (typeof(Se_Star_Briar_D_SeryldasGrudge), "SeryldasGrudge"),
            (typeof(Se_Star_Briar_D_TrinityForce), "TrinityForce"),
            (typeof(Se_Star_Briar_L_Bloodthirster), "Bloodthirster"), (typeof(Se_Star_Briar_L_SteraksGage), "SteraksGage"),
            (typeof(Se_Star_Briar_L_DeathsDance), "DeathsDance"), (typeof(Se_Star_Briar_L_ForceOfNature), "ForceOfNature"),
            (typeof(Se_Star_Briar_I_EssenceReaver), "EssenceReaver"), (typeof(Se_Star_Briar_I_PhaseRush), "PhaseRush"),
            (typeof(Se_Star_Briar_I_GatheringStorm), "GatheringStorm"), (typeof(Se_Star_Briar_I_Collector), "Collector"),
            (typeof(Se_Star_Briar_F_BloodFrenzy), null),
            // Added at the END (assetId = FirstStarAssetId + index): never insert above, never renumber.
            (typeof(Se_Star_Briar_F_ChillingScream), null),
        };

        private static readonly LolStarDef FrenzyStar = new LolStarDef
        {
            key = "BloodFrenzyStart", type = StarType.Flexible, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 40, 40 },
            name = "Blood Frenzy Starter",
            desc = "Start the run with the <color=#e38b7b>Blood Frenzy</color> memory in your W slot (E if W is taken), at this star's level.",
            lore = "The hunger does not wait for the hunt to begin."
        };

        private static readonly LolStarDef ScreamStar = new LolStarDef
        {
            key = "ChillingScreamStart", type = StarType.Flexible, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 40, 40 },
            name = "Chilling Scream Starter",
            desc = "Start the run with the <color=#e38b7b>Chilling Scream</color> memory in your E slot (W if E is taken), at this star's level.",
            lore = "The scream comes before the hunger."
        };

        public static LolStarDef DefOf((Type type, string key) s) => s.key != null ? LolStarCatalog.Get(s.key) : s.type == typeof(Se_Star_Briar_F_ChillingScream) ? ScreamStar : FrenzyStar;

        public static St_Briar_Flash FlashPrefab { get; private set; }
        public static St_Briar_Ghost GhostPrefab { get; private set; }
        public static IEnumerable<uint> AssetIds => new[] { FlashAssetId, GhostAssetId }.Concat(Enumerable.Range(0, Stars.Length).Select(i => FirstStarAssetId + (uint)i));

        public static string ModPath, SavePath;
        private static string IconDir => Path.Combine(ModPath ?? "", "assets", "lol_icons");

        // ------------------------------------------------------------ registration (called by BriarRegistry.Register)

        // Flash and Ghost are clones of Vesper's dodge (keeps its cooldown, charges and cast animation-free settings).
        public static void CreateSummoners(Func<Component, Type, Type, uint, Component> cloneAs, Action<string, string, Type, UnityEngine.Object, uint> register)
        {
            LolSummoners.Log = BriarLog.Info;
            Hero vesper = DewResources.GetByShortTypeName<Hero>(BriarRegistry.SourceHeroName);
            SkillTrigger dodge = vesper.GetComponent<HeroSkill>().loadoutMovement[0];
            if (dodge == null) throw new InvalidOperationException("Vesper's Movement skill not found");
            BriarLog.Info($"Flash/Ghost cloned from {dodge.GetType().Name}: {dodge.configs.Length} config(s), cooldown {dodge.configs[0].cooldownTime}s, charges {dodge.configs[0].maxCharges}");

            FlashPrefab = (St_Briar_Flash)cloneAs(dodge, typeof(SkillTrigger), typeof(St_Briar_Flash), FlashAssetId);
            Prepare(FlashPrefab, LolStarSetup.LoadIcon(IconDir, "Flash.png"), flash: true);
            // LoL Flash FX (docs/vfx/Global_SS_Flash*.md): effect slots inside the trigger prefab, played by the
            // server with DewEffect.PlayNewNetworked (resolved by path on every client, like the attack impacts).
            foreach ((string slot, string fx) in new[] { (FlashFromSlot, "Global_SS_Flash"), (FlashToSlot, "Global_SS_Flash_02") })
            {
                var go = new GameObject(slot);
                go.transform.SetParent(FlashPrefab.transform, false);
                if (BriarVfx.AddNetworkedEffect(go, fx, attachToEntity: false) == null) BriarLog.Warn($"Flash FX {fx} missing (briar_vfx.bundle)");
            }
            register("local.sodmodding.briar.flash.trigger.v1", FlashName, typeof(St_Briar_Flash), FlashPrefab.gameObject, FlashAssetId);

            GhostPrefab = (St_Briar_Ghost)cloneAs(dodge, typeof(SkillTrigger), typeof(St_Briar_Ghost), GhostAssetId);
            Prepare(GhostPrefab, LolStarSetup.LoadIcon(IconDir, "Ghost.png"), flash: false);
            register("local.sodmodding.briar.ghost.trigger.v1", GhostName, typeof(St_Briar_Ghost), GhostPrefab.gameObject, GhostAssetId);
        }

        private const string FlashFromSlot = "FxFlashFrom", FlashToSlot = "FxFlashTo";

        // Server: departure FX where Briar was (does not follow her), arrival FX where she lands.
        public static void PlayFlashFx(St_Briar_Flash trigger, Hero hero, Vector3 from, Vector3 to)
        {
            Transform fromSlot = trigger.transform.Find(FlashFromSlot), toSlot = trigger.transform.Find(FlashToSlot);
            Quaternion rot = hero.transform.rotation;
            if (fromSlot != null) DewEffect.PlayNewNetworked(trigger.netIdentity, fromSlot.gameObject, from, rot);
            if (toSlot != null) DewEffect.PlayNewNetworked(trigger.netIdentity, toSlot.gameObject, to, rot);
            BriarLog.Info($"FX Flash {(fromSlot != null && toSlot != null ? "played" : "slots missing")} from {from} to {to}");
        }

        private static void Prepare(SkillTrigger st, Sprite icon, bool flash)
        {
            st.rarity = Rarity.Character;
            st.excludeFromPool = true;
            LolSummoners.Configure(st, icon, flash);
        }

        public static void CreateStars(Func<Component, Type, Type, uint, Component> cloneAs, Action<string, string, Type, UnityEngine.Object, uint> register)
        {
            LolStarRuntime.Log = BriarLog.Info;
            for (int i = 0; i < Stars.Length; i++)
            {
                (Type type, string key) s = Stars[i];
                LolStarDef def = DefOf(s);
                uint id = FirstStarAssetId + (uint)i;
                StarEffect template = DewResources.GetByShortTypeName<StarEffect>(LolStarSetup.TemplateFor(def.type))
                                      ?? DewResources.GetByShortTypeName<StarEffect>("Se_Star_D_CritChance");
                var star = (StarEffect)cloneAs(template, typeof(StarEffect), s.type, id);
                Sprite icon = def.icon != null ? LolStarSetup.LoadIcon(IconDir, def.icon)
                    : s.type == typeof(Se_Star_Briar_F_ChillingScream)
                        ? (BriarModel.GetIcon("briare") ?? BriarRegistry.EPrefab?.configs[0].triggerIcon)   // Chilling Scream's icon
                        : (BriarModel.GetIcon("briarw") ?? BriarRegistry.WPrefab?.configs[0].triggerIcon); // Blood Frenzy's icon
                LolStarSetup.Configure(star, def.type, def.maxLevel, def.requiredLevel, def.price, icon);
                register($"local.sodmodding.briar.star.{s.type.Name}.v1", s.type.Name, s.type, star.gameObject, id);
            }
            LolStarSetup.AddStarTypes(Stars.Select(s => s.type));
            BriarLog.Info($"{Stars.Length} Briar stars registered (icons from {IconDir}: {(Directory.Exists(IconDir) ? "found" : "MISSING")})");
            LolStarSave.Reset();
            LolStarSave.Restore(SavePath, StarPrefix, BriarLog.Info);
            EnsureProfile();
        }

        // The lobby reads DewSave.profileMain.newStars[<star>] without checking (KeyNotFoundException = broken
        // star list: wrong tabs, items in the common group). The game drops our entries when it loads the profile.
        public static int EnsureProfile()
        {
            DewProfile p = DewSave.profileMain;
            if (p == null) return 0;
            int added = 0;
            foreach ((Type type, string _) s in Stars)
                if (!p.newStars.ContainsKey(s.type.Name)) { p.newStars[s.type.Name] = new DewProfile.StarData(); added++; }
            return added;
        }

        public static bool StarTypesMissing() => !Dew.allStarTypes.Contains(typeof(Se_Star_Briar_D_Conqueror));
        public static void ReaddStarTypes() => LolStarSetup.AddStarTypes(Stars.Select(s => s.type));

        public static void Unregister()
        {
            LolStarSetup.RemoveStarTypes(StarPrefix);
            LolStarSetup.UnloadIcons();
            FlashPrefab = null;
            GhostPrefab = null;
        }

        private static float _nextSave;
        public static void Tick()
        {
            if (!BriarRegistry.IsRegistered || SavePath == null || Time.unscaledTime < _nextSave) return;
            _nextSave = Time.unscaledTime + 2f;
            LolStarSave.SaveIfChanged(SavePath, StarPrefix);
        }

        // ------------------------------------------------------------ texts

        public static void EnsureTexts(PerLanguageLocalizationData d, List<object> injected)
        {
            if (d == null) return;
            if (d.stars != null && !d.stars.ContainsKey(nameof(Se_Star_Briar_D_Conqueror)))
            {
                foreach ((Type type, string key) s in Stars)
                {
                    LolStarDef def = DefOf(s);
                    d.stars[s.type.Name] = LolStarSetup.Text(def.name, def.desc, def.lore);
                }
                injected.Add(d.stars);
            }
            if (d.skills != null && !d.skills.ContainsKey("Briar_Flash"))
            {
                d.skills["Briar_Flash"] = SkillText(FlashPrefab, "Flash", "Blink a short distance.",
                    $"Blink <color=yellow>{LolSummoners.FlashDistance} m</color> in the chosen direction and become <color=yellow>invulnerable</color> for {LolSummoners.FlashInvulnerable} s.");
                d.skills["Briar_Ghost"] = SkillText(GhostPrefab, "Ghost", "Gain a burst of move speed.",
                    $"Gain <color=yellow>{LolSummoners.GhostSpeedPercent}% move speed</color> for {LolSummoners.GhostDuration} s.");
                injected.Add(d.skills);
            }
        }

        private static SkillData SkillText(SkillTrigger st, string name, string shortDesc, string desc)
        {
            var data = new SkillData { memory = "Summoner spell.", configs = new List<SkillConfigData>() };
            int n = st != null ? Mathf.Max(1, st.configs.Length) : 1;
            for (int i = 0; i < n; i++)
                data.configs.Add(new SkillConfigData { name = name, shortDescription = shortDesc,
                    description = new List<LocaleNode> { new LocaleNode { type = LocaleNodeType.Text, textData = desc } } });
            return data;
        }

        public static void RemoveTexts(IEnumerable<object> injected)
        {
            foreach (object o in injected)
            {
                if (o is Dictionary<string, StarData> stars) foreach ((Type type, string _) s in Stars) stars.Remove(s.type.Name);
                if (o is Dictionary<string, SkillData> skills) { skills.Remove("Briar_Flash"); skills.Remove("Briar_Ghost"); }
            }
        }

        // ------------------------------------------------------------ test commands

        public static string UnlockAll()
        {
            DewProfile p = DewSave.profileMain;
            foreach ((Type type, string _) s in Stars)
            {
                StarEffect se = DewResources.GetByShortTypeName<StarEffect>(s.type.Name);
                if (se == null) continue;
                p.newStars[s.type.Name] = new DewProfile.StarData { level = se.maxStarLevel };
            }
            return $"{Stars.Length} Briar stars at max level (free; reset with briar_stars_reset)";
        }

        // Levels back to 0, stars taken out of Briar's loadouts, stardust spent on them given back.
        public static string ResetAll()
        {
            DewProfile p = DewSave.profileMain;
            int refunded = 0;
            for (int i = p.stardustPurchases.Count - 1; i >= 0; i--)
            {
                DewProfile.PurchaseData x = p.stardustPurchases[i];
                if (x?.item == null || !x.item.StartsWith(StarPrefix, StringComparison.Ordinal)) continue;
                p.stardustPurchases.RemoveAt(i);
                p.stardust += x.stardust;
                p.spentStardust -= x.stardust;
                refunded += x.stardust;
            }
            foreach ((Type type, string _) s in Stars) p.newStars[s.type.Name] = new DewProfile.StarData { level = 0 };
            if (p.heroLoadouts.TryGetValue(BriarRegistry.HeroName, out List<HeroLoadoutData> loadouts))
            {
                foreach (HeroLoadoutData l in loadouts)
                    foreach (StarType t in new[] { StarType.Destruction, StarType.Life, StarType.Imagination, StarType.Flexible })
                    {
                        List<LoadoutStarItem> list = l.GetStarList(t);
                        for (int i = 0; i < list.Count; i++)
                            if (list[i].name != null && list[i].name.StartsWith(StarPrefix, StringComparison.Ordinal)) list[i] = default;
                    }
            }
            return $"Briar stars reset, {refunded} stardust given back";
        }

        public static string Describe()
        {
            var sb = new StringBuilder();
            DewProfile p = DewSave.profileMain;
            sb.Append("owned: ");
            sb.Append(string.Join(", ", Stars.Select(s => $"{s.type.Name.Substring(StarPrefix.Length)}={(p != null && p.newStars.TryGetValue(s.type.Name, out DewProfile.StarData d) ? d.level : 0)}")));
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero != null)
            {
                sb.Append($"\n  loadout movement={hero.Skill?.Movement?.GetType().Name}");
                sb.Append("\n  active: " + (LolStarRuntime.Find(hero)?.Describe() ?? (NetworkServer.active ? "no star logic" : "(host only)")));
            }
            return sb.ToString();
        }
    }
}
