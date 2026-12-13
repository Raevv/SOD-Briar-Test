# Briar_Base_Crit_Attack_Hit_01

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

## Résumé

Impact d’un **coup critique** sur la cible. Même base que l’impact normal, en plus fort : pointes plus grandes et plus nombreuses (`Spikes_Edge_Dark` + `Spikes_Edge_Dark1`), tache sombre plus opaque, halo plus intense, et une **onde de choc** additive (`shockwave`).

- **Quand** : à l’impact d’un coup critique.
- **Où** : sur la cible, au centre de son corps.
- La texture d’érosion de l’onde de choc (`veigar_skin32_groundlightning_erosion_01`, dossier partagé de LoL) n’a pas été fournie ; sans effet ici puisque l’érosion est approchée par un fondu.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `bright_flash` | quad | `briar_base_commonflare` | additive | 2 d'un coup | 0.1 | 0.6 0.6 | 0.9051 0.7194 0.4564 1 |
| 2 | `darkBacker` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | 0.36 | 1.3 1.3 | 0.75 0.09 0.52 1 |
| 3 | `flashBlend` | quad | `briar_base_flash02` | alpha | 2 d'un coup | 0.1333 | 1.2 1.2 | 0.9195 0.4644 0.8978 1 |
| 4 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 3 d'un coup | 0.4 | 2.4 1 | 1 1 1 1 |
| 5 | `Spikes_Edge_Dark1` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.4 | 2.4 1 | 0.6041 0.6041 0.6041 1 |
| 6 | `GlowFlash` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.25 | 3.4 3.4 | 0.92 0.27 0.57 0.8 |
| 7 | `bright_flash1` | quad | `briar_base_e_tar_alpha1` | alpha | 1 d'un coup | 0.2 | 1.2 1.2 | 0.5412 0.5412 0.5412 1 |
| 8 | `Outline_Noise` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 1 d'un coup | 0.5 | ×6 6 1 | 0.1918 0.1918 0.1918 1 |
| 9 | `Embers1` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 5 d'un coup | 0.2 | 0.4 0.8 | 1 1 1 1 |
| 10 | `shockwave` | quad | `briar_base_e_tar_alpha1` | additive | 2 d'un coup | 0.25 | 1.5 1.5 | 1 1 1 0.46 |

Durée totale estimée : **0.5 s**.

## Conversion et approximations

- **Tailles des quads** 🔶 : taille Unity = échelle LoL × 0,01 × 2 (on suppose que LoL donne un demi-côté). Le facteur global `scale` (en haut du bloc) permet de tout corriger d’un coup.
- **Hasard** : `xxxRandom: a..b` = multiplicateur tiré entre a et b à la naissance (tables de probabilité LoL).
- **Émission radiale** (`spawn: sphere … radial`) : la vitesse part du centre vers l’extérieur (étoile de pointes).
- **Non gérés par URP Particles/Unlit, approchés** : `erosion` (dissolution par une texture de bruit) → simple fondu d’alpha suivant la même courbe ; `textureMult` (2e texture multipliée) → le générateur multiplie les deux PNG en une seule texture ; `colorLookUpTypeY` ignoré.
- **Orientation** : `camera` = toujours face à la caméra (la rotation X de LoL est alors la rotation dans le plan) ; `velocity` = étiré dans le sens du mouvement ; `local` = orienté dans le repère de l’effet.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | « augmenter un peu la taille, x1.25, plus lisible (gros monstres) » — après test en jeu | `scale: 1.25` |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Crit_Attack_Hit_01
attach: target
anims: Crit
scale: 1.25

emitter: bright_flash
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 405
  emitterDuration: 1
  burst: 2
  lifetime: 0.1
  size: 0.6 0.6 0.6
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.9051 0.7194 0.4564 1
  facing: camera

emitter: darkBacker
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 390
  emitterDuration: 0.35
  burst: 1
  lifetime: 0.36
  lifetimeRandom: 1..1.1
  size: 1.3 1.3 1.3
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 0.75 0.09 0.52 1
  colorCurve: 0.1335=0.6602 0.5307 0.5414 1 | 0.6108=0.2922 0.0886 0.1517 0.6078 | 0.9886=0.1658 0 0.0843 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_poof_dissolve curve 0.005=0.0423 | 0.1174=0.3122 | 0.3508=0.6246 | 0.995=0.9037
  textureMult: briar_base_e_tar_alpha

emitter: flashBlend
  shape: quad
  texture: briar_base_flash02
  blend: alpha
  order: 402
  emitterDuration: 1
  burst: 2
  lifetime: 0.1333
  linger: 1
  size: 1.2 1.2 1.2
  sizeRandom: x=0.7..1 y=0.7..1
  sizeCurve: 0=0 0 0 | 0.15=3 3 3 | 0.5=1 1 1 | 1=0 0 0
  color: 0.9195 0.4644 0.8978 1
  facing: local
  rotation: 360 0 1
  rotationRandom: x=0..1

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 390
  emitterDuration: 0.2
  burst: 3
  lifetime: 0.4
  lifetimeRandom: 0.8..1
  size: 2.4 1 0.02
  sizeRandom: x=0.3..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=1 1 1 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 3 0 0
  drag: 4 4 4
  spawn: sphere 0.1 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Spikes_Edge_Dark1
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 384
  emitterDuration: 0.2
  burst: 5
  lifetime: 0.4
  lifetimeRandom: 0.8..1
  size: 2.4 1 0.02
  sizeRandom: x=0.3..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.6041 0.6041 0.6041 1
  colorCurve: 0=0.3924 0.3924 0.3924 1 | 0.2629=0.2289 0.2289 0.2289 1 | 1=1 1 1 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 6 0 0
  drag: 4 4 4
  spawn: sphere 0.1 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: GlowFlash
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 600
  burst: 1
  lifetime: 0.25
  size: 3.4 3.4 3.4
  color: 0.92 0.27 0.57 0.8
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera

emitter: bright_flash1
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: alpha
  order: 395
  emitterDuration: 1
  burst: 1
  lifetime: 0.2
  size: 1.2 1.2 1.2
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.5412 0.5412 0.5412 1
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360

emitter: Outline_Noise
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: -101
  emitterDuration: 3
  burst: 1
  lifetime: 0.5
  lifetimeRandom: 0.5..1
  linger: 1
  size: 6 6 1
  sizeCurve: 0=0.4 0.4 0.4 | 1=1.5 1.5 1
  color: 0.1918 0.1918 0.1918 1
  colorCurve: 0=1 1 1 1 | 0.7=1 1 1 1 | 0.8873=1 1 1 0.6622 | 1=1 1 1 0
  facing: local
  rotation: 90 1 0
  rotationRandom: y=0..360
  uvOffset: 0 -0.7
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.9
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2

emitter: Embers1
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 5
  emitterDuration: 4
  burst: 5
  countRandom: 0.5..1.5
  lifetime: 0.2
  lifetimeRandom: 1..2
  size: 0.4 0.8 0
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.1=2 2 0 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=0.8526 0.389 0.6535 1 | 1=0.8722 0.1066 0.0947 1
  facing: velocity
  rotation: 1 0 0
  rotationRandom: x=0..360
  spin: 0 500 0
  velocity: 0 0 3
  velocityRandom: z=0.5..1.5
  drag: 0 0 1
  spawn: cylinder 0 radial

emitter: shockwave
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: additive
  order: 450
  emitterDuration: 0.35
  burst: 2
  lifetime: 0.25
  size: 1.5 1.5 1.5
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 1 1 1 0.46
  colorCurve: 0.1037=1 1 1 1 | 0.8324=0.6688 0.4457 0.4757 0.6863 | 0.9886=0.3718 0.0979 0.2105 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: veigar_skin32_groundlightning_erosion_01 curve 0.005=0.0423 | 0.1812=0.2058 | 0.4182=0.5233 | 0.995=1
```
