# Briar_Base_R_Cas_Mis

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

DÃ©part de l'hÃ©molithe : Ã©clats, souffle et traÃ®nÃ©es vers l'avant.

- **Quand** : lancement du R : coup de pied dans l'hÃ©molithe, Ã  la fin du temps de lancement (1 s), dÃ©but du clip `Spell4_Cast`
- **Où** : devant Briar, au dÃ©part du projectile
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Cast`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Sparks` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 20/s | 0.3 | 0.4 0.4 | 1 1 1 1 |
| 2 | `windNoise_polar_add` | maillage `briar_base_e_mouth_polarcyl` | `briar_base_e_mouth_charge_alpha6b` | additive | 2 d'un coup | 0.4 | ×0.5 0.5 0.5 | 1 1 1 1 |
| 3 | `Sphere_DarkBG` | maillage `briar_base_r_centeredge` | `briar_base_r_cas_outline` | alpha | 2 d'un coup | 1 | ×5 5 4 | 0.9961 0.0941 0.3002 1 |
| 4 | `Sphere_DarkBG1` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_outline` | additive | 3 d'un coup | 1 | ×4.7 4.7 4 | 0.9787 0.2862 0.5024 1 |
| 5 | `Sphere_DarkBG2` | maillage `briar_base_r_centeredge` | `briar_base_r_mis_outline` | alpha | 3 d'un coup | 1 | ×5.2 5.2 4 | 0.4627 0.0835 0.2542 0.502 |
| 6 | `Sphere_DarkBG3` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_outline` | alpha | 2 d'un coup | 1 | ×5 5 4 | 0.1247 0 0.0061 1 |
| 7 | `Flash_BrightCore` | quad | `briar_r_flashes` | additive | 20/s | 0.2 | 0.5 0.5 | 0.9216 0.477 0.7215 1 |
| 8 | `Flash_Mid` | quad | `briar_r_flashes` | alpha | 30/s | 0.2 | 0.6 0.6 | 1 0.4266 0.5772 1 |
| 9 | `Flash_BG` | quad | `briar_r_flashes` | alpha | 30/s | 0.2 | 1.1 1.1 | 0.2306 0.2306 0.2306 1 |
| 10 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5/s | 0.5 | 4 1 | 1 1 1 1 |
| 11 | `Flash` | quad | `briar_r_flashes_rays` | additive | 40/s | 0.2 | 1.56 1.56 | 1 1 1 0.58 |
| 12 | `EnergyRing_Out` | maillage `briar_base_r_praxismesh` | `briar_base_r_praxis` | alpha | 2 d'un coup | 0.9 | ×0.95 0.95 0.95 | 0.1714 0.1714 0.1714 1 |
| 13 | `shockwaves` | maillage `briar_base_r_smokeringmesh` | `briar_base_r_smokering_t` | alpha | 1 d'un coup | 1.3 | ×2 2 10 | 0.59 0.59 0.59 1 |
| 14 | `shockwaves1` | maillage `briar_base_r_smokeringmesh` | `briar_base_r_smokering_t` | alpha | 1 d'un coup | 2 | ×2 2 6 | 0.59 0.59 0.59 1 |
| 15 | `shockwaves2` | maillage `briar_base_r_smokeringmesh` | `briar_base_r_smokering_t` | alpha | 1 d'un coup | 1.2 | ×1.5 1.5 6 | 0.55 0.55 0.55 1 |
| 17 | `Flash_Vert_BG` | quad | `briar_base_lensflare` | alpha | 1 d'un coup | 0.3 | 12 12 | 1 1 1 1 |
| 18 | `Flash_Vert_FG` | quad | `briar_base_lensflare` | additive | 4 d'un coup | 0.3 | 12 12 | 1 1 1 1 |
| 19 | `Flash_Hori_BG` | quad | `briar_base_lensflare` | alpha | 4 d'un coup | 0.3 | 8 16 | 1 1 1 1 |
| 20 | `Flash_Hori_FG` | quad | `briar_base_lensflare` | additive | 2 d'un coup | 0.3 | 6 12 | 1 1 1 1 |
| 21 | `Cast_Towards` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 40 d'un coup | 0.3 | 0.6 0.6 | 1 1 1 1 |
| 22 | `Cast_Towards1` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 3 d'un coup | 0.3 | 0.6 0.6 | 1 1 1 1 |
| 23 | `Projected` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.3 | 9.6 9.6 | 0.89 0.282 0 0.8588 |
| 24 | `GlowFlash` | quad | `vex_base_ba_land_glow` | alpha | 1 d'un coup | 0.2 | 3 3 | 1 0.2 0.2127 0.4706 |
| 25 | `Core_OverlayNoise` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | additive | 2 d'un coup | 0.7 | ×7 7 50 | 0.9089 0.1089 0.1032 1 |
| 26 | `Core_Mid` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | alpha | 1 d'un coup | 0.7 | ×7 7 50 | 0.69 0.42 0.45 1 |
| 28 | `Spikes_Edge_Dark1` | quad étiré (vitesse) | `briar_base_r_flashshapes_hard` | additive | 1 d'un coup | 0.2 | 5 3 | 0.9316 0.5727 0.701 1 |
| 29 | `Spikes_Edge_Dark2` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.4 | 4 1 | 0.4025 0.146 0.2681 1 |
| 30 | `Lingering` | quad | `briar_base_e_mouth_charge_alpha6` | additive | 1 d'un coup | 0.7 | 5 3 | 1 1 1 0.1 |
| 31 | `Lingering1` | quad | `briar_base_e_mouth_charge_alpha6` | additive | 1 d'un coup | 1.2 | 8 6 | 1 1 1 0.1 |
| 32 | `Debris` | quad | `briar_base_e_rocks_alpha` | alpha | 20 d'un coup | 0.5 | 0.2 0.2 | 0.9336 0.916 0.9043 1 |

Durée totale estimée : **2.4 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `Debris` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `EnergyRing_Out`.
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `Distortion_Scream`, `Distort`.
- Hauteur des émetteurs ramenée de 1-1,5 m à 0,8 m (hauteur de départ du projectile) : anneaux en plaque au-dessus de la tête sur la capture.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Cas_Mis
attach: caster
anims: Spell4_Cast
scale: 1.25

emitter: Sparks
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 520
  emitterDuration: 1
  delay: 0.7
  rate: 20
  lifetime: 0.3
  lifetimeRandom: 0.5..1.2
  linger: 2
  size: 0.4 0.4 0.4
  sizeRandom: x=0.7..1.2
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 0.5544 0.5216 1 | 1=1 0.02 0.5995 1
  facing: velocity
  rotation: 90 90 0
  velocity: 1 1 20
  velocityRandom: x=-1..1 y=-0.1..1 z=-1..1
  drag: 4 2 4
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  spawn: sphere 0.1 radial

emitter: windNoise_polar_add
  shape: mesh briar_base_e_mouth_polarcyl
  texture: briar_base_e_mouth_charge_alpha6b
  blend: additive
  order: 2
  emitterDuration: 2
  delay: 0.7
  burst: 2
  lifetime: 0.4
  size: 0.5 0.5 0.5
  sizeCurve: 0=0.3065 0.3065 0.3065 | 0.313=0.8337 0.8337 0.8337 | 0.4512=1.3896 1.3896 1.3896 | 1.0034=3.2832 3.2832 3.2832
  color: 1 1 1 1
  colorCurve: 0.0115=0 0 0 0 | 0.1621=1 1 1 1 | 1=1 1 1 0
  facing: local
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvScroll: -0.0102=0 1.5876 | 0.6012=0 2.2831 | 1.0051=0 3.6268
  uvScale: 2 0.5
  textureMult: briar_base_e_mouth_charge_alpha5

emitter: Sphere_DarkBG
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_cas_outline
  blend: alpha
  order: 201
  emitterDuration: 3
  delay: 0.7
  burst: 2
  lifetime: 1
  size: 5 5 4
  sizeCurve: 0=0.6 0.24 0.5 | 0.25=1.8 1.8 1.5 | 0.7=2.04 2.04 1.7 | 1=2.16 2.16 1.8
  color: 0.9961 0.0941 0.3002 1
  colorCurve: 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true

emitter: Sphere_DarkBG1
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_outline
  blend: additive
  order: 200
  emitterDuration: 3
  delay: 0.7
  burst: 3
  lifetime: 1
  size: 4.7 4.7 4
  sizeCurve: 0=0.5 0.2 0.5 | 0.25=1.5 1.5 1.5 | 0.3068=1.4911 1.4911 1.4911 | 0.5726=1.3149 1.3149 1.3149
  color: 0.9787 0.2862 0.5024 1
  colorCurve: 0=1 1 1 1 | 0.2=1 1 1 1 | 0.4=0.8778 0.1071 0.1496 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0 -0.5
  uvScroll: 0=0 -1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true

emitter: Sphere_DarkBG2
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_mis_outline
  blend: alpha
  order: 100
  emitterDuration: 3
  delay: 0.7
  burst: 3
  lifetime: 1
  size: 5.2 5.2 4
  sizeCurve: 0=0.7 0.28 0.5 | 0.25=2.1 2.1 1.5 | 0.7=2.38 2.38 1.7 | 1=2.52 2.52 1.8
  color: 0.4627 0.0835 0.2542 0.502
  colorCurve: 0=1 1 1 1 | 0.2=1 1 1 1 | 0.4=0.8778 0.1071 0.1496 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0 -0.5
  uvScroll: 0=0.2 -1
  uvScale: 1 0.5
  flipV: true
  doubleSided: true

emitter: Sphere_DarkBG3
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_outline
  blend: alpha
  order: -1
  emitterDuration: 3
  delay: 0.7
  burst: 2
  lifetime: 1
  size: 5 5 4
  sizeCurve: 0=0.575 0.23 0.575 | 0.25=1.725 1.725 1.725 | 0.7=1.955 1.955 1.955 | 1=2.07 2.07 2.07
  color: 0.1247 0 0.0061 1
  colorCurve: 0.3=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1
  uvScale: 3 0.5
  flipV: true
  doubleSided: true

emitter: Flash_BrightCore
  shape: quad
  texture: briar_r_flashes
  blend: additive
  order: 512
  emitterDuration: 1.2
  delay: 0.7
  rate: 20
  lifetime: 0.2
  linger: 0.2
  size: 0.5 0.5 0.5
  sizeRandom: x=0.5..1.2
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 0.9892=0 0 0
  color: 0.9216 0.477 0.7215 1
  colorCurve: 0=1 1 1 0 | 0.0929=1 1 1 1 | 0.8639=1 1 1 1 | 1=1 0.8336 0.5962 0
  facing: local
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  flipbook: 2 2 frames=3 random

emitter: Flash_Mid
  shape: quad
  texture: briar_r_flashes
  blend: alpha
  order: 511
  emitterDuration: 1.2
  delay: 0.7
  rate: 30
  lifetime: 0.2
  linger: 0.2
  size: 0.6 0.6 0.6
  sizeRandom: x=0.5..1.2
  sizeCurve: 0=0 0 0 | 0.1=1.5 1.5 1.5 | 0.9892=0 0 0
  color: 1 0.4266 0.5772 1
  colorCurve: 0=1 1 1 0 | 0.0929=1 1 1 1 | 0.8639=0.8848 0.3149 0.7475 1 | 1=0.7422 0.3534 1 0
  facing: local
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  flipbook: 2 2 frames=3 random

emitter: Flash_BG
  shape: quad
  texture: briar_r_flashes
  blend: alpha
  order: -1
  emitterDuration: 1.2
  delay: 0.7
  rate: 30
  lifetime: 0.2
  linger: 0.2
  size: 1.1 1.1 1.1
  sizeRandom: x=0.5..1.2
  sizeCurve: 0=0 0 0 | 0.1=1.5 1.5 1.5 | 0.9892=0 0 0
  color: 0.2306 0.2306 0.2306 1
  colorCurve: 0=1 1 1 0 | 0.0929=1 1 1 1 | 0.8639=0.8848 0.3149 0.7475 1 | 1=0.7422 0.3534 1 0
  facing: local
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  flipbook: 2 2 frames=3 random

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 510
  emitterDuration: 1.2
  delay: 0.7
  rate: 5
  lifetime: 0.5
  lifetimeRandom: 0.5..1.25
  linger: 10.55
  size: 4 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=0.7 0.7 1 | 1=0.56 0.7 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 2.5 2.5 2.5
  velocityRandom: x=0.7..1.5
  drag: 4 4 4
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  spawn: cylinder 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Flash
  shape: quad
  texture: briar_r_flashes_rays
  blend: additive
  order: 111
  emitterDuration: 1.2
  delay: 0.7
  rate: 40
  lifetime: 0.2
  lifetimeRandom: 1..2
  linger: 1
  size: 1.56 1.56 1.56
  sizeRandom: x=0.4..2
  sizeCurve: 0=0 0 0 | 0.3863=1.05 1.05 1.05 | 0.9892=1.2 1.2 1.2
  color: 1 1 1 0.58
  colorCurve: 0=1 0.4706 0.8902 0 | 0.0569=1 0.4706 0.8902 0.9755 | 0.3851=1 0.4706 0.8902 0.2647 | 1=1 0.4706 0.8902 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: EnergyRing_Out
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_r_praxis
  blend: alpha
  order: 9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  delay: 0.7
  burst: 2
  lifetime: 0.9
  lifetimeRandom: 0.5..1
  linger: 10.6
  size: 0.95 0.95 0.95
  color: 0.1714 0.1714 0.1714 1
  colorCurve: 0=1 0.5451 0.4549 1 | 0.2=1 0 0.0582 0.502 | 0.6=0.2824 0.0706 0.1129 0.502 | 1=0.1412 0.0799 0.0745 0
  facing: local
  rotation: 0 1 0
  rotationRandom: x=360..360 y=0..360
  velocity: 0 -1 0
  offset: 0 0.5 -0.25
  uvOffset: 0 -0.1
  uvScroll: 0=0 2
  doubleSided: true

emitter: shockwaves
  shape: mesh briar_base_r_smokeringmesh
  texture: briar_base_r_smokering_t
  blend: alpha
  order: 1
  emitterDuration: 2
  delay: 1
  burst: 1
  lifetime: 1.3
  lifetimeRandom: 1..1.5
  linger: 2
  size: 2 2 10
  sizeCurve: 0=0.4 0.4 0.8 | 0.2713=0.7171 0.7171 1 | 1=0.7915 0.7915 1.583
  color: 0.59 0.59 0.59 1
  colorCurve: 0.1=0.1098 0.0196 0.0627 1 | 0.3458=0.5412 0.1333 0.3333 0.1294 | 1=0.3569 0.0471 0.06 0.06
  facing: local
  velocity: 0 0 4
  velocityRandom: z=2..2
  drag: 0 1 4
  offset: 0 0.8 -0.5  # LoL y 1.5, lowered to the missile height (2026-12-14)
  # texDiv 0.5 1 (< 1): not a flipbook, probably UV tiling; check visually (uvScale)
  uvScroll: 0=0.75 0
  uvScale: 0.5 1
  doubleSided: true
  erosion: briar_base_r_smokering_d curve 0=0.1 | 0.1=0.25 | 1=1

emitter: shockwaves1
  shape: mesh briar_base_r_smokeringmesh
  texture: briar_base_r_smokering_t
  blend: alpha
  order: 1
  emitterDuration: 2
  delay: 1
  burst: 1
  lifetime: 2
  lifetimeRandom: 1..1.2
  linger: 2
  size: 2 2 6
  sizeCurve: 0=0.8 0.8 0.8 | 0.2679=1.7417 1.7417 1 | 1=2 2 2
  color: 0.59 0.59 0.59 1
  colorCurve: 0.1=0.1098 0.0196 0.0627 1 | 0.275=0.5412 0.1333 0.3333 0.1294 | 1=0.3569 0.0471 0.06 0.06
  facing: local
  velocity: 0 0 12
  drag: 0 1 4
  offset: 0 0.8 -0.5  # LoL y 1.5, lowered to the missile height (2026-12-14)
  # texDiv 0.5 1 (< 1): not a flipbook, probably UV tiling; check visually (uvScale)
  uvScroll: 0=0.75 0
  uvScale: 0.5 1
  doubleSided: true
  erosion: briar_base_r_smokering_d curve 0=0.1 | 0.1=0.25 | 1=1

emitter: shockwaves2
  shape: mesh briar_base_r_smokeringmesh
  texture: briar_base_r_smokering_t
  blend: alpha
  order: 1
  emitterDuration: 2
  delay: 1
  burst: 1
  lifetime: 1.2
  lifetimeRandom: 1..1.5
  linger: 2
  size: 1.5 1.5 6
  sizeCurve: 0=0.8 0.8 0.8 | 0.2679=1.7417 1.7417 1 | 1=2 2 2
  color: 0.55 0.55 0.55 1
  colorCurve: 0.1=0.1098 0.0196 0.0627 1 | 0.3=0.5415 0.136 0.3333 0.1294 | 1=0.3569 0.0471 0.06 0.06
  facing: local
  velocity: 0 0 8
  drag: 0 1 4
  offset: 0 0.8 -0.5  # LoL y 1.5, lowered to the missile height (2026-12-14)
  # texDiv 0.5 1 (< 1): not a flipbook, probably UV tiling; check visually (uvScale)
  uvScroll: 0=0.75 0
  uvScale: 0.5 1
  doubleSided: true
  erosion: briar_base_r_smokering_d curve 0=0.1 | 0.1=0.25 | 1=1

emitter: Flash_Vert_BG
  shape: quad
  texture: briar_base_lensflare
  blend: alpha
  order: 599
  emitterDuration: 2
  delay: 1.1
  burst: 1
  lifetime: 0.3
  size: 12 12 12
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  offset: 0 0.8 -0.25  # Legacy emitOffset 0 150 -25  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: Flash_Vert_FG
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 601
  emitterDuration: 2
  delay: 1.1
  burst: 4
  lifetime: 0.3
  size: 12 12 12
  sizeCurve: 0=0 0 0 | 0.1=0.8 0.8 0.8 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  offset: 0 0.8 -0.25  # Legacy emitOffset 0 150 -25  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: Flash_Hori_BG
  shape: quad
  texture: briar_base_lensflare
  blend: alpha
  order: 599
  emitterDuration: 2
  delay: 1.1
  burst: 4
  lifetime: 0.3
  size: 8 16 0.02
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  rotation: 90 0 0
  offset: 0 0.8 -0.35  # Legacy emitOffset 0 150 -35  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: Flash_Hori_FG
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 601
  emitterDuration: 2
  delay: 1.1
  burst: 2
  lifetime: 0.3
  size: 6 12 0.02
  sizeCurve: 0=0 0 0 | 0.1=0.7 2 1 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  rotation: 90 0 0
  offset: 0 0.8 -0.35  # Legacy emitOffset 0 150 -35  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: Cast_Towards
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 520
  emitterDuration: 5
  delay: 1.2
  burst: 40
  lifetime: 0.3
  lifetimeRandom: 0.5..1.2
  linger: 2
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1.2
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 0.5544 0.5216 1 | 1=1 0.02 0.5995 1
  facing: velocity
  rotation: 90 90 0
  velocity: 1 1 20
  velocityRandom: x=-1..1 y=-0.1..1 z=-1..1
  drag: 4 2 4
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  spawn: sphere 0.05  # Box 10 0 0

emitter: Cast_Towards1
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 80
  emitterDuration: 5
  delay: 1.2
  burst: 3
  lifetime: 0.3
  lifetimeRandom: 0.5..1.2
  linger: 2
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1.2
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 0.5544 0.5216 1 | 1=1 0.02 0.5995 1
  facing: velocity
  rotation: 90 90 0
  velocity: 1 20 1
  velocityRandom: x=-1..1 y=0.5..1 z=-1..1
  drag: 4 2 4
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  spawn: sphere 0.05  # Box 10 0 0

emitter: Projected
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 5000
  emitterDuration: 2
  delay: 1.2
  burst: 1
  lifetime: 0.3
  size: 9.6 9.6 9.6
  color: 0.89 0.282 0 0.8588
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: -90 0 0
  offset: 0 0 -0.25

emitter: GlowFlash
  shape: quad
  texture: vex_base_ba_land_glow
  blend: alpha
  order: 700
  emitterDuration: 2
  delay: 1.2
  burst: 1
  lifetime: 0.2
  size: 3 3 3
  sizeCurve: 0=0.5 0.5 0.5 | 0.2107=2 2 2 | 0.4286=0 0 0
  color: 1 0.2 0.2127 0.4706
  colorCurve: 0=0 0 0 0 | 0.1125=1 1 1 1 | 0.45=1 1 1 1 | 0.998=0 0 1 0
  facing: camera
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)

emitter: Core_OverlayNoise
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: additive
  order: 108
  emitterDuration: 3
  delay: 1
  burst: 2
  lifetime: 0.7
  linger: 1
  size: 7 7 50
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 0.9089 0.1089 0.1032 1
  colorCurve: 0.3=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  offset: 0 0.8 0  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: aatrox_base_p_smokeerode curve 0.2=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Core_Mid
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: alpha
  order: 107
  emitterDuration: 3
  delay: 1
  burst: 1
  lifetime: 0.7
  linger: 1
  size: 7 7 50
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 0.69 0.42 0.45 1
  colorCurve: 0.2=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  offset: 0 0.8 0  # LoL y 1.5, lowered to the missile height (2026-12-14)
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: aatrox_base_p_smokeerode curve 0.2=0 | 1=2

emitter: Spikes_Edge_Dark1
  shape: stretched
  texture: briar_base_r_flashshapes_hard
  blend: additive
  order: 600
  emitterDuration: 2
  delay: 1.1
  burst: 1
  lifetime: 0.2
  size: 5 3 0.02
  sizeCurve: 0=1 0.2 1 | 1=0.8 0.2 0
  color: 0.9316 0.5727 0.701 1
  colorCurve: 0=1 1 1 0 | 0.0553=1 1 1 1 | 0.905=1 1 1 1 | 1=1 1 1 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 0 0 -5
  velocityRandom: x=-1..1 z=0.5..1
  drag: 4 3 1
  offset: 0 0.8 -0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  flipbook: 2 2 frames=4 random

emitter: Spikes_Edge_Dark2
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: -1
  emitterDuration: 5
  delay: 1.1
  burst: 5
  lifetime: 0.4
  lifetimeRandom: 0.5..1.25
  linger: 10.55
  size: 4 1 0.02
  sizeRandom: y=1..2
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.4025 0.146 0.2681 1
  colorCurve: 0=1 1 1 1 | 0.486=1 1 1 0.8919 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 6 0 -9
  velocityRandom: x=-1..1 z=0.5..1
  drag: 2 2 2
  offset: 0 0.8 -0.25  # Legacy emitOffset 0 150 -25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Lingering
  shape: quad
  texture: briar_base_e_mouth_charge_alpha6
  blend: additive
  order: 1
  emitterDuration: 3
  burst: 1
  lifetime: 0.7
  linger: 11
  size: 5 3 0.02
  sizeCurve: 0=1 1 1 | 0.13=1 1 1 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 0.1
  colorCurve: 0=1 1 1 0 | 0.2=0.6706 0.6 0.4588 1 | 0.8=0.18 0.16 0.13 1 | 1=0.2745 0.0863 0.0235 0
  facing: camera
  rotation: 90 90 0
  offset: 0 0 -0.5
  uvScroll: 0=0 -3 | 0.5=0 -1.2 | 1=0 -0.6
  uvScale: 2.5 0.6
  textureMult: briar_base_e_proj_alpha4

emitter: Lingering1
  shape: quad
  texture: briar_base_e_mouth_charge_alpha6
  blend: additive
  order: -100
  emitterDuration: 3
  delay: 1.2
  burst: 1
  lifetime: 1.2
  linger: 11
  size: 8 6 0.02
  sizeCurve: 0=1 1 1 | 0.13=1 1 1 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 0.1
  colorCurve: 0=1 1 1 0 | 0.2=0.6706 0.6 0.4588 1 | 0.8=0.18 0.16 0.13 1 | 1=0.2745 0.0863 0.0235 0
  facing: camera
  rotation: 90 90 0
  velocity: 0 0 -4
  offset: 0 0 -0.5
  uvScroll: 0=0 3 | 0.5=0 1.2 | 1=0 0.6
  uvScale: 2 0.6
  textureMult: briar_base_e_proj_alpha4

emitter: Debris
  shape: quad
  texture: briar_base_e_rocks_alpha
  blend: alpha
  order: 20
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 5
  delay: 1.1
  burst: 20
  lifetime: 0.5
  lifetimeRandom: 0.1..1.25
  size: 0.2 0.2 0.2
  sizeRandom: x=0.5..2 y=0.5..2
  sizeCurve: 0=0 0 0 | 0.1=1.5 1.5 1.5 | 1=0 0 0
  color: 0.9336 0.916 0.9043 1
  colorCurve: 0=1 0.92 0.58 0 | 0.1=0.9725 0.9373 0.7373 1 | 0.8=0.251 0.1647 0.0588 1 | 1=0.25 0.2 0.13 1
  rotation: 90 0 0
  spin: 400 0 0
  velocity: 13 12 -25
  velocityRandom: x=-1..1 y=0..1 z=0.5..2
  drag: 1 1 1
  acceleration: 0 -9.8 0
  erosion: sett_base_vertical_erode_a curve 0=0 | 0.8=0 | 1=1
```
