[CmdletBinding()]
param(
    [string]$SourceDir = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($SourceDir)) {
    if ($PSScriptRoot) {
        $SourceDir = $PSScriptRoot
    } else {
        $SourceDir = (Get-Location).Path
    }
}

$srcExe = Join-Path $SourceDir "NTweaks.exe"
$srcIco = Join-Path $SourceDir "NTweaks.ico"

if (-not (Test-Path $srcExe)) {
    Write-Error "NTweaks.exe not found in: $SourceDir"
    exit 1
}
if (-not (Test-Path $srcIco)) {
    Write-Error "NTweaks.ico not found in: $SourceDir"
    exit 1
}

$installDir = Join-Path $env:LOCALAPPDATA "NTweaks"
if (-not (Test-Path $installDir)) {
    New-Item -ItemType Directory -Path $installDir -Force | Out-Null
}

# Stop any running NTweaks.exe from the target directory before overwriting
Get-Process -Name "NTweaks" -ErrorAction SilentlyContinue | ForEach-Object {
    try {
        if ($_.Path -and ($_.Path -ieq (Join-Path $installDir "NTweaks.exe"))) {
            Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
        }
    } catch { }
}
Start-Sleep -Milliseconds 300

$dstExe = Join-Path $installDir "NTweaks.exe"
$dstIco = Join-Path $installDir "NTweaks.ico"

Copy-Item -Path $srcExe -Destination $dstExe -Force
Copy-Item -Path $srcIco -Destination $dstIco -Force

# Create Desktop and Start Menu shortcuts via WScript.Shell
$wsh = New-Object -ComObject WScript.Shell

$desktopDir = [Environment]::GetFolderPath("Desktop")
$startMenuDir = Join-Path ([Environment]::GetFolderPath("Programs")) "NTweaks"
if (-not (Test-Path $startMenuDir)) {
    New-Item -ItemType Directory -Path $startMenuDir -Force | Out-Null
}

$shortcutTargets = @(
    (Join-Path $desktopDir "NTweaks.lnk"),
    (Join-Path $startMenuDir "NTweaks.lnk")
)

foreach ($lnkPath in $shortcutTargets) {
    $sc = $wsh.CreateShortcut($lnkPath)
    $sc.TargetPath = $dstExe
    $sc.WorkingDirectory = $installDir
    $sc.IconLocation = "$dstIco,0"
    $sc.Description = "NTweaks - Windows Performance & Hardware Utility"
    $sc.Save()
}

Write-Host "[install.ps1] Installed NTweaks to: $installDir"
Write-Host "[install.ps1] Shortcuts created on Desktop and Start Menu."
exit 0
