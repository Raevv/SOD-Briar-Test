# Briar_Base_<Effet>

<!-- Copier ce fichier en docs/vfx/Briar_Base_<Effet>.md, ou (mieux) générer un premier jet avec
     `dotnet run --project tools/LolVfx -- assets-source/briar/data/characters/briar/skins/skin0.py <Effet>`
     puis compléter selon ce modèle. Les fichiers qui commencent par "_" sont ignorés par le générateur.
     Méthode complète : docs/VFX_GUIDE.md (§10 = checklist). Exemples : BA_Swipe_01 (maillage), Basic_Attack_Hit_01 (quads). -->

> Fiche générée par `tools/LolVfx` depuis `skin0.py`, puis complétée à la main. **Source de vérité** :
> chaque ajustement validé est reporté ici (bloc `vfx` en bas), puis les prefabs sont régénérés.

**Statut** : 🔧 en revue Unity <!-- 🔧 en revue Unity · 🎮 en test en jeu · ✅ validé (date) -->

## Résumé

<!-- 2-4 phrases : ce qu'on doit voir (couches, couleurs, mouvement), pour quel sort / quelle animation du mod. -->

- **Quand** : <!-- moment du sort : lancement, pendant le bond, impact… + animation du mod (ex. Spell1_MidExit) -->
- **Où** : <!-- sur Briar (caster) / sur la cible (target) / au sol… ; suit-il l'entité ? -->
- **Branchement dans le mod** : <!-- ex. Play() dans Ai_Briar_Q.OnCreate ; AddNetworkedEffect(chompHitEffect, …) -->

## Émetteurs

<!-- Tableau écrit par LolVfx : un émetteur LoL = un Particle System. À garder à jour si on en ajoute/retire. -->

| # | Nom | Forme | Texture | Fusion | Particules | Vie (s) | Taille (m) | Couleur de départ |
|---|---|---|---|---|---|---|---|---|
| 1 | `<Nom>` | quad / quad étiré (vitesse) / maillage `<scb>` | `<png>` | alpha / additive | N d'un coup / N/s | 0.0 | x y | r g b a |

Durée totale estimée : **? s**.

## Conversion et approximations

<!-- Tout ce qui n'est pas une conversion directe (docs/VFX_GUIDE.md §4) :
     - chaque "# TODO" de LolVfx et la décision prise (adapté / approché / générateur étendu) ;
     - effets LoL non reproduits (erosion, textureMult, trails, ray…) et comment ils sont approchés ;
     - réglages choisis à l'œil (moment de déclenchement : le fichier d'événements d'animation n'est pas fourni). -->

## Historique des ajustements

<!-- Une ligne par retour de l'utilisateur (ses mots entre guillemets) et par changement appliqué. -->

| Date | Demande | Changement |
|---|---|---|
| AAAA-MM-JJ | Version initiale (valeurs LoL converties) | — |

## Données (lues par le générateur Unity)

<!-- Seul ce bloc est lu par Assets/Editor/BriarVfxBuild.cs. Unités Unity : mètres, secondes, degrés.
     Clé inconnue = avertissement "unknown key" au build. Lignes "#" = commentaires. -->

```vfx
# --- en-tête
effect: Briar_Base_<Effet>     # nom du prefab (= nom de la fiche)
attach: caster                 # caster = sur Briar ; target = sur la cible (centre, 0,9 m), tourné vers Briar ;
                               # targetGround = au sol sous la cible ; bone <Os> = sur un os du modèle (ex. bone R_Hand)
anims: <Animation>             # animation(s) du mod liées (ex. Attack1_AB, Spell1_MidExit) ; vide = station à part
scale: 1                       # facteur global de taille (effets validés : 1.25)
speed: 1                       # facultatif : effet joué N fois plus vite (vies, retards, durées / N ; défilement, vitesses × N)

# --- un bloc par émetteur (lignes indentées)
emitter: <Nom>
  shape: quad                  # quad | stretched | mesh <fichier .scb sans extension>
  texture: <png>               # PNG sans extension (cherché dans assets-source/)
  blend: alpha                 # alpha | additive
  order: 0                     # ordre de dessin (LoL pass) : plus grand = par-dessus
  emitterDuration: 1           # durée de l'émetteur (s)
  delay: 0                     # retard avant la 1re particule (s) (LoL timeBeforeFirstEmission)
  burst: 1                     # N particules d'un coup à t=0 (ou rate: N par seconde)
  countRandom: 0.5..1.5        # multiplicateur aléatoire du nombre
  lifetime: 0.3                # vie d'une particule (s)  ; -1 (LoL) = durée de l’émetteur (emitterDuration), ou effet permanent sans emitterDuration
  lifetimeRandom: 1..1.2       # multiplicateur aléatoire de la vie
  linger: 0.1                  # info LoL (non utilisé)
  size: 1 1 1                  # m (quad : côté ; maillage : multiplicateur)
  sizeRandom: x=0.5..1         # aléa par axe
  sizeCurve: 0=1 1 1 | 1=0 0 0 # taille sur la vie (0 -> 1), multipliée à size
  color: 1 1 1 1               # couleur de départ r g b a (0-1)
  colorRandom: a=0.7..1        # aléa (alpha)
  colorCurve: 0=1 1 1 1 | 1=1 1 1 0   # couleur sur la vie, multipliée (8 clés max)
  facing: camera               # camera | velocity (avec stretched) | local
  rotation: 0 0 0              # degrés (maillage : X Y Z ; quad : X = rotation dans le plan)
  rotationRandom: x=0..360     # aléa de rotation
  spin: 0 0 0                  # rotation (°/s)
  velocity: 0 0 0              # m/s
  velocityRandom: z=0.5..1.5   # aléa par axe
  drag: 0 0 0                  # freinage
  acceleration: 0 0 0          # info (non appliqué)
  offset: 0 0 0                # décalage de l'émetteur (m)
  spawn: sphere 0.1 radial     # sphere r | cylinder r ; "radial" = vitesse vers l'extérieur
  flipbook: 2 2 frames=3 random  # colonnes lignes, nb d'images, image de départ aléatoire (image fixe par particule)
  uvOffset: 0 -0.5             # décalage d'UV de départ (maillages)
  uvScroll: 0=0 5 | 1=0 0      # défilement d'UV (UV/s) sur la vie (maillages)
  uvScale: 1 1                 # répétition des UV (maillages)
  flipV: true                  # retournement vertical (maillages)
  wrap: clamp                  # clamp (sinon repeat)
  doubleSided: true            # visible des deux côtés
  erosion: <png> curve 0=0 | 1=1     # info LoL (dissolution non reproduite : approcher par colorCurve)
  textureMult: <png>           # 2e texture multipliée à la première (cuite au build)
  trail: ribbon                # LoL VfxPrimitiveArbitraryTrail : particules reliées en ruban (module Trails)
```
