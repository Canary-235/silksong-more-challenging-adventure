param(
    [string]$GameDir = $env:SILKSONG_DIR,
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($GameDir)) {
    $GameDir = "E:\SteamLibrary\steamapps\common\Hollow Knight Silksong"
}

$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $csc)) {
    throw "csc.exe was not found. Install .NET Framework build tools or adjust build.ps1."
}

$managed = Join-Path $GameDir "Hollow Knight Silksong_Data\Managed"
$bepInExCore = Join-Path $GameDir "BepInEx\core"
$source = Join-Path $PSScriptRoot "src\CodexEnemyEnhancer.cs"
$dist = Join-Path $PSScriptRoot "dist"
$out = Join-Path $dist "CodexEnemyEnhancer.dll"

New-Item -ItemType Directory -Force -Path $dist | Out-Null

$references = @(
    "/reference:$(Join-Path $managed 'netstandard.dll')",
    "/reference:$(Join-Path $bepInExCore 'BepInEx.dll')",
    "/reference:$(Join-Path $bepInExCore '0Harmony.dll')",
    "/reference:$(Join-Path $managed 'Assembly-CSharp.dll')",
    "/reference:$(Join-Path $managed 'UnityEngine.dll')",
    "/reference:$(Join-Path $managed 'UnityEngine.CoreModule.dll')"
)

$args = @(
    "/nologo",
    "/target:library",
    "/optimize+",
    "/out:$out"
) + $references + @($source)

& $csc @args
Write-Host "Built $out"
