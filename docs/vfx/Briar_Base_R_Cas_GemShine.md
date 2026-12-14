# Briar_Base_R_Cas_GemShine

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Ãclat de la gemme de l'entrave au moment du tir.

- **Quand** : lancement du R : coup de pied dans l'hÃ©molithe, Ã  la fin du temps de lancement (1 s), dÃ©but du clip `Spell4_Cast`
- **Où** : sur la gemme de l'entrave (os inconnu dans le modÃ¨le : hauteur de la poitrine sur Briar)
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `Spell4_Cast`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `large spark` | quad | `briar_base_commonflare` | additive | 2 d'un coup | 0.41 | 0.76 0.76 | 1 1 1 1 |
| 2 | `Trail_FG_Vertical1` | quad | `briar_base_r_mis_outline` | alpha | 1/s | 0.4 | 0.4 0.4 | 1 1 1 0 |
| 3 | `large spark2` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | 1 | 1.7 1.7 | 0.59 0.09 0.1223 1 |
| 4 | `Gem_Fresnel` | maillage `briar_base_r_gem` | `briar_base_colorhold` | additive | 1 d'un coup | 0.75 | ×2.25 2.25 2.25 | 0 0 0 1 |
| 5 | `Gem_Shine` | maillage `briar_base_r_gem_shine` | `briar_r_mis_gemshine` | additive | 1 d'un coup | 0.75 | ×2.251 2.251 2.251 | 0.8879 0.6295 0.7345 1 |
| 6 | `Gem` | maillage `briar_base_r_gem` | `briar_base_r_gem` | screen | 1 d'un coup | 0.75 | ×2.25 2.25 2.25 | 1 1 1 1 |
| 7 | `Glow` | quad | `briar_base_alpha_backdrop` | additive | 1 d'un coup | 1 | 2.8 2.8 | 1 1 1 1 |
| 8 | `Trail_FG_Vertical2` | quad | `briar_base_r_mis_outline` | alpha | 1/s | 0.4 | 0.4 0.4 | 1 1 1 1 |
| 9 | `Trail_DarkBG` | quad | `briar_base_r_mis_outline` | alpha | 1/s | 0.6 | 1 1 | 0.1098 0.0196 0.0627 0 |

Durée totale estimée : **1.6 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Rubans `VfxPrimitiveCameraTrail` → `trail: ribbon` : `Trail_FG_Vertical1`, `Trail_DarkBG` (pas de défilement d'UV sur le ruban).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Cas_GemShine
attach: caster
anims: Spell4_Cast
scale: 1.25

emitter: large spark
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 0
  emitterDuration: 0.7
  delay: 0.2
  burst: 2
  lifetime: 0.41
  linger: 10.5
  size: 0.76 0.76 0.76
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 1 | 1=0.9249 0.0847 0.0847 1
  facing: local

emitter: Trail_FG_Vertical1
  shape: quad
  texture: briar_base_r_mis_outline
  blend: alpha
  order: 46
  trail: ribbon   # LoL VfxPrimitiveCameraTrail (Unity Trails module, ribbon)
  emitterDuration: 1
  rate: 1
  lifetime: 0.4
  linger: 0.1
  size: 0.4 0.4 0.4
  sizeCurve: 0=0.9467 0.9467 0.9467 | 0.1376=0.9231 0.9231 0.9231 | 0.4604=0.858 0.858 0.858 | 0.7241=0.6331 0.6331 0.6331 | 1=0 0 0
  color: 1 1 1 0
  colorCurve: 0=1 1 1 0 | 0.1049=1 1 1 1 | 0.3903=0.8502 0.355 0.8266 0.5968 | 1=0.3346 0.1314 0.4403 0
  facing: camera
  uvScroll: 0=-0.5 0
  uvScale: 0.5 1

emitter: large spark2
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: -10
  emitterDuration: 1.5
  delay: 0.1
  burst: 1
  lifetime: 1
  linger: 2
  size: 1.7 1.7 1.7
  sizeCurve: 0=0 0 0 | 0.1=1 1 1 | 1=0 0 0
  color: 0.59 0.09 0.1223 1
  facing: camera

emitter: Gem_Fresnel
  shape: mesh briar_base_r_gem
  texture: briar_base_colorhold
  blend: additive
  order: 44
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  size: 2.25 2.25 2.25
  sizeCurve: 0=0 0 0 | 0.1=1 1 1
  color: 0 0 0 1
  facing: local
  rotation: 0 0 90
  uvScroll: 0=0 0

emitter: Gem_Shine
  shape: mesh briar_base_r_gem_shine
  texture: briar_r_mis_gemshine
  blend: additive
  order: 45
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  size: 2.251 2.251 2.251
  sizeCurve: 0=0 0 0 | 0.1=1 1 1
  color: 0.8879 0.6295 0.7345 1
  facing: local
  rotation: 0 0 90
  uvOffset: 0 0.9
  uvScroll: 0=0 -4
  uvScale: 0.5 0.5

emitter: Gem
  shape: mesh briar_base_r_gem
  texture: briar_base_r_gem
  blend: screen
  order: 43
  emitterDuration: 1
  burst: 1
  lifetime: 0.75
  size: 2.25 2.25 2.25
  sizeCurve: 0=0 0 0 | 0.1=1 1 1
  color: 1 1 1 1
  facing: local
  rotation: 0 0 90
  uvScroll: 0=0 0

emitter: Glow
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: additive
  order: 300
  emitterDuration: 1
  burst: 1
  lifetime: 1
  size: 2.8 2.8 2.8
  color: 1 1 1 1
  colorCurve: 0=0.8678 0.1674 0.3522 0 | 0.2034=0.8678 0.1674 0.3522 1 | 1=0.6959 0 0.0383 0
  facing: camera
  rotation: 90 0 0

emitter: Trail_FG_Vertical2
  shape: quad
  texture: briar_base_r_mis_outline
  blend: alpha
  order: 46
  trail: ribbon   # LoL VfxPrimitiveArbitraryTrail (Unity Trails module, ribbon)
  emitterDuration: 1
  rate: 1
  lifetime: 0.4
  linger: 0.1
  size: 0.4 0.4 0.4
  sizeCurve: 0=0.9467 0.9467 0.9467 | 0.1376=0.9231 0.9231 0.9231 | 0.4604=0.858 0.858 0.858 | 0.7241=0.6331 0.6331 0.6331 | 1=0 0 0
  color: 1 1 1 1
  colorCurve: 0=1 1 1 0 | 0.1049=1 1 1 1 | 0.3903=0.8502 0.355 0.8266 0.5968 | 1=0.3346 0.1314 0.4403 0
  facing: camera
  rotation: 0 90 0
  uvScroll: 0=-0.5 0
  uvScale: 0.5 1

emitter: Trail_DarkBG
  shape: quad
  texture: briar_base_r_mis_outline
  blend: alpha
  order: 40
  trail: ribbon   # LoL VfxPrimitiveCameraTrail (Unity Trails module, ribbon)
  emitterDuration: 1
  rate: 1
  lifetime: 0.6
  linger: 0.1
  size: 1 1 1
  sizeCurve: 0=0.9467 0.9467 0.9467 | 0.1376=0.9231 0.9231 0.9231 | 0.4604=0.858 0.858 0.858 | 0.7241=0.6331 0.6331 0.6331 | 1=0 0 0
  color: 0.1098 0.0196 0.0627 0
  colorCurve: 0=1 1 1 0 | 0.1049=1 1 1 1 | 0.5315=0.8502 0.355 0.8266 0.7297 | 1=0.3346 0.1314 0.4403 0
  facing: camera
  rotation: 0 90 0
  uvScroll: 0=-0.5 0
  uvScale: 0.3 1
```
