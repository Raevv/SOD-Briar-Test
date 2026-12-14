# Briar_Base_E_Ready_Flash

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🎮 à tester en jeu (contrôle des captures fait par Claude, revue Unity par l'utilisateur à faire)

## Résumé

Éclair bref à la bouche quand la charge est complète.

- **Quand** : Pleine charge (`ChargingChannel.OnChargeFull`, ou relance automatique à 1 s)
- **Où** : Devant la tête de Briar
- **Branchement dans le mod** : `BriarEFx.OnChargeFull`

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `ready_glowAdd` | quad | `briar_base_commonflare` | additive | 1 d'un coup | 0.35 | 1.4 1.4 | 0.93 0.67 0.96 0.82 |
| 2 | `AvatarMesh_AddFlash_Ready` | quad | `common_color-hold` | additive | 1 d'un coup | 0.25 | 2 2 | 0.75 0.1 0.24 0.55 |
| 3 | `ready_shockwaveAdd` | quad | `briar_base_e_mouth_chargeready_alpha` | additive | 1 d'un coup | 0.5 | 3 3 | 1 1 1 1 |

Durée totale estimée : **0.5 s**.

## Conversion et approximations

- `AvatarMesh_AddFlash_Ready` retiré (`AttachedMesh`, non géré).
- `delay` LoL (0,99 s, calé sur le début de la charge) mis à 0 : l'effet est joué au moment exact de la pleine charge.
- Même position que `Mouth_Charge`.
- Moment, attache et échelle (`scale` 1,25 comme les autres effets) choisis sans revue de l'utilisateur (travail autonome du 2026-12-14) : à valider dans Unity (scène `VFX_Preview`, stations `E_*`) et en jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, animations, échelle, TODO traités (voir ci-dessus) ; corrections après contrôle des captures par Claude |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_E_Ready_Flash
attach: caster
anims: E_Charge
scale: 1.25

emitter: ready_glowAdd
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 500
  emitterDuration: 1.5
  delay: 0
  burst: 1
  lifetime: 0.35
  size: 1.4 1.4 1.4
  sizeCurve: 0.0035=0.6698 0.6698 0.6698 | 0.1319=0.9953 0.9953 0.9953 | 0.4601=1.3721 1.3721 1.3721 | 0.9931=1.5581 1.5581 1.5581
  color: 0.93 0.67 0.96 0.82
  colorCurve: 0.0439=1 1 1 0 | 0.1506=1 1 1 1 | 0.3041=1 1 1 0.6078 | 0.5058=1 1 1 0.3922 | 0.8103=1 1 1 0
  facing: camera
  offset: 0 1.3 0.35

emitter: ready_shockwaveAdd
  shape: quad
  texture: briar_base_e_mouth_chargeready_alpha
  blend: additive
  order: 500
  emitterDuration: 1.5
  delay: 0
  burst: 1
  lifetime: 0.5
  size: 3 3 3
  sizeCurve: 0.0035=0.1262 0.1262 0.1262 | 0.1577=0.6482 0.6482 0.6482 | 0.436=1.0798 1.0798 1.0798 | 1.0016=1.4866 1.4866 1.4866
  color: 1 1 1 1
  colorCurve: 0.0439=1 1 1 0.851 | 0.2401=0.9488 0.4997 0.4997 1 | 0.5043=0.6967 0.0934 0.0934 0.4275 | 1=0.3751 0.0995 0.1213 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  offset: 0 1.3 0.35
  erosion: briar_base_e_mouth_chargeready_alpha1 curve 0=0.0635 | 0.1325=0.2097 | 0.2859=0.6955 | 0.4643=0.8673 | 0.9966=0.9894
```
