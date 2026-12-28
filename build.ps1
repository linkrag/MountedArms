# Builds the mod DLLs with the .NET SDK (10+) for both game versions:
#   RimWorld 1.6 (net472)  -> Bin/1.6/Assemblies, Bin/1.6/CE/Assemblies
#   RimWorld 1.7 (net10.0) -> Bin/1.7/Assemblies, Bin/1.7/CE/Assemblies
# Then tools/deploy.ps1 mirrors the public part (About, LoadFolders.xml, 1.6, Bin) into the game's Mods folder
# (skipped with -Out or -NoDeploy). This folder (_dev/src) is the source; Mods/<mod> is only the shipped copy.
# Close the game first (it locks the DLLs). -Out <folder>: build there instead of Bin/ (just to check the compile).
# CE per version: 1.6 = _dev/_refs/CombatExtended_1.6, 1.7 = the Workshop one (-CE17 <CombatExtended.dll> to override).
# -Workshop <folder>: Steam workshop content folder of RimWorld (294100), for Harmony and CE.
# usage: powershell -File build.ps1 [-Version all|1.6|1.7] [-Out <folder>] [-NoDeploy] [-CE17 <dll>]
#        [-Workshop <folder>]
param(
    [ValidateSet("all", "1.6", "1.7")][string]$Version = "all",
    [string]$Out = "",
    [switch]$NoDeploy,
    [string]$CE17 = "",
    [string]$Workshop = "F:\Steam\steamapps\workshop\content\294100"
)
$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$frameworks = @{ "1.6" = "net472"; "1.7" = "net10.0" }
$versions = if ($Version -eq "all") { @("1.6", "1.7") } else { @($Version) }
# MSBuild would resolve a relative path against each project folder
if ($Out) { $Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out) }
$props = @("-p:Workshop=$Workshop")
if ($Out) { $props += "-p:ModBin=$Out" }
if ($CE17) { $props += "-p:CombatExtended17=$CE17" }
foreach ($v in $versions) {
    # MountedArmsCE builds MountedArmsFx through its ProjectReference
    foreach ($p in @("Source\MountedArms.csproj", "SourceCE\MountedArmsCE.csproj")) {
        & dotnet build "$root\$p" -c Release -f $frameworks[$v] --nologo -v minimal @props
        if ($LASTEXITCODE -ne 0) { throw "dotnet build failed: $p ($v)" }
    }
}
$bin = (Get-Item $(if ($Out) { $Out } else { "$root\Bin" })).FullName
Get-ChildItem $bin -Recurse -Filter *.dll | ForEach-Object {
    "{0}  {1}" -f (Get-FileHash $_.FullName -Algorithm MD5).Hash, $_.FullName.Substring($bin.Length).TrimStart([char]'\')
}
if (-not $Out -and -not $NoDeploy) {
    & powershell -NoProfile -ExecutionPolicy Bypass -File "$root\tools\deploy.ps1"
    if ($LASTEXITCODE -ne 0) { throw "deploy failed ($LASTEXITCODE)" }
}
