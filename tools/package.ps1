<#
.SYNOPSIS  Zips an installed mod (<Game>\Mods\<Mod>) to give it to a co-op friend: dist\<Mod>-<modVer>-<date>.zip.
           Both players must use the same files (same Briar.dll = same build id, checked in game by BriarNet).
.NOTES     dist/ is git-ignored: the zip contains LoL assets (bundles), never commit or publish it.
           The friend unzips it into <their game>\Mods\ (folder <Mod>), then enables the mod in the Mods menu.
#>
param([string]$Mod = 'Briar')
. "$PSScriptRoot\common.ps1"

$src = Join-Path (Get-GameDir) "Mods\$Mod"
if (-not (Test-Path $src)) { throw "Not installed: $src (run tools\deploy.ps1 -Mod $Mod -Build first)" }
$meta = Get-Content (Join-Path $src 'about\metadata.json') -Raw | ConvertFrom-Json
$dist = Join-Path $RepoRoot 'dist'
New-Item -ItemType Directory -Force $dist | Out-Null
$zip = Join-Path $dist ("{0}-{1}-{2}.zip" -f $Mod, $meta.modVer, (Get-Date -Format 'yyyyMMdd-HHmm'))
$tmp = Join-Path $env:TEMP ("pkg_" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force (Join-Path $tmp $Mod) | Out-Null
Get-ChildItem $src -Exclude '*.pdb', '*.log' | Copy-Item -Destination (Join-Path $tmp $Mod) -Recurse
Compress-Archive -Path (Join-Path $tmp $Mod) -DestinationPath $zip -Force
Remove-Item $tmp -Recurse -Force
Write-Host "Package: $zip" -ForegroundColor Green
Write-Host "Your friend: unzip into <game>\Mods\ (gives Mods\$Mod), then enable '$($meta.name)' in the Mods menu."
