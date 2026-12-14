# Briar_Base_Q_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-14)

## Résumé

Impact du Q *Head Rush* au sol sous la cible : tache sombre et anneaux au sol, cône de fumée rouge sombre, contour bruité, pointes, souffle et étincelles.

- **Quand** : impact du Q (fin du bond, `Ai_Briar_Q.OnFinish`).
- **Où** : au sol sous la cible (`targetGround`).
- **Branchement dans le mod** : remplace `chompHitEffect` (joué par le serveur, vu par tous), avec le son `q_impact`.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `CenterDarkCore` | quad | `briar_base_hardmask` | alpha | 1 d'un coup | 0.5 | 2 2 | 0.1765 0.0314 0.1059 1 |
| 2 | `DarkBG_Blend` | quad | `briar_base_hardmask` | alpha | 1 d'un coup | 0.3 | 2.5 2.5 | 1 1 1 1 |
| 3 | `DarkBG_Blend1` | quad | `briar_base_hardmask` | alpha | 2 d'un coup | 0.3 | 2.8 2.8 | 1 1 1 0.79 |
| 4 | `Med` | maillage `syndra_base_w_2021_dustmesh` | `briar_q_meshedge` | alpha | 1 d'un coup | 0.5 | ×1.4 6.5 1.4 | 0.9322 0.9322 0.9322 1 |
| 5 | `Inside_REd` | maillage `syndra_base_w_2021_dustmesh_inverted` | `briar_q_meshedge` | alpha | 1 d'un coup | 0.5 | ×1.4 5.5 1.4 | 1 1 1 1 |
| 6 | `highlightBlue` | quad | `briar_base_alpha_backdrop` | additive | 3 d'un coup | 0.2 | 3 3 | 1 1 1 1 |
| 7 | `Core1` | maillage `briar_base_z_firecore` | `briar_base_ripple` | additive | 3 d'un coup | 0.5 | ×18 30 1 | 0.9461 0.5279 0.805 1 |
| 8 | `Inside_REd1` | maillage `syndra_base_w_2021_dustmesh_inverted` | `briar_q_meshedge` | additive | 1 d'un coup | 0.5 | ×1.4 5.5 1.4 | 1 1 1 1 |
| 9 | `Outline_Noise` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_horizontaledge` | alpha | 6 d'un coup | 1 | ×12 12 1 | 0.3686 0.0549 0.2039 1 |
| 10 | `Spikes_Edge_Dark1` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 15 d'un coup | 0.5 | 5 1 | 0.2859 0.2859 0.2859 1 |
| 11 | `Outline_Noise3` | maillage `briar_base_r_centeredge` | `briar_base_r_trail_sharpshapes` | alpha | 6 d'un coup | 1.4 | ×12 12 1 | 0.5873 0.5873 0.5873 1 |
| 12 | `flash_LargeGroundGlow2` | quad | `briar_base_hardmask` | additive | 2 d'un coup | 0.3 | 2 2 | 1 1 1 1 |
| 13 | `SmokeHeat1` | quad étiré (vitesse) | `briar_base_q_blastshapes` | additive | 25/s | 0.1 | 17 9 | 1 1 1 1 |
| 14 | `Sparks` | quad étiré (vitesse) | `briar_base_flash02` | additive | 5 d'un coup | 0.3 | 0.6 0.8 | 1 1 1 1 |

Durée totale estimée : **1.4 s**.

## Conversion et approximations

- `DarkBG_Blend`, `DarkBG_Blend1` : décalques au sol (`ground: true`).
- `Med`, `Inside_REd`, `Inside_REd1` : `texDiv 0.33 1` → `uvScale: 3 1` (texture répétée 3 fois autour du maillage).
- `SmokeHeat1` : `VfxPrimitiveRay` approché par un quad étiré.
- `erosion` (dissolution) non reproduite.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, `scale: 1.25`, TODO traités (voir ci-dessus) |
| 2026-12-14 | « Validé » (Unity), « ça fonctionne » (jeu, solo) | branché : `BriarQFx` (lancement `Ai_Briar_Q.OnCreate`, impact `OnFinish`, envoyé par l'hôte) ; statut ✅ |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Q_Tar
attach: targetGround
anims: Spell1_MidExit
scale: 1.25

emitter: CenterDarkCore
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: -99
  emitterDuration: 1
  delay: 0.04
  burst: 1
  lifetime: 0.5
  linger: 10.35
  size: 2 2 2
  sizeCurve: 0=1 1 1 | 1=0.8 0.8 0.8
  color: 0.1765 0.0314 0.1059 1
  colorCurve: 0=1 1 1 1 | 0.5=1 0.3529 0.3059 1 | 1=1 0.0745 0.0745 0
  facing: camera
  rotation: 90 1 0
  rotationRandom: y=1..360
  erosion: briar_base_e_proj_secondary_alpha1 curve 0=0.4 | 1=1

emitter: DarkBG_Blend
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 1
  burst: 1
  lifetime: 0.3
  size: 2.5 2.5 2.5
  sizeCurve: 0=1 1 1 | 1=1.5 1.5 1.5
  color: 1 1 1 1
  colorCurve: 0=0.1412 0.0745 0.0797 1 | 1=0.1412 0.0745 0.0909 0
  facing: camera
  rotation: 90 0 0

emitter: DarkBG_Blend1
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: 1
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 1
  burst: 2
  lifetime: 0.3
  size: 2.8 2.8 2.8
  sizeCurve: 0=0.5 0.5 0.5 | 1=1 1 1
  color: 1 1 1 0.79
  colorCurve: 0=1 0.3608 0.7337 1 | 0.3=0.6078 0.1569 0.2789 1 | 0.535=0.1412 0.075 0.0745 1 | 1=0.1412 0.0745 0.08 0
  facing: camera
  rotation: 90 0 0

emitter: Med
  shape: mesh syndra_base_w_2021_dustmesh
  texture: briar_q_meshedge
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 1
  lifetime: 0.5
  size: 1.4 6.5 1.4
  sizeCurve: 0=0.6 1.5 0.6 | 0.3=0.9 1.8 0.9 | 1=1.05 0 1.05
  color: 0.9322 0.9322 0.9322 1
  colorCurve: 0=0.3176 0.0486 0.1742 1 | 0.3=0.2941 0.0219 0.1489 1 | 0.5844=0.1898 0.0284 0.1072 1 | 1=0.098 0.0745 0.1412 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..360
  uvScale: 3 1  # LoL texDiv 0.33 1 (texture repeated 3 times around the mesh)

emitter: Inside_REd
  shape: mesh syndra_base_w_2021_dustmesh_inverted
  texture: briar_q_meshedge
  blend: alpha
  order: 4
  emitterDuration: 1
  burst: 1
  lifetime: 0.5
  size: 1.4 5.5 1.4
  sizeCurve: 0=0.6 1.5 0.6 | 0.3=0.9 1.8 0.9 | 1=1.05 0 1.05
  color: 1 1 1 1
  colorCurve: 0=0.7314 0.1131 0.2438 1 | 0.3=0.554 0.0539 0.2567 1 | 0.862=0.1412 0.0747 0.088 1 | 1=0.098 0.0745 0.1412 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..360
  uvScale: 3 1  # LoL texDiv 0.33 1 (texture repeated 3 times around the mesh)

emitter: highlightBlue
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 2500
  emitterDuration: 2
  burst: 3
  lifetime: 0.2
  size: 3 3 3
  color: 1 1 1 1
  colorCurve: 0=0.8903 0.259 0.9297 0 | 0.2034=0.8903 0.259 0.9297 1 | 1=0.714 0 0.101 0
  facing: camera
  offset: 0 0.5 0.15  # Legacy emitOffset 0 50 15

emitter: Core1
  shape: mesh briar_base_z_firecore
  texture: briar_base_ripple
  blend: additive
  order: 6
  emitterDuration: 1
  burst: 3
  lifetime: 0.5
  linger: 11
  size: 18 30 1
  sizeCurve: 0=1 1 1 | 1=0.7 1 1
  color: 0.9461 0.5279 0.805 1
  colorCurve: 0=1 1 1 0 | 0.0247=1 1 1 1 | 1=1 1 1 0
  facing: local
  offset: 0 -0.3 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_e_charge_decal_alpha1

emitter: Inside_REd1
  shape: mesh syndra_base_w_2021_dustmesh_inverted
  texture: briar_q_meshedge
  blend: additive
  order: 5
  emitterDuration: 1
  burst: 1
  lifetime: 0.5
  size: 1.4 5.5 1.4
  sizeCurve: 0=0.6 1.5 0.6 | 0.3=0.9 1.8 0.9 | 1=1.05 0 1.05
  color: 1 1 1 1
  colorCurve: 0=0.9314 0.1895 0.1312 1 | 0.3=0.9169 0.0752 0.1291 1 | 0.7211=0.1412 0.0748 0.088 0.4054 | 1=0.098 0.0745 0.1412 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..360
  uvScale: 3 1  # LoL texDiv 0.33 1 (texture repeated 3 times around the mesh)
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Outline_Noise
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_horizontaledge
  blend: alpha
  order: -101
  emitterDuration: 3
  burst: 6
  lifetime: 1
  linger: 1
  size: 12 12 1
  sizeCurve: 0=0.75 0.75 1 | 1=0.75 0.75 1
  color: 0.3686 0.0549 0.2039 1
  colorCurve: 0.2024=1 1 1 1 | 0.3443=1 1 1 0
  facing: local
  rotation: 90 0 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.5
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2

emitter: Spikes_Edge_Dark1
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: -200
  emitterDuration: 0.2
  burst: 15
  lifetime: 0.5
  lifetimeRandom: 0.1..1.25
  linger: 10.55
  size: 5 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=0.6 0.6 1 | 1=0.48 0.6 0
  color: 0.2859 0.2859 0.2859 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 4 5 0
  velocityRandom: x=0.7..1.5
  drag: 4 4 4
  offset: 0.7 0 0  # Legacy emitOffset 70 0 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Outline_Noise3
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: -101
  emitterDuration: 3
  burst: 6
  lifetime: 1.4
  linger: 1
  size: 12 12 1
  sizeCurve: 0=0.75 0.75 1 | 1=0.75 0.75 1
  color: 0.5873 0.5873 0.5873 1
  colorCurve: 0=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.65
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: flash_LargeGroundGlow2
  shape: quad
  texture: briar_base_hardmask
  blend: additive
  order: -5
  emitterDuration: 0.1
  burst: 2
  lifetime: 0.3
  size: 2 2 2
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=1.1 1.1 1.1
  color: 1 1 1 1
  colorCurve: 0=1 0.8902 0.7569 0 | 0.05=1 0.7255 0.3412 1 | 0.2=1 0.51 0.32 0.4 | 1=1 0.3373 0.1176 0
  facing: camera
  rotation: 90 0 0
  doubleSided: true

emitter: SmokeHeat1
  shape: stretched
  texture: briar_base_q_blastshapes
  blend: additive
  order: 5
  # LoL VfxPrimitiveRay: approximated as a stretched quad along its velocity
  emitterDuration: 0.1
  rate: 25
  lifetime: 0.1
  size: 17 9 0.02
  sizeRandom: x=-1..1 y=1..1.25
  sizeCurve: 0=0.5 0.78 1 | 1=0 1.56 1
  color: 1 1 1 1
  colorCurve: 0=1 0.3778 0.6997 1 | 0.4=1 0 0.7778 1 | 0.8=1 0.0196 0.2319 0.4353 | 1=0.1373 0 0 0
  facing: velocity
  rotation: -90 0 0
  velocity: 0 0 0
  velocityRandom: x=0.9..1
  drag: 3 5 3
  offset: 0 -0.6 0  # Legacy emitOffset 0 -60 0
  flipbook: 2 2 frames=4 random

emitter: Sparks
  shape: stretched
  texture: briar_base_flash02
  blend: additive
  order: 10
  emitterDuration: 1
  burst: 5
  lifetime: 0.3
  lifetimeRandom: 0.2..1
  linger: 0.5
  size: 0.6 0.8 0
  sizeRandom: x=-1..1 y=0.5..1.5
  sizeCurve: 0=2 2 0 | 1=0.2 0.2 0.1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.5=1 0.7472 0.549 1 | 1=1 0.1295 0 1
  facing: velocity
  velocity: 0 10.5 0
  drag: 1.5 1.5 1.5
  spawn: sphere 0.25  # Box 50 50 50
```
