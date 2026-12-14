# Briar_Base_E_Mis_Max

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Cri à pleine charge : comme `E_mis`, plus gros, avec des ondes additives violettes et une traînée tourbillonnante.

- **Quand** : Départ du cri à pleine charge, station `E_ReleaseMax`
- **Où** : Part de Briar et avance à 19 m/s sur 6 m
- **Branchement dans le mod** : `BriarEFx.OnFire` (pleine charge) ; sons `e_scream`, `e_scream_large_self/other`, `e_launch_max`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `dark wave bg` | maillage `briar_base_e_proj_leadshape` | `viego_base_blurnoise` | alpha | 2 d'un coup | 1 | ×1.7 2 2 | 1 1 1 0.31 |
| 2 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 2 | 10 8.01 | 0.93 0.23 0.33 0.83 |
| 3 | `Stones_SubEmitter` | quad | `defaultcoloroverlifetime` | alpha | 50/s | 0.35 | 0.8272 0.8293 | 1 1 1 1 |
| 4 | `Stones_SubEmitter_Outer` | quad | `defaultcoloroverlifetime` | alpha | 35/s | 0.35 | 0.8272 0.8293 | 0.75 0.75 0.75 0.81 |
| 5 | `mesh_trail` | maillage `briar_base_e_proj_meshtrail` | `briar_base_e_proj_alpha5` | alpha | 1 d'un coup | 0.75 | ×1 1.1 1 | 0.94 0.85 0.85 0.55 |
| 6 | `Embers` | quad étiré (vitesse) | `briar_base_e_projshapes_alpha1` | subtract | 150/s | 0.4 | 0.28 0.28 | 1 1 1 1 |
| 7 | `mesh_scream` | maillage `briar_base_e_proj_ringmesh` | `1q_explosion_smoke_mult` | alpha | 35/s | 0.35 | ×0.45 0.55 0.45 | 1 1 1 0.65 |
| 8 | `mesh_swirlTrail_add` | maillage `briar_base_e_proj_swirltrail` | `briar_base_e_projshapes_alpha` | alpha | 1 d'un coup | 0.75 | ×1 1.2 1 | 0.81 0.5 0.56 1 |
| 9 | `blackEnergy_trailing` | maillage `briar_base_e_proj_blacktrail` | `briar_base_e_proj_blackenergy_alpha1` | alpha | 1 d'un coup | 1 | ×0.7 0.8 0.55 | 0.752 0.6617 0.6783 1 |
| 10 | `head_shapeTrailing_dark` | maillage `briar_base_e_proj_darkhead` | `briar_base_e_proj_secondary_alpha` | alpha | 1 d'un coup | 1 | ×1.35 1.35 2 | 0.75 0.63 0.67 0.6 |
| 11 | `Missile_Base_EnergyWave1` | maillage `briar_base_e_proj_waveshape` | `briar_base_e_energywave_alpha1` | alpha | 1 d'un coup | 1 | ×1.55 1.35 1.5 | 0.924 0.8964 0.9015 1 |
| 12 | `ReleaseParticle` | quad | `` | alpha | 1 d'un coup | 1 | 2 2 | 1 1 1 1 |
| 13 | `Missile_Base_EnergyWave2` | maillage `briar_base_e_proj_waveshape` | `briar_base_r_explosion_horizontaledge` | alpha | 1 d'un coup | 1 | ×1.65 1.35 1.6 | 1 1 1 0.35 |
| 14 | `blackEnergy_trailing1` | maillage `briar_base_e_proj_blacktrail` | `briar_base_e_proj_blackenergy_alpha1b` | additive | 1 d'un coup | 1 | ×0.8 0.8 0.65 | 1 0.5156 0.6879 1 |
| 15 | `Missile_Base_EnergyWave3` | maillage `briar_base_e_proj_waveshape` | `briar_base_r_explosion_horizontaledge` | additive | 1 d'un coup | 1 | ×1.65 1.35 1.6 | 1 1 1 1 |

Durée totale estimée : **2 s**.

## Conversion et approximations

- Mêmes adaptations que `Briar_Base_E_mis` (`rootRotation`, sous-émetteurs retirés, `mesh_scream`).
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Mis_Max
attach: caster
anims: E_ReleaseMax
scale: 1.25
rootRotation: 90 0 0          # repère des missiles LoL (avant = Y LoL) -> avant = +Z

emitter: dark wave bg
  shape: mesh briar_base_e_proj_leadshape
  texture: viego_base_blurnoise
  blend: alpha
  order: -100
  emitterDuration: 1
  burst: 2
  lifetime: 1
  linger: 0.35
  size: 1.7 2 2
  sizeCurve: 0.0025=0.681 1 0.8 | 0.125=0.85 1 1.2 | 1.5=1 1 1.45
  color: 1 1 1 0.31
  colorCurve: 0=1 1 1 0 | 0.0827=1 1 1 1 | 0.4=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  drag: 0 3 0
  offset: 0 -1.45 -0.7
  uvOffset: 1 1
  uvScroll: 0=0 -0.8218 | 0.0354=0 -0.5499 | 0.0672=0 -0.3092 | 0.113=0 -0.1424 | 0.5009=0 -0.004
  uvScale: 0.5 0.35
  doubleSided: true
  erosion: annie_skin01_wisp_mult curve 0=0.5453 | 0.1124=0.4087 | 0.258=0.4986 | 0.4172=0.7096 | 1.0025=0.7885
  textureMult: briar_base_e_proj_alpha

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 200
  emitterDuration: 2
  burst: 1
  lifetime: 2
  size: 10 8.01 0
  sizeCurve: 0=0.5 0.5231 0.5231 | 0.5014=1.4769 1.4769 1.4769 | 1=1 1.0308 1.0308
  color: 0.93 0.23 0.33 0.83
  colorCurve: 0=0 0 0 0 | 0.0742=1 1 1 1 | 0.45=1 1 1 1 | 0.998=0 0 1 0
  facing: camera
  offset: 0 0.4 0  # Legacy emitOffset 0 40 0

emitter: mesh_trail
  shape: mesh briar_base_e_proj_meshtrail
  texture: briar_base_e_proj_alpha5
  blend: alpha
  order: 50
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  linger: 0.45
  size: 1 1.1 1
  sizeCurve: -0.0035=0.8743 0.8691 0.8691 | 0.0788=0.9267 0.9215 0.9215 | 0.3117=1 1 1
  color: 0.94 0.85 0.85 0.55
  colorCurve: 0=0.4736 0.4736 0.4736 0 | 0.1=1 1 1 1 | 0.4=1 1 1 1 | 0.6009=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 -1.5 -0.75
  uvOffset: 1 0
  uvScroll: 0=0 0.35
  uvScale: 0.8 0.65
  doubleSided: true
  textureMult: briar_base_e_proj_alpha4

emitter: Embers
  shape: stretched
  texture: briar_base_e_projshapes_alpha1
  blend: subtract
  order: 5
  emitterDuration: 0.5
  rate: 150
  lifetime: 0.4
  lifetimeRandom: 1..3
  linger: 0.35
  size: 0.28 0.28 0.28
  sizeRandom: x=0.25..1
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 1=0.4749 0.4749 0.4749 0
  facing: velocity
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 0 500 0
  velocity: 0 0 9
  velocityRandom: z=0.5..1
  drag: 0 0 2
  spawn: sphere 1  # Box 180 50 200

emitter: mesh_scream
  shape: mesh briar_base_e_proj_ringmesh
  texture: briar_base_e_projshapes_alpha3
  blend: alpha
  order: 52
  emitterDuration: 0.4
  rate: 35
  countRandom: 0.7..1
  lifetime: 0.35
  linger: 0.45
  size: 0.45 0.55 0.45
  sizeRandom: x=0.8..1.2 y=0.8..1.2 z=0.8..2
  sizeCurve: 0=0.2166 0.2114 0.2114 | 0.1826=0.8271 0.8301 0.8301 | 0.4551=1.2815 1.2815 1.2815 | 0.9987=1.6271 1.6233 1.6233
  color: 1 1 1 0.65
  colorCurve: 0=0.7643 0.7643 0.7643 0 | 0.1=0.9495 0.3722 0.8584 1 | 0.4075=0.6209 0.0729 0.6816 1 | 0.6761=0.3671 0.0967 0.5311 1 | 1=0.1225 0.0231 0.0728 0
  facing: local
  rotation: 90 0 0
  offset: 0 0 -0.75
  uvOffset: 1 1
  uvScroll: 0=1.25 0.15
  uvScale: 1.5 1
  doubleSided: true
  erosion: 3026_items_noise_02 curve 0.0015=-0.0053 | 0.3433=0.1429 | 0.7076=0.5344 | 0.922=0.8889

emitter: mesh_swirlTrail_add
  shape: mesh briar_base_e_proj_swirltrail
  texture: briar_base_e_projshapes_alpha
  blend: alpha
  order: 496
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  linger: 0.45
  size: 1 1.2 1
  sizeCurve: -0.0035=0.8743 0.8691 0.8691 | 0.0788=0.9267 0.9215 0.9215 | 0.3117=1 1 1
  color: 0.81 0.5 0.56 1
  colorCurve: 0=0.5163 0.2546 0.2977 0 | 0.1=0.5901 0.4385 0.4385 1 | 0.289=1 1 1 0.7843 | 0.4168=1 1 1 0.4902 | 0.4555=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 -1.5 -0
  uvOffset: 1 0
  uvScroll: 0=0 0.35
  uvScale: 0.4 0.65
  doubleSided: true
  textureMult: briar_base_e_proj_alpha7

emitter: blackEnergy_trailing
  shape: mesh briar_base_e_proj_blacktrail
  texture: briar_base_e_proj_blackenergy_alpha1
  blend: alpha
  order: 503
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 0.7 0.8 0.55
  sizeCurve: -0.0134=0.0661 0.2957 0.2785 | 0.2535=0.8356 0.7514 0.7414 | 1=1 0.9 0.8933
  color: 0.752 0.6617 0.6783 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.4=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.5 0
  uvScroll: 0=0 -2
  uvScale: 1 0.75
  doubleSided: true
  textureMult: briar_base_e_proj_blackenergy_alpha5

emitter: head_shapeTrailing_dark
  shape: mesh briar_base_e_proj_darkhead
  texture: briar_base_e_proj_secondary_alpha
  blend: alpha
  order: 495
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 1.35 1.35 2
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 0.4424=0.9013 0.8107 0.6319 | 1=1 0.9 0.3572
  color: 0.75 0.63 0.67 0.6
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 0.4902 | 0.1657=1 1 1 1 | 0.4=1 1 1 1 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1.15 0
  uvScroll: 0=-1.5 0
  doubleSided: true
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Missile_Base_EnergyWave1
  shape: mesh briar_base_e_proj_waveshape
  texture: briar_base_e_energywave_alpha1
  blend: alpha
  order: 505
  emitterDuration: 2
  burst: 1
  lifetime: 1
  size: 1.55 1.35 1.5
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 0.924 0.8964 0.9015 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.1657=1 1 1 1 | 0.4=1 1 1 1 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvScroll: 0=-0.5 0
  uvScale: 0.85 1
  doubleSided: true

emitter: Missile_Base_EnergyWave2
  shape: mesh briar_base_e_proj_waveshape
  texture: briar_base_r_explosion_horizontaledge
  blend: alpha
  order: 502
  emitterDuration: 2
  burst: 1
  lifetime: 1
  size: 1.65 1.35 1.6
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 1 1 1 0.35
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 0.9 | 0.1657=1 1 1 0.9 | 0.4=1 1 1 0.9 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1.1 0
  uvScroll: 0=-0.5 0
  uvScale: 0.85 1
  doubleSided: true
  textureMult: briar_base_e_energywave_color1

emitter: blackEnergy_trailing1
  shape: mesh briar_base_e_proj_blacktrail
  texture: briar_base_e_proj_blackenergy_alpha1b
  blend: additive
  order: 502
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 0.8 0.8 0.65
  sizeCurve: -0.0134=0.0661 0.2957 0.2785 | 0.2535=0.8356 0.7514 0.7414 | 1=1 0.9 0.8933
  color: 1 0.5156 0.6879 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 0.9 | 0.4=1 1 1 0.9 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.5 0
  uvScroll: 0=0 -2
  uvScale: 1 0.75
  doubleSided: true
  textureMult: briar_base_e_proj_blackenergy_alpha5

emitter: Missile_Base_EnergyWave3
  shape: mesh briar_base_e_proj_waveshape
  texture: briar_base_r_explosion_horizontaledge
  blend: additive
  order: 503
  emitterDuration: 2
  burst: 1
  lifetime: 1
  size: 1.65 1.35 1.6
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 0.9 | 0.1657=1 1 1 0.9 | 0.4=1 1 1 0.9 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1.1 0
  uvScroll: 0=-0.5 0
  uvScale: 0.85 1
  doubleSided: true
  textureMult: briar_base_e_energywave_color1
```
