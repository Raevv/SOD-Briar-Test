# Briar_Base_BA_Frenzy_Trail_01

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Traînée de griffe de l'attaque de frénésie n° 1 (animation `Attack1_Frenzy`) : couches de maillage qui défilent comme les traînées d'auto-attaque.

- **Quand** : au coup de l'animation `Attack1_Frenzy`.
- **Où** : sur Briar (racine), suit sa position et son orientation.
- **Branchement dans le mod** : `BriarVfx.PlayAttack` (choix par le dernier clip joué).

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Mid` | maillage `briar_base_frenzy_trail_atk1` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 2 | `GlowLead` | maillage `briar_base_frenzy_trail_atk1` | `briar_ba_motionblur_glowlead` | additive | 2 d'un coup | 1 | ×1 1 1 | 1 1 1 1 |
| 3 | `Dark` | maillage `briar_base_frenzy_trail_atk1` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 1 1 1 0.7 |
| 4 | `Mid1` | maillage `briar_base_frenzy_trail_atk1` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 1 | ×1 1 1 | 0.6395 0.09 0.09 1 |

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
| 2026-12-13 | (même retour) traînée figée | défilement LoL manquant : `birthUvScrollRate` (0, 1,4) n'était pas lu par LolVfx, corrigé |
| 2026-12-13 | « les animations sont trop longues, les trails restent longtemps après le reste ; même vitesse que les auto-attaques de base » | `speed: 3` (nouvelle clé du générateur) : vie 1 s → 0,33 s, retards et défilement à l'échelle |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Frenzy_Trail_01
attach: caster
anims: Attack1_Frenzy
scale: 1.25
speed: 3                       # effet joué 3× plus vite (vie 1 s -> 0,33 s, comme les traînées d’auto-attaque : 0,3 s)

emitter: Mid
  shape: mesh briar_base_frenzy_trail_atk1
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
  uvScroll: 0=0 1.4  # LoL birthUvScrollRate
  doubleSided: true
  offset: 0 -0.5 0  # abaissé (revue Unity 2026-12-13)

emitter: GlowLead
  shape: mesh briar_base_frenzy_trail_atk1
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
  uvScroll: 0=0 1.4  # LoL birthUvScrollRate
  doubleSided: true
  textureMult: common_color-hold
  offset: 0 -0.5 0  # abaissé (revue Unity 2026-12-13)

emitter: Dark
  shape: mesh briar_base_frenzy_trail_atk1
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
  uvScroll: 0=0 1.4  # LoL birthUvScrollRate
  doubleSided: true
  offset: 0 -0.5 0  # abaissé (revue Unity 2026-12-13)

emitter: Mid1
  shape: mesh briar_base_frenzy_trail_atk1
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: -5
  emitterDuration: 1.1
  burst: 1
  lifetime: 1
  linger: 0.5
  size: 1 1 1
  color: 0.6395 0.09 0.09 1
  colorCurve: 0.0718=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 0.9=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -1.1
  uvScroll: 0=0 1.3  # LoL birthUvScrollRate
  uvScale: 2 0.7
  doubleSided: true
  textureMult: briar_base_e_mouth_charge_alpha6b
  offset: 0 -0.5 0  # abaissé (revue Unity 2026-12-13)
```
