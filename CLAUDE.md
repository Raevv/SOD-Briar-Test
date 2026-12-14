# CLAUDE.md : projet de mod Shape of Dreams (Briar)

But : ajouter **Briar** (League of Legends) comme Traveler jouable dans *Shape of Dreams* (Unity, Lizard Smoothie, Steam App ID 2444750).
Fan project non officiel. L'utilisateur débute en C#/Unity mais maîtrise la 3D (Maya, Substance). Expliquer brièvement, avancer par petites étapes testables, répondre en français.
L'utilisateur teste en jeu lui-même : après chaque déploiement, lui dire quoi tester puis lire `Player.log` (lignes `[Briar]`).

## Reprise : état du projet (mis à jour le 2026-12-14, E, R et frénésies séparées validés en jeu)
**Fait et testé en jeu** (détail : `docs/HERO_MOD_GUIDE.md` §6) :
- Briar sélectionnable dans le lobby, partie solo OK (héros cloné de Vesper, enregistré à l'exécution).
- Attaque de base propre (normale + critique) ; **Q Head Rush** (bond, dégâts, étourdissement, -20 % armure, soin ; cloné du souvenir Chomp).
- **Vrai modèle de Briar** (`assets-source/briar.glb` → Unity/glTFast → `briar.bundle`) au shader du jeu, avec ses animations : idle, course, mort, attaques `Attack*_A+_B` fusionnées, Q `Spell1_mid+Spell1_Exit` sur 0,75 s.
- Écran de maîtrise bloqué au lancement : corrigé (`BriarRewardFix`).
- **VFX des auto-attaques** (2026-12-13) : traînée + impact de LoL, un FX par animation (`Attack1_AB`, `Attack2_AB`, critique), ×1,25, impact sur la cible ou devant Briar sans cible. Méthode : `docs/VFX_GUIDE.md`, fiches `docs/vfx/`.
- **Passif Crimson Curse** (2026-12-13, testé en jeu) : Identité `St_Briar_P` (clone vidé de *Resolve*), logique serveur dans `mods/Briar/BriarPassive.cs` (saignement, soins, soin à la mort, bonus de soins selon PV manquants), puissance selon le **niveau du passif**. Valeurs : `BriarPassiveSettings` = menu Mods → Briar → engrenage (`QuickSave/Mods/<id>/BriarModBehaviour.passive.json`). Textes : `BriarTexts` (`BriarPatches.cs`), valeurs via champs statiques `St_Briar_P::…` injectés dans `DewLocalization.buildData`. Commandes : `briar_passive`, `briar_hp <pct>`, `briar_dummy [monstre]`.
- **Q Head Rush réglable** (2026-12-13, pas encore testé en jeu) : valeurs LoL par niveau du sort dans `BriarQSettings` (`BriarQ.cs`, même menu, `headRush.json`), coût en PV, plus de soin de Chomp, texte propre. Icônes LoL (`hud/icons2d/*.dds` → `BuildIcons` dans `BriarBuild.cs` → `BriarModel.GetIcon`).
- Reste pour le passif et le Q : équilibrage (attaque totale au lieu de l'attaque bonus), VFX du passif, portée et vitesse du bond du Q en unités du jeu.
- **W Blood Frenzy / Snack Attack** (2026-12-13, testé en jeu) : **souvenir commun** (rareté Rare, dans le pool de tous les Travelers, emplacement W ou E ; choix de l'utilisateur, Briar garde la Charge de Vesper en Mouvement), `St_Briar_W` = clone de `St_C_SwiftSlash` à 3 configs ; attaques de tous les héros accrochées dans `Actor.DoBasicAttackHit` ; état = `currentConfigIndex` (SyncVar du jeu : 0 prêt, 1 frénésie, 2 Snack en attente). Code : `mods/Briar/BriarW.cs` (serveur : bond, frénésie via `Control.Attack`, zone, Snack ; client : course, maillage, blocage des saisies `ControlManager`). Valeurs : `BriarWSettings` (menu Mods → Briar, `bloodFrenzy.json`). Commandes : `briar_w_give [W|E]`, `briar_targets`, `briar_w`, `briar_w_reset`.
- Animations du W : attaques Frenzy fusionnées dans `BriarBuild.JoinedClips` (ordre vérifié par continuité des poses, la lettre A/B ne donne pas l'ordre : `Attack2/3_Frenzy` et `Crit_Frenzy` = b puis A) ; choix selon l'état du W dans `BriarAnimations` ; course `Run_Frenzya` et maillage frénésie (`Briar_Mesh_Frenzy` : `HeadFrenzy` + `FrenzyDaggers`, `HeadBase` cachée) basculés localement par `BriarW.ClientTick`.
- Reste pour le W : équilibrage ; VFX faits (2026-12-13, branche `feature/vfx-briar-w`, validés dans Unity et en jeu en solo, co-op à vérifier) : `mods/Briar/BriarWVfx.cs` (`BriarFxMessage` pour les événements serveur), traînées/impacts de frénésie dans `BriarVfx` (emplacements `Hit_<impact>` du prefab d’attaque, vitesse = vitesse d’attaque), fiches `docs/vfx/Briar_Base_{BA_Frenzy,W,Z_Frenzy}_*`.
- **Co-op** (branche `feature/briar-w-coop`, 2026-12-13, à tester avec un ami) : la poursuite forcée marche aussi pour un client (le serveur lui envoie la destination par SyncVar + `TpcSetMoveToActionState`, comme un clic sur un ennemi ; l'ancienne remarque « hôte seulement » était fausse). `mods/Briar/BriarNet.cs` : l'hôte envoie à chaque client son build (version + empreinte de `Briar.dll`, écart affiché dans le chat) et ses réglages (passif, Q, W), appliqués chez le client sans toucher à ses fichiers. Donner le mod : `tools\package.cmd` → `dist\Briar-<ver>-<date>.zip` (non versionné, contient des assets LoL), à décompresser dans `<Jeu>\Mods\`.
- **Loadout** (2026-12-13, testé en jeu, branche `feature/briar-loadout`) : Mouvement = **Flash ou Ghost** (`HeroSkill.loadoutMovement`, sélecteur natif du lobby ; clones du dodge de Vesper `St_M_Charge`) ; FX LoL du Flash (`docs/vfx/Global_SS_Flash*.md`, joués par le serveur via les emplacements `FxFlashFrom/To`). **17 étoiles** réservées à Briar (`Se_Star_Briar_<D|L|I|F>_*`, `heroType = Hero_Briar`) : objets/runes LoL comme Yone + Flexible « départ avec Blood Frenzy » et « départ avec Chilling Scream » (2026-12-14).
  - Code générique (sans dépendre des mods Workshop) : `mods/Shared/` (`SodLol`, compilé dans le mod, voir son README) : `LolSummoners.cs` (Flash/Ghost), `LolStarCatalog.cs` (valeurs, prix, textes), `LolStarLogics.cs` (effets serveur), `LolStarRuntime.cs`, `LolStarSetup.cs` (prefabs, icônes PNG, sauvegarde). Propre à Briar : `mods/Briar/BriarLoadout.cs`.
  - **Ajouter une étoile** : une entrée dans `LolStarCatalog.All` + sa classe `LolStarLogic` (`LolStarLogics.cs`) ; dans `BriarLoadout.cs`, une classe `Se_Star_Briar_<onglet>_<Clé> : BriarStarEffect` et une ligne dans `Stars` (assetId = `FirstStarAssetId` + index : **ajouter à la fin**, ne jamais renuméroter). Icône : PNG dans `mods/Briar/assets/lol_icons/` (copié des mods Workshop, non versionné).
  - Pièges : le jeu efface nos étoiles du profil au démarrage (avant le mod) → `LolStarSave` (`QuickSave/Mods/<id>/briar_stars.json`) les restaure et reprend la poussière remboursée ; l'écran lit `newStars[nom]` sans vérifier → `BriarLoadout.EnsureProfile` ; icônes teintées par l'onglet → patch `UI_StarIcon.Setup`.
  - Commandes : `briar_stars` (niveaux, Mouvement, effets actifs), `briar_stars_unlock`, `briar_stars_reset`.
  - Reste : équilibrage, FX des étoiles et de Ghost, Flash pour un client en co-op (téléportation calculée côté serveur seulement), textes FR.
- **Sons** (2026-12-13, testé en jeu, branche `feature/sfx-auto-attacks`) : `mods/Briar/BriarSfx.cs` + `briar_sfx.bundle` (`tools\build-sfx.cmd`, liste `docs/sfx/briar_sfx_clips.txt`). Auto-attaques normales/critique (souffle + impact 5 couches, sons de Vesper coupés), W (bond ; lancement + chaînes au début de la frénésie ; son de fin). Ticks du saignement infligés/soignés par `St_Briar_P` → sons de retour du jeu (`FeedbackManager`) sautés. Commandes : `briar_sfx_test`, `briar_sfx_each`, `briar_sfx_play <groupe>`, `briar_sfx_volume <groupe> <v>`. Reste : sons de la frénésie (coups, Snack), passif, R ; co-op à vérifier.
- **VFX + sons du Q** (2026-12-14, validés dans Unity et en jeu en solo, branche `feature/fx-briar-q`) : `mods/Briar/BriarQFx.cs`. Lancement : `Briar_Base_Q_Tell` au centre de la cible (envoyé par l’hôte via `BriarWVfx.Broadcast`) + son `q_cast` au début du clip `Spell1_MidExit` (`BriarSfx.OnAbilityClip`) ; impact : `Q_Tar` au sol + `Q_Chest_Tar` + son `q_impact` (`BriarSfx.FxSounds`). Effets/sons de Chomp coupés (`StripChompFx`). Générateur VFX : clé `trail: ribbon`. Animations LoL : `assets-source/briar/data/characters/briar/animations/skin0.py`. Commande : `briar_q_fx`. Co-op à vérifier.
- **E Chilling Scream** (2026-12-14, fait en autonomie, **testé et validé en jeu en solo** (fusionné dans `main` ; maintenir E pour charger, relâcher pour crier), co-op à vérifier ; rapport `docs/reports/briar_e_REPORT.md`) : `mods/Briar/BriarE.cs` (`St_Briar_E` + `Ai_Briar_E`, clones du souvenir `St_E_StygianRush`/`Ai_E_StygianRush` ; charge = `ChargingChannel` du jeu, maintenir E (`castOnButtonRelease`), cri au relâchement ; serveur : coût PV, -35 % dégâts subis, soins par tique, cri qui avance, ralentissement, projection + étourdissement contre un mur par `NavMesh.Raycast`, met fin au W), `BriarESettings` (`chillingScream.json`, synchronisé par `BriarNet`). Souvenir commun Rare (W ou E) ; Briar commence la partie avec, en E, grâce à l'**étoile Flexible « Chilling Scream Starter »** (`Se_Star_Briar_F_ChillingScream`, niveau du sort = niveau de l'étoile, comme Blood Frenzy) ou au réglage `alwaysStartWithE` (désactivé par défaut, `BriarE.Tick`). Effets/sons/animations : `mods/Briar/BriarEFx.cs` (8 fiches `docs/vfx/Briar_Base_E_*`, clips `Spell3_Windup`, `Spell3_ScreamToIdle`, `Spell3_BlastToIdle` via nos `DewAnimationClip` inscrits par GUID). `BriarFxMessage` a maintenant `speed`/`distance` (effet qui avance, `FxMover`) et `"-effet"` = arrêt ; générateur : clé `rootRotation`. assetIds E `0x42524980/81`. Commandes : `briar_e_test [monstre]`, `briar_e_reset`, `briar_e_give [W|E]`, `briar_e`, `briar_e_fx`.
- **R Certain Death** (2026-12-14, fait en autonomie, **testé et validé en jeu en solo** (fusionné dans `main` ; corrections : gemme du projectile orientée vers la cible, jets du dash arrêtés à l’arrivée, disque gris de la marque retiré), co-op à vérifier ; rapport `docs/reports/briar_r_REPORT.md`) : `mods/Briar/BriarR.cs` (`St_Briar_R` clone du Q *Death Mark* de Shell, état `currentConfigIndex` 0 prêt / 1 en cours / 2 Hématomanie ; `Ai_Briar_R` enchaîne projectile `Ai_Briar_R_Missile` → marque `Se_Briar_R_Mark` → transformation → bond → explosion + peur → Hématomanie ; réglages `BriarRSettings`, `certainDeath.json`, synchronisés par `BriarNet`), `BriarRFx.cs` (effets et sons par clip `spell4_*` ou envoyés par l'hôte), `BriarRCommands.cs` (`briar_r_test [monstre]`, `briar_r_reset`, `briar_r_fx`, `briar_r`). assetIds `0x42524990-93`.
  - **Deux états de frénésie indépendants** (2026-12-14, branche `fix/briar-frenzy-states`, **testé et validé en jeu en solo**, fusionné dans `main` ; co-op à vérifier) : **Blood Frenzy** (W, durée du W, 5 s) et **Hématomanie** (R, jusqu’à la mort de la proie, `hematomaniaMaxDuration` = 0, sécurité `idleTimeout`) ont chacun leur minuteur, leurs règles et leur fin (`BriarW` : `HeroFrenzy` { `w`, `r` }, `StartFrenzy(hero, FrenzySource, cible)`, `EndBloodFrenzy` / `EndHematomania`, `End` = les deux, utilisé par le E). La fin de l’un ne touche jamais l’autre ; le R ne remplace plus le W. Tant qu’au moins un est actif : poursuite forcée, bonus et attaques de Blood Frenzy appliqués **une seule fois** (niveau = le plus haut) ; l’Hématomanie ajoute armure 20 % AD, vitesse, vol de vie. **Snack Attack : une fois par lancement du W** (config 1 verrouillée : 0 charge + recharge = temps restant), la frénésie continue (`snackEndsFrenzy` = faux). Commande `briar_frenzy` : état en direct à l’écran + 1 ligne/s dans le log. Tout nouveau mode de frénésie = une nouvelle `FrenzySource` dans un de ces deux états, ne pas dupliquer.
  - **Projectile du R** (2026-12-14, validé en jeu) : fiche `Briar_Base_R_Mis` à `scale: 0.875` (0,70× l’ancienne taille) ; à l’impact, `FxShrinkOnStop` (`BriarVfx.cs`, sur l’effet `effectOnFly`) détache l’effet du projectile, le rétrécit à zéro en 0,2 s puis l’efface (avant, la gemme de 10 s de vie restait sur place). Réutilisable pour tout effet en vol qui doit disparaître net.
- **Pas de bouclier pour Briar** (2026-12-14, validé en jeu) : contrepartie de l’absence de régénération passive de PV dans le jeu. `mods/Briar/BriarNoShield.cs` ramène à 0 tout bouclier destiné à un `Hero_Briar`, quelle que soit la source : `Actor.ProcessShieldAmount` (chemin normal, aucun événement « bouclier reçu »), `ShieldEffect.AddAmount` (ignoré), écriture directe de `ShieldEffect.amount`. Écrit dans la description du passif. Le souvenir W porté par un autre Traveler n’est pas concerné.
- **Jonas, cible de la frénésie** (2026-12-14, validé en jeu) : le marchand (`PropEnt_Merchant_Jonas`) n’est pas un ennemi pour le jeu mais peut être frappé ; `BriarW.FindTarget` le compte comme un ennemi (le plus proche gagne), les alliés jamais. Commande `briar_jonas` : le fait apparaître à 5 m, neutre comme au shop (propriétaire `DewPlayer.environment`, en partie, hôte).
- Perf : ne jamais appeler `NetworkedManagerBase<T>.instance` à chaque image hors partie (recherche dans toute la scène) : utiliser `softInstance`. Mesure : `briar_perf`.

**Prochaines étapes, à demander à l'utilisateur avant de coder** (guide §9) :
1. **Décision W/E** (§9.1) : options 1/2/3, la 1 est recommandée (W *Blood Frenzy* sur Mouvement, E en souvenir commun). Ensuite : Identité *Crimson Curse* → R *Certain Death* → Mouvement → E.
2. **Effets visuels des sorts** (§9.2) : même chaîne que les auto-attaques (`tools/LolVfx` → fiche → `build-vfx` → `BriarVfx.cs`), un FX par animation ; d’abord la frénésie (W) une fois le W codé.
3. Petits restes (§9.3) : course latérale/arrière, icônes, textes FR/EN, co-op.

**Créer un autre personnage plus tard** : suivre la recette du guide **§8** (étapes, carte du code générique/spécifique, pièges vérifiés).

## VFX (effets visuels)
- **Toute demande de création d'effet** (« crée l'effet du Q de Briar »…) suit **`docs/VFX_GUIDE.md` §10 « CRÉER UN NOUVEL EFFET »** (checklist avec les points d'arrêt où montrer le résultat à l'utilisateur) et part de **`docs/vfx/_TEMPLATE.md`** (premier jet : `tools/LolVfx`).
- **Exemples validés** : les fiches des auto-attaques dans `docs/vfx/` (`Briar_Base_BA_Swipe_01/02/Crit_01` = traînées en maillage qui défile, `Briar_Base_Basic_Attack_Hit_01`, `Crit_Attack_Hit_01` = impacts en quads, étincelles, flipbook).
- La **fiche** (`docs/vfx/<Effet>.md`, bloc ```` ```vfx ````) est la source de vérité : on ne retouche jamais les prefabs ni la scène à la main.
- **Rien ne va dans le mod avant que l'utilisateur dise « validé »** après sa revue dans Unity (scène `Assets/Briar/VFX/VFX_Preview.unity`, guide §7.2).
- Après toute modification du générateur Unity : contrôle de non-régression par signature (guide §6.3).

## SFX (sons)
- **Toute demande de sons** (« ajoute les sons du Q »…) suit **`docs/SFX_GUIDE.md`** (section « AJOUTER LES SONS D'UN SORT ») ; table des events : `docs/sfx/briar_sound_map.md`, code : `mods/Briar/BriarSfx.cs`, bundle : `tools\build-sfx.cmd`.

## Chemins
| Quoi | Chemin |
|---|---|
| Jeu | `C:\Games\Steam\steamapps\common\Shape of Dreams` |
| DLL du jeu | `<Jeu>\Shape of Dreams_Data\Managed` (Dew.Core, Dew.Contents, Dew.UI, Dew.External, Assembly-CSharp, Mirror, 0Harmony…) |
| Mods locaux (déploiement) | `<Jeu>\Mods\<NomDuMod>` (template officiel : `<Jeu>\Mods\ModTemplate`) |
| Données brutes du jeu | `<Jeu>\RawData` (localisation `en-US/…`, paramètres JSON Overrides `!ModResources/overrides`) |
| Logs | `%USERPROFILE%\AppData\LocalLow\Lizard Smoothie\Shape of Dreams\Player.log` (+ `Player-prev.log`) |
| Configs de mods | `%USERPROFILE%\AppData\LocalLow\Lizard Smoothie\Shape of Dreams\QuickSave\Mods\<modId>\` |
| Workshop | `C:\Games\Steam\steamapps\workshop\content\2444750\` |
| Unity Hub (éditeurs) | `C:\Program Files\Unity\Hub\Editor\` (**6000.0.77f1 = version du jeu, installée** avec Windows Build Support (Mono) : `C:\Program Files\Unity\Hub\Editor\6000.0.77f1\Editor\Unity.exe` ; 6000.6.9f1 aussi présente, ne pas l'utiliser pour les bundles) |

## Versions
- Jeu : **r.1.4.2.1_s** (`<Jeu>\version.txt`, build Steam 26040602)
- Unity du jeu : **6000.0.77f1** (`Player.log` : `Initialize engine version`), URP
- Mods : `netstandard2.1`, C# 9 (`LangVersion`), Harmony 2.3.6 intégré, Mirror
- SDK .NET : **10** (épinglé par `global.json`, rollForward latestFeature ; .NET 11 aussi installé)

## Commandes
```powershell
.\tools\build.ps1                      # compile tous les mods de mods/ (Release)
.\tools\build.ps1 -Mod HelloMod -Configuration Debug
.\tools\deploy.ps1 -Mod HelloMod -Build  # compile puis copie DLL + about/ (+ assets/, overrides/) dans <Jeu>\Mods\HelloMod
.\tools\log.ps1                        # fin du Player.log filtrée (erreurs, [DewMod], [NomDuMod])
.\tools\log.ps1 -Follow                # suivi en direct ; -All sans filtre ; -Extra 'regex'
.\tools\build-assets.ps1               # Unity 6000.0.77f1 batchmode -> mods/Briar/assets/briar.bundle (projet unity/BriarAssets fermé dans l'éditeur)
.\tools\package.ps1                   # zip du mod installé pour un ami en co-op : dist\Briar-<ver>-<date>.zip (non versionné)
.\tools\build-vfx.ps1                 # Unity batchmode : fiches docs/vfx -> prefabs + scène VFX_Preview + captures + mods/Briar/assets/briar_vfx.bundle (Unity Hub ouvert pour la licence, projet fermé)
```
`briar.bundle` est un fichier généré (non versionné) : `build-assets` copie lui-même `assets-source/briar.glb` (export complet, avec `HeadFrenzy`/`FrenzyDaggers`) dans `unity/BriarAssets/Assets/LoL/` s'il a changé, puis `deploy -Mod Briar`.
Changer une durée d'animation ou un clip de sort = modifier `BriarAnimations.cs` puis `deploy -Build` (pas besoin de rebuild Unity) ; ajouter un clip ou une fusion = `BriarBuild.cs` puis `build-assets` + `deploy`.
Si PowerShell refuse les scripts (« running scripts is disabled », réglage par défaut de Windows) : utiliser les raccourcis `tools\build.cmd`, `tools\deploy.cmd`, `tools\log.cmd` (mêmes arguments, autorisation pour cet appel seulement), ou `Set-ExecutionPolicy -Scope Process Bypass` dans la fenêtre.

`GameDir` vient de `mods/Directory.Build.props` (surcharge : `-p:GameDir=...` ou variable d'env `SOD_GAME_DIR`). Les DLL du jeu sont référencées sur place (`Private=False`), jamais copiées.

## Structure
```
mods/                 mes mods (un dossier = un mod : *.csproj, *.cs, about/metadata.json, about/description.txt, assets/)
  Directory.Build.props  GameDir + réglages du template + références communes aux DLL du jeu
  HelloMod/           mod de test (log au chargement/déchargement, commande console `hellomod`)
  Briar/              le mod Briar (rôle de chaque fichier : guide §8.2)
    BriarModBehaviour.cs  entrée ; commandes console briar_status, briar_dump (skin de Vesper), briar_model (modèles en jeu + shader)
    BriarRegistry.cs      clonage CloneAs<T>, inscription DewResources/Dew._allHeroes/_allSkills, profil, désinscription
    BriarPatches.cs       patches ressources (LoadRaw/Preload), filtres Is*IncludedInGame, textes UI et sorts
    Hero_Briar.cs, BriarAttack.cs, BriarQ.cs   classes du héros, de l'attaque, du Q
    BriarModel.cs         bundle, remplacement du modèle, conversion vers le shader Dew/Dew Entity, clips de base
    BriarAnimations.cs    animations de sorts (patch ResolveAbilityClip : table Pick, durées FixedDuration)
    BriarVfx.cs           VFX : bundle briar_vfx + manifeste, API Play / AddNetworkedEffect / StripVisuals, défilement d'UV ;
                          commandes briar_fx_list, briar_fx_play <effet>, briar_fx, briar_fx_shader ; voir docs/VFX_GUIDE.md §8
    BriarRewardFix.cs, BriarDump.cs, BriarLog.cs
    assets/briar.bundle   généré par build-assets (non versionné)
unity/BriarAssets/    projet Unity 6000.0.77f1 (URP 17.0.4, glTFast 6.22.0)
    Assets/Editor/BriarBuild.cs    prefab Briar_Model + clips (BriarClips, JoinedClips) + mannequin de test -> bundle
    Assets/Editor/BriarInspect.cs  rapport d'import d'un .glb ; BriarPackages.cs : ajout de glTFast
    Assets/Editor/BriarVfxBuild.cs générateur VFX (fiches -> prefabs, scène, captures, bundle) ; BriarVfxCheck.cs : signature
    Assets/BriarVfxRuntime/        scripts de prévisualisation (défilement d'UV, relecture de la scène)
    Assets/LoL/briar.glb           copie locale du modèle (non versionné, Assets/LoL/Generated aussi)
                      (versionnés : Assets/Editor, Packages, ProjectSettings ; tout le reste est généré)
tools/                build.ps1, deploy.ps1, log.ps1, build-assets.ps1, common.ps1 (+ raccourcis .cmd)
docs/HERO_MOD_GUIDE.md  guide technique complet (À LIRE avant de toucher au héros)
docs/official/        clone de LizardSmoothie/ShapeOfDreamsModDocs (non versionné)
docs/community/       clone de 0x42697262/ShapeOfDreams-Mods ; manuel dans modding/01-11 (non versionné)
decompiled/<Assembly>/  ilspycmd des DLL du jeu (non versionné)
references/<Mod>/     mods de champions décompilés (src/), NOTES.md, ASSETS_INVENTORY.txt (non versionné)
assets-source/        fichiers LoL locaux, jamais versionnés : briar.glb ; briar/data/.../skin0.py (définitions des effets,
                      texte ritobin) ; briar/assets/.../skins/base/particles/*.png, *.scb (textures et maillages d'effets)
docs/VFX_GUIDE.md     méthode VFX complète ; docs/vfx/ : fiches d'effets, _TEMPLATE.md, README.md (index)
tools/LolVfx/         convertisseur LoL -> premier jet de fiche (dotnet run --project tools/LolVfx -- <skin0.py> <Effet>...)
```
Régénérer `decompiled/` après une mise à jour du jeu :
```powershell
ilspycmd -p -o decompiled\Dew.Core -r "<Jeu>\Shape of Dreams_Data\Managed" "<Jeu>\Shape of Dreams_Data\Managed\Dew.Core.dll"
```
(idem pour Dew.Contents, Dew.UI, Dew.External, Assembly-CSharp ; références : `references/<Mod>/src` depuis la DLL du Workshop).

## Système de mods : résumé (vérifié dans `decompiled/Dew.Core/DewMod.cs`)
- Un mod = un dossier avec `about/metadata.json` : seuls `id`, `name`, `author` (obligatoires), `modVer`, `assemblies` (jokers autorisés) sont lus. `supportedGameVer` est ignoré.
- Les DLL sont chargées depuis des octets, renommées `Nom_<ticks>` à chaque (re)chargement : l'ancienne copie reste en mémoire. `Assembly.Location` est vide : utiliser `mod.path`.
- Point d'entrée : sous-classes de `ModBehaviour` (conteneur inactif puis activé, donc `mod`/`instance` déjà valides dans `Awake`). Commandes console : `[ConsoleCommand("desc", "nom")]`.
- Harmony : propriété `harmony`. **Toujours `harmony.UnpatchAll(harmony.Id)`** dans `OnDestroy` (sans argument, ça retire les patchs de tous les mods ; le template officiel a ce bug).
- `instance.isAlteringGameplay = true` pour tout mod qui change le gameplay côté serveur (automatique si dossier `overrides/`).
- Le chargeur n'offre **aucune API de contenu** : héros, compétences, prefabs s'ajoutent par réflexion + Harmony (voir le guide §3).
- Mods activés : cross-play console désactivé ; lobby marqué « modded » si un mod ajoute des types `Actor`.

## Host-only ou contenu partagé
- **Host-only possible** : JSON Overrides, ou DLL qui ne modifie que la logique serveur, sans nouveau type réseau.
- **Tous les joueurs, même version** : tout ce qui ajoute du contenu (héros, compétences, `AbilityInstance`, prefabs réseau, modèles, VFX, messages réseau). Le client résout les objets par assetId Mirror → GUID dans `DewResources.database`. Le jeu **ne vérifie pas** que les versions des mods concordent : à implémenter dans le mod Briar.
- Gameplay = serveur (`[Server]`, `if (!isServer) return;`). Le code des mods n'est pas traité par le Mirror Weaver : pas de `[SyncVar]`/`[Command]`/`[ClientRpc]` maison ; utiliser des `NetworkMessage` avec `Writer<T>.write`/`Reader<T>.read` enregistrés à la main.

## Fichiers clés (voir le guide §7 pour la liste complète)
- Chargeur : `decompiled/Dew.Core/DewMod.cs`, `ModBehaviour.cs`
- Héros : `decompiled/Dew.Core/Hero.cs`, `HeroSkill.cs`, `Dew.cs` (`InitAllTypeReferences`), `DewResources.cs`, `DewInternal/DewResourceDatabase.cs`
- Compétences : `decompiled/Dew.Core/AbilityTrigger.cs`, `TriggerConfig.cs`, `AbilityInstance.cs`, `ScalingValue.cs`
- Exemple jeu : `decompiled/Dew.Contents/Hero_Lacerta.cs`, `Ai_R_QuickTrigger*.cs`
- Exemple mod : `references/Yone/src/YoneTravelerRegistry.cs` (`CreateAndRegisterHero`)
- Visuel / animations : `decompiled/Dew.Core/EntityModel.cs`, `EntityAnimation.cs` (`SetupModel`, `InitAnimator`, `ResolveAbilityClip`), `DewAnimationClip.cs`
- Pièges vérifiés à relire avant tout nouveau héros ou nouveau sort : guide **§8.3**

## Règles du projet
- Ne jamais modifier les fichiers du jeu, sauf le contenu de `<Jeu>\Mods\` (et seulement nos propres dossiers ; ne jamais toucher `ModTemplate` ni les `*Prototype_*.log` des autres mods).
- Aucun upload sur le Workshop.
- Ne jamais versionner ni redistribuer : fichiers ou DLL du jeu, code décompilé, assets d'autres mods, assets Riot (`assets-source/`, `unity/BriarAssets/Assets/LoL/`, `*.glb`, `*.bundle`). Avant chaque commit touchant `unity/`, vérifier qu'aucun de ces fichiers n'est indexé. Avec le modèle LoL, le mod n'est pas publiable sur le Workshop.
- Mettre à jour la feuille de route du guide (§6) et ce fichier (« Reprise ») à chaque étape validée en jeu.
- Si la doc contredit le code, faire confiance au code et le noter dans le guide.
- Ne pas gérer les identifiants de l'utilisateur (gh, Steam…).
- Commits petits et clairs ; vérifier `git status` avant de pousser.
- Préfixer les logs de chaque mod par `[NomDuMod]` pour que `tools/log.ps1` les trouve.
