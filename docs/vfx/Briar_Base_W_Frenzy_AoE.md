# Briar_Base_W_Frenzy_AoE

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Onde de choc au sol autour de la cible principale à chaque attaque de frénésie (zone de dégâts du W).

- **Quand** : à chaque attaque de frénésie (zone).
- **Où** : au sol, sous la cible principale.
- **Branchement dans le mod** : code serveur de la zone (`BriarW.AfterAttackHit`), joué sur tous les clients.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `Shockwave` | maillage `briar_base_r_praxismesh` | `briar_base_r_praxis` | alpha | 5 d'un coup | 0.5 | ×1.6 1.6 1.6 | 0.2494 0.0403 0.0904 0.6824 |
| 3 | `DarkBG_Dissolve` | quad | `briar_base_hardmask` | alpha | 1 d'un coup | 0.5 | 5 5 | 0.1 0.04 0.06 0.3 |
| 4 | `Smoke Wisps1` | maillage `briar_base_w_aoe_mesh` | `briar_base_w_aoe_mask` | alpha | 2 d'un coup | 0.5 | ×0.7 0.5 0.7 | 0.15 0.05 0.06 0.78 |

Durée totale estimée : **0.7 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.
- L'émetteur LoL `ChildParticle` (invisible, sert à lancer `W_Frenzy_AoE_ChildParticle`) est retiré : la fiche enfant est jouée en même temps.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_W_Frenzy_AoE
attach: targetGround
anims: W_Zone
scale: 1.25

emitter: Shockwave
  shape: mesh briar_base_r_praxismesh
  texture: briar_base_r_praxis
  blend: alpha
  order: -4
  # isGroundLayer (LoL): mesh already modelled flat, kept as is
  emitterDuration: 0.75
  burst: 5
  lifetime: 0.5
  linger: 0.3
  size: 1.6 1.6 1.6
  sizeRandom: x=1.1..1.1
  sizeCurve: 0=0 0 0 | 0.0556=0.6815 0.6815 0.6815 | 0.1027=0.8815 0.8815 0.8815 | 0.2=1 1 1 | 1=1 1 1
  color: 0.2494 0.0403 0.0904 0.6824
  colorRandom: a=0.5..1
  colorCurve: 0.4=1 1 1 1 | 0.7214=1 1 1 0
  facing: local
  rotation: 0 360 0
  rotationRandom: y=0..1
  offset: 0 0.1 0
  uvOffset: 0 -0.1
  uvScroll: 0=0 4 | 0.4175=0 1.3037 | 0.9343=0 0
  doubleSided: true
  erosion: diana_skin25_nebula_streak_mult_vertical curve 0=0 | 1=2

emitter: DarkBG_Dissolve
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: -99
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 1
  burst: 1
  lifetime: 0.5
  linger: 10.35
  size: 5 5 5
  sizeCurve: 0=1 1 1 | 1=0.8 0.8 0.8
  color: 0.1 0.04 0.06 0.3
  colorCurve: 0=1 1 1 1 | 0.5=1 0.3529 0.3059 1 | 1=1 0.0745 0.0745 0
  facing: local
  rotation: 90 1 0
  rotationRandom: y=0..360
  erosion: briar_base_e_proj_secondary_alpha1 curve 0=0 | 1=1

emitter: Smoke Wisps1
  shape: mesh briar_base_w_aoe_mesh
  texture: briar_base_w_aoe_mask
  blend: alpha
  order: -2000
  # isGroundLayer (LoL): mesh already modelled flat, kept as is
  emitterDuration: 1.5
  burst: 2
  lifetime: 0.5
  size: 0.7 0.5 0.7
  sizeCurve: 0=1 1 1 | 1=1 2 1
  color: 0.15 0.05 0.06 0.78
  colorCurve: 0=1 1 1 0 | 0.2=1 1 1 1 | 1=1 1 1 0
  facing: local
  rotation: 0 1 0
  rotationRandom: y=-360..360
  spin: 0 10 0
  uvOffset: 1 1
  uvScroll: 0=0 -0.2
  uvScale: 2 1
  doubleSided: true
  textureMult: briar_base_w_aoe_noiseenergy
```
