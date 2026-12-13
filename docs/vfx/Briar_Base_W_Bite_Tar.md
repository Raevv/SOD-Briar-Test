# Briar_Base_W_Bite_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-13)

## Résumé

Snack Attack : grosse morsure (mâchoire en maillage), sang, flash rouge sur la cible.

- **Quand** : à l'impact de Snack Attack (`Spell2_Attack`).
- **Où** : sur la cible (centre), tourné vers Briar.
- **Branchement dans le mod** : code serveur du Snack (`BriarW`), joué sur tous les clients.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `SparksBurst` | quad étiré (vitesse) | `briar_r_orsparks` | additive | 9 d'un coup | 0.5 | 0.2 0.06 | 1 1 1 1 |
| 2 | `blood_splash` | quad | `briar_base_ba_impact_tarsplash` | alpha | 2 d'un coup | 0.4 | 0.42 0.42 | 1 1 1 1 |
| 3 | `blood_splash1` | quad | `briar_base_ba_impact_tarsplash` | alpha | 1 d'un coup | 0.4 | 0.34 0.34 | 1 1 1 1 |
| 4 | `CenterFlare` | quad | `briar_base_flash02` | additive | 1 d'un coup | 0.2 | 6 6 | 1 1 1 1 |
| 5 | `DarkBG` | quad | `briar_base_hardmask` | alpha | 1 d'un coup | 0.4 | 0.012 0.012 | 0.2157 0.0627 0.2037 1 |
| 6 | `chomp_mesh` | maillage `briar_base_w_bitetar_chomp` | `briar_base_w_bite_tar_alpha3` | alpha | 1 d'un coup | 0.65 | ×0.4 0.45 0.4 | 1 1 1 1 |
| 7 | `chomp_mesh_d` | maillage `briar_base_w_bitetar_chomp_d` | `briar_base_w_bite_tar_alpha4` | alpha | 1 d'un coup | 0.65 | ×0.4 0.45 0.4 | 1 1 1 1 |
| 8 | `chomp_flash` | quad | `defaultcoloroverlifetime` | additive | 1 d'un coup | 0.15 | 1.6 0.6 | 1 0.8762 0.7095 1 |
| 9 | `bloom_glow` | quad | `briar_base_alpha_backdrop` | additive | 1/s | 0.45 | 1.5 1.5 | 0.99 0.67 0.37 0.6 |
| 10 | `chomp_mesh_backer` | maillage `briar_base_w_bitetar_chomp` | `briar_base_e_proj_alpha1c` | alpha | 1 d'un coup | 0.95 | ×0.4 0.45 0.4 | 1 1 1 0.82 |
| 11 | `chomp_mesh_d_backer` | maillage `briar_base_w_bitetar_chomp_d` | `briar_base_e_proj_alpha1c` | alpha | 1 d'un coup | 0.95 | ×0.25 0.32 0.25 | 0.65 0.51 0.57 0.71 |
| 12 | `chomp_flashShred` | quad | `briar_base_w_bite_tar_shockwave_alpha` | additive | 1 d'un coup | 0.3 | 1.6 1.4 | 1 0.9074 0.7827 1 |
| 13 | `chomp_flashShredTall` | quad | `briar_base_w_bite_tar_shockwave_alpha` | additive | 1 d'un coup | 0.22 | 1 2.8 | 1 0.9074 0.7827 1 |
| 14 | `chomp_mesh2_Addglow` | maillage `briar_base_w_bitetar_chomp` | `briar_base_w_bite_tar_alpha3` | additive | 3 d'un coup | 0.65 | ×0.4 0.45 0.4 | 1 1 1 1 |
| 15 | `chomp_mesh__addGlow` | maillage `briar_base_w_bitetar_chomp_d` | `briar_base_w_bite_tar_alpha4` | additive | 3 d'un coup | 0.65 | ×0.4 0.45 0.4 | 1 1 1 1 |
| 16 | `CenterTar_Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 0.2 | 7 7 | 0.8 0.07 0.37 0.5 |
| 17 | `Spikes_Edge_Dark` | quad étiré (vitesse) | `briar_base_r_4x4_pink` | alpha | 3 d'un coup | 0.5 | 5 1 | 0.2859 0.2859 0.2859 1 |

Durée totale estimée : **0.95 s**.

## Conversion et approximations

- **Déclenchement** : le fichier d'événements d'animation de LoL n'est pas fourni ; effet associé par son nom, moment calé à l'œil.
- **Formes d'apparition** : `VfxShapeLegacy` (et le hachage `0xee39916f`) : `emitOffset` ajouté à `offset` (LolVfx, 2026-12-13) ; `VfxShapeBox` approchée par une sphère.
- `scale: 1.25` d'emblée, comme les effets d'auto-attaque validés.
- Pas d'effet de soin propre à Briar dans LoL (effet global absent) : le soin garde l'affichage du jeu.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-13 | Version initiale (valeurs LoL converties) | — |
| 2026-12-13 | (contrôle des captures) rectangle blanc opaque | `chomp_flash` : texture globale `defaultcoloroverlifetime` absente → halo `briar_base_alpha_backdrop` |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_W_Bite_Tar
attach: target
anims: W_Snack
scale: 1.25

emitter: SparksBurst
  shape: stretched
  texture: briar_r_orsparks
  blend: additive
  order: 1100
  emitterDuration: 2.15
  delay: 0.1
  burst: 9
  lifetime: 0.5
  lifetimeRandom: 0.5..1
  linger: 10.5
  size: 0.2 0.06 0
  sizeCurve: 0=1 1 1 | 0.4=0.8 1 1 | 1=0.3 0 1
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
  delay: 0.1
  burst: 2
  lifetime: 0.4
  linger: 10.3
  size: 0.42 0.42 0.42
  sizeCurve: 0=3 3 3 | 0.4=6 6 6 | 1=12 12 12
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=0.4351 0.0911 0.0757 1 | 1=0.2732 0.0472 0.0831 0
  facing: local
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_ba_impact_tarsplash_d curve 0=0 | 1=1

emitter: blood_splash1
  shape: quad
  texture: briar_base_ba_impact_tarsplash
  blend: alpha
  order: 2
  emitterDuration: 1.2
  delay: 0.1
  burst: 1
  lifetime: 0.4
  linger: 10.3
  size: 0.34 0.34 0.34
  sizeCurve: 0=2.7 2.7 2.7 | 0.4=5.4 5.4 5.4 | 1=10.8 10.8 10.8
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.2=0.7298 0.0313 0.3617 1 | 1=0.2732 0.0472 0.1544 0
  facing: local
  rotation: 360 0 0
  rotationRandom: x=0..1
  erosion: briar_base_ba_impact_tarsplash_d curve 0=0 | 1=1

emitter: CenterFlare
  shape: quad
  texture: briar_base_flash02
  blend: additive
  order: 1005
  emitterDuration: 1
  delay: 0.1
  burst: 1
  lifetime: 0.2
  size: 6 6 6
  sizeCurve: 0=0.5 0.5 0.5 | 0.1=1.25 1.25 1.25 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.03=0.898 1 0.9961 1 | 0.2=0.84 0.89 0.88 0.9 | 0.99=0.349 0.3569 0.3922 0
  facing: camera
  rotation: 90 1 90
  rotationRandom: y=1..360

emitter: DarkBG
  shape: quad
  texture: briar_base_hardmask
  blend: alpha
  order: 499
  ground: true  # LoL isGroundLayer (decal)
  emitterDuration: 0.5
  delay: 0.1
  burst: 1
  lifetime: 0.4
  size: 0.012 0.012 0.012
  sizeCurve: 0=0.6342 0.6342 0.6342 | 0.191=0.7589 0.7589 0.7589 | 0.4444=0.8712 0.8712 0.8712 | 0.6858=0.9452 0.9452 0.9452 | 1=1 1 1
  color: 0.2157 0.0627 0.2037 1
  colorCurve: 0=1 1 1 0 | 0.1=1 1 1 1 | 0.3641=0.7843 0.7843 0.7843 0.7686 | 1=0.2157 0.2157 0.2157 0
  facing: local
  rotation: 1 0 0

emitter: chomp_mesh
  shape: mesh briar_base_w_bitetar_chomp
  texture: briar_base_w_bite_tar_alpha3
  blend: alpha
  order: 1001
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.65
  size: 0.4 0.45 0.4
  color: 1 1 1 1
  colorCurve: 0.494=1 1 1 1 | 0.694=0.5167 0.3211 0.3454 1 | 0.9269=0.1394 0.078 0.1054 1
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0107=0 -7.5728 | 0.1022=0 -7.408 | 0.2279=0 -7.2907 | 0.2548=0 -0 | 0.2818=0 1.6368 | 0.3135=0 0.0101 | 0.3469=0 0.0096 | 0.3856=0 0.0091 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha3b curve 0.308=-0.0035 | 0.4586=0.0567 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964

emitter: chomp_mesh_d
  shape: mesh briar_base_w_bitetar_chomp_d
  texture: briar_base_w_bite_tar_alpha4
  blend: alpha
  order: 1000
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.65
  size: 0.4 0.45 0.4
  color: 1 1 1 1
  colorCurve: 0.2582=1 1 1 1 | 0.5552=0.5167 0.3211 0.3454 1 | 0.8746=0.1394 0.078 0.1054 1
  facing: local
  offset: 0 -0.05 0
  uvOffset: 0 0.75
  uvScroll: 0.0107=0 -7.5728 | 0.1022=0 -7.408 | 0.2279=0 -7.2907 | 0.2548=0 -0 | 0.2818=0 1.6368 | 0.3135=0 0.0101 | 0.3469=0 0.0096 | 0.3856=0 0.0091 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha4b curve 0.308=-0.0035 | 0.4586=0.0496 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964

emitter: chomp_flash
  shape: quad
  texture: briar_base_alpha_backdrop  # LoL: defaultcoloroverlifetime (texture globale absente)
  blend: additive
  order: 1010
  emitterDuration: 0.5
  delay: 0.099
  burst: 1
  lifetime: 0.15
  size: 1.6 0.6 0.02
  sizeCurve: -0.0089=0.3548 0.5777 0 | 0.1386=0.7993 1.305 0 | 0.3061=1.0215 0.9906 0 | 0.6303=1.4113 0.5622 0 | 1.0035=1.7312 0.2685 0
  color: 1 0.8762 0.7095 1
  colorCurve: 0.8448=1 1 1 1 | 1=0 0 0 0
  facing: camera
  offset: 0 -0.07 0
  uvOffset: 1 1
  uvScroll: 0=0 -1.5
  uvScale: 0.75 1.45
  textureMult: briar_base_w_bite_tar_alpha5

emitter: bloom_glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 1050
  emitterDuration: 0.4
  delay: 0.099
  rate: 1
  lifetime: 0.45
  size: 1.5 1.5 1.5
  sizeCurve: -0.0036=0.6057 0.6057 0.6057 | 0.1993=0.9821 0.9821 0.9821 | 0.5961=1.2222 1.2222 1.2222 | 1.0018=1.3513 1.3513 1.3513
  color: 0.99 0.67 0.37 0.6
  colorCurve: 0.2015=1 1 1 1 | 0.9836=0.4677 0.1393 0.163 0
  facing: camera

emitter: chomp_mesh_backer
  shape: mesh briar_base_w_bitetar_chomp
  texture: briar_base_e_proj_alpha1c
  blend: alpha
  order: 999
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.95
  size: 0.4 0.45 0.4
  color: 1 1 1 0.82
  colorCurve: 0.494=1 1 1 1 | 0.694=0.5167 0.3211 0.3454 0.8039 | 0.9269=0.1394 0.078 0.1054 0.6078
  facing: local
  uvOffset: 1 1
  uvScroll: 0.2046=0 1.2321 | 0.4199=0 1.0708 | 1.0018=0 0.371
  uvScale: 0.7 2
  erosion: briar_base_w_bite_tar_alpha7 curve 0.308=0.5914 | 0.4278=0.3435 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964
  textureMult: briar_base_w_bite_tar_alpha6

emitter: chomp_mesh_d_backer
  shape: mesh briar_base_w_bitetar_chomp_d
  texture: briar_base_e_proj_alpha1c
  blend: alpha
  order: 999
  emitterDuration: 0.5
  burst: 1
  lifetime: 0.95
  size: 0.25 0.32 0.25
  color: 0.65 0.51 0.57 0.71
  colorCurve: 0.494=1 1 1 1 | 0.694=0.5167 0.3211 0.3454 0.8039 | 0.9269=0.1394 0.078 0.1054 0.6078
  facing: local
  uvOffset: 1 1
  uvScroll: 0.2046=0 1.2321 | 0.4199=0 1.0708 | 1.0018=0 0.371
  uvScale: 0.7 2
  erosion: briar_base_w_bite_tar_alpha7 curve 0.308=0.5914 | 0.4278=0.3435 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964
  textureMult: briar_base_w_bite_tar_alpha6

emitter: chomp_flashShred
  shape: quad
  texture: briar_base_w_bite_tar_shockwave_alpha
  blend: additive
  order: 1010
  emitterDuration: 0.5
  delay: 0.099
  burst: 1
  lifetime: 0.3
  size: 1.6 1.4 0.02
  sizeCurve: -0.0089=0.3548 0.1194 0 | 0.14=0.97 0.2512 0 | 0.5698=1 0.8357 0 | 1.0035=1 1.7261 0
  color: 1 0.9074 0.7827 1
  colorCurve: 0.8448=1 1 1 1 | 1=0 0 0 0
  facing: camera
  offset: 0 -0.07 0
  flipbook: 2 2 frames=4 random
  erosion: briar_base_w_bite_tar_shockwave_alpha1 curve 0.0042=0.096 | 0.2059=0.0282 | 0.3546=0.1821 | 0.8797=0.8086 | 1=1.0113

emitter: chomp_flashShredTall
  shape: quad
  texture: briar_base_w_bite_tar_shockwave_alpha
  blend: additive
  order: 1010
  emitterDuration: 0.5
  delay: 0.099
  burst: 1
  lifetime: 0.22
  size: 1 2.8 0.02
  sizeCurve: -0.0089=0.3548 0.1194 0 | 0.14=0.97 0.2512 0 | 0.5698=1 0.8357 0 | 1.0035=1 1.7261 0
  color: 1 0.9074 0.7827 1
  colorCurve: 0.8448=1 1 1 1 | 1=0 0 0 0
  facing: camera
  offset: 0 -0.07 0
  flipbook: 2 2 frames=4 random
  erosion: briar_base_w_bite_tar_shockwave_alpha1 curve 0.0042=0.096 | 0.2059=0.0282 | 0.3546=0.1821 | 0.8797=0.8086 | 1=1.0113

emitter: chomp_mesh2_Addglow
  shape: mesh briar_base_w_bitetar_chomp
  texture: briar_base_w_bite_tar_alpha3
  blend: additive
  order: 1002
  emitterDuration: 0.5
  burst: 3
  lifetime: 0.65
  size: 0.4 0.45 0.4
  color: 1 1 1 1
  colorCurve: 0.25=1 1 1 0 | 0.3=1 1 1 1 | 0.4=1 1 1 0
  facing: local
  uvOffset: 0 0.75
  uvScroll: 0.0107=0 -7.5728 | 0.1022=0 -7.408 | 0.2279=0 -7.2907 | 0.2548=0 -0 | 0.2818=0 1.6368 | 0.3135=0 0.0101 | 0.3469=0 0.0096 | 0.3856=0 0.0091 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha3b curve 0.308=-0.0035 | 0.4586=0.0567 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964

emitter: chomp_mesh__addGlow
  shape: mesh briar_base_w_bitetar_chomp_d
  texture: briar_base_w_bite_tar_alpha4
  blend: additive
  order: 1001
  emitterDuration: 0.5
  burst: 3
  lifetime: 0.65
  size: 0.4 0.45 0.4
  color: 1 1 1 1
  colorCurve: 0.25=1 1 1 0 | 0.3=1 1 1 1 | 0.4=1 1 1 0
  facing: local
  offset: 0 -0.05 0
  uvOffset: 0 0.75
  uvScroll: 0.0107=0 -7.5728 | 0.1022=0 -7.408 | 0.2279=0 -7.2907 | 0.2548=0 -0 | 0.2818=0 1.6368 | 0.3135=0 0.0101 | 0.3469=0 0.0096 | 0.3856=0 0.0091 | 1=0 -0
  erosion: briar_base_w_bite_tar_alpha4b curve 0.308=-0.0035 | 0.4586=0.0496 | 0.574=0.4099 | 0.7123=0.6299 | 0.9199=0.8765 | 1.0018=0.9964

emitter: CenterTar_Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 2000
  emitterDuration: 2
  delay: 0.17
  burst: 1
  lifetime: 0.2
  size: 7 7 7
  sizeCurve: 0=0.8 0.8 0.8 | 1=1.2 1.2 1.2
  color: 0.8 0.07 0.37 0.5
  colorCurve: 0=1 1 1 0 | 0.5=1 1 1 1 | 1=1 1 1 0
  facing: camera
  offset: 0.15 0 0  # Legacy emitOffset 15 0 0

emitter: Spikes_Edge_Dark
  shape: stretched
  texture: briar_base_r_4x4_pink
  blend: alpha
  order: -200
  emitterDuration: 0.2
  delay: 0.1
  burst: 3
  lifetime: 0.5
  lifetimeRandom: 0.1..1.25
  linger: 10.55
  size: 5 1 0.02
  sizeRandom: x=0.3..1 y=0.5..2
  sizeCurve: 0=0.7 0.7 1 | 1=0.56 0.7 0
  color: 0.2859 0.2859 0.2859 1
  colorCurve: 0=1 1 1 1 | 0.2629=1 1 1 1 | 1=0.33 0.06 0.03 0
  facing: velocity
  rotation: 90 -90 0
  velocity: 4 5 0
  velocityRandom: x=0.7..1.5
  drag: 4 4 4
  spawn: sphere 0 radial
  flipbook: 2 2 frames=3 random
  erosion: briar_base_r_erosionshapes01 curve 0.1=0 | 1=1
```
