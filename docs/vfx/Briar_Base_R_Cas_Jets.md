# Briar_Base_R_Cas_Jets

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Jets de sang qui s'allument dans le dos de Briar.

- **Quand** : transformation avant le bond, clip `Spell4_Transform`
- **Où** : dans le dos de Briar (os `Buffbone_Cstm_Jets` de LoL, approchÃ© par un dÃ©calage)
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Transform`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Noise` | maillage `briar_base_r_backjets` | `briar_base_r_fire_noise_bw` | alpha | 2 d'un coup | 1.5 | ×0.7 0.4 0.5 | 0.4464 0.0836 0.0836 1 |
| 2 | `CenterTar_Glow` | quad | `briar_base_alpha_backdrop` | additive | 5/s | 0.5 | 2 2 | 0.92 0.27 0.83 0.41 |
| 3 | `BG` | maillage `briar_base_z_firecore` | `briar_base_ripple` | alpha | 1 d'un coup | 1.5 | ×12 6 1 | 0.24 0.07 0.17 0.58 |
| 4 | `Core` | maillage `briar_base_z_firecore` | `briar_base_ripple` | additive | 3 d'un coup | 1.5 | ×7 5 1 | 0.9482 0.2255 0.2651 1 |
| 5 | `CenterTar` | quad | `briar_base_r_jet_coresheen` | additive | 60/s | 0.2 | 1 1 | 0.8878 0.6496 0.8246 1 |
| 6 | `CenterTar_BG` | quad | `briar_base_alpha_backdrop` | alpha | 30/s | 0.5 | 0.8 0.8 | 0.4226 0.0768 0.1044 1 |
| 7 | `Noise_Gradient` | maillage `briar_base_r_backjets` | `briar_base_r_fire_noise_bw` | additive | 2 d'un coup | 1.5 | ×0.7 0.4 0.5 | 0.964 0.1953 0.164 1 |
| 8 | `Noise1` | maillage `briar_base_r_backjets` | `briar_base_r_fire_noise_bw` | alpha | 2 d'un coup | 1.5 | ×0.7 0.4 0.5 | 0.4464 0.0836 0.0836 1 |
| 9 | `Noise_Gradient1` | maillage `briar_base_r_backjets` | `briar_base_r_fire_noise_bw` | additive | 2 d'un coup | 1.5 | ×0.7 0.4 0.5 | 0.964 0.1953 0.164 1 |
| 10 | `BG1` | maillage `briar_base_z_firecore` | `briar_base_ripple` | alpha | 1 d'un coup | 1.5 | ×12 6 1 | 0.24 0.07 0.17 0.58 |
| 11 | `Core1` | maillage `briar_base_z_firecore` | `briar_base_ripple` | additive | 3 d'un coup | 1.5 | ×7 5 1 | 0.9482 0.2255 0.2651 1 |
| 12 | `CenterTar1` | quad | `briar_base_r_jet_coresheen` | additive | 60/s | 0.2 | 1 1 | 0.8878 0.6496 0.8246 1 |
| 13 | `CenterTar_BG1` | quad | `briar_base_alpha_backdrop` | alpha | 30/s | 0.5 | 0.8 0.8 | 0.4226 0.0768 0.1044 1 |
| 14 | `CenterTar_Glow1` | quad | `briar_base_alpha_backdrop` | additive | 5/s | 0.5 | 2 2 | 0.92 0.27 0.83 0.41 |
| 15 | `blackOrb_main` | quad | `briar_base_e_mouth_charge_alpha3b` | alpha | 1 d'un coup | 1.35 | 1.4 1.4 | 1 1 1 1 |
| 16 | `CenterTar_Glow2` | quad | `briar_base_alpha_backdrop` | additive | 5/s | 0.5 | 10 10 | 0.9 0.03 0.03 0.27 |
| 18 | `Nebula_Smoke` | quad | `briar_base_smokesiwlr_02` | additive | 15 d'un coup | 1 | 1.1 1.1 | 1 1 1 1 |
| 19 | `Nebula_Smoke1` | quad | `briar_base_smokesiwlr_02` | alpha | 13 d'un coup | 0.55 | 1.1 1.1 | 1 1 1 1 |
| 20 | `large spark` | quad | `briar_base_lensflare` | additive | 8/s | 0.3 | 8 18 | 0.8133 0.682 0.8155 1 |
| 21 | `large spark1` | quad | `briar_base_lensflare` | additive | 8/s | 0.3 | 8 18 | 0.8133 0.682 0.8155 1 |

Durée totale estimée : **2.3 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `blackOrb_main`, `Nebula_Smoke`, `Nebula_Smoke1` → `ground: true` + `facing: local`.
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `Distortion_Scream1`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Cas_Jets
attach: caster
anims: Spell4_Transform
scale: 1.25

emitter: Noise
  shape: mesh briar_base_r_backjets
  texture: briar_base_r_fire_noise_bw
  blend: alpha
  order: 2
  emitterDuration: 1
  burst: 2
  lifetime: 1.5
  size: 0.7 0.4 0.5
  sizeCurve: 0=0 0 0 | 0.0905=0.6111 0.5959 0.5959 | 0.2613=0.9667 0.9667 0.9667 | 0.9959=1 1 1
  color: 0.4464 0.0836 0.0836 1
  facing: local
  rotation: 0 190 0
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0
  uvScroll: 0=0 1.5
  uvScale: 1.5 0.7

emitter: CenterTar_Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  rate: 5
  lifetime: 0.5
  size: 2 2 2
  sizeRandom: x=0.5..1
  color: 0.92 0.27 0.83 0.41
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0

emitter: BG
  shape: mesh briar_base_z_firecore
  texture: briar_base_ripple
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 1
  lifetime: 1.5
  size: 12 6 1
  sizeCurve: 0=0 0 0 | 0.1523=0.6778 1.0122 0.6748 | 0.3724=1 1.5 1 | 0.5047=1.005 1.5 1 | 1=1 1.5 1
  color: 0.24 0.07 0.17 0.58
  facing: local
  rotation: -90 190 0
  offset: 0.15 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: Core
  shape: mesh briar_base_z_firecore
  texture: briar_base_ripple
  blend: additive
  order: 10
  emitterDuration: 1
  burst: 3
  lifetime: 1.5
  size: 7 5 1
  sizeCurve: 0=0 0 0 | 0.1523=0.6778 1.0122 0.6748 | 0.3724=1 1.5 1 | 1=1 1.5 1
  color: 0.9482 0.2255 0.2651 1
  facing: local
  rotation: -90 190 0
  offset: 0.15 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: CenterTar
  shape: quad
  texture: briar_base_r_jet_coresheen
  blend: additive
  order: 100
  rate: 60
  lifetime: 0.2
  lifetimeRandom: 0.54..1
  size: 1 1 1
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.8878 0.6496 0.8246 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0.15 -0.03 0  # Legacy emitOffset 15 -3 0

emitter: CenterTar_BG
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: -100
  rate: 30
  lifetime: 0.5
  lifetimeRandom: 0.54..1
  size: 0.8 0.8 0.8
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.4226 0.0768 0.1044 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0.15 -0.03 0  # Legacy emitOffset 15 -3 0

emitter: Noise_Gradient
  shape: mesh briar_base_r_backjets
  texture: briar_base_r_fire_noise_bw
  blend: additive
  order: 3
  emitterDuration: 1
  burst: 2
  lifetime: 1.5
  size: 0.7 0.4 0.5
  sizeCurve: 0=0 0 0 | 0.0905=0.6111 0.5959 0.5959 | 0.2613=0.9667 0.9667 0.9667 | 0.9959=1 1 1
  color: 0.964 0.1953 0.164 1
  facing: local
  rotation: 0 190 0
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0
  uvScroll: 0=0 1.5
  uvScale: 1.5 0.7
  textureMult: briar_base_r_jetmask

emitter: Noise1
  shape: mesh briar_base_r_backjets
  texture: briar_base_r_fire_noise_bw
  blend: alpha
  order: 2
  emitterDuration: 1
  burst: 2
  lifetime: 1.5
  size: 0.7 0.4 0.5
  sizeCurve: 0=0 0 0 | 0.0905=0.6111 0.5959 0.5959 | 0.2613=0.9667 0.9667 0.9667 | 0.9959=1 1 1
  color: 0.4464 0.0836 0.0836 1
  facing: local
  rotation: 0 170 0
  offset: -0.15 0 0  # Legacy emitOffset -15 0 0
  uvScroll: 0=0 1.5
  uvScale: 1.5 0.7

emitter: Noise_Gradient1
  shape: mesh briar_base_r_backjets
  texture: briar_base_r_fire_noise_bw
  blend: additive
  order: 3
  emitterDuration: 1
  burst: 2
  lifetime: 1.5
  size: 0.7 0.4 0.5
  sizeCurve: 0=0 0 0 | 0.0905=0.6111 0.5959 0.5959 | 0.2613=0.9667 0.9667 0.9667 | 0.9959=1 1 1
  color: 0.964 0.1953 0.164 1
  facing: local
  rotation: 0 170 0
  offset: -0.15 0 0  # Legacy emitOffset -15 0 0
  uvScroll: 0=0 1.5
  uvScale: 1.5 0.7
  textureMult: briar_base_r_jetmask

emitter: BG1
  shape: mesh briar_base_z_firecore
  texture: briar_base_ripple
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 1
  lifetime: 1.5
  size: 12 6 1
  sizeCurve: 0=0 0 0 | 0.1523=0.6778 1.0122 0.6748 | 0.3724=1 1.5 1 | 1=1 1.5 1
  color: 0.24 0.07 0.17 0.58
  facing: local
  rotation: -90 170 0
  offset: -0.15 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: Core1
  shape: mesh briar_base_z_firecore
  texture: briar_base_ripple
  blend: additive
  order: 10
  emitterDuration: 1
  burst: 3
  lifetime: 1.5
  size: 7 5 1
  sizeCurve: 0=0 0 0 | 0.1523=0.6778 1.0122 0.6748 | 0.3724=1 1.5 1 | 1=1 1.5 1
  color: 0.9482 0.2255 0.2651 1
  facing: local
  rotation: -90 170 0
  offset: -0.15 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: CenterTar1
  shape: quad
  texture: briar_base_r_jet_coresheen
  blend: additive
  order: 100
  rate: 60
  lifetime: 0.2
  lifetimeRandom: 0.54..1
  size: 1 1 1
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.8878 0.6496 0.8246 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: -0.15 -0.03 0  # Legacy emitOffset -15 -3 0

emitter: CenterTar_BG1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: -100
  rate: 30
  lifetime: 0.5
  lifetimeRandom: 0.54..1
  size: 0.8 0.8 0.8
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.4226 0.0768 0.1044 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: -0.15 -0.03 0  # Legacy emitOffset -15 -3 0

emitter: CenterTar_Glow1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  rate: 5
  lifetime: 0.5
  size: 2 2 2
  sizeRandom: x=0.5..1
  color: 0.92 0.27 0.83 0.41
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: -0.15 0 0  # Legacy emitOffset -15 0 0

emitter: blackOrb_main
  shape: quad
  texture: briar_base_e_mouth_charge_alpha3b
  blend: alpha
  order: 150
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 2
  burst: 1
  lifetime: 1.35
  linger: 0.1
  size: 1.4 1.4 1.4
  sizeCurve: 0=0 0 0 | 0.1=0.5 0.5 0.5 | 0.181=0.3444 0.3444 0.3444 | 0.2716=0.8111 0.8111 0.8111 | 0.3879=0.5111 0.5111 0.5111 | 0.4741=0.9 0.9 0.9 | 0.6207=0.4111 0.4111 0.4111 | 0.681=0.9556 0.9556 0.9556 | 0.7974=1.5222 1.5222 1.5222 | 0.9009=1.7111 1.7111 1.7111 | 1=0 0 0
  color: 1 1 1 1

emitter: CenterTar_Glow2
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  rate: 5
  lifetime: 0.5
  size: 10 10 10
  sizeRandom: x=0.5..1
  color: 0.9 0.03 0.03 0.27
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera

emitter: Nebula_Smoke
  shape: quad
  texture: briar_base_smokesiwlr_02
  blend: additive
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 15
  lifetime: 1
  lifetimeRandom: 0.4..1.65
  size: 1.1 1.1 0.9
  sizeRandom: x=0.5..1.25 y=0.5..1.3 z=0.5..1.25
  sizeCurve: 0=1 1 1 | 0.2=2 2 2 | 0.4=2 2 2 | 1=3 3 3
  color: 1 1 1 1
  colorCurve: 0=0.4 0 0.2677 0.6902 | 0.25=0.4 0 0.2677 0.6902 | 0.5=0.4 0 0.2677 0.6902 | 1=0.1712 0 0.102 0
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 9 0 0
  velocity: 25 0.5 0
  velocityRandom: x=0.5..0.5
  drag: 12 12 12
  offset: 0 0.15 -0.25  # Legacy emitOffset 0 15 0
  uvOffset: 1 1
  uvScroll: 0=0.15 0.35
  textureMult: briar_base_smokeswirl_01

emitter: Nebula_Smoke1
  shape: quad
  texture: briar_base_smokesiwlr_02
  blend: alpha
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 13
  lifetime: 0.55
  lifetimeRandom: 0.75..1.65
  size: 1.1 1.1 0.9
  sizeRandom: x=0.5..1.25 y=0.5..1.3 z=0.5..1.25
  sizeCurve: 0=1 1 1 | 0.2=2 2 2 | 0.4=2 2 2 | 1=3 3 3
  color: 1 1 1 1
  colorCurve: 0=0.32 0.01 0.1451 0.7804 | 0.25=0.32 0.01 0.1451 0.7804 | 0.5=0.32 0.01 0.1451 0.7804 | 1=0.1395 0.0039 0.0582 0
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 9 0 0
  velocity: 10 0.5 0
  velocityRandom: x=0.5..1
  drag: 6 6 6
  offset: 0 0.15 -0.25  # Legacy emitOffset 0 15 0
  uvOffset: 1 1
  uvScroll: 0=0.15 0.35
  textureMult: briar_base_smokeswirl_01

emitter: large spark
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 7805
  emitterDuration: 2
  rate: 8
  lifetime: 0.3
  lifetimeRandom: 0.5..1
  linger: 10.5
  size: 8 18 0.02
  sizeRandom: y=0.5..2
  sizeCurve: 0=0 -0 0 | 0.1=0.25 -0.25 1 | 1=0 -0 0
  color: 0.8133 0.682 0.8155 1
  facing: local
  rotation: 90 0 0
  offset: 0.2 0 0.25  # Legacy emitOffset 0 0 25

emitter: large spark1
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 7805
  emitterDuration: 2
  rate: 8
  lifetime: 0.3
  lifetimeRandom: 0.5..1
  linger: 10.5
  size: 8 18 0.02
  sizeRandom: y=0.5..2
  sizeCurve: 0=0 -0 0 | 0.1=0.25 -0.25 1 | 1=0 -0 0
  color: 0.8133 0.682 0.8155 1
  facing: local
  rotation: 90 0 0
  offset: -0.2 0 0.25  # Legacy emitOffset 0 0 25
```
