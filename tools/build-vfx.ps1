<#
.SYNOPSIS  Génère les VFX de Briar à partir des fiches docs/vfx/*.md (Unity 6000.0.77f1 en batchmode) :
           prefabs (Assets/Briar/VFX/Prefabs), scène VFX_Preview.unity et captures docs/vfx/previews/*.png.
.NOTES     Le projet unity/BriarAssets ne doit PAS être ouvert dans l'éditeur pendant ce script.
           Pas de -nographics : les captures ont besoin du GPU.
#>
param(
    [string]$UnityExe = 'C:\Program Files\Unity\Hub\Editor\6000.0.77f1\Editor\Unity.exe'
)
. "$PSScriptRoot\common.ps1"

$project = Join-Path $RepoRoot 'unity\BriarAssets'
$logFile = Join-Path $project 'Logs\build-vfx.log'
if (-not (Test-Path $UnityExe)) { throw "Unity introuvable : $UnityExe (installe 6000.0.77f1 via Unity Hub)" }
if (Test-Path (Join-Path $project 'Temp\UnityLockfile')) {
    $locked = $false
    try { [IO.File]::Open((Join-Path $project 'Temp\UnityLockfile'), 'Open', 'ReadWrite', 'None').Close() } catch { $locked = $true }
    if ($locked) { throw "Le projet unity/BriarAssets est ouvert dans Unity : ferme l'éditeur puis relance." }
}

Write-Host "== Génération des VFX Briar (Unity batchmode, 1 à 3 minutes)" -ForegroundColor Cyan
$p = Start-Process -FilePath $UnityExe -PassThru -Wait -NoNewWindow -ArgumentList @(
    '-batchmode',
    '-projectPath', "`"$project`"",
    '-executeMethod', 'BriarVfxBuild.BatchGenerate',
    '-logFile', "`"$logFile`""
)
Get-Content $logFile | Where-Object { $_ -match '\[BriarVfx\]|error CS|Exception' } | ForEach-Object { Write-Host $_ }
if ($p.ExitCode -ne 0) { Write-Host "ECHEC (code $($p.ExitCode)), log complet : $logFile" -ForegroundColor Red; exit 1 }
Write-Host 'VFX OK' -ForegroundColor Green
