# Guide VFX : comment Shape of Dreams gère ses effets, et comment y brancher ceux de Briar

Rédigé le 2026-12-13 à partir de `decompiled/` (jeu r.1.4.2.1_s), de `references/` et des fichiers du jeu.
Légende : ✅ vérifié dans le code ou les fichiers · 🔶 déduction solide, à confirmer en jeu · ❓ inconnu, test prévu.

---

## 1. Résumé (à lire en premier)

| Question | Réponse |
|---|---|
| Technologie | **Particle System (Shuriken)** partout ✅. VFX Graph est présent (`Unity.VisualEffectGraph.Runtime.dll`, `DewEffect` sait jouer des `VisualEffect`) mais marginal. → **On utilise des Particle Systems.** |
| Pipeline | **URP 17.0.4**, Unity **6000.0.77f1** ✅ (même projet que le modèle : `unity/BriarAssets`). |
| Shader des particules du jeu | **`Dew/Dew Particles Unlit`** (et une variante `... Unlit Front`) ✅ : copie du shader URP *Particles/Unlit* (même interface d'éditeur `ParticlesUnlitShader`, mêmes mots-clés `_SURFACE_TYPE_TRANSPARENT`, `_ADDSUBDIFF`, `SOFTPARTICLES`, `_FADING_ON`, `_ALPHATEST_ON`, `_EMISSION`). Autres shaders d'effets vus : `Shader Graphs/URP_Add_CG`, `URP_Blend_CG`, `Fx_dissolve_particle_apb`, `Hovl/Particles/Blend_LinePath` (packs d'effets du Store). |
| Shader dans nos prefabs | **URP `Universal Render Pipeline/Particles/Unlit`** dans Unity. En jeu, si nos particules ne s'affichent pas (même piège que le shader Lit des corps, guide héros §8.3-1), on remplace le shader par `Dew/Dew Particles Unlit` récupéré sur un matériau du jeu, en gardant les propriétés (mêmes noms) ❓. |
| Qui joue l'effet | **Chaque machine en local** ✅. Le serveur n'envoie qu'un petit message « joue l'enfant n° X de tel objet réseau » ; les particules ne sont jamais synchronisées. |
| Échelle | 1 unité Unity = 1 m. Le modèle de Briar (`briar.glb`) mesure **1,60** unité de haut, affiché tel quel en jeu ✅. **1 unité LoL = 0,01 unité Unity** 🔶 (le glb est le maillage LoL divisé par 100). |

---

## 2. Comment un effet est joué (code)

### 2.1 Un effet = un GameObject enfant d'un prefab ✅
Les effets ne sont pas des assets à part : ce sont des **enfants** (désactivés) du prefab qui les utilise (héros, `AbilityInstance`, projectile…), référencés par des champs `GameObject` :
- `AbilityInstance.startEffect`, `startEffectNoStop`, `endEffect` (`Dew.Core/AbilityInstance.cs` l.53-57) ;
- `MeleeAttackInstance.fxHitMain`, `fxHitSub` (`Dew.Core/MeleeAttackInstance.cs` l.19-21).

Le moteur d'effets est `DewEffect` (`Dew.Core/DewEffect.cs`, 2 750 lignes) :
- `DewEffect.Play(go, …)` : joue l'objet sur place ; `PlayNew(go, …)` : joue une **copie** prise dans un pool (`PlayIntoPool`, l.818 ; 10 copies actives max par pool, réduit si le jeu rame) ;
- variantes `(…, Entity attach)` : l'effet suit une entité. L'attache passe par les composants qui implémentent `IAttachableToEntity`, surtout **`FxAttachToEntity`** (`position` : `Base, Center, Above, Head, LeftHand, RightHand, LeftFoot, RightFoot, Weapon, Muzzle` ; `rotation` ; `scale` : `EntityRadiusHeight`…) ;
- `BakeQualityScaling` / `FxPlayPlan` : à la première lecture, le jeu « cuit » un plan de lecture (liste des `ParticleSystem`, `VisualEffect`, secousses caméra) et réduit le nombre de particules selon la qualité graphique ;
- composants utilitaires posables sur un effet : `FxParticleSystem` (comportement à l'arrêt), `FxMeshTrail`, `FxMaterialProperty` (anime une propriété de matériau), `FxPointLight`, `FxCameraShake`, `FxEntityColor`…

### 2.2 Réseau ✅
- `FxPlay(go, …)` dans une `AbilityInstance` : **local**. Comme l'`AbilityInstance` est un objet réseau créé par le serveur puis répliqué, son `OnCreate` tourne aussi sur chaque client, qui joue donc `startEffect` lui-même (`AbilityInstance.cs` l.259-260).
- `FxPlayNetworked(go, entity)` (ex. `fxHitMain` à l'impact, exécuté sur le serveur seulement) → `DewEffect.PlayNetworked` → `NetworkServer.SendToAll(PlayAttachedEffectMessage { parent = NetworkIdentity, pathId, entity })`. Le client retrouve l'effet par **`pathId` = chemin de l'enfant dans le prefab** (`ResolvePathById`) puis le joue localement.
- Conséquence : **un effet ajouté comme enfant d'un prefab que tous les joueurs ont à l'identique est synchronisé gratuitement.** C'est le cas de nos clones (Briar est enregistré à l'exécution par le mod, à l'identique chez chaque joueur qui a la même version du mod).

### 2.3 Les attaques de base ✅
- `MeleeAttackInstance.OnCreate` oriente l'instance vers la cible, **met à l'échelle `startEffect`/`startEffectNoStop`/`endEffect` selon la portée de l'attaque** (`ProcessRange(1)`), puis (serveur) cherche les cibles ; `OnHit` joue `fxHitMain` sur la cible principale et `fxHitSub` sur les secondaires.
- L'attaque de Briar (`At_Briar_Attack` → `Ai_Briar_Attack` / `Ai_Briar_Attack_Crit`) est un **clone à l'exécution** de celle de Vesper (`Ai_Atk_VesperMace[_Crit]`) : elle porte donc encore les effets de Vesper dans ces champs.

---

## 3. Intégration dans le mod (✅ validée en jeu le 2026-12-13, `mods/Briar/BriarVfx.cs`)

**Ce qui a été fait** (le plan initial suit) :
- Bundle `assets/briar_vfx.bundle` : copies des prefabs sans le script de prévisualisation + `briar_vfx_uv.txt` (réglages de défilement), lus par le mod. Le shader URP *Particles/Unlit* du bundle s’affiche tel quel en jeu ✅ (`briar_fx_shader` bascule sur `Dew/Dew Particles Unlit` si besoin).
- **Traînée** : jouée en local par `Ai_Briar_Attack.OnCreate` (toutes les machines, au moment du coup), variante choisie d’après le dernier clip joué par l’animateur de Briar (patch de `EntityAnimation.UserCode_RpcPlayAbilityAnimation…`). Les visuels de Vesper (`startEffect`…) sont coupés (particules, rendus, lumières), le son et la secousse restent.
- **Impact** : notre prefab est ajouté **dans** `fxHitMain`/`fxHitSub` (joués par le serveur pour tous, par chemin) ; sans cible, il est joué en local 1,2 m devant Briar.
- **Pièges vérifiés en jeu** : (1) le shader de particules ignore `_BaseMap_ST` → défilement par les UV du maillage ; (2) un effet n’est placé sur sa cible que par un composant `IAttachableToEntity` : ajouter `FxAttachToEntity` (ceux de Vesper étaient sur ses enfants coupés) ; (3) `playOnAwake = false` sur les particules rangées dans un prefab du jeu, sinon elles partent dès que l’objet s’active (impact en double sur Briar) ; (4) taille finale ×1,25 (`scale` des fiches) pour la lisibilité.

### Plan initial

1. **Bundle** : nos prefabs d'effets dans un bundle à part (`briar_vfx.bundle`) ou dans `briar.bundle` (même script de build).
2. **Test** : commande console `briar_fx <nom>` qui fait `DewEffect.PlayNew(prefab, hero)` sur notre héros, en local.
3. **Branchement** : au moment de l'enregistrement de Briar (`BriarRegistry`), instancier nos prefabs **comme enfants** des clones `Ai_Briar_Attack` / `_Crit` et les mettre dans `startEffect` (traînée de l'arme) et `fxHitMain`/`fxHitSub` (impact sur la cible), à la place de ceux de Vesper. Le réseau suit tout seul (§2.2).
4. **Variantes** : LoL alterne plusieurs traînées (`Swipe_01..06`) selon le clip d'attaque. L'attaque du jeu n'a que 2 entrées d'animation ; on choisira la traînée en même temps que le clip (`BriarAnimations`, patch de `ResolveAbilityClip`), localement.
5. **Composants du jeu dans le bundle** ❓ : un MonoBehaviour du mod ne peut pas être référencé par un bundle (le mod est chargé sous un nom d'assembly changeant). Les comportements nécessaires (`FxAttachToEntity`, défilement d'UV…) sont donc **ajoutés par le mod à l'exécution**. Alternative non testée : copier localement `Dew.Core.dll` dans le projet Unity pour poser directement les composants du jeu (jamais versionné).

### Tests à faire en jeu, dans l'ordre
1. Un Particle System URP *Particles/Unlit* venant du bundle s'affiche-t-il ? (sinon : remplacement par `Dew/Dew Particles Unlit`, voir §1)
2. Additif et alpha rendent-ils comme dans Unity (le jeu a du bloom et un étalonnage de couleurs : les additifs peuvent saturer) ?
3. Taille : comparer la traînée au corps de Briar.

---

## 4. Correspondance LoL (`VfxEmitterDefinitionData`) → Unity Particle System

| LoL | Unity | Remarque |
|---|---|---|
| `isSingleParticle: true` + `rate` | Emission : 1 rafale (burst) de 1 particule à t=0, `rateOverTime` = 0 | |
| `lifetime` (émetteur) | `main.duration` | absent = émetteur infini (boucle) |
| `particleLifetime` | `main.startLifetime` | |
| `particleLinger` | temps où l'émetteur reste vivant après la fin ; ignoré (sauf durée du prefab) | |
| `birthScale0` / `scale0` (×0,01) | `startSize3D` / `sizeOverLifetime` | taille d'un quad LoL = 2 × scale (rayon) 🔶 |
| `birthColor` / `Color` (dynamics `times`/`values`) | `startColor` / `colorOverLifetime` (dégradé) | temps normalisés 0-1 sur la vie de la particule |
| `blendMode: 1` | Transparent, Blending **Alpha** | |
| `blendMode: 4` | Transparent, Blending **Additive** | |
| `blendMode` 0/2/3/5 | opaque / prémultiplié / écran / soustractif 🔶 | à confirmer au cas par cas |
| `texture` | `_BaseMap` (PNG à côté du `.tex`) | |
| `texDiv: {c, l}` | Texture Sheet Animation (colonnes, lignes) | + `frameRate`/`startFrame` |
| `texAddressModeBase: 3` | Wrap Mode **Clamp** 🔶 (sinon Repeat) | |
| `birthUVOffset`, `particleUVScrollRate` | défilement d’UV : **non géré par URP Particles/Unlit** (ni par `Dew/Dew Particles Unlit`) : ils ignorent `_BaseMap_ST` ✅. On fait défiler les **UV d’une copie du maillage** (`BriarFxUvScroll`, Unity) ; le mod fera de même en jeu | essentiel pour les traînées d'arme |
| `primitive: VfxPrimitiveMesh` (`.scb`) | Renderer en mode **Mesh** avec le maillage converti | les `.scb` doivent être fournis |
| `erosionMapName` (dissolution) | non géré : approché par un fondu d'alpha | |
| `textureMult` (2e texture multipliée) | non géré par Particles/Unlit : approché | |
| `disableBackfaceCull: true` | Render Face = Both | |
| `particleIsLocalOrientation` | `renderMode` Mesh, alignement **Local** | |
| `birthRotation0` (degrés, XYZ) | `startRotation3D` (radians dans l'API) | repère LoL : X inversé par rapport à Unity 🔶 |
| `pass` | `renderer.sortingFudge` / ordre de tri | ordre de dessin dans le système |
| `importance` | ignoré (niveau de détail LoL) | |

Repère : LoL est en main gauche (X inversé) ; la conversion glb a déjà retourné le modèle. Les maillages `.scb` et les positions d’effets subissent la même inversion de X. ✅ Les maillages de traînée sont modélisés vers l’avant (+Z) comme le modèle, mais LoL leur applique une rotation Y de -180° : en Unity cela les met derrière Briar, donc le générateur ajoute 180° (`MeshYawFix`, vérifié sur les captures le 2026-12-13).

---

## 5. Fichiers clés

- `decompiled/Dew.Core/DewEffect.cs` : lecture, pool, réseau (`PlayNetworked`, `HandleEffectMessage`), qualité (`BakeQualityScaling`).
- `decompiled/Dew.Core/AbilityInstance.cs` l.53-57, 259, 548 : `startEffect`/`endEffect`.
- `decompiled/Dew.Core/MeleeAttackInstance.cs` : attaque de mêlée, `fxHitMain`/`fxHitSub`, mise à l'échelle par la portée.
- `decompiled/Dew.Core/Fx*.cs` : composants d'effets (`FxAttachToEntity`, `FxParticleSystem`, `FxMaterialProperty`…).
- `references/Yone/src/YoneBasicAttackVfxReplication.cs` : un mod qui synchronise ses propres effets d'attaque par `NetworkMessage` (alternative au §2.2, plus lourde).
- Données LoL : `assets-source/briar/data/characters/briar/skins/skin0.py` (définitions des effets du skin de base), `assets-source/briar/assets/characters/briar/skins/base/particles/*.png`.
- Fiches par effet : `docs/vfx/<effet>.md` (source de vérité de chaque réglage).
