# Briar_Base_Q_Tell

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-14)

## Résumé

Marque rouge et noire du Q *Head Rush* sur la cible : orbe sombre au sol, lueur pourpre et quatre rubans tranchants qui montent, du lancement à l'impact.

- **Quand** : lancement du Q (`Spell1_MidExit`), pendant tout le bond.
- **Où** : au centre de la cible (`target`, 0,9 m, hauteur de ceinture) : marque l'ennemi visé.
- **Branchement dans le mod** : joué sur la cible au lancement (`Ai_Briar_Q.OnCreate`), arrêté à l'impact.

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `glow_small` | quad | `briar_base_alpha_backdrop` | additive | 6/s | 0.8 | 1.2 1.2 | 0.349 0 0.1864 1 |
| 2 | `blackOrb_main` | quad | `briar_base_e_mouth_charge_alpha3b` | alpha | 1 d'un coup | 1.5 | 0.8 0.8 | 1 1 1 1 |
| 3 | `Core_Hor` | quad | `briar_base_r_trail_sharpshapes` | alpha | 300/s | 0.5 | 0.6 0.6 | 1 1 1 0 |
| 4 | `Core_Vert` | quad | `briar_base_r_trail_sharpshapes` | alpha | 300/s | 0.5 | 0.6 0.6 | 1 1 1 0 |
| 5 | `DarkBG` | quad | `briar_base_r_trail_sharpshapes` | alpha | 300/s | 1 | 1 0.6 | 0.5304 0.5304 0.5304 0 |
| 6 | `Core_Hor1` | quad | `briar_base_r_explosion_horizontaledge` | additive | 300/s | 0.25 | 0.4 0.6 | 1 1 1 0 |

Durée totale estimée : **5.8048 s**.

## Conversion et approximations

- `Core_Hor`, `Core_Vert`, `DarkBG`, `Core_Hor1` : `VfxPrimitiveArbitraryTrail` → nouvelle clé `trail: ribbon` (module Trails de Unity, un ruban qui relie les particules). Le défilement d'UV et le flipbook ne s'appliquent pas au ruban (texture étirée une fois).
- `blackOrb_main` : décalque au sol dans LoL ; ici face caméra au centre de la cible, plus lisible au milieu des ennemis.
- Attache déduite : le script du sort LoL (qui lance `Briar_Q_Tell`) n'est pas extrait. Dans la scène, Briar est immobile : les rubans montent en colonne au lieu de dessiner le trajet du bond.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, `scale: 1.25`, TODO traités (voir ci-dessus) |
| 2026-12-14 | contrôle des captures : rubans invisibles | `color` alpha 0 → 1 sur les 4 rubans (la constante LoL à alpha 0 annulait la courbe) |
| 2026-12-14 | « des animations se jouent sur Briar au lieu de la cible… la boule en dessous dure trop longtemps après la fin de l'impact » | `attach: targetGround` ; durées raccourcies : lueur 5 → 0,6 s, rubans 2 → 0,6 s, orbe 1,5 → 0,8 s avec fondu de sortie |
| 2026-12-14 | « la sphère est sous la cible au lieu d'être au milieu (au niveau de sa ceinture)… il faut la remonter » | `attach: target` (centre, 0,9 m) ; orbe face caméra au lieu du décalque au sol |
| 2026-12-14 | « Validé » (Unity), « ça fonctionne » (jeu, solo) | branché : `BriarQFx` (lancement `Ai_Briar_Q.OnCreate`, impact `OnFinish`, envoyé par l'hôte) ; statut ✅ |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Q_Tell
attach: target
anims: Spell1_MidExit
scale: 1.25

emitter: glow_small
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 15
  emitterDuration: 0.6  # LoL 5 (shortened: ends with the impact)
  rate: 6
  countRandom: 0.006..1
  lifetime: 0.8
  lifetimeRandom: 0.6168..1.006
  size: 1.2 1.2 1.2
  sizeRandom: x=1..1.5
  sizeCurve: 0=1 1 1 | 0.135=1.8623 1.8623 1.8623 | 0.3346=2 2 2 | 0.4485=1.1257 1.1257 1.1257 | 0.5478=1.1976 1.1976 1.1976 | 0.7729=1.6946 1.6946 1.6946 | 0.8713=1.4072 1.4072 1.4072 | 1=1 1 1
  color: 0.349 0 0.1864 1
  colorCurve: 0=1 1 1 0 | 0.107=0.9999 1 1 0.8371 | 0.2203=0.9997 1 1 0.9295 | 0.4093=0.9996 1 1 0.7899 | 0.5145=0.9995 1 1 0.1671 | 0.6378=0.9995 1 1 0.012 | 0.7709=0.9997 1 1 0.2901 | 0.8879=0.9999 1 1 0.2901 | 1=1 1 1 0
  facing: camera
  rotation: 360 0 0
  rotationRandom: x=0..1
  spin: 100 0 0

emitter: blackOrb_main
  shape: quad
  texture: briar_base_e_mouth_charge_alpha3b
  blend: alpha
  order: -2
  # LoL isGroundLayer (ground decal): drawn facing the camera at the target's centre instead (readability)
  emitterDuration: 0.8
  burst: 1
  lifetime: 0.8  # LoL 1.5
  size: 0.8 0.8 0.8
  color: 1 1 1 1
  colorCurve: 0=0.5961 0.5961 0.5961 1 | 0.44=0.851 0.851 0.851 1 | 0.5006=1 1 1 1 | 0.75=1 1 1 1 | 1=1 1 1 0
  facing: camera

emitter: Core_Hor
  shape: quad
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 40
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  emitterDuration: 0.6  # LoL 2
  rate: 300
  lifetime: 0.5
  linger: 1
  size: 0.6 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 1 1 1 1  # LoL alpha 0 = constant ignored when the colour curve exists
  colorCurve: 0=0.9373 0.9373 0.9373 0 | 0.05=0.9373 0.9373 0.9373 1 | 0.25=0.6431 0 0.2471 1 | 0.5=0.1098 0 0.0314 0.298 | 0.6018=0 0 0 0.1098 | 1=0 0 0 0
  facing: camera
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 0.4 0
  flipbook: 2 1 frames=2
  uvScroll: 0=-2.5 0 | 1=0.5 0
  uvScale: 2 0.5

emitter: Core_Vert
  shape: quad
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: 40
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  emitterDuration: 0.6  # LoL 2
  rate: 300
  lifetime: 0.5
  linger: 1
  size: 0.6 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 1 1 1 1  # LoL alpha 0 = constant ignored when the colour curve exists
  colorCurve: 0=0.9373 0.9373 0.9373 0 | 0.05=0.9373 0.9373 0.9373 1 | 0.25=0.6431 0 0.2471 1 | 0.5=0.1098 0 0.0314 0.298 | 0.6018=0 0 0 0.1098 | 1=0 0 0 0
  facing: camera
  rotation: 0 90 0
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 0.4 0
  flipbook: 2 1 frames=2
  uvScroll: 0=-2.5 0 | 1=0.5 0
  uvScale: 1.5 0.5

emitter: DarkBG
  shape: quad
  texture: briar_base_r_trail_sharpshapes
  blend: alpha
  order: -1
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  emitterDuration: 0.6  # LoL 2
  rate: 300
  lifetime: 1
  linger: 1
  size: 1 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 0.5304 0.5304 0.5304 1  # LoL alpha 0 = constant ignored when the colour curve exists
  colorCurve: 0=0.9373 0.9373 0.9373 0 | 0.05=0.9373 0.9373 0.9373 1 | 0.25=0.6431 0 0.2471 1 | 0.5=0.1098 0 0.0314 0.298 | 0.6018=0 0 0 0.1098 | 1=0 0 0 0
  facing: camera
  velocity: 0 3 0
  drag: 0 1 1
  offset: 0 0.4 0
  flipbook: 3 1 frames=3
  uvScroll: 0=-2.5 0 | 1=0.5 0
  uvScale: 2 0.5

emitter: Core_Hor1
  shape: quad
  texture: briar_base_r_explosion_horizontaledge
  blend: additive
  order: 50
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  emitterDuration: 0.6  # LoL 2
  rate: 300
  lifetime: 0.25
  linger: 1
  size: 0.4 0.6 0.02
  sizeCurve: 0=1 1 1 | 1=0.5 1 1
  color: 1 1 1 1  # LoL alpha 0 = constant ignored when the colour curve exists
  colorCurve: 0=0.9373 0.9373 0.9373 0 | 0.05=0.9373 0.9373 0.9373 1 | 0.25=0.6431 0 0.2471 1 | 0.5=0.1098 0 0.0314 0.298 | 0.6018=0 0 0 0.1098 | 1=0 0 0 0
  facing: camera
  drag: 0 1 1
  offset: 0 0.4 0
  flipbook: 2 1 frames=2
  uvScroll: 0=-2.5 0 | 1=0.5 0
  uvScale: 2 0.5
```
