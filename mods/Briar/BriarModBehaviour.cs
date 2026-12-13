using System.Linq;
using UnityEngine;

namespace BriarMod
{
    // Entry point, loaded by the game's mod loader (Dew.Core/DewMod.cs).
    public class BriarModBehaviour : ModBehaviour
    {
        private void Awake()
        {
            // Adds a new networked hero: the lobby is marked "modded" and every player needs this mod.
            instance.isAlteringGameplay = true;

            BriarLog.Info($"Loading {mod.metadata.id} v{mod.metadata.modVer} from {mod.path}");
            harmony.PatchAll(typeof(BriarModBehaviour).Assembly);
            BriarModel.Load(mod.path); // assets/briar.bundle, built by tools/build-assets.ps1
            BriarVfx.Load(mod.path);   // assets/briar_vfx.bundle, built by tools/build-vfx.ps1
            BriarRegistry.ModPath = mod.path;
            BriarRegistry.CoroutineHost = this;
            StartCoroutine(BriarRegistry.RegisterWhenReady());
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            try { BriarRegistry.Verify("scene " + scene.name); }
            catch (System.Exception e) { BriarLog.Error("Self-check failed", e); }
        }

        private void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            if (BriarRegistry.CoroutineHost == this) BriarRegistry.CoroutineHost = null;
            BriarRegistry.Unregister();
            BriarVfx.Unload();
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

        [ConsoleCommand("Briar: switches the FX shader between the bundle's (URP) and the game's (Dew/Dew Particles Unlit)", "briar_fx_shader")]
        private void FxShaderCommand()
        {
            BriarVfx.SetGameShader(!BriarVfx.UsingGameShader);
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
