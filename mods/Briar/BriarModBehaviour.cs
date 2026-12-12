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
            StartCoroutine(BriarRegistry.RegisterWhenReady());
        }

        private void OnDestroy()
        {
            BriarRegistry.Unregister();
            harmony.UnpatchAll(harmony.Id); // only our patches (see HelloMod)
            BriarLog.Info("Unloaded.");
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
                          $"selected={(DewPlayer.local != null ? DewPlayer.local.selectedHeroType : "-")}");
        }
    }
}
