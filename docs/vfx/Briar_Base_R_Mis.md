# Briar_Base_R_Mis

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

L'hÃ©molithe en vol : gemme rouge, traÃ®nÃ©e et Ã©tincelles.

- **Quand** : pendant tout le vol du projectile
- **Où** : sur le projectile (le suit)
- **Branchement dans le mod** : emplacement `effectOnFly` du projectile `Ai_Briar_R_Missile` (clonÃ© de Death Mark), rÃ©seau gratuit

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Missile` | maillage `briar_base_r_gem` | `briar_base_r_gem` | screen | 1 d'un coup | 10 | ×6 5 6 | 1 1 1 1 |
| 2 | `Projected` | quad | `briar_base_alpha_backdrop` | additive | 6/s | 0.5 | 10 10 | 0.75 0.11 0.14 0.61 |
| 3 | `GoodOne` | quad | `briar_base_r_groundsmoke` | alpha | 20/s | 0.45 | 4 3 | 1 1 1 0.4 |
| 4 | `GoodOne1` | quad | `briar_base_r_groundsmoke` | alpha | 20/s | 0.45 | 4 3 | 1 1 1 0.4 |
| 5 | `FireSkirt_R` | maillage `briar_base_r_fireskirt` | `briar_base_e_proj_blackenergy_alpha1b` | alpha | 1 d'un coup | 10 | ×2.9 2.9 2.9 | 1 1 1 0.4 |
| 6 | `FireSkirt_L` | maillage `briar_base_r_fireskirt` | `briar_base_e_proj_blackenergy_alpha1b` | alpha | 1 d'un coup | 10 | ×-2.9 2.9 2.9 | 1 1 1 0.4 |
| 7 | `FireSkirt_R_Flat` | maillage `briar_base_r_fireskirt_flat` | `briar_base_r_trail_sharpshapes` | alpha | 1 d'un coup | 10 | ×3.7 3.7 2.9 | 0.3 0.3 0.3 0.8 |
| 8 | `FireSkirt_L_Flat` | maillage `briar_base_r_fireskirt_flat` | `briar_base_r_trail_sharpshapes` | alpha | 1 d'un coup | 10 | ×-3.7 3.7 2.9 | 0.3 0.3 0.3 0.8 |
| 9 | `Missle4` | maillage `briar_base_r_tubenoise` | `briar_base_ripple` | alpha | 1 d'un coup | 10 | ×4 3.5 0.1 | 0.39 0.11 0.11 0.55 |
| 10 | `Missile_Fresnel` | maillage `briar_base_r_gem` | `briar_base_colorhold` | additive | 1 d'un coup | 10 | ×6 5 6 | 0 0 0 1 |
| 11 | `impactStones` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 30/s | 0.5 | ×3 3 3 | 1 1 1 1 |
| 12 | `Projected1` | quad | `briar_base_alpha_backdrop` | additive | 6/s | 0.5 | 5 5 | 0.78 0.17 0.22 0.45 |
| 13 | `TrailBlend1` | quad | `briar_base_r_trail_sharpshapes` | alpha | 150/s | 0.4 | 1.6 0.6 | 0.23 0.23 0.23 0.8 |
| 14 | `impactStones1` | maillage `briar_base_r_gem_shard1` | `briar_base_r_gem` | alpha | 6/s | 0.5 | ×3 3 3 | 1 1 1 1 |
| 15 | `FireSkirt_R_Mid` | maillage `briar_base_r_gem_firel` | `briar_base_ripple` | alpha | 2 d'un coup | 10 | ×6 5 6 | 0.26 0 0.12 0.9 |
| 16 | `FireSkirt_R_Top_Add` | maillage `briar_base_r_gem_firel` | `briar_base_e_energy_alpha1` | additive | 2 d'un coup | 10 | ×5 5 6 | 1 0.94 1 0.8 |
| 17 | `FireSkirt_L_Mid` | maillage `briar_base_r_gem_firel` | `briar_base_ripple` | alpha | 2 d'un coup | 10 | ×-6 5 6 | 0.26 0 0.12 0.9 |
| 18 | `FireSkirt_R_Top_Add1` | maillage `briar_base_r_gem_firel` | `briar_base_e_energy_alpha1` | additive | 2 d'un coup | 10 | ×-5 5 6 | 1 0.94 1 0.8 |
| 19 | `TrailBlend3` | quad | `briar_base_r_trail_sharpshapes` | alpha | 150/s | 0.4 | 1.2 0.6 | 1 1 1 1 |
| 20 | `TrailBlend4` | quad | `briar_base_r_explosion_horizontaledge` | additive | 150/s | 0.3 | 0.6 0.6 | 1 1 1 1 |
| 21 | `Missile_Sheen1` | maillage `briar_base_r_gem_shine` | `briar_r_mis_gemshine` | additive | 2 d'un coup | 10 | ×6 5 6 | 1 1 1 0.93 |
| 22 | `Hitbox_SmokeTrail` | quad | `briar_r_basehitbox_smoketrail` | alpha | 100/s | 0.5 | 1.6 1.4 | 1 1 1 0.72 |
| 23 | `Hitbox_SmokeTrail_2` | quad | `briar_r_basehitbox_smoketrail` | alpha | 100/s | 0.5 | 1.6 1.4 | 1 1 1 0.72 |
| 24 | `Temp_GroundGlow2` | quad | `briar_r_hitbox_glow` | additive | 1 d'un coup | 10 | 16 9 | 0.4979 0.0741 0.0773 0.3412 |

Durée totale estimée : **50.5 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Décalques au sol (`isGroundLayer`) : `Projected`, `GoodOne`, `GoodOne1`, `Temp_GroundGlow2` → `ground: true` + `facing: local`.
- Rubans `VfxPrimitiveCameraTrail` → `trail: ribbon` : `Hitbox_SmokeTrail`, `Hitbox_SmokeTrail_2` (pas de défilement d'UV sur le ruban).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |
| 2026-12-14 | « Le projectile pointe vers le ciel au lieu de la cible » | `rootRotation: 90 0 0` (repère des missiles LoL, comme le E) ; décalages `z` des émetteurs non posés au sol -1 (sinon la gemme passait 1,25 m sous le projectile) ; décalques au sol gardés à plat par le générateur |
| 2026-12-14 | « Réduis le projectile à 0,70x et fais-le disparaître dès qu’il touche, en rétrécissant » | `scale: 1.25` → `0.875` (×0,70) ; dans le mod, `FxShrinkOnStop` (0,2 s) : à l’impact l’effet se détache du projectile, rétrécit à zéro puis est effacé (avant, la gemme de 10 s de vie restait sur place) |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Mis
attach: caster
anims: R_Missile
scale: 0.875                   # 1.25 x 0.70 (2026-12-14 : projectile trop gros)
rootRotation: 90 0 0          # repère des missiles LoL (avant = Y LoL) -> avant = +Z ; la gemme pointait vers le ciel

emitter: Missile
  shape: mesh briar_base_r_gem
  texture: briar_base_r_gem
  blend: screen
  order: 43
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 6 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 1 1 1 1
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScroll: 0=0 0

emitter: Projected
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 4
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  delay: 0.1
  rate: 6
  lifetime: 0.5
  lifetimeRandom: 0.5..1
  size: 10 10 10
  sizeRandom: x=0.7..1
  color: 0.75 0.11 0.14 0.61
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  rotation: -90 0 0

emitter: GoodOne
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
  color: 1 1 1 0.4
  colorCurve: 0=0.4902 0.4588 0.4471 0 | 0.3=0.4902 0.4408 0.4173 1 | 0.65=0.3088 0.2753 0.2548 0.22 | 1=0.1884 0.1691 0.1613 0
  rotation: 180 200 10
  velocity: 0 1 0
  offset: -1.5 -0.4 0  # Legacy emitOffset -150 10 0
  flipbook: 1 2 frames=2 random
  erosion: briar_base_e_energy_alpha1 curve 0=0 | 0.5=0 | 1=1

emitter: GoodOne1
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
  color: 1 1 1 0.4
  colorCurve: 0=0.4902 0.4588 0.4471 0 | 0.3=0.4902 0.4408 0.4173 1 | 0.65=0.3088 0.2753 0.2548 0.22 | 1=0.1884 0.1691 0.1613 0
  rotation: 180 -20 10
  velocity: 0 1 0
  offset: 1.5 -0.4 0  # Legacy emitOffset 150 10 0
  flipbook: 1 2 frames=2 random
  erosion: briar_base_e_energy_alpha1 curve 0=0 | 0.5=0 | 1=1

emitter: FireSkirt_R
  shape: mesh briar_base_r_fireskirt
  texture: briar_base_e_proj_blackenergy_alpha1b
  blend: alpha
  order: 2
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 2.9 2.9 2.9
  color: 1 1 1 0.4
  facing: local
  offset: 0 -1 -0.5  # Legacy emitOffset 0 -100 50   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvOffset: 0.4 0
  uvScroll: 0=0 2
  uvScale: 1 1.5
  doubleSided: true

emitter: FireSkirt_L
  shape: mesh briar_base_r_fireskirt
  texture: briar_base_e_proj_blackenergy_alpha1b
  blend: alpha
  order: 2
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: -2.9 2.9 2.9
  color: 1 1 1 0.4
  facing: local
  offset: 0 -1 -0.5  # Legacy emitOffset 0 -100 50   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvOffset: 0.4 0
  uvScroll: 0=0 2
  uvScale: 1 1.5
  doubleSided: true

emitter: FireSkirt_R_Flat
  shape: mesh briar_base_r_fireskirt_flat
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 3.7 3.7 2.9
  color: 0.3 0.3 0.3 0.8
  facing: local
  offset: 0 -1.3 -1  # Legacy emitOffset 0 -130 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScroll: 0=1.5 0
  uvScale: 0.8 0.75
  doubleSided: true

emitter: FireSkirt_L_Flat
  shape: mesh briar_base_r_fireskirt_flat
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 1
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: -3.7 3.7 2.9
  color: 0.3 0.3 0.3 0.8
  facing: local
  offset: 0 -1.3 -1  # Legacy emitOffset 0 -130 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScroll: 0=1.5 0
  uvScale: 0.8 0.75
  doubleSided: true

emitter: Missle4
  shape: mesh briar_base_r_tubenoise
  texture: briar_base_ripple
  blend: alpha
  order: -10
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 4 3.5 0.1
  color: 0.39 0.11 0.11 0.55
  facing: local
  offset: 0 -1 -1   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScroll: 0=-2 0

emitter: Missile_Fresnel
  shape: mesh briar_base_r_gem
  texture: briar_base_colorhold
  blend: additive
  order: 44
  emitterDuration: 1
  burst: 1
  lifetime: 10
  size: 6 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 0 0 0 1
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScroll: 0=0 0

emitter: impactStones
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 55
  rate: 30
  lifetime: 0.5
  linger: 1
  size: 3 3 3
  sizeRandom: x=0.5..1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 1=0.7422 0.1746 0.1746 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 0 -3.4 0
  drag: 0 1 0
  offset: 0 -1 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  spawn: sphere 0.05  # Box 10 10 10
  flipbook: 4 4 frames=16 random

emitter: Projected1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 999
  delay: 0.1
  rate: 6
  lifetime: 0.5
  lifetimeRandom: 0.5..1
  size: 5 5 5
  sizeRandom: x=0.7..1
  color: 0.78 0.17 0.22 0.45
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0 -0.5 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile

emitter: TrailBlend1
  shape: quad
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 40
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  rate: 150
  lifetime: 0.4
  linger: 1
  size: 1.6 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 0.23 0.23 0.23 0.8
  colorCurve: 0=1 0.8778 0.8778 0 | 0.05=0.9122 0.6915 0.6996 1 | 0.25=0.7608 0 0.2916 1 | 0.5=0.4941 0.0233 0.1567 0.298 | 0.6394=0.4824 0 0.1367 0.1412 | 1=0.11 0 0.03 0
  facing: camera
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 -0.5 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  flipbook: 3 1 frames=3
  uvScroll: 0=-1.5 0 | 1=0.5 0
  uvScale: 1 0.5

emitter: impactStones1
  shape: mesh briar_base_r_gem_shard1
  texture: briar_base_r_gem
  blend: alpha
  order: 39
  rate: 6
  lifetime: 0.5
  linger: 1
  size: 3 3 3
  sizeRandom: x=0.5..1
  sizeCurve: 0=2 2 2 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 1=0.6251 0.1356 0.1356 1
  facing: local
  rotation: 1 1 1
  rotationRandom: x=0..360 y=0..360 z=0..360
  velocity: 0 -3.4 0
  drag: 0 1 0
  offset: 0 -1 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  spawn: sphere 0.05  # Box 10 10 10
  flipbook: 4 4 frames=16 random

emitter: FireSkirt_R_Mid
  shape: mesh briar_base_r_gem_firel
  texture: briar_base_ripple
  blend: alpha
  order: 3
  emitterDuration: 1
  burst: 2
  lifetime: 10
  size: 6 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 0.26 0 0.12 0.9
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvOffset: 0 -0.4
  uvScroll: 0=-1.5 0
  uvScale: 1 1.3
  doubleSided: true

emitter: FireSkirt_R_Top_Add
  shape: mesh briar_base_r_gem_firel
  texture: briar_base_e_energy_alpha1
  blend: additive
  order: 4
  emitterDuration: 1
  burst: 2
  lifetime: 10
  size: 5 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 1 0.94 1 0.8
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScale: 1 0.7
  flipV: true
  doubleSided: true
  textureMult: briar_base_r_mis_outline

emitter: FireSkirt_L_Mid
  shape: mesh briar_base_r_gem_firel
  texture: briar_base_ripple
  blend: alpha
  order: 3
  emitterDuration: 1
  burst: 2
  lifetime: 10
  size: -6 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 0.26 0 0.12 0.9
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvOffset: 0 -0.4
  uvScroll: 0=-1.5 0
  uvScale: 1 1.3
  doubleSided: true

emitter: FireSkirt_R_Top_Add1
  shape: mesh briar_base_r_gem_firel
  texture: briar_base_e_energy_alpha1
  blend: additive
  order: 4
  emitterDuration: 1
  burst: 2
  lifetime: 10
  size: -5 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 1 0.94 1 0.8
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvScale: 1 0.7
  flipV: true
  doubleSided: true
  textureMult: briar_base_r_mis_outline

emitter: TrailBlend3
  shape: quad
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 41
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  rate: 150
  lifetime: 0.4
  linger: 1
  size: 1.2 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 1 1 1 1
  colorCurve: 0=1 0.8778 0.8778 0 | 0.05=0.9122 0.6915 0.6996 1 | 0.25=0.7608 0 0.2916 1 | 0.5=0.4941 0.0233 0.1567 0.298 | 0.6394=0.4824 0 0.1367 0.1412 | 1=0.11 0 0.03 0
  facing: camera
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 -0.5 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  flipbook: 3 1 frames=3
  uvScroll: 0=-1.5 0 | 1=0.5 0
  uvScale: 1 0.5

emitter: TrailBlend4
  shape: quad
  texture: briar_base_r_explosion_horizontaledge
  blend: additive
  order: 42
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  rate: 150
  lifetime: 0.3
  linger: 1
  size: 0.6 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 1 1 1 1
  colorCurve: 0=1 0.8778 0.8778 0 | 0.05=0.9122 0.6915 0.6996 1 | 0.25=0.7608 0 0.2916 1 | 0.5=0.4941 0.0233 0.1567 0.298 | 0.6394=0.4824 0 0.1367 0.1412 | 1=0.11 0 0.03 0
  facing: camera
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 -0.5 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  flipbook: 3 1 frames=3
  uvScroll: 0=-1.5 0 | 1=0.5 0
  uvScale: 1 0.5

emitter: Missile_Sheen1
  shape: mesh briar_base_r_gem_shine
  texture: briar_r_mis_gemshine
  blend: additive
  order: 47
  emitterDuration: 1
  burst: 2
  lifetime: 10
  size: 6 5 6
  sizeCurve: 0=0 0 0 | 0.003=1.2 1.2 1.2 | 0.005=1 1 1 | 0.01=1 1 1 | 0.016=1.5 0.2 1.5 | 0.017=0.5 1.25 0.5 | 0.019=1.2 1.2 1.2
  color: 1 1 1 0.93
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: local
  offset: 0 -1.4 0  # Legacy emitOffset 0 -140 100   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  uvOffset: 0 0.9
  uvScroll: 0=0 -2

emitter: Hitbox_SmokeTrail
  shape: quad
  texture: briar_r_basehitbox_smoketrail
  blend: alpha
  order: 35
  trail: ribbon   # LoL VfxPrimitiveCameraTrail (Unity Trails module, ribbon)
  emitterDuration: 50
  rate: 100
  lifetime: 0.5
  linger: 0.5
  size: 1.6 1.4 1.4
  sizeCurve: 0=0.5 0.3 0.3 | 0.2=0.4 0.6 0.6 | 1=0.7861 0.7861 1
  color: 1 1 1 0.72
  colorCurve: 0=0.2235 0.051 0.1137 1 | 0.1705=0.4422 0.0538 0.0607 0.8627 | 0.4977=0.46 0.48 0.5 0.2037 | 1=0.1451 0.1686 0.2196 0
  facing: camera
  rotation: 90 0 90
  offset: 1.3 -0.2 -1  # Legacy emitOffset 130 -20 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  flipbook: 15 1 frames=15
  doubleSided: true

emitter: Hitbox_SmokeTrail_2
  shape: quad
  texture: briar_r_basehitbox_smoketrail
  blend: alpha
  order: 35
  trail: ribbon   # LoL VfxPrimitiveCameraTrail (Unity Trails module, ribbon)
  emitterDuration: 50
  rate: 100
  lifetime: 0.5
  linger: 0.5
  size: 1.6 1.4 1.4
  sizeCurve: 0=0.5 0.3 0.3 | 0.2=0.4 0.6 0.6 | 1=0.7861 0.7861 1
  color: 1 1 1 0.72
  colorCurve: 0=0.2235 0.051 0.1137 1 | 0.1705=0.4422 0.0538 0.0607 0.8627 | 0.4977=0.46 0.48 0.5 0.2037 | 1=0.1451 0.1686 0.2196 0
  facing: camera
  rotation: 90 0 90
  offset: -1.3 -0.2 -1  # Legacy emitOffset -130 -20 0   # z -1 (2026-12-14) : gemme à la hauteur du projectile
  flipbook: 15 1 frames=15
  doubleSided: true

emitter: Temp_GroundGlow2
  shape: quad
  texture: briar_r_hitbox_glow
  blend: additive
  order: 25
  ground: true  # LoL isGroundLayer (decal)
  facing: local
  emitterDuration: 3
  burst: 1
  lifetime: 10
  size: 16 9 3.6
  sizeCurve: 0=0.85 0.8 0.85 | 1=0.85 0.8 0.85
  color: 0.4979 0.0741 0.0773 0.3412
  rotation: 0 0 90
  offset: 0 -4 0  # Legacy emitOffset 0 -400 0
```
