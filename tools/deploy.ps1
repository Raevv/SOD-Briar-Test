<#
.SYNOPSIS  Copie un mod compile dans <GameDir>\Mods\<Mod> : DLL du mod, about/, et assets/ + overrides/ s'ils existent.
           Ne touche a rien d'autre dans le dossier du jeu.
.EXAMPLE   .\tools\deploy.ps1 -Mod HelloMod
.EXAMPLE   .\tools\deploy.ps1 -Mod HelloMod -Build      # compile avant de deployer
#>
param(
    [Parameter(Mandatory)][string]$Mod,
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [switch]$Build
)
. "$PSScriptRoot\common.ps1"

$src = (Get-ModProjects $Mod).FullName
if ($Build) { & "$PSScriptRoot\build.ps1" -Mod $Mod -Configuration $Configuration; if ($LASTEXITCODE) { exit 1 } }

$gameMods = Join-Path (Get-GameDir) 'Mods'
if (-not (Test-Path $gameMods)) { throw "Dossier Mods du jeu introuvable : $gameMods" }
if ($Mod -in @('ModTemplate')) { throw "Refus : '$Mod' est un dossier du jeu." }
$dst = Join-Path $gameMods $Mod

# Only the DLL(s)/PDB named after the mod's own assemblies (game DLLs are never in bin/: Private=False).
$bin = Join-Path $src "bin\$Configuration"
$dlls = @()
if (Test-Path (Join-Path $src '*.csproj')) {
    $dlls = Get-ChildItem $bin -File -Include *.dll, *.pdb -Recurse -ErrorAction SilentlyContinue
    if (-not ($dlls | Where-Object Extension -eq '.dll')) { throw "Aucune DLL dans $bin : lance d'abord build.ps1 (ou -Build)." }
}

# Clean redeploy of this mod folder only.
if (Test-Path $dst) { Remove-Item $dst -Recurse -Force }
New-Item -ItemType Directory $dst | Out-Null

foreach ($d in $dlls) { Copy-Item $d.FullName $dst }
foreach ($sub in 'about', 'assets', 'overrides') {
    $p = Join-Path $src $sub
    if (Test-Path $p) { Copy-Item $p (Join-Path $dst $sub) -Recurse }
}

Write-Host "Deploye : $dst" -ForegroundColor Green
Get-ChildItem $dst -Recurse -File | ForEach-Object { '  ' + $_.FullName.Substring($dst.Length + 1) }
Write-Host "En jeu : menu Mods -> active '$Mod' (ou console -> Manage Mods). Puis : .\tools\log.ps1" -ForegroundColor Yellow
