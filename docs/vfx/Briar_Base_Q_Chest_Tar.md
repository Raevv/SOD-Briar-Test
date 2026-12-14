# Briar_Base_Q_Chest_Tar

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : ✅ validé dans Unity et en jeu (2026-12-14)

## Résumé

Flash rouge bref sur le torse de la cible au moment de l'impact du Q.

- **Quand** : impact du Q (`Ai_Briar_Q.OnFinish`).
- **Où** : sur la cible (`target`, 0,9 m).
- **Branchement dans le mod** : joué par le serveur avec `Briar_Base_Q_Tar` (remplace `chompHitEffect`).

## Émetteurs

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `bright_flash` | quad | `briar_base_commonflare` | additive | 2 d'un coup | 0.2 | 0.6 0.6 | 0.9379 0.5037 0.5272 1 |
| 2 | `bright_flash1` | quad | `briar_base_e_tar_alpha1` | alpha | 1 d'un coup | 0.1 | 2.4 2.4 | 0.62 0.05 0.05 1 |

Durée totale estimée : **0.2 s**.

## Conversion et approximations

- Conversion directe, sans approximation.

## Historique des ajustements

| Date | Demande | Changement |
|---|---|---|
| 2026-12-14 | Version initiale (valeurs LoL converties) | attache, `scale: 1.25`, TODO traités (voir ci-dessus) |
| 2026-12-14 | « Validé » (Unity), « ça fonctionne » (jeu, solo) | branché : `BriarQFx` (lancement `Ai_Briar_Q.OnCreate`, impact `OnFinish`, envoyé par l'hôte) ; statut ✅ |

## Données (lues par le générateur Unity)

```vfx
effect: Briar_Base_Q_Chest_Tar
attach: target
anims: Spell1_MidExit
scale: 1.25

emitter: bright_flash
  shape: quad
  texture: briar_base_commonflare
  blend: additive
  order: 805
  emitterDuration: 1
  burst: 2
  lifetime: 0.2
  size: 0.6 0.6 0.6
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.9379 0.5037 0.5272 1
  facing: camera

emitter: bright_flash1
  shape: quad
  texture: briar_base_e_tar_alpha1
  blend: alpha
  order: 801
  emitterDuration: 1
  burst: 1
  lifetime: 0.1
  size: 2.4 2.4 0
  sizeCurve: 0=0 0 0 | 0.2=1 1 1 | 1=0 0 0
  color: 0.62 0.05 0.05 1
  facing: camera
  rotation: -90 0 0
  rotationRandom: x=0..360
```
