# Briar_Base_BA_Frenzy_Tar_Crit_01

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Impact du coup critique en frénésie : morsure en maillage (gauche + droite), sang, flash.

- **Quand** : à l'impact de `Crit_Frenzy`.
- **Où** : sur la cible (centre), tourné vers Briar.
- **Branchement dans le mod** : emplacement d'impact réseau de l'attaque critique.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `SparksBurst` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 9 d'un coup | 0.5 | 0.042 0.042 | 1 1 1 1 |
| 2 | `blood_splash` | quad | `briar_base_ba_impact_tarsplash` | alpha | 2 d'un coup | 0.4 | 0.42 0.42 | 1 1 1 1 |
| 3 | `blood_splash1` | quad | `briar_base_ba_impact_tarsplash` | alpha | 1 d'un coup | 0.4 | 0.34 0.34 | 1 1 1 1 |
| 4 | `CenterFlare` | quad | `briar_base_flash02` | additive | 1 d'un coup | 0.2 | 4.2 4.2 | 1 1 1 1 |
| 5 | `biteTar_swipe` | maillage `briar_base_w_bitetar_swipel` | `briar_base_w_bite_tar_alpha` | alpha | 1 d'un coup | 0.47 | ×0.315 0.315 0.315 | 1 1 1 1 |
| 6 | `biteTar_swipe_darkBacker` | maillage `briar_base_w_bitetar_swipel` | `briar_base_w_bite_tar_alphab` | alpha | 1 d'un coup | 0.65 | ×0.315 0.315 0.315 | 0.19 0.08 0.13 0.68 |
| 7 | `biteTar_swipeFlash` | maillage `briar_base_w_bitetar_swipel` | `briar_base_w_bite_tar_alpha2` | additive | 2 d'un coup | 0.2 | ×0.315 0.315 0.315 | 1 1 1 1 |
| 8 | `biteTar_swipe1` | maillage `briar_base_w_bitetar_swiper` | `briar_base_w_bite_tar_alpha` | alpha | 1 d'un coup | 0.47 | ×0.315 0.315 0.315 | 1 1 1 1 |
| 9 | `biteTar_swipe_darkBacker1` | maillage `briar_base_w_bitetar_swiper` | `briar_base_w_bite_tar_alphab` | alpha | 1 d'un coup | 0.65 | ×0.315 0.315 0.315 | 0.19 0.08 0.13 0.68 |
| 10 | `biteTar_swipeFlash1` | maillage `briar_base_w_bitetar_swiper` | `briar_base_w_bite_tar_alpha2` | additive | 2 d'un coup | 0.2 | ×0.315 0.315 0.315 | 1 1 1 1 |
| 11 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 5 d'un coup | 0.4 | 2 0.8 | 0.6041 0.6041 0.6041 1 |

Durée totale estimée : **0.65 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_BA_Frenzy_Tar_Crit_01
attach: target
anims: Crit_Frenzy
scale: 1.25

emitter: SparksBurst
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 700
  emitterDuration: 2.15
  delay: 0.15
  burst: 9
  lifetime: 0.5
  lifetimeRandom: 0.5..1
  linger: 10.5
  size: 0.042 0.042 0
  sizeCurve: 0=5 1 1 | 0.4=4 1 1 | 1=1.5 0 1
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 0.4=0.4941 0.0237 0 1 | 1=0.1765 0 0.0821 1
  facing: velocity
  velocity: 10 -15 0
  velocityRandom: x=-1..1
  drag: 5 5 5
  spawn: cylinder 0.5 radial

emitter: blood_splash
  shape: quad
  texture: briar_base_ba_impact_tarsplash
  blend: alpha
  order: 1
  emitterDuration: 1.2
  burst: 2
  lifetime: 0.4
  linger: 10.3
  size: 0.42 0.42 0.42
  sizeCurve: 0=3 3 3 | 0.4=6 6 6 | 1=12 12 12
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=0.4351 0.0911 0.0757 1 | 1=0.2732 0.0472 0.0831 0
  facing: local
  erosion: briar_base_ba_impact_tarsplash_d curve 0=0 | 1=1

emitter: blood_splash1
  shape: quad
  texture: briar_base_ba_impact_tarsplash
  blend: alpha
  order: 2
  emitterDuration: 1.2
  burst: 1
  lifetime: 0.4
  linger: 10.3
  size: 0.34 0.34 0.34
  sizeCurve: 0=2.7 2.7 2.7 | 0.4=5.4 5.4 5.4 | 1=10.8 10.8 10.8
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=0.7298 0.0313 0.3617 1 | 1=0.2732 0.0472 0.1544 0
  facing: local
  erosion: briar_base_ba_impact_tarsplash_d curve 0=0 | 1=1

emitter: CenterFlare
  shape: quad
  texture: briar_base_flash02
  blend: additive
  order: 600
  emitterDuration: 1
  burst: 1
  lifetime: 0.2
  size: 4.2 4.2 4.2
  sizeCurve: 0=0.5 0.5 0.5 | 0.1=1.25 1.25 1.25 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.03=0.898 1 0.9961 1 | 0.2=0.84 0.89 0.88 0.9 | 0.99=0.349 0.3569 0.3922 0
  facing: camera
  rotation: 90 1 90
  rotationRandom: y=1..360

emitter: biteTar_swipe
  shape: mesh briar_base_w_bitetar_swipel
  texture: briar_base_w_bite_tar_alpha
  blend: alpha
  order: 500
  emitterDuration: 1
  burst: 1
  lifetime: 0.47
  size: 0.315 0.315 0.315
  color: 1 1 1 1
  colorCurve: 0.1478=0.3286 0.1395 0.213 1 | 0.3358=1 1 1 1 | 0.4985=1 1 1 1 | 0.803=0.3905 0.2098 0.2738 1
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -4.0143 | 0.2011=0 -3.7849 | 0.3221=0 -3.1541 | 0.4466=0 -1.147 | 0.6085=0 -0.4875 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha1 curve 0.1601=-0.0108 | 0.5391=0.3513 | 0.7491=0.8136 | 0.9982=1.0179
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: biteTar_swipe_darkBacker
  shape: mesh briar_base_w_bitetar_swipel
  texture: briar_base_w_bite_tar_alphab
  blend: alpha
  order: 499
  emitterDuration: 1
  burst: 1
  lifetime: 0.65
  size: 0.315 0.315 0.315
  color: 0.19 0.08 0.13 0.68
  colorCurve: 0.3851=1 1 1 1 | 0.9343=0.5725 0.5725 0.5725 0.1961
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -3.0108 | 0.2011=0 -2.8387 | 0.3221=0 -2.3656 | 0.4466=0 -0.8602 | 0.6085=0 -0.3656 | 1=0 -0
  erosion: briar_base_w_bite_tar_alphac curve 0.1601=-0.0108 | 0.5391=0.3513 | 0.7491=0.8136 | 0.9982=1.0179
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: biteTar_swipeFlash
  shape: mesh briar_base_w_bitetar_swipel
  texture: briar_base_w_bite_tar_alpha2
  blend: additive
  order: 501
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 0.315 0.315 0.315
  color: 1 1 1 1
  colorCurve: 0.5478=1 1 1 1 | 0.9537=0 0 0 0
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -8.0287 | 0.1907=0 -7.1382 | 0.3221=0 -5.5025 | 0.4466=0 -2.2939 | 0.6085=0 -0.9749 | 1=0 -0.3453
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: biteTar_swipe1
  shape: mesh briar_base_w_bitetar_swiper
  texture: briar_base_w_bite_tar_alpha
  blend: alpha
  order: 500
  emitterDuration: 1
  delay: 0.04
  burst: 1
  lifetime: 0.47
  size: 0.315 0.315 0.315
  color: 1 1 1 1
  colorCurve: 0.1478=0.3286 0.1395 0.213 1 | 0.3358=1 1 1 1 | 0.4985=1 1 1 1 | 0.803=0.3905 0.2098 0.2738 1
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -4.0143 | 0.2011=0 -3.7849 | 0.3221=0 -3.1541 | 0.4466=0 -1.147 | 0.6085=0 -0.4875 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha1 curve 0.1601=-0.0108 | 0.5391=0.3513 | 0.7491=0.8136 | 0.9982=1.0179
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: biteTar_swipe_darkBacker1
  shape: mesh briar_base_w_bitetar_swiper
  texture: briar_base_w_bite_tar_alphab
  blend: alpha
  order: 499
  emitterDuration: 1
  delay: 0.04
  burst: 1
  lifetime: 0.65
  size: 0.315 0.315 0.315
  color: 0.19 0.08 0.13 0.68
  colorCurve: 0.3851=1 1 1 1 | 0.9343=0.5725 0.5725 0.5725 0.1961
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -3.0108 | 0.2011=0 -2.8387 | 0.3221=0 -2.3656 | 0.4466=0 -0.8602 | 0.6085=0 -0.3656 | 1=0 -0
  erosion: briar_base_w_bite_tar_alphac curve 0.1601=-0.0108 | 0.5391=0.3513 | 0.7491=0.8136 | 0.9982=1.0179
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: biteTar_swipeFlash1
  shape: mesh briar_base_w_bitetar_swiper
  texture: briar_base_w_bite_tar_alpha2
  blend: additive
  order: 501
  emitterDuration: 1
  delay: 0.04
  burst: 2
  lifetime: 0.2
  size: 0.315 0.315 0.315
  color: 1 1 1 1
  colorCurve: 0.5478=1 1 1 1 | 0.9537=0 0 0 0
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0302=0 -8.0287 | 0.1907=0 -7.1382 | 0.3221=0 -5.5025 | 0.4466=0 -2.2939 | 0.6085=0 -0.9749 | 1=0 -0.3453
  textureMult: briar_base_e_mouth_charge_alpha8

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: 100
  emitterDuration: 0.2
  burst: 5
  lifetime: 0.4
  lifetimeRandom: 0.8..1
  size: 2 0.8 0.02
  sizeRandom: x=0.3..1
  sizeCurve: 0=1 1 1 | 1=0.8 1 0
  color: 0.6041 0.6041 0.6041 1
  colorCurve: 0=0.3924 0.3924 0.3924 1 | 0.2629=0.2289 0.2289 0.2289 1 | 1=1 1 1 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 6 0 0
  drag: 4 4 4
  spawn: sphere 0.1 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1
```
