# Briar_Base_Z_Frenzy_Daggers_Spawn

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Apparition des dagues : flashs, éclats de gemme.

- **Quand** : au lancement de Blood Frenzy, avec `W_Frenzy_Activate`.
- **Où** : sur Briar (racine).
- **Branchement dans le mod** : lancement du W.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `impactStones` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 6 d'un coup | 0.6 | ×2 2 2 | 0.7115 0.7115 0.7115 1 |
| 2 | `flashAdd` | quad | `briar_base_flash02` | additive | 1 d'un coup | 0.1333 | 0.6 0.6 | 1 1 1 1 |
| 3 | `flashBlend` | quad | `briar_base_flash02` | alpha | 2 d'un coup | 0.1333 | 0.6 0.6 | 1 1 1 1 |
| 4 | `GlowFlash1` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.25 | 3.4 3.4 | 0.92 0.4052 0.27 1 |
| 5 | `bright_flash` | quad | `briar_base_e_tar_alpha1` | alpha | 1 d'un coup | 0.26 | 0.8 0.8 | 0.9615 0.9615 0.9615 1 |
| 6 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.4 | 1.2 1 | 0.31 0.31 0.31 0.73 |
| 9 | `bright_flash1` | quad | `briar_base_commonflare` | additive | 2 d'un coup | 0.2 | 0.2 0.2 | 0.9379 0.5037 0.5272 1 |
| 10 | `darkBacker` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | 0.36 | 1.2 1.2 | 0.75 0.09 0.18 0.44 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.
- Les deux émetteurs `TrailBlend` / `TrailBlend1` (`VfxPrimitiveArbitraryTrail`) sont retirés : le générateur ne sait pas faire de traînée libre.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Z_Frenzy_Daggers_Spawn
attach: caster
anims: W_Cast
scale: 1.25

emitter: impactStones
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 6
  countRandom: 0.5..1
  lifetime: 0.6
  lifetimeRandom: 0.5..1
  linger: 1
  size: 2 2 2
  sizeRandom: x=0.7..1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.7115 0.7115 0.7115 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 4 0 0
  acceleration: 0 -0.1 0
  spawn: sphere 0.2 radial
  flipbook: 4 4 frames=16 random

emitter: flashAdd
  shape: quad
  texture: briar_base_flash02
  blend: additive
  order: 100
  emitterDuration: 1
  burst: 1
  lifetime: 0.1333
  linger: 1
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1 y=0.7..1
  sizeCurve: 0=0 0 0 | 0.15=3 3 3 | 0.5=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  facing: local
  rotation: 360 0 1
  rotationRandom: x=0..1

emitter: flashBlend
  shape: quad
  texture: briar_base_flash02
  blend: alpha
  order: 90
  emitterDuration: 1
  burst: 2
  lifetime: 0.1333
  linger: 1
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1 y=0.7..1
  sizeCurve: 0=0 0 0 | 0.15=3 3 3 | 0.5=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  facing: local
  rotation: 360 0 1
  rotationRandom: x=0..1

emitter: GlowFlash1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 600
  burst: 1
  lifetime: 0.25
  size: 3.4 3.4 3.4
  color: 0.92 0.4052 0.27 1
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera

emitter: bright_flash
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: alpha
  order: 200
  emitterDuration: 1
  burst: 1
  lifetime: 0.26
  size: 0.8 0.8 0.8
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.9615 0.9615 0.9615 1
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 105
  emitterDuration: 0.2
  delay: 0.1
  burst: 5
  lifetime: 0.4
  lifetimeRandom: 0.8..1
  size: 1.2 1 0.02
  sizeRandom: x=0.3..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.31 0.31 0.31 0.73
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 5 0 0
  drag: 4 4 4
  spawn: sphere 0.1 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: bright_flash1
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 805
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 0.2 0.2 0.2
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.9379 0.5037 0.5272 1
  facing: camera

emitter: darkBacker
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  emitterDuration: 0.35
  burst: 1
  lifetime: 0.36
  lifetimeRandom: 1..1.1
  size: 1.2 1.2 1.2
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 0.75 0.09 0.18 0.44
  colorCurve: 0.1335=0.6602 0.5307 0.5414 1 | 0.6108=0.2922 0.0886 0.1517 0.6078 | 0.9886=0.1658 0 0.0843 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_poof_dissolve curve 0.005=0.0423 | 0.1174=0.3122 | 0.3508=0.6246 | 0.995=0.9037
  textureMult: briar_base_e_tar_alpha
```
