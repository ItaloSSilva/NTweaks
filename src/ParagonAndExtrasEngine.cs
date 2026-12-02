using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Threading;
using Microsoft.Win32;

namespace LunarHubApp
{
    public class BatteryHealthInfo
    {
        public bool HasBattery { get; set; }
        public string Name { get; set; }
        public string StatusText { get; set; }
        public int ChargePercent { get; set; }
        public bool IsCharging { get; set; }
        public long DesignCapacityMwh { get; set; }
        public long FullChargeCapacityMwh { get; set; }
        public int HealthPercent { get; set; }
        public int WearPercent { get; set; }
        public int CycleCount { get; set; }
        public double PowerRateWatts { get; set; }
        public double VoltageV { get; set; }
        public string Note { get; set; }

        public BatteryHealthInfo()
        {
            Name = "";
            StatusText = "Sem bateria (Desktop)";
            ChargePercent = -1;
            DesignCapacityMwh = -1;
            FullChargeCapacityMwh = -1;
            HealthPercent = -1;
            WearPercent = -1;
            CycleCount = -1;
            PowerRateWatts = -1;
            VoltageV = -1;
            Note = "";
        }
    }

    public class GameProfileItem
    {
        public string Name { get; set; }
        public string ProcessName { get; set; }
        public string Category { get; set; }
        public bool Enabled { get; set; }

        public GameProfileItem(string name, string proc, string cat, bool enabled)
        {
            Name = name;
            ProcessName = proc;
            Category = cat;
            Enabled = enabled;
        }
    }

    public class NetworkJitterResult
    {
        public string TargetLabel { get; set; }
        public string Host { get; set; }
        public int Sent { get; set; }
        public int Received { get; set; }
        public double AvgMs { get; set; }
        public long MinMs { get; set; }
        public long MaxMs { get; set; }
        public double JitterMs { get; set; }
        public double PacketLossPct { get; set; }
        public string Diagnosis { get; set; }
        public string Severity { get; set; } // "OK", "Alerta", "Crítico"
    }

    public class TweakHistoryEntry
    {
        public string Timestamp { get; set; }
        public string TweakId { get; set; }
        public string Title { get; set; }
        public bool Enabled { get; set; }
    }

    public class BloatwareAppItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string AppxPattern { get; set; }
        public string WingetId { get; set; }
        public string Description { get; set; }
        public bool IsInstalled { get; set; }

        public BloatwareAppItem(string id, string name, string appx, string winget, string desc)
        {
            Id = id;
            Name = name;
            AppxPattern = appx;
            WingetId = winget;
            Description = desc;
        }
    }

    public class ReleaseUpdateInfo
    {
        public bool UpdateAvailable { get; set; }
        public string LatestTag { get; set; }
        public string ReleaseUrl { get; set; }
    }

    public class ParagonTipItem
    {
        public string Tag { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string WhatIs { get; set; }
        public string HowTo { get; set; }
        public string LiveStatus { get; set; }

        public ParagonTipItem(string tag, string title, string summary, string whatIs, string howTo, string liveStatus)
        {
            Tag = tag;
            Title = title;
            Summary = summary;
            WhatIs = whatIs;
            HowTo = howTo;
            LiveStatus = liveStatus;
        }
    }

    public partial class LunarWindow
    {
        private const string CurrentAppVersion = "2.2.0";

        // Auto-Overdrive Game Monitor state
        private DispatcherTimer gameAutoMonitorTimer;
        private bool isGameAutoOverdriveEnabled = false;
        private bool isGameBoostCurrentlyActive = false;
        private string activeBoostedGameName = "";
        private string activeBoostedGameProc = "";
        private List<GameProfileItem> gameProfiles = new List<GameProfileItem>();
        private BatteryHealthInfo cachedBatteryHealth;

        // ==========================================
        // 1. BATTERY HEALTH ENGINE (NOTEBOOKS)
        // ==========================================
        private BatteryHealthInfo CollectBatteryHealth()
        {
            BatteryHealthInfo info = new BatteryHealthInfo();
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, EstimatedChargeRemaining, BatteryStatus, DesignVoltage FROM Win32_Battery"))
                {
                    foreach (ManagementObject o in s.Get())
                    {
                        info.HasBattery = true;
                        info.Name = (o["Name"] ?? "Bateria Interna").ToString().Trim();
                        info.ChargePercent = SafeToInt(o["EstimatedChargeRemaining"], -1);
                        int bStatus = SafeToInt(o["BatteryStatus"], 0);
                        info.IsCharging = (bStatus == 2 || bStatus == 6 || bStatus == 7 || bStatus == 8 || bStatus == 9);
                        long mv = SafeToLong(o["DesignVoltage"], -1);
                        if (mv > 0) info.VoltageV = Math.Round(mv / 1000.0, 2);
                        break;
                    }
                }

                if (!info.HasBattery)
                {
                    info.StatusText = "Desktop (Sem bateria)";
                    return info;
                }

                ManagementScope wmiScope = new ManagementScope(@"\\.\root\wmi");
                wmiScope.Connect();

                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(wmiScope, new ObjectQuery("SELECT DesignedCapacity FROM BatteryStaticData")))
                    {
                        foreach (ManagementObject o in s.Get())
                        {
                            long cap = SafeToLong(o["DesignedCapacity"], -1);
                            if (cap > 0) { info.DesignCapacityMwh = cap; break; }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("BatteryStaticData: " + ex.Message); }

                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(wmiScope, new ObjectQuery("SELECT FullChargedCapacity FROM BatteryFullChargedCapacity")))
                    {
                        foreach (ManagementObject o in s.Get())
                        {
                            long cap = SafeToLong(o["FullChargedCapacity"], -1);
                            if (cap > 0) { info.FullChargeCapacityMwh = cap; break; }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("BatteryFullChargedCapacity: " + ex.Message); }

                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(wmiScope, new ObjectQuery("SELECT CycleCount FROM BatteryCycleCount")))
                    {
                        foreach (ManagementObject o in s.Get())
                        {
                            int cyc = SafeToInt(o["CycleCount"], -1);
                            if (cyc >= 0) { info.CycleCount = cyc; break; }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("BatteryCycleCount: " + ex.Message); }

                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(wmiScope, new ObjectQuery("SELECT DischargeRate, ChargeRate, Voltage, Charging FROM BatteryStatus")))
                    {
                        foreach (ManagementObject o in s.Get())
                        {
                            long dRate = SafeToLong(o["DischargeRate"], 0);
                            long cRate = SafeToLong(o["ChargeRate"], 0);
                            long rateMw = cRate > 0 ? cRate : dRate;
                            if (rateMw > 0 && rateMw < 500000)
                                info.PowerRateWatts = Math.Round(rateMw / 1000.0, 1);
                            long mv = SafeToLong(o["Voltage"], -1);
                            if (mv > 0 && mv < 100000)
                                info.VoltageV = Math.Round(mv / 1000.0, 2);
                            if (o["Charging"] != null)
                                info.IsCharging = Convert.ToBoolean(o["Charging"]);
                            break;
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("BatteryStatus: " + ex.Message); }

                if (info.DesignCapacityMwh > 0 && info.FullChargeCapacityMwh > 0)
                {
                    int pct = (int)Math.Round((info.FullChargeCapacityMwh * 100.0) / info.DesignCapacityMwh);
                    info.HealthPercent = Math.Max(0, Math.Min(100, pct));
                    info.WearPercent = Math.Max(0, 100 - info.HealthPercent);
                    info.StatusText = info.HealthPercent >= 80 ? "Saudável" : (info.HealthPercent >= 55 ? "Alerta" : "Crítico");
                }
                else
                {
                    info.StatusText = info.IsCharging ? "Carregando" : "Na Bateria";
                    info.Note = "Controlador ACPI não expôs capacidade de fábrica (mWh).";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CollectBatteryHealth: " + ex.Message);
            }
            return info;
        }

        // ==========================================
        // 2. AUTO-OVERDRIVE GAME PROFILES (PARAGON)
        // ==========================================
        private void EnsureDefaultGameProfiles()
        {
            if (gameProfiles.Count > 0) return;
            gameProfiles.Add(new GameProfileItem("VALORANT", "VALORANT-Win64-Shipping", "FPS Competitivo", true));
            gameProfiles.Add(new GameProfileItem("Counter-Strike 2", "cs2", "FPS Competitivo", true));
            gameProfiles.Add(new GameProfileItem("Fortnite", "FortniteClient-Win64-Shipping", "Battle Royale", true));
            gameProfiles.Add(new GameProfileItem("Call of Duty / Warzone", "cod", "Battle Royale", true));
            gameProfiles.Add(new GameProfileItem("Apex Legends", "r5apex", "Battle Royale", true));
            gameProfiles.Add(new GameProfileItem("Roblox", "RobloxPlayerBeta", "Sandbox", false));
            gameProfiles.Add(new GameProfileItem("GTA V / FiveM", "GTA5", "Mundo Aberto", false));
            gameProfiles.Add(new GameProfileItem("League of Legends", "League of Legends", "MOBA", true));
        }

        private void SetGameAutoOverdriveMonitoring(bool enable)
        {
            isGameAutoOverdriveEnabled = enable;
            if (enable)
            {
                if (gameAutoMonitorTimer == null)
                {
                    gameAutoMonitorTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
                    gameAutoMonitorTimer.Tick += async (s, e) => await TickGameAutoOverdriveAsync();
                }
                gameAutoMonitorTimer.Start();
                ShowToast("Auto-Overdrive por Jogo ATIVADO! Monitorando jogos em segundo plano.");
            }
            else
            {
                if (gameAutoMonitorTimer != null) gameAutoMonitorTimer.Stop();
                if (isGameBoostCurrentlyActive)
                {
                    var _rev = RevertGameBoostAsync();
                }
                ShowToast("Auto-Overdrive por Jogo desativado.");
            }
        }

        private async Task TickGameAutoOverdriveAsync()
        {
            if (!isGameAutoOverdriveEnabled) return;

            var enabledProcs = gameProfiles.Where(g => g.Enabled && !string.IsNullOrWhiteSpace(g.ProcessName)).ToList();
            if (enabledProcs.Count == 0) return;

            var found = await Task.Run(() =>
            {
                Process[] procs = Process.GetProcesses();
                string matchedName = null;
                string matchedProc = null;
                int matchedPid = -1;
                try
                {
                    for (int i = 0; i < procs.Length; i++)
                    {
                        try
                        {
                            string pName = procs[i].ProcessName;
                            for (int j = 0; j < enabledProcs.Count; j++)
                            {
                                if (pName.Equals(enabledProcs[j].ProcessName, StringComparison.OrdinalIgnoreCase))
                                {
                                    matchedName = enabledProcs[j].Name;
                                    matchedProc = pName;
                                    matchedPid = procs[i].Id;
                                    break;
                                }
                            }
                        }
                        catch (Exception pex) { Debug.WriteLine("TickGameAutoOverdrive.Proc: " + pex.Message); }
                        finally { procs[i].Dispose(); }
                        if (matchedPid > 0)
                        {
                            for (int k = i + 1; k < procs.Length; k++) { procs[k].Dispose(); }
                            break;
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("TickGameAutoOverdrive: " + ex.Message); }
                return Tuple.Create(matchedName, matchedProc, matchedPid);
            });

            if (found.Item3 > 0 && !isGameBoostCurrentlyActive)
            {
                isGameBoostCurrentlyActive = true;
                activeBoostedGameName = found.Item1;
                activeBoostedGameProc = found.Item2;
                int pid = found.Item3;

                await Task.Run(() =>
                {
                    try
                    {
                        using (Process gp = Process.GetProcessById(pid))
                        {
                            gp.PriorityClass = ProcessPriorityClass.High;
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("SetGamePriority: " + ex.Message); }

                    RunHiddenCmd("net stop WSearch /y && net stop Spooler /y && net stop SysMain /y");
                    try
                    {
                        foreach (Process p in Process.GetProcesses())
                        {
                            try { if (p.Id != pid) EmptyWorkingSet(p.Handle); }
                            catch (Exception ex) { Debug.WriteLine("GameBoost.EmptyWS: " + ex.Message); }
                            finally { p.Dispose(); }
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("GameBoost.Trim: " + ex.Message); }
                });

                UpdateGameAutoOverdriveUiStatus();
                ShowToast("Auto-Overdrive ATIVO para " + activeBoostedGameName + " (Prioridade Alta + Serviços pausados)!");
            }
            else if (found.Item3 <= 0 && isGameBoostCurrentlyActive)
            {
                await RevertGameBoostAsync();
            }
        }

        private async Task RevertGameBoostAsync()
        {
            string prevGame = activeBoostedGameName;
            isGameBoostCurrentlyActive = false;
            activeBoostedGameName = "";
            activeBoostedGameProc = "";

            await Task.Run(() =>
            {
                RunHiddenCmd("net start WSearch && net start Spooler && net start SysMain");
            });

            UpdateGameAutoOverdriveUiStatus();
            if (!string.IsNullOrEmpty(prevGame))
            {
                ShowToast(prevGame + " fechado — Windows restaurado automaticamente!");
            }
        }

        private bool ApplyPerGameWindowsOptimization(string exeFullPath)
        {
            if (string.IsNullOrWhiteSpace(exeFullPath)) return false;
            try
            {
                // High Performance GPU preference (Windows Graphics Settings = 2)
                Registry.SetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\DirectX\UserGpuPreferences",
                    exeFullPath,
                    "GpuPreference=2;",
                    RegistryValueKind.String);
                // Disable Fullscreen Optimizations (Paragon competitive standard)
                Registry.SetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers",
                    exeFullPath,
                    "~ DISABLEDXMAXIMIZEDWINDOWEDMODE",
                    RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ApplyPerGameWindowsOptimization: " + ex.Message);
                return false;
            }
        }

        // ==========================================
        // 3. NETWORK JITTER & PACKET LOSS MONITOR
        // ==========================================
        private async Task<NetworkJitterResult> RunNetworkJitterTestAsync(string host, string label)
        {
            return await Task.Run(() =>
            {
                NetworkJitterResult res = new NetworkJitterResult
                {
                    Host = host,
                    TargetLabel = label,
                    Sent = 10,
                    Received = 0,
                    MinMs = -1,
                    MaxMs = -1,
                    AvgMs = -1,
                    JitterMs = -1,
                    PacketLossPct = 100.0,
                    Severity = "Crítico",
                    Diagnosis = "Sem resposta ICMP do servidor selecionado."
                };

                List<long> rtts = new List<long>();
                try
                {
                    using (Ping p = new Ping())
                    {
                        for (int i = 0; i < res.Sent; i++)
                        {
                            try
                            {
                                PingReply rep = p.Send(host, 1000);
                                if (rep != null && rep.Status == IPStatus.Success)
                                {
                                    rtts.Add(Math.Max(1, rep.RoundtripTime));
                                }
                            }
                            catch (Exception pex) { Debug.WriteLine("JitterPing: " + pex.Message); }
                            System.Threading.Thread.Sleep(80);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("RunNetworkJitterTestAsync: " + ex.Message);
                }

                res.Received = rtts.Count;
                res.PacketLossPct = Math.Round(((res.Sent - res.Received) * 100.0) / res.Sent, 1);

                if (rtts.Count > 0)
                {
                    res.MinMs = rtts.Min();
                    res.MaxMs = rtts.Max();
                    res.AvgMs = Math.Round(rtts.Average(), 1);

                    if (rtts.Count >= 2)
                    {
                        double sumDiff = 0;
                        for (int i = 1; i < rtts.Count; i++)
                        {
                            sumDiff += Math.Abs(rtts[i] - rtts[i - 1]);
                        }
                        res.JitterMs = Math.Round(sumDiff / (rtts.Count - 1), 1);
                    }
                    else
                    {
                        res.JitterMs = 0;
                    }

                    if (res.PacketLossPct > 0)
                    {
                        res.Severity = "Crítico";
                        res.Diagnosis = "Perda de pacotes detectada (" + res.PacketLossPct + "%) — verifique cabo Ethernet, Wi-Fi ou rota do provedor.";
                    }
                    else if (res.JitterMs >= 8.0 || res.AvgMs >= 70.0)
                    {
                        res.Severity = "Alerta";
                        res.Diagnosis = "Oscilação (Jitter) elevada — típico de Wi-Fi congestionado ou bufferbloat no roteador.";
                    }
                    else
                    {
                        res.Severity = "OK";
                        res.Diagnosis = "Conexão estável e limpa para jogos competitivos (0% de perda e jitter baixo).";
                    }
                }

                return res;
            });
        }

        // ==========================================
        // 4. CHANGE HISTORY & 1-CLICK REVERSION
        // ==========================================
        private static string GetHistoryFilePath()
        {
            string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NTweaks");
            try { Directory.CreateDirectory(dir); }
            catch (Exception ex) { Debug.WriteLine("GetHistoryFilePath: " + ex.Message); }
            return System.IO.Path.Combine(dir, "history.log");
        }

        private void RecordTweakChange(string tweakId, bool enabled)
        {
            try
            {
                string title = ResolveTweakTitleById(tweakId);
                string line = string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2}\t{3}",
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    tweakId,
                    title.Replace("\t", " "),
                    enabled ? "1" : "0");
                File.AppendAllLines(GetHistoryFilePath(), new string[] { line }, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RecordTweakChange: " + ex.Message);
            }
        }

        private string ResolveTweakTitleById(string tweakId)
        {
            HardwareSnapshot s = currentSnap ?? new HardwareSnapshot();
            List<TweakDefinition> all = new List<TweakDefinition>();
            all.AddRange(GetDesktopTweaks());
            all.AddRange(GetNotebookTweaks());
            all.AddRange(GetWindowsChrisTitusTweaks(s));
            all.AddRange(GetCoolingThermalTweaks(s));
            foreach (TweakDefinition td in all)
            {
                if (string.Equals(td.Id, tweakId, StringComparison.OrdinalIgnoreCase))
                    return td.Title;
            }
            return tweakId;
        }

        private List<TweakHistoryEntry> LoadTweakHistory()
        {
            List<TweakHistoryEntry> list = new List<TweakHistoryEntry>();
            try
            {
                string path = GetHistoryFilePath();
                if (!File.Exists(path)) return list;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = lines.Length - 1; i >= 0 && list.Count < 80; i--)
                {
                    string[] parts = lines[i].Split('\t');
                    if (parts.Length >= 4)
                    {
                        list.Add(new TweakHistoryEntry
                        {
                            Timestamp = parts[0],
                            TweakId = parts[1],
                            Title = parts[2],
                            Enabled = parts[3] == "1"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("LoadTweakHistory: " + ex.Message);
            }
            return list;
        }

        private async Task<int> RestoreAllWindowsDefaultsAsync()
        {
            int revertedCount = await Task.Run(() =>
            {
                int count = 0;
                Dictionary<string, bool> states = DetectAllSystemTweakStates();
                foreach (KeyValuePair<string, bool> kv in states)
                {
                    if (kv.Value)
                    {
                        ApplyTweakInSystem(kv.Key, false);
                        count++;
                    }
                }
                return count;
            });

            await RefreshLiveSystemStatesAsync(false);
            return revertedCount;
        }

        // ==========================================
        // 5. VISUAL BLOATWARE & APPX MANAGER
        // ==========================================
        private List<BloatwareAppItem> GetBloatwareCatalog()
        {
            return new List<BloatwareAppItem>
            {
                new BloatwareAppItem("clipchamp", "Microsoft Clipchamp", "*Clipchamp*", "Clipchamp.Clipchamp", "Editor de vídeo pré-instalado."),
                new BloatwareAppItem("bingnews", "Microsoft News / Bing", "*BingNews*", "9WZDNCRFHVFW", "Notícias em segundo plano."),
                new BloatwareAppItem("bingweather", "MSN Clima", "*BingWeather*", "9WZDNCRFJ3Q2", "Previsão do tempo e widgets."),
                new BloatwareAppItem("feedback", "Hub de Feedback", "*WindowsFeedbackHub*", "9NBLGGH4R32N", "Coleta de relatórios da Microsoft."),
                new BloatwareAppItem("solitaire", "Microsoft Solitaire", "*SolitaireCollection*", "9WZDNCRFHWD2", "Jogos casuais com anúncios."),
                new BloatwareAppItem("teams", "Microsoft Teams (Chat)", "*MSTeams*", "Microsoft.Teams", "Cliente de chat pré-carregado."),
                new BloatwareAppItem("copilot", "Microsoft Copilot", "*Copilot*", "9NHT9RB2F4HD", "Assistente IA integrado."),
                new BloatwareAppItem("cortana", "Cortana", "*549981C3F5F10*", "9NFFX4SZZ23L", "Assistente de voz legado."),
                new BloatwareAppItem("gethelp", "Obter Ajuda (Get Help)", "*GetHelp*", "9PKDZBMV1H3T", "Suporte pré-instalado."),
                new BloatwareAppItem("quickassist", "Assistência Rápida", "*QuickAssist*", "9P7BP5VNWKX5", "Acesso remoto da Microsoft."),
                new BloatwareAppItem("devhome", "Dev Home", "*Windows.DevHome*", "Microsoft.DevHome", "Painel de desenvolvimento em background."),
                new BloatwareAppItem("xboxbar", "Xbox Game Bar (Overlay)", "*XboxGamingOverlay*", "9NZKPSTSNW4P", "Overlay de captura que consome FPS.")
            };
        }

        private async Task<List<BloatwareAppItem>> ScanInstalledBloatwareAppsAsync()
        {
            return await Task.Run(() =>
            {
                List<BloatwareAppItem> catalog = GetBloatwareCatalog();
                string installedNames = "";
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("powershell.exe", "-NoProfile -Command \"(Get-AppxPackage).Name -join '|'\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardOutput = true
                    };
                    using (Process p = Process.Start(psi))
                    {
                        if (p != null)
                        {
                            installedNames = p.StandardOutput.ReadToEnd();
                            p.WaitForExit(15000);
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("ScanInstalledBloatwareAppsAsync: " + ex.Message); }

                string upper = (installedNames ?? "").ToUpperInvariant();
                foreach (BloatwareAppItem app in catalog)
                {
                    string needle = app.AppxPattern.Replace("*", "").ToUpperInvariant();
                    app.IsInstalled = !string.IsNullOrEmpty(needle) && upper.Contains(needle);
                }
                return catalog;
            });
        }

        private async Task<int> RemoveBloatwareAppAsync(BloatwareAppItem app)
        {
            return await Task.Run(() =>
            {
                string safePat = SanitizeCmdArg(app.AppxPattern);
                return RunHiddenCmdExitCode("powershell.exe",
                    "-NoProfile -Command \"Get-AppxPackage '" + safePat + "' | Remove-AppxPackage -ErrorAction SilentlyContinue\"",
                    60000);
            });
        }

        private async Task<int> ReinstallBloatwareAppAsync(BloatwareAppItem app)
        {
            return await Task.Run(() =>
            {
                string safeId = SanitizeCmdArg(app.WingetId);
                return RunHiddenCmdExitCode("winget.exe",
                    "install --id " + safeId + " --silent --accept-package-agreements --accept-source-agreements",
                    120000);
            });
        }

        // ==========================================
        // 6. AUTO-UPDATER VIA GITHUB RELEASES
        // ==========================================
        private async Task<ReleaseUpdateInfo> CheckGitHubLatestReleaseAsync()
        {
            return await Task.Run(() =>
            {
                ReleaseUpdateInfo info = new ReleaseUpdateInfo { UpdateAvailable = false, LatestTag = "", ReleaseUrl = "https://github.com/ItaloSSilva/NTweaks/releases" };
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/ItaloSSilva/NTweaks/releases/latest");
                    req.UserAgent = "NTweaks/" + CurrentAppVersion;
                    req.Timeout = 5000;
                    req.ReadWriteTimeout = 5000;
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                    {
                        string json = sr.ReadToEnd();
                        Match mTag = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
                        Match mUrl = Regex.Match(json, "\"html_url\"\\s*:\\s*\"([^\"]+)\"");
                        if (mTag.Success)
                        {
                            info.LatestTag = mTag.Groups[1].Value.Trim();
                            if (mUrl.Success) info.ReleaseUrl = mUrl.Groups[1].Value.Trim();
                            string cleanLatest = info.LatestTag.TrimStart('v', 'V');
                            Version vLatest, vCurrent;
                            if (Version.TryParse(cleanLatest, out vLatest) && Version.TryParse(CurrentAppVersion, out vCurrent))
                            {
                                info.UpdateAvailable = vLatest > vCurrent;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("CheckGitHubLatestReleaseAsync: " + ex.Message);
                }
                return info;
            });
        }

        // ==========================================
        // 7. EXPORTABLE FULL DIAGNOSTIC REPORT
        // ==========================================
        private string BuildFullDiagnosticReportText()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== NTweaks v" + CurrentAppVersion + " · Relatório do Sistema ===");
            if (currentSnap != null)
            {
                sb.AppendLine("Equipamento: " + currentSnap.GetCleanModel() + (currentSnap.IsNotebook ? " (Notebook)" : " (Desktop)"));
                sb.AppendLine("Sistema:     " + currentSnap.GetWindowsLabel());
                sb.AppendLine("CPU:         " + currentSnap.CpuName + " (" + currentSnap.CpuCores + "C/" + currentSnap.CpuThreads + "T)");
                sb.AppendLine("GPU:         " + currentSnap.GpuName + (currentSnap.GpuVramGB > 0 ? (" (" + currentSnap.GpuVramGB.ToString("0.#") + " GB VRAM)") : ""));
                sb.AppendLine("RAM:         " + currentSnap.RamTotalGB.ToString("0.#") + " GB" + (currentSnap.RamSpeedMHz > 0 ? (" @ " + currentSnap.RamSpeedMHz + " MHz") : ""));
                sb.AppendLine("Placa-Mãe:   " + currentSnap.BoardName);
            }
            if (cachedSmartDisks != null && cachedSmartDisks.Count > 0)
            {
                sb.AppendLine("");
                sb.AppendLine("--- Armazenamento (S.M.A.R.T.) ---");
                foreach (SmartDiskInfo d in cachedSmartDisks)
                {
                    string h = d.HealthPercent >= 0 ? (d.HealthPercent + "%") : d.HealthStatus;
                    string t = d.TemperatureC >= 0 ? (d.TemperatureC + " °C") : "N/A";
                    sb.AppendLine(string.Format("- {0} ({1}, {2:0} GB): {3} | Temp: {4} | Horas: {5}",
                        d.Model, d.MediaType, d.SizeGB, h, t, d.PowerOnHours >= 0 ? d.PowerOnHours.ToString() : "N/A"));
                }
            }
            if (cachedBatteryHealth != null && cachedBatteryHealth.HasBattery)
            {
                sb.AppendLine("");
                sb.AppendLine("--- Bateria ---");
                sb.AppendLine(string.Format("- Saúde: {0} | Desgaste: {1} | Ciclos: {2}",
                    cachedBatteryHealth.HealthPercent >= 0 ? (cachedBatteryHealth.HealthPercent + "%") : cachedBatteryHealth.StatusText,
                    cachedBatteryHealth.WearPercent >= 0 ? (cachedBatteryHealth.WearPercent + "%") : "N/A",
                    cachedBatteryHealth.CycleCount >= 0 ? cachedBatteryHealth.CycleCount.ToString() : "N/A"));
            }
            sb.AppendLine("GitHub: https://github.com/ItaloSSilva/NTweaks");
            return sb.ToString();
        }

        // ==========================================
        // 8. PARAGON EXTRAS (APEX POWER PLAN, SFC/DISM, BIOS/GPU GUIDE)
        // ==========================================
        private async Task<bool> UnlockAndActivateApexPowerPlanAsync()
        {
            return await Task.Run(() =>
            {
                // Duplicate Windows built-in Ultimate Performance scheme and activate it
                RunHiddenCmdExitCode("powercfg.exe", "-duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61", 20000);
                int r1 = RunHiddenCmdExitCode("powercfg.exe", "/setactive e9a42b02-d5df-448d-aa00-03f14749eb61", 20000);
                if (r1 != 0)
                {
                    r1 = RunHiddenCmdExitCode("powercfg.exe", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", 20000);
                }
                // Disable USB Selective Suspend & PCIe ASPM on AC for zero input micro-stutter
                RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0", 15000);
                RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 0", 15000);
                RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 15000);
                return r1 == 0;
            });
        }

        private async Task<string> RunSystemIntegrityCheckAsync()
        {
            return await Task.Run(() =>
            {
                int dism = RunHiddenCmdExitCode("DISM.exe", "/Online /Cleanup-Image /RestoreHealth", 300000);
                int sfc = RunHiddenCmdExitCode("sfc.exe", "/scannow", 300000);
                if (dism == 0 && sfc == 0)
                    return "Integridade do Windows verificada e reparada (DISM + SFC OK).";
                return string.Format("Verificação finalizada (DISM={0}, SFC={1}). Execute como Administrador se falhou.", dism, sfc);
            });
        }

        private List<ParagonTipItem> GetParagonBiosAndExtrasTips()
        {
            int ramMhz = (currentSnap != null) ? currentSnap.RamSpeedMHz : 0;
            string ramStatus = ramMhz > 0
                ? (ramMhz <= 2400 ? ("Atenção: RAM em " + ramMhz + " MHz (JEDEC)") : ("OK: RAM rodando em " + ramMhz + " MHz"))
                : "Verificar na BIOS";

            return new List<ParagonTipItem>
            {
                new ParagonTipItem(
                    "BIOS",
                    "Perfil XMP / EXPO da Memória RAM",
                    "Destrava a frequência real da RAM (ex: 3200–6000 MHz) em vez do padrão lento de fábrica.",
                    "Sem XMP/DOCP/EXPO ativo, memórias DDR4 ficam presas em 2133/2400 MHz e DDR5 em 4800 MHz, derrubando os 1% lows em jogos competitivos.",
                    "Entre na BIOS (DEL/F2 ao ligar) → Overclocking / Ai Tweaker → ative XMP Profile 1 (Intel) ou DOCP/EXPO (AMD) → Salvar e sair.",
                    ramStatus),
                new ParagonTipItem(
                    "BIOS",
                    "Resizable BAR (ReBAR) + Above 4G Decoding",
                    "Permite que o processador acesse toda a VRAM da placa de vídeo de uma vez (+5% a +15% FPS).",
                    "Recurso nativo PCIe que elimina o gargalo legado de blocos de 256 MB entre CPU e GPU em jogos DirectX 12 e Vulkan.",
                    "Na BIOS → PCI Subsystem Settings → ative 'Above 4G Decoding' e 'Re-Size BAR Support' (desative CSM se estiver ligado).",
                    "Recomendado p/ RTX 30/40/50 & RX 6000/7000"),
                new ParagonTipItem(
                    "GPU",
                    "Instalação Limpa de Driver de Vídeo (DDU / NVCleanstall)",
                    "Remove telemetria, áudio HDMI não usado e resíduos de drivers antigos que causam micro-stutter.",
                    "Pacotes completos da NVIDIA/AMD instalam serviços de telemetria e overlays extras que competem com o frame-time dos jogos.",
                    "Use DDU em Modo de Segurança ao trocar de GPU ou instale apenas Driver de Vídeo + PhysX sem telemetria.",
                    "Dica Modo PRO"),
                new ParagonTipItem(
                    "INPUT",
                    "Polling Rate do Mouse (1000 Hz) & Monitor no Hz Máximo",
                    "Garante latência mínima de clique e fluidez real no monitor (144/165/240 Hz).",
                    "Muitos monitores gamer vêm travados em 60 Hz no Windows por padrão, e mouses em 125 Hz adicionam ~7 ms de input lag.",
                    "Configurações do Windows → Tela → Exibição avançada → selecione a maior taxa de atualização. No software do mouse, deixe em 1000 Hz.",
                    "Checagem rápida"),
                new ParagonTipItem(
                    "WINDOWS",
                    "Testar HAGS (Agendamento de GPU) por Jogo",
                    "HAGS melhora Frame Generation/DX12, mas em algumas GPUs antigas pode oscilar 1% lows.",
                    "No Modo PRO, recomenda-se testar HAGS ligado vs. desligado em jogos competitivos (Valorant/CS2/Fortnite) e manter o que der melhor frametime.",
                    "Você pode alternar o HAGS diretamente na aba 'Tweaks' do NTweaks e reiniciar o PC para comparar.",
                    "Configurável no NTweaks")
            };
        }
    }
}
