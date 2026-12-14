# Briar_Base_R_Cas_Ignition

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Embrasement rouge au sol pendant la transformation.

- **Quand** : 2e temps de lancement (1,25 s) : transformation avant le bond, clip `Spell4_Transform`
- **Où** : au sol sous Briar
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Transform`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Praxis` | maillage `briar_base_r_praxismesh` | `briar_base_e_mouth_charge_alpha4` | alpha | 0.5/s | 1.5 | ×2 2 2 | 0.23 0.04 0.16 0.69 |
| 4 | `Sphere_DarkBG` | maillage `briar_base_r_centeredge` | `briar_base_r_explosion_outline` | alpha | 2/s | 1 | ×16 16 4 | 0.1712 0.0628 0.0683 1 |
| 5 | `Initial` | quad | `aura_self` | additive | 1 d'un coup | 0.2 | 8 10 | 1 1 1 0.53 |
| 7 | `Lingering` | quad | `briar_base_e_mouth_charge_alpha6` | additive | 1 d'un coup | 0.7 | 8 6 | 1 1 1 0.1 |
| 9 | `BBAATwirls_1` | maillage `briar_r_swirlin_mesh` | `briar_base_r_4x4_pink` | alpha | 20/s | 0.5 | ×5 5 5 | 1 1 1 0 |

Durée totale estimée : **3.5 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Émetteurs retirés (primitive non gérée par le générateur, sans équivalent simple) : `AvatarMesh_` (AttachedMesh), `AvatarMesh_1` (AttachedMesh).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (distorsion LoL : texture blanche qui ne sert qu'Ã  dÃ©former l'image, carrÃ© blanc opaque dans le gÃ©nÃ©rateur) : `distot_activate`, `Distortion_Scream`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Cas_Ignition
attach: caster
anims: Spell4_Transform
scale: 1.25

emitter: Praxis
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_e_mouth_charge_alpha4
  blend: alpha
  order: 1
  emitterDuration: 2
  rate: 0.5
  lifetime: 1.5
  linger: 10.6
  size: 2 2 2
  sizeCurve: 0=1 1 1 | 1=0.25 0.25 0.25
  color: 0.23 0.04 0.16 0.69
  colorCurve: 0=1 1 1 0 | 0.2105=1 1 1 0.9765 | 0.5604=1 1 1 0.1765 | 1=1 1 1 0
  facing: local
  rotation: 0 1 0
  rotationRandom: x=360..360 y=0..360
  offset: 0 0.1 0.5
  uvOffset: 1 1
  uvScroll: 0=0 -0.5
  uvScale: 1 1
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve

emitter: Sphere_DarkBG
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_explosion_outline
  blend: alpha
  order: -1
  emitterDuration: 1
  rate: 2
  lifetime: 1
  linger: 1
  size: 16 16 4
  sizeCurve: 0=1 1 1 | 1=0.5 0.5 0.5
  color: 0.1712 0.0628 0.0683 1
  colorCurve: 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  offset: 0 0 0.5
  uvOffset: 0 0.6
  uvScroll: 0=0 1
  uvScale: 2 0.5
  doubleSided: true

emitter: Initial
  shape: quad
  texture: aura_self
  blend: additive
  order: 0
  emitterDuration: 3
  delay: 1.2
  burst: 1
  lifetime: 0.2
  linger: 12
  size: 8 10 1
  sizeCurve: 0=0 0 0 | 0.3152=0.8158 0.3152 0.3152 | 1=1 1 1
  color: 1 1 1 0.53
  colorCurve: 0=1 0.4824 0.6426 0 | 0.1=1 0.2391 0.1922 1 | 0.7877=1 0.1922 0.2102 1 | 1=0.8706 0.3725 0.0784 0
  facing: camera
  rotation: 90 0 0
  offset: 0 0.5 1

emitter: Lingering
  shape: quad
  texture: briar_base_e_mouth_charge_alpha6
  blend: additive
  order: -100
  emitterDuration: 3
  delay: 1.2
  burst: 1
  lifetime: 0.7
  linger: 11
  size: 8 6 0.02
  sizeCurve: 0=1 1 1 | 0.13=1 1 1 | 0.2=1 1 1 | 1=1 1 1
  color: 1 1 1 0.1
  colorCurve: 0=1 1 1 0 | 0.2=0.6706 0.6 0.4588 1 | 0.8=0.18 0.16 0.13 1 | 1=0.2745 0.0863 0.0235 0
  facing: camera
  rotation: 90 90 0
  velocity: 0 0 -4
  offset: 0 0 -0.5
  uvScroll: 0=0 3 | 0.5=0 1.2 | 1=0 0.6
  uvScale: 2.4 0.6
  textureMult: briar_base_e_proj_alpha4

emitter: BBAATwirls_1
  shape: mesh briar_r_swirlin_mesh
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 500
  emitterDuration: 1
  rate: 20
  lifetime: 0.5
  lifetimeRandom: 0.9..1
  size: 5 5 5
  sizeCurve: 0=1 1 1 | 1=1 1 1
  color: 1 1 1 0
  colorCurve: 0=1 1 1 0 | 0.3=1 1 1 1 | 0.9=1 1 1 0.4 | 1=1 1 1 0
  facing: local
  rotation: 0 1 180
  rotationRandom: y=0..360
  spin: 0 -16 0
  velocity: 0 0 0
  offset: 0 2.5 0.5  # Legacy emitOffset 0 250 50
  flipbook: 2 2 frames=3 random
  uvScroll: 0=0 1.04 | 1=0 1.4
  doubleSided: true
```
