# Global_SS_Flash

> Fiche générée par `tools/LolVfx` depuis le JSON du mod Workshop Yone (`assets/star_vfx/stars_lol_vfx.json`), puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Départ du Flash (sort d'invocateur de LoL) : éclat et traînée d'étincelles dorées, petits nuages orangés, rayon de lumière vertical et lueur au sol, environ 1 s.

- **Quand** : au lancement du Flash, juste avant la téléportation.
- **Où** : au point de départ, au sol ; ne suit pas Briar (elle est déjà partie).
- **Branchement dans le mod** : au point de départ, sans suivre Briar (`St_Briar_Flash.OnFlashed` → `BriarLoadout.PlayFlashFx` : emplacement d'effet du prefab joué par le serveur avec `DewEffect.PlayNewNetworked`, vu par tous les joueurs).

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `SparklesBurst` | quad | `global_ss_flash_sparkle_2x2` | additive | 30 d'un coup | 1 | 0.3 0.3 | 1 1 1 1 |
| 2 | `SparklesLinger` | quad | `global_ss_flash_sparkle_2x2` | additive | 30/s | 0.8 | 0.3 0.3 | 1 1 1 1 |
| 3 | `CloudPuffs` | quad | `global_ss_flash_cloudpuff` | alpha | 5 d'un coup | 1.25 | 1.6 1.6 | 1 1 1 1 |
| 4 | `Beam` | quad | `global_ss_flash_godray` | additive | 1/s | 0.2 | 1 2 | 1 1 1 1 |
| 5 | `GroundGlow` | quad | `bigglow` | additive | 1 d'un coup | 0.25 | 2 2 | 1 1 1 1 |

Durée totale estimée : **2.4 s**.

## Conversion et approximations

- Source : définitions LoL du sort d'invocateur Flash, lues dans le JSON du mod Workshop Yone (même donnée que `skin0.py`) par `tools/LolVfx` (`JsonSource.cs`). Textures copiées sous leur vrai nom dans `assets-source/lol_global/particles/` (usage local, jamais versionnées).
- Formes `VfxShapeLegacy` (non gérées par le générateur) traduites à la main : `emitOffset` constant → `offset` ; `emitOffset` tourné au hasard sur 2 axes → `spawn: sphere <rayon> radial` ; boîte aléatoire → petite sphère + `offset`.
- `GroundGlow` (`ArbitraryQuad`) : posé à plat au sol (`facing: local` + `rotation: 90 0 0`).
- Non reproduits (comme ailleurs, §4) : `birthAcceleration` (montée des étincelles et des nuages), `birthOrbitalVelocity`, `noise`, `flex`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | « il n'y a pas les FX » du Flash | Version initiale (valeurs LoL converties, formes Legacy traduites à la main) |
| 2026-12-13 | contrôle des captures | rayon `Beam` en rafale (invisible sinon), `GroundGlow` à plat (`ground: true`, nouvelle clé du générateur), `FlareCore` en additif (carré noir) |
| 2026-12-13 | « Validé » (revue Unity) | branché : emplacements `FxFlashFrom` / `FxFlashTo` dans `St_Briar_Flash`, joués par le serveur (`BriarLoadout.PlayFlashFx`, `DewEffect.PlayNewNetworked`) |
| 2026-12-13 | « tout est validé » (test en jeu) | statut ✅ |

## Données (lues par le générateur Unity)

```vfx
effect: Global_SS_Flash
attach: caster
anims:
scale: 1

emitter: SparklesBurst
  shape: quad
  texture: global_ss_flash_sparkle_2x2
  blend: additive
  order: 0
  emitterDuration: 0.5
  burst: 30
  lifetime: 1
  lifetimeRandom: 0.1..1
  linger: 11
  size: 0.3 0.3 0.02
  sizeRandom: x=0.75..1.5 y=0.75..1.5
  sizeCurve: 0=1 1 1 | 0.4=0.5 0.5 0.5 | 0.6=1.5 1.5 1.5 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  rotation: 1 1 1
  velocity: 1 0.02 0
  acceleration: 0 1.75 0
  offset: 0 0.5 0
  spawn: sphere 0.6 radial  # Legacy: offset 0.3-0.9 m up, turned randomly on 2 axes = a sphere around the point
  flipbook: 2 2 frames=4 random

emitter: SparklesLinger
  shape: quad
  texture: global_ss_flash_sparkle_2x2
  blend: additive
  order: 0
  emitterDuration: 0.8
  rate: 30
  lifetime: 0.8
  lifetimeRandom: 0.5..2
  linger: 10.8
  size: 0.3 0.3 0.02
  sizeRandom: x=0.75..1.5 y=0.75..1.5
  sizeCurve: 0=1 1 1 | 0.4=0.5 0.5 0.5 | 0.6=1.5 1.5 1.5 | 1=0 0 0
  color: 1 1 1 1
  facing: camera
  rotation: 1 1 1
  velocity: 0.1 0.02 0
  acceleration: 0 1.25 0
  offset: 0 0.5 0
  spawn: sphere 0.6 radial  # same Legacy shape as SparklesBurst
  flipbook: 2 2 frames=4 random

emitter: CloudPuffs
  shape: quad
  texture: global_ss_flash_cloudpuff
  blend: alpha
  order: 0
  emitterDuration: 0.8
  burst: 5
  lifetime: 1.25
  lifetimeRandom: 0.25..1
  linger: 11.25
  size: 1.6 1.6 1.6
  sizeCurve: 0=0.25 0.25 0.25 | 0.2=0.75 0.75 0.75 | 1=1.1 1.1 1.1
  color: 1 1 1 1
  colorCurve: 0=1 0.6 0.1 0 | 0.3=1 0.6 0.1 0.25 | 1=1 0.6 0.1 0
  facing: camera
  rotation: 1 1 0
  rotationRandom: x=90..360 y=1..360
  spin: 0 200 0
  acceleration: 0 0.5 0
  spawn: sphere 0.3  # Legacy: box x,z ±0.25 m, y 0.5-1 m
  offset: 0 0.75 0

emitter: Beam
  shape: quad
  texture: global_ss_flash_godray
  blend: additive
  order: -1
  emitterDuration: 1
  delay: 0.03
  burst: 1  # LoL rate 1/s emits at once; Unity would wait 1 s (effect already over)
  lifetime: 0.2
  linger: 0
  size: 1 2 0.2
  sizeCurve: 0=2 0.5 1 | 0.3=2 1.5 1 | 0.5=2 3 1 | 1=0.1 0.2 1
  color: 1 1 1 1
  colorCurve: 0=0.5213 0.4596 0.3214 1 | 0.1429=0.9859 0.9817 0.943 1 | 0.2857=0.8759 0.788 0.4847 1 | 0.4286=0.6428 0.5095 0.2937 1 | 0.5714=0.4474 0.3113 0.2356 1 | 0.7143=0.2759 0.1853 0.1459 1 | 0.8571=0.1275 0.0869 0.072 1 | 1=0.0456 0.0299 0.0142 1
  facing: camera
  rotation: 0 0 0
  offset: 0 1 0  # Legacy emitOffset 100

emitter: GroundGlow
  shape: quad
  texture: bigglow
  blend: additive
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 0.25
  linger: 10.25
  size: 2 2 2
  sizeCurve: 0=1 1 1 | 0.5=1 1 0 | 1=0 0 1
  color: 1 1 1 1
  colorCurve: 0=1 0.8 0.2 1 | 0.5=1 0.8 0.2 1 | 1=1 0.8 0.2 0
  facing: local
  rotation: 0 0 0
  ground: true  # ArbitraryQuad turned 90° in LoL = flat on the ground
  offset: 0 0.2 0  # Legacy emitOffset 20
  doubleSided: true
```
