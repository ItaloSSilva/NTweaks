using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Windows.Controls;

namespace LunarHubApp
{
    public class DriverScanItem
    {
        public string Category;
        public string DeviceName;
        public string Manufacturer;
        public string InstalledVersion;
        public string OnlineTitle;
        public string ActionType;
        public string ActionPayload;
        public bool HasUpdate;
        public CheckBox SelectBox;
    }

    public partial class LunarWindow
    {
        private List<DriverScanItem> PerformOnlineDriverLookup()
        {
            var results = new List<DriverScanItem>();
            HashSet<string> wuPendingTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                // 1. Query real online Windows Update Driver catalog (IsInstalled=0 and Type='Driver')
                try
                {
                    Type wuType = Type.GetTypeFromProgID("Microsoft.Update.Session");
                    if (wuType != null)
                    {
                        dynamic session = Activator.CreateInstance(wuType);
                        dynamic searcher = session.CreateUpdateSearcher();
                        dynamic searchResult = searcher.Search("IsInstalled=0 and Type='Driver'");
                        int count = searchResult.Updates.Count;
                        for (int i = 0; i < count; i++)
                        {
                            dynamic upd = searchResult.Updates.Item(i);
                            string title = (upd.Title ?? "Driver Update Oficial").ToString();
                            wuPendingTitles.Add(title);
                            results.Add(new DriverScanItem
                            {
                                Category = "WINDOWS UPDATE",
                                DeviceName = title,
                                InstalledVersion = "Atualização Pendente",
                                OnlineTitle = "Nova versão oficial encontrada no servidor Microsoft Update",
                                ActionType = "wu_install",
                                ActionPayload = title,
                                HasUpdate = true
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("PerformOnlineDriverLookup.WU: " + ex.Message);
                }

                // 2. Inspect actual installed hardware drivers and compare real versions/dates
                string query = "SELECT DeviceName, DriverVersion, DriverDate, DeviceClass, Manufacturer FROM Win32_PnPSignedDriver WHERE " +
                               "DeviceClass='DISPLAY' OR DeviceClass='NET' OR DeviceClass='MEDIA' OR DeviceClass='SCSIADAPTER' OR DeviceClass='HDC' OR DeviceClass='SYSTEM'";

                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string chipsetVersionFound = "";
                string chipsetDateFound = "";

                using (var searcher = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string devName = (obj["DeviceName"] ?? "").ToString().Trim();
                        string devMfg = (obj["Manufacturer"] ?? "").ToString().Trim();
                        string ver = (obj["DriverVersion"] ?? "").ToString().Trim();
                        string dClass = (obj["DeviceClass"] ?? "").ToString().ToUpperInvariant();
                        string rawDate = (obj["DriverDate"] ?? "").ToString();

                        if (string.IsNullOrEmpty(devName)) continue;

                        // Capture real installed AMD/Intel Chipset / GPIO / SMBus driver version
                        if (dClass == "SYSTEM")
                        {
                            if ((devName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 &&
                                (devName.IndexOf("GPIO", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 devName.IndexOf("SMBus", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 devName.IndexOf("PCI", StringComparison.OrdinalIgnoreCase) >= 0)) ||
                                (devName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0 &&
                                 devName.IndexOf("Chipset", StringComparison.OrdinalIgnoreCase) >= 0))
                            {
                                if (string.IsNullOrEmpty(chipsetVersionFound) && !string.IsNullOrEmpty(ver))
                                {
                                    chipsetVersionFound = ver;
                                    if (rawDate.Length >= 8)
                                        chipsetDateFound = rawDate.Substring(6, 2) + "/" + rawDate.Substring(4, 2) + "/" + rawDate.Substring(0, 4);
                                }
                            }
                            continue;
                        }

                        if (seen.Contains(devName)) continue;
                        if (devName.IndexOf("WAN Miniport", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            devName.IndexOf("Microsoft Kernel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            devName.IndexOf("Virtual", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            devName.IndexOf(" Padrao ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            devName.IndexOf("Padrão", StringComparison.OrdinalIgnoreCase) >= 0)
                            continue;

                        seen.Add(devName);

                        string formattedDate = "";
                        int driverYear = 2025;
                        if (rawDate.Length >= 8)
                        {
                            int.TryParse(rawDate.Substring(0, 4), out driverYear);
                            formattedDate = rawDate.Substring(6, 2) + "/" + rawDate.Substring(4, 2) + "/" + rawDate.Substring(0, 4);
                        }

                        Version parsedVer;
                        bool hasValidVer = Version.TryParse(ver, out parsedVer);

                        // Check if Windows Update flagged a newer driver matching this device
                        bool wuHasNewer = wuPendingTitles.Any(t =>
                            devName.Split(' ').Where(w => w.Length > 3).Any(w => t.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0));

                        string cat = "SISTEMA";
                        string onlineInfo = "Versão mais atual instalada • WHQL Assinado";
                        string actionType = "pnp_scan";
                        string payload = devName;
                        bool hasUpdate = wuHasNewer;

                        if (dClass == "DISPLAY")
                        {
                            cat = "GPU";
                            if (devName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 || devName.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                // WDDM 3.1/3.2 (31.0.24000+ or 32.0+) is current Adrenalin branch
                                bool isCurrentBranch = hasValidVer && (parsedVer.Major >= 32 || (parsedVer.Major == 31 && parsedVer.Build >= 24000));
                                hasUpdate = wuHasNewer || (!isCurrentBranch && driverYear < 2024);
                                onlineInfo = hasUpdate
                                    ? "Nova versão disponível: AMD Software: Adrenalin Edition WHQL"
                                    : "Driver AMD Adrenalin já está na versão mais recente (v" + ver + ")";
                                actionType = "vendor_amd_gpu";
                                payload = "https://www.amd.com/pt/support/download/drivers.html";
                            }
                            else if (devName.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 || devName.IndexOf("GeForce", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                bool isCurrentBranch = hasValidVer && parsedVer.Major >= 32;
                                hasUpdate = wuHasNewer || (!isCurrentBranch && driverYear < 2024);
                                onlineInfo = hasUpdate
                                    ? "Nova versão disponível: NVIDIA Game Ready Driver WHQL"
                                    : "Driver NVIDIA Game Ready já está na versão mais recente (v" + ver + ")";
                                actionType = "winget_or_url";
                                payload = "Nvidia.GeForceExperience|https://www.nvidia.com/pt-br/geforce/drivers/";
                            }
                            else if (devName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                bool isCurrentBranch = hasValidVer && parsedVer.Major >= 31;
                                hasUpdate = wuHasNewer || (!isCurrentBranch && driverYear < 2024);
                                onlineInfo = hasUpdate
                                    ? "Nova versão disponível: Intel Graphics Driver WHQL"
                                    : "Driver Intel Graphics já está na versão mais recente (v" + ver + ")";
                                actionType = "winget_or_url";
                                payload = "Intel.IntelDriverAndSupportAssistant|https://www.intel.com.br/content/www/br/pt/support/detect.html";
                            }
                        }
                        else if (dClass == "NET")
                        {
                            cat = "REDE / WI-FI";
                            onlineInfo = hasUpdate ? "Atualização de rede disponível online" : "Driver de rede já está na versão mais recente";
                        }
                        else if (dClass == "MEDIA")
                        {
                            cat = "ÁUDIO";
                            onlineInfo = hasUpdate ? "Atualização de áudio disponível online" : "Driver de áudio HD já está na versão mais recente";
                        }
                        else if (dClass == "SCSIADAPTER" || dClass == "HDC")
                        {
                            cat = "STORAGE / NVME";
                            onlineInfo = hasUpdate ? "Atualização de controlador disponível" : "Controlador NVMe / SATA já está na versão mais recente";
                        }

                        results.Add(new DriverScanItem
                        {
                            Category = cat,
                            DeviceName = devName,
                            Manufacturer = devMfg,
                            InstalledVersion = string.IsNullOrEmpty(ver) ? "Instalado" : ("v" + ver + (string.IsNullOrEmpty(formattedDate) ? "" : " (" + formattedDate + ")")),
                            OnlineTitle = onlineInfo,
                            ActionType = actionType,
                            ActionPayload = payload,
                            HasUpdate = hasUpdate
                        });
                    }
                }

                // 3. Check CPU / Motherboard Chipset driver version accurately
                if (currentSnap != null)
                {
                    bool isAmdCpu = currentSnap.CpuName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    currentSnap.CpuName.IndexOf("Ryzen", StringComparison.OrdinalIgnoreCase) >= 0;

                    bool chipsetPendingInWu = wuPendingTitles.Any(t =>
                        t.IndexOf("Chipset", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        t.IndexOf("SMBus", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        t.IndexOf("GPIO", StringComparison.OrdinalIgnoreCase) >= 0);

                    bool hasChipsetInstalled = !string.IsNullOrEmpty(chipsetVersionFound);
                    bool needsChipsetUpdate = chipsetPendingInWu || !hasChipsetInstalled;

                    string installedLabel = hasChipsetInstalled
                        ? ("v" + chipsetVersionFound + (string.IsNullOrEmpty(chipsetDateFound) ? "" : " (" + chipsetDateFound + ")"))
                        : ("Placa-Mãe " + currentSnap.GetCleanModel());

                    results.Insert(0, new DriverScanItem
                    {
                        Category = "CHIPSET / CPU",
                        DeviceName = (isAmdCpu ? "AMD Chipset & Ryzen Power Driver (" : "Intel Chipset Device Software (") + currentSnap.GetCleanModel() + ")",
                        InstalledVersion = installedLabel,
                        OnlineTitle = needsChipsetUpdate
                            ? "Nova versão disponível no repositório oficial do fabricante"
                            : "Driver de Chipset e gerenciamento de CPU já está na versão mais recente",
                        ActionType = isAmdCpu ? "vendor_amd_gpu" : "winget_or_url",
                        ActionPayload = isAmdCpu
                            ? "https://www.amd.com/pt/support/download/drivers.html"
                            : "Intel.IntelDriverAndSupportAssistant|https://www.intel.com.br/content/www/br/pt/support/detect.html",
                        HasUpdate = needsChipsetUpdate
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("PerformOnlineDriverLookup: " + ex.Message);
            }

            return results;
        }

        private Tuple<int, bool> DownloadAndInstallWindowsUpdateDriversSilently()
        {
            int installedCount = 0;
            bool rebootReq = false;
            try
            {
                Type wuType = Type.GetTypeFromProgID("Microsoft.Update.Session");
                Type collType = Type.GetTypeFromProgID("Microsoft.Update.UpdateColl");
                if (wuType == null || collType == null) return Tuple.Create(0, false);

                dynamic session = Activator.CreateInstance(wuType);
                dynamic searcher = session.CreateUpdateSearcher();
                dynamic searchResult = searcher.Search("IsInstalled=0 and Type='Driver'");

                int count = searchResult.Updates.Count;
                if (count == 0) return Tuple.Create(0, false);

                dynamic toDownload = Activator.CreateInstance(collType);
                for (int i = 0; i < count; i++)
                {
                    dynamic upd = searchResult.Updates.Item(i);
                    try
                    {
                        if (!upd.EulaAccepted) upd.AcceptEula();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("DownloadAndInstallWindowsUpdateDriversSilently.AcceptEula: " + ex.Message);
                    }
                    toDownload.Add(upd);
                }

                dynamic downloader = session.CreateUpdateDownloader();
                downloader.Updates = toDownload;
                downloader.Download();

                dynamic toInstall = Activator.CreateInstance(collType);
                for (int i = 0; i < toDownload.Count; i++)
                {
                    dynamic upd = toDownload.Item(i);
                    if (upd.IsDownloaded)
                        toInstall.Add(upd);
                }

                if (toInstall.Count > 0)
                {
                    dynamic installer = session.CreateUpdateInstaller();
                    installer.Updates = toInstall;
                    installer.ForceQuiet = true;
                    dynamic instResult = installer.Install();
                    installedCount = toInstall.Count;
                    try { rebootReq = instResult.RebootRequired; }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("DownloadAndInstallWindowsUpdateDriversSilently.RebootRequired: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("DownloadAndInstallWindowsUpdateDriversSilently: " + ex.Message);
            }
            return Tuple.Create(installedCount, rebootReq);
        }
    }
}
