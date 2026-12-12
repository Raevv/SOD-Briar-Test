# SOD-Briar-Test

Projet de mod pour **Shape of Dreams** (Lizard Smoothie) : ajouter **Briar** comme nouveau Traveler jouable.

> **Fan project non officiel, non affiliÃ© Ã  Riot Games ni Ã  Lizard Smoothie.**
> League of Legends et Briar sont des marques de Riot Games, Inc. Shape of Dreams appartient Ã  Lizard Smoothie.
> Ce dÃ©pÃ´t ne contient aucun fichier du jeu, aucun code dÃ©compilÃ© et aucun asset de Riot ou d'autres mods.

## Ã‰tat
- Setup, mod de test `HelloMod` et scripts build/deploy/log : prÃªts.
- Guide technique : [`docs/HERO_MOD_GUIDE.md`](docs/HERO_MOD_GUIDE.md).
- Briar : pas encore commencÃ© (voir la feuille de route, Â§6 du guide).

## DÃ©marrage rapide (Windows, .NET 10)
```powershell
.\tools\deploy.ps1 -Mod HelloMod -Build
.\tools\log.ps1
```
Chemin du jeu : `mods/Directory.Build.props`, ou la variable d'environnement `SOD_GAME_DIR`.
Instructions dÃ©taillÃ©es : [`CLAUDE.md`](CLAUDE.md).
