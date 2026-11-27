# NTweaks

Utilitário nativo Windows (WPF / .NET Framework 4.x, C# 5, zero dependências externas) para detecção de hardware em tempo real (prioridade GPU dedicada vs. integrada), tweaks reversíveis (PC, Notebook, Windows 10/11 e Resfriamento), atualização autônoma de drivers, auditoria ao vivo e animações 120 FPS.

## Instalação Rápida em 1 Linha 

### PowerShell
```powershell
irm https://raw.githubusercontent.com/ItaloSSilva/NTweaks/main/install.ps1 | iex
```

### CMD (Prompt de Comando)
```cmd
powershell -NoProfile -ExecutionPolicy Bypass -Command "irm https://raw.githubusercontent.com/ItaloSSilva/NTweaks/main/install.ps1 | iex"
```

> Não precisa baixar nada antes: o comando puxa o instalador direto do GitHub, compila o `NTweaks.exe` nativamente no Windows, instala em `%LOCALAPPDATA%\NTweaks`, cria os atalhos na Área de Trabalho e Menu Iniciar, limpa os arquivos temporários e abre o aplicativo.

## Compilar e Testar Localmente

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -SmokeTest
```

## Segurança, SHA-256 & Releases

- **Verificar o download:** cada Release no GitHub traz `NTweaks.exe`, `NTweaks.ico` e `SHA256SUMS.txt`. Compare com:
  ```powershell
  (Get-FileHash .\NTweaks.exe -Algorithm SHA256).Hash
  Get-Content .\SHA256SUMS.txt
  ```
  Os valores devem ser idênticos. O instalador (`install.ps1`) tenta primeiro baixar o binário da Release e exibe o SHA-256; se não houver Release, compila a partir do código-fonte.
- **SmartScreen/Defender:** utilitários open-source sem assinatura digital e sem reputação acumulada podem acionar o SmartScreen ou heurísticas do Defender (falso positivo), especialmente por consultarem WMI e alterarem configurações do sistema. O código-fonte é público e auditável.
- **Falso positivo:** envie o hash fixo da Release à Microsoft: https://www.microsoft.com/en-us/wdsi/filesubmission

## Estrutura

- `src/AssemblyInfo.cs` — metadados do assembly (versão, empresa, copyright)
- `NTweaks.manifest` — manifesto Windows (asInvoker, Windows 10/11, DPI PerMonitorV2)
- `.github/workflows/release.yml` — build, SHA256SUMS e publicação de Release em tags `v*`

- `NTweaks.cs` — shell WPF, loop 120 FPS, mascote Luna IA e helpers de UI
- `src/Hardware.cs` — coleta WMI, GPU dedicada/integrada e VRAM 64-bit
- `src/TweaksEngine.cs` — catálogos e motor reversível de tweaks
- `src/DriversEngine.cs` — busca online e Windows Update silencioso
- `src/AuditEngine.cs` — P/Invoke, métricas ao vivo e execução segura de comandos
- `src/UI.Splash.cs`, `src/UI.Logos.cs`, `src/UI.Tabs.cs`, `src/UI.Audit.cs` — interface WPF modularizada
- `tests/SmokeTest.cs` — smoke test automatizado
