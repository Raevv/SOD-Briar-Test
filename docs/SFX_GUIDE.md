# Guide SFX : sons LoL dans le mod Briar

Méthode validée sur les auto-attaques de Briar (2026-12-13, branche `feature/sfx-auto-attacks`). Code : `mods/Briar/BriarSfx.cs`. Table des sons : `docs/sfx/briar_sound_map.md`.

## 1. Système audio du jeu (vérifié dans `decompiled/Dew.Core`)
- Audio **Unity de base** (pas de FMOD ni de Wwise). `DewAudioSource` (`IEffectComponent`) est placé dans un objet d'effet et joue un `DewAudioClip` (ScriptableObject : `clips[]` tirés au hasard, `volume` (0,45 par défaut), hauteur aléatoire optionnelle) ou un `rawClip`.
- `DewAudioManager` (pool de 64 `AudioSource`) joue le son. `AudioManager.SetupAudioSource` choisit le **groupe de mixage** selon `AudioType` (`GameSelf`, `GameOtherPlayers`, `GameOthers`, `GameBoss`…) : le volume « Effets sonores » des options s'applique tout seul. 3D : `space = Normal`, atténuation `rolloff = Default`.
- `DewEffect` appelle `SetOwnerContext` avant de jouer (le son est rangé dans « moi / autres joueurs / autres / boss »). Pour un son joué par le mod, `BriarSfx.ContextOf` refait la même règle.
- **Co-op** : un `DewAudioSource` placé dans un objet d'effet que le serveur joue (`fxHitMain`, `startEffect`…) est rejoué chez chaque client par le jeu. Un son joué depuis du code exécuté sur toutes les machines (RPC d'animation, `OnCreate` d'une instance) est aussi entendu par tous.
- Couper un son du jeu : `DewAudioSource.enabled = false` (`Play` ne fait rien quand il est désactivé).
- Les mods de champions de `references/` (Ezreal, Nasus) ont leur propre code audio ; le système du jeu suffit.

## 2. Identifier les sons
- Extraction : bnk tool de LtMAO → `assets-source/sfx/sounds/<ID event>/<ID conteneur>/<ID son>.wem` + un `.wav` déjà converti à côté (PCM 16 bits mono 44,1 kHz : aucun outil de conversion nécessaire).
- Noms des events : chaînes `Play_*`/`Stop_*` de `assets-source/briar/data/characters/briar/skins/skin0.py` (bloc `Briar_Base_SFX` → `events`).
- **ID = FNV-1 32 bits du nom en minuscules** : `h = 2166136261; pour chaque octet : h *= 16777619; h ^= octet` (FNV-1, pas FNV-1a). Pas de Python sur la machine : PowerShell + `Add-Type` C# (`unchecked`, `uint`).
- Lecture de la structure : un dossier conteneur = un conteneur aléatoire Wwise (on tire une variante). Plusieurs conteneurs sous un même event = **couches jouées ensemble** (validé à l'oreille pour l'impact : 5 couches). Un même son peut apparaître sous plusieurs events : ce sont les mêmes fichiers.
- Moment : sans le `.bin` des animations, on suit la convention LoL : `OnCast` = début du sort/de l'attaque, `OnHit` = impact, `OnBuffActivate`/`Deactivate` = début/fin de l'effet. Les events `Play_vo_*` (voix) et `Stop_*` n'ont pas de dossier SFX.
- Écoute : copier les `.wav` avec des noms lisibles dans `assets-source/briar/sounds/review/` (non versionné), plus un mélange des couches pour juger.

## 3. Bundle (Unity)
- Liste versionnée : `docs/sfx/briar_sfx_clips.txt`, une ligne `<groupe>_varN|<ID event>/<ID conteneur>/<ID son>.wav`. Le mod regroupe les variantes par `<groupe>`.
- `tools\build-sfx.cmd` (projet Unity fermé) : `BriarSfxBuild.BatchBuild` copie les `.wav` dans `Assets/LoL/Sounds/` (ignoré par git), règle l'import (mono, `DecompressOnLoad`, Vorbis 0,7, préchargé) et construit `mods/Briar/assets/briar_sfx.bundle` (non versionné). Puis `tools\deploy.cmd -Mod Briar -Build`.

## 4. Branchement dans le code (`BriarSfx`)
- `Load` crée un `DewAudioClip` par groupe (volume dans `DefaultVolume`).
- **Son réseau sur un effet du jeu** : `AddSound(objetEffet, groupe)` au moment de l'enregistrement (`BriarRegistry`) ; le jeu le joue quand il joue l'effet.
- **Son local sur toutes les machines** : `PlayOn(entité, groupe, délai)` ; l'objet suit l'entité et est détruit après le son (le détruire coupe le son).
- Timing des attaques : `MeleeAttackInstance.OnCreate` (et donc `startEffect`) a lieu **au moment du coup**, pas au début du geste. Le début du geste = RPC d'animation `RpcPlayAbilityAnimation` (patch `RecordAbilityClip` dans `BriarVfx.cs` → `BriarSfx.OnAbilityClip(anim, nomDuClip)`).
- Tests console : `briar_sfx_test` (attaque complète ×3), `briar_sfx_each` (chaque son, nom dans le log), `briar_sfx_play <groupe|clip>`, `briar_sfx_volume <groupe|attack_hit> <0-1>` (jusqu'au rechargement).

## 5. Pièges rencontrés
- Les sons n'étaient pas là où on les attendait (`assets-source/sfx/sounds/`), et l'`animations/skin0.bin` n'était pas extrait : vérifier les chemins avant tout.
- Les emplacements d'impact de la frénésie sont **copiés** de `fxHitMain` (`BriarVfx.AddFrenzyHitSlots`) : l'ordre compte. `WireAttack` passe après, donc la frénésie garde le son d'impact de Vesper tant qu'elle n'a pas les siens.
- `rawClip` ignore `DewAudioClip.volume` : `PlayOn` reporte le volume du groupe dans `volumeMultiplier`.
- **Sons de retour du jeu** (`FeedbackManager` : `dealDmg`, `dealDmgCrit`, `dealDmgDot`, `healNormal`…) : joués chez le joueur local pour **chaque** dégât et soin qu'il inflige. Un effet à ticks rapides (saignement du passif) en remplit le mix. Solution : infliger et soigner les ticks avec l'acteur de la compétence (`St_Briar_P`) et sauter ces sons par un patch (`Patch_FeedbackManager_SkipBleedTicks`, dans `BriarSfx.cs`).
- Les scripts `.ps1` avec accents doivent être en UTF-8 **avec BOM** (Windows PowerShell 5.1).
- Les sons d’un sort ne sont pas forcément dans l’animation : `animations/skin0.py` (événements `SoundEventData` avec leur image) ne contient aucun son du Q ; ils viennent du script du sort (`OnCast`) ou d’un effet (`soundPersistentDefault` d’un `VfxSystemDefinitionData`). Un son de lancement se branche alors sur le début du clip (`OnAbilityClip`), un son d’effet sur l’effet (`FxSounds`).
- Ne jamais versionner les `.wav`/`.wem`, `Assets/LoL/` ni les `.bundle` (assets Riot).
- Vérifier les `.wav` avant le bundle (2026-12-14, E) : existence, taille, durée = (taille - 44) / octets par seconde (en-tête, octet 28), voies (octet 22), pic d'amplitude. Sans Python : `perl` (fourni avec Git Bash). Les versions `_self` de LoL sont en **stéréo** (l'import Unity les passe en mono).
- Un même effet avec des sons différents (ex. impact normal / pleine charge du E) : nom d'effet suivi d'une étiquette, `Briar_Base_E_Mis_Tar#max` ; `BriarWVfx` ne joue que la partie avant `#`, `BriarSfx.FxSounds` lit le nom complet.
- Sons « joueur / autres » de LoL (`_self` / `_other`) : écrire le groupe avec `_*` dans `FxSounds` ; `BriarSfx.OnFx` choisit `_self` si l'entité appartient au joueur local.
- Un son de début de sort qui dure plus longtemps que la charge (`e_cast`, 3,56 s) n'est pas coupé quand la charge s'arrête plus tôt (LoL n'a pas d'événement `Stop_` pour lui).

## AJOUTER LES SONS D'UN SORT
1. Trouver ses events dans `skin0.py` et leurs dossiers dans `docs/sfx/briar_sound_map.md` (sinon recalculer le FNV-1, §2).
2. Pour chaque event : moment (`OnCast`, `OnHit`, buff…), couches (conteneurs) et variantes.
3. Copier les `.wav` dans `assets-source/briar/sounds/review/` avec des noms lisibles ; **faire valider à l'écoute** avant d'intégrer.
4. Ajouter les lignes `<groupe>_varN|…` dans `docs/sfx/briar_sfx_clips.txt`, puis `tools\build-sfx.cmd` (projet Unity fermé).
5. Dans `BriarSfx` : nom du groupe + volume dans `DefaultVolume`.
6. Brancher : effet joué par le serveur → `AddSound` dans l'objet d'effet (à l'enregistrement) ; moment local connu de toutes les machines (RPC d'animation, `OnCreate`) → `PlayOn`. Couper les sons hérités du sort cloné (`enabled = false`) et les noter dans le log.
7. `tools\deploy.cmd -Mod Briar -Build` (zéro erreur), test en jeu (timing, volume avec le curseur des options, variantes, co-op), puis `tools\log.cmd` (lignes `[Briar] SFX`).
8. Mettre à jour `docs/sfx/briar_sound_map.md` (partie « utilisés par le mod ») et ce guide si un nouveau piège apparaît.
