using System.Linq;
using UnityEngine;

namespace BriarMod
{
    // Entry point, loaded by the game's mod loader (Dew.Core/DewMod.cs).
    public partial class BriarModBehaviour : ModBehaviour
    {
        // Mod settings (Mods -> Briar -> gear): passive values. Loaded by the game before Awake,
        // saved as QuickSave/Mods/<id>/BriarModBehaviour.passive.json. Keep the field name.
        public BriarPassiveSettings passive = new BriarPassiveSettings();
        public BriarQSettings headRush = new BriarQSettings(); // BriarModBehaviour.headRush.json
        public BriarWSettings bloodFrenzy = new BriarWSettings(); // BriarModBehaviour.bloodFrenzy.json
        public BriarRSettings certainDeath = new BriarRSettings(); // BriarModBehaviour.certainDeath.json (R)

        public override void OnConfigChanged()
        {
            base.OnConfigChanged();
            // Co-op client: the host's values stay in use until you leave it (yours are saved, applied later).
            if (BriarNet.UsingHostSettings) { BriarLog.Info("Settings saved; the host's values stay in use while connected"); return; }
            BriarPassive.Apply(passive);
            BriarQTuning.Apply(headRush);
            BriarW.Apply(bloodFrenzy);
            BriarR.Apply(certainDeath);
            BriarNet.Resend(); // host: send the new values to the clients
        }

        private void Awake()
        {
            // Adds a new networked hero: the lobby is marked "modded" and every player needs this mod.
            instance.isAlteringGameplay = true;

            BriarLog.Info($"Loading {mod.metadata.id} v{mod.metadata.modVer} from {mod.path}");
            harmony.PatchAll(typeof(BriarModBehaviour).Assembly);
            BriarNet.Init(this);
            BriarPassive.Apply(passive);
            BriarQTuning.Apply(headRush);
            BriarW.Apply(bloodFrenzy);
            BriarR.Apply(certainDeath);
            BriarModel.Load(mod.path); // assets/briar.bundle, built by tools/build-assets.ps1
            BriarVfx.Load(mod.path);   // assets/briar_vfx.bundle, built by tools/build-vfx.ps1
            BriarSfx.Load(mod.path);   // assets/briar_sfx.bundle, built by tools/build-sfx.ps1
            BriarRegistry.ModPath = mod.path;
            BriarLoadout.ModPath = mod.path; // assets/lol_icons (local copy of LoL icons, never versioned)
            BriarLoadout.SavePath = System.IO.Path.Combine(Application.persistentDataPath, "QuickSave", "Mods", mod.metadata.id, "briar_stars.json");
            BriarRegistry.CoroutineHost = this;
            StartCoroutine(BriarRegistry.RegisterWhenReady());
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            try { BriarRegistry.Verify("scene " + scene.name); }
            catch (System.Exception e) { BriarLog.Error("Self-check failed", e); }
        }

        // Passive Crimson Curse (BriarPassive.cs): bleeds and hooks, server only.
        private void Update()
        {
            long t = BriarPerf.Begin();
            try { BriarNet.Tick(); BriarWVfx.Tick(); }
            catch (System.Exception e) { BriarLog.Error("Net tick failed", e); }
            try { BriarW.Tick(); }
            catch (System.Exception e) { BriarLog.Error("W tick failed", e); }
            try { BriarR.Tick(); }
            catch (System.Exception e) { BriarLog.Error("R tick failed", e); }
            try { BriarW.ClientTick(); }
            catch (System.Exception e) { BriarLog.Error("W client tick failed", e); }
            try { FrenzyHudTick(); } // briar_frenzy live view
            catch (System.Exception e) { BriarLog.Error("Frenzy live view failed", e); }
            try { BriarPassive.Tick(); }
            catch (System.Exception e) { BriarLog.Error("Passive tick failed", e); }
            try { BriarLoadout.Tick(); } // star levels backup (every 2 s, only when changed)
            catch (System.Exception e) { BriarLog.Error("Star backup failed", e); }
            BriarPerf.End(BriarPerf.Update, t);
            BriarPerf.Frame();
        }

        [ConsoleCommand("Briar: toggles the per-frame cost measure (one [Briar] Perf line every 5 s)", "briar_perf")]
        private void PerfCommand()
        {
            BriarPerf.Enabled = !BriarPerf.Enabled;
            BriarLog.Info("Perf measure " + (BriarPerf.Enabled ? "ON" : "OFF"));
        }

        private void OnDestroy()
        {
            BriarNet.Shutdown();
            BriarW.Clear();
            BriarR.Clear();
            BriarPassive.Clear();
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            if (BriarRegistry.CoroutineHost == this) BriarRegistry.CoroutineHost = null;
            BriarRegistry.Unregister();
            BriarVfx.Unload();
            BriarSfx.Unload();
            harmony.UnpatchAll(harmony.Id); // only our patches (see HelloMod)
            BriarLog.Info("Unloaded.");
        }

        [ConsoleCommand("Briar: describe a stock skin model in the log (default Skin_Vesper_Default)", "briar_dump")]
        private void DumpCommand()
        {
            BriarDump.DumpSkin(BriarRegistry.SourceSkinName);
        }

        [ConsoleCommand("Briar: live state of our model instances + the game's character shader", "briar_model")]
        private void ModelCommand()
        {
            BriarDump.DumpLiveModels();
        }

        [ConsoleCommand("Briar: plays the 3 attack FX (Attack1, Attack2, Crit) on your hero, 1.5 s apart (test)", "briar_fx")]
        private void FxCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_fx: no hero (start a run first)"); return; }
            StartCoroutine(BriarVfx.PlayAll(hero));
        }

        [ConsoleCommand("Briar: lists the effects of the VFX bundle (name, attach, animations)", "briar_fx_list")]
        private void FxListCommand()
        {
            BriarLog.Info($"{BriarVfx.Effects.Count} effect(s): " +
                          string.Join("; ", BriarVfx.Effects.Select(e => $"{e.Key} ({e.Value.attach}{(e.Value.anims.Length > 0 ? ", " + string.Join(" ", e.Value.anims) : "")})")));
        }

        [ConsoleCommand("Briar: plays one effect of the VFX bundle on your hero (test), e.g. briar_fx_play Briar_Base_Q_Tar", "briar_fx_play")]
        private void FxPlayCommand(string effect)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_fx_play: no hero (start a run first)"); return; }
            BriarVfx.PlayOnHero(hero, effect);
        }

        [ConsoleCommand("Briar: plays the Q Head Rush effects and sounds 2.5 m in front of your hero (local test)", "briar_q_fx")]
        private void QFxCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_q_fx: no hero (start a run first)"); return; }
            StartCoroutine(BriarQFx.Test(hero));
        }

        [ConsoleCommand("Briar: plays a full auto-attack sound (whoosh + 5 impact layers) 3 times on your hero (test)", "briar_sfx_test")]
        private void SfxTestCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_sfx_test: no hero (start a run first)"); return; }
            StartCoroutine(BriarSfx.TestAttack(hero));
        }

        [ConsoleCommand("Briar: plays every sound of the SFX bundle one by one on your hero, name in the log (test)", "briar_sfx_each")]
        private void SfxEachCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_sfx_each: no hero (start a run first)"); return; }
            StartCoroutine(BriarSfx.PlayEach(hero));
        }

        [ConsoleCommand("Briar: plays one sound (group = random variant, or exact clip), e.g. briar_sfx_play attack_hit_layerA", "briar_sfx_play")]
        private void SfxPlayCommand(string name)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_sfx_play: no hero (start a run first)"); return; }
            BriarSfx.PlayOn(hero, name);
        }

        [ConsoleCommand("Briar: sets a sound group's volume until reload (0-1, game default 0.45), e.g. briar_sfx_volume attack_hit 0.4", "briar_sfx_volume")]
        private void SfxVolumeCommand(string group, float volume)
        {
            BriarSfx.SetVolume(group, volume);
        }

        [ConsoleCommand("Briar: switches the FX shader between the bundle's (URP) and the game's (Dew/Dew Particles Unlit)", "briar_fx_shader")]
        private void FxShaderCommand()
        {
            BriarVfx.SetGameShader(!BriarVfx.UsingGameShader);
        }

        [ConsoleCommand("Briar: passive Crimson Curse live values + bleeding targets (stacks, time left)", "briar_passive")]
        private void PassiveCommand()
        {
            BriarLog.Info("Passive state: " + BriarPassive.Describe());
        }

        [ConsoleCommand("Briar: sets your hero's HP to X % of max (host only), e.g. briar_hp 30", "briar_hp")]
        private void HpCommand(float percent)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_hp: needs a run, as host"); return; }
            hero.Status.SetHealth(hero.maxHealth * Mathf.Clamp(percent, 1f, 100f) / 100f);
            BriarLog.Info($"briar_hp: HP {hero.currentHealth:0}/{hero.maxHealth:0}, heal amp now +{BriarPassive.HealAmpFor(hero, BriarPassive.PassiveOf(hero)) * 100f:0.0}%");
        }

        [ConsoleCommand("Briar: spawns a Mon_RedGiant 4 m in front of you as a training target (host only)", "briar_dummy")]
        private void DummyCommand() => DummyCommand("Mon_RedGiant");

        [ConsoleCommand("Briar: spawns the given monster 4 m in front of you (host only), e.g. briar_dummy Mon_RedGiant", "briar_dummy")]
        private void DummyCommand(string monster)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_dummy: needs a run, as host"); return; }
            Entity prefab = DewResources.GetByShortTypeName<Entity>(monster);
            if (prefab == null) { BriarLog.Warn($"briar_dummy: no entity named {monster}"); return; }
            Vector3 pos = hero.position + hero.transform.forward * 4f;
            Entity e = Dew.SpawnEntity(prefab, pos, Quaternion.LookRotation(-hero.transform.forward),
                NetworkedManagerBase<ActorManager>.instance.serverActor, DewPlayer.creep, hero.level);
            BriarLog.Info($"briar_dummy: spawned {(e != null ? e.GetType().Name : "null")} HP {(e != null ? e.maxHealth : 0):0}");
        }

        [ConsoleCommand("Briar: spawns 3 Mon_RedGiant at 3, 6 and 10 m around you (W targeting test, host only)", "briar_targets")]
        private void TargetsCommand() => TargetsCommand("Mon_RedGiant");

        [ConsoleCommand("Briar: spawns 3 of the given monster at 3, 6 and 10 m around you (host only)", "briar_targets")]
        private void TargetsCommand(string monster)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_targets: needs a run, as host"); return; }
            Entity prefab = DewResources.GetByShortTypeName<Entity>(monster);
            if (prefab == null) { BriarLog.Warn($"briar_targets: no entity named {monster}"); return; }
            float[] dist = { 3f, 6f, 10f };
            float[] angle = { 0f, 120f, 240f };
            for (int i = 0; i < dist.Length; i++)
            {
                Vector3 dir = Quaternion.Euler(0f, angle[i], 0f) * hero.transform.forward;
                Entity e = Dew.SpawnEntity(prefab, hero.position + dir * dist[i], Quaternion.LookRotation(-dir),
                    NetworkedManagerBase<ActorManager>.instance.serverActor, DewPlayer.creep, hero.level);
                BriarLog.Info($"briar_targets: {(e != null ? e.GetType().Name : "null")} at {dist[i]} m");
            }
        }

        [ConsoleCommand("Briar: gives you the Blood Frenzy memory in the W slot (host only)", "briar_w_give")]
        private void WGiveCommand() => WGiveCommand("W");

        [ConsoleCommand("Briar: gives you the Blood Frenzy memory in the given slot, W or E (host only), e.g. briar_w_give E", "briar_w_give")]
        private void WGiveCommand(string slot)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active || BriarRegistry.WPrefab == null) { BriarLog.Warn("briar_w_give: needs a run, as host"); return; }
            HeroSkillLocation loc = slot != null && slot.Trim().ToUpperInvariant() == "E" ? HeroSkillLocation.E : HeroSkillLocation.W;
            St_Briar_W w = Dew.CreateSkillTrigger(BriarRegistry.WPrefab, hero.position, 1, DewPlayer.local);
            hero.Skill.EquipSkill(loc, w, ignoreCanReplace: true);
            BriarLog.Info($"briar_w_give: Blood Frenzy in {loc} of {hero.GetType().Name}");
        }

        [ConsoleCommand("Briar: constellation stars: owned levels, Movement skill, active star effects (host)", "briar_stars")]
        private void StarsCommand() => BriarLog.Info("Stars: " + BriarLoadout.Describe());

        [ConsoleCommand("Briar: unlocks every Briar star at max level, for free (test)", "briar_stars_unlock")]
        private void StarsUnlockCommand() => BriarLog.Info(BriarLoadout.UnlockAll());

        [ConsoleCommand("Briar: resets Briar's stars (levels 0, removed from loadouts, stardust given back)", "briar_stars_reset")]
        private void StarsResetCommand() => BriarLog.Info(BriarLoadout.ResetAll());

        [ConsoleCommand("Briar: resets the cooldown of the Blood Frenzy memory (host only)", "briar_w_reset")]
        private void WResetCommand()
        {
            St_Briar_W w = BriarW.WOf(DewPlayer.local != null ? DewPlayer.local.hero : null);
            if (w == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_w_reset: no Blood Frenzy (or not host)"); return; }
            BriarW.ResetCooldown(w);
            BriarLog.Info("briar_w_reset: " + BriarW.Describe());
        }

        [ConsoleCommand("Briar: Blood Frenzy (W) live state: level, state, cooldown, speeds, frenzy target", "briar_w")]
        private void WCommand()
        {
            BriarLog.Info("W state: " + BriarW.Describe());
        }

        // Unblock a run: skills / essences lying on the ground that a player can't see (e.g. a modded skill missing
        // from a friend's mod build) can keep the world from being left. List them, then destroy them (host).
        [ConsoleCommand("Briar: lists the skills and essences lying on the ground (no owner)", "briar_ground")]
        private void GroundCommand() => GroundScan(false);

        [ConsoleCommand("Briar: DESTROYS every skill and essence lying on the ground (host only)", "briar_ground_clear")]
        private void GroundClearCommand() => GroundScan(true);

        private static void GroundScan(bool destroy)
        {
            if (destroy && !Mirror.NetworkServer.active) { BriarLog.Warn("briar_ground_clear: host only"); return; }
            int n = 0;
            foreach (SkillTrigger s in Object.FindObjectsOfType<SkillTrigger>())
            {
                if (s == null || s.owner != null) continue;
                n++;
                BriarLog.Info($"Ground: skill {s.GetType().Name} lvl {s.level} at {s.transform.position}{(destroy ? " -> destroyed" : "")}");
                if (destroy) s.Destroy();
            }
            foreach (Gem g in Object.FindObjectsOfType<Gem>())
            {
                if (g == null || g.owner != null) continue;
                n++;
                BriarLog.Info($"Ground: essence {g.GetType().Name} at {g.transform.position}{(destroy ? " -> destroyed" : "")}");
                if (destroy) g.Destroy();
            }
            BriarLog.Info($"Ground: {n} object(s){(destroy ? " destroyed" : "")}");
        }

        // Last resort when a run is stuck: the game's own server function that loads the next world (zone).
        [ConsoleCommand("Briar: forces the travel to the next world (ZoneManager.LoadNextZoneByContentSettings, host only)", "briar_next_zone")]
        private void NextZoneCommand()
        {
            ZoneManager zm = NetworkedManagerBase<ZoneManager>.softInstance;
            if (zm == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_next_zone: needs a run, as host"); return; }
            BriarLog.Info("briar_next_zone: loading the next world");
            zm.LoadNextZoneByContentSettings();
        }

        [ConsoleCommand("Briar: registration status", "briar_status")]
        private void StatusCommand()
        {
            bool inList = false;
            foreach (System.Type t in Dew.allHeroes) inList |= t == typeof(Hero_Briar);
            Hero byName = DewResources.GetByShortTypeName<Hero>(BriarRegistry.HeroName);
            BriarLog.Info($"registered={BriarRegistry.IsRegistered}, inAllHeroes={inList}, " +
                          $"included={Dew.IsHeroIncludedInGame(BriarRegistry.HeroName)}, prefab={(byName != null ? byName.GetType().Name : "null")}, " +
                          $"skin={(DewResources.GetByName<Skin>(BriarRegistry.SkinName) != null)}, name='{DewLocalization.GetUIValue("Hero_Briar_Name")}', " +
                          $"selected={(DewPlayer.local != null ? DewPlayer.local.selectedHeroType : "-")}, " +
                          $"attackPreset={(BriarRegistry.HeroPrefab != null ? BriarRegistry.HeroPrefab.GetComponent<EntityAbility>().attackAbilityPreset.typeName : "-")}");
            Hero live = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (live != null)
            {
                AbilityTrigger atk = live.Ability.attackAbility;
                BriarLog.Info($"in game: hero={live.GetType().Name}, attack={(atk != null ? atk.GetType().Name : "null")}, " +
                              $"configs={(atk != null ? string.Join(",", System.Array.ConvertAll(atk.configs, c => c.spawnedInstanceRef.typeName)) : "-")}, " +
                              $"Q={(live.Skill.Q != null ? live.Skill.Q.GetType().Name : "null")}, " +
                              $"Qname='{(live.Skill.Q != null ? DewLocalization.GetSkillName(live.Skill.Q, 0) : "-")}'");
            }
        }
    }
}
