# Briar_Base_R_EyeGlow

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Lueur rouge des yeux.

- **Quand** : transformation avant le bond, clip `Spell4_Transform`
- **Où** : sur les yeux (approchÃ© : hauteur de la tÃªte, devant)
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Transform`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `EyeGlow2` | quad | `briar_base_flash02` | alpha | 10/s | 0.3 | 0.24 0.24 | 0.8954 0.2346 0.5316 1 |
| 2 | `EyeGlow3` | quad | `briar_base_flash02` | additive | 10/s | 0.3 | 0.16 0.16 | 1 0.7045 0.7045 1 |

Durée totale estimée : **1.8 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_EyeGlow
attach: caster
anims: Spell4_Transform
scale: 1.25

emitter: EyeGlow2
  shape: quad
  texture: briar_base_flash02
  blend: alpha
  order: 1500
  emitterDuration: 1.5
  rate: 10
  lifetime: 0.3
  size: 0.24 0.24 0.24
  sizeRandom: x=0.5..2
  sizeCurve: 0=1 1 1 | 1=2 2 2
  color: 0.8954 0.2346 0.5316 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360

emitter: EyeGlow3
  shape: quad
  texture: briar_base_flash02
  blend: additive
  order: 1501
  emitterDuration: 1.5
  rate: 10
  lifetime: 0.3
  size: 0.16 0.16 0.16
  sizeRandom: x=0.5..2
  sizeCurve: 0=1 1 1 | 1=2 2 2
  color: 1 0.7045 0.7045 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
```
