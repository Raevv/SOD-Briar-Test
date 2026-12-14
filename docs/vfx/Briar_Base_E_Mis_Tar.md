# Briar_Base_E_Mis_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

## Résumé

<!-- DESCRIPTION -->

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `flash` | quad | `briar_base_r_groundflash` | additive | 1 d'un coup | 0.05 | 2 2 | 1 1 1 1 |
| 2 | `shockwave` | quad | `briar_base_e_tar_alpha1` | additive | 2 d'un coup | 0.25 | 1.5 1.5 | 1 1 1 1 |
| 3 | `darkBacker` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | 0.36 | 1.2 1.2 | 0.7452 0.086 0.1766 1 |

Durée totale estimée : **0.396 s**.

## Conversion et approximations

<!-- NOTES -->

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| | Version initiale (valeurs LoL converties) | |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Mis_Tar
attach: target
anims: E_Hit
scale: 1.25

emitter: flash
  shape: quad
  texture: briar_base_r_groundflash
  blend: additive
  order: 1200
  emitterDuration: 0.35
  burst: 1
  lifetime: 0.05
  size: 2 2 2
  sizeCurve: 0=0.573 0.573 0.573 | 0.1227=0.8743 0.8743 0.8743 | 0.316=1.1273 1.1273 1.1273 | 1.0017=1.5079 1.5079 1.5079
  color: 1 1 1 1
  colorCurve: 0.0547=1 1 1 1 | 0.9197=0.6213 0.5028 0.5028 1
  facing: camera

emitter: shockwave
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: additive
  order: 150
  emitterDuration: 0.35
  burst: 2
  lifetime: 0.25
  size: 1.5 1.5 1.5
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 1 1 1 1
  colorCurve: 0.1037=1 1 1 1 | 0.8324=0.6688 0.4457 0.4757 0.6863 | 0.9886=0.3718 0.0979 0.2105 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: veigar_skin32_groundlightning_erosion_01 curve 0.005=0.0423 | 0.1812=0.2058 | 0.4182=0.5233 | 0.995=1

emitter: darkBacker
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  emitterDuration: 0.35
  burst: 1
  lifetime: 0.36
  lifetimeRandom: 1..1.1
  size: 1.2 1.2 1.2
  sizeCurve: 0=0.573 0.573 0.573 | 0.1174=0.978 0.978 0.978 | 0.3036=1.1911 1.1911 1.1911 | 1.0017=1.5079 1.5079 1.5079
  color: 0.7452 0.086 0.1766 1
  colorCurve: 0.1335=0.6602 0.5307 0.5414 1 | 0.6108=0.2922 0.0886 0.1517 0.6078 | 0.9886=0.1658 0 0.0843 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_poof_dissolve curve 0.005=0.0423 | 0.1174=0.3122 | 0.3508=0.6246 | 0.995=0.9037
  textureMult: briar_base_e_tar_alpha
```
