using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DewInternal;
using Mirror;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BriarMod
{
    // Creates Briar's game objects at runtime and registers them with the game. See docs/HERO_MOD_GUIDE.md §1-§3.
    //
    // The game has no API to add a hero. It finds heroes by reflection once, before mods load
    // (Dew.InitAllTypeReferences) and loads prefabs from Addressables through DewResources.database.
    // So we:
    //   1. clone stock prefabs (Vesper's hero, skin, basic attack) under an inactive, hidden root;
    //   2. swap the stock component for ours (Hero_Vesper -> Hero_Briar, Ai_Atk_VesperMace -> Ai_Briar_Attack...),
    //      give each networked prefab its own Mirror assetId;
    //   3. write our entries into DewResources.database (BriarPatches serves the objects instead of Addressables);
    //   4. add Hero_Briar to Dew._allHeroes and create its profile entries;
    //   5. undo everything in Unregister() (mod unload / live reload).
    internal static partial class BriarRegistry
    {
        public const string HeroName = "Hero_Briar";
        public const string SkinName = "Skin_Briar_Default";          // = Skin.GetDefaultSkin("Hero_Briar")
        public const string SourceHeroName = "Hero_Vesper";
        public const string SourceSkinName = "Skin_Vesper_Default";
        public const string SourceAttackTrigger = "At_Atk_VesperMace";
        public const string SourceAttack = "Ai_Atk_VesperMace";
        public const string SourceAttackCrit = "Ai_Atk_VesperMace_Crit";
        public const string SourceQTrigger = "St_R_Chomp";   // common memory "Chomp": dash to target + bite
        public const string SourceQInstance = "Ai_R_Chomp";
        public const string QName = "St_Briar_Q";
        public const string SourcePassive = "St_D_Resolve"; // Vesper's Identity, cloned then emptied
        public const string PName = "St_Briar_P";          // Identity: Crimson Curse (logic in BriarPassive.cs)
        public const string SourceW = "St_C_SwiftSlash";   // a common memory (forward dash), cloned for its settings
        public const string WName = "St_Briar_W";          // common memory: Blood Frenzy / Snack Attack (BriarW.cs)
        public const string SourceETrigger = "St_E_StygianRush";  // a common memory with a charged cast (game ChargingChannel)
        public const string SourceEInstance = "Ai_E_StygianRush";
        public const string SourceETriggerFallback = "St_R_PrecisionShot", SourceEInstanceFallback = "Ai_R_PrecisionShot";
        public const string EName = "St_Briar_E";          // common memory: Chilling Scream (BriarE.cs), given to Briar in E

        // Our own GUIDs (never real Addressables keys) and Mirror assetIds 0x42524900+ ("BRI").
        // Every player must use the same values: never renumber without bumping the mod version.
        private const string GuidPrefix = "local.sodmodding.briar.";
        public const uint HeroAssetId = 0x42524901;
        public const uint AttackTriggerAssetId = 0x42524902;
        public const uint AttackAssetId = 0x42524903;
        public const uint AttackCritAssetId = 0x42524904;
        public const uint QTriggerAssetId = 0x42524905;
        public const uint QInstanceAssetId = 0x42524906;
        public const uint PassiveAssetId = 0x42524907;
        public const uint WAssetId = 0x42524908;
        // E: far from the star range (FirstStarAssetId 0x42524910 + n, stars are appended at the end).
        public const uint ETriggerAssetId = 0x42524980;
        public const uint EInstanceAssetId = 0x42524981;

        public static readonly Color MainColor = new Color(0.78f, 0.06f, 0.16f); // blood red

        // guid -> runtime object, read by BriarPatches (DewResources.LoadRaw / Preload).
        public static readonly Dictionary<string, Object> ObjectsByGuid = new Dictionary<string, Object>();

        public static Hero_Briar HeroPrefab { get; private set; }
        public static Skin DefaultSkin { get; private set; }
        public static At_Briar_Attack AttackTriggerPrefab { get; private set; }
        public static St_Briar_Q QPrefab { get; private set; }
        public static St_Briar_P PassivePrefab { get; private set; }
        public static St_Briar_W WPrefab { get; private set; }
        public static St_Briar_E EPrefab { get; private set; }
        public static DewAnimationClip EAnimCharge { get; private set; }
        public static DewAnimationClip EAnimRelease { get; private set; }
        public static DewAnimationClip EAnimReleaseMax { get; private set; }
        public static bool IsRegistered { get; private set; }

        private struct Entry { public string guid, name; public Type type; public uint assetId; public Object obj; }
        private static readonly List<Entry> _entries = new List<Entry>();
        private static GameObject _root;

        // ---------------------------------------------------------------- registration

        public static IEnumerator RegisterWhenReady()
        {
            // Resource database first, then the build profile and the save profile.
            while (DewResources.database == null) yield return null;
            while (DewBuildProfile.current == null || DewBuildProfile.current.content == null) yield return null;
            while (DewSave.profileMain == null || DewSave.profileStats == null) yield return null;

            try
            {
                Register();
            }
            catch (Exception e)
            {
                BriarLog.Error("Registration FAILED, rolling back.", e);
                Unregister();
            }
        }

        private static void Register()
        {
            if (IsRegistered) return;
            DewResourceDatabase db = DewResources.database;

            foreach (uint id in new[] { HeroAssetId, AttackTriggerAssetId, AttackAssetId, AttackCritAssetId, QTriggerAssetId, QInstanceAssetId, PassiveAssetId, WAssetId, ETriggerAssetId, EInstanceAssetId }.Concat(RAssetIds).Concat(BriarLoadout.AssetIds))
            {
                if (db.netObjectAssetIdToGuid.TryGetValue(id, out string taken) && !taken.StartsWith(GuidPrefix))
                    throw new InvalidOperationException($"Mirror assetId {id} already used by {taken}");
            }

            _root = new GameObject("Briar_RuntimeResources");
            _root.hideFlags = HideFlags.HideAndDontSave;
            _root.SetActive(false); // children never Awake: they are prefabs, not live objects
            Object.DontDestroyOnLoad(_root);

            // Order matters: an AssetRef can only point at an object that is already registered
            // (AssetRef's setter calls DewResources.GetGuidOfAsset).
            DefaultSkin = CreateSkin();
            Register(GuidPrefix + "skin.default.v1", SkinName, typeof(Skin), DefaultSkin.gameObject, 0);

            AttackTriggerPrefab = CreateBasicAttack();
            QPrefab = CreateQ();
            PassivePrefab = CreatePassive();
            WPrefab = CreateW();
            try { RPrefab = CreateR(); } // R Certain Death (BriarR.cs): Briar keeps Vesper's R if it fails
            catch (Exception e) { RPrefab = null; BriarLog.Error("R Certain Death registration failed: Briar keeps Vesper's R", e); }
            try { EPrefab = CreateE(); }
            catch (Exception e) { EPrefab = null; BriarLog.Error("E Chilling Scream registration failed: Briar works without it", e); }
            // Loadout (BriarLoadout.cs, generic code in mods/Shared): Flash/Ghost, then the constellation stars.
            BriarLoadout.CreateSummoners(CloneAsType, Register);
            BriarLoadout.CreateStars(CloneAsType, Register);

            HeroPrefab = CreateHero();
            Register(GuidPrefix + "hero.v1", HeroName, typeof(Hero_Briar), HeroPrefab.gameObject, HeroAssetId);

            AddToAllHeroes();
            AddToTypeList("_allSkills", typeof(St_Briar_Q));
            AddToTypeList("_allHeroSkills", typeof(St_Briar_Q));
            AddToTypeList("_allSkills", typeof(St_Briar_P));
            AddToTypeList("_allHeroSkills", typeof(St_Briar_P));
            if (!db.excludedFromPoolObjects.Contains(PName)) db.excludedFromPoolObjects.Add(PName);
            AddToTypeList("_allSkills", typeof(St_Briar_W));
            if (RPrefab != null)
            {
                AddToTypeList("_allSkills", typeof(St_Briar_R));
                AddToTypeList("_allHeroSkills", typeof(St_Briar_R));
                if (!db.excludedFromPoolObjects.Contains(BriarR.RName)) db.excludedFromPoolObjects.Add(BriarR.RName);
            }
            if (EPrefab != null) AddToTypeList("_allSkills", typeof(St_Briar_E));
            foreach (Type t in new[] { typeof(St_Briar_Flash), typeof(St_Briar_Ghost) })
            {
                AddToTypeList("_allSkills", t);
                AddToTypeList("_allHeroSkills", t);
                if (!db.excludedFromPoolObjects.Contains(t.Name)) db.excludedFromPoolObjects.Add(t.Name);
            }
            if (!db.excludedFromPoolObjects.Contains(QName)) db.excludedFromPoolObjects.Add(QName);
            EnsureProfileEntries();

            IsRegistered = true;
            BriarRewardFix.RetryStuckMasteryReward();
            BriarLog.Info($"Hero_Briar registered (clone of {SourceHeroName}, {_entries.Count} resources, attack {AttackTriggerPrefab.name}). Heroes known: {Dew.allHeroes.Count}");
        }

        private static Skin CreateSkin()
        {
            Skin source = DewResources.GetByName<Skin>(SourceSkinName);
            if (source == null) throw new InvalidOperationException("Stock skin not found: " + SourceSkinName);

            GameObject go = Object.Instantiate(source.gameObject, _root.transform, false);
            go.name = SkinName;
            Skin skin = go.GetComponent<Skin>();
            skin.name = SkinName;          // Skin.IsValidFor checks name.StartsWith("Skin_Briar")
            skin.category = HeroName;
            skin.rarity = SkinRarity.Default;
            skin.requiredLevel = 0;
            skin.generatedFromServer = false;
            skin.dlcIds = new string[0];
            BriarModel.ApplyToSkin(skin); // step 4: our model from briar.bundle (no-op if the bundle is missing)
            return skin;
        }

        // Step 2: At_Briar_Attack + Ai_Briar_Attack(_Crit), cloned from Vesper's mace attack.
        private static At_Briar_Attack CreateBasicAttack()
        {
            Ai_Briar_Attack hit = CloneAs<Ai_Briar_Attack>(DewResources.GetByShortTypeName<MeleeAttackInstance>(SourceAttack), typeof(MeleeAttackInstance), AttackAssetId);
            Register(GuidPrefix + "attack.instance.v1", hit.name, typeof(Ai_Briar_Attack), hit.gameObject, AttackAssetId);

            Ai_Briar_Attack_Crit crit = CloneAs<Ai_Briar_Attack_Crit>(DewResources.GetByShortTypeName<MeleeAttackInstance>(SourceAttackCrit), typeof(MeleeAttackInstance), AttackCritAssetId);
            Register(GuidPrefix + "attack.crit.v1", crit.name, typeof(Ai_Briar_Attack_Crit), crit.gameObject, AttackCritAssetId);

            // Placeholder tuning (Vesper's values are 1 / 0.5): Briar hits her main target a bit harder, splashes less.
            hit.mainTargetDamage = crit.mainTargetDamage = 1.1f;
            hit.subTargetDamage = crit.subTargetDamage = 0.4f;

            // VFX (docs/vfx): Briar's LoL trails and impacts instead of Vesper's (sounds, attachment, shake kept).
            BriarVfx.ReplaceAttackVisuals(hit, "Briar_Base_Basic_Attack_Hit_01");
            BriarVfx.ReplaceAttackVisuals(crit, "Briar_Base_Crit_Attack_Hit_01");
            BriarVfx.AddFrenzyHitSlots(hit);  // W Blood Frenzy impacts (Ai_Briar_Attack.OnHit picks the slot)
            BriarVfx.AddFrenzyHitSlots(crit);
            BriarSfx.WireAttack(hit);          // sounds (docs/sfx): after the frenzy slots, which keep Vesper's hit sound for now
            BriarSfx.WireAttack(crit);

            At_Briar_Attack trigger = CloneAs<At_Briar_Attack>(DewResources.GetByShortTypeName<AttackTrigger>(SourceAttackTrigger), typeof(AttackTrigger), AttackTriggerAssetId);
            // Point each config at our instances: config 0 = normal, config 1 = crit (AttackTrigger.UpdateConfigIndexForCrit).
            for (int i = 0; i < trigger.configs.Length; i++)
            {
                TriggerConfig c = trigger.configs[i];
                string was = c.spawnedInstanceRef.typeName;
                bool isCrit = was == SourceAttackCrit || (was == null && i == 1);
                c.spawnedInstanceRef = isCrit ? new AssetRef<AbilityInstance>(crit) : new AssetRef<AbilityInstance>(hit);
                BriarLog.Info($"{trigger.name}.configs[{i}]: {was} -> {c.spawnedInstanceRef.typeName}");
            }
            Register(GuidPrefix + "attack.trigger.v1", trigger.name, typeof(At_Briar_Attack), trigger.gameObject, AttackTriggerAssetId);
            return trigger;
        }

        // Step 3: Q "Head Rush" = St_Briar_Q + Ai_Briar_Q, cloned from the common memory Chomp.
        private static St_Briar_Q CreateQ()
        {
            Ai_Briar_Q ai = CloneAs<Ai_Briar_Q>(DewResources.GetByShortTypeName<AbilityInstance>(SourceQInstance), typeof(AbilityInstance), QInstanceAssetId);
            Register(GuidPrefix + "q.instance.v1", ai.name, typeof(Ai_Briar_Q), ai.gameObject, QInstanceAssetId);
            BriarLog.Info($"Ai_Briar_Q: dashSpeed={ai.dashSpeed}, goalDist={ai.dashGoalDist}, damage=[{ai.damage}], heal=[{ai.healAmount}]");

            St_Briar_Q st = CloneAs<St_Briar_Q>(DewResources.GetByShortTypeName<SkillTrigger>(SourceQTrigger), typeof(SkillTrigger), QTriggerAssetId);
            st.rarity = Rarity.Character;   // hero skill: never offered as a memory in the run pool
            st.excludeFromPool = true;
            st.type = SkillType.Normal;      // Chomp is an R (Ultimate); this is a Q
            foreach (TriggerConfig c in st.configs)
            {
                if (c.spawnedInstanceRef.typeName == SourceQInstance || c.spawnedInstanceRef.guid != null)
                    c.spawnedInstanceRef = new AssetRef<AbilityInstance>(ai);
            }
            Sprite qIcon = BriarModel.GetIcon("briarq");
            if (qIcon != null) foreach (TriggerConfig c in st.configs) c.triggerIcon = qIcon;
            // LoL cost is Health (Ai_Briar_Q), not mana. _manaCost is internal: its setter needs a live parent.
            FieldInfo manaField = typeof(TriggerConfig).GetField("_manaCost", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (TriggerConfig c in st.configs) manaField?.SetValue(c, 0f);
            BriarQFx.StripChompFx(ai, st);
            TriggerConfig c0 = st.configs[0];
            BriarLog.Info($"St_Briar_Q: castMethod={c0.castMethod.type}, range={c0.castMethod._range}, cooldown={c0.cooldownTime}s, spawns {c0.spawnedInstanceRef.typeName}");
            Register(GuidPrefix + "q.trigger.v1", st.name, typeof(St_Briar_Q), st.gameObject, QTriggerAssetId);
            return st;
        }

        // Common memory "Blood Frenzy" (W or E slot, any Traveler): St_Briar_W, a clone of SourceW with 3 configs
        // (0 = Blood Frenzy, 1 = Snack Attack recast, 2 = Snack pending). Nothing is spawned: BriarW does the work.
        private static St_Briar_W CreateW()
        {
            St_Briar_W st = CloneAs<St_Briar_W>(DewResources.GetByShortTypeName<SkillTrigger>(SourceW) ?? DewResources.GetByShortTypeName<SkillTrigger>("St_M_Charge"),
                typeof(SkillTrigger), WAssetId);
            st.rarity = Rarity.Rare;         // in the run pool for every Traveler (DewPlayer: !excludeFromPool, not Character)
            st.type = SkillType.Normal;
            st.excludeFromPool = false;
            MethodInfo clone = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo cd = typeof(TriggerConfig).GetField("_cooldownTime", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo mana = typeof(TriggerConfig).GetField("_manaCost", BindingFlags.Instance | BindingFlags.NonPublic);
            TriggerConfig c0 = st.configs[0];
            BriarLog.Info($"St_Briar_W from {SourceW}: castMethod={c0.castMethod.type}, range={c0.castMethod._range}, cooldown={c0.cooldownTime}s, " +
                          $"spawns {c0.spawnedInstanceRef.typeName}, startAnim={c0.startAnim?.name}, endAnim={c0.endAnim?.name}");
            c0.spawnedInstanceRef = default;
            // Swift Slash's own cast visuals (temporary W FX until 2026-12-13): off, sound kept; Briar's cast FX is
            // played by BriarWVfx.OnCast (networked).
            if (c0.effectOnCast != null) BriarLog.Info($"W: Swift Slash cast visuals off ({c0.effectOnCast.name}: {BriarVfx.StripVisuals(c0.effectOnCast)})");
            mana?.SetValue(c0, 0f);
            Sprite icon = BriarModel.GetIcon("briarw");
            if (icon != null) c0.triggerIcon = icon;
            var configs = new List<TriggerConfig> { c0 };
            for (int i = 1; i <= 2; i++)
            {
                TriggerConfig c = (TriggerConfig)clone.Invoke(c0, null);
                c.castMethod = new CastMethodData { type = CastMethodType.None };
                c.startAnim = null;
                c.endAnim = null;
                c.effectOnCast = null;
                cd?.SetValue(c, 0f);
                c.startCharges = 1;
                Sprite icon2 = BriarModel.GetIcon("briarw2");
                if (icon2 != null) c.triggerIcon = icon2;
                configs.Add(c);
            }
            st.configs = configs.ToArray();
            Register(GuidPrefix + "w.trigger.v1", st.name, typeof(St_Briar_W), st.gameObject, WAssetId);
            return st;
        }

        // Common memory "Chilling Scream" (W or E slot, any Traveler; Briar gets it in E at the start of a run, BriarE.Tick):
        // St_Briar_E + Ai_Briar_E, clones of the memory Stygian Rush (a charged cast run by the game's ChargingChannel).
        // Our own DewAnimationClips (charge, release, full release) are registered by guid so the animation RPC finds them.
        private static St_Briar_E CreateE()
        {
            AbilityInstance srcAi = DewResources.GetByShortTypeName<AbilityInstance>(SourceEInstance);
            SkillTrigger srcSt = DewResources.GetByShortTypeName<SkillTrigger>(SourceETrigger);
            if (srcAi == null || srcSt == null)
            {
                BriarLog.Warn($"E: {SourceETrigger}/{SourceEInstance} not found, using {SourceETriggerFallback}");
                srcAi = DewResources.GetByShortTypeName<AbilityInstance>(SourceEInstanceFallback);
                srcSt = DewResources.GetByShortTypeName<SkillTrigger>(SourceETriggerFallback);
            }
            Ai_Briar_E ai = CloneAs<Ai_Briar_E>(srcAi, typeof(AbilityInstance), EInstanceAssetId);
            if (ai.channel == null) throw new InvalidOperationException($"{srcAi.GetType().Name} has no ChargingChannelData 'channel'");
            BriarESettings s = BriarE.S;
            ChargingChannelData ch = ai.channel;
            BriarLog.Info($"Ai_Briar_E from {srcAi.GetType().Name}: channel chargeFull={ch.chargeFullDuration}s complete={ch.completeDuration}s canMove={ch.canMove} " +
                          $"castMethod={ch.castMethod?.type} len={ch.castMethod?._length} width={ch.castMethod?._width}, chargeAnim={ch.chargeAnim?.name}, castAnim={ch.castAnim?.name}");

            float releaseLen = BriarModel.Clip("Spell3_ScreamToIdle") != null ? BriarModel.Clip("Spell3_ScreamToIdle").length : 1.2f;
            EAnimCharge = MakeAnimClip(BriarEFx.AnimCharge, ch.chargeAnim, Mathf.Max(0.1f, s.chargeTime), DewAnimationClip.OverrideWalkBehavior.Full);
            EAnimRelease = MakeAnimClip(BriarEFx.AnimRelease, ch.castAnim ?? ch.completeAnim, releaseLen, DewAnimationClip.OverrideWalkBehavior.Full);
            EAnimReleaseMax = MakeAnimClip(BriarEFx.AnimReleaseMax, ch.castAnim ?? ch.completeAnim, releaseLen, DewAnimationClip.OverrideWalkBehavior.Full);

            // LoL Chilling Scream: no movement, can't be canceled, fixed direction (angleSpeedLimit ~0 freezes the aim),
            // the indicator grows with the charge (Ai_Briar_E), recast or auto-release at the end of the charge.
            ch.chargeFullDuration = Mathf.Max(0.05f, s.chargeTime);
            ch.completeDuration = Mathf.Max(0.05f, s.chargeTime);
            ch.canMove = false;
            ch.selfSlowAmount = 0f;
            ch.canCancel = false;
            ch.completeWhenCast = true;
            ch.showCastIndicator = true;
            ch.showOnScreenTimer = false;
            ch.setFillAmount = true;
            ch.angleSpeedLimit = 0.001f;
            ch.rotateForwardWhenCharging = ch.rotateForwardWhenCast = ch.rotateForwardWhenComplete = false;
            ch.castOnButtonRelease = true; // hold the key to charge, release to scream (LoL); game option "click to cast" = press again
            ch.castDazeDuration = 0f;
            ch.completeDazeDuration = 0f;
            ch.chargeAnim = EAnimCharge;
            ch.chargeFullAnim = ch.castAnim = ch.completeAnim = ch.cancelAnim = null; // release animation: BriarEFx.OnRelease
            ch.chargeEffect = ch.chargeFullEffect = ch.castEffect = ch.completeEffect = ch.cancelEffect = null; // ours: BriarEFx
            ch.castMethod = new CastMethodData { type = CastMethodType.Arrow, _length = s.rangeMin, _width = s.width };
            var muted = new List<string>();
            foreach (GameObject fx in new[] { ai.startEffect, ai.startEffectNoStop, ai.endEffect }.Where(g => g != null).Distinct())
            {
                foreach (DewAudioSource a in fx.GetComponentsInChildren<DewAudioSource>(true)) a.enabled = false;
                muted.Add($"{fx.name}({BriarVfx.StripVisuals(fx)})");
            }
            Register(GuidPrefix + "e.instance.v1", ai.name, typeof(Ai_Briar_E), ai.gameObject, EInstanceAssetId);

            St_Briar_E st = CloneAs<St_Briar_E>(srcSt, typeof(SkillTrigger), ETriggerAssetId);
            st.rarity = Rarity.Rare;         // in the run pool for every Traveler, like Blood Frenzy
            st.type = SkillType.Normal;
            st.excludeFromPool = false;
            FieldInfo mana = typeof(TriggerConfig).GetField("_manaCost", BindingFlags.Instance | BindingFlags.NonPublic);
            Sprite icon = BriarModel.GetIcon("briare");
            foreach (TriggerConfig c in st.configs)
            {
                c.spawnedInstanceRef = new AssetRef<AbilityInstance>(ai);
                mana?.SetValue(c, 0f);         // LoL cost is Health (Ai_Briar_E)
                c.castMethod = new CastMethodData { type = CastMethodType.Arrow, _length = s.rangeMin, _width = s.width };
                c.startAnim = null;            // the channel plays the charge animation
                c.endAnim = null;
                if (c.effectOnCast != null) { foreach (DewAudioSource a in c.effectOnCast.GetComponentsInChildren<DewAudioSource>(true)) a.enabled = false; muted.Add($"{c.effectOnCast.name}({BriarVfx.StripVisuals(c.effectOnCast)})"); }
                if (icon != null) c.triggerIcon = icon;
            }
            foreach (GameObject fx in new[] { st.startEffect, st.endEffect }.Where(g => g != null).Distinct())
            {
                foreach (DewAudioSource a in fx.GetComponentsInChildren<DewAudioSource>(true)) a.enabled = false;
                muted.Add($"{fx.name}({BriarVfx.StripVisuals(fx)})");
            }
            BriarTexts.SetEConfigCount(st.configs.Length);
            TriggerConfig c0 = st.configs[0];
            BriarLog.Info($"St_Briar_E from {srcSt.GetType().Name}: {st.configs.Length} config(s), cooldown={c0.cooldownTime}s, charges={c0.maxCharges}, " +
                          $"icon={(icon != null ? icon.name : "stock")}, stock FX off: {(muted.Count == 0 ? "none" : string.Join(", ", muted))}");
            Register(GuidPrefix + "e.trigger.v1", st.name, typeof(St_Briar_E), st.gameObject, ETriggerAssetId);
            return st;
        }

        // A DewAnimationClip of ours: the stock clip's entries for other heroes (Briar's are picked by BriarAnimations
        // from the name), registered by guid (ILinkedByGuid.resourceId) for the animation RPC.
        private static DewAnimationClip MakeAnimClip(string name, DewAnimationClip src, float duration, DewAnimationClip.OverrideWalkBehavior walk)
        {
            var c = ScriptableObject.CreateInstance<DewAnimationClip>();
            c.name = name;
            c.hideFlags = HideFlags.HideAndDontSave;
            c.overrideWalk = walk;
            c.overrideWalkNormalizedDuration = 1f;
            c.hideWeaponOnHeroes = src == null || src.hideWeaponOnHeroes;
            c.onlyUpperBody = false;
            if (src != null && src.entries != null && src.entries.Length > 0)
                c.entries = src.entries.Where(e => e != null).Select(e => new DewAnimationEntry { rawClip = e.rawClip, trimRange = e.trimRange, duration = duration, timeCurve = e.timeCurve }).ToArray();
            if (c.entries == null || c.entries.Length == 0)
            {
                AnimationClip raw = BriarModel.Clip(name == BriarEFx.AnimCharge ? "Spell3_Windup" : "Spell3_ScreamToIdle");
                c.entries = new[] { new DewAnimationEntry { rawClip = raw, trimRange = new Vector2(0f, raw != null ? raw.length : 1f), duration = duration } };
            }
            string guid = GuidPrefix + "anim." + name.ToLowerInvariant() + ".v1";
            c.resourceId = guid;
            Register(guid, name, typeof(DewAnimationClip), c, 0);
            return c;
        }

        // Types looked up by name or guid only: never written to the type tables (which hold the stock type's own entry).
        private static bool NameOnly(Type t) => t == typeof(Skin) || t == typeof(DewAnimationClip);

        // Identity "Crimson Curse": St_Briar_P, a clone of Vesper's Resolve emptied of its effects
        // (no status effect = no +HP, no 4th-attack crit). The passive itself runs in BriarPassive.cs.
        private static St_Briar_P CreatePassive()
        {
            St_Briar_P st = CloneAs<St_Briar_P>(DewResources.GetByShortTypeName<SkillTrigger>(SourcePassive), typeof(SkillTrigger), PassiveAssetId);
            st.rarity = Rarity.Character;
            st.excludeFromPool = true;
            st.statBonus = new StatBonus();
            Sprite icon = BriarModel.GetIcon("briarp");
            foreach (TriggerConfig c in st.configs)
            {
                c.appliedStatusEffectRef = null;
                c.spawnedInstanceRef = default;
                if (icon != null) c.triggerIcon = icon;
            }
            BriarLog.Info($"St_Briar_P: type={st.type}, configs={st.configs.Length}, icon={(icon != null ? icon.name : "Vesper's")}");
            Register(GuidPrefix + "passive.trigger.v1", st.name, typeof(St_Briar_P), st.gameObject, PassiveAssetId);
            return st;
        }

        private static Hero_Briar CreateHero()
        {
            Hero_Briar hero = CloneAs<Hero_Briar>(DewResources.GetByShortTypeName<Hero>(SourceHeroName), typeof(Hero), HeroAssetId);

            // Placeholder identity. Skills, stats, model and icon stay Vesper's for now.
            hero.classType = Hero.HeroClassType.MeleeAttacker;
            hero.mainColor = MainColor;

            // Step 2: our own basic attack.
            EntityAbility ability = hero.GetComponent<EntityAbility>();
            if (ability == null) throw new InvalidOperationException("Cloned hero has no EntityAbility");
            ability.attackAbilityPreset = new AssetRef<AttackTrigger>(AttackTriggerPrefab);

            // Step 3: our Q replaces Vesper's (R, Identity and dash stay Vesper's for now).
            HeroSkill skill = hero.GetComponent<HeroSkill>();
            skill.loadoutQ = new[] { new AssetRef<SkillTrigger>(QPrefab) };
            // Identity: Crimson Curse replaces Vesper's Resolve / Mercy of El.
            skill.loadoutTrait = new[] { new AssetRef<SkillTrigger>(PassivePrefab) };
            // R: Certain Death replaces Vesper's ultimates (kept if its registration failed).
            if (RPrefab != null) skill.loadoutR = new[] { new AssetRef<SkillTrigger>(RPrefab) };
            // Movement ("dodge"): Flash or Ghost, picked in the lobby loadout like any skill choice.
            skill.loadoutMovement = new[] { new AssetRef<SkillTrigger>(BriarLoadout.FlashPrefab), new AssetRef<SkillTrigger>(BriarLoadout.GhostPrefab) };
            return hero;
        }

        // Clones a stock prefab and replaces its main component by TNew (a subclass of baseType),
        // keeping every serialized value declared from baseType upwards. Gives it our Mirror assetId.
        private static TNew CloneAs<TNew>(Component source, Type baseType, uint assetId) where TNew : Component
            => (TNew)CloneAsType(source, baseType, typeof(TNew), assetId);

        private static Component CloneAsType(Component source, Type baseType, Type newType, uint assetId)
        {
            if (source == null) throw new InvalidOperationException($"Stock prefab for {newType.Name} not found");
            string sourceName = source.GetType().Name;

            GameObject go = Object.Instantiate(source.gameObject, _root.transform, false);
            go.name = newType.Name;
            Component old = go.GetComponent(source.GetType());

            Dictionary<FieldInfo, object> values = CaptureSerializedFields(old, baseType);
            Component comp = go.AddComponent(newType);
            foreach (KeyValuePair<FieldInfo, object> kv in values)
            {
                try { kv.Key.SetValue(comp, kv.Value); }
                catch (Exception e) { BriarLog.Warn($"{newType.Name}: field {kv.Key.DeclaringType.Name}.{kv.Key.Name} not copied: {e.Message}"); }
            }
            // Fields declared below baseType in the stock class (e.g. Ai_R_Chomp.damage) are copied
            // into TNew's fields of the same name and type, if it declares them.
            int byName = 0;
            for (Type t = old.GetType(); t != null && t != baseType; t = t.BaseType)
            {
                foreach (FieldInfo src in t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public))
                {
                    if (src.IsInitOnly || src.IsNotSerialized) continue;
                    FieldInfo dst = newType.GetField(src.Name, BindingFlags.Instance | BindingFlags.Public);
                    if (dst == null || dst.IsInitOnly || !dst.FieldType.IsAssignableFrom(src.FieldType)) continue;
                    try { dst.SetValue(comp, src.GetValue(old)); byName++; } catch { }
                }
            }
            if (byName > 0) BriarLog.Info($"{newType.Name}: {byName} same-named fields copied from {sourceName}");
            int rebound = ReplaceReferences(go, old, comp);
            Object.DestroyImmediate(old);
            comp.name = newType.Name;

            BriarLog.Info($"Cloned {sourceName} -> {newType.Name}: {values.Count} fields copied, {rebound} references rebound");
            if (assetId != 0)
            {
                NetworkIdentity identity = go.GetComponent<NetworkIdentity>();
                if (identity == null)
                {
                    BriarLog.Warn($"{sourceName} has no NetworkIdentity: assetId {assetId} not applied");
                    return comp;
                }
                typeof(NetworkIdentity).GetField("_assetId", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(identity, assetId);
                identity.sceneId = 0;
                typeof(NetworkIdentity).GetMethod("InitializeNetworkBehaviours", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(identity, null);
            }

            return comp;
        }

        private static void Register(string guid, string name, Type type, Object obj, uint assetId)
        {
            DewResourceDatabase db = DewResources.database;
            ObjectsByGuid[guid] = obj;
            _entries.Add(new Entry { guid = guid, name = name, type = type, assetId = assetId, obj = obj });

            db.nameToGuid[name] = guid;
            db.guidToName[guid] = name;
            db.guidToType[guid] = type;
            db.objectToGuidFallback[obj] = guid;
            if (!db.allGuids.Contains(guid)) db.allGuids.Add(guid);
            if (!NameOnly(type)) // Skin (and our animation clips) are looked up by name/guid only; never overwrite the stock type entry
            {
                db.typeToGuid[type] = guid;
                db.typeNameToGuid[type.Name] = guid;
                db.typeNameToType[type.Name] = type;
            }
            if (assetId != 0)
            {
                db.netObjectAssetIdToGuid[assetId] = guid;
                db.guidToNetAssetId[guid] = assetId;
            }
        }

        // Dew.allHeroes is built once (AfterAssembliesLoaded) before mods load: add our type to the private list.
        private static void AddToAllHeroes()
        {
            IReadOnlyList<Type> _ = Dew.allHeroes; // make sure the lists are built
            List<Type> list = AllHeroesField();
            list.RemoveAll(t => t.Name == HeroName); // drop a stale copy from a previous load of this mod
            list.Add(typeof(Hero_Briar));
        }

        private static List<Type> AllHeroesField() => TypeList("_allHeroes");

        // Dew's private type lists (_allHeroes, _allSkills, _allHeroSkills...), built before mods load.
        private static List<Type> TypeList(string field)
        {
            FieldInfo f = typeof(Dew).GetField(field, BindingFlags.Static | BindingFlags.NonPublic);
            return (List<Type>)f?.GetValue(null) ?? throw new InvalidOperationException("Dew." + field + " not found");
        }

        private static void AddToTypeList(string field, Type type)
        {
            List<Type> list = TypeList(field);
            list.RemoveAll(t => t.Name == type.Name); // stale copy from a previous load of this mod
            list.Add(type);
        }

        // What DewProfile.Validate would create for a new hero (decompiled/Dew.Core/DewProfile.cs l.714),
        // plus unlocking the hero and its default skin. Done by hand: Validate ran before our mod loaded.
        private static void EnsureProfileEntries()
        {
            DewProfile p = DewSave.profileMain;

            if (!p.heroes.TryGetValue(HeroName, out DewProfile.UnlockData unlock) || unlock == null)
                p.heroes[HeroName] = unlock = new DewProfile.UnlockData();
            unlock.status = UnlockStatus.Complete;
            unlock.isNewHeroOrHeroSkill = false;
            unlock.didReadMemory = true;

            if (!p.heroUnlockedStarSlots.TryGetValue(HeroName, out DewProfile.HeroStarSlotUnlockData slots) || slots == null)
                p.heroUnlockedStarSlots[HeroName] = slots = new DewProfile.HeroStarSlotUnlockData();

            if (!p.heroLoadouts.TryGetValue(HeroName, out List<HeroLoadoutData> loadouts) || loadouts == null)
                p.heroLoadouts[HeroName] = loadouts = new List<HeroLoadoutData>();
            while (loadouts.Count < HeroLoadoutData.HeroLoadoutCount) loadouts.Add(new HeroLoadoutData());
            for (int i = 0; i < loadouts.Count; i++)
            {
                if (loadouts[i] == null) loadouts[i] = new HeroLoadoutData();
                loadouts[i].Validate_Imp(HeroName, isRepair: true, checkStarLevels: false, slots);
            }

            if (!p.heroEquippedAccs.ContainsKey(HeroName) || p.heroEquippedAccs[HeroName] == null)
                p.heroEquippedAccs[HeroName] = new List<string>();
            if (!p.heroSelectedSkins.TryGetValue(HeroName, out string skin) || string.IsNullOrEmpty(skin))
                p.heroSelectedSkins[HeroName] = SkinName;
            if (!p.receivedLevelUpRewards.ContainsKey(HeroName))
                p.receivedLevelUpRewards[HeroName] = 0;

            // Lobby settings (one set per save key, e.g. "default"): DewPlayer.CmdSetHeroType reads
            // heroSelectedLoadoutIndex[hero]. Sets created later call PreferredGameSettings.Validate,
            // which already includes Hero_Briar because it is in Dew.allHeroes.
            foreach (PreferredGameSettings settings in p.preferredGameSettings.Values)
            {
                if (settings == null) continue;
                if (settings.heroSelectedLoadoutIndex == null) settings.heroSelectedLoadoutIndex = new Dictionary<string, int>();
                if (!settings.heroSelectedLoadoutIndex.ContainsKey(HeroName)) settings.heroSelectedLoadoutIndex[HeroName] = 0;
            }

            // Hero skills: the lobby/loadout UI reads DewSave.profileMain.skills[<St_ type name>].
            foreach (string skillName in new[] { QName, PName, WName, BriarR.RName, EName, BriarLoadout.FlashName, BriarLoadout.GhostName })
            {
                if (!p.skills.TryGetValue(skillName, out DewProfile.UnlockData s) || s == null)
                    p.skills[skillName] = s = new DewProfile.UnlockData();
                s.status = UnlockStatus.Complete;
                s.isNewHeroOrHeroSkill = false;
                s.didReadMemory = true;
                if (!p.dejavuCostReductionPeriodTimestamp.ContainsKey(skillName)) p.dejavuCostReductionPeriodTimestamp[skillName] = 0L;
            }

            p.UnlockSkin(SkinName, "local.sodmodding.briar");
            if (p.skins.TryGetValue(SkinName, out DewProfile.CosmeticsData cos)) cos.isNew = false;

            DewProfileStats stats = DewSave.profileStats;
            if (!stats.heroes.TryGetValue(HeroName, out DewProfileStats.HeroData hd) || hd == null)
                stats.heroes[HeroName] = new DewProfileStats.HeroData();
        }

        // ---------------------------------------------------------------- self-check (each scene load)

        // Seen once: after a run with another hero (Nasus) and back to the lobby, the Briar entry of the hero list
        // got a null hero (UI_Lobby_HeroList_Item.Start NRE), i.e. our resource lookup failed. Cause not found yet:
        // this check logs what went missing and repairs it (same idea as richie's mods "reasserting" their maps).
        public static void Verify(string reason)
        {
            if (!IsRegistered) return;
            DewResourceDatabase db = DewResources.database;
            List<string> missing = new List<string>();
            bool objectsGone = false;
            foreach (Entry e in _entries)
            {
                if (e.obj == null || !ObjectsByGuid.TryGetValue(e.guid, out Object o) || o == null) { missing.Add(e.name + ":object"); objectsGone = true; continue; }
                if (!db.nameToGuid.TryGetValue(e.name, out string g) || g != e.guid) { missing.Add(e.name + ":nameToGuid"); db.nameToGuid[e.name] = e.guid; }
                if (!db.guidToType.ContainsKey(e.guid)) { missing.Add(e.name + ":guidToType"); db.guidToType[e.guid] = e.type; }
                if (!db.guidToName.ContainsKey(e.guid)) { missing.Add(e.name + ":guidToName"); db.guidToName[e.guid] = e.name; }
                if (!db.allGuids.Contains(e.guid)) { missing.Add(e.name + ":allGuids"); db.allGuids.Add(e.guid); }
                if (!NameOnly(e.type))
                {
                    if (!db.typeToGuid.TryGetValue(e.type, out string g2) || g2 != e.guid) { missing.Add(e.name + ":typeToGuid"); db.typeToGuid[e.type] = e.guid; }
                    if (!db.typeNameToType.TryGetValue(e.type.Name, out Type t) || t != e.type) { missing.Add(e.name + ":typeNameToType"); db.typeNameToType[e.type.Name] = e.type; }
                    if (!db.typeNameToGuid.ContainsKey(e.type.Name)) { missing.Add(e.name + ":typeNameToGuid"); db.typeNameToGuid[e.type.Name] = e.guid; }
                }
                if (e.assetId != 0 && (!db.netObjectAssetIdToGuid.TryGetValue(e.assetId, out string g3) || g3 != e.guid)) { missing.Add(e.name + ":assetId"); db.netObjectAssetIdToGuid[e.assetId] = e.guid; }
            }
            if (!Dew.allHeroes.Any(t => t == typeof(Hero_Briar))) { missing.Add("Dew._allHeroes"); AddToAllHeroes(); }
            if (!TypeList("_allSkills").Contains(typeof(St_Briar_Q))) { missing.Add("Dew._allSkills"); AddToTypeList("_allSkills", typeof(St_Briar_Q)); }
            if (!TypeList("_allSkills").Contains(typeof(St_Briar_P))) { missing.Add("Dew._allSkills(P)"); AddToTypeList("_allSkills", typeof(St_Briar_P)); }
            if (!TypeList("_allSkills").Contains(typeof(St_Briar_W))) { missing.Add("Dew._allSkills(W)"); AddToTypeList("_allSkills", typeof(St_Briar_W)); }
            if (RPrefab != null && !TypeList("_allSkills").Contains(typeof(St_Briar_R))) { missing.Add("Dew._allSkills(R)"); AddToTypeList("_allSkills", typeof(St_Briar_R)); AddToTypeList("_allHeroSkills", typeof(St_Briar_R)); }
            if (EPrefab != null && !TypeList("_allSkills").Contains(typeof(St_Briar_E))) { missing.Add("Dew._allSkills(E)"); AddToTypeList("_allSkills", typeof(St_Briar_E)); }
            if (!TypeList("_allSkills").Contains(typeof(St_Briar_Flash))) { missing.Add("Dew._allSkills(Flash)"); AddToTypeList("_allSkills", typeof(St_Briar_Flash)); AddToTypeList("_allSkills", typeof(St_Briar_Ghost)); }
            if (BriarLoadout.StarTypesMissing()) { missing.Add("Dew._allStarTypes"); BriarLoadout.ReaddStarTypes(); }
            if (BriarLoadout.EnsureProfile() > 0) missing.Add("profile.newStars");
            DewProfile p = DewSave.profileMain;
            if (p != null && (!p.heroes.TryGetValue(HeroName, out DewProfile.UnlockData u) || u == null || u.status == UnlockStatus.Locked
                              || p.preferredGameSettings.Values.Any(s => s != null && (s.heroSelectedLoadoutIndex == null || !s.heroSelectedLoadoutIndex.ContainsKey(HeroName)))))
            {
                missing.Add("profile");
                EnsureProfileEntries();
            }

            if (missing.Count == 0) return;
            BriarLog.Warn($"Self-check ({reason}): missing {string.Join(", ", missing)}");
            if (objectsGone)
            {
                BriarLog.Warn("Runtime objects were destroyed: full re-registration");
                Unregister();
                // The bundle was unloaded by Unregister: reload it from the same folder.
                if (BriarModel.Load(ModPath)) CoroutineHost?.StartCoroutine(RegisterWhenReady());
            }
            else
            {
                ClearByTypeCache();
                BriarLog.Info("Self-check: entries restored");
            }
        }

        public static string ModPath;
        public static MonoBehaviour CoroutineHost;

        // ---------------------------------------------------------------- unregistration

        public static void Unregister()
        {
            try
            {
                DewResourceDatabase db = DewResources.database;
                if (db != null)
                {
                    foreach (Entry e in _entries)
                    {
                        db.guidToName.Remove(e.guid);
                        db.guidToType.Remove(e.guid);
                        db.allGuids.Remove(e.guid);
                        db.guidToNetAssetId.Remove(e.guid);
                        if (e.obj != null) db.objectToGuidFallback.Remove(e.obj);
                        if (db.nameToGuid.TryGetValue(e.name, out string g1) && g1 == e.guid) db.nameToGuid.Remove(e.name);
                        if (!NameOnly(e.type))
                        {
                            if (db.typeNameToGuid.TryGetValue(e.type.Name, out string g2) && g2 == e.guid) db.typeNameToGuid.Remove(e.type.Name);
                            if (db.typeNameToType.TryGetValue(e.type.Name, out Type t) && t == e.type) db.typeNameToType.Remove(e.type.Name);
                            db.typeToGuid.Remove(e.type);
                        }
                        if (e.assetId != 0 && db.netObjectAssetIdToGuid.TryGetValue(e.assetId, out string g3) && g3 == e.guid)
                            db.netObjectAssetIdToGuid.Remove(e.assetId);
                    }
                }
                ClearByTypeCache();
                try { AllHeroesField().RemoveAll(t => t.Name == HeroName); } catch { }
                Func<Type, bool> ours = t => t.Name == QName || t.Name == PName || t.Name == WName || t.Name == BriarR.RName || t.Name == EName || t.Name == BriarLoadout.FlashName || t.Name == BriarLoadout.GhostName;
                try { TypeList("_allSkills").RemoveAll(t => ours(t)); } catch { }
                try { TypeList("_allHeroSkills").RemoveAll(t => ours(t)); } catch { }
                db?.excludedFromPoolObjects.Remove(BriarLoadout.FlashName);
                db?.excludedFromPoolObjects.Remove(BriarLoadout.GhostName);
                BriarLoadout.Unregister();
                db?.excludedFromPoolObjects.Remove(QName);
                db?.excludedFromPoolObjects.Remove(PName);
                db?.excludedFromPoolObjects.Remove(WName);
                db?.excludedFromPoolObjects.Remove(BriarR.RName);
                db?.excludedFromPoolObjects.Remove(EName);
                BriarTexts.RemoveSkillTexts();
            }
            catch (Exception e)
            {
                BriarLog.Error("Unregister: database cleanup failed", e);
            }

            _entries.Clear();
            ObjectsByGuid.Clear();
            if (_root != null) Object.Destroy(_root);
            BriarModel.Unload();
            _root = null;
            HeroPrefab = null;
            DefaultSkin = null;
            AttackTriggerPrefab = null;
            QPrefab = null;
            PassivePrefab = null;
            WPrefab = null;
            RPrefab = null;
            DestroyRAnims();
            EPrefab = null;
            foreach (DewAnimationClip c in new[] { EAnimCharge, EAnimRelease, EAnimReleaseMax }) if (c != null) Object.Destroy(c);
            EAnimCharge = EAnimRelease = EAnimReleaseMax = null;
            if (IsRegistered) BriarLog.Info("Hero_Briar unregistered.");
            IsRegistered = false;
            // Profile entries are left alone: the game's own DewProfile.Validate drops unknown heroes.
        }

        // DewResources caches GetByType results; drop entries pointing at our (soon destroyed) objects.
        private static void ClearByTypeCache()
        {
            FieldInfo f = typeof(DewResources).GetField("_byTypeCache", BindingFlags.Static | BindingFlags.NonPublic);
            if (!(f?.GetValue(null) is IDictionary cache)) return;
            HashSet<string> ourNames = new HashSet<string>(_entries.Select(e => e.name));
            List<object> stale = new List<object>();
            foreach (DictionaryEntry e in cache)
            {
                if (e.Value is Object o && (o == null || ObjectsByGuid.ContainsValue(o) || ourNames.Contains(o.name))) stale.Add(e.Key);
            }
            foreach (object k in stale) cache.Remove(k);
        }

        // ---------------------------------------------------------------- helpers

        // Unity-serialized fields (public or [SerializeField], not static/readonly/[NonSerialized]) from startType up.
        private static Dictionary<FieldInfo, object> CaptureSerializedFields(Component source, Type startType)
        {
            Dictionary<FieldInfo, object> result = new Dictionary<FieldInfo, object>();
            for (Type t = startType; t != null && typeof(Component).IsAssignableFrom(t); t = t.BaseType)
            {
                foreach (FieldInfo f in t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (f.IsStatic || f.IsInitOnly || f.IsNotSerialized) continue;
                    if (!f.IsPublic && f.GetCustomAttribute<SerializeField>() == null && f.GetCustomAttribute<SerializeReference>() == null) continue;
                    try { result[f] = f.GetValue(source); } catch { }
                }
            }
            return result;
        }

        // Other components of the clone that pointed at the old component now point at the new one.
        private static int ReplaceReferences(GameObject root, Component oldC, Component newC)
        {
            int count = 0;
            foreach (Component c in root.GetComponentsInChildren<Component>(true))
            {
                if (c == null || c == oldC || c == newC) continue;
                for (Type t = c.GetType(); t != null && typeof(Component).IsAssignableFrom(t); t = t.BaseType)
                {
                    foreach (FieldInfo f in t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (f.IsStatic || f.IsInitOnly) continue;
                        object v;
                        try { v = f.GetValue(c); } catch { continue; }
                        if (v is Object uo && uo == oldC && f.FieldType.IsAssignableFrom(newC.GetType()))
                        {
                            f.SetValue(c, newC);
                            count++;
                        }
                        else if (v is Array arr && arr.GetType().GetElementType().IsAssignableFrom(newC.GetType()))
                        {
                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (arr.GetValue(i) is Object e && e == oldC) { arr.SetValue(newC, i); count++; }
                            }
                        }
                    }
                }
            }
            return count;
        }
    }
}
