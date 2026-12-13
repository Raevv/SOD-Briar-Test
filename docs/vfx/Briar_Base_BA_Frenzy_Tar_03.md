# Briar_Base_BA_Frenzy_Tar_03

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Impact de l'attaque de frénésie n° 3 sur la cible : éclats, entailles et halo rouges.

- **Quand** : à l'impact de l'attaque `Attack3_Frenzy`.
- **Où** : sur la cible (centre), tourné vers Briar.
- **Branchement dans le mod** : emplacement d'impact réseau de l'attaque (`fxHitMain`), variante choisie selon l'animation.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Mid_1` | quad étiré (vitesse) | `briar_base_frenzy_swipe_tar` | alpha | 1 d'un coup | 0.3 | 2.5 2 | 1 1 1 1 |
| 2 | `FireCards` | quad | `briar_base_fire` | alpha | 6 d'un coup | 0.65 | 0.8 0.8 | 0.6452 0.6452 0.6452 1 |
| 3 | `Mid_2` | quad étiré (vitesse) | `briar_base_frenzy_swipe_tar` | alpha | 1 d'un coup | 0.3 | 2.5 2 | 1 1 1 1 |
| 4 | `Slash_1` | quad étiré (vitesse) | `briar_ba_swipe_tar` | alpha | 1 d'un coup | 0.5 | 0.2 2 | 1 1 1 1 |
| 5 | `Slash_2` | quad étiré (vitesse) | `briar_ba_swipe_tar` | alpha | 1 d'un coup | 0.5 | 0.2 2 | 1 1 1 1 |
| 6 | `BG_1` | quad étiré (vitesse) | `briar_base_frenzy_swipe_tar` | alpha | 1 d'un coup | 0.2 | 6 2.4 | 0.3754 0.0806 0.0806 1 |
| 7 | `BG_2` | quad étiré (vitesse) | `briar_base_frenzy_swipe_tar` | alpha | 1 d'un coup | 0.2 | 6 2.4 | 0.2392 0.2392 0.2392 1 |
| 8 | `Sheen_1` | quad étiré (vitesse) | `briar_base_lensflare` | additive | 2 d'un coup | 0.2 | 0.6 3.6 | 1 1 1 1 |
| 9 | `Sheen_2` | quad étiré (vitesse) | `briar_base_lensflare` | additive | 2 d'un coup | 0.2 | 0.6 3.6 | 1 1 1 1 |
| 10 | `BitsAdd` | quad étiré (vitesse) | `briar_base_ba_flashtar` | additive | 2 d'un coup | 0.2 | 1.4 2 | 1 1 1 1 |
| 11 | `BitsAdd1` | quad étiré (vitesse) | `briar_base_ba_flashtar` | additive | 2 d'un coup | 0.2 | 1.4 2 | 1 0.7288 0.5833 1 |
| 12 | `FireCards1` | quad | `briar_base_fire` | alpha | 6 d'un coup | 0.65 | 0.8 0.8 | 0.6452 0.6452 0.6452 1 |
| 13 | `bloom_glow` | quad | `briar_base_alpha_backdrop` | additive | 1/s | 0.1 | 2.4 2.4 | 0.9302 0.3634 0.1701 1 |

Durée totale estimée : **0.65 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.
- LoL ne relie que `Tar_03` au nom générique `Briar_BA_Frenzy_Tar` ; on garde une variante par animation (choix validé le 2026-12-13).

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Frenzy_Tar_03
attach: target
anims: Attack3_Frenzy
scale: 1.25

emitter: Mid_1
  shape: stretched
  texture: briar_base_frenzy_swipe_tar
  blend: alpha
  order: 799
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.3
  linger: 10.4
  size: 2.5 2 2
  sizeRandom: x=0.7..1 y=0.7..1.2
  sizeCurve: 0=0 0.3 0 | 0.3=0.5 1.5 1 | 1=0.1 1.25 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.0825=1 1 1 1 | 0.7913=1 1 1 0.9469 | 1=1 1 1 0
  facing: local
  rotation: 0 -90 0
  velocity: 1 -1 0

emitter: FireCards
  shape: quad
  texture: briar_base_fire
  blend: alpha
  order: 1
  burst: 6
  lifetime: 0.65
  size: 0.8 0.8 0.8
  sizeRandom: x=0.65..1.2
  sizeCurve: 0=0.5595 0.5595 0.5595 | 0.1077=0.869 0.869 0.869 | 0.25=1 1 1 | 0.5277=0.75 0.75 0.75 | 1=0.65 0.65 0.65
  color: 0.6452 0.6452 0.6452 1
  colorCurve: 0=1 1 1 1 | 0.2352=0.9139 0.7966 0.9281 0.6042 | 0.5471=0.7997 0.527 0.8329 0.2917 | 1=0.634 0.1354 0.6945 0
  facing: local
  rotation: 1 0 0
  rotationRandom: x=0..360
  velocity: -2 0 0
  velocityRandom: x=0.2..1
  acceleration: 0 0.5 0
  offset: 0 -0.05 0
  spawn: sphere 0.025  # Box 4 5 4
  flipbook: 2 2 frames=4 random
  erosion: briar_base_fire_erosion curve 0=0 | 1=1

emitter: Mid_2
  shape: stretched
  texture: briar_base_frenzy_swipe_tar
  blend: alpha
  order: 799
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.3
  linger: 10.4
  size: 2.5 2 2
  sizeRandom: x=0.7..1 y=0.7..1.2
  sizeCurve: 0=0 0.3 0 | 0.3=0.5 1.5 1 | 1=0.1 1.25 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.0825=1 1 1 1 | 0.7913=1 1 1 0.9469 | 1=1 1 1 0
  facing: local
  rotation: 0 -90 0
  velocity: -1 0 0

emitter: Slash_1
  shape: stretched
  texture: briar_ba_swipe_tar
  blend: alpha
  order: 600
  emitterDuration: 0.7
  burst: 1
  lifetime: 0.5
  linger: 0.6
  size: 0.2 2 0
  color: 1 1 1 1
  colorCurve: 0=1 0.5929 0.2863 1 | 0.11=1 0.5302 0.4353 1 | 0.13=1 0.3608 0.4202 1 | 0.16=0.7843 0.2039 0.6 1 | 0.2=0.2824 0.1216 0.1331 1
  facing: local
  rotation: 90 0 0
  velocity: -50 0 0
  drag: 15 15 15
  offset: 2 0 0  # Legacy emitOffset 200 0 0
  erosion: briar_ba_swipe_tar_erosion curve 0=0 | 1=1

emitter: Slash_2
  shape: stretched
  texture: briar_ba_swipe_tar
  blend: alpha
  order: 600
  emitterDuration: 0.7
  burst: 1
  lifetime: 0.5
  linger: 0.6
  size: 0.2 2 0
  color: 1 1 1 1
  colorCurve: 0=1 0.5929 0.2863 1 | 0.11=1 0.5302 0.4353 1 | 0.13=1 0.3608 0.4202 1 | 0.16=0.7843 0.2039 0.6 1 | 0.2=0.2824 0.1216 0.1331 1
  facing: local
  rotation: 90 0 0
  velocity: 25 -25 0
  drag: 15 15 15
  offset: -1 1 0
  erosion: briar_ba_swipe_tar_erosion curve 0=0 | 1=1

emitter: BG_1
  shape: stretched
  texture: briar_base_frenzy_swipe_tar
  blend: alpha
  order: 599
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.2
  linger: 10.4
  size: 6 2.4 2
  sizeRandom: x=0.7..1 y=0.7..1.2
  sizeCurve: 0=0 0.3 0 | 0.3=0.5 1.5 1 | 1=0.1 1.25 1
  color: 0.3754 0.0806 0.0806 1
  colorCurve: 0=1 1 1 0 | 0.0825=1 1 1 1 | 0.7913=1 1 1 0.9469 | 1=1 1 1 0
  facing: local
  rotation: 0 -90 0
  velocity: 1 -1 0

emitter: BG_2
  shape: stretched
  texture: briar_base_frenzy_swipe_tar
  blend: alpha
  order: 599
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.2
  linger: 10.4
  size: 6 2.4 2
  sizeRandom: x=0.7..1 y=0.7..1.2
  sizeCurve: 0=0 0.3 0 | 0.3=0.5 1.5 1 | 1=0.1 1.25 1
  color: 0.2392 0.2392 0.2392 1
  colorCurve: 0=1 1 1 0 | 0.0825=1 1 1 1 | 0.7913=1 1 1 0.9469 | 1=1 1 1 0
  facing: local
  rotation: 0 -90 0
  velocity: -1 0 0

emitter: Sheen_1
  shape: stretched
  texture: briar_base_lensflare
  blend: additive
  order: 810
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 0.6 3.6 0.02
  sizeCurve: 0=0.7 0.7 0.5 | 0.2=1.82 1.54 1.1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: velocity
  velocity: 0.6 -0.6 0
  doubleSided: true

emitter: Sheen_2
  shape: stretched
  texture: briar_base_lensflare
  blend: additive
  order: 810
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 0.6 3.6 0.02
  sizeCurve: 0=0.7 0.7 0.5 | 0.2=1.82 1.54 1.1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: velocity
  velocity: 0.6 0 0
  doubleSided: true

emitter: BitsAdd
  shape: stretched
  texture: briar_base_ba_flashtar
  blend: additive
  order: 802
  emitterDuration: 0.22
  burst: 2
  lifetime: 0.2
  lifetimeRandom: 0.85..0.9
  linger: 10.3
  size: 1.4 2 0
  sizeRandom: x=0.75..0.8 y=0.75..0.9
  sizeCurve: 0=1 0.2 1 | 0.4=0.7 2 1 | 1=0 0 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 0.1=1 1 0.498 1 | 0.5=1 0.9804 0.298 1 | 0.75=1 0.8549 0.0314 0.9333 | 1=0.5412 0 0.0078 0
  facing: local
  velocity: -2 0.5 0
  velocityRandom: y=-1..1
  spawn: sphere 0.05  # Box 10 0 0
  flipbook: 2 2 frames=4 random
  erosion: briar_base_ba_flashtar_dissolve curve 

emitter: BitsAdd1
  shape: stretched
  texture: briar_base_ba_flashtar
  blend: additive
  order: 801
  emitterDuration: 0.22
  burst: 2
  lifetime: 0.2
  lifetimeRandom: 0.85..0.9
  linger: 10.3
  size: 1.4 2 0
  sizeRandom: x=0.75..0.8 y=0.75..0.9
  sizeCurve: 0=1 0.2 1 | 0.4=0.7 2 1 | 1=0 0 1
  color: 1 0.7288 0.5833 1
  colorCurve: 0=1 1 1 1 | 0.1=1 1 0.498 1 | 0.5=1 0.9804 0.298 1 | 0.75=1 0.8549 0.0314 0.9333 | 1=0.5412 0 0.0078 0
  facing: local
  velocity: 0.6 0 0
  velocityRandom: y=-1..1
  spawn: sphere 0.05  # Box 10 0 0
  flipbook: 2 2 frames=4 random
  erosion: briar_base_ba_flashtar_dissolve curve 

emitter: FireCards1
  shape: quad
  texture: briar_base_fire
  blend: alpha
  order: 1
  burst: 6
  lifetime: 0.65
  size: 0.8 0.8 0.8
  sizeRandom: x=0.65..1.2
  sizeCurve: 0=0.5595 0.5595 0.5595 | 0.1077=0.869 0.869 0.869 | 0.25=1 1 1 | 0.5277=0.75 0.75 0.75 | 1=0.65 0.65 0.65
  color: 0.6452 0.6452 0.6452 1
  colorCurve: 0=1 1 1 1 | 0.2352=0.9139 0.7966 0.9281 0.6042 | 0.5471=0.7997 0.527 0.8329 0.2917 | 1=0.634 0.1354 0.6945 0
  facing: local
  rotation: 1 0 0
  rotationRandom: x=0..360
  velocity: 2 0 0
  velocityRandom: x=0.2..1
  acceleration: 0 0.5 0
  offset: 0 -0.05 0
  spawn: sphere 0.025  # Box 4 5 4
  flipbook: 2 2 frames=4 random
  erosion: briar_base_fire_erosion curve 0=0 | 1=1

emitter: bloom_glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 802
  emitterDuration: 0.4
  rate: 1
  lifetime: 0.1
  size: 2.4 2.4 2.4
  sizeCurve: -0.0036=0.6057 0.6057 0.6057 | 0.1993=0.9821 0.9821 0.9821 | 0.5961=1.2222 1.2222 1.2222 | 1.0018=1.3513 1.3513 1.3513
  color: 0.9302 0.3634 0.1701 1
  colorCurve: 0.2015=1 1 1 1 | 0.9836=0.4677 0.1393 0.163 0
  facing: camera
```
