# Briar_Base_E_Charge_Up

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Lueur et énergie qui montent le long du corps de Briar, voile sombre au sol et marques de direction au sol (rectangle et flèche) pendant toute la charge du E.

- **Quand** : Début de la charge (`Ai_Briar_E.OnCreate`), animation `Spell3_Windup` (station `E_Charge`)
- **Où** : Sur Briar (suit Briar) ; arrêté (fondu) à la relance
- **Branchement dans le mod** : `BriarEFx.OnChargeStart` → `BriarWVfx.Broadcast` (hôte → clients) ; arrêt : message `-Briar_Base_E_Charge_Up` ; sons `e_cast` + `e_charge` (`BriarSfx.FxSounds`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Char_EnergyFlow` | maillage `briar_base_e_body_swirlup` | `briar_base_r_fire_noise_bw` | additive | 2 d'un coup | 2 | ×2.5 2.5 2.5 | 0.94 0.08 0.62 0.33 |
| 2 | `AvatarMesh_Add` | quad | `briar_base_colorhold` | additive | 3 d'un coup | 1.5 | 2 2 | 0 0 0 0.43 |
| 3 | `dark_wispy_backer` | maillage `briar_base_e_tellsquare` | `shaco_skin08_z_nebula-erode` | alpha | 1 d'un coup | 2 | ×5 1 5.6 | 0.31 0.31 0.31 0.4 |
| 4 | `Embers` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 10/s | 0.5 | 0.4 0.8 | 1 1 1 1 |
| 5 | `AvatarMesh_Dark` | quad | `briar_base_colorhold` | alpha | 3 d'un coup | 1.5 | 2 2 | 0 0 0 0.28 |
| 6 | `dirLine_decal` | quad | `briar_base_e_decal_dirline_alpha` | alpha | 1 d'un coup | 1.5 | 8.2 6 | 1 1 1 0.91 |
| 7 | `dirLine_decal_ready` | quad | `briar_base_e_decal_dirline_alphab` | additive | 1 d'un coup | 1.5 | 8.2 6 | 1 1 1 0.87 |
| 8 | `rectAoe_NoiseAdd` | quad | `briar_base_e_rectarea_alpha` | additive | 1/s | 2 | 8 6 | 1 0.59 0.82 0.25 |

Durée totale estimée : **5.5 s**.

## Conversion et approximations

- `AvatarMesh_Add`, `AvatarMesh_Dark` retirés : `VfxPrimitiveAttachedMesh` (recolore le maillage de Briar), non géré par le générateur.
- `dirLine_decal`, `dirLine_decal_ready`, `rectAoe_NoiseAdd` : quads LoL couchés au sol → `ground: true`, `facing: local`, `rotation: 90` (longueur 8,2 m tournée vers l'avant). Le jeu affiche aussi son propre indicateur de visée (flèche) : les deux se superposent.
- `scale: 1` (et non 1,25) : les marques au sol correspondent à la portée du sort.
- `erosion`, `textureMult` : voir guide §4.
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Charge_Up
attach: caster
anims: E_Charge
scale: 1

emitter: Char_EnergyFlow
  shape: mesh briar_base_e_body_swirlup
  texture: briar_base_r_fire_noise_bw
  blend: additive
  order: 2
  emitterDuration: 1
  burst: 2
  lifetime: 2
  linger: 0.2
  size: 2.5 2.5 2.5
  sizeCurve: -0.003=0.8042 0.8042 0.8042 | 1.003=1.0879 1.0879 1.0879
  color: 0.94 0.08 0.62 0.33
  colorCurve: 0=0.7105 0.0796 0.5009 0 | 0.5=0.7139 0.1207 0.3136 1 | 1=1 1 1 0
  facing: local
  offset: 0 0 -0.15
  uvScroll: 0.0105=0 1.5 | 0.4228=0 1.8333 | 1.0015=0 2.9921
  uvScale: 2 0.8
  doubleSided: true
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: dark_wispy_backer
  shape: mesh briar_base_e_tellsquare
  texture: shaco_skin08_z_nebula-erode
  blend: alpha
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 2
  burst: 1
  lifetime: 2
  linger: 0.45
  size: 5 1 5.6
  sizeCurve: 0=1.2 1 1 | 1=1.3495 1 1
  color: 0.31 0.31 0.31 0.4
  colorCurve: 0=1 1 1 0 | 0.1033=1 1 1 0.31 | 0.65=1 1 1 0.87 | 1=1 1 1 0
  facing: local
  rotation: 0 90 0
  offset: 0 -0 -2
  uvOffset: 1 -0.9
  uvScroll: 0=-0.4 0
  uvScale: 1.75 1
  erosion: shaco_skin08_z_nebula-erode curve 0=0.75 | 0.5=0.4
  textureMult: briar_base_e_charge_decal_alpha

emitter: Embers
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 5
  emitterDuration: 4
  rate: 10
  lifetime: 0.5
  lifetimeRandom: 1..3
  size: 0.4 0.8 0
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.1=1 1 0 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=0.8526 0.389 0.6535 1 | 1=0.8722 0.1066 0.0947 1
  facing: velocity
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 0 500 0
  velocity: 0 0 9
  velocityRandom: z=0.5..1
  drag: 0 0 2
  spawn: sphere 1  # Box 180 50 200
  offset: 0 0.3 0

emitter: dirLine_decal
  shape: quad
  texture: briar_base_e_decal_dirline_alpha
  blend: alpha
  order: 1
  emitterDuration: 3
  burst: 1
  lifetime: 1.5
  linger: 0.15
  size: 8.2 6 0.24
  color: 1 1 1 0.91
  colorCurve: 0=0.4167 0.1067 0.399 0 | 0.1=0.7086 0.1779 0.3105 1 | 0.9871=0.9395 0.2543 0.4459 1
  facing: local
  rotation: 90 0 0
  offset: 0 0 2
  erosion: briar_base_e_decal_dirline_alpha1 curve 0=1 | 0.1002=0.7599 | 0.187=0.4301 | 0.2959=0.2581 | 0.9677=0
  textureMult: briar_base_e_proj_alpha3
  ground: true

emitter: dirLine_decal_ready
  shape: quad
  texture: briar_base_e_decal_dirline_alphab
  blend: additive
  order: 1
  emitterDuration: 3
  burst: 1
  lifetime: 1.5
  linger: 0.15
  size: 8.2 6 0.24
  color: 1 1 1 0.87
  colorCurve: 0=1 1 1 0 | 0.2396=1 1 1 0.7608 | 0.7374=1 1 1 1 | 0.9713=1 1 1 0.6392
  facing: local
  rotation: 90 0 0
  offset: 0 0 2
  erosion: briar_base_e_decal_dirline_alpha1 curve 0=1 | 0.1002=0.7599 | 0.187=0.4301 | 0.2959=0.2581 | 0.9677=0
  textureMult: briar_base_e_proj_secondary_alpha1
  ground: true

emitter: rectAoe_NoiseAdd
  shape: quad
  texture: briar_base_e_rectarea_alpha
  blend: additive
  order: 5
  emitterDuration: 2
  rate: 1
  lifetime: 2
  linger: 0.45
  size: 8 6 0.02
  color: 1 0.59 0.82 0.25
  colorCurve: 0.0097=0.0409 0.0409 0.0409 0 | 0.1532=0.382 0.382 0.382 0.2941 | 0.3339=1 1 1 1
  facing: local
  rotation: 90 0 0
  offset: 0 0 2
  erosion: briar_base_r_lightpillar curve 0=1 | 0.5=0
  textureMult: shaco_skin08_z_nebula-erode
  ground: true
```
