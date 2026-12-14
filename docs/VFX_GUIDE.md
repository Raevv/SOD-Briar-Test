# Guide VFX : recréer les effets de LoL dans Shape of Dreams

Guide de référence pour **créer un nouvel effet visuel** (sort, attaque, buff…) pour un héros moddé, écrit pour une session
qui n'a jamais vu ce travail. Méthode validée de bout en bout avec les effets des auto-attaques de Briar (2026-12-13,
jeu r.1.4.2.1_s, Unity 6000.0.77f1, URP 17.0.4).

Légende : ✅ vérifié (code, fichiers ou test en jeu) · 🔶 déduction solide · ❓ non vérifié.

**Pour une nouvelle demande d'effet, aller directement au §10 « CRÉER UN NOUVEL EFFET ».**
Exemples complets : les 5 fiches de `docs/vfx/` (traînées `BA_Swipe_*` = maillages qui défilent, impacts `*_Hit_01` = quads, étincelles, flipbook).

---

## 0. Vue d'ensemble

```
assets-source/briar/ (LoL, local)          docs/vfx/<Effet>.md (fiche, versionnée)          Unity (unity/BriarAssets)                    Jeu
skin0.py  ──tools/LolVfx──►  1er jet de fiche  ──retouches + revue──►  bloc ```vfx```  ──BriarVfxBuild──►  prefabs + scène + captures
*.png / *.scb ─────────────────────────────────────────────────────────────────────────────►  textures, maillages
                                                                                     └──BuildBundle──► mods/Briar/assets/briar_vfx.bundle ──deploy──► BriarVfx.cs (mod)
```

- La **fiche** (`docs/vfx/<Effet>.md`) est la **source de vérité** de chaque effet. Le générateur Unity ne lit **que** son bloc ```` ```vfx ````, jamais les fichiers LoL.
- Aucun asset LoL n'est versionné : `assets-source/`, `unity/BriarAssets/Assets/Briar/` (textures copiées, prefabs, scène), `docs/vfx/previews/` (captures) et `*.bundle` sont dans `.gitignore`. Seuls les fiches, les scripts et la doc partent sur GitHub.

---

## 1. Comment Shape of Dreams gère les VFX

| Question | Réponse |
|---|---|
| Technologie | **Particle System (Shuriken)** ✅. VFX Graph existe dans le jeu mais est marginal. On ne fait que des Particle Systems. |
| Pipeline | **URP 17.0.4**, Unity **6000.0.77f1** ✅ (projet `unity/BriarAssets`, le même que pour le modèle). |
| Shader de particules du jeu | `Dew/Dew Particles Unlit` (+ variante `... Unlit Front`) : **copie** du shader URP *Particles/Unlit* (mêmes propriétés et mots-clés) ✅. |
| Shader de nos effets | **URP `Universal Render Pipeline/Particles/Unlit`**, fourni par le bundle. **S'affiche correctement en jeu** ✅ (testé 2026-12-13). ⚠️ C'est l'inverse des corps : un matériau URP *Lit* d'un bundle n'affiche que son ombre (guide héros §8.3). Secours : la commande `briar_fx_shader` bascule tous nos matériaux sur `Dew/Dew Particles Unlit`. |
| Échelle | 1 unité Unity = 1 m. **1 unité LoL = 0,01 m** ✅ (le modèle `briar.glb` est le maillage LoL ÷ 100, 1,60 m). Les effets sont ensuite agrandis ×1,25 pour la lisibilité en jeu (`scale` des fiches, choisi en jeu). |
| Repère | LoL est en main gauche : **X inversé** par rapport à Unity ✅ (positions, vitesses, maillages ; les rotations Y et Z changent de signe). |
| Qui joue l'effet | **Chaque machine en local** ✅. Le serveur n'envoie qu'un petit message « joue l'enfant n° X de tel objet réseau » ; les particules ne sont jamais synchronisées (§1.2). |

### 1.1 Un effet du jeu = un GameObject enfant d'un prefab ✅
Les effets du jeu ne sont pas des assets séparés : ce sont des **enfants désactivés** du prefab qui les joue (`AbilityInstance`, projectile, héros…), référencés par des champs `GameObject` :
- `AbilityInstance.startEffect`, `startEffectNoStop`, `endEffect` (`decompiled/Dew.Core/AbilityInstance.cs` l.53-57) ;
- `MeleeAttackInstance.fxHitMain`, `fxHitSub` (`decompiled/Dew.Core/MeleeAttackInstance.cs` l.19-21) ;
- champs propres à chaque sort (ex. `Ai_R_Chomp.chompHitEffect`, `chompCasterEffect`, recopiés dans notre `Ai_Briar_Q`).

Moteur : `DewEffect` (`decompiled/Dew.Core/DewEffect.cs`) :
- `Play(go, …)` joue l'objet sur place ; `PlayNew(go, …)` joue une copie prise dans un pool ;
- variantes `(…, Entity attach)` : l'effet suit une entité **via les composants `IAttachableToEntity`**, surtout `FxAttachToEntity` (`position` : `Base, Center, Above, Head, LeftHand, RightHand, …` ; `rotation`) ;
- à la première lecture, le jeu « cuit » un plan de lecture et réduit le nombre de particules selon la qualité graphique (`BakeQualityScaling`).

### 1.2 Réseau ✅
- `FxPlay(go)` dans une `AbilityInstance` : **local**. L'instance est un objet réseau créé par le serveur puis répliqué : son `OnCreate` tourne aussi sur chaque client, qui joue donc `startEffect` lui-même.
- `FxPlayNetworked(go, entity)` (ex. `fxHitMain`, appelé par le serveur à l'impact) → message `PlayAttachedEffectMessage { parent, pathId, entity }` → chaque client retrouve l'enfant par **son chemin dans le prefab** et le joue.
- **Conséquence** : un effet placé **à l'intérieur** d'un emplacement d'effet d'un prefab que tous les joueurs ont à l'identique est synchronisé gratuitement. C'est le cas de nos clones (le mod enregistre Briar à l'identique chez chaque joueur qui a la même version).

---

## 2. Les fichiers et outils

| Quoi | Où | Versionné |
|---|---|---|
| Définitions LoL des effets (ritobin, texte) | `assets-source/briar/data/characters/briar/skins/skin0.py` (60 000 lignes, `VfxSystemDefinitionData`) | non |
| Textures (`.png`, converties du `.tex`) et maillages (`.scb`) | `assets-source/briar/assets/characters/briar/skins/base/particles/` (186 png, 208 scb, dont des textures d'autres champions : `aatrox_…`, `akali_…`) | non |
| Convertisseur LoL → 1er jet de fiche | `tools/LolVfx/Program.cs` (.NET 10) | oui |
| Fiches d'effets | `docs/vfx/<Effet>.md` ; modèle vide `docs/vfx/_TEMPLATE.md` ; index `docs/vfx/README.md` | oui |
| Générateur Unity | `unity/BriarAssets/Assets/Editor/BriarVfxBuild.cs` | oui |
| Contrôle de non-régression | `unity/BriarAssets/Assets/Editor/BriarVfxCheck.cs` | oui |
| Scripts de prévisualisation | `unity/BriarAssets/Assets/BriarVfxRuntime/BriarFxUvScroll.cs`, `BriarVfxPreview.cs` | oui |
| Sorties Unity (textures copiées, matériaux, maillages, prefabs, scène) | `unity/BriarAssets/Assets/Briar/VFX/` (`Textures/`, `Generated/`, `Prefabs/`, `Bundle/`, `VFX_Preview.unity`) | non |
| Captures | `docs/vfx/previews/FX_<animation>.png` (4 instants côte à côte) | non |
| Script de build | `tools/build-vfx.ps1` (+ `build-vfx.cmd`) | oui |
| Bundle | `mods/Briar/assets/briar_vfx.bundle` | non |
| Code du mod | `mods/Briar/BriarVfx.cs` (+ appels dans `BriarRegistry.cs`, `BriarAttack.cs`, commandes dans `BriarModBehaviour.cs`) | oui |

Origine des données LoL : fournies par l'utilisateur (fichiers du client LoL : `.bin` → texte `.py` via **ritobin**, `.tex` → `.png`, `.scb` tels quels). Le fichier d'événements d'animation (`animations/skin0.bin`, qui dit à quelle frame chaque effet part) **n'est pas fourni** : le moment de déclenchement se cale à l'œil.

---

## 3. Procédure complète (telle qu'elle a été faite pour les auto-attaques)

### Étape 1 : trouver l'effet LoL
- Lister les systèmes d'effets de Briar :
  ```bash
  grep -o 'particleName: string = "Briar_Base_[^"]*"' assets-source/briar/data/characters/briar/skins/skin0.py | sort -u
  ```
  Nommage : `Briar_Base_<Sort>_<Rôle>` : `BA` = attaque de base, `Q/W/E/R` = sorts, `_Tar` = sur la cible, `_Tell` = indicateur/annonce, `_Swipe`/`_Trail` = traînée, `_Hit`/`_Impact` = impact, `_Mis`/`_Proj` = projectile, `_Cas` = lanceur.
- Le `ResourceResolver` (fin du fichier, `"Characters/Briar/Skins/Skin0/Resources" = ResourceResolver`) associe les noms utilisés par le code de LoL aux systèmes : ex. `"Briar_Q_Tar" = ".../Briar_Base_Q_Tar"`, `"Briar_Q_Tell"`, `"Briar_BA_Swipe_01"`. C'est la liste des effets réellement joués par un sort.
- Regarder un système : `grep -n 'Particles/Briar_Base_Q_Tar" = VfxSystemDefinitionData' skin0.py` puis lire le bloc (`complexEmitterDefinitionData` = liste des émetteurs).
- Associer chaque effet à **ce que le mod joue** : l'animation (`mods/Briar/BriarAnimations.cs`, ex. `Attack1_AB`, `Spell1_MidExit`) et le moment (lancement, impact, sur la cible…).
- 🛑 **Montrer à l'utilisateur** la liste des effets retenus et leur rôle avant d'aller plus loin (§10).

### Étape 2 : premier jet de fiche
```powershell
dotnet run --project tools/LolVfx -- assets-source/briar/data/characters/briar/skins/skin0.py Q_Tar Q_Tell
```
- **Effets globaux** (sorts d'invocateur, objets, runes : absents de `skin0.py`) : même outil sur le JSON des mods Workshop de richie (`<mod>/assets/star_vfx/stars_lol_vfx.json`, même donnée LoL déjà lue) : `dotnet run --project tools/LolVfx -- <json> Global_SS_Flash --textures assets-source/lol_global/particles` (copie les PNG sous leur vrai nom, usage local). Exemple : `docs/vfx/Global_SS_Flash*.md`.
- Accepte le nom complet (`Briar_Base_Q_Tar`) ou court (`Q_Tar`). Écrit `docs/vfx/Briar_Base_Q_Tar.md` ; n'écrase jamais une fiche existante sans `--force`. `--out <dossier>` pour écrire ailleurs (ex. pour comparer).
- La fiche contient : tableau des émetteurs, bloc `vfx` converti en unités Unity, et des lignes `# TODO …` pour ce que le générateur ne sait pas encore faire (primitives `Trail`/`Ray`/`AttachedMesh`, décalques au sol `isGroundLayer`, `texDiv < 1`).

### Étape 3 : compléter la fiche à la main (en suivant `docs/vfx/_TEMPLATE.md`)
- En-tête : `attach` (`caster` / `target`), `anims` (animation(s) du mod liées), `scale` (1 au départ ; les effets validés sont à 1.25).
- Résumé (ce qu'on doit voir, quand, où), notes de conversion, et une ligne « Version initiale » dans l'historique.
- Traiter chaque `# TODO` : soit adapter (ex. décalque au sol → `facing: local` + `ground: true` ; `rotation` ne fait que tourner un quad dans son plan), soit étendre le générateur (§6.4), soit l'accepter comme approximation et l'écrire dans les notes.
- Mettre à jour le tableau de `docs/vfx/README.md`.

### Étape 4 : générer (prefabs, scène, captures, bundle)
**Le projet doit être fermé dans l'éditeur Unity** (sinon le script refuse : verrou `Temp/UnityLockfile`) ; **Unity Hub ouvert** (licence en batchmode).
```powershell
.\tools\build-vfx.cmd
```
= `Unity.exe -batchmode -projectPath unity/BriarAssets -executeMethod BriarVfxBuild.BatchGenerate -logFile unity/BriarAssets/Logs/build-vfx.log` (1 à 3 min, **sans `-nographics`** : les captures ont besoin du GPU). Enchaîne : `Generate` (prefabs) → `BuildScene` → `CheckScene` → `Capture` → `BuildBundle`.

Vérifier dans la sortie :
- `[BriarVfx] N prefab(s) generated: …` (le nouvel effet est dans la liste) ;
- `scene check OK` ;
- aucune ligne `missing texture`, `missing mesh`, `unknown key` ;
- `capture: …\docs\vfx\previews\FX_<groupe>.png` ;
- `bundle built: …briar_vfx.bundle (… KB), N assets, … UV-scroll emitters` ;
- `VFX OK`. En cas d'échec : log complet `unity/BriarAssets/Logs/build-vfx.log` (chercher `error CS`, `Exception`, `[BriarVfx] FAILED`).

### Étape 5 : contrôle visuel des captures (par Claude)
Ouvrir `docs/vfx/previews/FX_<groupe>.png` (outil Read : c'est une image) : 4 instants (t = 0,05 / 0,12 / 0,22 / 0,35 s, étirés si l'effet dure plus de 0,5 s), vue de côté, Briar à gauche face à +Z (bâtonnet jaune = avant), cible à 1,2 m. Vérifier : effet visible, du bon côté, taille plausible, pas de carré opaque, rien de rose. Corriger les erreurs évidentes avant de déranger l'utilisateur.

### Étape 6 : revue par l'utilisateur dans Unity (§9) 🛑
L'utilisateur ouvre la scène (§7), donne ses retours ; on modifie la fiche, on régénère, jusqu'à ce qu'il dise **« validé »**.

### Étape 7 : brancher dans le mod (§8), déployer, tester en jeu
```powershell
.\tools\deploy.cmd -Mod Briar -Build
```
(copie la DLL, `about/` et `assets/` : `briar.bundle` + `briar_vfx.bundle`). En jeu, console (touche `) : `briar_fx_list`, puis `briar_fx_play <Effet>` (test isolé), puis le sort lui-même. Lire le log :
```powershell
.\tools\log.cmd -Extra 'VFX|FX '
```
Attendu : `VFX bundle loaded: N prefabs (…), … shader 'Universal Render Pipeline/Particles/Unlit' supported=True`, puis les lignes `FX …` des déclenchements. 🛑 Retours de l'utilisateur en jeu → fiche → régénérer → redéployer.

### Étape 8 : clôturer
Fiche : statut et historique à jour ; `docs/vfx/README.md` : ligne ✅ ; commit (fiches + code, jamais les sorties) ; proposer le merge.

---

## 4. Correspondance LoL (`VfxEmitterDefinitionData`) → fiche → Unity Particle System

Conversions générales : **distances ×0,01** (cm → m) · **X inversé** (positions, vitesses, décalages) · temps en **secondes** inchangés · couleurs RGBA **0-1 recopiées telles quelles** · angles en **degrés** dans la fiche, radians dans l'API Unity · courbes LoL `times`/`values` (temps normalisé 0-1 sur la vie de la particule) → courbes Unity aux tangentes linéaires.

| Champ LoL | Clé de fiche | Réglage Unity (fait par `BriarVfxBuild.BuildEmitter`) |
|---|---|---|
| `emitterName` | `emitter: <nom>` | nom du GameObject enfant (1 émetteur = 1 Particle System) |
| `primitive: VfxPrimitiveMesh` (`mMesh.mSimpleMeshName` = `.scb`) | `shape: mesh <nom>` | Renderer **Mesh** ; maillage lu du `.scb` (sommets ×0,01, X inversé, ordre des triangles inversé, `v` → `1-v`) |
| `isDirectionOriented: true` | `shape: stretched` | Renderer **Stretched Billboard** ; LoL X = longueur → Unity Y (largeur/longueur échangées) |
| autre primitive (`CameraQuad`, `ArbitraryQuad`) | `shape: quad` | Renderer **Billboard** |
| `VfxPrimitiveArbitraryTrail`, `CameraTrail`, `Ray`, `AttachedMesh`, `PlanarProjection` | `# TODO` | **non géré** : dessiné comme quad/étiré ; à étendre (§6.4) si l'effet en dépend |
| `texture` (`.tex`) | `texture: <nom du png sans extension, minuscules>` | `_BaseMap` ; import sRGB, alpha = transparence, mipmaps, compression HQ |
| `blendMode` 1 (ou 0) / 4 | `blend: alpha` / `additive` | `_Blend` 0 (SrcAlpha, OneMinusSrcAlpha) / 2 (SrcAlpha, One) |
| `blendMode` 2 / 3 / 5 | `premultiplied` / `screen` / `subtract` | ⚠️ le générateur les traite comme **alpha** (pas encore rencontrés) |
| `pass` | `order` | ordre de dessin : `renderQueue = 3000 + rang` (rang des valeurs `order` distinctes de l'effet, triées) |
| `lifetime` (option) | `emitterDuration` | `main.duration = max(emitterDuration, vie max, 0,05)` |
| `timeBeforeFirstEmission` | `delay` | `main.startDelay` (s) |
| `isSingleParticle: true` + `rate` | `burst: N` | Emission : **rafale** de N à t=0, `rateOverTime = 0` |
| `rate` (sans single) | `rate: N` | `rateOverTime` (particules/s) |
| `rate` → `probabilityTables` | `countRandom: a..b` | rafale de `N×a` à `N×b` |
| `particleLifetime` (+ tables) | `lifetime`, `lifetimeRandom: a..b` | `startLifetime` (constante ou min..max) |
| `particleLinger` | `linger` | info seulement (temps de maintien LoL) |
| `birthScale0` (+ `isUniformScale`) | `size: x y z` | `startSize3D` ; **quads : ×0,01×2** 🔶 (LoL donne un demi-côté) ; **maillages : multiplicateur** tel quel ; `sizeRandom: x=a..b y=…` |
| `scale0` (courbe) | `sizeCurve: t=x y z \| …` | Size over Lifetime, axes séparés |
| `birthColor` (+ tables) | `color: r g b a`, `colorRandom: a=a..b` | `startColor` (dégradé min..max d'alpha si aléa) |
| `Color` (courbe) | `colorCurve: t=r g b a \| …` | Color over Lifetime (**8 clés max**, limite Unity : au-delà, tronqué) |
| `particleIsLocalOrientation` / maillage | `facing: local` | alignement **Local**, simulation **Local** |
| `isDirectionOriented` | `facing: velocity` | (avec `stretched`) |
| défaut | `facing: camera` | alignement **View**, simulation **World** |
| `birthRotation0` (+ tables) | `rotation: x y z`, `rotationRandom` | maillage : `startRotation3D` = (x, **-(y+180)**, -z) ; quad : rotation 2D = x ; aléa → 0..360° |
| `birthRotationalVelocity0` | `spin` | Rotation over Lifetime Z = max(\|composantes\|) °/s |
| `birthVelocity` ×0,01 | `velocity`, `velocityRandom` | Velocity over Lifetime (local, X inversé) ; si `spawn … radial` : `startSpeed` = norme, vers l'extérieur |
| `birthDrag` | `drag` | Limit Velocity over Lifetime, `drag` = max des composantes |
| `worldAcceleration` ×0,01 | `acceleration` | ⚠️ **non appliqué** (info) |
| `EmitterPosition` ×0,01 | `offset` | position locale du GameObject (X inversé) |
| `SpawnShape` `VfxShapeSphere`/`VfxShapeCylinder` (`radius` ×0,01, `flags 1` = radial) | `spawn: sphere r [radial]` / `cylinder r [radial]` | Shape : Sphere / Circle couché (rotation X -90) |
| `texDiv: {c, l}` (≥ 1) + `numFrames` + `isRandomStartFrame` | `flipbook: c l frames=n [random]` | Texture Sheet Animation : c×l cases, **image fixe par particule** (`frameOverTime` 0), départ aléatoire si `random` ; ⚠️ l'animation par `frameRate` n'est pas gérée |
| `texDiv` **< 1** (ex. `{0.5, 1}`) | `# TODO` | ❓ pas un flipbook (accompagne un défilement d'UV) : à interpréter à l'œil (`uvScale`) |
| `birthUVOffset` | `uvOffset: u v` | `BriarFxUvScroll` (Unity) / `FxUvScroll` (mod) : défilement des **UV du maillage** |
| `particleUVScrollRate` (courbe) ou `birthUvScrollRate` (constante) | `uvScroll: t=u v \| …` | idem (UV/s sur la vie) ; ⚠️ **maillages seulement** (un quad n'a pas de maillage copiable) |
| `uvScale` | `uvScale: u v` | idem (répétition) |
| `TextureFlipV` | `flipV: true` | idem |
| `texAddressModeBase: 3` | `wrap: clamp` | texture en Clamp (sinon Repeat) |
| `disableBackfaceCull: true` | `doubleSided: true` | `_Cull` 0 |
| `alphaErosionDefinition` (`erosionMapName`, courbe) | `erosion: <tex> curve …` | ⚠️ info : **non reproduit** ; on approche la dissolution par la courbe d'alpha (`colorCurve`) |
| `textureMult` | `textureMult: <tex>` | les deux PNG sont **multipliés en une texture** au build |
| `isGroundLayer`, `ArbitraryQuad` couché (LoL) | `ground: true` (avec `facing: local`) | émetteur tourné de 90° en X : le quad est posé à plat au sol |
| `VfxShapeLegacy` (`emitOffset`, `emitRotationAngles`) | `offset` / `spawn: sphere r [radial]` | **à la main** : décalage constant → `offset` ; décalage tourné au hasard sur 2 axes → sphère `radial` ; boîte aléatoire → petite sphère + `offset` |

**Champs LoL ignorés** (présents dans les effets de Briar, à considérer si un effet en dépend) : `isGroundLayer` (décalque au sol, signalé `# TODO`), `rotation0`, `uvRotation`, `particleColorTexture` (dégradé de couleur en texture), `colorLookUpTypeY`, `TextureFlipU`, `uvScrollClamp`, `softParticleParams`, `depthBiasFactors`, `distortionDefinition`, `childParticleSetDefinition` (sous-émetteurs), `birthOrbitalVelocity`, `birthAcceleration`, `emitterUvScrollRate`, `birthFrameRate`, `paletteDefinition`, `directionVelocityScale` ; sans effet visuel notable : `bindWeight`, `importance`, `miscRenderFlags`, `alphaRef`, `emitterLinger`, `useNavmeshMask`.

---

## 5. Shaders et matériaux

| Choix | Pourquoi |
|---|---|
| **URP `Particles/Unlit`**, Surface **Transparent** | même shader que le jeu (`Dew/Dew Particles Unlit` en est une copie) ; s'affiche en jeu depuis le bundle ✅ ; unlit comme les effets LoL (aucune lumière). |
| Fusion **Alpha** ou **Additive** seulement | ce sont les 2 modes LoL rencontrés (`blendMode` 1 et 4). |
| `ZWrite` 0, `_Cull` 2 (ou 0 si `doubleSided`) | particules transparentes classiques. |
| `renderQueue` = 3000 + rang de `order` | reproduit l'ordre de dessin LoL (`pass`) à l'intérieur d'un effet. |
| `_BaseColor` blanc, couleur dans les particules | `startColor`/`colorOverLifetime` portent la couleur, comme LoL. |
| 1 matériau par émetteur (`Generated/Materials/<Effet>_<Émetteur>.mat`) | réglages indépendants. |
| Défilement d'UV **par copie du maillage**, pas par `_BaseMap_ST` | ✅ *Particles/Unlit* (et `Dew/Dew Particles Unlit`) **ignorent** le décalage/la répétition du matériau. |
| Scène de prévisualisation : sol, cible et repère en URP *Lit* simple | décor seulement, jamais dans le bundle. |

---

## 6. Le générateur Unity (`Assets/Editor/BriarVfxBuild.cs`)

### 6.1 Entrées / sorties
- Lit **toutes les fiches** `docs/vfx/*.md` (sauf celles qui commencent par `_`, ex. `_TEMPLATE.md`), uniquement leur bloc ```` ```vfx ````.
- Fichiers LoL : cherchés d'abord dans `assets-source/briar/assets/characters/briar/skins/base/particles/`, puis **n'importe où sous `assets-source/`** (log `found outside…`).
- Écrit sous `Assets/Briar/VFX/` : `Textures/` (PNG copiés), `Generated/Materials`, `Generated/Meshes` (`.scb` convertis), `Generated/<a>_x_<b>.png` (textures multipliées), `Prefabs/<Effet>.prefab`, `VFX_Preview.unity`, `Bundle/` (copies pour le bundle + `briar_vfx_uv.txt` + `briar_vfx_manifest.txt`).

### 6.2 Lecture d'une fiche (`Sheet.Load`)
Ligne par ligne dans le bloc : `clé: valeur` ; `#` en début de ligne ou ` #` dans la valeur = commentaire ; une ligne `emitter: <nom>` ouvre un émetteur, les lignes **indentées** qui suivent sont ses clés. En-tête reconnu : `effect`, `attach`, `anims`, `scale`, `speed`, `rootRotation` (2026-12-14 : pivot tourné, repère des missiles LoL). Les clés d'émetteur reconnues sont dans `BriarVfxBuild.EmitterKeys` ; une clé inconnue produit un **avertissement** `unknown key '…' ignored` (rien n'est ignoré en silence).
Formats : nombres avec un point ; vecteurs séparés par des espaces ; courbes `t=a b c | t=a b c` ; aléas `x=0.3..1 y=0.7..1` (ou `0.5..1.5` sans axe).

### 6.3 Lancer
- Tout (fiches → prefabs → scène → contrôle → captures → bundle), Unity **fermé** : `.\tools\build-vfx.cmd`.
- Depuis l'éditeur ouvert : menu **Briar → VFX → Generate (prefabs + scene)** (prefabs + scène, sans captures ni bundle) ; **Briar → VFX → Build bundle** ; **Briar → VFX → Signature (regression check)**.
- Contrôle de non-régression (après toute modification du générateur) :
  ```powershell
  & 'C:\Program Files\Unity\Hub\Editor\6000.0.77f1\Editor\Unity.exe' -batchmode -quit -nographics -projectPath unity\BriarAssets -executeMethod BriarVfxCheck.Signature -logFile unity\BriarAssets\Logs\sig.log
  ```
  → `unity/BriarAssets/Logs/vfx-signature.txt` (tous les réglages de tous les prefabs, sans les identifiants aléatoires). Faire une signature **avant** (après un `build-vfx` avec l'ancien code) et **après** : fichiers identiques = rendu identique (comparer avec `Get-FileHash`). Fait le 2026-12-13 : identique.

### 6.4 Étendre le générateur (nouveau module ou nouvelle clé)
1. Ajouter la clé à `EmitterKeys` (ou `HeaderKeys`).
2. La traiter dans `BuildEmitter` (un bloc par module Unity : `main`, `emission`, `shape`, `velocityOverLifetime`, `sizeOverLifetime`, `colorOverLifetime`, `textureSheetAnimation`, renderer, matériau). Utiliser les aides `F` (nombre), `Fs` (vecteur), `Curve` (courbe), `Ranges` (aléas), `Rand`, `AxisCurve`.
3. Si la valeur vient de LoL : la produire dans `tools/LolVfx/Program.cs` (`Sheet.Write`) avec la même conversion d'unités, et documenter la ligne au §4.
4. Une clé **absente** d'une fiche ne doit rien changer : les effets validés restent identiques → vérifier avec la signature (§6.3).
5. Si le comportement a besoin d'un script à l'exécution (comme le défilement d'UV) : script Unity dans `Assets/BriarVfxRuntime/` pour la prévisualisation **et** équivalent dans le mod (un bundle ne peut pas référencer un script du projet, §8.1), avec les réglages exportés dans un `.txt` du bundle (modèle : `briar_vfx_uv.txt`).
Exemples à prévoir : traînées LoL (`VfxPrimitiveArbitraryTrail`) → module **Trails** de Unity ou `TrailRenderer` ; `Ray` → Line Renderer ou quad étiré entre deux points ; décalque au sol → `ground: true` (fait) ; flipbook animé → `textureSheetAnimation.frameOverTime`.

---

## 7. La scène de prévisualisation (`Assets/Briar/VFX/VFX_Preview.unity`)

### 7.1 Contenu (régénérée à chaque build, ne pas la modifier à la main)
- Une **station par animation** du mod (champ `anims` des fiches) : Briar (vrai modèle, ou capsule de 1,6 m si absent) à l'origine face à **+Z** (bâtonnet jaune = avant), une **cible** (capsule bleue) à 1,2 m devant, et **tous** les effets de cette animation : `attach: caster` sur Briar, `attach: target` sur la cible à 0,9 m de haut, tourné vers Briar. Un effet **sans** `anims` a sa propre station, nommée d'après l'effet.
- Le script `BriarVfxPreview` rejoue tout toutes les 2 s.
- **Ajouter un effet** = créer sa fiche (avec `attach` et `anims`) puis régénérer : il apparaît dans la station de son animation. Pour qu'un nouveau type de placement (sol, projectile…) apparaisse correctement, l'ajouter dans `BuildScene` (`if (s.attach == …)`) et dans le mod (§8).

### 7.2 Regarder les effets dans Unity (pas à pas, pour débutant)
1. **Ouvrir le projet** : Unity Hub → onglet *Projects* → `BriarAssets` (s'il n'y est pas : *Add* → *Add project from disk* → `C:\Dev\SoD-Modding\unity\BriarAssets`). Vérifier que la version affichée est **6000.0.77f1**.
2. **Ouvrir la scène** : en bas, fenêtre *Project* → dossier `Assets` → `Briar` → `VFX` → double-clic sur **`VFX_Preview`**.
3. **Lancer** : bouton ▶ (*Play*) en haut au centre. La vue *Game* montre les stations côte à côte ; les effets se rejouent toutes les 2 s.
4. **Touches** (cliquer d'abord dans la vue *Game*) : **Espace** = ralenti ×0,25, **R** = rejouer maintenant, **P** = pause.
5. **Tourner autour** : passer à l'onglet *Scene* (le jeu continue) : clic droit maintenu + souris pour regarder, **W A S D** pour avancer ; **Alt + clic gauche** pour orbiter ; molette pour zoomer ; sélectionner un objet dans *Hierarchy* puis **F** pour le cadrer.
6. **Inspecter un émetteur** : dans *Hierarchy*, déplier `FX <animation>` → l'effet → un émetteur ; l'*Inspector* (à droite) affiche son Particle System. Les modifications faites ici sont **perdues** au prochain build : décrire plutôt le changement voulu (§9).
7. **Arrêter** : bouton ▶ à nouveau. **Fermer Unity** avant que Claude relance `build-vfx` (ou, Unity ouvert, utiliser le menu *Briar → VFX → Generate* après la mise à jour de la fiche, puis réouvrir la scène).

---

## 8. Intégration dans le mod (`mods/Briar/BriarVfx.cs`)

### 8.1 Bundle et chargement
- `BuildBundle` copie chaque prefab **sans** `BriarFxUvScroll` (script du projet Unity : le jeu ne peut pas le résoudre ; un MonoBehaviour du mod ne peut pas non plus être référencé par un bundle, car l'assembly du mod change de nom à chaque chargement) et exporte :
  - `briar_vfx_uv.txt` : `prefab|émetteur|offU offV|scaleU scaleV|flipV|vie|t=u v;…` (défilement d'UV) ;
  - `briar_vfx_manifest.txt` : `effet|attach|anim anim…`.
- `BriarVfx.Load` (dans `BriarModBehaviour.Awake`) charge le bundle, les prefabs, ces deux fichiers et mémorise les shaders. Au rechargement du mod, une copie précédente du bundle est libérée d'abord.

### 8.2 API à utiliser pour un nouvel effet
| Fonction | Quand | Réseau |
|---|---|---|
| `BriarVfx.Play(effet, position, rotation, parent)` | depuis du code qui tourne **sur toutes les machines** (ex. `OnCreate` d'une `AbilityInstance` : l'instance est répliquée) | local ; détruit quand sa plus longue particule est finie (≥ 2,5 s) |
| `BriarVfx.AddNetworkedEffect(emplacement, effet, attachToEntity)` | **à l'enregistrement** (`BriarRegistry`), dans un emplacement d'effet du prefab cloné (`startEffect`, `endEffect`, `fxHitMain`, `chompHitEffect`…) | gratuit : quand le serveur joue l'emplacement (`FxPlayNetworked`), chaque client joue notre effet ; `attachToEntity: true` ajoute `FxAttachToEntity` (Center) pour qu'il se pose sur l'entité visée |
| `BriarVfx.StripVisuals(emplacement)` | à l'enregistrement, pour couper les visuels du sort cloné (particules, rendus, lumières) en gardant son, secousse et chemin réseau | — |
| `BriarVfx.Effects`, `BriarVfx.Attach(effet)` | savoir ce que contient le bundle (manifeste) | — |

Modèle réel (auto-attaques) :
- **Impact** (`BriarRegistry.CreateBasicAttack` → `BriarVfx.ReplaceAttackVisuals(inst, "Briar_Base_Basic_Attack_Hit_01")`) : `StripVisuals` sur les effets de Vesper, puis `AddNetworkedEffect(fxHitMain/fxHitSub, impact, true)`. Le serveur joue `fxHitMain` sur la cible → tous les joueurs voient l'impact sur la cible.
- **Traînée** (`Ai_Briar_Attack.OnCreate` → `BriarVfx.PlayAttack`) : `Play(traînée, Briar)` en local sur chaque machine ; la variante dépend du dernier clip joué par l'animateur de Briar (patch de `EntityAnimation.UserCode_RpcPlayAbilityAnimation…`, qui tourne partout). Sans cible, l'impact est joué en local 1,2 m devant.
- **Pour un sort** (ex. Q `Ai_Briar_Q`, clone de Chomp) : effets sur Briar au lancement → `Play` dans `Ai_Briar_Q.OnCreate` (avant le `if (!isServer) return;`) ; effet sur la cible à l'impact → `AddNetworkedEffect(ai.chompHitEffect, "Briar_Base_Q_Tar", true)` + `StripVisuals(ai.chompHitEffect)` dans `BriarRegistry.CreateQ` (le code serveur appelle déjà `FxPlayNetworked(chompHitEffect, target)`).

Modèle réel (W Blood Frenzy, 2026-12-13, `mods/Briar/BriarWVfx.cs`) : sort sans `AbilityInstance` ni emplacement d'effet utilisable.
- **Événements serveur** (lancement, zone, ennemis touchés, Snack Attack) : `BriarWVfx.Broadcast` joue l'effet chez l'hôte et l'envoie aux clients par `BriarFxMessage` (`NetworkMessage` maison, `Writer`/`Reader` enregistrés à la main comme `BriarNet` ; gestionnaire réenregistré à chaque nouvelle connexion). Message = nom de l'effet + `netId` de l'entité à suivre (0 = reste dans le monde) + position + rotation calculées par le serveur.
- **Impact différent selon l'état** : emplacements supplémentaires dans le prefab de l'attaque (`BriarVfx.AddFrenzyHitSlots` : copie de `fxHitMain`, son gardé, notre impact normal retiré) ; le serveur échange `fxHitMain` le temps d'un coup (`Ai_Briar_Attack.OnHit`). Le jeu retrouve l'emplacement par le hachage de son chemin (`DewEffect.GetPathId`) : noms uniques obligatoires.
- **État synchronisé** (frénésie = `currentConfigIndex`, SyncVar du jeu) : pas de réseau, chaque machine joue l'effet quand l'état change (`BriarW.ClientTick` → apparition des dagues).
- **Effet sur un os** (`attach: bone R_Hand`) : `Play(effet, os.position, os.rotation, os)` puis échelle divisée par `os.lossyScale`. Sur un os, la correction de lacet des maillages (`MeshYawFix`) ne vaut pas : `rotation: 0 180 0` dans la fiche.
- **Vitesse d'attaque** : traînées de frénésie jouées à `main.simulationSpeed = attackSpeedMultiplier` (`BriarVfx.SetSpeed`) ; le défilement d'UV suit (il lit `ps.time`).
- **Clip réellement joué** : `BriarAnimations.ConvertedFor(anim, clip)` (dernière conversion de l'animateur, avec la variante de frénésie). Reconvertir le clip sans l'animateur redonne le clip normal.

Modèle réel (E Chilling Scream, 2026-12-14, `mods/Briar/BriarEFx.cs`) : charge, projectile, impacts.
- **Effet qui suit une phase** (charge) : `Broadcast(effet, pos, rot, héros)` au début, puis `Broadcast("-" + effet, …, héros)` pour l'arrêter : chaque machine arrête l'émission des copies de cet effet sur cette entité (fondu, puis destruction 1 s après).
- **Projectile** : `Broadcast(effet, origine, rotation, héros, vitesse, distance)` ; le message `BriarFxMessage` porte `speed` et `distance` (ajoutés le 2026-12-14 : le format change, l'hôte et les clients doivent avoir la même DLL, vérifié par `BriarNet`). Chaque machine crée un objet vide qui avance (`BriarWVfx.FxMover`) et y place l'effet ; à la fin de la distance, l'émission s'arrête. Le parent (`héros`) ne sert alors qu'aux sons.
- **Repère des missiles LoL** : l'avant est l'axe **Y** LoL (décalages `y` = le long du trajet, `z` négatif = vers le haut) ; clé d'en-tête `rootRotation: 90 0 0` (émetteurs rangés sous un pivot tourné). Une fiche sans cette clé est inchangée (signature identique, vérifié le 2026-12-14). Sous ce pivot, les émetteurs `ground: true` restent à plat (générateur, 2026-12-14, R `R_Mis`). Si la gemme passe sous le sol, remonter les décalages `z` (z -1 = 1 m plus haut).
- **Même effet, autres sons** : nom `effet#étiquette` (ex. `Briar_Base_E_Mis_Tar#max`), voir `docs/SFX_GUIDE.md`.

### 8.3 Commandes console (touche `, Developer Mode)
| Commande | Effet |
|---|---|
| `briar_fx_list` | liste les effets du bundle (nom, attach, animations) |
| `briar_fx_play <Effet>` | joue un effet sur votre héros (`caster`) ou 1,2 m devant (`target`) ; en partie |
| `briar_fx` | joue les 3 FX d'attaque l'un après l'autre |
| `briar_fx_shader` | bascule les matériaux entre le shader du bundle et `Dew/Dew Particles Unlit` |

---

## 9. La boucle de revue (règle de travail avec l'utilisateur)
1. Claude génère et contrôle les captures (§3 étape 5).
2. L'utilisateur regarde dans Unity (§7.2) et donne ses retours **avec ses mots** (« trop grand », « ça part derrière elle », « plus rouge », « trop lent »…).
3. Claude **traduit** chaque retour en valeurs dans le bloc `vfx` de la fiche, **ajoute une ligne à l'historique** (date, demande entre guillemets, changement), régénère, revérifie les captures, et redemande.
4. **Rien ne va dans le mod (ni bundle déployé, ni branchement) avant que l'utilisateur dise « validé ».** Après le test en jeu, même boucle (ex. `scale: 1.25` est venu d'un retour en jeu).
5. On ne modifie jamais les prefabs ou la scène à la main : tout passe par la fiche.

Traductions fréquentes : taille → `scale` (tout l'effet) ou `size` (un émetteur) ; durée/vitesse → `lifetime` + courbes ; couleur → `color`/`colorCurve` ; ordre de superposition → `order` ; moment → `delay` ; position → `offset` ; côté/orientation → `rotation`.

---

## 10. CRÉER UN NOUVEL EFFET (checklist)

À suivre à chaque demande du type « crée l'effet du Q de Briar ». 🛑 = s'arrêter et attendre l'utilisateur.

1. **Lire** ce guide (§3, §4, §8) et une fiche d'exemple proche (maillage qui défile : `BA_Swipe_01` ; quads/étincelles : `Basic_Attack_Hit_01`).
2. **Identifier le sort côté mod** : classes (`St_`/`Ai_` dans `mods/Briar/`, ex. `BriarQ.cs`), animation(s) jouée(s) (`BriarAnimations.cs` : table `Pick` + `FixedDuration`), moments (lancement = `OnCreate` de l'`Ai_`, qui tourne partout ; impact = code serveur, ex. `Ai_Briar_Q.OnFinish`), emplacements d'effets du prefab cloné (champs `GameObject` de l'`Ai_` : `startEffect`, `endEffect`, `fxHit*`, ou propres au sort comme `chompHitEffect` ; leur liste est dans la classe d'origine sous `decompiled/Dew.Contents/`).
3. **Chercher les effets LoL** (§3 étape 1 : `particleName`, `ResourceResolver`) et associer chacun à un moment du sort. 🛑 **Montrer la liste** (effet → rôle → moment → `attach`) et attendre l'accord.
4. **Premier jet** : `dotnet run --project tools/LolVfx -- <skin0.py> <Effet>...`.
5. **Compléter les fiches** d'après `docs/vfx/_TEMPLATE.md` (en-tête, résumé, notes, historique) ; traiter chaque `# TODO` (adapter, étendre le générateur §6.4 + signature §6.3, ou noter l'approximation) ; mettre à jour `docs/vfx/README.md`.
6. **Générer** (Unity fermé) : `.\tools\build-vfx.cmd` ; vérifier la sortie (§3 étape 4).
7. **Contrôler les captures** `docs/vfx/previews/FX_<groupe>.png` et corriger les erreurs évidentes.
8. 🛑 **Revue dans Unity** : donner à l'utilisateur les instructions §7.2 et la station à regarder ; appliquer ses retours (§9) jusqu'à **« validé »**.
9. **Brancher dans le mod** (§8.2) : `Play` et/ou `AddNetworkedEffect` + `StripVisuals` ; `.\tools\deploy.cmd -Mod Briar -Build`.
10. 🛑 **Test en jeu** par l'utilisateur : `briar_fx_list`, `briar_fx_play <Effet>`, puis le vrai sort (solo ; co-op si possible) ; lire le log (`.\tools\log.cmd -Extra 'VFX|FX '`) ; boucle de retours jusqu'à **« validé »**.
11. **Clôturer** : statut ✅ et historique dans la fiche et `README.md` ; nouveaux pièges dans le §11 ; commit + push sur la branche ; 🛑 **proposer** le merge (ne jamais merger sans accord).

---

## 11. Pièges rencontrés (et solutions)

| Symptôme | Cause | Solution |
|---|---|---|
| Traînée immobile (« apparaît sans animation ») | *Particles/Unlit* ignore `_BaseMap_ST` (décalage/répétition du matériau) | défilement appliqué aux **UV d'une copie du maillage** (`BriarFxUvScroll` / `FxUvScroll`) |
| Traînée derrière Briar | les maillages LoL sont tournés de -180° en Y | `MeshYawFix = 180` dans le générateur |
| Impact joué sur Briar au lieu de la cible | l'effet n'est placé sur l'entité que par un `IAttachableToEntity` ; ceux de Vesper étaient sur des enfants coupés | `AddNetworkedEffect(…, attachToEntity: true)` ajoute `FxAttachToEntity` |
| Impact en double, sur Briar | `playOnAwake` : l'effet partait dès que l'instance d'attaque s'activait | `playOnAwake = false` + `Stop` sur les effets rangés dans un prefab du jeu (fait par `AddNetworkedEffect`) |
| Effets trop petits en jeu (gros monstres) | lisibilité | `scale: 1.25` dans les fiches |
| Corps invisible (ombre seule) | shader URP *Lit* d'un bundle (corps) | sans objet pour les particules : URP *Particles/Unlit* s'affiche ✅ ; sinon `briar_fx_shader` |
| Matériau rose | shader introuvable/non compilé | vérifier que l'URP du projet est actif (pipeline asset assigné par `BriarBuild.EnsureUrp`) ; `CheckScene` refuse un shader non supporté |
| Carré opaque autour d'une particule | alpha mal importé | import `alphaIsTransparency`, `alphaSource = FromInput` (fait par `ConfigureTexture`) ; vérifier `blend` |
| `missing texture` / `missing mesh` | nom de fichier différent, ou texture d'un autre champion | nom = PNG en minuscules sans extension ; la recherche couvre tout `assets-source/` |
| Couleurs sur plus de 8 clés | limite des dégradés Unity | le générateur garde les 8 premières clés : simplifier la courbe dans la fiche |
| Flipbook qui n'anime pas | `frameOverTime` à 0 (image fixe par particule, comme les pointes des impacts) | étendre (§6.4) si l'effet doit vraiment s'animer |
| `texDiv` < 1 | pas un flipbook | signalé `# TODO` par LolVfx ; interpréter à l'œil |
| `build-vfx` : « Le projet est ouvert dans Unity » | verrou de l'éditeur | fermer Unity, ou utiliser le menu *Briar → VFX → Generate* dans l'éditeur |
| `build-vfx` échoue sur une erreur de licence (`[Licensing::…]` en erreur dans `Logs/build-vfx.log`) | Unity en batchmode demande sa licence au client de licence de **Unity Hub** | ouvrir Unity Hub (connecté) puis relancer ; le projet, lui, doit rester fermé |
| Pas de captures (`no GPU (-nographics)`) | Unity lancé sans GPU | `build-vfx.ps1` n'utilise pas `-nographics` ; ne pas l'ajouter |
| Premier rendu des captures « sale » | 1re image du rendu hors écran | double rendu de chauffe dans `Capture` |
| Unity recompile/réimporte longtemps au 1er lancement | import des paquets et textures | normal (1 à 3 min) ; relancer si le log s'arrête sur une erreur de compilation (`error CS` dans `Logs/build-vfx.log`) |
| PowerShell refuse les scripts | politique d'exécution Windows | `tools\*.cmd` |
| Le bundle refuse de se charger après rechargement du mod | même bundle déjà chargé par l'ancienne copie du mod | `BriarVfx.Load` libère d'abord l'ancienne copie |
| Émetteur LoL « 1 particule/s » jamais visible | Unity émet la 1re particule au bout de 1/rate s, souvent après la fin de l'effet | `burst: 1` (Flash `Beam`) |
| Carré noir opaque | texture sur fond noir sans `blendMode` LoL (0 → `alpha`) | `blend: additive` (Flash `FlareCore`) |
| Particules toutes au même point | `spawn: VfxShapeLegacy` (forme Legacy) non gérée par le générateur | LolVfx ajoute `emitOffset` à `offset` (2026-12-13) ; `VfxShapeBox` → sphère approchée |
| Traînée figée (texture immobile) alors que LoL l'anime | LoL fait défiler avec `birthUvScrollRate`, LolVfx ne lisait que `particleUVScrollRate` | LolVfx additionne les deux (2026-12-13) |
| Effet « permanent » qui ne devrait durer qu'un coup | `particleLifetime -1` (LoL) = la particule vit autant que son **émetteur**, pas indéfiniment | le générateur prend `emitterDuration` ; permanent seulement sans durée d'émetteur |
| Effets 1 à 2 m trop haut | `emitOffset` des formes Legacy (souvent 100-200 = 1-2 m) + maillages modélisés plus haut (traînées de frénésie) | `offset` Y abaissé dans la fiche, à juger sur la capture |
| `Particle Velocity curves must all be in the same mode` des milliers de fois dans `Player.log` | aléa de vitesse sur un seul axe (`velocityRandom: x=…`) : modes différents entre X/Y/Z | le générateur met les 3 axes en « deux constantes » (2026-12-13) |
| Traînée qui finit après l'animation (attaques accélérées) | effet à vitesse fixe, animation accélérée par la vitesse d'attaque | `speed: N` dans la fiche et/ou `BriarVfx.SetSpeed` en jeu |
| Héros absent du lobby après ajout d'emplacements d'effet | `GetComponentsInChildren` puis `DestroyImmediate` : on lisait un enfant déjà détruit → exception → enregistrement annulé | ne parcourir que les enfants directs, à l'envers |
| `spawn: 0xee39916f` dans un premier jet | forme Legacy sans nom (hachage) | LolVfx la traite comme `VfxShapeLegacy` : `emitOffset` ajouté à `offset` |
| Ruban LoL (`VfxPrimitiveArbitraryTrail`) dessiné comme des carrés | primitive non gérée | clé `trail: ribbon` (module Trails de Unity, ruban ; écrite par LolVfx depuis 2026-12-14) ; pas de défilement d’UV ni de flipbook sur le ruban |
| Émetteur invisible alors que sa courbe de couleur va jusqu’à alpha 1 | `color` (constante LoL) à alpha 0 : le générateur la **multiplie** par la courbe, LoL l’ignore quand une courbe existe | mettre l’alpha de `color` à 1 dans la fiche (rubans de `Q_Tell`, 2026-12-14) |
| Traînée de missile qui part vers l'arrière / sous le sol | repère des missiles LoL (avant = Y) | `rootRotation: 90 0 0` dans l'en-tête (2026-12-14, E) |
| Rayons verticaux géants (`VfxPrimitiveRay` dessiné en quad de 12-15 m) | primitive non gérée | retirer l'émetteur (E `Mis_Collision_Tar`) ou l'approcher par un quad étiré court |
| Émetteur `*_SubEmitter` / sans texture (`defaultcoloroverlifetime`) | sous-émetteurs LoL (`childParticleSetDefinition`), texture inexistante → carrés blancs | retirer l'émetteur |
| `VfxPrimitiveAttachedMesh` (`AvatarMesh_*`) | LoL recolore le maillage du champion | retirer (non reproductible sans copie du maillage animé) |
| Effet lié à un os de la tête dans LoL | repère de l'os inconnu (X ≈ avant pour la tête de Briar) | attache `caster` + `offset` à hauteur de bouche, vitesses X ramenées sur Z |
| Effet « sur Briar » qui doit marquer la cible | `_Tell` = annonce **pour la cible** ; le script du sort LoL n’est pas extrait, l’attache est déduite | vérifier dans la scène (§7) ; l’animation (`animations/skin0.py`) ne donne que les effets d’animation, pas ceux du script |
| Grands carrés blancs opaques (R, 2026-12-14) | émetteurs de **distorsion** LoL (`Distort*`, texture blanche `briar_base_colorhold` + `distortionDefinition`) : ne servent qu'à déformer l'image | les retirer de la fiche (le générateur ne fait pas de distorsion) ; repérer aussi les fonds de fusion au sol (`generic_groundbaselayer`) |
| Décalque au sol affiché au-dessus de la tête | `emitOffset` Legacy de 1 à 2,5 m sur un émetteur `ground: true` | ramener `offset` Y à 0,05 ; les effets d'un tir partent à la hauteur du projectile (~0,8 m, `StartPositionType.Center`) |
| Marque qui doit durer tant qu'un état existe | `BriarVfx.Play` détruit l'effet après sa durée | rejouer l'effet tant qu'un objet existe (`BriarRFx.PlayMark` : petit composant posé sur la cible, détruit avec `Se_Briar_R_Mark`) |
| Effet d'un projectile | — | `AddNetworkedEffect(projectile.effectOnFly, …)` : le jeu le joue sur chaque machine avec le projectile (R : `R_Mis`) |

---

## 12. Fichiers du jeu utiles
- `decompiled/Dew.Core/DewEffect.cs` : lecture, pool, réseau (`PlayNetworked`, `HandleEffectMessage`), qualité.
- `decompiled/Dew.Core/AbilityInstance.cs` (l.53-57, 259, 548) : `startEffect`/`endEffect`.
- `decompiled/Dew.Core/MeleeAttackInstance.cs` : `fxHitMain`/`fxHitSub`, mise à l'échelle par la portée.
- `decompiled/Dew.Core/Fx*.cs` : composants d'effets (`FxAttachToEntity`, `FxParticleSystem`, `FxMaterialProperty`…).
- `references/Yone/src/YoneBasicAttackVfxReplication.cs` : alternative plus lourde (effets synchronisés par `NetworkMessage`).
