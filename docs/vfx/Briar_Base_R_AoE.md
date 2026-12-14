# Briar_Base_R_AoE

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Grande explosion rouge au sol Ã  l'arrivÃ©e de Briar (zone des dÃ©gÃ¢ts et de la peur).

- **Quand** : arrivÃ©e du bond : explosion
- **Où** : au sol sous la cible
- **Branchement dans le mod** : `BriarWVfx.Broadcast` Ã  l'arrivÃ©e (`Ai_Briar_R.Land`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Shockwave_Out` | maillage `briar_base_r_cas_shockwave` | `briar_base_e_mouth_charge_alpha5` | additive | 1 d'un coup | 1 | ×0.55 0.55 0.55 | 1 1 1 0.76 |
| 2 | `CenterRing` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.9 | 20 20 | 1 1 1 0.48 |
| 3 | `DarkFlash_Subtractive` | quad | `briar_base_alpha_backdrop` | premultiplied | 1 d'un coup | 0.1 | 14 14 | 0.4941 0.9529 1 1 |
| 6 | `Ground_Scorch` | quad | `briar_base_r_groundflash` | additive | 3 d'un coup | 0.3 | 18 18 | 1 1 1 1 |
| 7 | `Noise_` | maillage `briar_base_r_comet_coremesh` | `briar_base_r_impact_novamask` | alpha | 2 d'un coup | 1.5 | ×50 50 -1 | 0 0 0 0.2 |
| 8 | `Dome` | quad | `briar_base_r_dome` | alpha | 2 d'un coup | 0.2 | 14 14 | 1 1 1 1 |
| 9 | `Core_OverlayNoise` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | additive | 2 d'un coup | 1 | ×10 10 40 | 1 1 1 1 |
| 10 | `Core_Mid` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | alpha | 1 d'un coup | 1 | ×10 10 40 | 0.2039 0.1111 0.1096 1 |
| 11 | `Sphere_DarkBG1` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_outline` | alpha | 2 d'un coup | 0.6 | ×8 8 40 | 0.2872 0.1186 0.1006 1 |
| 12 | `Outline_Noise` | maillage `briar_base_r_centeredge` | `briar_base_r_trail_sharpshapes` | additive | 3 d'un coup | 1.4 | ×8 8 1 | 0.8722 0.0857 0.4262 1 |
| 13 | `Outline_Mid` | maillage `briar_base_r_centeredge` | `briar_base_r_trail_sharpshapes` | alpha | 3 d'un coup | 1.4 | ×8 8 1 | 0.3339 0.1058 0.132 1 |
| 14 | `Outline_BG` | maillage `briar_base_r_centeredge` | `briar_base_r_trail_sharpshapes` | alpha | 3 d'un coup | 1 | ×6.65 6.65 1 | 1 1 1 1 |
| 15 | `Sphere_DarkBG2` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_outline` | additive | 3 d'un coup | 0.6 | ×8 8 40 | 1 0.0895 0.4179 1 |
| 16 | `BG_Ring` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | 0.9 | 8 8 | 0.3587 0 0 1 |
| 17 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 2 d'un coup | 0.4 | 14 14 | 0.6786 0.1145 0.3322 1 |
| 18 | `red warbly ring` | maillage `fiddlesticks_base_p_sweeper_edge` | `briar_base_r_aoe_smokeedge` | alpha | 2 d'un coup | 1 | ×9.5 0 9.5 | 1 1 1 1 |
| 19 | `red warbly ring1` | maillage `briar_base_r_tendril` | `briar_base_r_tendrilgradient` | alpha | 1 d'un coup | 1.6 | ×40 40 40 | 0.2807 0.2807 0.2807 0.4392 |
| 20 | `red warbly ring2` | maillage `briar_base_r_tendril` | `briar_base_r_tendrilgradient` | alpha | 1 d'un coup | 1.3 | ×45 45 45 | 0.2807 0.2807 0.2807 0.4392 |
| 21 | `red warbly ring3` | maillage `briar_base_r_tendril` | `briar_base_r_tendrilgradient` | alpha | 1 d'un coup | 1.5 | ×42 42 42 | 0.2807 0.2807 0.2807 0.4392 |
| 22 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 20 d'un coup | 0.4 | 5 2.5 | 0.66 0.66 0.66 0.82 |
| 23 | `Spikes_Edge_Dark1` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 15 d'un coup | 1.5 | 5 1 | 0.6358 0.6358 0.6358 1 |
| 24 | `bright_flash` | quad | `briar_base_alpha_backdrop` | additive | 2 d'un coup | 0.3 | 12 12 | 1 0.3857 0 1 |
| 25 | `windNoise_polar_add` | maillage `briar_base_e_mouth_polarcyl` | `briar_base_r_explosion_outline` | alpha | 5 d'un coup | 0.4 | ×3 3 3 | 0.7779 0.103 0.3652 1 |
| 26 | `Center` | quad étiré (vitesse) | `briar_base_fire` | alpha | 3 d'un coup | 0.8 | 1 1 | 0.4385 0.4385 0.4385 1 |
| 27 | `Rune_` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | alpha | 1 d'un coup | 0.9 | ×17 17 17 | 0.1529 0.0392 0.0392 1 |
| 28 | `Rune_1` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | additive | 4 d'un coup | 0.5 | ×17 17 17 | 0.9661 0.2769 0.6851 1 |
| 29 | `Rune_2` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | alpha | 1 d'un coup | 0.9 | ×17 17 17 | 0.1529 0.0392 0.0392 1 |
| 30 | `Rune_3` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | additive | 4 d'un coup | 0.5 | ×17 17 17 | 0.9661 0.2769 0.6851 1 |
| 31 | `Rune_4` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | alpha | 1 d'un coup | 0.9 | ×17 17 17 | 0.1529 0.0392 0.0392 1 |
| 32 | `Rune_5` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal_explosion` | additive | 4 d'un coup | 0.5 | ×17 17 17 | 0.9661 0.2769 0.6851 1 |
| 33 | `Core_OverlayNoise1` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | additive | 1 d'un coup | 1.5 | ×30 30 30 | 1 1 1 1 |
| 34 | `Core_OverlayNoise2` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | additive | 2 d'un coup | 1 | ×30 30 30 | 1 1 1 1 |
| 35 | `Open` | maillage `gwen_base_w_birthcastmesh02` | `briar_base_r_energynoise` | alpha | 1 d'un coup | 0.5 | ×3 3 3 | 1 1 1 1 |
| 36 | `Embers` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 50 d'un coup | 0.5 | 0.4 0.8 | 1 1 1 1 |
| 37 | `impactStones` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 5 d'un coup | 2 | ×2 2 2 | 0.3725 0.3725 0.3725 1 |

Durée totale estimée : **2 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `CenterRing`, `Ground_Scorch`, `BG_Ring` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `Noise_`, `red warbly ring`, `Rune_`, `Rune_1`, `Rune_2`, `Rune_3`, `Rune_4`, `Rune_5`, `Open`.
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `DistortSlow`, `DistortFAST`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_AoE
attach: targetGround
anims: R_Land
scale: 0.6

emitter: Shockwave_Out
  shape: mesh briar_base_r_cas_shockwave
  texture: briar_base_e_mouth_charge_alpha5
  blend: additive
  order: -10
  emitterDuration: 0.5
  burst: 1
  lifetime: 1
  size: 0.55 0.55 0.55
  sizeCurve: 0=1 1 1 | 0.15=5.8756 5.8756 5.8756 | 0.35=8.225 8.225 8.225 | 0.75=9.5703 9.5703 9.5703 | 1=10 10 10
  color: 1 1 1 0.76
  colorCurve: 0=1 0.9804 0.8078 0 | 0.01=1 0.9608 0.3882 1 | 0.4=1 0.7608 0.3451 0 | 1=1 0.5529 0.0078 0
  facing: local
  offset: 0 2 0  # Legacy emitOffset 0 200 0
  uvOffset: 0 0.1
  uvScroll: 0=0 1 | 0.4=0 0
  uvScale: 1 1.5
  flipV: true
  doubleSided: true

emitter: CenterRing
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 50
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 1
  lifetime: 0.9
  linger: 0.9
  size: 20 20 20
  color: 1 1 1 0.48
  rotation: -90 0 0
  offset: 0 0.05 0

emitter: DarkFlash_Subtractive
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: premultiplied
  order: 5000
  emitterDuration: 1
  burst: 1
  lifetime: 0.1
  size: 14 14 14
  sizeCurve: 0=0.5 0.5 0.5 | 0.2=1.5 1.5 1.5 | 1=0 0 0
  color: 0.4941 0.9529 1 1
  colorCurve: 0=1 1 1 0 | 0.03=1 1 1 1 | 0.5=1 1 1 1 | 1=0.6235 0.6235 0.6235 0
  facing: camera
  rotation: 90 1 90
  rotationRandom: y=1..360
  offset: 0 -0.3 0  # Legacy emitOffset 0 -30 0

emitter: Ground_Scorch
  shape: quad
  texture: briar_base_r_groundflash
  blend: additive
  order: -10
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 3
  lifetime: 0.3
  linger: 2
  size: 18 18 18
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=1 1 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 0.5=1 1 1 1 | 1=1 1 1 0
  rotation: -90 1 0
  rotationRandom: y=0..360
  erosion: briar_base_dissolve_cloudy curve 0=0 | 1=1

emitter: Noise_
  shape: mesh briar_base_r_comet_coremesh
  texture: briar_base_r_impact_novamask
  blend: alpha
  order: -201
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  burst: 2
  lifetime: 1.5
  size: 50 50 -1
  sizeCurve: 0=1 1 1 | 1=1 1 2
  color: 0 0 0 0.2
  colorCurve: 0=1 1 1 1 | 0.4612=1 1 1 0.8142 | 0.7864=1 1 1 0.469 | 1=1 1 1 0
  facing: local
  rotation: -90 1 0
  rotationRandom: y=0..0
  uvScale: 2 1
  doubleSided: true
  textureMult: briar_base_r_fire_noise_bw

emitter: Dome
  shape: quad
  texture: briar_base_r_dome
  blend: alpha
  order: 300
  emitterDuration: 0.91
  delay: 0.01
  burst: 2
  lifetime: 0.2
  size: 14 14 14
  sizeCurve: 0=0.05 0.05 0.05 | 0.3066=0.6915 0.6915 0.6915 | 1=1 1 1
  color: 1 1 1 1
  colorCurve: 0=1 0.8 0.549 1 | 0.2=1 0.8 0.549 0.91 | 0.4=1 0.8 0.549 0.68 | 0.6=1 0.3733 0 0.1882 | 0.7=1 0.1318 0 0
  facing: camera
  rotation: 0 0 0
  rotationRandom: x=360..360 y=0..0
  offset: 0 0.5 0  # Legacy emitOffset 0 50 0
  erosion: briar_base_r_dome curve 0=0 | 0.4=0 | 0.7=1

emitter: Core_OverlayNoise
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: additive
  order: 108
  emitterDuration: 3
  burst: 2
  lifetime: 1
  linger: 1
  size: 10 10 40
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 1 1 1 1
  colorCurve: 0.5=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  offset: 0 1 0
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: briar_base_r_smokeerode curve 0.2=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Core_Mid
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: alpha
  order: 107
  emitterDuration: 3
  burst: 1
  lifetime: 1
  linger: 1
  size: 10 10 40
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 0.2039 0.1111 0.1096 1
  colorCurve: 0.5=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  offset: 0 1 0
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: briar_base_r_smokeerode curve 0.2=0 | 1=2

emitter: Sphere_DarkBG1
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_outline
  blend: alpha
  order: 98
  emitterDuration: 3
  burst: 2
  lifetime: 0.6
  linger: 1
  size: 8 8 40
  sizeCurve: 0=0.6 0.24 0.5 | 0.25=1.8 1.8 1.5 | 0.7=2.04 2.04 1.7 | 1=2.16 2.16 1.8
  color: 0.2872 0.1186 0.1006 1
  colorCurve: 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  offset: 0 1 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1
  uvScale: 3 0.5
  flipV: true
  doubleSided: true

emitter: Outline_Noise
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_trail_sharpshapes
  blend: additive
  order: 104
  emitterDuration: 3
  burst: 3
  lifetime: 1.4
  linger: 1
  size: 8 8 1
  sizeCurve: 0=0.5 0.2 0.5 | 0.2319=2.7027 2.7027 2.7027 | 0.6819=2.9027 2.9027 2.9027 | 0.9819=3.0027 3.0027 3.0027
  color: 0.8722 0.0857 0.4262 1
  colorCurve: 0=1 1 1 0 | 0.0775=1 1 1 1 | 0.385=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.9
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Outline_Mid
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 103
  emitterDuration: 3
  burst: 3
  lifetime: 1.4
  linger: 1
  size: 8 8 1
  sizeCurve: 0=0.5 0.2 0.5 | 0.2319=2.7027 2.7027 2.7027 | 0.6819=2.9027 2.9027 2.9027 | 0.9819=3.0027 3.0027 3.0027
  color: 0.3339 0.1058 0.132 1
  colorCurve: 0=1 1 1 0 | 0.0775=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.9
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2

emitter: Outline_BG
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 102
  emitterDuration: 3
  burst: 3
  lifetime: 1
  linger: 1
  size: 6.65 6.65 1
  sizeCurve: 0=0.5 0.2 0.5 | 0.2319=2.7027 2.7027 2.7027 | 0.6819=2.9027 2.9027 2.9027 | 0.9819=3.0027 3.0027 3.0027
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.0775=1 1 1 1 | 0.5493=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.9
  flipV: true
  doubleSided: true
  erosion: briar_base_r_smokeerode curve 0.4=0 | 1=1

emitter: Sphere_DarkBG2
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_outline
  blend: additive
  order: 99
  emitterDuration: 3
  burst: 3
  lifetime: 0.6
  linger: 1
  size: 8 8 40
  sizeCurve: 0=0.4881 0.2781 0.6973 | 0.2398=0.9225 0.7705 1.2935 | 0.4932=1.1833 1.0466 1.63 | 1=1.26 1.26 1.8
  color: 1 0.0895 0.4179 1
  colorCurve: 0.4=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  offset: 0 1 0
  uvOffset: 0 -0.5
  uvScroll: 0=0 -1
  uvScale: 3 0.3
  flipV: true
  doubleSided: true

emitter: BG_Ring
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 106
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 1
  lifetime: 0.9
  linger: 0.9
  size: 8 8 8
  sizeCurve: 0=0.6973 0.6973 0.6973 | 0.2398=1.3178 1.3178 1.3178 | 0.4932=1.6904 1.6904 1.6904 | 1=1.8 1.8 1.8
  color: 0.3587 0 0 1
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  rotation: -90 0 0
  offset: 0 0.05 0

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 103
  emitterDuration: 1
  burst: 2
  lifetime: 0.4
  linger: 0.9
  size: 14 14 14
  sizeCurve: 0=0 0 0 | 0.3=0.8 0.8 0.8 | 1=1 1 1
  color: 0.6786 0.1145 0.3322 1
  colorCurve: 0=1 1 1 1 | 0.8=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: -90 0 0
  offset: 0 1 0

emitter: red warbly ring
  shape: mesh fiddlesticks_base_p_sweeper_edge
  texture: briar_base_r_aoe_smokeedge
  blend: alpha
  order: -15
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 2
  lifetime: 1
  size: 9.5 0 9.5
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 1 1 1 1
  colorCurve: 0=0.8915 0.1371 0.3761 0.0157 | 0.05=0.8 0.0667 0.4342 1 | 0.1=0.1098 0.0196 0.0627 1 | 1=0.11 0.02 0.06 0
  facing: local
  uvScroll: 0=0.25 0
  uvScale: 4 1
  doubleSided: true
  textureMult: briar_base_r_aoe_smokeedge

emitter: red warbly ring1
  shape: mesh briar_base_r_tendril
  texture: briar_base_r_tendrilgradient
  blend: alpha
  order: 101
  emitterDuration: 1
  burst: 1
  lifetime: 1.6
  size: 40 40 40
  sizeCurve: 0=0.4071 0.4071 0.4071 | 0.2069=0.525 0.525 0.525 | 1=0.715 0.715 0.715
  color: 0.2807 0.2807 0.2807 0.4392
  colorCurve: 0=0.3294 0.0902 0.1176 0 | 0.1127=0.3294 0.0902 0.1176 1 | 0.4343=0.8 0.0667 0.0667 0.6757 | 0.7=0.8 0.07 0.07 0
  facing: local
  rotation: -30 60 0
  spin: 0 5 0
  offset: -1 0 -1
  uvOffset: 0.9 0
  uvScroll: 0=-1.2 0 | 0.4=-1.2 0 | 0.5=-0 0
  doubleSided: true
  textureMult: briar_base_r_aoe_smokeedge

emitter: red warbly ring2
  shape: mesh briar_base_r_tendril
  texture: briar_base_r_tendrilgradient
  blend: alpha
  order: 101
  emitterDuration: 1
  burst: 1
  lifetime: 1.3
  size: 45 45 45
  sizeCurve: 0=0.3132 0.3132 0.3132 | 0.2069=0.4038 0.4038 0.4038 | 1=0.55 0.55 0.55
  color: 0.2807 0.2807 0.2807 0.4392
  colorCurve: 0=1 1 1 1 | 0.1127=1 1 1 1 | 0.4343=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  rotation: -10 -200 0
  spin: 0 -20 0
  offset: -1 0 1
  uvOffset: 0.9 0
  uvScroll: 0=-1 0 | 0.4=-1 0 | 0.5=-0 0
  doubleSided: true
  textureMult: briar_base_r_aoe_smokeedge

emitter: red warbly ring3
  shape: mesh briar_base_r_tendril
  texture: briar_base_r_tendrilgradient
  blend: alpha
  order: 101
  emitterDuration: 1
  burst: 1
  lifetime: 1.5
  size: 42 42 42
  sizeCurve: 0=0.4071 0.4071 0.4071 | 0.2069=0.525 0.525 0.525 | 1=0.715 0.715 0.715
  color: 0.2807 0.2807 0.2807 0.4392
  colorCurve: 0=0.3294 0.0902 0.1176 1 | 0.1127=0.3294 0.0902 0.1176 1 | 0.4343=0.8 0.0667 0.0667 1 | 0.7=0.8 0.07 0.07 0
  facing: local
  rotation: -30 -100 0
  spin: 0 -20 0
  offset: 1 0 0
  uvOffset: 0.9 0
  uvScroll: 0=-1.2 0 | 0.4=-1.2 0 | 0.5=-0 0
  doubleSided: true
  textureMult: briar_base_r_aoe_smokeedge

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 19
  emitterDuration: 0.2
  delay: 0.1
  burst: 20
  lifetime: 0.4
  lifetimeRandom: 0.5..2
  linger: 10.55
  size: 5 2.5 0.02
  sizeRandom: x=0.3..1 y=0.5..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.66 0.66 0.66 0.82
  colorCurve: 0=0.4101 0.0775 0.0388 1 | 0.2629=0.4101 0.0775 0.0388 1 | 1=0.2718 0.0494 0.0247 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 16 0 0
  velocityRandom: x=0.7..1.5
  drag: 4 3 3
  acceleration: 0 -0.1 0
  offset: 2 0 0  # Legacy emitOffset 200 0 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Spikes_Edge_Dark1
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 105
  emitterDuration: 0.2
  burst: 15
  lifetime: 1.5
  lifetimeRandom: 0.1..1
  linger: 10.55
  size: 5 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.6358 0.6358 0.6358 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 8 0 0
  velocityRandom: x=0.7..1.5
  drag: 4 4 4
  offset: 1.5 1 0  # Legacy emitOffset 150 100 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: bright_flash
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  emitterDuration: 1
  burst: 2
  lifetime: 0.3
  size: 12 12 12
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 1 0.3857 0 1
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360
  offset: 0 1 0

emitter: windNoise_polar_add
  shape: mesh briar_base_e_mouth_polarcyl
  texture: briar_base_r_explosion_outline
  blend: alpha
  order: -250
  emitterDuration: 2
  burst: 5
  lifetime: 0.4
  size: 3 3 3
  color: 0.7779 0.103 0.3652 1
  colorCurve: 0=1 1 1 1 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 1 0
  uvScroll: 0=0 -1
  uvScale: 2 1
  textureMult: briar_base_e_mouth_charge_alpha5

emitter: Center
  shape: stretched
  texture: briar_base_fire
  blend: alpha
  order: 100
  burst: 3
  lifetime: 0.8
  lifetimeRandom: 0.5..1
  size: 1 1 1
  sizeRandom: x=1..2
  color: 0.4385 0.4385 0.4385 1
  colorCurve: 0=1 1 1 1 | 0.2=1 0.5216 0.7692 1 | 0.4=1 0.3333 0.5663 1 | 0.6808=1 0.3333 0.3439 0
  facing: velocity
  velocity: 1 1 0
  drag: 2 10 2
  offset: 0 1 0
  spawn: sphere 1 radial
  flipbook: 2 2 frames=4 random

emitter: Rune_
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 0.9
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.1529 0.0392 0.0392 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 1=1 1 1 0
  facing: local

emitter: Rune_1
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: additive
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 4
  lifetime: 0.5
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.9661 0.2769 0.6851 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.5305=0.9092 0.1957 0.1957 0.5961 | 1=0.8963 0.056 0.1176 0
  facing: local

emitter: Rune_2
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 0.9
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.1529 0.0392 0.0392 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 120 0

emitter: Rune_3
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: additive
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 4
  lifetime: 0.5
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.9661 0.2769 0.6851 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.5305=0.9092 0.1957 0.1957 0.5961 | 1=0.8963 0.056 0.1176 0
  facing: local
  rotation: 0 120 0

emitter: Rune_4
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 0.9
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.1529 0.0392 0.0392 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 240 0

emitter: Rune_5
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal_explosion
  blend: additive
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 4
  lifetime: 0.5
  size: 17 17 17
  sizeCurve: 0=0.8 0.8 0.8 | 0.1=1.02 1.02 1.02 | 0.2=1 1 1
  color: 0.9661 0.2769 0.6851 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.5305=0.9092 0.1957 0.1957 0.5961 | 1=0.8963 0.056 0.1176 0
  facing: local
  rotation: 0 240 0

emitter: Core_OverlayNoise1
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: additive
  order: 10
  emitterDuration: 3
  burst: 1
  lifetime: 1.5
  linger: 1
  size: 30 30 30
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  uvOffset: 0.5 0
  uvScroll: 0=0 -0.4 | 0.7=0 -0
  uvScale: 1 0.8
  doubleSided: true
  erosion: aatrox_base_p_smokeerode curve 0.2=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Core_OverlayNoise2
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: additive
  order: 10
  emitterDuration: 3
  burst: 2
  lifetime: 1
  linger: 1
  size: 30 30 30
  sizeCurve: 0=0.767 0.437 0.6973 | 0.2398=1.4496 1.2108 1.2935 | 0.4932=1.8595 1.6447 1.63 | 1=1.98 1.98 1.8
  color: 1 1 1 1
  colorCurve: 0.5=1 1 1 1 | 0.7=1 1 1 0
  facing: local
  rotation: 90 130 0
  uvOffset: 0.5 0
  uvScroll: 0=0 -0.4 | 0.7=0 -0
  uvScale: 1 0.8
  doubleSided: true
  erosion: aatrox_base_p_smokeerode curve 0.2=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Open
  shape: mesh gwen_base_w_birthcastmesh02
  texture: briar_base_r_energynoise
  blend: alpha
  order: 1200
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 0.5
  linger: 1
  size: 3 3 3
  sizeCurve: 0=0.5 1 0.5 | 0.2=1 0.5 1
  color: 1 1 1 1
  colorCurve: 0=1 0 0.359 0 | 0.1=1 0 0.6223 1 | 0.3=0.0902 0 0 1 | 1=0 0 0 0
  facing: local
  uvOffset: 1 0
  uvScroll: 0=0 1.45 | 0.3=0 1.45 | 0.7=0 0.825 | 1=0 0.2
  uvScale: 2 0.1
  doubleSided: true
  textureMult: briar_base_colorhold

emitter: Embers
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 5
  emitterDuration: 4
  burst: 50
  lifetime: 0.5
  lifetimeRandom: 1..3
  size: 0.4 0.8 0
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.1=2 2 0 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=0.8526 0.389 0.6535 1 | 1=0.8722 0.1066 0.0947 1
  facing: velocity
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 0 500 0
  velocity: 0 0 9
  velocityRandom: z=0.5..1
  drag: 0 0 2
  offset: 1.8 0.5 2  # Legacy emitOffset 180 50 200

emitter: impactStones
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 5
  lifetime: 2
  lifetimeRandom: 0.5..1
  linger: 1
  size: 2 2 2
  sizeRandom: x=1..2
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.3725 0.3725 0.3725 1
  colorCurve: 0=1 1 1 1 | 0.5=1 1 1 1 | 1=0.2498 0 0.3799 0
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: -5 5 5
  velocityRandom: x=0.7..2 y=0..1 z=0..1
  drag: 3 3 3
  offset: 0.25 0.25 0.25  # Legacy emitOffset 25 25 25
  flipbook: 4 4 frames=16 random
```
