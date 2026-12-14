# Briar_Base_E_mis

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Cri (charge partielle) : vague sombre, ondes rouges et anneaux qui avancent avec le projectile.

- **Quand** : Départ du cri (0,15 s après la relance), station `E_Release`
- **Où** : Part de Briar et avance à 19 m/s sur la portée (4 à 6 m)
- **Branchement dans le mod** : `BriarEFx.OnFire` → `Broadcast(..., speed, distance)` : chaque machine déplace l'effet (`BriarWVfx.FxMover`) ; sons `e_scream`, `e_scream_small_self/other`, `e_launch`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Stones_SubEmitter` | quad | `defaultcoloroverlifetime` | alpha | 20/s | 0.35 | 0.5791 0.5805 | 1 1 1 1 |
| 2 | `Stones_SubEmitter_Outer` | quad | `defaultcoloroverlifetime` | alpha | 15/s | 0.35 | 0.5791 0.5805 | 0.75 0.75 0.75 0.81 |
| 3 | `dark wave bg1` | maillage `briar_base_e_proj_leadshape` | `viego_base_blurnoise` | alpha | 2 d'un coup | 1 | ×1.5 2 2 | 0.68 0.41 0.5 0.35 |
| 4 | `mesh_trail` | maillage `briar_base_e_proj_meshtrail` | `briar_base_e_proj_alpha5` | alpha | 1 d'un coup | 0.75 | ×0.75 1.02 0.9 | 0.94 0.85 0.85 0.45 |
| 5 | `mesh_scream` | maillage `briar_base_e_proj_ringmesh` | `1q_explosion_smoke_mult` | alpha | 20/s | 0.35 | ×0.45 0.55 0.45 | 1 1 1 0.65 |
| 6 | `Embers` | quad étiré (vitesse) | `briar_base_e_projshapes_alpha1` | subtract | 50/s | 0.4 | 0.28 0.28 | 1 1 1 1 |
| 7 | `blackEnergy_trailing` | maillage `briar_base_e_proj_blacktrail` | `briar_base_e_proj_blackenergy_alpha1b` | alpha | 1 d'un coup | 1 | ×0.9 0.7 0.5 | 0.67 0.57 0.6 0.8 |
| 8 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 2 | 9.6 7.4 | 0.82 0.22 0.34 0.56 |
| 9 | `head_shapeTrailing_dark` | maillage `briar_base_e_proj_darkhead` | `briar_base_e_proj_secondary_alpha` | alpha | 1 d'un coup | 1 | ×1.35 1.35 1.7 | 0.64 0.58 0.61 0.59 |
| 10 | `Missile_Base_EnergyWave1` | maillage `briar_base_e_proj_waveshape` | `briar_base_e_energywave_alpha` | alpha | 1 d'un coup | 1 | ×1.55 1.35 1.5 | 0.6815 0.6117 0.6327 0.8 |
| 11 | `ReleaseParticle` | quad | `` | alpha | 1 d'un coup | 1 | 2 2 | 1 1 1 1 |
| 12 | `blackEnergy_trailing1` | maillage `briar_base_e_proj_blacktrail` | `briar_base_e_proj_blackenergy_alpha1b` | additive | 1 d'un coup | 1 | ×1 0.7 0.6 | 1 1 1 0.55 |
| 13 | `Missile_Base_EnergyWave2` | maillage `briar_base_e_proj_waveshape` | `briar_base_r_explosion_horizontaledge` | alpha | 1 d'un coup | 1 | ×1.65 1.35 1.6 | 1 0.1584 0.3171 0.7412 |

Durée totale estimée : **2 s**.

## Conversion et approximations

- Repère des missiles LoL : avant = axe Y → `rootRotation: 90 0 0` (nouvelle clé d'en-tête, émetteurs sous un pivot).
- `Stones_SubEmitter*` retirés (texture LoL `defaultcoloroverlifetime` absente = sous-émetteurs) ; `ReleaseParticle` retiré (sans texture).
- `mesh_scream` : `textureMult` utilisé comme texture (la texture principale `1q_explosion_smoke_mult` est absente).
- `blend` 5 (`subtract`) des braises traité comme `alpha`.
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_mis
attach: caster
anims: E_Release
scale: 1.25
rootRotation: 90 0 0          # repère des missiles LoL (avant = Y LoL) -> avant = +Z

emitter: dark wave bg1
  shape: mesh briar_base_e_proj_leadshape
  texture: viego_base_blurnoise
  blend: alpha
  order: -100
  emitterDuration: 1
  burst: 2
  lifetime: 1
  linger: 0.35
  size: 1.5 2 2
  sizeCurve: 0.0025=0.681 1 0.8 | 0.125=0.85 1 1.2 | 1.5=1 1 1.45
  color: 0.68 0.41 0.5 0.35
  colorCurve: 0=1 1 1 0 | 0.169=1 1 1 1 | 0.4=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  drag: 0 3 0
  offset: 0 -1.45 -0.7
  uvOffset: 1 1
  uvScroll: 0=0 -0.8218 | 0.0354=0 -0.5499 | 0.0672=0 -0.3092 | 0.113=0 -0.1424 | 0.5009=0 -0.004
  uvScale: 0.5 0.35
  doubleSided: true
  erosion: annie_skin01_wisp_mult curve 0=0.5453 | 0.1082=0.3604 | 0.2336=0.4978 | 0.3789=0.7104 | 1.0009=0.848
  textureMult: briar_base_e_proj_alpha

emitter: mesh_trail
  shape: mesh briar_base_e_proj_meshtrail
  texture: briar_base_e_proj_alpha5
  blend: alpha
  order: 50
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  linger: 0.45
  size: 0.75 1.02 0.9
  sizeCurve: -0.0035=0.8743 0.8691 0.8691 | 0.0788=0.9267 0.9215 0.9215 | 0.3117=1 1 1
  color: 0.94 0.85 0.85 0.45
  colorCurve: 0=0.4736 0.4736 0.4736 0 | 0.1458=1 1 1 1 | 0.4=1 1 1 1 | 0.6009=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 -1.5 -0.75
  uvOffset: 1 0
  uvScroll: 0=0 0.35
  uvScale: 0.8 0.65
  doubleSided: true
  textureMult: briar_base_e_proj_alpha4

emitter: mesh_scream
  shape: mesh briar_base_e_proj_ringmesh
  texture: briar_base_e_projshapes_alpha3
  blend: alpha
  order: 51
  emitterDuration: 0.4
  rate: 20
  countRandom: 0.7..1
  lifetime: 0.35
  linger: 0.45
  size: 0.45 0.55 0.45
  sizeRandom: x=0.8..1.2 y=0.8..1.2 z=0.8..2
  sizeCurve: 0=0.2166 0.2114 0.2114 | 0.1826=0.8271 0.8301 0.8301 | 0.4551=1.2815 1.2815 1.2815 | 0.9987=1.6271 1.6233 1.6233
  color: 1 1 1 0.65
  colorCurve: 0=0.7643 0.7643 0.7643 0 | 0.1=1 1 1 1 | 0.5819=0.3245 0.0859 0.1472 1 | 1=0.1225 0.0231 0.0516 0
  facing: local
  rotation: 90 0 0
  offset: 0 0 -0.75
  uvOffset: 1 1
  uvScroll: 0=1.25 0.15
  uvScale: 1.5 1
  doubleSided: true
  erosion: 3026_items_noise_02 curve 0.0015=-0.0053 | 0.3433=0.1429 | 0.7076=0.5344 | 0.922=0.8889

emitter: Embers
  shape: stretched
  texture: briar_base_e_projshapes_alpha1
  blend: subtract
  order: 5
  emitterDuration: 0.5
  rate: 50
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

emitter: blackEnergy_trailing
  shape: mesh briar_base_e_proj_blacktrail
  texture: briar_base_e_proj_blackenergy_alpha1b
  blend: alpha
  order: 503
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 0.9 0.7 0.5
  sizeCurve: -0.0134=0.0661 0.2957 0.2785 | 0.2535=0.8356 0.7514 0.7414 | 1=1 0.9 0.8933
  color: 0.67 0.57 0.6 0.8
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.4=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.5 0
  uvScroll: 0=0 -5
  uvScale: 1 1.5
  doubleSided: true
  textureMult: briar_base_e_proj_blackenergy_alpha5

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 200
  emitterDuration: 2
  burst: 1
  lifetime: 2
  size: 9.6 7.4 0
  sizeCurve: 0=0.5 0.5231 0.5231 | 0.5014=1.4769 1.4769 1.4769 | 1=1 1.0308 1.0308
  color: 0.82 0.22 0.34 0.56
  colorCurve: 0=0 0 0 0 | 0.0742=1 1 1 1 | 0.45=1 1 1 1 | 0.998=0 0 1 0
  facing: camera
  offset: 0 0.4 0  # Legacy emitOffset 0 40 0

emitter: head_shapeTrailing_dark
  shape: mesh briar_base_e_proj_darkhead
  texture: briar_base_e_proj_secondary_alpha
  blend: alpha
  order: 495
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 1.35 1.35 1.7
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 0.64 0.58 0.61 0.59
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.1657=1 1 1 1 | 0.4=1 1 1 1 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1.15 0
  uvScroll: 0=-1.5 0
  doubleSided: true
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Missile_Base_EnergyWave1
  shape: mesh briar_base_e_proj_waveshape
  texture: briar_base_e_energywave_alpha
  blend: alpha
  order: 505
  emitterDuration: 2
  burst: 1
  lifetime: 1
  size: 1.55 1.35 1.5
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 0.6815 0.6117 0.6327 0.8
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.1657=1 1 1 1 | 0.4=1 1 1 1 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvScroll: 0=-0.5 0
  uvScale: 0.85 1
  doubleSided: true

emitter: blackEnergy_trailing1
  shape: mesh briar_base_e_proj_blacktrail
  texture: briar_base_e_proj_blackenergy_alpha1b
  blend: additive
  order: 502
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 0.35
  size: 1 0.7 0.6
  sizeCurve: -0.0134=0.0661 0.2957 0.2785 | 0.2535=0.8356 0.7514 0.7414 | 1=1 0.9 0.8933
  color: 1 1 1 0.55
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.4=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.6 0
  uvScroll: 0=0 -5
  uvScale: 1 1.5
  doubleSided: true
  textureMult: briar_base_e_proj_blackenergy_alpha5

emitter: Missile_Base_EnergyWave2
  shape: mesh briar_base_e_proj_waveshape
  texture: briar_base_r_explosion_horizontaledge
  blend: alpha
  order: 504
  emitterDuration: 2
  burst: 1
  lifetime: 1
  size: 1.65 1.35 1.6
  sizeCurve: -0.0134=0.0661 0.4702 0.4531 | 0.1527=0.85 0.7643 0.7543 | 1=1 0.9 0.8933
  color: 1 0.1584 0.3171 0.7412
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.1657=1 1 1 1 | 0.4=1 1 1 1 | 0.5=0.5195 0.5195 0.5195 0
  facing: local
  rotation: 90 0 0
  offset: 0 1.1 0
  uvScroll: 0=-0.5 0
  uvScale: 0.85 1
  doubleSided: true
```
