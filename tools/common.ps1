# Shared helpers for tools/*.ps1 (dot-sourced).
$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path -Parent $PSScriptRoot
$ModsSrc  = Join-Path $RepoRoot 'mods'

function Get-GameDir {
    if ($env:SOD_GAME_DIR) { return $env:SOD_GAME_DIR }
    # Keep in sync with the default in mods/Directory.Build.props
    $default = 'C:\Games\Steam\steamapps\common\Shape of Dreams'
    if (Test-Path $default) { return $default }
    throw "Jeu introuvable dans '$default' : definis la variable d'environnement SOD_GAME_DIR."
}

function Get-ModProjects([string]$Mod) {
    $all = Get-ChildItem $ModsSrc -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'about\metadata.json') }
    if ($Mod) {
        $all = $all | Where-Object Name -eq $Mod
        if (-not $all) { throw "Mod '$Mod' introuvable dans $ModsSrc" }
    }
    return $all
}

$PlayerLog = Join-Path $env:USERPROFILE 'AppData\LocalLow\Lizard Smoothie\Shape of Dreams\Player.log'
