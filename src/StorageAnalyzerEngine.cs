using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace LunarHubApp
{
    public class DriveSpaceSummary
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public string FileSystem { get; set; }
        public double TotalGB { get; set; }
        public double FreeGB { get; set; }
        public double UsedGB { get; set; }
        public int UsedPct { get; set; }
    }

    public class StorageCleanCategory
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string SafetyTag { get; set; } // "SEGURO" or "REVISAR"
        public string Description { get; set; }
        public string WhySafe { get; set; }
        public List<string> TargetPaths { get; set; }
        public string FileFilter { get; set; }
        public long MinFileSizeBytes { get; set; }
        public bool IsRecycleBin { get; set; }
        public string RecycleDriveRoot { get; set; }
        public bool IsWindowsUpdateCache { get; set; }
        public bool DefaultChecked { get; set; }
        public bool Selected { get; set; }
        public long SizeBytes { get; set; }
        public int FileCount { get; set; }

        public StorageCleanCategory()
        {
            TargetPaths = new List<string>();
            FileFilter = "*";
        }
    }

    public class InstalledProgramItem
    {
        public string Name { get; set; }
        public string Publisher { get; set; }
        public double SizeMB { get; set; }
        public string UninstallCommand { get; set; }
        public string InstallLocation { get; set; }
    }

    public class LargeUserFileItem
    {
        public string FileName { get; set; }
        public string FullPath { get; set; }
        public double SizeMB { get; set; }
        public string FolderTag { get; set; }
    }

    public class FullStorageAnalysisReport
    {
        public string SelectedDriveRoot { get; set; }
        public List<DriveSpaceSummary> Drives { get; set; }
        public List<StorageCleanCategory> Categories { get; set; }
        public List<InstalledProgramItem> Programs { get; set; }
        public List<LargeUserFileItem> LargeFiles { get; set; }
        public long TotalSafeReclaimableBytes { get; set; }

        public FullStorageAnalysisReport()
        {
            SelectedDriveRoot = "";
            Drives = new List<DriveSpaceSummary>();
            Categories = new List<StorageCleanCategory>();
            Programs = new List<InstalledProgramItem>();
            LargeFiles = new List<LargeUserFileItem>();
        }
    }

    public partial class LunarWindow
    {
        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct SHQUERYRBINFO
        {
            public int cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBin(string pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        private static string FormatBytesReadable(long bytes)
        {
            if (bytes < 0) return "0 B";
            if (bytes >= 1073741824L) return string.Format(CultureInfo.InvariantCulture, "{0:0.00} GB", bytes / 1073741824.0);
            if (bytes >= 1048576L) return string.Format(CultureInfo.InvariantCulture, "{0:0.0} MB", bytes / 1048576.0);
            if (bytes >= 1024L) return string.Format(CultureInfo.InvariantCulture, "{0:0} KB", bytes / 1024.0);
            return bytes + " B";
        }

        private List<StorageCleanCategory> BuildStorageCleanCatalog()
        {
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string progData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            List<StorageCleanCategory> list = new List<StorageCleanCategory>();

            // 1. User Temp
            list.Add(new StorageCleanCategory
            {
                Id = "user_temp",
                Title = "Arquivos Temporários do Usuário (%TEMP%)",
                SafetyTag = "SEGURO",
                Description = "Restos de instaladores, descompactações e caches temporários de programas.",
                WhySafe = "O Windows e os apps recriam automaticamente qualquer arquivo temporário necessário. Arquivos em uso são pulados com segurança.",
                TargetPaths = new List<string> { System.IO.Path.GetTempPath() },
                DefaultChecked = true,
                Selected = true
            });

            // 2. Windows Temp
            list.Add(new StorageCleanCategory
            {
                Id = "win_temp",
                Title = "Temporários do Sistema (Windows\\Temp)",
                SafetyTag = "SEGURO",
                Description = "Logs e arquivos temporários gerados por serviços e atualizações do Windows.",
                WhySafe = "Pasta temporária oficial do Windows; apagar arquivos não bloqueados não afeta nenhum programa instalado.",
                TargetPaths = new List<string> { System.IO.Path.Combine(winDir, "Temp") },
                DefaultChecked = true,
                Selected = true
            });

            // 3. Recycle Bin
            list.Add(new StorageCleanCategory
            {
                Id = "recycle_bin",
                Title = "Lixeira do Windows",
                SafetyTag = "SEGURO",
                Description = "Arquivos já excluídos por você que ainda ocupam espaço real no disco.",
                WhySafe = "Esvazia apenas itens que já foram enviados para a Lixeira.",
                IsRecycleBin = true,
                DefaultChecked = true,
                Selected = true
            });

            // 4. Windows Update Cache
            list.Add(new StorageCleanCategory
            {
                Id = "wu_cache",
                Title = "Cache de Downloads do Windows Update",
                SafetyTag = "SEGURO",
                Description = "Pacotes antigos de atualizações já instaladas (SoftwareDistribution\\Download).",
                WhySafe = "Depois que a atualização já foi aplicada, os instaladores em cache não são mais necessários e costumam ocupar vários GB.",
                TargetPaths = new List<string> { System.IO.Path.Combine(winDir, @"SoftwareDistribution\Download") },
                IsWindowsUpdateCache = true,
                DefaultChecked = true,
                Selected = true
            });

            // 5. DirectX + NVIDIA + AMD Shader Cache
            list.Add(new StorageCleanCategory
            {
                Id = "gpu_shaders",
                Title = "Cache de Shaders (DirectX / NVIDIA / AMD)",
                SafetyTag = "SEGURO",
                Description = "Shaders compilados antigos de jogos já desinstalados ou drivers anteriores.",
                WhySafe = "O driver da placa de vídeo recompila automaticamente apenas os shaders dos jogos que você abrir novamente.",
                TargetPaths = new List<string>
                {
                    System.IO.Path.Combine(localApp, "D3DSCache"),
                    System.IO.Path.Combine(localApp, @"NVIDIA\DXCache"),
                    System.IO.Path.Combine(localApp, @"NVIDIA\GLCache"),
                    System.IO.Path.Combine(localApp, @"AMD\DxCache"),
                    System.IO.Path.Combine(localApp, @"AMD\GLCache")
                },
                DefaultChecked = true,
                Selected = true
            });

            // 6. Browser & Discord Cache (NEVER cookies/passwords/history)
            list.Add(new StorageCleanCategory
            {
                Id = "browser_cache",
                Title = "Cache de Navegadores & Discord (Sem apagar senhas)",
                SafetyTag = "SEGURO",
                Description = "Imagens e arquivos temporários de sites no Chrome, Edge, Brave, Opera GX e Discord.",
                WhySafe = "Limpa SOMENTE pastas Cache/Code Cache — seus logins, cookies, favoritos e histórico ficam 100% intactos.",
                TargetPaths = new List<string>
                {
                    System.IO.Path.Combine(localApp, @"Google\Chrome\User Data\Default\Cache\Cache_Data"),
                    System.IO.Path.Combine(localApp, @"Google\Chrome\User Data\Default\Code Cache"),
                    System.IO.Path.Combine(localApp, @"Microsoft\Edge\User Data\Default\Cache\Cache_Data"),
                    System.IO.Path.Combine(localApp, @"Microsoft\Edge\User Data\Default\Code Cache"),
                    System.IO.Path.Combine(localApp, @"BraveSoftware\Brave-Browser\User Data\Default\Cache\Cache_Data"),
                    System.IO.Path.Combine(appData, @"Opera Software\Opera GX Stable\Cache\Cache_Data"),
                    System.IO.Path.Combine(appData, @"discord\Cache\Cache_Data"),
                    System.IO.Path.Combine(appData, @"discord\Code Cache")
                },
                DefaultChecked = true,
                Selected = true
            });

            // 7. Windows Error Reports & Crash Dumps
            list.Add(new StorageCleanCategory
            {
                Id = "crash_dumps",
                Title = "Relatórios de Erro & Dumps de Travamento",
                SafetyTag = "SEGURO",
                Description = "Arquivos de diagnóstico WER, CrashDumps e Minidumps antigos.",
                WhySafe = "São apenas registros históricos de travamentos passados; removê-los é 100% seguro.",
                TargetPaths = new List<string>
                {
                    System.IO.Path.Combine(progData, @"Microsoft\Windows\WER\ReportArchive"),
                    System.IO.Path.Combine(progData, @"Microsoft\Windows\WER\ReportQueue"),
                    System.IO.Path.Combine(localApp, "CrashDumps"),
                    System.IO.Path.Combine(winDir, "Minidump")
                },
                DefaultChecked = true,
                Selected = true
            });

            // 8. Delivery Optimization Cache
            list.Add(new StorageCleanCategory
            {
                Id = "delivery_opt",
                Title = "Cache de Otimização de Entrega do Windows",
                SafetyTag = "SEGURO",
                Description = "Cópias de atualizações guardadas para compartilhamento P2P na rede.",
                WhySafe = "Cache descartável do Windows Update Delivery Optimization.",
                TargetPaths = new List<string>
                {
                    System.IO.Path.Combine(winDir, @"ServiceProfiles\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache")
                },
                DefaultChecked = true,
                Selected = true
            });

            // 9. Thumbnail Cache
            list.Add(new StorageCleanCategory
            {
                Id = "thumb_cache",
                Title = "Cache de Miniaturas do Explorer",
                SafetyTag = "SEGURO",
                Description = "Miniaturas antigas de imagens e vídeos (thumbcache_*.db).",
                WhySafe = "O Windows recria as miniaturas sob demanda apenas das pastas que você abrir.",
                TargetPaths = new List<string> { System.IO.Path.Combine(localApp, @"Microsoft\Windows\Explorer") },
                FileFilter = "thumbcache_*.db",
                DefaultChecked = true,
                Selected = true
            });

            // 10. Old Installers in Downloads (> 50 MB) — REVISAR (unchecked by default!)
            list.Add(new StorageCleanCategory
            {
                Id = "old_installers",
                Title = "Instaladores Antigos em Downloads (.exe / .msi > 50 MB)",
                SafetyTag = "REVISAR",
                Description = "Instaladores grandes que ficaram esquecidos na pasta Downloads após instalar programas.",
                WhySafe = "Desmarcado por padrão para sua segurança. Marque somente se não precisar guardar instaladores baixados em Downloads.",
                TargetPaths = new List<string> { System.IO.Path.Combine(userProfile, "Downloads") },
                FileFilter = "*.exe|*.msi",
                MinFileSizeBytes = 50L * 1024L * 1024L,
                DefaultChecked = false,
                Selected = false
            });

            return list;
        }

        private static string NormalizeDriveRoot(string drive)
        {
            if (string.IsNullOrWhiteSpace(drive)) return "";
            string d = drive.Trim().TrimEnd('\\', '/');
            if (d.Length == 1) d += ":";
            return d.ToUpperInvariant() + "\\";
        }

        private static bool PathMatchesDrive(string path, string driveRoot)
        {
            if (string.IsNullOrEmpty(driveRoot)) return true;
            if (string.IsNullOrWhiteSpace(path)) return false;
            return path.Trim().StartsWith(driveRoot, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<FullStorageAnalysisReport> RunFullStorageAnalysisAsync(string selectedDrive)
        {
            return await Task.Run(() =>
            {
                FullStorageAnalysisReport report = new FullStorageAnalysisReport();

                // 1. Drives overview (all fixed partitions)
                try
                {
                    foreach (DriveInfo di in DriveInfo.GetDrives())
                    {
                        if (!di.IsReady || di.DriveType != DriveType.Fixed) continue;
                        double totalGB = Math.Round(di.TotalSize / 1073741824.0, 1);
                        double freeGB = Math.Round(di.AvailableFreeSpace / 1073741824.0, 1);
                        double usedGB = Math.Round(Math.Max(0, totalGB - freeGB), 1);
                        int usedPct = totalGB > 0 ? (int)Math.Round((usedGB / totalGB) * 100.0) : 0;
                        report.Drives.Add(new DriveSpaceSummary
                        {
                            Name = di.Name.TrimEnd('\\'),
                            Label = string.IsNullOrWhiteSpace(di.VolumeLabel) ? "Disco Local" : di.VolumeLabel,
                            FileSystem = di.DriveFormat,
                            TotalGB = totalGB,
                            FreeGB = freeGB,
                            UsedGB = usedGB,
                            UsedPct = Math.Max(0, Math.Min(100, usedPct))
                        });
                    }
                }
                catch (Exception ex) { Debug.WriteLine("StorageAnalysis.Drives: " + ex.Message); }

                string targetRoot = NormalizeDriveRoot(selectedDrive);
                if (string.IsNullOrEmpty(targetRoot) && report.Drives.Count > 0)
                {
                    targetRoot = NormalizeDriveRoot(report.Drives[0].Name);
                }
                report.SelectedDriveRoot = targetRoot;

                // 2. Safe clean categories scan scoped ONLY to the selected partition
                List<StorageCleanCategory> allCats = BuildStorageCleanCatalog();
                List<StorageCleanCategory> filteredCats = new List<StorageCleanCategory>();
                long totalSafe = 0;

                foreach (StorageCleanCategory cat in allCats)
                {
                    if (cat.IsRecycleBin)
                    {
                        cat.RecycleDriveRoot = targetRoot;
                        try
                        {
                            SHQUERYRBINFO rb = new SHQUERYRBINFO();
                            rb.cbSize = Marshal.SizeOf(typeof(SHQUERYRBINFO));
                            if (SHQueryRecycleBin(targetRoot, ref rb) == 0)
                            {
                                cat.SizeBytes = Math.Max(0, rb.i64Size);
                                cat.FileCount = (int)Math.Min(int.MaxValue, Math.Max(0, rb.i64NumItems));
                            }
                        }
                        catch (Exception ex) { Debug.WriteLine("SHQueryRecycleBin: " + ex.Message); }
                        filteredCats.Add(cat);
                    }
                    else
                    {
                        List<string> matchingPaths = cat.TargetPaths.Where(p => PathMatchesDrive(p, targetRoot)).ToList();
                        if (matchingPaths.Count == 0) continue;

                        cat.TargetPaths = matchingPaths;
                        long bytes = 0;
                        int files = 0;
                        foreach (string dir in cat.TargetPaths)
                        {
                            ScanFolderSafe(dir, cat.FileFilter, cat.MinFileSizeBytes, cat.Id != "old_installers", ref bytes, ref files);
                        }
                        cat.SizeBytes = bytes;
                        cat.FileCount = files;
                        filteredCats.Add(cat);
                    }

                    if (cat.SafetyTag == "SEGURO") totalSafe += cat.SizeBytes;
                }

                // Also check X:\Temp on non-system partitions if it exists
                string sysRoot = NormalizeDriveRoot(System.IO.Path.GetPathRoot(Environment.SystemDirectory));
                if (!string.IsNullOrEmpty(targetRoot) && !string.Equals(targetRoot, sysRoot, StringComparison.OrdinalIgnoreCase))
                {
                    string driveTemp = System.IO.Path.Combine(targetRoot, "Temp");
                    if (Directory.Exists(driveTemp))
                    {
                        long tBytes = 0;
                        int tFiles = 0;
                        ScanFolderSafe(driveTemp, "*", 0, true, ref tBytes, ref tFiles);
                        StorageCleanCategory extraTemp = new StorageCleanCategory
                        {
                            Id = "drive_temp",
                            Title = "Pasta Temporária na Partição (" + driveTemp + ")",
                            SafetyTag = "SEGURO",
                            Description = "Arquivos temporários armazenados diretamente na raiz desta partição.",
                            WhySafe = "Pasta temporária auxiliar fora do sistema operacional.",
                            TargetPaths = new List<string> { driveTemp },
                            DefaultChecked = true,
                            Selected = true,
                            SizeBytes = tBytes,
                            FileCount = tFiles
                        };
                        filteredCats.Add(extraTemp);
                        totalSafe += tBytes;
                    }
                }

                report.Categories = filteredCats.OrderByDescending(c => c.SizeBytes).ToList();
                report.TotalSafeReclaimableBytes = totalSafe;

                // 3. Largest safe-to-uninstall installed programs on the selected partition
                report.Programs = ScanInstalledProgramsBySize(targetRoot);

                // 4. Largest files (>= 100 MB) on the selected partition
                report.LargeFiles = ScanLargeUserFiles(targetRoot);

                return report;
            });
        }

        private static void ScanFolderSafe(string dir, string filterPattern, long minBytes, bool recursive, ref long totalBytes, ref int totalFiles)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            string[] patterns = (filterPattern ?? "*").Split('|');
            try
            {
                for (int p = 0; p < patterns.Length; p++)
                {
                    string pat = patterns[p].Trim();
                    if (string.IsNullOrEmpty(pat)) continue;
                    string[] files = null;
                    try { files = Directory.GetFiles(dir, pat, SearchOption.TopDirectoryOnly); }
                    catch (Exception ex) { Debug.WriteLine("ScanFolderSafe.Files: " + ex.Message); }
                    if (files != null)
                    {
                        for (int i = 0; i < files.Length; i++)
                        {
                            try
                            {
                                FileInfo fi = new FileInfo(files[i]);
                                if (fi.Length >= minBytes)
                                {
                                    totalBytes += fi.Length;
                                    totalFiles++;
                                }
                            }
                            catch (Exception ex) { Debug.WriteLine("ScanFolderSafe.FI: " + ex.Message); }
                        }
                    }
                }

                if (recursive)
                {
                    string[] subDirs = null;
                    try { subDirs = Directory.GetDirectories(dir); }
                    catch (Exception ex) { Debug.WriteLine("ScanFolderSafe.Dirs: " + ex.Message); }
                    if (subDirs != null)
                    {
                        for (int d = 0; d < subDirs.Length; d++)
                        {
                            ScanFolderSafe(subDirs[d], filterPattern, minBytes, true, ref totalBytes, ref totalFiles);
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("ScanFolderSafe: " + ex.Message); }
        }

        private async Task<Tuple<long, int>> CleanSelectedStorageCategoriesAsync(List<StorageCleanCategory> categories)
        {
            return await Task.Run(() =>
            {
                long freedBytes = 0;
                int deletedFiles = 0;

                foreach (StorageCleanCategory cat in categories)
                {
                    if (!cat.Selected) continue;

                    if (cat.IsRecycleBin)
                    {
                        try
                        {
                            long before = cat.SizeBytes;
                            int itemsBefore = cat.FileCount;
                            // SHERB_NOCONFIRMATION (1) | SHERB_NOPROGRESSUI (2) | SHERB_NOSOUND (4) = 7
                            string rbRoot = string.IsNullOrEmpty(cat.RecycleDriveRoot) ? null : cat.RecycleDriveRoot;
                            uint hr = SHEmptyRecycleBin(IntPtr.Zero, rbRoot, 7u);
                            if (hr == 0)
                            {
                                freedBytes += before;
                                deletedFiles += itemsBefore;
                            }
                        }
                        catch (Exception ex) { Debug.WriteLine("SHEmptyRecycleBin: " + ex.Message); }
                        continue;
                    }

                    bool stoppedWu = false;
                    if (cat.IsWindowsUpdateCache)
                    {
                        stoppedWu = (RunHiddenCmdExitCode("net.exe", "stop wuauserv /y", 15000) == 0);
                    }

                    foreach (string dir in cat.TargetPaths)
                    {
                        DeleteFilesSafe(dir, cat.FileFilter, cat.MinFileSizeBytes, cat.Id != "old_installers", ref freedBytes, ref deletedFiles);
                    }

                    if (stoppedWu)
                    {
                        RunHiddenCmdExitCode("net.exe", "start wuauserv", 15000);
                    }
                }

                return Tuple.Create(freedBytes, deletedFiles);
            });
        }

        private static void DeleteFilesSafe(string dir, string filterPattern, long minBytes, bool recursive, ref long freedBytes, ref int deletedFiles)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            string[] patterns = (filterPattern ?? "*").Split('|');
            try
            {
                for (int p = 0; p < patterns.Length; p++)
                {
                    string pat = patterns[p].Trim();
                    if (string.IsNullOrEmpty(pat)) continue;
                    string[] files = null;
                    try { files = Directory.GetFiles(dir, pat, SearchOption.TopDirectoryOnly); }
                    catch (Exception ex) { Debug.WriteLine("DeleteFilesSafe.GetFiles: " + ex.Message); }
                    if (files != null)
                    {
                        for (int i = 0; i < files.Length; i++)
                        {
                            try
                            {
                                FileInfo fi = new FileInfo(files[i]);
                                if (fi.Length < minBytes) continue;
                                long len = fi.Length;
                                fi.IsReadOnly = false;
                                fi.Delete();
                                freedBytes += len;
                                deletedFiles++;
                            }
                            catch (Exception ex) { Debug.WriteLine("DeleteFilesSafe.Del: " + ex.Message); }
                        }
                    }
                }

                if (recursive)
                {
                    string[] subDirs = null;
                    try { subDirs = Directory.GetDirectories(dir); }
                    catch (Exception ex) { Debug.WriteLine("DeleteFilesSafe.GetDirs: " + ex.Message); }
                    if (subDirs != null)
                    {
                        for (int d = 0; d < subDirs.Length; d++)
                        {
                            DeleteFilesSafe(subDirs[d], filterPattern, minBytes, true, ref freedBytes, ref deletedFiles);
                            try
                            {
                                if (Directory.GetFiles(subDirs[d]).Length == 0 && Directory.GetDirectories(subDirs[d]).Length == 0)
                                    Directory.Delete(subDirs[d], false);
                            }
                            catch (Exception ex) { Debug.WriteLine("DeleteFilesSafe.RmDir: " + ex.Message); }
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("DeleteFilesSafe: " + ex.Message); }
        }

        private static List<InstalledProgramItem> ScanInstalledProgramsBySize(string driveRoot)
        {
            string sysRoot = NormalizeDriveRoot(System.IO.Path.GetPathRoot(Environment.SystemDirectory));
            bool isSystemDrive = string.IsNullOrEmpty(driveRoot) || string.Equals(driveRoot, sysRoot, StringComparison.OrdinalIgnoreCase);

            Dictionary<string, InstalledProgramItem> map = new Dictionary<string, InstalledProgramItem>(StringComparer.OrdinalIgnoreCase);
            string[] regPaths = new string[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };
            RegistryKey[] roots = new RegistryKey[] { Registry.LocalMachine, Registry.CurrentUser };
            string[] protectedKeywords = new string[]
            {
                "Visual C++", ".NET", "NVIDIA", "AMD Software", "Intel(R)", "Chipset",
                "Realtek", "Vulkan", "DirectX", "Windows SDK", "Update for", "Security Update", "NTweaks"
            };

            foreach (RegistryKey root in roots)
            {
                foreach (string rp in regPaths)
                {
                    try
                    {
                        using (RegistryKey key = root.OpenSubKey(rp))
                        {
                            if (key == null) continue;
                            foreach (string subName in key.GetSubKeyNames())
                            {
                                try
                                {
                                    using (RegistryKey sk = key.OpenSubKey(subName))
                                    {
                                        if (sk == null) continue;
                                        int sysComp = Convert.ToInt32(sk.GetValue("SystemComponent") ?? 0);
                                        if (sysComp == 1) continue;

                                        string name = (sk.GetValue("DisplayName") ?? "").ToString().Trim();
                                        string uninstall = (sk.GetValue("UninstallString") ?? "").ToString().Trim();
                                        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(uninstall)) continue;

                                        bool isProtected = false;
                                        for (int k = 0; k < protectedKeywords.Length; k++)
                                        {
                                            if (name.IndexOf(protectedKeywords[k], StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                isProtected = true;
                                                break;
                                            }
                                        }
                                        if (isProtected) continue;

                                        long sizeKb = 0;
                                        object estObj = sk.GetValue("EstimatedSize");
                                        if (estObj != null) long.TryParse(estObj.ToString(), out sizeKb);
                                        double sizeMb = Math.Round(sizeKb / 1024.0, 1);
                                        if (sizeMb < 20.0) continue;

                                        string pub = (sk.GetValue("Publisher") ?? "Desenvolvedor").ToString().Trim();
                                        string loc = (sk.GetValue("InstallLocation") ?? "").ToString().Trim();

                                        if (!string.IsNullOrEmpty(driveRoot))
                                        {
                                            bool locMatches = !string.IsNullOrEmpty(loc) && PathMatchesDrive(loc, driveRoot);
                                            bool cmdMatches = string.IsNullOrEmpty(loc) && uninstall.IndexOf(driveRoot, StringComparison.OrdinalIgnoreCase) >= 0;
                                            bool fallbackSys = string.IsNullOrEmpty(loc) && isSystemDrive;
                                            if (!locMatches && !cmdMatches && !fallbackSys) continue;
                                        }

                                        if (!map.ContainsKey(name) || map[name].SizeMB < sizeMb)
                                        {
                                            map[name] = new InstalledProgramItem
                                            {
                                                Name = name,
                                                Publisher = pub,
                                                SizeMB = sizeMb,
                                                UninstallCommand = uninstall,
                                                InstallLocation = loc
                                            };
                                        }
                                    }
                                }
                                catch (Exception ex) { Debug.WriteLine("ScanInstalledPrograms.Sub: " + ex.Message); }
                            }
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("ScanInstalledPrograms: " + ex.Message); }
                }
            }

            return map.Values.OrderByDescending(p => p.SizeMB).Take(25).ToList();
        }

        private static List<LargeUserFileItem> ScanLargeUserFiles(string driveRoot)
        {
            List<LargeUserFileItem> found = new List<LargeUserFileItem>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var dirs = new[]
            {
                new { Tag = "Downloads", Path = System.IO.Path.Combine(userProfile, "Downloads") },
                new { Tag = "Vídeos",    Path = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) },
                new { Tag = "Área de Trabalho", Path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) },
                new { Tag = "Documentos", Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) }
            };

            long thresholdBytes = 100L * 1024L * 1024L; // >= 100 MB
            foreach (var d in dirs)
            {
                if (PathMatchesDrive(d.Path, driveRoot))
                {
                    ScanLargeFilesRecursive(d.Path, d.Tag, thresholdBytes, 0, found, seen);
                }
            }

            // On any non-system partition (e.g. D:\, E:\), scan top-level user directories (excluding OS/system folders)
            string sysRoot = NormalizeDriveRoot(System.IO.Path.GetPathRoot(Environment.SystemDirectory));
            if (!string.IsNullOrEmpty(driveRoot) && !string.Equals(driveRoot, sysRoot, StringComparison.OrdinalIgnoreCase) && Directory.Exists(driveRoot))
            {
                string[] skipFolders = new string[]
                {
                    "$RECYCLE.BIN", "SYSTEM VOLUME INFORMATION", "WINDOWS", "PROGRAM FILES",
                    "PROGRAM FILES (X86)", "PROGRAMDATA", "RECOVERY", "PERFLOGS", "MSOCACHE", "WINDOWSAPPS"
                };
                try
                {
                    foreach (string f in Directory.GetFiles(driveRoot))
                    {
                        try
                        {
                            FileInfo fi = new FileInfo(f);
                            if (fi.Length >= thresholdBytes && seen.Add(fi.FullName))
                            {
                                found.Add(new LargeUserFileItem
                                {
                                    FileName = fi.Name,
                                    FullPath = fi.FullName,
                                    SizeMB = Math.Round(fi.Length / 1048576.0, 1),
                                    FolderTag = driveRoot.TrimEnd('\\')
                                });
                            }
                        }
                        catch (Exception ex) { Debug.WriteLine("ScanLargeRoot.FI: " + ex.Message); }
                    }
                    foreach (string sub in Directory.GetDirectories(driveRoot))
                    {
                        string folderName = System.IO.Path.GetFileName(sub) ?? "";
                        bool skip = false;
                        for (int k = 0; k < skipFolders.Length; k++)
                        {
                            if (folderName.Equals(skipFolders[k], StringComparison.OrdinalIgnoreCase)) { skip = true; break; }
                        }
                        if (!skip)
                        {
                            ScanLargeFilesRecursive(sub, folderName, thresholdBytes, 0, found, seen);
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("ScanLargeRoot: " + ex.Message); }
            }

            return found.OrderByDescending(f => f.SizeMB).Take(25).ToList();
        }

        private static void ScanLargeFilesRecursive(string dir, string tag, long minBytes, int depth, List<LargeUserFileItem> results, HashSet<string> seen)
        {
            if (depth > 3 || string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.GetFiles(dir))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(f);
                        if (fi.Length >= minBytes && seen.Add(fi.FullName))
                        {
                            results.Add(new LargeUserFileItem
                            {
                                FileName = fi.Name,
                                FullPath = fi.FullName,
                                SizeMB = Math.Round(fi.Length / 1048576.0, 1),
                                FolderTag = tag
                            });
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("ScanLargeFiles.FI: " + ex.Message); }
                }
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    ScanLargeFilesRecursive(sub, tag, minBytes, depth + 1, results, seen);
                }
            }
            catch (Exception ex) { Debug.WriteLine("ScanLargeFilesRecursive: " + ex.Message); }
        }

        private static bool LaunchOfficialProgramUninstaller(string uninstallCmd)
        {
            if (string.IsNullOrWhiteSpace(uninstallCmd)) return false;
            try
            {
                Process.Start(new ProcessStartInfo("cmd.exe", "/c start \"\" " + uninstallCmd)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("LaunchOfficialProgramUninstaller: " + ex.Message);
                return false;
            }
        }
    }
}
