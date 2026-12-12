@echo off
chcp 65001 >nul
title Claude Code - SOD Mod

rem Se place dans le dossier ou se trouve ce fichier .bat
cd /d "%~dp0"

rem Verifie que Claude Code est installe et accessible
where claude >nul 2>nul
if errorlevel 1 (
    echo [ERREUR] La commande "claude" est introuvable.
    echo Verifie que Claude Code est installe et present dans le PATH.
    echo.
    pause
    exit /b 1
)

rem Ouvre aussi le dossier dans VS Code (supprime la ligne suivante si tu ne veux pas)

echo Lancement de Claude Code dans : %cd%
echo.
claude

echo.
echo Claude Code s'est arrete.
pause
