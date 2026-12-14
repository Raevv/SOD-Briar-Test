# Briar_Base_R_BackJets_ChildParticle

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Ãtincelles et fumÃ©e des jets du bond.

- **Quand** : pendant le bond (sous-effet de `R_BackJets` dans LoL)
- **Où** : dans le dos de Briar, la suit
- **Branchement dans le mod** : jouÃ© avec `R_BackJets`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `BG` | maillage `briar_base_z_firecore` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 3 d'un coup | -1 | ×15 15 1 | 1 1 1 1 |
| 2 | `CenterTar1` | quad | `briar_base_alpha_backdrop` | alpha | 30/s | 0.5 | 0.8 0.8 | 0.7314 0.0677 0.1208 1 |
| 4 | `Mid` | maillage `briar_base_z_firecore` | `briar_base_e_proj_blackenergy_alpha1` | alpha | 3 d'un coup | -1 | ×8 10 1 | 1 1 1 1 |
| 5 | `Mid_Rotated` | maillage `briar_base_z_firecore` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 3 d'un coup | -1 | ×15 15 1 | 1 1 1 1 |
| 6 | `BG_R` | maillage `briar_base_z_firecore` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 3 d'un coup | -1 | ×15 8 1 | 1 1 1 1 |
| 7 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 2/s | 1 | 4.4 6 | 1 1 1 0.39 |
| 8 | `BG_L` | maillage `briar_base_z_firecore` | `briar_base_r_explosion_horizontaledge_v2` | alpha | 3 d'un coup | -1 | ×15 8 1 | 1 1 1 1 |
| 9 | `Core6` | maillage `briar_base_z_firecore` | `briar_base_e_charge_decal_alpha` | additive | 2 d'un coup | -1 | ×10 10 1 | 0.9482 0.2255 0.3676 1 |
| 10 | `CenterTar2` | quad | `briar_base_r_jet_coresheen` | additive | 60/s | 0.2 | 0.8 0.8 | 0.8878 0.6496 0.8246 1 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `Distortion_Scream`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_BackJets_ChildParticle
attach: caster
anims: Spell4_Dash
scale: 1.25

emitter: BG
  shape: mesh briar_base_z_firecore
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 3
  lifetime: -1
  size: 15 15 1
  sizeCurve: 0=1.2 1.5 1 | 1=1.2 1.5 1
  color: 1 1 1 1
  facing: local
  rotation: -90 0 0
  offset: 0 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: CenterTar1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 10
  rate: 30
  lifetime: 0.5
  lifetimeRandom: 0.54..1
  size: 0.8 0.8 0.8
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.7314 0.0677 0.1208 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  rotation: 1 0 0
  rotationRandom: x=0..360
  offset: 0 -0.03 0  # Legacy emitOffset 0 -3 0

emitter: Mid
  shape: mesh briar_base_z_firecore
  texture: briar_base_e_proj_blackenergy_alpha1
  blend: alpha
  order: 20
  emitterDuration: 1
  burst: 3
  lifetime: -1
  size: 8 10 1
  color: 1 1 1 1
  facing: local
  rotation: -90 0 0
  offset: 0 -0.05 0
  uvScroll: 0=0 3
  uvScale: 1 1.5
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: Mid_Rotated
  shape: mesh briar_base_z_firecore
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 7
  emitterDuration: 1
  burst: 3
  lifetime: -1
  size: 15 15 1
  sizeCurve: 0=1 1.5 1 | 1=1 1.5 1
  color: 1 1 1 1
  facing: local
  rotation: 0 90 -90
  offset: 0 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: BG_R
  shape: mesh briar_base_z_firecore
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 3
  lifetime: -1
  size: 15 8 1
  sizeCurve: 0=1.2 1.5 1 | 1=1.2 1.5 1
  color: 1 1 1 1
  facing: local
  rotation: -90 -15 0
  offset: 0 -0.05 0
  uvOffset: 0.5 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 300
  rate: 2
  lifetime: 1
  size: 4.4 6 1
  color: 1 1 1 0.39
  colorCurve: 0=0.8678 0.1674 0.3522 0 | 0.2034=0.8678 0.1674 0.3522 1 | 1=0.6959 0 0.0383 0
  facing: camera
  rotation: 90 0 0
  offset: 0 0 -1.3

emitter: BG_L
  shape: mesh briar_base_z_firecore
  texture: briar_base_r_explosion_horizontaledge_v2
  blend: alpha
  order: 6
  emitterDuration: 1
  burst: 3
  lifetime: -1
  size: 15 8 1
  sizeCurve: 0=1.2 1.5 1 | 1=1.2 1.5 1
  color: 1 1 1 1
  facing: local
  rotation: -90 15 0
  offset: 0 -0.05 0
  uvOffset: 0.5 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: Core6
  shape: mesh briar_base_z_firecore
  texture: briar_base_e_charge_decal_alpha
  blend: additive
  order: 9
  emitterDuration: 1
  burst: 2
  lifetime: -1
  size: 10 10 1
  sizeCurve: 0=1.2 1.5 1 | 1=1.2 1.5 1
  color: 0.9482 0.2255 0.3676 1
  facing: local
  rotation: 90 90 -90
  offset: 0 -0.05 0
  uvScroll: 0=1.5 0
  doubleSided: true
  textureMult: briar_base_r_jetmask

emitter: CenterTar2
  shape: quad
  texture: briar_base_r_jet_coresheen
  blend: additive
  order: 100
  rate: 60
  lifetime: 0.2
  lifetimeRandom: 0.54..1
  size: 0.8 0.8 0.8
  sizeRandom: x=0.5..1
  sizeCurve: 0=0 0 0 | 0.5=1 1 1 | 1=0 0 0
  color: 0.8878 0.6496 0.8246 1
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0 -0.03 0  # Legacy emitOffset 0 -3 0
```
