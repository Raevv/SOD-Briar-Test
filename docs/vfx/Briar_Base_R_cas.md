# Briar_Base_R_cas

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Onde rouge et poussiÃ¨re au sol au moment du coup de pied.

- **Quand** : lancement du R : coup de pied dans l'hÃ©molithe, Ã  la fin du temps de lancement (1 s), dÃ©but du clip `Spell4_Cast`
- **Où** : au sol sous Briar
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Cast`, chaque machine)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `shockwaves2` | maillage `briar_base_r_smokeringmesh` | `briar_base_r_smokering_t` | alpha | 1 d'un coup | 0.8 | ×0.5 0.5 6 | 0.1491 0.0519 0.0824 1 |
| 2 | `Cast_Towards` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 6 d'un coup | 0.3 | 0.6 0.6 | 0.8378 0.2174 0.7308 1 |
| 3 | `Cast_Towards1` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 3 d'un coup | 0.3 | 0.6 0.6 | 1 1 1 1 |
| 4 | `Projected` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.3 | 6 6 | 0.87 0.15 0.48 0.32 |
| 6 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 3 d'un coup | 0.8 | 4 1 | 0.6358 0.6358 0.6358 1 |
| 7 | `Nebula_Smoke1` | quad | `briar_base_smokesiwlr_02` | alpha | 7 d'un coup | 0.55 | 1.1 1.1 | 1 1 1 0.42 |
| 8 | `Spikes_Edge_Dark1` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.5 | 4 1 | 0.2859 0.2859 0.2859 1 |

Durée totale estimée : **1.2 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `Projected`, `Nebula_Smoke1` → `ground: true` + `facing: local`.
- Émetteurs retirés (primitive non gérée par le générateur, sans équivalent simple) : `Smoke1` (Ray).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `Distortion_Scream`.
- Décalques `Nebula_Smoke1` et `Projected` posés au sol (LoL les place à 1-2,5 m : plaque au-dessus de la tête sur la capture).
- Hauteur des émetteurs ramenée de 1-1,5 m à 0,8 m (hauteur de départ du projectile) : anneaux en plaque au-dessus de la tête sur la capture.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_cas
attach: caster
anims: Spell4_Cast
scale: 1.25

emitter: shockwaves2
  shape: mesh briar_base_r_smokeringmesh
  texture: briar_base_r_smokering_t
  blend: alpha
  order: 501
  emitterDuration: 1
  delay: 0.2
  burst: 1
  lifetime: 0.8
  linger: 0.7
  size: 0.5 0.5 6
  sizeCurve: 0=0.8 0.8 0.8 | 0.2=1.5 1.5 1 | 1=2 2 2
  color: 0.1491 0.0519 0.0824 1
  colorCurve: 0.1=1 1 1 1 | 0.3=1 1 1 0.13 | 1=1 1 1 0.06
  facing: local
  rotation: -90 0 0
  velocity: 0 5 0
  drag: 0 1 0
  offset: 0 0.8 0.25  # LoL y 1.5, lowered to the missile height (2026-12-14)
  # texDiv 0.5 1 (< 1): not a flipbook, probably UV tiling; check visually (uvScale)
  uvScroll: 0=0.75 0
  uvScale: 0.5 1
  doubleSided: true
  erosion: briar_base_r_smokering_d curve 0=0.1 | 0.1=0.25 | 1=1

emitter: Cast_Towards
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 80
  emitterDuration: 1
  burst: 6
  lifetime: 0.3
  lifetimeRandom: 0.5..1.2
  linger: 2
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1.2
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=1 1 1 | 1=0 0 0
  color: 0.8378 0.2174 0.7308 1
  colorCurve: 0=1 1 1 0 | 0.2=1 0.5544 0.5216 1 | 1=1 0.02 0.5995 1
  facing: velocity
  rotation: 90 90 0
  velocity: 1 20 1
  velocityRandom: x=-1..1 y=-0.1..1 z=-1..1
  drag: 4 2 4
  offset: 0 0.8 0.25  # LoL y 1.3, lowered to the missile height (2026-12-14)
  spawn: sphere 0.05  # Box 10 0 0

emitter: Cast_Towards1
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 520
  emitterDuration: 1
  burst: 3
  lifetime: 0.3
  lifetimeRandom: 0.5..1.2
  linger: 2
  size: 0.6 0.6 0.6
  sizeRandom: x=0.7..1.2
  sizeCurve: 0=0.2 0.2 0.2 | 0.2=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 0.5544 0.5216 1 | 1=1 0.02 0.5995 1
  facing: velocity
  rotation: 90 90 0
  velocity: 1 20 1
  velocityRandom: x=-1..1 y=0.5..1 z=-1..1
  drag: 4 2 4
  offset: 0 0.8 0.25  # LoL y 1.3, lowered to the missile height (2026-12-14)
  spawn: sphere 0.05  # Box 10 0 0

emitter: Projected
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  delay: 0.1
  burst: 1
  lifetime: 0.3
  size: 6 6 6
  color: 0.87 0.15 0.48 0.32
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 1=1 1 1 0
  rotation: -90 0 0
  offset: 0 0.05 0  # LoL 0 1 0: decal lowered to the ground

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 105
  emitterDuration: 0.2
  burst: 3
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
  velocity: 0 9 0
  velocityRandom: x=-1..1 z=0.5..1
  drag: 4 4 4
  offset: 0 0.8 0.25  # LoL y 1, lowered to the missile height (2026-12-14)
  spawn: sphere 0.05  # Box 10 0 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

emitter: Nebula_Smoke1
  shape: quad
  texture: briar_base_smokesiwlr_02
  blend: alpha
  order: 0
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 7
  lifetime: 0.55
  lifetimeRandom: 0.75..1.65
  size: 1.1 1.1 0.9
  sizeRandom: x=0.5..1.25 y=0.5..1.3 z=0.5..1.25
  sizeCurve: 0=1 1 1 | 0.2=2 2 2 | 0.4=2 2 2 | 1=3 3 3
  color: 1 1 1 0.42
  colorCurve: 0=0.1643 0.0616 0.0881 0.7804 | 0.25=0.1643 0.0616 0.0881 0.7804 | 0.5=0.1643 0.0616 0.0881 0.7804 | 1=0.0716 0.024 0.0353 0
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 9 0 0
  velocity: 5 0.5 0
  velocityRandom: x=0.5..1
  drag: 6 6 6
  offset: 0 0.05 0  # LoL Legacy emitOffset 0 250 25: decal lowered to the ground (2026-12-14, capture: plate above the head)
  uvOffset: 1 1
  uvScroll: 0=0.15 0.35
  textureMult: briar_base_smokeswirl_01

emitter: Spikes_Edge_Dark1
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: -200
  emitterDuration: 0.2
  burst: 5
  lifetime: 0.5
  lifetimeRandom: 0.5..1.25
  linger: 10.55
  size: 4 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=0.7 0.7 1 | 1=0.56 0.7 0
  color: 0.2859 0.2859 0.2859 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 2.5 2.5 2.5
  velocityRandom: x=0.7..1.5
  drag: 4 4 4
  offset: 0 0.8 0  # LoL y 1, lowered to the missile height (2026-12-14)
  spawn: cylinder 0
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1

```
