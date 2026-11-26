# NTweaks

Utilitário nativo Windows (WPF / .NET Framework 4.x, C# 5, zero dependências externas) para detecção de hardware em tempo real (prioridade GPU dedicada vs. integrada), tweaks reversíveis (PC, Notebook, Windows 10/11 e Resfriamento), atualização autônoma de drivers, auditoria ao vivo e animações 120 FPS.

## Compilar e Testar

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -SmokeTest
```

## Instalar localmente

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\install.ps1
```

## Estrutura

- `NTweaks.cs` — shell WPF, loop 120 FPS, mascote Luna IA e helpers de UI
- `src/Hardware.cs` — coleta WMI, GPU dedicada/integrada e VRAM 64-bit
- `src/TweaksEngine.cs` — catálogos e motor reversível de tweaks
- `src/DriversEngine.cs` — busca online e Windows Update silencioso
- `src/AuditEngine.cs` — P/Invoke, métricas ao vivo e execução segura de comandos
- `src/UI.Splash.cs`, `src/UI.Logos.cs`, `src/UI.Tabs.cs`, `src/UI.Audit.cs` — interface WPF modularizada
- `tests/SmokeTest.cs` — smoke test automatizado
