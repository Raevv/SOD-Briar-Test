# Fiches VFX de Briar

Une fiche par effet : c'est la **source de vérité**. Le générateur Unity (`unity/BriarAssets/Assets/Editor/BriarVfxBuild.cs`)
lit uniquement le bloc ```` ```vfx ```` de chaque fiche, jamais les fichiers LoL. Chaque retour validé en revue est reporté
dans la fiche (bloc de données + ligne dans « Historique des ajustements »), puis les prefabs sont régénérés.

Première version des fiches : `dotnet run --project tools/LolVfx -- assets-source/briar/data/characters/briar/skins/skin0.py <Effet>...`
(n'écrase jamais une fiche existante sans `--force`). Contexte technique : [../VFX_GUIDE.md](../VFX_GUIDE.md).

## Effets (auto-attaques, skin de base)

| Fiche | Quand | Où | Statut |
|---|---|---|---|
| [BA_Swipe_01](Briar_Base_BA_Swipe_01.md) … [06](Briar_Base_BA_Swipe_06.md) | coup normal (variantes 1 à 6) | Briar | à revoir dans Unity |
| [BA_Swipe_Crit_01](Briar_Base_BA_Swipe_Crit_01.md) | coup critique | Briar | à revoir dans Unity |
| [Basic_Attack_Hit_01](Briar_Base_Basic_Attack_Hit_01.md) | impact normal | cible | à revoir dans Unity |
| [Crit_Attack_Hit_01](Briar_Base_Crit_Attack_Hit_01.md) | impact critique | cible | à revoir dans Unity |

Hors périmètre pour l'instant : les 8 effets de frénésie (`BA_Frenzy_*`), liés au W.

## Format du bloc `vfx` (unités Unity : mètres, secondes, degrés)

En-tête : `effect` (nom du prefab), `attach` (`caster` = sur Briar, `target` = sur la cible), `scale` (facteur global de taille).
Puis un bloc `emitter: <nom>` par émetteur (= un Particle System) :

| Clé | Sens |
|---|---|
| `shape` | `quad` (carré face caméra), `stretched` (étiré selon la vitesse), `mesh <fichier .scb>` |
| `texture`, `blend` | PNG (sans extension) ; `alpha` ou `additive` |
| `order` | ordre de dessin (plus grand = dessiné par-dessus) |
| `emitterDuration`, `burst` / `rate`, `countRandom` | durée de l'émetteur ; nombre de particules d'un coup / par seconde ; multiplicateur aléatoire |
| `lifetime`, `lifetimeRandom`, `linger` | vie d'une particule (s) ; multiplicateur aléatoire ; temps de maintien LoL (info) |
| `size`, `sizeRandom`, `sizeCurve` | taille (m ; multiplicateur pour un maillage) ; aléa par axe ; courbe `t=x y z` sur la vie (0 → 1) |
| `color`, `colorRandom`, `colorCurve` | couleur de départ `r g b a` ; aléa ; courbe `t=r g b a` multipliée à la couleur de départ |
| `facing`, `rotation`, `rotationRandom`, `spin` | `camera` / `velocity` / `local` ; rotation de départ (°) ; aléa ; rotation (°/s) |
| `velocity`, `velocityRandom`, `drag`, `acceleration`, `offset`, `spawn` | vitesse (m/s), freinage, accélération, décalage, forme d'émission (`sphere r [radial]`, `cylinder r [radial]`) |
| `flipbook` | `colonnes lignes frames=n [random]` |
| `uvOffset`, `uvScroll`, `uvScale`, `flipV`, `wrap` | décalage d'UV de départ, défilement (courbe `t=u v`, en UV/s), répétition, retournement, `clamp` |
| `doubleSided` | visible des deux côtés |
| `erosion`, `textureMult` | effets LoL non gérés tels quels : approchés (voir chaque fiche) |
