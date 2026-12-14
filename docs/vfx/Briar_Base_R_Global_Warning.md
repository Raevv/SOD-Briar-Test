# Briar_Base_R_Global_Warning

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Avertissement global de LoL, jouÃ© ici sur la proie.

- **Quand** : quand le projectile touche (avertissement global de LoL)
- **Où** : sur la cible marquÃ©e
- **Branchement dans le mod** : `BriarWVfx.Broadcast` Ã  l'impact du projectile

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Praxis` | maillage `briar_base_r_praxismesh` | `briar_base_r_fire_noise_bw` | alpha | 1 d'un coup | 1.5 | ×1 1 1 | 0.11 0.02 0.06 1 |
| 2 | `flash_LargeGroundGlow` | quad | `briar_base_hardmask` | additive | 1 d'un coup | 1 | 3 3 | 1 1 1 0.37 |
| 3 | `Sphere_DarkBG` | maillage `briar_base_r_centeredge` | `briar_base_r_cas_outline` | alpha | 1 d'un coup | 1 | ×5 5 4 | 0.5608 0.0528 0.1713 1 |
| 4 | `Marker3` | quad | `briar_base_r_berserktar_alpha1b` | alpha | 1 d'un coup | 0.7 | 1.4 1.4 | 0.2225 0.2225 0.2225 1 |
| 5 | `noiseBacker` | maillage `briar_base_r_extradecal_polarcyl` | `shaco_skin08_z_nebula-erode` | alpha | 1 d'un coup | 1 | ×1.2 1.2 1.2 | 0.53 0.53 0.53 0.51 |
| 6 | `Sphere_DarkBG2` | maillage `briar_base_r_centeredge` | `briar_base_r_cas_outline` | alpha | 2 d'un coup | 1 | ×5 5 4 | 0.1725 0.0162 0.0527 1 |
| 7 | `Marker5` | quad | `briar_base_r_berserktar_alpha1b` | additive | 1 d'un coup | 0.7 | 1.4 1.4 | 1 1 1 0.45 |

Durée totale estimée : **1.5 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `flash_LargeGroundGlow`, `Marker3`, `Marker5` → `ground: true` + `facing: local`.
- Maillages marqués `isGroundLayer` gardés tels quels (déjà à plat) : `noiseBacker`.
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Global_Warning
attach: target
anims: R_Hit
scale: 1.25

emitter: Praxis
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_r_fire_noise_bw
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 1
  lifetime: 1.5
  linger: 10.6
  size: 1 1 1
  sizeCurve: 0=0.8 0.8 0.8 | 1=1.1 1.1 1.1
  color: 0.11 0.02 0.06 1
  colorCurve: 0=1 1 1 1 | 0.2105=1 1 1 0.9765 | 0.5604=1 1 1 0.1765 | 1=1 1 1 0
  facing: local
  rotation: 0 1 0
  rotationRandom: x=360..360 y=0..360
  offset: 0 0.1 0
  uvOffset: 1 1
  uvScale: 2 2
  doubleSided: true
  textureMult: briar_base_e_decal_ring_dissolve

emitter: flash_LargeGroundGlow
  shape: quad
  texture: briar_base_hardmask
  blend: additive
  order: -5
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 0.1
  burst: 1
  lifetime: 1
  size: 3 3 3
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=1.1 1.1 1.1
  color: 1 1 1 0.37
  colorCurve: 0=1 0.8902 0.7569 0 | 0.05=1 0.3712 0.3412 1 | 0.2=1 0.32 0.4354 0.4 | 1=1 0.1176 0.4294 0
  rotation: 90 0 0
  doubleSided: true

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
  sizeCurve: 0=0.6 0.24 0.5 | 0.25=1.8 1.8 1.5 | 0.8538=2.0573 2.0573 1.7144 | 0.9955=1.667 1.667 1.3892
  color: 0.5608 0.0528 0.1713 1
  colorCurve: 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  rotationRandom: y=0..1
  uvOffset: 0 -0.6
  uvScroll: 0=0 1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true

emitter: Marker3
  shape: quad
  texture: briar_base_r_berserktar_alpha1b
  blend: alpha
  order: -198
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 1
  lifetime: 0.7
  size: 1.4 1.4 1.4
  sizeCurve: 0=0 0 0 | 0.1222=1 1 1 | 0.5=1 1 1 | 1=0 0 0
  color: 0.2225 0.2225 0.2225 1
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=1 1 1 0
  rotation: 90 0 0

emitter: noiseBacker
  shape: mesh briar_base_r_extradecal_polarcyl
  texture: shaco_skin08_z_nebula-erode
  blend: alpha
  order: -350
  # LoL isGroundLayer: mesh already modelled flat, kept as is
  emitterDuration: 1
  burst: 1
  lifetime: 1
  size: 1.2 1.2 1.2
  color: 0.53 0.53 0.53 0.51
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=1 1 1 0
  facing: local
  uvScroll: 0=0 0.35
  uvScale: 2 0.5
  textureMult: briar_base_r_extradecal_alpha1

emitter: Sphere_DarkBG2
  shape: mesh briar_base_r_centeredge
  texture: briar_base_r_cas_outline
  blend: alpha
  order: 201
  emitterDuration: 3
  burst: 2
  lifetime: 1
  linger: 1
  size: 5 5 4
  sizeCurve: 0=0.55 0.22 0.55 | 0.25=1.65 1.65 1.65 | 0.8538=1.8859 1.8859 1.8859 | 0.9955=1.5281 1.5281 1.5281
  color: 0.1725 0.0162 0.0527 1
  colorCurve: 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 90 0 0
  uvOffset: 0 -0.6
  uvScroll: 0=0 1
  uvScale: 2 0.5
  flipV: true
  doubleSided: true

emitter: Marker5
  shape: quad
  texture: briar_base_r_berserktar_alpha1b
  blend: additive
  order: -197
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 1
  burst: 1
  lifetime: 0.7
  size: 1.4 1.4 1.4
  sizeCurve: 0=0 0 0 | 0.1222=1 1 1 | 0.5=1 1 1 | 1=0 0 0
  color: 1 1 1 0.45
  colorCurve: 0=1 1 1 0 | 0.1812=1 1 1 1 | 0.3892=1 1 1 0.0267
  rotation: 90 0 0
```
