# Briar_Base_R_Mis_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Impact de l'hÃ©molithe sur la proie.

- **Quand** : quand le projectile touche sa cible
- **Où** : sur la cible touchÃ©e
- **Branchement dans le mod** : emplacement `effectOnEntity` du projectile (RPC du jeu)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `bright_flash` | quad | `briar_base_e_tar_alpha1` | alpha | 1 d'un coup | 0.26 | 2.4 2.4 | 0.6229 0.0526 0.0526 1 |
| 2 | `bright_flash3` | quad | `briar_base_commonflare` | additive | 2 d'un coup | 0.2 | 2.5 2.5 | 1 0.6706 0.7804 1 |
| 3 | `impactStones` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 10 d'un coup | 0.4 | ×3 3 3 | 0.2901 0.2901 0.2901 1 |
| 4 | `Mid` | quad étiré (vitesse) | `briar_base_frenzy_swipe_tar` | alpha | 1 d'un coup | 0.2 | 4 3 | 1 1 1 1 |
| 6 | `CenterTar_Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.2 | 13 13 | 0.92 0.27 0.5703 0.851 |
| 7 | `Spikes_Edge_Dark3` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.8 | 4 1 | 0.6358 0.6358 0.6358 1 |
| 8 | `impactStones3` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 5 d'un coup | 0.4 | ×7 7 7 | 0.6946 0.6946 0.6946 1 |
| 9 | `Spikes_Edge_Dark4` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 10 d'un coup | 0.4 | 4 0.8 | 0.178 0.178 0.178 1 |
| 10 | `shockwave` | quad | `briar_base_e_tar_alpha1` | additive | 2 d'un coup | 0.25 | 1.5 1.5 | 1 1 1 1 |
| 11 | `darkBacker` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | 0.36 | 1.2 1.2 | 0.7452 0.086 0.1766 1 |
| 12 | `Sphere_DarkBG` | maillage `briar_base_r_centeredge` | `briar_base_r_cas_outline` | alpha | 2 d'un coup | 1 | ×5 5 4 | 0.5961 0.0561 0.1821 1 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `Distortion_Scream`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Mis_Tar
attach: target
anims: R_Hit
scale: 1.25

emitter: bright_flash
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: alpha
  order: 801
  emitterDuration: 1
  burst: 1
  lifetime: 0.26
  size: 2.4 2.4 2.4
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.6229 0.0526 0.0526 1
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360

emitter: bright_flash3
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 805
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 2.5 2.5 2.5
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 1 0.6706 0.7804 1
  facing: camera

emitter: impactStones
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 10
  lifetime: 0.4
  lifetimeRandom: 0.5..1
  linger: 1
  size: 3 3 3
  sizeRandom: x=1..2
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.2901 0.2901 0.2901 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 5 0 10
  velocityRandom: x=-1..1 z=0.2..1.5
  drag: 0 0 1
  acceleration: 0 -2 0
  offset: 0 0 -1
  spawn: sphere 0.125  # Box 25 25 25
  flipbook: 4 4 frames=16 random

emitter: Mid
  shape: stretched
  texture: briar_base_frenzy_swipe_tar
  blend: alpha
  order: 799
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.2
  linger: 10.4
  size: 4 3 2
  sizeRandom: x=0.7..1 y=0.7..1.2
  sizeCurve: 0=0 0.3 0 | 0.3=0.5 1.5 1 | 1=0.1 1.25 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.0825=1 1 1 1 | 0.7913=1 1 1 0.9469 | 1=1 1 1 0
  facing: local
  rotation: 0 -90 0
  velocity: 0 0 2

emitter: CenterTar_Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 1000
  emitterDuration: 2
  burst: 1
  lifetime: 0.2
  size: 13 13 13
  color: 0.92 0.27 0.5703 0.851
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0

emitter: Spikes_Edge_Dark3
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 105
  emitterDuration: 0.2
  burst: 5
  lifetime: 0.8
  lifetimeRandom: 0.1..1
  linger: 10.55
  size: 4 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.6358 0.6358 0.6358 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 1 0 9
  velocityRandom: x=-1..1 z=0.5..1
  drag: 4 4 4
  spawn: sphere 0.25  # Box 50 0 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: impactStones3
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 800
  emitterDuration: 1
  burst: 5
  lifetime: 0.4
  lifetimeRandom: 0.5..1
  linger: 1
  size: 7 7 7
  sizeRandom: x=0.8..1.1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.6946 0.6946 0.6946 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 5 0 10
  velocityRandom: x=-1..1 z=0.2..1.5
  drag: 0 0 1
  acceleration: 0 -2 0
  offset: 0 0 -2.5
  spawn: sphere 0.125  # Box 25 25 25
  flipbook: 4 4 frames=16 random

emitter: Spikes_Edge_Dark4
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 384
  emitterDuration: 0.2
  burst: 10
  lifetime: 0.4
  lifetimeRandom: 0.8..1
  size: 4 0.8 0.02
  sizeRandom: x=0.3..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.178 0.178 0.178 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 12 0 0
  drag: 4 4 4
  spawn: sphere 0.1 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: shockwave
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: additive
  order: 150
  emitterDuration: 0.35
  burst: 2
  lifetime: 0.25
  size: 1.5 1.5 1.5
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 1 1 1 1
  colorCurve: 0.1037=1 1 1 1 | 0.8324=0.6688 0.4457 0.4757 0.6863 | 0.9886=0.3718 0.0979 0.2105 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: veigar_skin32_groundlightning_erosion_01 curve 0.005=0.0423 | 0.1812=0.2058 | 0.4182=0.5233 | 0.995=1

emitter: darkBacker
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  emitterDuration: 0.35
  burst: 1
  lifetime: 0.36
  lifetimeRandom: 1..1.1
  size: 1.2 1.2 1.2
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 0.7452 0.086 0.1766 1
  colorCurve: 0.1335=0.6602 0.5307 0.5414 1 | 0.6108=0.2922 0.0886 0.1517 0.6078 | 0.9886=0.1658 0 0.0843 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_poof_dissolve curve 0.005=0.0423 | 0.1174=0.3122 | 0.3508=0.6246 | 0.995=0.9037
  textureMult: briar_base_e_tar_alpha

emitter: Sphere_DarkBG
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_cas_outline
  blend: alpha
  order: 201
  emitterDuration: 3
  burst: 2
  lifetime: 1
  linger: 1
  size: 5 5 4
  sizeCurve: 0=0.6 0.24 0.5 | 0.25=1.8 1.8 1.5 | 0.7=2.04 2.04 1.7 | 1=2.16 2.16 1.8
  color: 0.5961 0.0561 0.1821 1
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true
```
