using UnityEngine;

namespace HelloMod
{
    // The loader (Dew.Core/DewMod.cs) adds every non-abstract ModBehaviour subclass of our DLL
    // to an inactive container GameObject, sets `instance`, then activates the container.
    // So `mod` and `harmony` are usable from Awake().
    public class HelloModBehaviour : ModBehaviour
    {
        private const string Tag = "[HelloMod]";

        private void Awake()
        {
            Debug.Log($"{Tag} Loaded {mod.metadata.id} v{mod.metadata.modVer} ({mod.source}) from {mod.path}");

            // HelloMod changes nothing in gameplay, so it does NOT set instance.isAlteringGameplay.
            // A mod that alters server-side gameplay must do: instance.isAlteringGameplay = true;

            // Patches every [HarmonyPatch] class of this assembly (HelloMod has none yet).
            harmony.PatchAll(typeof(HelloModBehaviour).Assembly);
        }

        private void OnDestroy()
        {
            // Pass our own id: with no argument, Harmony 2.3.6 UnpatchAll() removes the patches
            // of EVERY mod (checked in 0Harmony.dll). The official template gets this wrong.
            harmony.UnpatchAll(harmony.Id);
            Debug.Log($"{Tag} Unloaded {mod.metadata.id}");
        }

        // Registered automatically by the loader (ModBehaviour.ConsoleCommandAttribute).
        // Open the console with ` (Developer Mode on) and type: hellomod
        [ConsoleCommand("HelloMod: prints a test message and the current game state", "hellomod")]
        private void HelloCommand()
        {
            bool inGame = NetworkedManagerBase<GameManager>.instance != null;
            Debug.Log($"{Tag} Hello from the console! inGame={inGame}, server={Mirror.NetworkServer.active}, client={Mirror.NetworkClient.active}");
        }
    }
}
