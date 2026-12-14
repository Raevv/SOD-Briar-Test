# Briar_Base_R_BackJets

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Jets propulseurs pendant le bond.

- **Quand** : pendant le bond vers la cible, clip `spell4_dash_enter`
- **Où** : dans le dos de Briar, la suit
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `spell4_dash_enter`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Wing_1` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | -1 | 0.002 0.2 | 1 1 1 0 |
| 2 | `Wing_2` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | -1 | 0.002 0.2 | 1 1 1 0 |
| 4 | `BlastOff_ChildParticle` | quad | `briar_base_colorhold` | alpha | 1 d'un coup | 2 | 0.002 0.2 | 1 1 1 0 |
| 5 | `Noise_3` | maillage `aurelionsol_skin01_r_comet_coremesh` | `briar_base_r_impact_novamask` | additive | 3/s | 1 | ×3 3 2 | 0.88 0.27 1 0.25 |
| 6 | `MakerTrench4` | quad | `briar_r_groundtrail` | alpha | 1/s | 0.3 | 1.8 0.02 | 1 1 1 0 |
| 7 | `MakerTrench5` | quad | `briar_r_groundtrail` | alpha | 1/s | 0.3 | 1.8 0.02 | 1 1 1 0 |
| 8 | `GoodOne2` | quad | `briar_base_r_groundsmoke` | alpha | 20/s | 0.45 | 4 3 | 1 1 1 1 |
| 9 | `GoodOne3` | quad | `briar_base_r_groundsmoke` | alpha | 20/s | 0.45 | 4 3 | 1 1 1 1 |

Durée totale estimée : **50.45 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `MakerTrench4`, `MakerTrench5`, `GoodOne2`, `GoodOne3` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `Noise_3`.
- Émetteurs retirés (primitive non gérée par le générateur, sans équivalent simple) : `Projected_Glow` (PlanarProjection).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |
| 2026-12-14 | « Effet rose constamment sur Briar » | fiche inchangée ; `Wing_1/2` (durée -1) rendaient l’effet permanent (1 h) : le mod l’arrête maintenant à la fin du dash (`BriarRFx` : clip `spell4_dash_exit`, explosion d’arrivée `R_AoE` ou au plus tard 6 s), avec `R_BackJets_ChildParticle` et `R_Cas_BackJets_BlastOff` |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_BackJets
attach: caster
anims: Spell4_Dash
scale: 1.25

emitter: Wing_1
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  burst: 1
  lifetime: -1
  size: 0.002 0.2 0
  color: 1 1 1 0
  facing: local
  rotation: -30 20 0
  offset: -0.2 0.2 0  # Legacy emitOffset -20 20 0

emitter: Wing_2
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  burst: 1
  lifetime: -1
  size: 0.002 0.2 0
  color: 1 1 1 0
  facing: local
  rotation: -30 -20 0
  offset: 0.2 0.2 0  # Legacy emitOffset 20 20 0

emitter: BlastOff_ChildParticle
  shape: quad
  texture: briar_base_colorhold
  blend: alpha
  order: 0
  emitterDuration: 10
  burst: 1
  lifetime: 2
  linger: 2
  size: 0.002 0.2 0
  color: 1 1 1 0
  facing: local
  offset: 0 -1.4 1.4  # Legacy emitOffset 0 -140 140

emitter: Noise_3
  shape: mesh aurelionsol_skin01_r_comet_coremesh
  texture: briar_base_r_impact_novamask
  blend: additive
  order: 9311
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  rate: 3
  lifetime: 1
  size: 3 3 2
  sizeCurve: 0=4 3 2 | 1=4 3 4
  color: 0.88 0.27 1 0.25
  colorRandom: a=0.5..1
  colorCurve: 0=1 1 1 0 | 0.2306=1 1 1 0.5081 | 1=1 1 1 0
  facing: local
  rotation: 0 0 0
  rotationRandom: y=0..360
  offset: 0 0 1
  doubleSided: true
  textureMult: briar_base_r_smokeerode

emitter: MakerTrench4
  shape: quad
  texture: briar_r_groundtrail
  blend: alpha
  order: -1
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 30
  rate: 1
  lifetime: 0.3
  size: 1.8 0.02 0.02
  sizeCurve: 0=1.5 1 1 | 1=1.5 1 1
  color: 1 1 1 0
  colorCurve: 0=0.8118 1 0.902 0 | 0.065=0.8118 1 0.902 1 | 1=0.8118 1 0.902 0
  offset: 0.7 -3 0  # Legacy emitOffset 70 0 0
  erosion: briar_r_groundtrail_crackdissolve curve 0=0.4375 | 0.4=0.75 | 0.8793=1.7358 | 1=1.875

emitter: MakerTrench5
  shape: quad
  texture: briar_r_groundtrail
  blend: alpha
  order: -1
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 30
  rate: 1
  lifetime: 0.3
  size: 1.8 0.02 0.02
  sizeCurve: 0=1.5 0 0 | 1=1.5 0 0
  color: 1 1 1 0
  colorCurve: 0=0.8118 1 0.902 0 | 0.065=0.8118 1 0.902 1 | 1=0.8118 1 0.902 0
  offset: -0.7 -3 0  # Legacy emitOffset -70 -300 0
  erosion: briar_r_groundtrail_crackdissolve curve 0=0.4375 | 0.4=0.75 | 0.8793=1.7358 | 1=1.875

emitter: GoodOne2
  shape: quad
  texture: briar_base_r_groundsmoke
  blend: alpha
  order: -2
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 50
  delay: 0.1
  rate: 20
  lifetime: 0.45
  linger: 11
  size: 4 3 0
  sizeRandom: x=0.4..1.1 y=0.4..1
  sizeCurve: 0=1 1 1 | 1=0.6 2 1
  color: 1 1 1 1
  colorCurve: 0=0.4902 0.4588 0.4471 0 | 0.3=0.4902 0.4408 0.4173 1 | 0.65=0.3088 0.2753 0.2548 0.22 | 1=0.1884 0.1691 0.1613 0
  rotation: 90 200 10
  velocity: 0 1 0
  offset: -1.5 -0.9 0  # Legacy emitOffset -150 10 0
  flipbook: 1 2 frames=2 random
  erosion: briar_base_e_energy_alpha1 curve 0=0 | 0.5=0 | 1=1

emitter: GoodOne3
  shape: quad
  texture: briar_base_r_groundsmoke
  blend: alpha
  order: -2
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 50
  delay: 0.1
  rate: 20
  lifetime: 0.45
  linger: 11
  size: 4 3 0
  sizeRandom: x=0.4..1.1 y=0.4..1
  sizeCurve: 0=1 1 1 | 1=0.6 2 1
  color: 1 1 1 1
  colorCurve: 0=0.4902 0.4588 0.4471 0 | 0.3=0.4902 0.4408 0.4173 1 | 0.65=0.3088 0.2753 0.2548 0.22 | 1=0.1884 0.1691 0.1613 0
  rotation: 90 -20 10
  velocity: 0 1 0
  offset: 1.5 -0.9 0  # Legacy emitOffset 150 10 0
  flipbook: 1 2 frames=2 random
  erosion: briar_base_e_energy_alpha1 curve 0=0 | 0.5=0 | 1=1
```
