# Rapport : R de Briar, Certain Death (travail autonome du 2026-12-14)

**Branche du R** : `feature/briar-r`. Elle part de `main` 602a4d0, qui contient bien le W. L'arbre était propre, **aucun stash**. Elle est poussée et n'a jamais été fusionnée dans `main`.
**Branche actuelle du dépôt** : `test/briar-e-r`, une branche **locale, non poussée** : `feature/briar-r` + merge de `feature/briar-e`.
**Déployé** dans `<Jeu>\Mods\Briar` : **E + R ensemble**, compilés depuis `test/briar-e-r` avec les trois bundles reconstruits (modèle, VFX, sons).
**Test de chargement** : réussi au premier cycle.
- Menu principal atteint en 35 s.
- 0 exception et 0 erreur dans `Player.log`, hormis le bruit connu des étoiles au démarrage.
- Lignes vues : `R settings: …`, `St_Briar_R ready: icon=Briar_Icon_briarr`, `Hero_Briar registered (… 42 resources …)`, `VFX bundle loaded: 51 prefabs`, `SFX bundle loaded: 59 clips`.
- Le jeu a été lancé par `steam://rungameid/2444750`, puis j'ai fermé uniquement son processus.

## 1. Ce qui a été fait

| Partie | État | Détail |
|---|---|---|
| Mécaniques (serveur) | ✅ compilé et chargé ; ⚠️ pas testé en partie | Le sort se déroule en sept temps, tous côté serveur (détail plus bas). |
| Placement | ✅ | Emplacement **R** du héros (`HeroSkill.loadoutR`), à la place des R de Vesper. Si l'enregistrement échoue, Briar garde le R de Vesper (erreur dans le log). |
| Interactions | ✅ (code) | Détail plus bas. |
| Réglages | ✅ | Toutes les valeurs sont dans `BriarRSettings` : menu Mods → Briar → engrenage, sections « Certain Death », « Hématomanie » et « Recharge du R », fichier `QuickSave/Mods/<id>/BriarModBehaviour.certainDeath.json`. Elles sont envoyées aux clients par `BriarNet`. |
| Co-op | ⚠️ codé, non testé | Logique serveur. État par SyncVar du jeu (`currentConfigIndex`). Projectile et marque : objets réseau du jeu. Animations : RPC du jeu. Effets serveur : `BriarFxMessage`. Effets liés aux clips : joués sur chaque machine. |
| Animations | ✅ dans le bundle ; ⚠️ non vues en jeu | Les cinq clips sont dans `briar.bundle`. Détail plus bas. |
| Icône | ✅ | `briarr.dds`, déjà dans le bundle par `BuildIcons`. Log : `icon=Briar_Icon_briarr`. |
| Tooltip | ✅ (code) | Anglais, même format que Q/W/E : mots-clés en jaune, valeurs dynamiques `St_Briar_R::rDamage/rLifeSteal/rMoveSpeed` avec icônes de stats. Un texte par état : prêt, en route, Hématomanie. |
| VFX | ✅ générés et contrôlés sur captures ; ⚠️ revue Unity et jeu à faire | Détail plus bas. |
| SFX | ✅ convertis et vérifiés ; ⚠️ non entendus | 14 groupes `r_*`. Les 14 fichiers sont présents, non vides, et ont les durées de la table (1,4 s à 4,8 s). Bundle de 59 clips. Table : `docs/sfx/briar_sound_map.md`. |
| Commandes | ✅ | `briar_r_test [monstre]` remet le R prêt et fait apparaître 3 cibles à 6, 15 et 30 m devant toi. `briar_r_reset`, `briar_r_fx` (tous les effets et sons, sans dégâts), `briar_r` (état). |
| Build | ✅ | `dotnet build` : 0 erreur, aucun nouvel avertissement (les 2 avertissements `FindObjectsOfType` existaient déjà). Bundles reconstruits : `build-assets`, `build-vfx`, `build-sfx`. |
| Docs | ✅ | Ajouts dans : `docs/spells/briar_r_lol.md` (valeurs LoL), les fiches et `docs/vfx/README.md`, `docs/sfx/briar_sound_map.md`, `docs/VFX_GUIDE.md` §11 (pièges), `docs/HERO_MOD_GUIDE.md` (§6 étape 13 et §8.3 bis), `CLAUDE.md`. |

**Déroulé du sort** :
1. Coût : 5 % des PV actuels.
2. Temps de lancement de 1 s, insensible aux contrôles.
3. Coup de pied : un projectile de 120 m × 3,2 m part à 20 m/s et **s'arrête au premier ennemi touché**.
4. La cible touchée reçoit la marque (effet d'état visible par tous).
5. Transformation de 1,25 s : contrôles purgés, Briar insensible aux contrôles.
6. **Bond automatique** vers la proie, qui la suit si elle bouge et accélère de 25 à 50 m/s. Il atterrit à 1 m de la proie et passe au-dessus du terrain s'il n'y a pas de chemin. Si la proie meurt pendant le bond, Briar bondit quand même jusqu'à sa dernière position.
7. Explosion à l'arrivée : 150 (+100 par niveau) + 130 % de la puissance en dégâts magiques, à la proie et aux ennemis dans 5,75 m. Les autres ennemis sont « apeurés » 1,5 s (recul de 2,5 m et ralentis de 35 %). Puis **Hématomanie**.

**Si le projectile ne touche rien** : effet `R_Mis_Expire` en fin de course, pas de bond, le R redevient prêt (sa recharge tourne déjà).

**Hématomanie** :
- Tous les effets de Blood Frenzy : vitesse d'attaque, vitesse de déplacement, dégâts des attaques, zone autour de la cible, attaques forcées, entrées bloquées.
- En plus : vol de vie de 10 % (+5 par niveau), vitesse de déplacement +10 % (+10 par niveau), armure égale à 20 % de l'attaque.
- La proie est attaquée en priorité à toute distance. Sinon, Briar attaque l'ennemi le plus proche dans 100 m.
- Elle se termine quand la proie meurt, quand Briar meurt, ou quand le E est lancé.

**Interactions** :
- **Passif** : l'explosion pose un saignement (dégâts de compétence). Le vol de vie est amplifié par le passif, qui augmente tous les soins.
- **W lancé pendant l'Hématomanie** : comme dans LoL, pas de bonus en plus, l'Hématomanie n'est pas remplacée, mais Snack Attack devient disponible. Tout s'arrête avec l'Hématomanie, puis la recharge du W démarre.
- **Hématomanie pendant Blood Frenzy** : elle remplace la frénésie du W.
- **E** : le lancer met fin à l'Hématomanie et retire la marque.
- **Q** : ne change pas la priorité de cible.
- **Recharge** : 120 s (-20 par niveau, au minimum 80 s), démarrée au lancement.

**Animations** :
- `spell4_cast_in` : temps de lancement, joué sur 1 s.
- `Spell4_Cast_torun0` : coup de pied et retour à la course.
- `Spell4_Transform` : transformation, jouée sur 1,25 s.
- `spell4_dash_enter` : bond, en boucle jusqu'à l'arrivée.
- `spell4_dash_exit` : arrivée.
- Pendant l'Hématomanie : mêmes animations que la frénésie du W (course `Run_Frenzya`, attaques `Attack*_Frenzy`, maillage « frénésie »). LoL utilise les mêmes.

**VFX** :
- 17 fiches `docs/vfx/Briar_Base_R_*.md`.
- Stations de la scène de prévisualisation : `Spell4_Cast`, `R_Missile`, `R_Hit`, `Spell4_Transform`, `Spell4_Dash`, `R_Land`, `R_Mark`, `R_Mis_Expire`. Captures dans `docs/vfx/previews/FX_*`.
- Corrigé après lecture des captures :
  - 10 émetteurs de distorsion retirés (ils faisaient de grands carrés blancs) ;
  - fond de fusion au sol retiré ;
  - explosion à l'échelle 0,6 (elle couvrait l'écran) ;
  - décalques et anneaux du lancement abaissés : ils formaient une plaque au-dessus de la tête.
- La frénésie réutilise les effets validés du W (dagues, traînées, impacts, onde au sol).

## 2. Réutilisations demandées

**Sort de Shell** : c'est le Q *Death Mark* (`St_Q_DeathMark`).
- Dans le jeu : il tire `Ai_Q_DeathMark_Projectile` (perçant), la dernière cible touchée reçoit `Se_Q_DeathMark_Marked`, et **relancer** le sort téléporte Shell à la cible.
- Ce que j'en ai gardé :
  - le déclencheur, cloné en `St_Briar_R` ;
  - le projectile, cloné en `Ai_Briar_R_Missile` (même classe `StandardProjectile`) : détection d'impact côté serveur, objet réseau du jeu ;
  - l'effet de marque répliqué, cloné en `Se_Briar_R_Mark`.
- Ce qui change : **il n'y a pas de relance**. À l'impact, `Ai_Briar_R` lance tout seul la suite.
- Pour le déplacement, j'ai pris le modèle du Q de Mist (`Ai_Q_Fleche_Dash`, « canal puis bond vers la cible ») plutôt que la téléportation de Shell. Raison : LoL fait un **bond** qui suit la cible, pas une téléportation. Seul le repli suit la recette de Shell : bond en ligne droite au-dessus du terrain (`DispByDestination`).

**Frénésie du W** : elle n'est pas dupliquée. `BriarW` a maintenant `StartFrenzy(hero, FrenzySource, cible)`.
- Le W y passe avec ses réglages d'avant : 5 s, rayon 10 m, fin sans cible, recharge à la fin.
- Le R y passe avec les siens.
- Ce qui ne change pas pour le W : valeurs, recharge, Snack Attack, animations, sons, effets.
- Petits changements internes : la cible est cherchée avec un rayon passé en paramètre, et les essences reçoivent les coups via « la compétence de la frénésie » (c'est-à-dire le W pour le W).
- **Non testé en partie** : c'est le premier point à vérifier ce soir (checklist ci-dessous).

## 3. Décisions prises à ta place

1. **Projectile** :
   - « premier champion touché » devient « premier ennemi touché » (il n'y a pas de champions dans le jeu) ;
   - portée gardée à 120 m (12 000 unités LoL ÷ 100), sans collision avec le décor ;
   - l'indicateur de visée n'affiche que 20 m (réglable), pour ne pas couvrir l'écran.
2. **Temps de lancement de 1 s** : il passe par le canal natif du déclencheur, avec `unstoppableWhileCasting`.
   - Dans LoL, ce temps n'est pas interrompu par les contrôles, mais Briar peut les subir.
   - Ici elle y est insensible, ce qui donne le même résultat : le sort part toujours.
3. **« Peur »** : elle n'existe pas dans le jeu. L'ennemi est forcé de reculer de 2,5 m sur 1,5 s : il ne peut ni attaquer ni lancer de sort pendant ce temps, et il est ralenti de 35 %. Les ennemis insensibles aux contrôles (boss) ne l'ont pas.
4. **Résistance magique** : le jeu n'en a pas. On ne garde que l'armure (20 % de l'attaque).
5. **Niveau des effets de Blood Frenzy pendant l'Hématomanie** :
   - si Briar a le souvenir W, on prend le niveau du W ;
   - sinon, celui du R (réglage `frenzyLevelFromW`).
   - LoL n'a pas ce cas : le W y existe toujours.
6. **Sécurité** (pas dans LoL), réglables :
   - l'Hématomanie s'arrête après 10 s sans coup porté (une proie inaccessible bloquerait les commandes du joueur pour toujours) ;
   - le bond dure 4 s au plus.
7. **Niveaux** : les valeurs LoL par rang (1 à 3) deviennent des valeurs par niveau du sort. Elles continuent de monter au-delà, comme pour Q et W. Seule la recharge s'arrête à 80 s.
8. **Sons** :
   - à l'impact du projectile : `r_hit_other` + `r_victim` pour tout le monde, car les cibles sont des monstres (`r_hit_self` est la version entendue par la victime dans LoL) ;
   - `RSelf_oml2` placé au départ du bond (son nom n'indique pas son moment) ;
   - au début et à la fin de l'Hématomanie, les sons des chaînes de la frénésie du W sont joués en plus des sons `r_buff_*`.
9. **VFX** :
   - `R_Berserk_Target_Detailed` est écarté : c'est la variante haute qualité de `R_Berserk_Target` ;
   - les effets placés sur des os inconnus du modèle (gemme, réacteurs, yeux) sont posés sur la racine de Briar, avec les décalages de LoL ;
   - `R_warning` et `R_Global_Warning` sont joués sur la proie à l'impact.
10. **assetIds** : `0x42524990` à `0x42524993`, après ceux du E (`0x4252498x`).

## 4. Différences avec LoL et limites connues

- **Rien n'a été testé en partie** : seul le chargement est vérifié. Les points les plus incertains :
  - le déclenchement du canal de 1 s et de ses animations par le système du jeu ;
  - la vitesse du bond, modifiée pendant le déplacement (`DispByTarget.speed`) ;
  - la position et la taille des effets sur un vrai monstre ;
  - le W pendant l'Hématomanie.
- Pas de vision révélée sur la proie : le jeu a un `RevealEffect`, non branché. Pas d'interruption des canalisations de la cible.
- Le lien visuel de Death Mark entre Shell et la cible est désactivé : LoL n'en a pas.
- Tooltip en anglais seulement, comme les autres sorts.
- Les tableaux « Émetteurs » des fiches peuvent lister des émetteurs retirés : seul le bloc `vfx` est lu par le générateur.

## 5. Ce que tu dois tester ce soir

Ouvre la console avec la touche `` ` `` (Developer Mode). Ensuite, lis le log avec `.\tools\log.cmd -Extra "R |R:|Hematomania|frenzy|E |FX |SFX"`.

**E (Chilling Scream)** : suis la §5 de `docs/reports/briar_e_REPORT.md`, en résumé :
1. Achète et équipe l'étoile Flexible « Chilling Scream Starter » (ou `briar_stars_unlock`), puis lance une partie avec Briar. Le E doit être dans l'emplacement E.
2. `briar_e_fx` : effets et sons du E.
3. `briar_e_test`, puis : une relance rapide, une charge complète contre la cible près du mur, une charge pendant que tu prends des dégâts.
4. W puis E : la frénésie s'arrête (`W frenzy end (chilling scream)` dans le log).

**R (Certain Death)** :
1. Lobby : le R de Briar a l'icône de Briar R et un tooltip « Certain Death » avec ses valeurs.
2. `briar_r_fx` : tous les effets et sons du R devant toi, sans dégâts (coup de pied, impact, transformation, bond, explosion, marque). Note ce qui est mal placé, trop grand ou trop long.
3. `briar_r_test` : 3 Mon_RedGiant à 6, 15 et 30 m. Lance R vers celle à 6 m. Vérifie dans l'ordre :
   - animation de 1 s, puis coup de pied et projectile ;
   - impact : marque sur la cible ;
   - transformation, puis bond ;
   - explosion avec dégâts ; le géant voisin recule ;
   - frénésie (course de frénésie, dagues, attaques forcées).
   - Log attendu : `R missile hit`, `R lands`, `Hematomania frenzy start`.
4. Pendant l'Hématomanie : Briar ne lâche pas la proie, même si un autre ennemi est plus près. Tes PV remontent à chaque coup (vol de vie). `briar_r` affiche l'armure et la vitesse.
5. Tue la proie : l'Hématomanie s'arrête (`mark gone`) et le son de fin joue.
6. `briar_r_reset`, puis R vers le vide : le projectile se brise en fin de course, pas de bond (`R missile: nothing hit`).
7. Avec W (`briar_w_give`) :
   - R, puis W pendant l'Hématomanie : Snack Attack est disponible, l'Hématomanie continue ;
   - W, puis R : l'Hématomanie remplace la frénésie du W.
8. Avec E : R, puis E pendant l'Hématomanie. L'Hématomanie s'arrête et la marque disparaît.
9. Non-régression : W seul (frénésie de 5 s, Snack, fin sans cible), Q, attaques, passif (saignement sur l'explosion).
10. Co-op si possible : l'ami doit avoir la même DLL (`tools\package.cmd`).

Les réglages du R sont dans le menu Mods → Briar → engrenage.

## 6. Revenir en arrière

**Revenir au E seul** :

```powershell
git checkout feature/briar-e
```

Puis reconstruire et redéployer :

```powershell
.\tools\build-assets.cmd; .\tools\build-vfx.cmd; .\tools\build-sfx.cmd; .\tools\deploy.cmd -Mod Briar -Build
```

**Revenir à `main`** : même chose avec `git checkout main`.

**Supprimer la branche de test** (locale, jamais poussée) :

```powershell
git checkout feature/briar-r; git branch -D test/briar-e-r
```

**Supprimer la branche du R** :

```powershell
git push origin --delete feature/briar-r
```

**Si seul le R pose problème en jeu** : le reste de Briar fonctionne même s'il est absent. Si son enregistrement échoue, Briar garde le R de Vesper (`R Certain Death registration failed` dans le log). Le réglage « Fin sans coup porté » arrête une Hématomanie bloquée.

## 7. Outils

Rien n'a été installé. J'ai utilisé .NET 10, Unity 6000.0.77f1 (batchmode, Unity Hub ouvert), `perl` de Git Bash pour éditer les fiches et lire les `.wav`, et le navigateur intégré pour le wiki LoL.
