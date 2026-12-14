# Briar_Base_E_Mis_Collision_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Choc contre un mur (pleine charge) : flash rouge, éclair au sol, terre brillante, poussière et spirale d'énergie.

- **Quand** : Ennemi projeté contre un mur (station `E_Wall`)
- **Où** : Centre de la cible ; décalages ramenés au sol (-0,9 m)
- **Branchement dans le mod** : `BriarEFx.OnWall` ; son `e_wall`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Flash` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.5 | 6 6 | 0.8781 0.1303 0.1593 0.502 |
| 2 | `Streak` | quad | `briar_base_alpha_backdrop` | alpha | 2 d'un coup | 0.35 | 4 12 | 0.9463 0.2826 0.567 1 |
| 3 | `FloorFlash` | quad | `briar_base_commonflare` | alpha | 1 d'un coup | 0.6 | 6 6 | 0.7989 0.1565 0.2372 1 |
| 4 | `Glowing_Dirt` | quad | `vayne_base_e_terrain_dirt` | alpha | 20 d'un coup | 1.5 | 0.64 0.64 | 1 1 1 1 |
| 5 | `smoke` | quad | `briar_smoke_4x4` | alpha | 10 d'un coup | 1 | 1 1 | 1 1 1 0.49 |
| 6 | `Dust_rustle_` | quad | `briar_smoke_4x4` | alpha | 80/s | 0.75 | 1.2 1.2 | 1 1 1 0.53 |
| 7 | `spiralEnergy` | maillage `briar_base_e_collision_spiral` | `briar_base_colorhold` | alpha | 1/s | 0.4 | ×0.85 1.25 0.85 | 1 1 1 1 |
| 8 | `darkUpwards_fume` | quad | `briar_base_colorhold` | alpha | 2 d'un coup | 0.475 | 2.6 15 | 0.38 0.3 0.3 0.54 |

Durée totale estimée : **1.5 s**.

## Conversion et approximations

- `Streak`, `darkUpwards_fume` retirés (`VfxPrimitiveRay` : rayons verticaux de 12-15 m dessinés en quads géants).
- `smoke` / `Dust_rustle_` : vitesse LoL 18 m/s vers le haut et 80 particules/s → nuage brun qui couvrait l'écran sur la capture : vitesses réduites (1-3 m/s), 30/s, taille 0,8.
- `FloorFlash` : `blend: additive` (carré noir en alpha, texture sur fond noir) et posé au sol.
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Mis_Collision_Tar
attach: target
anims: E_Wall
scale: 1.25

emitter: Flash
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 10
  burst: 1
  lifetime: 0.5
  size: 6 6 6
  color: 0.8781 0.1303 0.1593 0.502
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0 0 0

emitter: FloorFlash
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 5
  ground: true  # LoL isGroundLayer (decal)
  burst: 1
  lifetime: 0.6
  size: 6 6 6
  sizeCurve: 0.2=1 1 1 | 1=0.5 0.5 0.5
  color: 0.7989 0.1565 0.2372 1
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 -0.88 0

emitter: Glowing_Dirt
  shape: quad
  texture: vayne_base_e_terrain_dirt
  blend: alpha
  order: -1
  emitterDuration: 0.1
  burst: 20
  lifetime: 1.5
  lifetimeRandom: 0.3..1
  size: 0.64 0.64 0.64
  sizeRandom: x=0.4..1.5
  sizeCurve: 0=0.5 0.5 0.5 | 0.3=1 1 1 | 1=0.2 0.2 0.2
  color: 1 1 1 1
  colorCurve: 0=1 0.9843 0.8039 0 | 0.5=0.3137 0.2784 0.2314 1 | 1=0.0588 0.0549 0.0392 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 1 0 0
  velocity: 0.01 0.01 0.01
  velocityRandom: x=-200..200 y=400..1100 z=-200..200
  offset: 0 -0.9 0

emitter: smoke
  shape: quad
  texture: briar_smoke_4x4
  blend: alpha
  order: 0
  emitterDuration: 0.4
  burst: 10
  lifetime: 1
  lifetimeRandom: 0.2..1
  linger: 1
  size: 0.8 0.8 0.8
  sizeRandom: x=0.5..1.6
  sizeCurve: 0=0 0 0 | 0.2=1.3 1.3 1.3 | 0.25=1.4 1.4 1.4 | 1=1.7 1.7 1.7
  color: 1 1 1 0.49
  colorCurve: 0=0.5569 0.4392 0.3451 0 | 0.3=0.3725 0.2588 0.1961 1 | 0.5=0.2706 0.2 0.1569 0.3804 | 1=0.3137 0.2235 0.1804 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 60 0 0
  velocity: 1 3 1
  velocityRandom: x=0.6..1
  offset: 0 -0.9 0
  flipbook: 2 2 frames=4 random
  erosion: briar_smoke_4x4_dissolve curve 0=-0.016 | 0.119=-0.0267 | 0.6418=0.3221 | 1=1

emitter: Dust_rustle_
  shape: quad
  texture: briar_smoke_4x4
  blend: alpha
  order: 0
  emitterDuration: 0.15
  delay: 0.1
  rate: 30
  lifetime: 0.75
  linger: 10
  size: 0.8 0.8 0.8
  sizeRandom: x=1..1.1
  color: 1 1 1 0.53
  colorCurve: 0=0.5569 0.4392 0.3451 0 | 0.3=0.3725 0.2588 0.1961 1 | 0.5=0.2706 0.2 0.1569 0.3804 | 1=0.3137 0.2235 0.1804 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 180 0 0
  velocity: 1.5 1.5 1.5
  velocityRandom: x=0.67..1.25
  offset: 0.5 -0.9 0.5
  flipbook: 2 2 frames=4 random
  erosion: briar_smoke_4x4_dissolve curve 0=-0 | 0.119=-0 | 0.6418=0 | 1=0

emitter: spiralEnergy
  shape: mesh briar_base_e_collision_spiral
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  emitterDuration: 0.5
  rate: 1
  lifetime: 0.4
  size: 0.85 1.25 0.85
  color: 1 1 1 1
  colorCurve: 0.3491=1 1 1 1 | 0.9732=0.6282 0.2287 0.3074 0.3922
  facing: local
  rotation: 0 360 0
  rotationRandom: y=0..1
  uvOffset: 1 1
  uvScale: 0.5 1
  doubleSided: true
  erosion: briar_base_r_rangeringmult curve 0.035=0 | 0.3641=0.1481 | 0.619=0.7302 | 0.8669=0.8942 | 1=1
  textureMult: briar_base_e_tar_alpha4
```
