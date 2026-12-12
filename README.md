# SOD-Briard-Test

Projet de mod pour **Shape of Dreams** (Lizard Smoothie) : ajouter **Briar** comme nouveau Traveler jouable.

> **Fan project non officiel, non affilié à Riot Games ni à Lizard Smoothie.**
> League of Legends et Briar sont des marques de Riot Games, Inc. Shape of Dreams appartient à Lizard Smoothie.
> Ce dépôt ne contient aucun fichier du jeu, aucun code décompilé et aucun asset de Riot ou d'autres mods.

## État
- Setup, mod de test `HelloMod` et scripts build/deploy/log : prêts.
- Guide technique : [`docs/HERO_MOD_GUIDE.md`](docs/HERO_MOD_GUIDE.md).
- Briar : pas encore commencé (voir la feuille de route, §6 du guide).

## Démarrage rapide (Windows, .NET 10)
```powershell
.\tools\deploy.ps1 -Mod HelloMod -Build
.\tools\log.ps1
```
Chemin du jeu : `mods/Directory.Build.props`, ou la variable d'environnement `SOD_GAME_DIR`.
Instructions détaillées : [`CLAUDE.md`](CLAUDE.md).
