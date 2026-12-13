<#
.SYNOPSIS  Construit les sons de Briar (Unity 6000.0.77f1 en batchmode) : docs/sfx/briar_sfx_clips.txt
           -> Assets/LoL/Sounds (copie des .wav de assets-source/sfx/sounds) -> mods/Briar/assets/briar_sfx.bundle.
.NOTES     Le projet unity/BriarAssets ne doit PAS être ouvert dans l'éditeur. Ensuite : deploy -Mod Briar.
#>
param(
    [string]$UnityExe = 'C:\Program Files\Unity\Hub\Editor\6000.0.77f1\Editor\Unity.exe'
)
. "$PSScriptRoot\common.ps1"

$project = Join-Path $RepoRoot 'unity\BriarAssets'
$logFile = Join-Path $project 'Logs\build-sfx.log'
if (-not (Test-Path $UnityExe)) { throw "Unity introuvable : $UnityExe (installe 6000.0.77f1 via Unity Hub)" }
if (Test-Path (Join-Path $project 'Temp\UnityLockfile')) {
    $locked = $false
    try { [IO.File]::Open((Join-Path $project 'Temp\UnityLockfile'), 'Open', 'ReadWrite', 'None').Close() } catch { $locked = $true }
    if ($locked) { throw "Le projet unity/BriarAssets est ouvert dans Unity : ferme l'éditeur puis relance." }
}

Write-Host "== Sons de Briar (Unity batchmode, ~1 minute)" -ForegroundColor Cyan
$p = Start-Process -FilePath $UnityExe -PassThru -Wait -NoNewWindow -ArgumentList @(
    '-batchmode', '-nographics',
    '-projectPath', "`"$project`"",
    '-executeMethod', 'BriarSfxBuild.BatchBuild',
    '-logFile', "`"$logFile`""
)
Get-Content $logFile | Where-Object { $_ -match '\[BriarSfx\]|error CS|Exception' } | ForEach-Object { Write-Host $_ }
if ($p.ExitCode -ne 0) { Write-Host "ECHEC (code $($p.ExitCode)), log complet : $logFile" -ForegroundColor Red; exit 1 }
Write-Host 'SFX OK' -ForegroundColor Green
