# Briar_Base_W_Frenzy_Activate

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Entrée en frénésie : les entraves de Briar volent en éclats + contour de bruit rouge.

- **Quand** : au lancement de Blood Frenzy (début du bond).
- **Où** : sur Briar (racine).
- **Branchement dans le mod** : lancement du W (`BriarW.OnCast`), joué sur tous les clients.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Shackle_1` | maillage `briar_base_w_shacklebit_1` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 2 | `Shackle_2` | maillage `briar_base_w_shacklebit_2` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 3 | `Shackle_3` | maillage `briar_base_w_shacklebit_3` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 4 | `Shackle_4` | maillage `briar_base_w_shacklebit_1` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 5 | `Shackle_5` | maillage `briar_base_w_shacklebit_2` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 6 | `Shackle_6` | maillage `briar_base_w_shacklebit_3` | `briar_base_weapon_vfxduplicate` | alpha | 1 d'un coup | 1 | ×2.2 2.2 2.2 | 0.7105 0.7105 0.7105 1 |
| 7 | `Outline_Noise` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 6 d'un coup | 1 | ×12 12 1 | 0.87 0.09 0.43 0.33 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | « trails au dessus du personnage » | entraves et contour abaissés de 1 m (LoL : 2 m, au-dessus de la tête une fois à l'échelle 1,25) |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_W_Frenzy_Activate
attach: caster
anims: W_Cast
scale: 1.25

emitter: Shackle_1
  shape: mesh briar_base_w_shacklebit_1
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 300 0 0
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: 1 1 0  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset 100 200 0

emitter: Shackle_2
  shape: mesh briar_base_w_shacklebit_2
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 0 300 0
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: 0 1 0  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset 0 200 0

emitter: Shackle_3
  shape: mesh briar_base_w_shacklebit_3
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 0 0 300
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: -0.4 1 0.5  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset -40 200 50

emitter: Shackle_4
  shape: mesh briar_base_w_shacklebit_1
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 300 0 0
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: -1 1 0.5  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset -100 200 50

emitter: Shackle_5
  shape: mesh briar_base_w_shacklebit_2
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 0 300 0
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: 0.4 1 0.5  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset 40 200 50

emitter: Shackle_6
  shape: mesh briar_base_w_shacklebit_3
  texture: briar_base_weapon_vfxduplicate
  blend: alpha
  order: 0
  emitterDuration: 1
  burst: 1
  lifetime: 1
  linger: 1
  size: 2.2 2.2 2.2
  sizeRandom: x=0.7..1
  sizeCurve: 0=1 1 1 | 1=0.2 0.2 0.2
  color: 0.7105 0.7105 0.7105 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  spin: 0 0 300
  velocity: 1 0 2
  velocityRandom: x=-1..1 z=0.2..1.3
  drag: 0 0 2
  acceleration: 0 -0.1 0
  offset: -1 1 0  # abaissé de 1 (revue Unity 2026-12-13) ; LoL Legacy emitOffset -100 200 0

emitter: Outline_Noise
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: -101
  emitterDuration: 3
  burst: 6
  lifetime: 1
  linger: 1
  size: 12 12 1
  color: 0.87 0.09 0.43 0.33
  colorCurve: 0=1 1 1 1 | 0.5=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0.8 0  # abaissé de 1 (revue Unity 2026-12-13)
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1 | 0.5=0 -0.2
  uvScale: 3 0.9
  flipV: true
  doubleSided: true
  erosion: briar_base_r_explosion_horizontaledge_v2_dissolve curve 0=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4
```
