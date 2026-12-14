# Briar_Base_R_warning

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Avertissement rouge sur la proie marquÃ©e.

- **Quand** : quand le projectile touche : annonce du bond de Briar
- **Où** : sur la cible marquÃ©e
- **Branchement dans le mod** : `BriarWVfx.Broadcast` (hÃ´te â clients) Ã  l'impact du projectile

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `mistRingAdd` | maillage `briar_r_aoe_edge` | `briar_base_e_mouth_charge_alpha4` | additive | 1/s | 0.7 | ×2.4 2.4 2.4 | 0.883 0.2314 0.4922 1 |
| 3 | `Rune_1 ` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 0.36 0.36 0.36 0.8 |
| 4 | `Rune_2` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 0.36 0.36 0.36 0.8 |
| 5 | `Rune_3` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 0.36 0.36 0.36 0.8 |
| 7 | `Rune_1_Noise` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 1 1 1 1 |
| 8 | `Rune_2_Noise` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 1 1 1 1 |
| 9 | `Rune_3_Noise` | maillage `briar_base_r_groundrune` | `briar_base_r_runedecal` | alpha | 1 d'un coup | 10 | ×15 15 15 | 1 1 1 1 |
| 10 | `Praxis1` | maillage `vex_base_w_praxis` | `aurelionsol_base_q_fire_noise_bw` | alpha | 0.5/s | 1.5 | ×5 5 5 | 0.11 0.02 0.06 0.3 |
| 11 | `mistRingAdd2` | maillage `briar_r_aoe_edge` | `briar_base_e_mouth_charge_alpha4` | alpha | 1/s | 0.7 | ×2.4 2.4 2.4 | 0.6431 0 0.2471 1 |
| 12 | `OuterSpiral` | maillage `briar_r_aoe_edge` | `briar_base_e_proj_secondary_alpha1` | alpha | 1/s | 2 | ×2.4 2.4 2.4 | 0.64 0 0.25 0.23 |

Durée totale estimée : **10 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `Blend_FLoor` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `mistRingAdd`, `Rune_1 `, `Rune_2`, `Rune_3`, `Rune_1_Noise`, `Rune_2_Noise`, `Rune_3_Noise`, `mistRingAdd2`, `OuterSpiral`.
- Émetteurs retirés (primitive non gérée par le générateur, sans équivalent simple) : `Projected` (PlanarProjection).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.
- Émetteurs retirés (fond de fusion avec le sol de LoL : grand carrÃ© gris ici) : `Blend_FLoor`.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_warning
attach: target
anims: R_Hit
scale: 1.25

emitter: mistRingAdd
  shape: mesh briar_r_aoe_edge
  texture: briar_base_e_mouth_charge_alpha4
  blend: additive
  order: -20
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  delay: 0.2
  rate: 1
  lifetime: 0.7
  size: 2.4 2.4 2.4
  sizeCurve: 0=1.05 1 1 | 1=1.05 1 1
  color: 0.883 0.2314 0.4922 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.4=1 1 1 0 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 0 1
  rotationRandom: y=0..0
  uvScale: 4 0.5
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve

emitter: Rune_1 
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  linger: 1
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 0.36 0.36 0.36 0.8
  colorCurve: 0=0.41 0.09 0.1 0 | 0.02=0.42 0.09 0.09 0.7 | 0.05=0.42 0.09 0.09 0.5 | 0.7694=0.6 0.09 0.06 0.5 | 1=0.1412 0.0745 0.0804 0
  facing: local

emitter: Rune_2
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  linger: 1
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 0.36 0.36 0.36 0.8
  colorCurve: 0=0.41 0.09 0.1 0 | 0.02=0.42 0.09 0.09 0.7 | 0.05=0.42 0.09 0.09 0.5 | 0.7694=0.6 0.09 0.06 0.5 | 1=0.1412 0.0745 0.0804 0
  facing: local
  rotation: 0 120 0

emitter: Rune_3
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -10
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 0.36 0.36 0.36 0.8
  colorCurve: 0=0.41 0.09 0.1 0 | 0.02=0.42 0.09 0.09 0.7 | 0.05=0.42 0.09 0.09 0.5 | 0.7694=0.6 0.09 0.06 0.5 | 1=0.1412 0.0745 0.0804 0
  facing: local
  rotation: 0 240 0

emitter: Rune_1_Noise
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 1 1 1 1
  colorCurve: 0=0.92 0.24 0.61 0 | 0.02=0.6431 0 0.2471 1 | 0.05=0.6431 0 0.2471 1 | 0.7694=0.6431 0 0.2471 1 | 1=0.1412 0.0745 0.0804 0
  facing: local
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Rune_2_Noise
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 1 1 1 1
  colorCurve: 0=0.92 0.24 0.61 0 | 0.02=0.6431 0 0.2471 1 | 0.05=0.6431 0 0.2471 1 | 0.7694=0.6431 0 0.2471 1 | 1=0.1412 0.0745 0.0804 0
  facing: local
  rotation: 0 120 0
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Rune_3_Noise
  shape: mesh briar_base_r_groundrune
  texture: briar_base_r_runedecal
  blend: alpha
  order: -9
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 15 15 15
  sizeCurve: 0=0.84 0.84 0.84 | 0.01=1.071 1.071 1.071 | 0.02=1.05 1.05 1.05
  color: 1 1 1 1
  colorCurve: 0=0.92 0.24 0.61 0 | 0.02=0.6431 0 0.2471 1 | 0.05=0.6431 0 0.2471 1 | 0.7694=0.6431 0 0.2471 1 | 1=0.1412 0.0745 0.0804 0
  facing: local
  rotation: 0 240 0
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: Praxis1
  shape: mesh vex_base_w_praxis
  texture: aurelionsol_base_q_fire_noise_bw
  blend: alpha
  order: 1
  rate: 0.5
  lifetime: 1.5
  linger: 10.6
  size: 5 5 5
  sizeCurve: 0=0.8 0.8 0.8 | 1=1.1 1.1 1.1
  color: 0.11 0.02 0.06 0.3
  colorCurve: 0=1 1 1 1 | 0.2105=1 1 1 0.9765 | 0.5604=1 1 1 0.1765 | 1=1 1 1 0
  facing: local
  rotation: 0 1 0
  rotationRandom: x=360..360 y=0..360
  offset: 0 0.1 0
  uvOffset: 1 1
  uvScale: 2 2
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve

emitter: mistRingAdd2
  shape: mesh briar_r_aoe_edge
  texture: briar_base_e_mouth_charge_alpha4
  blend: alpha
  order: -60
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  delay: 0.2
  rate: 1
  lifetime: 0.7
  size: 2.4 2.4 2.4
  sizeCurve: 0=1.05 1 1 | 1=1.05 1 1
  color: 0.6431 0 0.2471 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 0.4=1 1 1 0 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 0 1
  rotationRandom: y=0..0
  uvScale: 4 0.5
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve

emitter: OuterSpiral
  shape: mesh briar_r_aoe_edge
  texture: briar_base_e_proj_secondary_alpha1
  blend: alpha
  order: -20
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  delay: 0.2
  rate: 1
  lifetime: 2
  size: 2.4 2.4 2.4
  sizeCurve: 0=1.05 1 1 | 1=1.05 1 1
  color: 0.64 0 0.25 0.23
  colorCurve: 0=1 1 1 0 | 0.3=1 1 1 1 | 0.6=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 0 1
  rotationRandom: y=0..0
  uvScale: 4 0.5
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve
```
