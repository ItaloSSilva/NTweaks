# NTweaks

Utilitário nativo Windows (WPF / .NET Framework 4.x, C# 5, zero dependências externas) para detecção de hardware em tempo real (prioridade GPU dedicada vs. integrada), tweaks reversíveis (PC, Notebook, Windows 10/11 e Resfriamento), atualização autônoma de drivers, auditoria ao vivo e animações 120 FPS.

## Instalação Rápida em 1 Linha (estilo Chris Titus)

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

## Estrutura

- `NTweaks.cs` — shell WPF, loop 120 FPS, mascote Luna IA e helpers de UI
- `src/Hardware.cs` — coleta WMI, GPU dedicada/integrada e VRAM 64-bit
- `src/TweaksEngine.cs` — catálogos e motor reversível de tweaks
- `src/DriversEngine.cs` — busca online e Windows Update silencioso
- `src/AuditEngine.cs` — P/Invoke, métricas ao vivo e execução segura de comandos
- `src/UI.Splash.cs`, `src/UI.Logos.cs`, `src/UI.Tabs.cs`, `src/UI.Audit.cs` — interface WPF modularizada
- `tests/SmokeTest.cs` — smoke test automatizado
