# Fiches VFX de Briar

Une fiche par effet : c'est la **source de vérité**. Le générateur Unity (`unity/BriarAssets/Assets/Editor/BriarVfxBuild.cs`)
lit uniquement le bloc ```` ```vfx ```` de chaque fiche, jamais les fichiers LoL. Chaque retour validé en revue est reporté
dans la fiche (bloc de données + ligne dans « Historique des ajustements »), puis les prefabs sont régénérés.

Première version des fiches : `dotnet run --project tools/LolVfx -- assets-source/briar/data/characters/briar/skins/skin0.py <Effet>...`
(n'écrase jamais une fiche existante sans `--force`). Modèle de fiche commenté : [_TEMPLATE.md](_TEMPLATE.md) (les fichiers `_*.md` sont ignorés par le générateur).
**Méthode complète et checklist d'un nouvel effet : [../VFX_GUIDE.md](../VFX_GUIDE.md) §10.**

## FX des auto-attaques (un FX complet par animation d’attaque du mod)

Un FX = tout ce qui se joue pendant une animation : la traînée sur Briar + l’impact sur la cible.
Animations d’attaque réellement jouées par le mod (`mods/Briar/BriarAnimations.cs`) : `Attack1_AB`, `Attack2_AB`
(l’attaque du jeu n’a que 2 entrées, `Attack3_AB` n’est jamais jouée) et le critique `Crit_A`+`Crit_B`.

| FX (animation) | Traînée (sur Briar) | Impact (sur la cible) | Statut |
|---|---|---|---|
| `Attack1_AB` | [BA_Swipe_01](Briar_Base_BA_Swipe_01.md) | [Basic_Attack_Hit_01](Briar_Base_Basic_Attack_Hit_01.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Attack2_AB` | [BA_Swipe_02](Briar_Base_BA_Swipe_02.md) | [Basic_Attack_Hit_01](Briar_Base_Basic_Attack_Hit_01.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Crit` | [BA_Swipe_Crit_01](Briar_Base_BA_Swipe_Crit_01.md) | [Crit_Attack_Hit_01](Briar_Base_Crit_Attack_Hit_01.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Attack1_Frenzy` | [BA_Frenzy_Trail_01](Briar_Base_BA_Frenzy_Trail_01.md) | [BA_Frenzy_Tar_01](Briar_Base_BA_Frenzy_Tar_01.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Attack2_Frenzy` | [BA_Frenzy_Trail_02](Briar_Base_BA_Frenzy_Trail_02.md) | [BA_Frenzy_Tar_02](Briar_Base_BA_Frenzy_Tar_02.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Attack3_Frenzy` | [BA_Frenzy_Trail_03](Briar_Base_BA_Frenzy_Trail_03.md) | [BA_Frenzy_Tar_03](Briar_Base_BA_Frenzy_Tar_03.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Crit_Frenzy` | [BA_Frenzy_Trail_Crit_01](Briar_Base_BA_Frenzy_Trail_Crit_01.md) | [BA_Frenzy_Tar_Crit_01](Briar_Base_BA_Frenzy_Tar_Crit_01.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| (chaque attaque de frénésie) | lueur des dagues sur les mains : [Z_Frenzy_Daggers](Briar_Base_Z_Frenzy_Daggers.md), [Z_Frenzy_DaggersL](Briar_Base_Z_Frenzy_DaggersL.md) | — | ✅ validé dans Unity et en jeu (2026-12-13) |
| `W_Cast` (lancement de Blood Frenzy) | [W_Frenzy_Activate](Briar_Base_W_Frenzy_Activate.md), [Z_Frenzy_Daggers_Spawn](Briar_Base_Z_Frenzy_Daggers_Spawn.md) | — | ✅ validé dans Unity et en jeu (2026-12-13) |
| `W_Zone` (zone de chaque attaque de frénésie) | — | au sol : [W_Frenzy_AoE](Briar_Base_W_Frenzy_AoE.md) + [W_Frenzy_AoE_ChildParticle](Briar_Base_W_Frenzy_AoE_ChildParticle.md) ; ennemis secondaires : [W_AoE_Tar](Briar_Base_W_AoE_Tar.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `W_Snack` (Snack Attack) | — | [W_Bite_Tar](Briar_Base_W_Bite_Tar.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
| `Spell1_MidExit` (Q Head Rush) | — | lancement : [Q_Tell](Briar_Base_Q_Tell.md) (centre de la cible) ; impact : [Q_Tar](Briar_Base_Q_Tar.md) (au sol) + [Q_Chest_Tar](Briar_Base_Q_Chest_Tar.md) | ✅ validé dans Unity et en jeu (2026-12-14) |
| `E_Charge` (charge du E Chilling Scream) | [E_Charge_Up](Briar_Base_E_Charge_Up.md) (corps + marques au sol), [E_Mouth_Charge](Briar_Base_E_Mouth_Charge.md) (bouche), pleine charge : [E_Ready_Flash](Briar_Base_E_Ready_Flash.md) | — | 🎮 à tester (2026-12-14, captures contrôlées par Claude, revue Unity à faire) |
| `E_Release` / `E_ReleaseMax` (cri) | [E_Charge_Release](Briar_Base_E_Charge_Release.md) + projectile qui avance : [E_mis](Briar_Base_E_mis.md) (partiel) ou [E_Mis_Max](Briar_Base_E_Mis_Max.md) (pleine charge) | — | 🎮 à tester (2026-12-14) |
| `E_Hit` / `E_Wall` | — | chaque ennemi : [E_Mis_Tar](Briar_Base_E_Mis_Tar.md) ; contre un mur : [E_Mis_Collision_Tar](Briar_Base_E_Mis_Collision_Tar.md) | 🎮 à tester (2026-12-14) |
| `Spell4_Cast` (R : coup de pied) | [R_cas](Briar_Base_R_cas.md), [R_Cas_GemShine](Briar_Base_R_Cas_GemShine.md), [R_Cas_Mis](Briar_Base_R_Cas_Mis.md) | — | 🔧 généré et contrôlé sur captures (2026-12-14) ; revue Unity et jeu à faire |
| `R_Missile` (R : vol de l'hémolithe) | [R_Mis](Briar_Base_R_Mis.md) (sur le projectile) | fin de course : [R_Mis_Expire](Briar_Base_R_Mis_Expire.md) | 🔧 idem |
| `R_Hit` (R : le projectile touche) | — | [R_Mis_Tar](Briar_Base_R_Mis_Tar.md), [R_warning](Briar_Base_R_warning.md), [R_Global_Warning](Briar_Base_R_Global_Warning.md) | 🔧 idem |
| `Spell4_Transform` (R : transformation) | [R_Cas_Ignition](Briar_Base_R_Cas_Ignition.md), [R_Cas_Jets](Briar_Base_R_Cas_Jets.md), [R_EyeGlow](Briar_Base_R_EyeGlow.md) | — | 🔧 idem |
| `Spell4_Dash` (R : bond) | [R_Cas_BackJets_BlastOff](Briar_Base_R_Cas_BackJets_BlastOff.md), [R_BackJets](Briar_Base_R_BackJets.md), [R_BackJets_ChildParticle](Briar_Base_R_BackJets_ChildParticle.md) | — | 🔧 idem |
| `R_Land` (R : arrivée) | — | [R_AoE](Briar_Base_R_AoE.md) (au sol), [R_tar](Briar_Base_R_tar.md) | 🔧 idem |
| `R_Mark` (R : Hématomanie) | — | [R_Berserk_Target](Briar_Base_R_Berserk_Target.md) en boucle sur la proie | 🔧 idem |

Le champ `anims` de chaque fiche dit à quelle(s) animation(s) l’effet appartient. Si le mod joue un jour une
autre animation d’attaque, on ajoute sa fiche (`tools/LolVfx`, ex. `BA_Swipe_03`) et le FX correspondant.
Plus tard : FX de la frénésie (W) et un FX par sort, sur le même principe.

## Format du bloc `vfx` (unités Unity : mètres, secondes, degrés)

En-tête : `effect` (nom du prefab), `attach` (`caster` = sur Briar, `target` = sur la cible), `anims` (animations du mod liées), `scale` (facteur global de taille).
Puis un bloc `emitter: <nom>` par émetteur (= un Particle System) :

| Clé | Sens |
|---|---|
| `attach` (en-tête) | `caster` (sur Briar), `target` (centre de la cible, tourné vers Briar), `targetGround` (au sol sous la cible), `bone <Os>` (sur un os du modèle, ex. `bone R_Hand`) |
| `speed` (en-tête) | effet joué N fois plus vite, proportions LoL gardées (ex. traînées de frénésie : `speed: 3`) |
| `rootRotation` (en-tête) | rotation `x y z` (°) d'un pivot sous lequel sont rangés les émetteurs (repère des missiles LoL : `90 0 0`) ; absente = aucun pivot |
| `shape` | `quad` (carré face caméra), `stretched` (étiré selon la vitesse), `mesh <fichier .scb>` |
| `texture`, `blend` | PNG (sans extension) ; `alpha` ou `additive` |
| `order` | ordre de dessin (plus grand = dessiné par-dessus) |
| `emitterDuration`, `delay`, `burst` / `rate`, `countRandom` | durée de l'émetteur ; retard avant la 1re particule (s) ; nombre de particules d'un coup / par seconde ; multiplicateur aléatoire |
| `lifetime`, `lifetimeRandom`, `linger` | vie d'une particule (s) ; multiplicateur aléatoire ; temps de maintien LoL (info) |
| `size`, `sizeRandom`, `sizeCurve` | taille (m ; multiplicateur pour un maillage) ; aléa par axe ; courbe `t=x y z` sur la vie (0 → 1) |
| `color`, `colorRandom`, `colorCurve` | couleur de départ `r g b a` ; aléa ; courbe `t=r g b a` multipliée à la couleur de départ |
| `facing`, `rotation`, `rotationRandom`, `spin` | `camera` / `velocity` / `local` ; rotation de départ (°) ; aléa ; rotation (°/s) |
| `velocity`, `velocityRandom`, `drag`, `acceleration`, `offset`, `spawn` | vitesse (m/s), freinage, accélération, décalage, forme d'émission (`sphere r [radial]`, `cylinder r [radial]`) |
| `flipbook` | `colonnes lignes frames=n [random]` |
| `trail` | `ribbon` : les particules sont reliées en un ruban (module Trails de Unity ; LoL `VfxPrimitiveArbitraryTrail`) ; largeur = `size` X, pas de défilement d'UV ni de flipbook sur le ruban |
| `uvOffset`, `uvScroll`, `uvScale`, `flipV`, `wrap` | décalage d'UV de départ, défilement (courbe `t=u v`, en UV/s), répétition, retournement, `clamp` |
| `doubleSided` | visible des deux côtés |
| `erosion`, `textureMult` | effets LoL non gérés tels quels : approchés (voir chaque fiche) |
| `# TODO …` | ligne de commentaire écrite par LolVfx pour un cas non géré (primitive trail/ray, décalque au sol, `texDiv` < 1) : à traiter avant la revue |

Correspondance complète LoL → fiche → Unity : [../VFX_GUIDE.md](../VFX_GUIDE.md) §4. Une clé inconnue du générateur produit un avertissement `unknown key` au build.

## FX des sorts d'invocateur (code partagé `mods/Shared`, Flash de Briar)

Source : JSON des mods Workshop de richie (`stars_lol_vfx.json`), lu par `tools/LolVfx` (`JsonSource.cs`) :
`dotnet run --project tools/LolVfx -- <…>/assets/star_vfx/stars_lol_vfx.json <Effet> --textures assets-source/lol_global/particles`.

| FX | Départ | Arrivée | Statut |
|---|---|---|---|
| Flash | [Global_SS_Flash](Global_SS_Flash.md) | [Global_SS_Flash_02](Global_SS_Flash_02.md) | ✅ validé dans Unity et en jeu (2026-12-13) |
