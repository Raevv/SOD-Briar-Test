<#
.SYNOPSIS  Fin du Player.log filtree : erreurs/exceptions, chargeur de mods [DewMod], et messages de mes mods ([NomDuMod]).
.EXAMPLE   .\tools\log.ps1                  # 400 dernieres lignes, filtrees
.EXAMPLE   .\tools\log.ps1 -Follow          # suit le log en direct (Ctrl+C pour arreter)
.EXAMPLE   .\tools\log.ps1 -Lines 2000 -All # sans filtre
.EXAMPLE   .\tools\log.ps1 -Extra 'Briar'   # ajoute un motif (regex)
#>
param(
    [int]$Lines = 400,
    [switch]$Follow,
    [switch]$All,
    [string]$Extra,
    # Bruit connu du jeu, masque par defaut (passe -Noise '' pour tout voir)
    [string]$Noise = 'NavMesh|Failed to find ground position|DOTWEEN'
)
. "$PSScriptRoot\common.ps1"

if (-not (Test-Path $PlayerLog)) { throw "Player.log introuvable : $PlayerLog" }

$tags = (Get-ChildItem $ModsSrc -Directory | ForEach-Object { [regex]::Escape("[$($_.Name)]") })
$parts = @('\[DewMod\]', 'Exception', '\bError\b', 'error CS', 'NullReference', 'Failed') + $tags
if ($Extra) { $parts += $Extra }
$pattern = ($parts -join '|')

function Format-Line([string]$l) {
    if ($l -match 'Exception|\bError\b|Failed') { Write-Host $l -ForegroundColor Red }
    elseif ($l -match '\[DewMod\]') { Write-Host $l -ForegroundColor DarkCyan }
    else { Write-Host $l -ForegroundColor Green }
}

Write-Host "== $PlayerLog" -ForegroundColor Cyan
if ($Follow) {
    Get-Content $PlayerLog -Tail $Lines -Wait | Where-Object { $All -or ($_ -match $pattern -and -not ($Noise -and $_ -match $Noise)) } | ForEach-Object { Format-Line $_ }
} else {
    Get-Content $PlayerLog -Tail $Lines | Where-Object { $All -or ($_ -match $pattern -and -not ($Noise -and $_ -match $Noise)) } | ForEach-Object { Format-Line $_ }
}

