# Briar_Base_R_tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Impact sur la proie Ã  l'arrivÃ©e.

- **Quand** : arrivÃ©e du bond
- **Où** : sur la cible
- **Branchement dans le mod** : `BriarWVfx.Broadcast` Ã  l'arrivÃ©e

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `bright_flash1` | quad | `briar_base_e_tar_alpha1` | alpha | 1 d'un coup | 0.26 | 2.4 2.4 | 0.6235 0.6235 0.6235 1 |
| 2 | `CenterTar_Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.2 | 4 4 | 0.92 0.27 0.5703 0.851 |
| 3 | `Sphere_DarkBG` | maillage `briar_base_r_centeredge` | `briar_base_r_cas_outline` | alpha | 1 d'un coup | 1 | ×5 5 4 | 0.5961 0.0561 0.1821 1 |
| 4 | `bright_flash2` | quad | `briar_base_commonflare` | additive | 1 d'un coup | 0.2 | 1.8 1.8 | 0.9739 0.6307 0.9027 1 |

Durée totale estimée : **1 s**.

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
effect: Briar_Base_R_tar
attach: target
anims: R_Land
scale: 1.25

emitter: bright_flash1
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: alpha
  order: 801
  emitterDuration: 1
  burst: 1
  lifetime: 0.26
  size: 2.4 2.4 2.4
  sizeCurve: 0=0 0 0 | 0.2=0.5 0.5 0.5 | 1=0 0 0
  color: 0.6235 0.6235 0.6235 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360

emitter: CenterTar_Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 1000
  emitterDuration: 2
  burst: 1
  lifetime: 0.2
  size: 4 4 4
  color: 0.92 0.27 0.5703 0.851
  colorRandom: a=0.7..1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0

emitter: Sphere_DarkBG
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_cas_outline
  blend: alpha
  order: 201
  emitterDuration: 3
  burst: 1
  lifetime: 1
  linger: 1
  size: 5 5 4
  sizeCurve: 0=0.5 0.2 0.5 | 0.25=1.5 1.5 1.5 | 0.7=1.7 1.7 1.7 | 1=1.8 1.8 1.8
  color: 0.5961 0.0561 0.1821 1
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 360 0
  rotationRandom: y=0..1
  uvOffset: 0 -0.6
  uvScroll: 0=0 -1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true

emitter: bright_flash2
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 805
  emitterDuration: 1
  burst: 1
  lifetime: 0.2
  size: 1.8 1.8 1.8
  sizeCurve: 0=0 0 0 | 0.2=0.4 0.4 0.4 | 1=0 0 0
  color: 0.9739 0.6307 0.9027 1
  facing: camera
```
