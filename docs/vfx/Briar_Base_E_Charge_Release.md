# Briar_Base_E_Charge_Release

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Libération du cri : fumée projetée vers l'avant, éclats, « trou noir » et grand flash à la bouche.

- **Quand** : Relance (ou 1 s), avant le départ du cri (station `E_Release`)
- **Où** : Sur Briar
- **Branchement dans le mod** : `BriarEFx.OnRelease` (avec l'animation `Spell3_ScreamToIdle` / `Spell3_BlastToIdle`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Nebula_Smoke` | quad | `briar_base_smokesiwlr_02` | additive | 9 d'un coup | 0.55 | 1.1 1.1 | 1 1 1 1 |
| 2 | `Nebula_Smoke1` | quad | `briar_base_smokesiwlr_02` | alpha | 13 d'un coup | 0.55 | 1.1 1.1 | 1 1 1 1 |
| 3 | `Stars_Air_Twirl` | quad étiré (vitesse) | `briar_base_alpha_backdrop` | alpha | 15 d'un coup | 0.75 | 0.5 0.5 | 1 1 1 0.6 |
| 4 | `POP` | quad | `briar_base_commonflare` | additive | 1 d'un coup | 0.04 | 0.2 9 | 1 1 1 1 |
| 5 | `POP1` | quad | `briar_base_commonflare` | additive | 3 d'un coup | 0.06 | 3 3 | 1 1 1 1 |
| 6 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 1 | 4 4 | 1 1 1 1 |
| 7 | `BlackHoleGlow` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | 0.45 | 1.1 1.1 | 1 1 1 1 |
| 8 | `BlackHole` | quad | `briar_base_hardmask` | alpha | 1 d'un coup | 0.45 | 0.7 0.7 | 1 1 1 1 |
| 9 | `POP2` | quad | `briar_base_commonflare` | additive | 1 d'un coup | 0.35 | 8 8 | 1 1 1 1 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- Effet lié à un os de la tête dans LoL, dont l'axe X pointe vers l'avant : vitesses et décalages X ramenés sur l'axe avant (Z) ; position `0 1.2 0.4`.
- Décalques au sol (`isGroundLayer`) des fumées non conservés : la fumée part vers l'avant à hauteur de bouche.
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Charge_Release
attach: caster
anims: E_Release
scale: 1.25

emitter: Nebula_Smoke
  shape: quad
  texture: briar_base_smokesiwlr_02
  blend: additive
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 1
  burst: 9
  lifetime: 0.55
  lifetimeRandom: 0.75..1.65
  size: 1.1 1.1 0.9
  sizeRandom: x=0.5..1.25 y=0.5..1.3 z=0.5..1.25
  sizeCurve: 0=1 1 1 | 0.2=2 2 2 | 0.4=2 2 2 | 1=3 3 3
  color: 1 1 1 1
  colorCurve: 0=0.4 0 0.11 0.67 | 0.25=0.4 0 0.11 0.67 | 0.5=0.4 0 0.11 0.67 | 1=0.1712 0 0.0419 0
  facing: camera
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 9 0 0
  velocity: 0 0.5 25
  velocityRandom: x=0.5..1
  drag: 12 12 12
  offset: 0 1.2 0.4
  uvOffset: 1 1
  uvScroll: 0=0.15 0.35
  textureMult: briar_base_smokeswirl_01

emitter: Nebula_Smoke1
  shape: quad
  texture: briar_base_smokesiwlr_02
  blend: alpha
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 1
  burst: 13
  lifetime: 0.55
  lifetimeRandom: 0.75..1.65
  size: 1.1 1.1 0.9
  sizeRandom: x=0.5..1.25 y=0.5..1.3 z=0.5..1.25
  sizeCurve: 0=1 1 1 | 0.2=2 2 2 | 0.4=2 2 2 | 1=3 3 3
  color: 1 1 1 1
  colorCurve: 0=0.32 0.01 0.09 0.78 | 0.25=0.32 0.01 0.09 0.78 | 0.5=0.32 0.01 0.09 0.78 | 1=0.1395 0.0039 0.0361 0
  facing: camera
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 9 0 0
  velocity: 0 0.5 10
  velocityRandom: x=0.5..1
  drag: 6 6 6
  offset: 0 1.2 0.4
  uvOffset: 1 1
  uvScroll: 0=0.15 0.35
  textureMult: briar_base_smokeswirl_01

emitter: Stars_Air_Twirl
  shape: stretched
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 0
  emitterDuration: 0.2
  burst: 15
  lifetime: 0.75
  lifetimeRandom: 0.4..1
  size: 0.5 0.5 0.5
  sizeRandom: x=0.2..2 y=0.3..1
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=0.2 0.2 0.2 | 0.25=0.2 0.2 0.2 | 0.3=0.2 0.2 0.2 | 0.5=0.2 0.2 0.2 | 0.55=0.2 0.2 0.2 | 0.6=0.2 0.2 0.2 | 0.7=0.2 0.2 0.2 | 0.8=0.2 0.2 0.2 | 0.85=0.2 0.2 0.2 | 0.9=0.2 0.2 0.2 | 1=0 0 0
  color: 1 1 1 0.6
  colorCurve: 0=0.0613 0.0383 0 1 | 0.6=0.0701 0.0438 0 1 | 1=0 0.0018 0 0
  facing: velocity
  rotation: 90 0 0
  velocity: 0.5 0.5 0.5
  velocityRandom: x=0.4..1 y=-1..1 z=-1..1
  drag: 2 2 2
  offset: 0 1.35 2.15

emitter: POP
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 31
  emitterDuration: 1
  burst: 1
  lifetime: 0.04
  linger: 2.5
  size: 0.2 9 0.02
  color: 1 1 1 1
  colorCurve: 0=1 0.1255 0.3882 1 | 1=1 0.1255 0.3882 0
  facing: camera
  offset: 0 1.2 0.4

emitter: POP1
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 31
  emitterDuration: 1
  burst: 3
  lifetime: 0.06
  linger: 2.5
  size: 3 3 3
  color: 1 1 1 1
  colorCurve: 0=1 0.4 0.53 0.85 | 1=1 0.4 0.53 0
  facing: camera
  offset: 0 1.2 0.4

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 10
  emitterDuration: 1
  burst: 1
  lifetime: 1
  lifetimeRandom: 0.3..1
  linger: 1
  size: 4 4 4
  color: 1 1 1 1
  colorCurve: 0=0.0612 0.0061 0.0306 0.53 | 0.1=0.3 0.03 0.15 0.53 | 1=0 0.0006 0.0224 0.53
  facing: camera
  rotation: 0 0 0
  rotationRandom: x=0..360
  offset: 0 1.2 0.4

emitter: BlackHoleGlow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 9
  emitterDuration: 1
  burst: 1
  lifetime: 0.45
  linger: 1
  size: 1.1 1.1 1.1
  sizeCurve: 0=1.4136 1.4136 1.4136 | 0.1829=1.6853 1.7096 1.7096 | 0.9964=2.6428 2.2 2.2
  color: 1 1 1 1
  colorCurve: 0=0.2011 0.0286 0.0748 0.651 | 0.1=0.9859 0.1404 0.3667 0.651 | 0.3=0.9859 0.1404 0.3667 0.651 | 0.9925=0.1875 0 0.1074 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: urf_finisher_spatula_ground_erosion curve 0.0718=0.0971 | 0.1822=0.3536 | 0.3846=0.6343 | 1=1
  offset: 0 1.2 0.4

emitter: BlackHole
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: 10
  emitterDuration: 1
  burst: 1
  lifetime: 0.45
  linger: 1
  size: 0.7 0.7 0.7
  sizeCurve: 0=1.4136 1.4136 1.4136 | 0.1829=1.6853 1.7096 1.7096 | 0.9964=2.6428 2.2 2.2
  color: 1 1 1 1
  colorCurve: 0.0015=0.1057 0.0192 0.0522 0 | 0.1567=0.1057 0.0192 0.0522 1 | 0.3925=0.1057 0.0192 0.0522 1 | 0.9955=0.1057 0.0192 0.0522 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: urf_finisher_spatula_ground_erosion curve 0.0784=0.7414 | 0.1921=0.3755 | 0.34=0.6694 | 1=1
  offset: 0 1.2 0.4

emitter: POP2
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 31
  emitterDuration: 1
  burst: 1
  lifetime: 0.35
  linger: 2.5
  size: 8 8 8
  color: 1 1 1 1
  colorCurve: 0=1 0 0.3753 0.7373 | 1=1 0 0.3753 0
  facing: camera
  offset: 0 1.2 0.4
```
