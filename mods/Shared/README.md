# mods/Shared : code réutilisable pour les champions LoL

Pas un mod : ces fichiers sont **compilés dans chaque mod** qui les inclut (`Briar.csproj` :
`<Compile Include="..\Shared\**\*.cs" />`). Aucun mod ne dépend d'un autre, ni des mods Workshop (Yone, Ezreal, Nasus).
Espace de noms : `SodLol`.

| Fichier | Contenu |
|---|---|
| `LolSummoners.cs` | Flash / Ghost : `LolSummoners.Configure` (sur un clone du dodge du jeu), `LolFlashTrigger`, `LolGhostTrigger` (classes de base) |
| `LolStarCatalog.cs` | Les 15 étoiles objets/runes (valeurs, niveaux max, niveau requis, prix, icône, textes) |
| `LolStarLogics.cs` | L'effet de chaque étoile (serveur) |
| `LolStarRuntime.cs` | `LolStarEffect` (base des étoiles), `LolStarRuntime` (un par héros : événements, Spellblade, bonus de stats) |
| `LolStarSetup.cs` | Réglage des prefabs d'étoiles, `Dew._allStarTypes`, textes, icônes PNG, sauvegarde des niveaux achetés |

Pour un autre champion : déclarer ses propres classes (`St_<Hero>_Flash : LolFlashTrigger`,
`Se_Star_<Hero>_D_Conqueror : LolStarEffect` avec `heroType`), puis faire comme `mods/Briar/BriarLoadout.cs`.
