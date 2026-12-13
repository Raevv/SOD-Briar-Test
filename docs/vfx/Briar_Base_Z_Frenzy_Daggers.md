# Briar_Base_Z_Frenzy_Daggers

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Lueur persistante de la dague droite pendant toute la frénésie (maillages de dague qui défilent + halo).

- **Quand** : à chaque attaque de frénésie (`Attack1/2/3_Frenzy`, `Crit_Frenzy`), 0,5 s avec fondu d'entrée et de sortie.
- **Où** : os `R_Hand` du modèle de Briar (suit la main).
- **Branchement dans le mod** : `BriarVfx.PlayAttack` (chaque machine) → `BriarWVfx.PlayDaggers` sur les os des mains.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Core` | maillage `briar_z_dagger_newedge` | `briar_base_r_mis_outline` | alpha | 1 d'un coup | -1 | ×-1 -1 1 | 1 1 1 1 |
| 2 | `GlowFlash` | quad | `briar_base_alpha_backdrop` | additive | 5/s | 0.5 | 3.7 3.7 | 0.92 0.27 0.83 0.35 |
| 3 | `Mid` | maillage `briar_z_dagger_outer` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 1 d'un coup | -1 | ×-1 -1 1 | 0.8588 0.8588 0.8588 1 |
| 4 | `BG` | maillage `briar_z_dagger_outer` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 1 d'un coup | -1 | ×-1 -1 1 | 0.2057 0.2057 0.2057 1 |
| 5 | `Additive` | maillage `briar_z_dagger_newedge` | `briar_base_r_mis_outline` | additive | 1 d'un coup | -1 | ×-1 -1 1 | 1 1 1 0.63 |

Durée totale estimée : **0.5 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.
- `lifetime: -1` (LoL) : la particule vit autant que son émetteur (`emitterDuration`, 1 s) ; ce n'est **pas** un effet permanent (première lecture fausse, corrigée après le test en jeu du 2026-12-13).

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | « la trail entre les deux personnages est affichée constamment, sans être animée » | effet persistant voulu (lueur des dagues) ; dans la scène, il flottait à côté de la main : il est maintenant posé sur le vrai os du modèle, dagues de frénésie affichées |
| 2026-12-13 | « toujours la trail immobile » | maillages tournés de 180° (la correction de lacet des effets posés sur le personnage ne vaut pas pour un os) ; reste persistant par nature |
| 2026-12-13 | (en jeu) « elle suit bien le bras, mais reste figée, sans apparition ni disparition, active tout le long du sort au lieu de s'afficher que pendant une auto attack » | `lifetime: -1` = durée de l'émetteur (générateur corrigé) ; jouée à chaque attaque de frénésie ; `speed: 2` ; fondu d'entrée et de sortie ajouté sur les maillages |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Z_Frenzy_Daggers
attach: bone R_Hand
anims: Attack1_Frenzy Attack2_Frenzy Attack3_Frenzy Crit_Frenzy
scale: 1.25
speed: 2                       # 1 s (LoL) -> 0,5 s : une lueur par attaque de frénésie

emitter: Core
  shape: mesh briar_z_dagger_newedge
  texture: briar_base_r_mis_outline
  blend: alpha
  order: 3
  emitterDuration: 1
  burst: 1
  lifetime: -1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.7=1 1 1 1 | 1=1 1 1 0  # ajout : apparition et disparition en fondu (revue en jeu 2026-12-13)
  size: -1 -1 1
  color: 1 1 1 1
  facing: local
  rotation: 0 180 0  # sur un os : annule la correction de lacet des maillages posés sur le personnage (MeshYawFix)
  offset: -0.2 0 0  # Legacy emitOffset -20 0 0
  uvOffset: 0 -0.1
  uvScroll: 0=1.7 0
  uvScale: 1 1.5
  doubleSided: true
  textureMult: briar_base_z_dagger_gradient

emitter: GlowFlash
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  rate: 5
  lifetime: 0.5
  size: 3.7 3.7 3.7
  sizeRandom: x=0.5..1
  color: 0.92 0.27 0.83 0.35
  colorRandom: a=0.5..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  velocity: 1.5 0 0
  offset: 0.1 0 0  # Legacy emitOffset 10 0 0

emitter: Mid
  shape: mesh briar_z_dagger_outer
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 2
  emitterDuration: 1
  burst: 1
  lifetime: -1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.7=1 1 1 1 | 1=1 1 1 0  # ajout : apparition et disparition en fondu (revue en jeu 2026-12-13)
  size: -1 -1 1
  color: 0.8588 0.8588 0.8588 1
  facing: local
  rotation: 0 180 0  # sur un os : annule la correction de lacet des maillages posés sur le personnage (MeshYawFix)
  offset: -0.2 0 0  # Legacy emitOffset -20 0 0
  uvScroll: 0=1.5 0
  uvScale: 0.7 0.8
  doubleSided: true

emitter: BG
  shape: mesh briar_z_dagger_outer
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 1
  lifetime: -1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.7=1 1 1 1 | 1=1 1 1 0  # ajout : apparition et disparition en fondu (revue en jeu 2026-12-13)
  size: -1 -1 1
  color: 0.2057 0.2057 0.2057 1
  facing: local
  rotation: 0 180 0  # sur un os : annule la correction de lacet des maillages posés sur le personnage (MeshYawFix)
  offset: -0.2 0 0  # Legacy emitOffset -20 0 0
  uvScroll: 0=1.5 0
  uvScale: 0.7 0.6
  doubleSided: true

emitter: Additive
  shape: mesh briar_z_dagger_newedge
  texture: briar_base_r_mis_outline
  blend: additive
  order: 4
  emitterDuration: 1
  burst: 1
  lifetime: -1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.7=1 1 1 1 | 1=1 1 1 0  # ajout : apparition et disparition en fondu (revue en jeu 2026-12-13)
  size: -1 -1 1
  color: 1 1 1 0.63
  facing: local
  rotation: 0 180 0  # sur un os : annule la correction de lacet des maillages posés sur le personnage (MeshYawFix)
  offset: -0.2 0 0  # Legacy emitOffset -20 0 0
  uvOffset: 0 -0.1
  uvScroll: 0=1.7 0
  uvScale: 1 1.5
  doubleSided: true
  textureMult: briar_base_z_dagger_gradient
```
