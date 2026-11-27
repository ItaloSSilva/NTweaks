using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using Microsoft.Win32;

namespace LunarHubApp
{
    public class HardwareSnapshot
    {
        public string CpuName = "CPU";
        public int CpuCores = 8;
        public int CpuThreads = 16;
        public int CpuClockMHz = 3400;
        public int CpuLoad = 10;

        public string GpuName = "GPU";
        public string GpuDriver = "";
        public double GpuVramGB = 8;
        public int GpuRefresh = 60;
        public string GpuRes = "1920x1080";

        public double RamTotalGB = 16;
        public double RamUsedGB = 6;
        public int RamPct = 38;
        public int RamSpeedMHz = 3200;
        public int RamSticks = 2;
        public string RamManufacturer = "";

        public string BoardName = "Placa-Mãe";
        public string BoardManufacturer = "";
        public string SystemManufacturer = "";
        public string SystemModel = "";
        public string SystemFamily = "";

        public string OsCaption = "Windows 10";
        public string OsBuild = "19045";
        public string OsDisplayVersion = "22H2";
        public bool IsWin11 = false;

        public bool IsNotebook = false;
        public bool HasBattery = false;
        public int BatteryPct = 100;

        public List<DiskItem> Disks = new List<DiskItem>();

        public string GetCleanModel()
        {
            string mfg = (SystemManufacturer ?? "").Trim();
            string mdl = (SystemModel ?? "").Trim();
            string[] ignore = { "System Product Name", "System manufacturer", "To Be Filled By O.E.M.", "Default string", "All Series", "MS-7C95", "Unknown" };

            bool badMfg = string.IsNullOrEmpty(mfg) || ignore.Any(x => mfg.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0);
            bool badMdl = string.IsNullOrEmpty(mdl) || ignore.Any(x => mdl.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!badMfg && !badMdl) return mfg + " " + mdl;
            return !string.IsNullOrEmpty(BoardName) ? BoardName : "Desktop PC";
        }

        public string GetWindowsLabel()
        {
            string cleanOs = OsCaption.Replace("Microsoft ", "").Trim();
            if (!string.IsNullOrEmpty(OsDisplayVersion))
                return string.Format("{0} ({1} • Build {2})", cleanOs, OsDisplayVersion, OsBuild);
            return string.Format("{0} (Build {1})", cleanOs, OsBuild);
        }
    }

    public class DiskItem
    {
        public string Model = "SSD";
        public bool IsSsd = true;
        public bool IsHealthy = true;
        public string DriveLetter = "C:";
        public double TotalGB = 512;
        public double FreeGB = 120;
        public int UsedPct = 75;
    }

    public partial class LunarWindow
    {
        private HardwareSnapshot cachedHardwareBase;
        private ulong hwPrevIdle, hwPrevKernel, hwPrevUser;
        private bool hwHasPrevCpu;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct HwFileTime { public uint Low; public uint High; }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct HwMemStatusEx
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref HwMemStatusEx lpBuffer);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out HwFileTime idle, out HwFileTime kernel, out HwFileTime user);

        private static ulong HwToUlong(HwFileTime f) { return ((ulong)f.High << 32) | f.Low; }

        // Zero-WMI live counters (<1ms): updates CpuLoad, RamTotalGB, RamUsedGB, RamPct.
        private void UpdateLiveCounters(HardwareSnapshot s)
        {
            try
            {
                HwMemStatusEx m = new HwMemStatusEx();
                m.dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(HwMemStatusEx));
                if (GlobalMemoryStatusEx(ref m) && m.ullTotalPhys > 0)
                {
                    double total = m.ullTotalPhys / (1024.0 * 1024 * 1024);
                    double used = (m.ullTotalPhys - m.ullAvailPhys) / (1024.0 * 1024 * 1024);
                    s.RamTotalGB = Math.Round(total, 1);
                    s.RamUsedGB = Math.Round(used, 1);
                    s.RamPct = (int)Math.Round(used / total * 100);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UpdateLiveCounters.Ram: " + ex.Message); }
            try
            {
                HwFileTime i, k, u;
                if (GetSystemTimes(out i, out k, out u))
                {
                    ulong idle = HwToUlong(i), kern = HwToUlong(k), user = HwToUlong(u);
                    if (hwHasPrevCpu)
                    {
                        ulong dIdle = idle - hwPrevIdle;
                        ulong dTotal = (kern - hwPrevKernel) + (user - hwPrevUser); // kernel includes idle
                        if (dTotal > 0)
                        {
                            int pct = (int)Math.Round((1.0 - (double)dIdle / dTotal) * 100);
                            s.CpuLoad = Math.Max(0, Math.Min(100, pct));
                        }
                    }
                    hwPrevIdle = idle; hwPrevKernel = kern; hwPrevUser = user;
                    hwHasPrevCpu = true;
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UpdateLiveCounters.Cpu: " + ex.Message); }
        }

        private HardwareSnapshot CollectHardwareSnapshot()
        {
            return CollectHardwareSnapshot(false);
        }

        private HardwareSnapshot CollectHardwareSnapshot(bool forceFullWmi)
        {
            if (cachedHardwareBase != null && !forceFullWmi)
            {
                UpdateLiveCounters(cachedHardwareBase);
                return cachedHardwareBase;
            }
            HardwareSnapshot full = CollectHardwareSnapshotFullWmi();
            UpdateLiveCounters(full);
            cachedHardwareBase = full;
            return full;
        }

        private HardwareSnapshot CollectHardwareSnapshotFullWmi()
        {
            HardwareSnapshot s = new HardwareSnapshot();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Manufacturer, Model, SystemFamily, PCSystemType FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        s.SystemManufacturer = (obj["Manufacturer"] ?? "").ToString().Trim();
                        s.SystemModel = (obj["Model"] ?? "").ToString().Trim();
                        s.SystemFamily = (obj["SystemFamily"] ?? "").ToString().Trim();
                        if (Convert.ToInt32(obj["PCSystemType"] ?? 1) == 2) s.IsNotebook = true;
                        break;
                    }
                }

                try
                {
                    using (var searcher = new ManagementObjectSearcher("SELECT ChassisTypes FROM Win32_SystemEnclosure"))
                    {
                        int[] nb = { 8, 9, 10, 11, 12, 14, 18, 21, 30, 31, 32 };
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            ushort[] types = obj["ChassisTypes"] as ushort[];
                            if (types != null && types.Any(t => nb.Contains((int)t))) s.IsNotebook = true;
                        }
                    }
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot.Enclosure: " + ex.Message); }

                using (var searcher = new ManagementObjectSearcher("SELECT EstimatedChargeRemaining FROM Win32_Battery"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        s.HasBattery = true;
                        s.IsNotebook = true;
                        s.BatteryPct = Convert.ToInt32(obj["EstimatedChargeRemaining"] ?? 100);
                        break;
                    }
                }

                using (var searcher = new ManagementObjectSearcher("SELECT Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed, LoadPercentage FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        s.CpuName = (obj["Name"] ?? "CPU").ToString().Replace("Processor", "").Trim();
                        s.CpuCores = Convert.ToInt32(obj["NumberOfCores"] ?? 8);
                        s.CpuThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"] ?? 16);
                        s.CpuClockMHz = Convert.ToInt32(obj["MaxClockSpeed"] ?? 3400);
                        s.CpuLoad = Convert.ToInt32(obj["LoadPercentage"] ?? 10);
                        break;
                    }
                }

                // Smart Hybrid GPU Selection: Prioritize Dedicated GPU (NVIDIA RTX/GTX, AMD Radeon RX, Intel Arc) over Integrated Graphics (Intel UHD/Iris, AMD Radeon Graphics)
                int bestScore = -1;
                string bestGpuName = "GPU";
                string bestGpuDriver = "";
                long bestAdapterRam = 0;
                int activeScreenW = 1920;
                int activeScreenH = 1080;
                int activeScreenHz = 60;

                using (var searcher = new ManagementObjectSearcher("SELECT Name, DriverVersion, AdapterRAM, CurrentHorizontalResolution, CurrentVerticalResolution, CurrentRefreshRate FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string gName = (obj["Name"] ?? "").ToString().Trim();
                        if (string.IsNullOrEmpty(gName)) continue;

                        // Capture active display resolution & refresh rate (in Optimus laptops, the screen is wired to the iGPU)
                        int cw = Convert.ToInt32(obj["CurrentHorizontalResolution"] ?? 0);
                        int ch = Convert.ToInt32(obj["CurrentVerticalResolution"] ?? 0);
                        int chz = Convert.ToInt32(obj["CurrentRefreshRate"] ?? 0);
                        if (cw > 0 && ch > 0)
                        {
                            activeScreenW = cw;
                            activeScreenH = ch;
                            if (chz > 0) activeScreenHz = chz;
                        }

                        string upper = gName.ToUpperInvariant();
                        int score = 10;

                        // Ignore virtual / remote display adapters
                        if (upper.Contains("MICROSOFT BASIC") || upper.Contains("PARSEC") || upper.Contains("VIRTUAL") || upper.Contains("REMOTE") || upper.Contains("CITRIX"))
                            score = 1;
                        // Dedicated GPUs get top priority
                        else if (upper.Contains("NVIDIA") || upper.Contains("GEFORCE") || upper.Contains("RTX") || upper.Contains("GTX") || upper.Contains("QUADRO"))
                            score = 100;
                        else if (upper.Contains("RADEON RX") || upper.Contains("RADEON PRO") || upper.Contains("RADEON R9") || upper.Contains("RADEON R7") || upper.Contains("RADEON VII"))
                            score = 95;
                        else if (upper.Contains("INTEL ARC"))
                            score = 90;
                        // Integrated GPUs get lower priority so they are only used if no dGPU exists
                        else if (upper.Contains("INTEL") && (upper.Contains("UHD") || upper.Contains("HD GRAPHICS") || upper.Contains("IRIS")))
                            score = 30;
                        else if (upper.Contains("AMD RADEON(TM) GRAPHICS") || upper.Contains("AMD RADEON GRAPHICS") || upper.Contains("VEGA"))
                            score = 35;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestGpuName = gName;
                            bestGpuDriver = (obj["DriverVersion"] ?? "").ToString().Trim();
                            try { bestAdapterRam = Convert.ToInt64(obj["AdapterRAM"] ?? 0); }
                            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot.AdapterRAM: " + ex.Message); }
                        }
                    }
                }

                s.GpuName = bestGpuName;
                s.GpuDriver = bestGpuDriver;
                s.GpuRes = activeScreenW + "x" + activeScreenH;
                s.GpuRefresh = activeScreenHz;
                if (bestAdapterRam > 0)
                    s.GpuVramGB = Math.Max(1, Math.Round(bestAdapterRam / (1024.0 * 1024 * 1024)));

                // Match accurate 64-bit VRAM from Registry specifically for the selected Dedicated GPU (scans 0000..0009)
                try
                {
                    using (var classKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\ControlSet001\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                    {
                        if (classKey != null)
                        {
                            long matchedVramBytes = 0;
                            long highestVramBytes = 0;

                            foreach (string subName in classKey.GetSubKeyNames())
                            {
                                if (subName.Length != 4) continue;
                                try
                                {
                                    using (var sub = classKey.OpenSubKey(subName))
                                    {
                                        if (sub == null) continue;
                                        string desc = (sub.GetValue("DriverDesc") ?? "").ToString().Trim();
                                        object qw = sub.GetValue("HardwareInformation.qwMemorySize");
                                        if (qw == null) continue;
                                        long bytes = Convert.ToInt64(qw);
                                        if (bytes > highestVramBytes) highestVramBytes = bytes;

                                        if (!string.IsNullOrEmpty(desc) &&
                                            (desc.Equals(bestGpuName, StringComparison.OrdinalIgnoreCase) ||
                                             bestGpuName.IndexOf(desc, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             desc.IndexOf(bestGpuName, StringComparison.OrdinalIgnoreCase) >= 0))
                                        {
                                            matchedVramBytes = bytes;
                                            break;
                                        }
                                    }
                                }
                                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot.VramSubKey: " + ex.Message); }
                            }

                            long finalVram = matchedVramBytes > 0 ? matchedVramBytes : highestVramBytes;
                            if (finalVram > 0)
                                s.GpuVramGB = Math.Max(1, Math.Round(finalVram / (1024.0 * 1024 * 1024)));
                        }
                    }
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot.VramClassKey: " + ex.Message); }

                using (var searcher = new ManagementObjectSearcher("SELECT Caption, BuildNumber, TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        s.OsCaption = (obj["Caption"] ?? "Windows").ToString().Trim();
                        s.OsBuild = (obj["BuildNumber"] ?? "19045").ToString().Trim();
                        int bNum = 19045;
                        int.TryParse(s.OsBuild, out bNum);
                        s.IsWin11 = (bNum >= 22000) || s.OsCaption.Contains("11");

                        double totalKB = Convert.ToDouble(obj["TotalVisibleMemorySize"] ?? 16777216);
                        double freeKB = Convert.ToDouble(obj["FreePhysicalMemory"] ?? 8388608);
                        s.RamTotalGB = Math.Round(totalKB / (1024.0 * 1024.0), 1);
                        s.RamUsedGB = Math.Round(s.RamTotalGB - (freeKB / (1024.0 * 1024.0)), 1);
                        s.RamPct = (int)Math.Round((s.RamUsedGB / Math.Max(1, s.RamTotalGB)) * 100);
                        break;
                    }
                }

                try
                {
                    using (var cv = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                    {
                        if (cv != null)
                        {
                            s.OsDisplayVersion = (cv.GetValue("DisplayVersion") ?? cv.GetValue("ReleaseId") ?? "").ToString();
                        }
                    }
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot.DisplayVersion: " + ex.Message); }

                using (var searcher = new ManagementObjectSearcher("SELECT Speed, Manufacturer, PartNumber FROM Win32_PhysicalMemory"))
                {
                    int sticks = 0;
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        sticks++;
                        int spd = Convert.ToInt32(obj["Speed"] ?? 3200);
                        if (spd > 0) s.RamSpeedMHz = spd;
                        string rmfg = (obj["Manufacturer"] ?? "").ToString().Trim();
                        string rpart = (obj["PartNumber"] ?? "").ToString().Trim();
                        if (string.IsNullOrEmpty(s.RamManufacturer) || s.RamManufacturer == "Unknown")
                        {
                            s.RamManufacturer = (!string.IsNullOrEmpty(rmfg) && rmfg != "Unknown") ? rmfg : rpart;
                        }
                    }
                    if (sticks > 0) s.RamSticks = sticks;
                }

                using (var searcher = new ManagementObjectSearcher("SELECT Product, Manufacturer FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        s.BoardName = (obj["Product"] ?? "Placa-Mãe").ToString().Trim();
                        s.BoardManufacturer = (obj["Manufacturer"] ?? "").ToString().Trim();
                        break;
                    }
                }

                List<DriveInfo> logicalDrives = DriveInfo.GetDrives().Where(d => d.IsReady && d.DriveType == DriveType.Fixed).ToList();

                using (var searcher = new ManagementObjectSearcher("SELECT Model, Size, Status FROM Win32_DiskDrive"))
                {
                    int idx = 0;
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string model = (obj["Model"] ?? "Disco").ToString().Trim();
                        long sizeBytes = Convert.ToInt64(obj["Size"] ?? 512000000000L);
                        string status = (obj["Status"] ?? "OK").ToString();
                        double sizeGB = Math.Round(sizeBytes / (1024.0 * 1024 * 1024));

                        bool isSsd = model.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0
                                  || model.IndexOf("NVMe", StringComparison.OrdinalIgnoreCase) >= 0
                                  || model.IndexOf("NE-", StringComparison.OrdinalIgnoreCase) >= 0
                                  || sizeGB < 600;

                        DiskItem di = new DiskItem
                        {
                            Model = model,
                            IsSsd = isSsd,
                            IsHealthy = status.Equals("OK", StringComparison.OrdinalIgnoreCase),
                            TotalGB = sizeGB,
                            FreeGB = Math.Round(sizeGB * 0.35),
                            UsedPct = 65
                        };

                        DriveInfo match = logicalDrives.FirstOrDefault(v => Math.Abs((v.TotalSize / (1024.0 * 1024 * 1024)) - sizeGB) < 35);
                        if (match == null && idx < logicalDrives.Count) match = logicalDrives[idx];
                        if (match != null)
                        {
                            di.DriveLetter = match.Name.TrimEnd('\\');
                            di.TotalGB = Math.Round(match.TotalSize / (1024.0 * 1024 * 1024));
                            di.FreeGB = Math.Round(match.AvailableFreeSpace / (1024.0 * 1024 * 1024));
                            di.UsedPct = (int)Math.Round(((di.TotalGB - di.FreeGB) / Math.Max(1, di.TotalGB)) * 100);
                        }

                        s.Disks.Add(di);
                        idx++;
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("CollectHardwareSnapshot: " + ex.Message); }
            return s;
        }
    }
}
