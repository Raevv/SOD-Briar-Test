# Briar_Base_R_Berserk_Target

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Marque de la proie pendant l'HÃ©matomanie.

- **Quand** : pendant toute l'HÃ©matomanie
- **Où** : sur la proie marquÃ©e, la suit
- **Branchement dans le mod** : `Se_Briar_R_Mark` (effet d'Ã©tat rÃ©pliquÃ©, clonÃ© du marquage de Death Mark) : jouÃ© en boucle sur chaque machine tant que la marque existe

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Marker4` | quad | `briar_base_r_berserktar_alpha1` | alpha | 1/s | 1 | 1 1 | 0.81 0.81 0.81 0.8 |
| 2 | `Marker5` | quad | `briar_base_r_berserktar_alpha1b` | alpha | 1/s | 1 | 0.7 0.7 | 0.5 0.5 0.5 0.8 |
| 3 | `Marker6` | quad | `briar_base_r_berserktar_alpha1` | additive | 1/s | 1 | 1 1 | 1 1 1 0.43 |
| 4 | `impactStones` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 9/s | 1 | ×1 1 1 | 0.7639 0.4747 0.4747 1 |
| 5 | `impactStones1` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 4/s | 1 | ×2.5 2.5 2.5 | 0.7009 0.5525 0.5878 1 |
| 6 | `glowBacker` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | -1 | 2.5 2.5 | 0.1285 0.0263 0.0876 1 |
| 7 | `wisp` | quad | `briar_base_r_berserktar_alpha` | alpha | 1/s | 1 | 1.3 4 | 1 1 1 1 |
| 8 | `wisp1` | quad | `briar_base_r_target_flare` | alpha | 1/s | 0.4 | 1.4 2.9 | 1 0.048 0.6305 1 |
| 10 | `noiseBacker` | maillage `briar_base_r_extradecal_polarcyl` | `shaco_skin08_z_nebula-erode` | alpha | 1 d'un coup | -1 | ×1.2 1.2 1.2 | 0.53 0.53 0.53 0.51 |
| 11 | `outerTendrils` | maillage `briar_base_r_extradecal_dirplanes` | `briar_base_e_mouth_charge_alpha7` | alpha | 0.5/s | 2 | ×1.15 1.15 1.15 | 0.5374 0.4425 0.4767 0.5961 |

Durée totale estimée : **2 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `Marker4`, `Marker5`, `Marker6`, `glowBacker`, `wisp` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `noiseBacker`, `outerTendrils`.
- Émetteurs retirés (primitive non gérée par le générateur, sans équivalent simple) : `ray` (Ray).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Berserk_Target
attach: target
anims: R_Mark
scale: 1.25

emitter: Marker4
  shape: quad
  texture: briar_base_r_berserktar_alpha1
  blend: alpha
  order: -200
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  rate: 1
  lifetime: 1
  size: 1 1 1
  sizeCurve: 0.026=0.9999 0.9999 0.9999 | 0.1802=1.0302 1.0302 1.0302 | 0.3371=0.9998 0.9998 0.9998 | 0.9399=1 1 1
  color: 0.81 0.81 0.81 0.8
  rotation: 90 0 0

emitter: Marker5
  shape: quad
  texture: briar_base_r_berserktar_alpha1b
  blend: alpha
  order: -198
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  rate: 1
  lifetime: 1
  size: 0.7 0.7 0.7
  sizeCurve: 0.026=0.9999 0.9999 0.9999 | 0.1802=1.0302 1.0302 1.0302 | 0.3371=0.9998 0.9998 0.9998 | 0.9399=1 1 1
  color: 0.5 0.5 0.5 0.8
  rotation: 90 0 0

emitter: Marker6
  shape: quad
  texture: briar_base_r_berserktar_alpha1
  blend: additive
  order: -199
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  rate: 1
  lifetime: 1
  size: 1 1 1
  sizeCurve: 0.026=0.9999 0.9999 0.9999 | 0.1802=1.0302 1.0302 1.0302 | 0.3371=0.9998 0.9998 0.9998 | 0.9399=1 1 1
  color: 1 1 1 0.43
  colorCurve: 0.0081=1 1 1 0 | 0.1435=1 1 1 1 | 0.4565=1 1 1 0 | 0.8629=1 1 1 0
  rotation: 90 0 0

emitter: impactStones
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 55
  rate: 9
  lifetime: 1
  linger: 1
  size: 1 1 1
  sizeRandom: x=0.5..1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.7639 0.4747 0.4747 1
  colorCurve: 0=1 1 1 1 | 1=0.337 0.224 0.2947 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 0.75 0 0
  drag: 0 1 0
  spawn: cylinder 1 radial
  flipbook: 4 4 frames=16 random

emitter: impactStones1
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 55
  rate: 4
  lifetime: 1
  linger: 1
  size: 2.5 2.5 2.5
  sizeRandom: x=0.5..1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 0.7009 0.5525 0.5878 1
  colorCurve: 0=1 1 1 1 | 1=0.337 0.224 0.2947 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 0.75 0 0
  drag: 0 1 0
  spawn: cylinder 1 radial
  flipbook: 4 4 frames=16 random

emitter: glowBacker
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: -500
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 2
  burst: 1
  lifetime: -1
  size: 2.5 2.5 2.5
  color: 0.1285 0.0263 0.0876 1
  rotation: 90 0 0

emitter: wisp
  shape: quad
  texture: briar_base_r_berserktar_alpha
  blend: alpha
  order: -350
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  rate: 1
  lifetime: 1
  linger: 0.3
  size: 1.3 4 0.02
  sizeCurve: 0=2 0.6 1 | 0.2=2 1 1 | 1=2 1.2 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=1 1 1 0
  rotation: 0 1 0
  offset: 0 1.4 0  # Legacy emitOffset 0 140 0

emitter: wisp1
  shape: quad
  texture: briar_base_r_target_flare
  blend: alpha
  order: 200
  rate: 1
  lifetime: 0.4
  linger: 1
  size: 1.4 2.9 0.16
  sizeCurve: 0=2 0.6 1 | 0.2=2 1 1 | 1=2 1.2 1
  color: 1 0.048 0.6305 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=0.6667 0 0 0
  facing: camera
  rotation: 0 1 0
  offset: 0 1 0  # Legacy emitOffset 0 100 0

emitter: noiseBacker
  shape: mesh briar_base_r_extradecal_polarcyl
  texture: shaco_skin08_z_nebula-erode
  blend: alpha
  order: -350
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  burst: 1
  lifetime: -1
  size: 1.2 1.2 1.2
  color: 0.53 0.53 0.53 0.51
  facing: local
  uvScroll: 0=0 0.35
  uvScale: 2 0.5
  textureMult: briar_base_r_extradecal_alpha1

emitter: outerTendrils
  shape: mesh briar_base_r_extradecal_dirplanes
  texture: briar_base_e_mouth_charge_alpha7
  blend: alpha
  order: -250
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  rate: 0.5
  lifetime: 2
  size: 1.15 1.15 1.15
  color: 0.5374 0.4425 0.4767 0.5961
  facing: local
  textureMult: briar_base_r_explosion_horizontaledge_v2
```
