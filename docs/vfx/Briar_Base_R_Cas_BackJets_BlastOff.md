# Briar_Base_R_Cas_BackJets_BlastOff

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 généré et contrôlé sur captures (2026-12-14, travail autonome) ; revue Unity et jeu à faire

## Résumé

Souffle de dÃ©collage au dÃ©part du bond.

- **Quand** : dÃ©part du bond
- **Où** : sous Briar
- **Branchement dans le mod** : `BriarRFx.OnAbilityClip` (clip `spell4_dash_enter`)

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `large spark1` | quad | `briar_base_lensflare` | additive | 1 d'un coup | 0.3 | 8 18 | 1 1 1 1 |
| 2 | `GlowFlash` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | 1 | 3 3 | 1 0.2 0.42 0.73 |
| 3 | `GlowFlash1` | quad | `briar_base_alpha_backdrop` | alpha | 1 d'un coup | 0.4 | 13 13 | 1 0.39 0.2 1 |
| 4 | `large spark2` | quad | `briar_base_lensflare` | additive | 1 d'un coup | 0.3 | 8 18 | 1 1 1 1 |

Durée totale estimée : **1 s**.

## Conversion et approximations

- **Déclenchement** : `animations/skin0.py` donne l'animation de LoL qui lance l'effet ; moment dans le sort décrit ci-dessus (choix noté dans `docs/reports/briar_r_REPORT.md`).
- Champs LoL non reproduits (`erosion`, sous-émetteurs, `worldAcceleration`) : voir `docs/VFX_GUIDE.md` §4 ; dissolution approchée par la courbe d'alpha.
- `scale: 1.25` d'emblée, comme les effets validés du Q, du W et des auto-attaques.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_R_Cas_BackJets_BlastOff
attach: caster
anims: Spell4_Dash
scale: 1.25

emitter: large spark1
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 7805
  emitterDuration: 2
  burst: 1
  lifetime: 0.3
  linger: 10.5
  size: 8 18 0.02
  sizeCurve: 0=0 -0 0 | 0.1=0.8 -0.8 1 | 1=0 -0 0
  color: 1 1 1 1
  facing: local
  rotation: 90 0 0
  offset: 0.2 1.5 -2  # Legacy emitOffset 0 150 -200

emitter: GlowFlash
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 700
  emitterDuration: 2
  burst: 1
  lifetime: 1
  linger: 1
  size: 3 3 3
  sizeCurve: 0=0.5 0.5 0.5 | 0.2107=2 2 2 | 0.4286=0 0 0
  color: 1 0.2 0.42 0.73
  colorCurve: 0=0 0 0 0 | 0.1125=1 1 1 1 | 0.45=1 1 1 1 | 0.998=0 0 1 0
  facing: camera
  offset: 0 1.5 -2

emitter: GlowFlash1
  shape: quad
  texture: briar_base_alpha_backdrop
  blend: alpha
  order: 700
  emitterDuration: 2
  burst: 1
  lifetime: 0.4
  linger: 1
  size: 13 13 13
  sizeCurve: 0=0.5 0.5 0.5 | 0.2107=2 2 2 | 0.4286=0 0 0
  color: 1 0.39 0.2 1
  colorCurve: 0=0 0 0 0 | 0.1125=1 1 1 1 | 0.45=1 1 1 1 | 0.998=0 0 1 0
  facing: camera
  offset: 0 1.5 -2

emitter: large spark2
  shape: quad
  texture: briar_base_lensflare
  blend: additive
  order: 7805
  emitterDuration: 2
  burst: 1
  lifetime: 0.3
  linger: 10.5
  size: 8 18 0.02
  sizeCurve: 0=0 -0 0 | 0.1=0.8 -0.8 1 | 1=0 -0 0
  color: 1 1 1 1
  facing: local
  rotation: 90 0 0
  offset: -0.2 1.5 -2  # Legacy emitOffset 0 150 -200
```
