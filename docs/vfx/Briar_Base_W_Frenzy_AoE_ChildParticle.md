# Briar_Base_W_Frenzy_AoE_ChildParticle

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Ondes secondaires de la zone (système enfant de `W_Frenzy_AoE`).

- **Quand** : en même temps que `W_Frenzy_AoE`.
- **Où** : au sol, sous la cible principale.
- **Branchement dans le mod** : joué avec `W_Frenzy_AoE`.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `ShockwaveSecondary3` | maillage `briar_base_r_praxismesh` | `briar_base_r_explosion_outline` | alpha | 1 d'un coup | 0.7 | ×1.8 1.8 1.8 | 1 1 1 1 |
| 2 | `ShockwaveSecondary4` | maillage `briar_base_r_praxismesh` | `briar_base_r_explosion_outline` | additive | 1 d'un coup | 0.7 | ×1.8 1.8 1.8 | 1 1 1 1 |
| 3 | `ShockwaveSecondary5` | maillage `briar_base_r_praxismesh` | `briar_base_e_mouth_charge_alpha6b` | alpha | 1 d'un coup | 0.7 | ×1.8 1.8 1.8 | 1 1 1 1 |

Durée totale estimée : **0.7 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_W_Frenzy_AoE_ChildParticle
attach: targetGround
anims: W_Zone
scale: 1.25

emitter: ShockwaveSecondary3
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_r_explosion_outline
  blend: alpha
  order: 4
  # isGroundLayer (LoL): mesh already modelled flat, kept as is
  emitterDuration: 0.75
  burst: 1
  lifetime: 0.7
  linger: 0.3
  size: 1.8 1.8 1.8
  sizeCurve: 0=0 0 0 | 0.0556=0.6815 0.6815 0.6815 | 0.1027=0.8815 0.8815 0.8815 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 1
  colorCurve: 0=0.5919 0.0544 0.0544 0 | 0.1=0.2243 0.0573 0.1111 1 | 0.4=0.15 0.04 0.04 0.66 | 0.7214=0.15 0.04 0.04 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..1
  offset: 0 0.1 0
  uvOffset: 0 -0.1
  doubleSided: true
  erosion: diana_skin25_nebula_streak_mult_vertical curve 0=0 | 1=1

emitter: ShockwaveSecondary4
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_r_explosion_outline
  blend: additive
  order: 5
  # isGroundLayer (LoL): mesh already modelled flat, kept as is
  emitterDuration: 0.75
  burst: 1
  lifetime: 0.7
  linger: 0.3
  size: 1.8 1.8 1.8
  sizeCurve: 0=0 0 0 | 0.0556=0.6815 0.6815 0.6815 | 0.1027=0.8815 0.8815 0.8815 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 1
  colorCurve: 0=0.89 0.12 0.51 1 | 0.25=0.81 0.09 0.32 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..1
  offset: 0 0.1 0
  uvOffset: 0 -0.1
  doubleSided: true
  erosion: diana_skin25_nebula_streak_mult_vertical curve 0=0 | 1=1

emitter: ShockwaveSecondary5
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_e_mouth_charge_alpha6b
  blend: alpha
  order: 5
  # isGroundLayer (LoL): mesh already modelled flat, kept as is
  emitterDuration: 0.75
  burst: 1
  lifetime: 0.7
  linger: 0.3
  size: 1.8 1.8 1.8
  sizeCurve: 0=0 0 0 | 0.0556=0.6815 0.6815 0.6815 | 0.1027=0.8815 0.8815 0.8815 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 1
  colorCurve: 0=0.1098 0.0196 0.0627 1 | 0.0546=0.1098 0.0197 0.0621 0.5733 | 0.1444=0.1099 0.0198 0.0612 0.2667 | 0.25=0.11 0.02 0.06 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..1
  offset: 0 0.1 0
  uvOffset: 1 -1
  uvScroll: 0=0 1
  uvScale: 3 1
  doubleSided: true
  erosion: diana_skin25_nebula_streak_mult_vertical curve 0=0 | 1=1
```
