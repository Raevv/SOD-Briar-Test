# Briar_Base_BA_Frenzy_Trail_03

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Traînée de griffe de l'attaque de frénésie n° 3 (animation `Attack3_Frenzy`) : couches de maillage qui défilent comme les traînées d'auto-attaque.

- **Quand** : au coup de l'animation `Attack3_Frenzy`.
- **Où** : sur Briar (racine), suit sa position et son orientation.
- **Branchement dans le mod** : `BriarVfx.PlayAttack` (choix par le dernier clip joué).

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Vert_Base_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 2 | `Vert_2_Base_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×-1 1 1 | 1 1 1 1 |
| 3 | `Hori_Base_L` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 4 | `Horiz_2_Base_R` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×-1 1 1 | 1 1 1 1 |
| 5 | `Vert_Glow_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_motionblur_glowlead` | additive | 2 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 6 | `Hori_Glow_L` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_motionblur_glowlead` | additive | 2 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 7 | `Horiz_2_Glow_R` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_motionblur_glowlead` | additive | 2 d'un coup | 1 | ×-1 1 1 | 1 1 1 1 |
| 8 | `Vert_2_Glow_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_motionblur_glowlead` | additive | 2 d'un coup | 1 | ×-1 1 1 | 1 1 1 1 |
| 9 | `Vert_Dark_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 0.7 |
| 10 | `Hori_Dark_L` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 0.7 |
| 11 | `Horiz_2_Dark_R` | maillage `briar_base_frenzy_trail_atk3_b` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 1 | ×-1 1 1 | 1 1 1 0.7 |
| 12 | `Vert_2_Dark_L` | maillage `briar_base_frenzy_trail_atk3` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 1 | ×-1 1 1 | 1 1 1 0.7 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | « il y a des trails au dessus du personnage au lieu de l'endroit de l'impact » | maillage LoL modélisé plus haut que les traînées d'auto-attaque : émetteurs abaissés (`offset` Y) pour centrer l'arc vers 1,2 m |
| 2026-12-13 | « les animations sont trop longues, les trails restent longtemps après le reste ; même vitesse que les auto-attaques de base » | `speed: 3` (nouvelle clé du générateur) : vie 1 s → 0,33 s, retards et défilement à l'échelle |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Frenzy_Trail_03
attach: caster
anims: Attack3_Frenzy
scale: 1.25
speed: 3                       # effet joué 3× plus vite (vie 1 s -> 0,33 s, comme les traînées d’auto-attaque : 0,3 s)

emitter: Vert_Base_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  burst: 1
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)

emitter: Vert_2_Base_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  burst: 1
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)

emitter: Hori_Base_L
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  delay: 0.4
  burst: 1
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true

emitter: Horiz_2_Base_R
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  delay: 0.4
  burst: 1
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true

emitter: Vert_Glow_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  burst: 2
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  textureMult: common_color-hold
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)

emitter: Hori_Glow_L
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  delay: 0.4
  burst: 2
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  textureMult: common_color-hold

emitter: Horiz_2_Glow_R
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  delay: 0.4
  burst: 2
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  textureMult: common_color-hold

emitter: Vert_2_Glow_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  burst: 2
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  textureMult: common_color-hold
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)

emitter: Vert_Dark_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  burst: 1
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)

emitter: Hori_Dark_L
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  delay: 0.4
  burst: 1
  lifetime: 1
  size: 1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true

emitter: Horiz_2_Dark_R
  shape: mesh briar_base_frenzy_trail_atk3_b
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  delay: 0.4
  burst: 1
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true

emitter: Vert_2_Dark_L
  shape: mesh briar_base_frenzy_trail_atk3
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  burst: 1
  lifetime: 1
  size: -1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1
  uvScroll: 0=0 1.8
  doubleSided: true
  offset: 0 -0.95 0  # abaissé (revue Unity 2026-12-13)
```
