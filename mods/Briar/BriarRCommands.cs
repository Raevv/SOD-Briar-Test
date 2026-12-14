// Console commands of the R Certain Death (touche `, Developer Mode). Same class as BriarModBehaviour (partial).
using UnityEngine;

namespace BriarMod
{
    public partial class BriarModBehaviour
    {
        [ConsoleCommand("Briar: R Certain Death test: R ready + 3 Mon_RedGiant straight ahead at 6, 15 and 30 m (host only)", "briar_r_test")]
        private void RTestCommand() => RTestCommand("Mon_RedGiant");

        [ConsoleCommand("Briar: R Certain Death test with the given monster, e.g. briar_r_test Mon_RedGiant (host only)", "briar_r_test")]
        private void RTestCommand(string monster)
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_r_test: needs a run, as host"); return; }
            BriarR.ResetCooldown(BriarR.ROf(hero));
            Entity prefab = DewResources.GetByShortTypeName<Entity>(monster);
            if (prefab == null) { BriarLog.Warn($"briar_r_test: no entity named {monster}"); return; }
            float[] dist = { 6f, 15f, 30f };
            float[] side = { 0f, 2.5f, -2.5f }; // slightly off the line: the missile stops at the first one
            Vector3 fwd = hero.transform.forward, right = hero.transform.right;
            for (int i = 0; i < dist.Length; i++)
            {
                Vector3 pos = Dew.GetValidAgentDestination_Closest(hero.agentPosition, hero.position + fwd * dist[i] + right * side[i]);
                Entity e = Dew.SpawnEntity(prefab, pos, Quaternion.LookRotation(-fwd), NetworkedManagerBase<ActorManager>.instance.serverActor, DewPlayer.creep, hero.level);
                BriarLog.Info($"briar_r_test: {(e != null ? e.GetType().Name : "null")} at {Vector3.Distance(hero.position, pos):0.#} m");
            }
            BriarLog.Info("briar_r_test: " + BriarR.Describe());
        }

        [ConsoleCommand("Briar: resets the cooldown of Certain Death (R) (host only)", "briar_r_reset")]
        private void RResetCommand()
        {
            St_Briar_R r = BriarR.ROf(DewPlayer.local != null ? DewPlayer.local.hero : null);
            if (r == null || !Mirror.NetworkServer.active) { BriarLog.Warn("briar_r_reset: no Certain Death (or not host)"); return; }
            BriarR.ResetCooldown(r);
            BriarLog.Info("briar_r_reset: " + BriarR.Describe());
        }

        [ConsoleCommand("Briar: Certain Death (R) live state: level, state, cooldown, frenzy, mark", "briar_r")]
        private void RCommand() => BriarLog.Info("R state: " + BriarR.Describe());

        [ConsoleCommand("Briar: plays every R Certain Death effect and sound in front of you (local test, no damage)", "briar_r_fx")]
        private void RFxCommand()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero == null) { BriarLog.Warn("briar_r_fx: no hero (start a run first)"); return; }
            StartCoroutine(BriarRFx.Test(hero));
        }
    }
}
