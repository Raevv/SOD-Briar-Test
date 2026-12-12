<#
.SYNOPSIS  Construit l'asset bundle de Briar avec Unity 6000.0.77f1 (même version que le jeu), sans ouvrir l'éditeur.
           Résultat : mods/Briar/assets/briar.bundle (puis .\tools\deploy.ps1 -Mod Briar pour l'installer).
.NOTES     L'éditeur Unity ne doit pas avoir le projet unity/BriarAssets ouvert pendant ce build.
#>
param(
    [string]$UnityExe = 'C:\Program Files\Unity\Hub\Editor\6000.0.77f1\Editor\Unity.exe'
)
. "$PSScriptRoot\common.ps1"

$project = Join-Path $RepoRoot 'unity\BriarAssets'
$logFile = Join-Path $project 'Logs\build-assets.log'
if (-not (Test-Path $UnityExe)) { throw "Unity introuvable : $UnityExe (installe 6000.0.77f1 via Unity Hub)" }

Write-Host "== Build des assets Briar (Unity batchmode, peut prendre quelques minutes)" -ForegroundColor Cyan
$p = Start-Process -FilePath $UnityExe -PassThru -Wait -NoNewWindow -ArgumentList @(
    '-batchmode', '-quit', '-nographics',
    '-projectPath', "`"$project`"",
    '-executeMethod', 'BriarBuild.BuildAll',
    '-logFile', "`"$logFile`""
)
Get-Content $logFile | Where-Object { $_ -match '\[BriarBuild\]|error CS|Exception|Error building' } | ForEach-Object { Write-Host $_ }
if ($p.ExitCode -ne 0) { Write-Host "ECHEC (code $($p.ExitCode)), log complet : $logFile" -ForegroundColor Red; exit 1 }
Write-Host 'Assets OK' -ForegroundColor Green
