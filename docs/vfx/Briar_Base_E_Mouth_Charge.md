# Briar_Base_E_Mouth_Charge

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Orbe sombre et tourbillon d'énergie rouge-violet devant la bouche de Briar pendant la charge.

- **Quand** : Début de la charge (station `E_Charge`)
- **Où** : Devant la tête de Briar (suit Briar) ; arrêté à la relance
- **Branchement dans le mod** : `BriarEFx.OnChargeStart` ; arrêt `-Briar_Base_E_Mouth_Charge`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `blackOrb_main` | quad | `briar_base_e_mouth_charge_alpha3b` | alpha | 1 d'un coup | 1.5 | 0.5 0.5 | 1 1 1 1 |
| 2 | `swirlIn` | maillage `briar_base_e_mouth_swirlin` | `briar_base_e_mouth_charge_alpha` | alpha | 2.0143/s | 1.2545 | ×0.16 0.16 0.16 | 0.5366 0.1019 0.2598 1 |
| 3 | `glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 1.5 | 3.6 3.6 | 0.6845 0.1026 0.4305 1 |
| 4 | `blackOrb_sharpEdges` | quad | `briar_base_e_mouth_charge_alpha1` | alpha | 12/s | 0.45 | 0.1781 0.4 | 0.5961 0.5961 0.5961 1 |
| 5 | `windNoise_polar` | maillage `briar_base_e_mouth_polarcyl` | `briar_base_e_mouth_charge_alpha4` | alpha | 1 d'un coup | 1.5 | ×0.4 0.4 0.4 | 0.5486 0.1102 0.345 1 |
| 6 | `windNoise_polar_add` | maillage `briar_base_e_mouth_polarcyl` | `briar_base_e_mouth_charge_alpha6b` | additive | 2 d'un coup | 1.5 | ×0.4 0.4 0.4 | 1 1 1 1 |
| 7 | `swirlIn_bigger` | maillage `briar_base_p_polarbb` | `briar_base_e_energy_alpha` | additive | 1 d'un coup | 2 | ×0.85 0.85 0.85 | 1 1 1 1 |
| 8 | `blackOrb_main1` | quad | `briar_base_e_mouth_charge_alpha3b` | alpha | 1 d'un coup | 1.5 | 0.5 0.5 | 1 1 1 1 |
| 9 | `Core_OverlayNoise` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | additive | 2 d'un coup | 2 | ×4 4 1 | 1 1 1 1 |
| 10 | `Core_Mid` | maillage `briar_r_explosion_warpcenter` | `briar_base_r_explosion_cf_v2` | alpha | 1 d'un coup | 1 | ×3 3 1 | 0.2 0.11 0.11 1 |

Durée totale estimée : **2.6936 s**.

## Conversion et approximations

- LoL l'attache à un os de la tête (repère inconnu) : ici sur la racine de Briar avec `offset: 0 1.3 0.35` (bouche approximative, Briar penchée pendant `Spell3_Windup`).
- `Core_OverlayNoise` / `Core_Mid` / `glow` réduits de moitié (disques de 3-4 m trop grands sur la capture).
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Mouth_Charge
attach: caster
anims: E_Charge
scale: 1.25

emitter: blackOrb_main
  shape: quad
  texture: briar_base_e_mouth_charge_alpha3b
  blend: alpha
  order: 150
  emitterDuration: 2
  burst: 1
  lifetime: 1.5
  size: 0.5 0.5 0.5
  sizeCurve: -0.0289=0.2545 0.2545 0.2545 | 0.2122=0.4301 0.4301 0.4301 | 0.6933=0.8208 0.8208 0.8208 | 0.7065=1.4992 1.4992 1.4992 | 0.7324=0.8638 0.8638 0.8638 | 1=1.3493 1.3493 1.3493
  color: 1 1 1 1
  colorCurve: 0=0.5961 0.5961 0.5961 1 | 0.44=0.851 0.851 0.851 1 | 0.5006=1 1 1 1
  facing: camera
  offset: 0 1.3 0.35

emitter: swirlIn
  shape: mesh briar_base_e_mouth_swirlin
  texture: briar_base_e_mouth_charge_alpha
  blend: alpha
  order: 151
  emitterDuration: 1
  rate: 2.0143
  lifetime: 1.2545
  lifetimeRandom: 0.85..1.35
  size: 0.16 0.16 0.16
  sizeRandom: x=0.75..1.1 y=0.75..1.1 z=0.75..1.1
  color: 0.5366 0.1019 0.2598 1
  facing: local
  rotation: 360 360 360
  rotationRandom: x=-0.25..0.25 y=0..1 z=-0.25..0.25
  offset: 0 1.3 0.35
  uvOffset: 0 -0.35
  uvScroll: 0.0051=0 1.642 | 0.802=0 2.5567
  doubleSided: true
  erosion: briar_base_q_varus_base_e_indicator_mult curve 0=0.7885 | 0.1749=0.2437 | 0.5552=0.0502 | 0.6978=0.5197 | 0.9287=0.8351
  textureMult: briar_base_e_proj_secondary_alpha1

emitter: glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 100
  burst: 1
  lifetime: 1.5
  size: 2.4 2.4 2.4
  sizeCurve: -0.0034=0.2652 0.2652 0.2652 | 0.9508=0.9928 0.9928 0.9928
  color: 0.6845 0.1026 0.4305 1
  colorCurve: 0.0359=1 1 1 0 | 0.7877=1 1 1 1
  facing: camera
  offset: 0 1.3 0.35

emitter: blackOrb_sharpEdges
  shape: quad
  texture: briar_base_e_mouth_charge_alpha1
  blend: alpha
  order: 149
  emitterDuration: 1.5
  rate: 12
  lifetime: 0.45
  size: 0.1781 0.4 0.02
  sizeRandom: x=0.5..1 y=0.75..1
  sizeCurve: 0=1.0036 1 1 | 0.3953=2.0826 2.0898 2.0898 | 0.4559=1.5682 1.5899 1.5899 | 1.0017=0.4131 0.4059 0.4059
  color: 0.5961 0.5961 0.5961 1
  facing: local
  rotation: 360 0 0
  rotationRandom: x=0..1
  offset: 0 1.3 0.35

emitter: windNoise_polar
  shape: mesh briar_base_e_mouth_polarcyl
  texture: briar_base_e_mouth_charge_alpha4
  blend: alpha
  order: 102
  burst: 1
  lifetime: 1.5
  size: 0.4 0.4 0.4
  sizeCurve: 0=0.5 0.5 0.5 | 0.5=1.65 1.65 1.65 | 1=2 2 2
  color: 0.5486 0.1102 0.345 1
  colorCurve: 0.0115=0 0 0 0 | 0.3673=1 1 1 1
  facing: local
  offset: 0 1.3 0.35
  uvScroll: -0.0102=0 0.6615 | 0.6012=0 0.9513 | 1.0051=0 1.5112
  uvScale: 1 0.45
  textureMult: briar_base_e_mouth_charge_alpha5

emitter: windNoise_polar_add
  shape: mesh briar_base_e_mouth_polarcyl
  texture: briar_base_e_mouth_charge_alpha6b
  blend: additive
  order: 125
  delay: 0.65
  burst: 2
  lifetime: 1.5
  size: 0.4 0.4 0.4
  sizeCurve: 0=0.3065 0.3065 0.3065 | 0.313=0.8337 0.8337 0.8337 | 0.4512=1.3896 1.3896 1.3896 | 1.0034=3.2832 3.2832 3.2832
  color: 1 1 1 1
  colorCurve: 0.0115=0 0 0 0 | 0.1621=1 1 1 1
  facing: local
  offset: 0 1.3 0.35
  uvScroll: -0.0102=0 1.5876 | 0.6012=0 2.2831 | 1.0051=0 3.6268
  uvScale: 2 0.5
  textureMult: briar_base_e_mouth_charge_alpha5

emitter: swirlIn_bigger
  shape: mesh briar_base_p_polarbb
  texture: briar_base_e_energy_alpha
  blend: additive
  order: 110
  emitterDuration: 1
  burst: 1
  lifetime: 2
  size: 0.85 0.85 0.85
  sizeCurve: -0.0056=0.3893 0.3893 0.3893 | 0.321=0.5273 0.5273 0.5273 | 0.7637=1.541 1.541 1.541 | 0.9958=1.6794 1.6794 1.6794
  color: 1 1 1 1
  colorCurve: 0.247=0.2984 0.2984 0.2984 0.1961 | 0.5304=1 1 1 1
  facing: local
  offset: 0 1.3 0.35
  uvScroll: 0=0.2 1.6 | 0.3535=0.2 3 | 0.6359=0.2 4.1315 | 0.8385=0.2 5.3544
  uvScale: 3 1
  textureMult: briar_base_e_energy_alpha1

emitter: blackOrb_main1
  shape: quad
  texture: briar_base_e_mouth_charge_alpha3b
  blend: alpha
  order: 150
  emitterDuration: 2
  burst: 1
  lifetime: 1.5
  size: 0.5 0.5 0.5
  sizeCurve: -0.0289=0.2545 0.2545 0.2545 | 0.2122=0.4301 0.4301 0.4301 | 0.6933=0.8208 0.8208 0.8208 | 0.7065=1.4992 1.4992 1.4992 | 0.7324=0.8638 0.8638 0.8638 | 1=1.3493 1.3493 1.3493
  color: 1 1 1 1
  colorCurve: 0=0.5961 0.5961 0.5961 1 | 0.44=0.851 0.851 0.851 1 | 0.5006=1 1 1 1
  facing: camera
  offset: 0 1.3 0.35

emitter: Core_OverlayNoise
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: additive
  order: 500
  emitterDuration: 3
  burst: 2
  lifetime: 2
  linger: 1
  size: 2 2 1
  sizeCurve: 0=0.6973 0.3973 0.6973 | 0.2398=1.3178 1.1007 1.2935 | 0.4932=1.6904 1.4951 1.63 | 1=1.8 1.8 1.8
  color: 1 1 1 1
  colorCurve: 0.5=1 1 1 1 | 0.7=1 1 1 1
  facing: local
  offset: 0 1.3 0.35
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: briar_base_r_smokeerode curve 0.2=0 | 1=2
  textureMult: briar_base_e_mouth_charge_alpha4

emitter: Core_Mid
  shape: mesh briar_r_explosion_warpcenter
  texture: briar_base_r_explosion_cf_v2
  blend: alpha
  order: 499
  emitterDuration: 3
  burst: 1
  lifetime: 1
  linger: 1
  size: 1.5 1.5 1
  sizeCurve: 0=0.6973 0.3973 0.6973 | 0.2398=1.3178 1.1007 1.2935 | 0.4932=1.6904 1.4951 1.63 | 1=1.8 1.8 1.8
  color: 0.2 0.11 0.11 1
  colorCurve: 0=1 1 1 0 | 0.3061=1 1 1 0.7208 | 0.4956=1 1 1 0.9289 | 0.7553=1 1 1 1 | 1=1 1 1 0
  facing: local
  offset: 0 1.3 0.35
  uvOffset: 0.5 0
  uvScroll: 0=0 -1 | 0.7=0 -0
  uvScale: 2 0.8
  doubleSided: true
  erosion: briar_base_r_smokeerode curve 0.2=0 | 1=2
```
