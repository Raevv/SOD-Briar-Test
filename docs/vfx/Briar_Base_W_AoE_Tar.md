# Briar_Base_W_AoE_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Petit flash sur chaque ennemi secondaire touché par la zone de frénésie.

- **Quand** : quand la zone touche un ennemi autre que la cible.
- **Où** : sur l'ennemi touché (centre).
- **Branchement dans le mod** : code serveur de la zone, un par ennemi secondaire.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `flash` | quad | `briar_base_flash02` | alpha | 1 d'un coup | 0.18 | 2.5 2.5 | 0.6 0.6 0.6 1 |
| 2 | `flash1` | quad | `briar_base_commonflare` | additive | 1 d'un coup | 0.13 | 3 3.24 | 0.417 0.1311 0.4204 0.749 |
| 3 | `Sheen` | quad | `briar_base_lensflare` | additive | 1 d'un coup | 0.2 | 0.6 3.6 | 1 1 1 0.89 |

Durée totale estimée : **0.2 s**.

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
effect: Briar_Base_W_AoE_Tar
attach: target
anims: W_Zone
scale: 1.25

emitter: flash
  shape: quad
  texture: briar_base_flash02
  blend: alpha
  order: 2
  emitterDuration: 0.1
  burst: 1
  lifetime: 0.18
  linger: 10.2
  size: 2.5 2.5 0
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.6 0.6 0.6 1
  colorCurve: 0=1 0 0.0415 1 | 0.8=0.5644 0.119 0.157 1 | 1=0.0118 0 0.1412 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1

emitter: flash1
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 4
  emitterDuration: 0.1
  burst: 1
  lifetime: 0.13
  linger: 10.13
  size: 3 3.24 0
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.417 0.1311 0.4204 0.749
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360

emitter: Sheen
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 810
  emitterDuration: 1
  burst: 1
  lifetime: 0.2
  size: 0.6 3.6 0.02
  sizeCurve: 0=1 0.35 0.5 | 0.2=2.6 0.77 1.1 | 1=0 0 0
  color: 1 1 1 0.89
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  doubleSided: true
```
