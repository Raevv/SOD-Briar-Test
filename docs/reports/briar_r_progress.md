# Suivi : R de Briar, Certain Death (travail autonome du 2026-12-14)

Relire ce fichier en cas de perte de contexte. Branche : `feature/briar-r` (créée depuis `main` 602a4d0, qui contient le W ; arbre propre, aucun stash).
**Interrompu par la limite d'utilisation. État : WIP, NE COMPILE PAS ENCORE. Rien n'a été déployé** (le jeu a toujours l'ancienne version du mod).

## Fait
- Branche créée et poussée ; texte exact du R relevé (`docs/spells/briar_r_lol.md`).
- Sort de Shell = **Death Mark** (`St_Q_DeathMark`, `Ai_Q_DeathMark_Projectile`, `Se_Q_DeathMark_Marked`).
- 17 fiches VFX `docs/vfx/Briar_Base_R_*.md` (Berserk_Target_Detailed écarté), générées 2 fois, captures contrôlées :
  distorsions LoL (carrés blancs) retirées, `R_AoE` à l'échelle 0.6, décalques de `R_cas` posés au sol (correction pas encore régénérée).
- `mods/Briar/BriarW.cs` : frénésie généralisée (`FrenzySource`, `BriarW.StartFrenzy`, W lancé pendant l'Hématomanie, vol de vie, cible prioritaire).
- `mods/Briar/BriarR.cs` : `St_Briar_R`, `Ai_Briar_R`, `Ai_Briar_R_Missile`, `Se_Briar_R_Mark`, `BriarRSettings`, `BriarR` (Hématomanie, peur),
  `BriarRegistry.CreateR` (partial), textes `BriarTexts` (partial).
- Branchements faits : `BriarRegistry` (R sur loadoutR, listes, profil, NameOnly, Verify, Unregister), `BriarPatches` (EnsureRText, RKey),
  `BriarAnimations` (clips briar_r_*, AnimModeOf), `BriarSfx` (OnFrenzyChange isR, FxSounds R, hook clip), `BriarVfx` (hook clip), csproj (AIModule).

## Reste (dans l'ordre)
1. Écrire `mods/Briar/BriarRFx.cs` : constantes `Missile`, `MissileTar`, `Tar`, `FrenzyStart`, `FrenzyEnd` ; `OnAbilityClip` (VFX par clip :
   kick → R_cas, R_Cas_GemShine, R_Cas_Mis ; transform → R_Cas_Ignition, R_Cas_Jets, R_EyeGlow ; dash_enter → R_Cas_BackJets_BlastOff, R_BackJets(+ChildParticle)),
   `OnAbilityClipSound` (r_cast, r_missile_cast/launch, r_warning_a/b, r_cast2_a/b, r_oml2), `OnMissileHit` (Broadcast R_Mis_Tar, R_warning, R_Global_Warning),
   `OnLand` (Broadcast R_AoE au sol, R_tar), `OnMissileExpire` (Broadcast R_Mis_Expire), `PlayMark` (Berserk_Target en boucle, détruit par Se_Briar_R_Mark).
2. `BriarModBehaviour` : champ `certainDeath` (BriarRSettings), `BriarR.Apply` (Awake + OnConfigChanged), `BriarR.Tick()` dans Update, `BriarR.Clear()` dans OnDestroy ;
   commandes `briar_r_test` (cooldown remis + cibles à 5/15/30 m), `briar_r_reset`, `briar_r`.
3. `BriarNet` : champ `r` dans `BriarSyncMessage` (comme le E).
4. `BriarBuild.cs` : clips `Spell4_Cast_torun0`, `spell4_dash_enter`, `spell4_dash_exit` ; `build-assets`.
5. Sons : groupes dans `docs/sfx/briar_sfx_clips.txt` (IDs dans `docs/sfx/briar_sound_map.md`, events BriarR*), `build-sfx`.
6. `dotnet build` sans erreur, build-vfx, deploy ; docs (guides, CLAUDE.md), rapport `briar_r_REPORT.md`.
7. Branche locale `test/briar-e-r` (= feature/briar-r + merge feature/briar-e) : conflits attendus dans BriarRegistry/BriarNet/BriarSfx/BriarModBehaviour/csproj
   (garder les deux ; supprimer le doublon `NameOnly`), build, deploy, test de chargement.
