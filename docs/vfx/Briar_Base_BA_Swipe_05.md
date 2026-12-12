# Briar_Base_BA_Swipe_05

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

## Résumé

Traînée de griffe de l’attaque de base n° 5 (animation LoL `Attack5`). Trois couches sur le même maillage en arc : `Mid` (griffure rouge, alpha), `GlowLead` (bord lumineux, additif), `Dark` (ombre sombre, alpha 70 %). La texture défile le long de l’arc pendant la vie de la particule, puis s’efface en fin de vie.

- **Quand** : au moment du coup, attaque normale (LoL alterne les variantes 1 à 6).
- **Où** : sur Briar (racine du personnage), suit sa position et son orientation.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Mid` | maillage `briar_base_attack4a_swipes` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 0.27 | ×1 1 1 | 1 1 1 1 |
| 2 | `GlowLead` | maillage `briar_base_attack4a_swipes` | `briar_ba_motionblur_glowlead` | additive | 1 d'un coup | 0.27 | ×1 1 1 | 1 1 1 1 |
| 3 | `Dark` | maillage `briar_base_attack4a_swipes` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 0.27 | ×1 1 1 | 1 1 1 0.7 |

Durée totale estimée : **0.27 s**.

## Conversion et approximations

- **Maillage** : `.scb` lu par le générateur Unity (sommets ×0,01, X inversé comme le modèle 🔶). Il est modélisé dans le repère de Briar (pieds à l’origine, vers l’avant) : l’effet se pose à la racine du personnage et tourne avec lui. `rotation: 0 -180 0` est la rotation LoL d’origine ; le sens final (devant ou derrière Briar) est à vérifier sur la capture.
- **Défilement d’UV** (`uvOffset` + `uvScroll`) : c’est lui qui fait « courir » la griffure le long du maillage. URP Particles/Unlit ne le gère pas : un petit script (`BriarFxUvScroll`) décale la texture selon l’âge de la particule ; en jeu, le mod ajoutera le même comportement.
- **Fusion** : LoL `blendMode 1` = alpha, `4` = additif. Ordre de dessin = `order` (champ `pass` de LoL).
- **Déclenchement** : la frame exacte vient de `animations/skin0.bin` (non fourni) ; on la cale à l’œil sur le coup de l’animation.
- Les 7 traînées ne diffèrent que par le maillage, la durée (`lifetime`/`linger`), le décalage d’UV de départ et la vitesse de défilement.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Swipe_05
attach: caster
scale: 1

emitter: Mid
  shape: mesh briar_base_attack4a_swipes
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.27
  linger: 0.27
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.5316 | 0.1812=0 6.1525 | 0.4872=0 5.0174 | 0.6944=0 2.6557 | 0.819=0 0.952 | 0.8959=0 0
  wrap: clamp
  doubleSided: true

emitter: GlowLead
  shape: mesh briar_base_attack4a_swipes
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.27
  linger: 0.27
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.5316 | 0.1812=0 6.1525 | 0.4872=0 5.0174 | 0.6944=0 2.6557 | 0.819=0 0.952 | 0.8959=0 0
  wrap: clamp
  doubleSided: true

emitter: Dark
  shape: mesh briar_base_attack4a_swipes
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.27
  linger: 0.27
  size: 1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.5316 | 0.1812=0 6.1525 | 0.4872=0 5.0174 | 0.6944=0 2.6557 | 0.819=0 0.952 | 0.8959=0 0
  wrap: clamp
  doubleSided: true
```
