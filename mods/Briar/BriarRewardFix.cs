using HarmonyLib;
using UnityEngine;

namespace BriarMod
{
    // When the game is quit during a run, the run is rewarded at the next launch on the title screen
    // (DewSave.profileMain.lastUnrewardedGameResult -> UI_PlayRewardAnnouncer). Mods are loaded while the title
    // screen is already up, so for a Briar run the announcer runs before Hero_Briar exists: UI_HeroIcon.Setup
    // throws, the coroutine dies and the mastery panel stays stuck with its placeholder content (Korean name,
    // level 14, Mist's icon). Once Briar is registered we replay the mastery part of that reward properly.
    internal static class BriarRewardFix
    {
        public static void RetryStuckMasteryReward()
        {
            foreach (UI_PlayRewardAnnouncer a in Object.FindObjectsByType<UI_PlayRewardAnnouncer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Traverse t = Traverse.Create(a).Field("_reward");
                LastGamePlayReward reward = t.GetValue<LastGamePlayReward>();
                if (reward == null || reward.heroType != BriarRegistry.HeroName) continue;
                if (a.masteryObject == null || !a.masteryObject.activeInHierarchy) continue; // not stuck

                a.StopAllCoroutines();
                // Achievements/discoveries were already shown before the crash: replay only the mastery.
                reward.unlockedAchievements.Clear();
                reward.discoveredSkills.Clear();
                reward.discoveredGems.Clear();
                reward.unlockedArtifacts.Clear();
                t.SetValue(null);
                // UI_PlayRewardAnnouncer.Update calls CheckReward every frame on the title screen: it picks this up.
                AchievementManager.lastGamePlayReward = reward;
                BriarLog.Info($"Stuck mastery reward for {reward.heroType} (+{reward.heroMasteryPoints} pts) replayed now that Briar is registered");
            }
        }
    }
}
