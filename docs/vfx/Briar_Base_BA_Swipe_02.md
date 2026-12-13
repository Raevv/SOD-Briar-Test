# Briar_Base_BA_Swipe_02

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

## Résumé

Traînée de griffe de l’auto-attaque n° 2 (animation `Attack2_AB` du mod = LoL `Attack2_A` + `Attack2_B`). Trois couches sur le même maillage en arc : `Mid` (griffure rouge, alpha), `GlowLead` (bord lumineux, additif), `Dark` (ombre sombre, alpha 70 %). La texture défile le long de l’arc pendant la vie de la particule, puis s’efface en fin de vie.

- **Quand** : au moment du coup de l’animation `Attack2_AB`.
- **Où** : sur Briar (racine du personnage), suit sa position et son orientation.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Mid` | maillage `briar_base_attack2_swipes` | `briar_ba_frenzy_swipe` | alpha | 1 d'un coup | 0.3 | ×1 1 1 | 1 1 1 1 |
| 2 | `GlowLead` | maillage `briar_base_attack2_swipes` | `briar_ba_motionblur_glowlead` | additive | 1 d'un coup | 0.3 | ×1 1 1 | 1 1 1 1 |
| 3 | `Dark` | maillage `briar_base_attack2_swipes` | `briar_ba_frenzy_swipe_darkswipe` | alpha | 1 d'un coup | 0.3 | ×1 1 1 | 1 1 1 0.7 |

Durée totale estimée : **0.3 s**.

## Conversion et approximations

- **Maillage** : `.scb` lu par le générateur Unity (sommets ×0,01, X inversé comme le modèle 🔶). Il est modélisé dans le repère de Briar (pieds à l’origine, vers l’avant) : l’effet se pose à la racine du personnage et tourne avec lui. `rotation: 0 -180 0` est la rotation LoL d’origine ; appliquée telle quelle, elle mettait la traînée **derrière** Briar : le générateur ajoute 180° aux maillages (`MeshYawFix`, vérifié sur les captures du 2026-12-13).
- **Défilement d’UV** (`uvOffset` + `uvScroll`) : c’est lui qui fait « courir » la griffure le long du maillage. URP Particles/Unlit (comme le shader du jeu) ignore le décalage de texture du matériau : le script `BriarFxUvScroll` fait défiler les UV d’une copie du maillage selon l’âge de la particule ; en jeu, le mod ajoutera le même comportement.
- **Fusion** : LoL `blendMode 1` = alpha, `4` = additif. Ordre de dessin = `order` (champ `pass` de LoL).
- **Déclenchement** : la frame exacte vient de `animations/skin0.bin` (non fourni) ; on la cale à l’œil sur le coup de l’animation.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | « les traînées apparaissent sans animation » | Défilement appliqué aux UV du maillage (le shader ignorait le décalage de matériau) |
| 2026-12-13 | « augmenter un peu la taille, x1.25, plus lisible (gros monstres) » — après test en jeu | `scale: 1.25` |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Swipe_02
attach: caster
anims: Attack2_AB
scale: 1.25

emitter: Mid
  shape: mesh briar_base_attack2_swipes
  texture: briar_ba_frenzy_swipe
  blend: alpha
  order: 1
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.3
  linger: 0.2
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.0291 | 0.1812=0 5.6792 | 0.4872=0 4.6315 | 0.6944=0 2.4514 | 0.819=0 0.8788 | 0.8959=0 0
  wrap: clamp
  doubleSided: true

emitter: GlowLead
  shape: mesh briar_base_attack2_swipes
  texture: briar_ba_motionblur_glowlead
  blend: additive
  order: 2
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.3
  linger: 0.2
  size: 1 1 1
  color: 1 1 1 1
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.0291 | 0.1812=0 5.6792 | 0.4872=0 4.6315 | 0.6944=0 2.4514 | 0.819=0 0.8788 | 0.8959=0 0
  wrap: clamp
  doubleSided: true

emitter: Dark
  shape: mesh briar_base_attack2_swipes
  texture: briar_ba_frenzy_swipe_darkswipe
  blend: alpha
  order: 3
  emitterDuration: 1.1
  burst: 1
  lifetime: 0.3
  linger: 0.2
  size: 1 1 1
  color: 1 1 1 0.7
  colorCurve: 0.7152=1 1 1 1 | 0.9474=1 1 1 0
  facing: local
  rotation: 0 -180 0
  uvOffset: 0 -0.8
  uvScroll: 0.0335=0 6.0291 | 0.1812=0 5.6792 | 0.4872=0 4.6315 | 0.6944=0 2.4514 | 0.819=0 0.8788 | 0.8959=0 0
  wrap: clamp
  doubleSided: true
```
