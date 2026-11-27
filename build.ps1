[CmdletBinding()]
param(
    [switch]$SmokeTest
)

$ErrorActionPreference = "Stop"

$rootDir = $PSScriptRoot
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$fwDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$wpfDir = Join-Path $fwDir "WPF"

if (-not (Test-Path $csc)) {
    Write-Error "C# 5 compiler not found at: $csc"
    exit 1
}

$iconPath = Join-Path $rootDir "NTweaks.ico"
$outExe = Join-Path $rootDir "NTweaks.exe"

if (-not (Test-Path $iconPath)) {
    Write-Error "Icon file not found at: $iconPath"
    exit 1
}

$sources = Get-ChildItem -Path $rootDir -Filter "*.cs" -Recurse |
    Where-Object { $_.FullName -notmatch "\\tests\\" } |
    Select-Object -ExpandProperty FullName

if (-not $sources -or $sources.Count -eq 0) {
    Write-Error "No C# source files found under: $rootDir"
    exit 1
}

Write-Host "[build.ps1] Compiling NTweaks.exe from $($sources.Count) source file(s)..."
$manifestPath = Join-Path $rootDir "NTweaks.manifest"
$manifestArg = @()
if (Test-Path $manifestPath) {
    $manifestArg = @("/win32manifest:`"$manifestPath`"")
}

& $csc /nologo /optimize+ /target:winexe /win32icon:"$iconPath" /out:"$outExe" `
    $manifestArg `
    (Join-Path $wpfDir "PresentationFramework.dll" | ForEach-Object { "/r:$_" }) `
    (Join-Path $wpfDir "PresentationCore.dll" | ForEach-Object { "/r:$_" }) `
    (Join-Path $wpfDir "WindowsBase.dll" | ForEach-Object { "/r:$_" }) `
    "/r:$(Join-Path $fwDir 'System.Xaml.dll')" `
    "/r:$(Join-Path $fwDir 'System.Management.dll')" `
    "/r:$(Join-Path $fwDir 'Microsoft.CSharp.dll')" `
    $sources

if ($LASTEXITCODE -ne 0) {
    Write-Error "csc.exe failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}

Write-Host "[build.ps1] Build succeeded: $outExe"
Write-Host "[build.ps1] SHA256: $((Get-FileHash -Path $outExe -Algorithm SHA256).Hash)"

if ($SmokeTest) {
    $smokeSrc = Join-Path $rootDir "tests\SmokeTest.cs"
    if (-not (Test-Path $smokeSrc)) {
        Write-Error "SmokeTest.cs not found at: $smokeSrc"
        exit 1
    }

    $smokeExe = Join-Path $rootDir "NTweaks_SmokeTest.exe"
    try {
        Write-Host "[build.ps1] Compiling SmokeTest.cs..."
        & $csc /nologo /target:exe /out:"$smokeExe" `
            "/r:$outExe" `
            "/r:$(Join-Path $wpfDir 'PresentationFramework.dll')" `
            "/r:$(Join-Path $wpfDir 'PresentationCore.dll')" `
            "/r:$(Join-Path $wpfDir 'WindowsBase.dll')" `
            "/r:$(Join-Path $fwDir 'System.Xaml.dll')" `
            "/r:$(Join-Path $fwDir 'System.Management.dll')" `
            "/r:$(Join-Path $fwDir 'Microsoft.CSharp.dll')" `
            "$smokeSrc"

        if ($LASTEXITCODE -ne 0) {
            Write-Error "SmokeTest compilation failed with exit code $LASTEXITCODE"
            exit $LASTEXITCODE
        }

        Write-Host "[build.ps1] Running SmokeTest..."
        & $smokeExe "$rootDir"
        if ($LASTEXITCODE -ne 0) {
            Write-Error "SmokeTest failed with exit code $LASTEXITCODE"
            exit $LASTEXITCODE
        }
    }
    finally {
        if (Test-Path $smokeExe) {
            Remove-Item $smokeExe -Force -ErrorAction SilentlyContinue
        }
    }
}

exit 0
