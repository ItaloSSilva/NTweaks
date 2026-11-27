[CmdletBinding()]
param(
    [string]$SourceDir = "",
    [string]$RepoZipUrl = "https://github.com/ItaloSSilva/NTweaks/archive/refs/heads/main.zip",
    [string]$ReleaseExeUrl = "https://github.com/ItaloSSilva/NTweaks/releases/latest/download/NTweaks.exe",
    [string]$ReleaseIcoUrl = "https://github.com/ItaloSSilva/NTweaks/releases/latest/download/NTweaks.ico",
    [switch]$NoLaunch
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$tempRoot = $null

try {
    if ([string]::IsNullOrWhiteSpace($SourceDir) -and $PSScriptRoot) {
        if (Test-Path (Join-Path $PSScriptRoot "NTweaks.exe")) {
            $SourceDir = $PSScriptRoot
        }
    }

    # Remote / iex mode (estilo Chris Titus: irm ... | iex)
    if ([string]::IsNullOrWhiteSpace($SourceDir) -or -not (Test-Path (Join-Path $SourceDir "NTweaks.exe"))) {
        Write-Host ""
        Write-Host "  === NTweaks :: Instalacao Automatica ===" -ForegroundColor Cyan
        $tempRoot = Join-Path $env:TEMP ("NTweaks_iex_" + [Guid]::NewGuid().ToString("N"))
        New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

        # Preferred: fixed GitHub Release binary (consistent SHA-256, no local compile)
        Write-Host "  [1/3] Baixando binario oficial da ultima Release..." -ForegroundColor Gray
        $relDir = Join-Path $tempRoot "release"
        New-Item -ItemType Directory -Path $relDir -Force | Out-Null
        try {
            Invoke-WebRequest -Uri $ReleaseExeUrl -OutFile (Join-Path $relDir "NTweaks.exe") -UseBasicParsing
            Invoke-WebRequest -Uri $ReleaseIcoUrl -OutFile (Join-Path $relDir "NTweaks.ico") -UseBasicParsing
            $SourceDir = $relDir
            $exeHash = (Get-FileHash -Path (Join-Path $relDir "NTweaks.exe") -Algorithm SHA256).Hash
            Write-Host "  [OK] Release baixada. SHA256: $exeHash" -ForegroundColor Green
        } catch {
            Write-Host "  [!] Release nao encontrada; compilando a partir do codigo-fonte..." -ForegroundColor Yellow
            $SourceDir = ""
        }
    }

    if ([string]::IsNullOrWhiteSpace($SourceDir) -or -not (Test-Path (Join-Path $SourceDir "NTweaks.exe"))) {
        Write-Host "  [1/3] Baixando codigo-fonte do GitHub..." -ForegroundColor Gray
        $zipPath = Join-Path $tempRoot "repo.zip"

        Invoke-WebRequest -Uri $RepoZipUrl -OutFile $zipPath -UseBasicParsing
        Expand-Archive -Path $zipPath -DestinationPath $tempRoot -Force

        $extractedDir = Get-ChildItem -Path $tempRoot -Directory | Select-Object -First 1
        if (-not $extractedDir) {
            throw "Falha ao extrair o repositorio do GitHub."
        }

        $buildScript = Join-Path $extractedDir.FullName "build.ps1"
        if (-not (Test-Path $buildScript)) {
            throw "build.ps1 nao encontrado no repositorio."
        }

        Write-Host "  [2/3] Compilando NTweaks.exe nativamente (.NET Framework 4.x)..." -ForegroundColor Gray
        & powershell -NoProfile -ExecutionPolicy Bypass -File $buildScript
        if ($LASTEXITCODE -ne 0) {
            throw "Falha na compilacao (exit $LASTEXITCODE)."
        }

        $SourceDir = $extractedDir.FullName
    }

    $srcExe = Join-Path $SourceDir "NTweaks.exe"
    $srcIco = Join-Path $SourceDir "NTweaks.ico"

    if (-not (Test-Path $srcExe)) {
        throw "NTweaks.exe nao encontrado em: $SourceDir"
    }
    if (-not (Test-Path $srcIco)) {
        throw "NTweaks.ico nao encontrado em: $SourceDir"
    }

    Write-Host "  [3/3] Instalando em %LOCALAPPDATA%\NTweaks e criando atalhos..." -ForegroundColor Gray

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

    # Cache-busted icon copy for Windows Explorer shortcuts (prevents stale IconCache)
    $icoHash = (Get-FileHash -Path $dstIco -Algorithm SHA256).Hash.Substring(0, 8).ToLowerInvariant()
    $shortcutIco = Join-Path $installDir ("NTweaks_" + $icoHash + ".ico")
    Get-ChildItem -Path $installDir -Filter "NTweaks_*.ico" -ErrorAction SilentlyContinue | Where-Object { $_.FullName -ine $shortcutIco } | Remove-Item -Force -ErrorAction SilentlyContinue
    Copy-Item -Path $dstIco -Destination $shortcutIco -Force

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
        if (Test-Path $lnkPath) { Remove-Item -Path $lnkPath -Force -ErrorAction SilentlyContinue }
        $sc = $wsh.CreateShortcut($lnkPath)
        $sc.TargetPath = $dstExe
        $sc.WorkingDirectory = $installDir
        $sc.IconLocation = "$shortcutIco,0"
        $sc.Description = "NTweaks - Windows Performance & Hardware Utility"
        $sc.Save()
    }

    # Notify Windows Shell to refresh Desktop / Start Menu icons immediately
    try {
        Add-Type -Namespace Win32Shell -Name NativeMethods -MemberDefinition '[System.Runtime.InteropServices.DllImport("shell32.dll")] public static extern void SHChangeNotify(int wEventId, int uFlags, System.IntPtr dwItem1, System.IntPtr dwItem2);' -ErrorAction SilentlyContinue
        [Win32Shell.NativeMethods]::SHChangeNotify(0x08000000, 0x0000, [IntPtr]::Zero, [IntPtr]::Zero)
    } catch { }
    try { Start-Process -FilePath "ie4uinit.exe" -ArgumentList "-show" -WindowStyle Hidden -ErrorAction SilentlyContinue } catch { }

    Write-Host "  [OK] NTweaks instalado em: $installDir" -ForegroundColor Green
    Write-Host "  [OK] Atalhos criados na Area de Trabalho e Menu Iniciar." -ForegroundColor Green

    if (-not $NoLaunch) {
        try {
            Start-Process -FilePath $dstExe -WorkingDirectory $installDir
        }
        catch {
            Write-Host ""
            Write-Host "  [AVISO] O Windows bloqueou a abertura automatica do NTweaks.exe." -ForegroundColor Yellow
            Write-Host "  Motivo provavel: Controle Inteligente de Aplicativos (Smart App Control) do Windows 11" -ForegroundColor Gray
            Write-Host "  bloqueando executaveis open-source sem certificado pago de assinatura digital." -ForegroundColor Gray
            Write-Host "  O codigo-fonte completo e o SHA-256 oficial estao disponiveis para auditoria em:" -ForegroundColor Gray
            Write-Host "  https://github.com/ItaloSSilva/NTweaks" -ForegroundColor Cyan
            Write-Host "  Detalhe do sistema: $($_.Exception.Message)" -ForegroundColor DarkGray
            Write-Host ""
        }
    }
}
finally {
    if ($tempRoot -and (Test-Path $tempRoot)) {
        Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
    }
}
