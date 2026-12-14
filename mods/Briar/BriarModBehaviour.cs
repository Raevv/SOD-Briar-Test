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
        public BriarESettings chillingScream = new BriarESettings(); // BriarModBehaviour.chillingScream.json

        public override void OnConfigChanged()
        {
            base.OnConfigChanged();
            // Co-op client: the host's values stay in use until you leave it (yours are saved, applied later).
            if (BriarNet.UsingHostSettings) { BriarLog.Info("Settings saved; the host's values stay in use while connected"); return; }
            BriarPassive.Apply(passive);
            BriarQTuning.Apply(headRush);
            BriarW.Apply(bloodFrenzy);
            BriarR.Apply(certainDeath);
            BriarE.Apply(chillingScream);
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
            BriarE.Apply(chillingScream);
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
            try { BriarE.Tick(); } // Briar gets Chilling Scream in E at the start of a run (server)
            catch (System.Exception e) { BriarLog.Error("E tick failed", e); }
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
            BriarE.Clear();
            BriarRFx.Clear();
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

        // Same owner as the shop's Jonas (RoomProps: DewPlayer.environment, no parent): neutral, hittable, his shop works.
        // Note: killing him adds the game's "no merchant" modifier to the current node (PropEnt_Merchant_Jonas).
        [ConsoleCommand("Briar: spawns Jonas the merchant 5 m in front of you (frenzy target test, host only)", "briar_jonas")]
        private void JonasCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_jonas: needs a run, as host"); return; }
            Entity prefab = DewResources.GetByShortTypeName<Entity>("PropEnt_Merchant_Jonas");
            if (prefab == null) { BriarLog.Warn("briar_jonas: PropEnt_Merchant_Jonas not found"); return; }
            Vector3 pos = Dew.GetValidAgentDestination_Closest(hero.agentPosition, hero.agentPosition + hero.transform.forward * 5f);
            Entity e = Dew.SpawnEntity(prefab, pos, Quaternion.LookRotation(-hero.transform.forward), null, DewPlayer.environment,
                NetworkedManagerBase<GameManager>.instance.ambientLevel);
            BriarLog.Info($"briar_jonas: spawned {(e != null ? e.GetType().Name : "null")} HP {(e != null ? e.maxHealth : 0):0}, " +
                          $"relation to you: {(e != null ? hero.GetRelation(e).ToString() : "-")}");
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

        // ---------------------------------------------------------------- E Chilling Scream tests
        [ConsoleCommand("Briar: E test: gives Chilling Scream in E if missing, resets its cooldown, spawns 3 targets in front (2.5/4.5/5.5 m) and 1 near a wall, then turns you toward it (host only)", "briar_e_test")]
        private void ETestCommand() => ETestCommand("Mon_Forest_Hound");

        [ConsoleCommand("Briar: E test with the given monster, e.g. briar_e_test Mon_RedGiant (host only)", "briar_e_test")]
        private void ETestCommand(string monster)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active || BriarRegistry.EPrefab == null) { BriarLog.Warn("briar_e_test: needs a run, as host (and the E registered)"); return; }
            St_Briar_E e = BriarE.EOf(hero);
            if (e == null)
            {
                e = Dew.CreateSkillTrigger(BriarRegistry.EPrefab, hero.position, 1, DewPlayer.local);
                hero.Skill.EquipSkill(HeroSkillLocation.E, e, ignoreCanReplace: true);
            }
            BriarE.ResetCooldown(e);
            Entity prefab = DewResources.GetByShortTypeName<Entity>(monster) ?? DewResources.GetByShortTypeName<Entity>("Mon_RedGiant");
            if (prefab == null) { BriarLog.Warn($"briar_e_test: no entity named {monster}"); return; }
            Entity Spawn(Vector3 pos, Vector3 face) => Dew.SpawnEntity(prefab, pos, Quaternion.LookRotation(face),
                NetworkedManagerBase<ActorManager>.instance.serverActor, DewPlayer.creep, hero.level);
            Vector3 fwd = hero.transform.forward; fwd.y = 0f; fwd.Normalize();
            foreach (float d in new[] { 2.5f, 4.5f, 5.5f }) Spawn(hero.position + fwd * d, -fwd);
            // Nearest wall (navmesh edge) within 12 m over 24 directions: a target 2 m before it, on the line from Briar.
            float best = float.MaxValue; Vector3 wallDir = Vector3.zero, wallPos = Vector3.zero;
            for (int i = 0; i < 24; i++)
            {
                Vector3 dir = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                if (UnityEngine.AI.NavMesh.Raycast(hero.agentPosition, hero.agentPosition + dir * 12f, out UnityEngine.AI.NavMeshHit hit, UnityEngine.AI.NavMesh.AllAreas)
                    && hit.distance > 3.5f && hit.distance < best) { best = hit.distance; wallDir = dir; wallPos = hit.position; }
            }
            string wall = "no wall within 12 m (move near a wall and retry)";
            if (best < float.MaxValue)
            {
                Vector3 p = wallPos - wallDir * 2f;
                Spawn(p, -wallDir);
                hero.Control.Rotate(wallDir, immediately: true);
                wall = $"wall {best:0.0} m away, target at {best - 2f:0.0} m: you now face it, cast E toward it at full charge";
            }
            BriarLog.Info($"briar_e_test: E ready ({BriarE.Describe()}); {monster} x3 in front at 2.5/4.5/5.5 m (before turning); {wall}");
        }

        [ConsoleCommand("Briar: resets the cooldown of Chilling Scream (E) (host only)", "briar_e_reset")]
        private void EResetCommand()
        {
            St_Briar_E e = BriarE.EOf(DewPlayer.local != null ? DewPlayer.local.hero : null);
            if (e == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_e_reset: no Chilling Scream (or not host)"); return; }
            BriarE.ResetCooldown(e);
            BriarLog.Info("briar_e_reset: " + BriarE.Describe());
        }

        [ConsoleCommand("Briar: gives you the Chilling Scream memory in the given slot, W or E (host only), e.g. briar_e_give E", "briar_e_give")]
        private void EGiveCommand(string slot)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active || BriarRegistry.EPrefab == null) { BriarLog.Warn("briar_e_give: needs a run, as host"); return; }
            HeroSkillLocation loc = slot != null && slot.Trim().ToUpperInvariant() == "W" ? HeroSkillLocation.W : HeroSkillLocation.E;
            St_Briar_E e = Dew.CreateSkillTrigger(BriarRegistry.EPrefab, hero.position, 1, DewPlayer.local);
            hero.Skill.EquipSkill(loc, e, ignoreCanReplace: true);
            BriarLog.Info($"briar_e_give: Chilling Scream in {loc}");
        }

        [ConsoleCommand("Briar: Chilling Scream (E) live state: level, slot, cooldown, damage, heal", "briar_e")]
        private void ECommand() => BriarLog.Info("E state: " + BriarE.Describe());

        [ConsoleCommand("Briar: plays every Chilling Scream effect and sound in front of your hero (local test, no damage)", "briar_e_fx")]
        private void EFxCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_e_fx: no hero (start a run first)"); return; }
            StartCoroutine(BriarEFx.Test(hero));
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
