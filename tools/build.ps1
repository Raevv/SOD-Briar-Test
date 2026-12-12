<#
.SYNOPSIS  Compile un mod (ou tous les mods) de mods/.
.EXAMPLE   .\tools\build.ps1                 # tous les mods, Release
.EXAMPLE   .\tools\build.ps1 -Mod HelloMod -Configuration Debug
#>
param(
    [string]$Mod,
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release'
)
. "$PSScriptRoot\common.ps1"

$failed = @()
foreach ($m in Get-ModProjects $Mod) {
    $proj = Get-ChildItem $m.FullName -Filter *.csproj | Select-Object -First 1
    if (-not $proj) { Write-Host "[$($m.Name)] pas de .csproj (mod sans code), rien a compiler" -ForegroundColor DarkGray; continue }
    Write-Host "== Build $($m.Name) ($Configuration)" -ForegroundColor Cyan
    dotnet build $proj.FullName -c $Configuration -nologo -v minimal
    if ($LASTEXITCODE -ne 0) { $failed += $m.Name }
}
if ($failed) { Write-Host "ECHEC : $($failed -join ', ')" -ForegroundColor Red; exit 1 }
Write-Host 'Build OK' -ForegroundColor Green
