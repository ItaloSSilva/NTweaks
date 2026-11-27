using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Text;

namespace LunarHubApp
{
    public class SmartAttributeRow
    {
        public string IdHex { get; set; }
        public string Name { get; set; }
        public int Current { get; set; }
        public int Worst { get; set; }
        public int Threshold { get; set; }
        public long RawValue { get; set; }
        public string RawHex { get; set; }
        public string Status { get; set; }

        public SmartAttributeRow()
        {
            IdHex = "";
            Name = "";
            Current = -1;
            Worst = -1;
            Threshold = -1;
            RawValue = -1;
            RawHex = "";
            Status = "OK";
        }
    }

    public class SmartDiskInfo
    {
        public int Index { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Firmware { get; set; }
        public string InterfaceType { get; set; }
        public string MediaType { get; set; }
        public double SizeGB { get; set; }
        public string DriveLetters { get; set; }
        public string HealthStatus { get; set; }
        public int HealthPercent { get; set; }
        public int TemperatureC { get; set; }
        public int PowerOnHours { get; set; }
        public int PowerOnCount { get; set; }
        public long ReadErrors { get; set; }
        public long WriteErrors { get; set; }
        public int WearPercent { get; set; }
        public bool PredictFailure { get; set; }
        public bool HasRawSmart { get; set; }
        public string Note { get; set; }
        public List<SmartAttributeRow> Attributes { get; set; }

        public SmartDiskInfo()
        {
            Index = -1;
            Model = "";
            SerialNumber = "";
            Firmware = "";
            InterfaceType = "";
            MediaType = "";
            SizeGB = -1;
            DriveLetters = "";
            HealthStatus = "Indisponível";
            HealthPercent = -1;
            TemperatureC = -1;
            PowerOnHours = -1;
            PowerOnCount = -1;
            ReadErrors = -1;
            WriteErrors = -1;
            WearPercent = -1;
            PredictFailure = false;
            HasRawSmart = false;
            Note = "";
            Attributes = new List<SmartAttributeRow>();
        }
    }

    public partial class LunarWindow
    {
        private sealed class StoragePhysicalDiskRecord
        {
            public string DeviceId = "";
            public string ObjectId = "";
            public string FriendlyName = "";
            public string SerialNumber = "";
            public string FirmwareVersion = "";
            public int MediaType = 0;
            public int BusType = 0;
            public int HealthStatus = 5;
        }

        private sealed class StorageReliabilityRecord
        {
            public string DeviceId = "";
            public string ObjectId = "";
            public int TemperatureC = -1;
            public int PowerOnHours = -1;
            public int WearPercent = -1;
            public long ReadErrors = -1;
            public long WriteErrors = -1;
            public int PowerOnCount = -1;
        }

        private sealed class WmiSmartRawRecord
        {
            public string InstanceName = "";
            public bool HasPredictStatus = false;
            public bool PredictFailure = false;
            public byte[] VendorData = null;
            public byte[] VendorThresholds = null;
        }

        private List<SmartDiskInfo> CollectSmartDisks()
        {
            List<SmartDiskInfo> result = new List<SmartDiskInfo>();

            try
            {
                Dictionary<string, string> diskDriveLetters = BuildDiskDriveLettersMap();

                Dictionary<string, StoragePhysicalDiskRecord> physicalById = new Dictionary<string, StoragePhysicalDiskRecord>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, StoragePhysicalDiskRecord> physicalBySerial = new Dictionary<string, StoragePhysicalDiskRecord>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, StorageReliabilityRecord> reliabilityById = new Dictionary<string, StorageReliabilityRecord>(StringComparer.OrdinalIgnoreCase);
                bool storageCounterUnavailable = false;
                QueryWindowsStorageMetrics(physicalById, physicalBySerial, reliabilityById, out storageCounterUnavailable);

                Dictionary<string, WmiSmartRawRecord> wmiSmartByInstance = new Dictionary<string, WmiSmartRawRecord>(StringComparer.OrdinalIgnoreCase);
                bool wmiSmartAccessDenied = false;
                QueryWmiSmartTables(wmiSmartByInstance, out wmiSmartAccessDenied);

                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT Index, DeviceID, Model, SerialNumber, FirmwareRevision, InterfaceType, MediaType, Size, Status, PNPDeviceID FROM Win32_DiskDrive"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        SmartDiskInfo info = new SmartDiskInfo();

                        info.Index = SafeToInt(obj["Index"], -1);
                        string deviceId = SafeToString(obj["DeviceID"]);
                        string pnpId = SafeToString(obj["PNPDeviceID"]);
                        info.Model = SafeToString(obj["Model"]);
                        if (string.IsNullOrEmpty(info.Model)) info.Model = "Disco Físico";
                        info.SerialNumber = SafeToString(obj["SerialNumber"]);
                        info.Firmware = SafeToString(obj["FirmwareRevision"]);
                        string win32Interface = SafeToString(obj["InterfaceType"]);
                        string win32Media = SafeToString(obj["MediaType"]);
                        string win32Status = SafeToString(obj["Status"]);

                        long sizeBytes = SafeToLong(obj["Size"], -1);
                        if (sizeBytes > 0)
                        {
                            info.SizeGB = Math.Round(sizeBytes / (1024.0 * 1024.0 * 1024.0), 1);
                        }

                        string letters;
                        if (!string.IsNullOrEmpty(deviceId) && diskDriveLetters.TryGetValue(deviceId, out letters))
                        {
                            info.DriveLetters = letters;
                        }
                        else
                        {
                            info.DriveLetters = "—";
                        }

                        StoragePhysicalDiskRecord phys = FindPhysicalDiskRecord(info.Index, info.SerialNumber, physicalById, physicalBySerial);
                        if (phys != null)
                        {
                            if (string.IsNullOrEmpty(info.SerialNumber) && !string.IsNullOrEmpty(phys.SerialNumber))
                                info.SerialNumber = phys.SerialNumber;
                            if (string.IsNullOrEmpty(info.Firmware) && !string.IsNullOrEmpty(phys.FirmwareVersion))
                                info.Firmware = phys.FirmwareVersion;
                        }

                        info.InterfaceType = ResolveInterfaceType(phys, win32Interface, pnpId, info.Model);
                        info.MediaType = ResolveMediaType(phys, info.InterfaceType, win32Media, info.Model);

                        StorageReliabilityRecord rel = FindReliabilityRecord(info.Index, phys, reliabilityById);
                        bool hasReliability = false;
                        if (rel != null)
                        {
                            if (rel.TemperatureC >= 0) { info.TemperatureC = rel.TemperatureC; hasReliability = true; }
                            if (rel.PowerOnHours >= 0) { info.PowerOnHours = rel.PowerOnHours; hasReliability = true; }
                            if (rel.PowerOnCount >= 0) { info.PowerOnCount = rel.PowerOnCount; hasReliability = true; }
                            if (rel.ReadErrors >= 0) { info.ReadErrors = rel.ReadErrors; hasReliability = true; }
                            if (rel.WriteErrors >= 0) { info.WriteErrors = rel.WriteErrors; hasReliability = true; }
                            if (rel.WearPercent >= 0) { info.WearPercent = rel.WearPercent; hasReliability = true; }
                        }

                        WmiSmartRawRecord wmiRaw = FindWmiSmartRecord(pnpId, wmiSmartByInstance);
                        if (wmiRaw != null)
                        {
                            if (wmiRaw.HasPredictStatus && wmiRaw.PredictFailure)
                            {
                                info.PredictFailure = true;
                            }

                            if (wmiRaw.VendorData != null && wmiRaw.VendorData.Length >= 14)
                            {
                                ParseSmartAttributes(wmiRaw.VendorData, wmiRaw.VendorThresholds, info);
                            }
                        }

                        if (!info.HasRawSmart && hasReliability && info.Attributes.Count > 0)
                        {
                            info.HasRawSmart = true;
                        }

                        ComputeDiskHealthAndNote(info, phys, win32Status, hasReliability, wmiSmartAccessDenied || storageCounterUnavailable);
                        result.Add(info);
                    }
                }

                result = result.OrderBy(d => d.Index >= 0 ? d.Index : int.MaxValue).ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CollectSmartDisks: " + ex.Message);
            }

            return result;
        }

        private static Dictionary<string, string> BuildDiskDriveLettersMap()
        {
            Dictionary<string, string> driveToLetters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, List<string>> diskToPartitions = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, List<string>> partitionToLogicals = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (ManagementObjectSearcher s1 = new ManagementObjectSearcher("SELECT Antecedent, Dependent FROM Win32_DiskDriveToDiskPartition"))
                {
                    foreach (ManagementObject obj in s1.Get())
                    {
                        string diskId = ExtractWmiQuotedKey(SafeToString(obj["Antecedent"]));
                        string partId = ExtractWmiQuotedKey(SafeToString(obj["Dependent"]));
                        if (!string.IsNullOrEmpty(diskId) && !string.IsNullOrEmpty(partId))
                        {
                            List<string> list;
                            if (!diskToPartitions.TryGetValue(diskId, out list))
                            {
                                list = new List<string>();
                                diskToPartitions[diskId] = list;
                            }
                            if (!list.Contains(partId)) list.Add(partId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("BuildDiskDriveLettersMap.DiskToPartition: " + ex.Message);
            }

            try
            {
                using (ManagementObjectSearcher s2 = new ManagementObjectSearcher("SELECT Antecedent, Dependent FROM Win32_LogicalDiskToPartition"))
                {
                    foreach (ManagementObject obj in s2.Get())
                    {
                        string partId = ExtractWmiQuotedKey(SafeToString(obj["Antecedent"]));
                        string logicalId = ExtractWmiQuotedKey(SafeToString(obj["Dependent"]));
                        if (!string.IsNullOrEmpty(partId) && !string.IsNullOrEmpty(logicalId))
                        {
                            List<string> list;
                            if (!partitionToLogicals.TryGetValue(partId, out list))
                            {
                                list = new List<string>();
                                partitionToLogicals[partId] = list;
                            }
                            if (!list.Contains(logicalId)) list.Add(logicalId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("BuildDiskDriveLettersMap.LogicalToPartition: " + ex.Message);
            }

            foreach (KeyValuePair<string, List<string>> kvp in diskToPartitions)
            {
                List<string> letters = new List<string>();
                foreach (string partId in kvp.Value)
                {
                    List<string> logicals;
                    if (partitionToLogicals.TryGetValue(partId, out logicals))
                    {
                        foreach (string log in logicals)
                        {
                            if (!letters.Contains(log)) letters.Add(log);
                        }
                    }
                }
                if (letters.Count > 0)
                {
                    letters.Sort(StringComparer.OrdinalIgnoreCase);
                    driveToLetters[kvp.Key] = string.Join(", ", letters.ToArray());
                }
            }

            return driveToLetters;
        }

        private static void QueryWindowsStorageMetrics(
            Dictionary<string, StoragePhysicalDiskRecord> physicalById,
            Dictionary<string, StoragePhysicalDiskRecord> physicalBySerial,
            Dictionary<string, StorageReliabilityRecord> reliabilityById,
            out bool counterUnavailable)
        {
            counterUnavailable = false;
            ManagementScope storageScope = null;

            try
            {
                storageScope = new ManagementScope(@"\\.\root\Microsoft\Windows\Storage");
                storageScope.Connect();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWindowsStorageMetrics.Connect: " + ex.Message);
                counterUnavailable = true;
                return;
            }

            try
            {
                ObjectQuery pdQuery = new ObjectQuery("SELECT ObjectId, DeviceId, FriendlyName, SerialNumber, FirmwareVersion, MediaType, BusType, HealthStatus FROM MSFT_PhysicalDisk");
                using (ManagementObjectSearcher pdSearcher = new ManagementObjectSearcher(storageScope, pdQuery))
                {
                    foreach (ManagementObject obj in pdSearcher.Get())
                    {
                        StoragePhysicalDiskRecord rec = new StoragePhysicalDiskRecord();
                        rec.ObjectId = SafeToString(obj["ObjectId"]);
                        rec.DeviceId = SafeToString(obj["DeviceId"]);
                        rec.FriendlyName = SafeToString(obj["FriendlyName"]);
                        rec.SerialNumber = SafeToString(obj["SerialNumber"]);
                        rec.FirmwareVersion = SafeToString(obj["FirmwareVersion"]);
                        rec.MediaType = SafeToInt(obj["MediaType"], 0);
                        rec.BusType = SafeToInt(obj["BusType"], 0);
                        rec.HealthStatus = SafeToInt(obj["HealthStatus"], 5);

                        if (!string.IsNullOrEmpty(rec.DeviceId))
                            physicalById[rec.DeviceId] = rec;
                        if (!string.IsNullOrEmpty(rec.SerialNumber))
                            physicalBySerial[NormalizeSerial(rec.SerialNumber)] = rec;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWindowsStorageMetrics.PhysicalDisk: " + ex.Message);
            }

            try
            {
                ObjectQuery rcQuery = new ObjectQuery("SELECT DeviceId, ObjectId, Temperature, PowerOnHours, Wear, ReadErrorsTotal, WriteErrorsTotal, StartStopCycleCount FROM MSFT_StorageReliabilityCounter");
                using (ManagementObjectSearcher rcSearcher = new ManagementObjectSearcher(storageScope, rcQuery))
                {
                    foreach (ManagementObject obj in rcSearcher.Get())
                    {
                        StorageReliabilityRecord rec = ReadReliabilityObject(obj);
                        if (!string.IsNullOrEmpty(rec.DeviceId))
                            reliabilityById[rec.DeviceId] = rec;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWindowsStorageMetrics.ReliabilityCounter: " + ex.Message);
                counterUnavailable = true;
            }

            // Fallback association walk if direct DeviceId query yielded nothing for known disks
            if (reliabilityById.Count == 0 && physicalById.Count > 0)
            {
                try
                {
                    ObjectQuery assocQuery = new ObjectQuery("SELECT SourceDisk, StorageReliabilityCounter FROM MSFT_PhysicalDiskToStorageReliabilityCounter");
                    using (ManagementObjectSearcher assocSearcher = new ManagementObjectSearcher(storageScope, assocQuery))
                    {
                        foreach (ManagementObject link in assocSearcher.Get())
                        {
                            string srcPath = SafeToString(link["SourceDisk"]);
                            string dstPath = SafeToString(link["StorageReliabilityCounter"]);
                            if (string.IsNullOrEmpty(dstPath)) continue;

                            using (ManagementObject rcObj = new ManagementObject(storageScope, new ManagementPath(dstPath), null))
                            {
                                rcObj.Get();
                                StorageReliabilityRecord rec = ReadReliabilityObject(rcObj);
                                string key = !string.IsNullOrEmpty(rec.DeviceId) ? rec.DeviceId : ExtractDeviceIdFromPath(srcPath);
                                if (!string.IsNullOrEmpty(key))
                                {
                                    rec.DeviceId = key;
                                    reliabilityById[key] = rec;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("QueryWindowsStorageMetrics.ReliabilityAssoc: " + ex.Message);
                    counterUnavailable = true;
                }
            }
        }

        private static StorageReliabilityRecord ReadReliabilityObject(ManagementBaseObject obj)
        {
            StorageReliabilityRecord rec = new StorageReliabilityRecord();
            rec.DeviceId = SafeToString(obj["DeviceId"]);
            rec.ObjectId = SafeToString(obj["ObjectId"]);

            int temp = SafeToInt(obj["Temperature"], -1);
            if (temp > 0 && temp < 150) rec.TemperatureC = temp;

            int hours = SafeToInt(obj["PowerOnHours"], -1);
            if (hours >= 0) rec.PowerOnHours = hours;

            int wear = SafeToInt(obj["Wear"], -1);
            if (wear >= 0 && wear <= 100) rec.WearPercent = wear;

            long rErr = SafeToLong(obj["ReadErrorsTotal"], -1);
            if (rErr >= 0) rec.ReadErrors = rErr;

            long wErr = SafeToLong(obj["WriteErrorsTotal"], -1);
            if (wErr >= 0) rec.WriteErrors = wErr;

            int cycles = SafeToInt(obj["StartStopCycleCount"], -1);
            if (cycles >= 0) rec.PowerOnCount = cycles;

            return rec;
        }

        private static void QueryWmiSmartTables(
            Dictionary<string, WmiSmartRawRecord> wmiSmartByInstance,
            out bool accessDenied)
        {
            accessDenied = false;
            ManagementScope wmiScope = null;

            try
            {
                wmiScope = new ManagementScope(@"\\.\root\wmi");
                wmiScope.Connect();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWmiSmartTables.Connect: " + ex.Message);
                accessDenied = true;
                return;
            }

            try
            {
                using (ManagementObjectSearcher sStatus = new ManagementObjectSearcher(
                    wmiScope, new ObjectQuery("SELECT InstanceName, PredictFailure FROM MSStorageDriver_FailurePredictStatus")))
                {
                    foreach (ManagementObject obj in sStatus.Get())
                    {
                        string inst = SafeToString(obj["InstanceName"]);
                        if (string.IsNullOrEmpty(inst)) continue;

                        WmiSmartRawRecord rec = GetOrCreateWmiSmartRecord(wmiSmartByInstance, inst);
                        rec.HasPredictStatus = true;
                        rec.PredictFailure = SafeToBool(obj["PredictFailure"], false);
                    }
                }
            }
            catch (ManagementException mex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictStatus: " + mex.Message);
                if (mex.ErrorCode == ManagementStatus.AccessDenied) accessDenied = true;
            }
            catch (UnauthorizedAccessException uex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictStatus.Unauth: " + uex.Message);
                accessDenied = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictStatus: " + ex.Message);
            }

            try
            {
                using (ManagementObjectSearcher sData = new ManagementObjectSearcher(
                    wmiScope, new ObjectQuery("SELECT InstanceName, VendorSpecific FROM MSStorageDriver_FailurePredictData")))
                {
                    foreach (ManagementObject obj in sData.Get())
                    {
                        string inst = SafeToString(obj["InstanceName"]);
                        if (string.IsNullOrEmpty(inst)) continue;

                        WmiSmartRawRecord rec = GetOrCreateWmiSmartRecord(wmiSmartByInstance, inst);
                        rec.VendorData = obj["VendorSpecific"] as byte[];
                    }
                }
            }
            catch (ManagementException mex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictData: " + mex.Message);
                if (mex.ErrorCode == ManagementStatus.AccessDenied) accessDenied = true;
            }
            catch (UnauthorizedAccessException uex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictData.Unauth: " + uex.Message);
                accessDenied = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictData: " + ex.Message);
            }

            try
            {
                using (ManagementObjectSearcher sThresh = new ManagementObjectSearcher(
                    wmiScope, new ObjectQuery("SELECT InstanceName, VendorSpecific FROM MSStorageDriver_FailurePredictThresholds")))
                {
                    foreach (ManagementObject obj in sThresh.Get())
                    {
                        string inst = SafeToString(obj["InstanceName"]);
                        if (string.IsNullOrEmpty(inst)) continue;

                        WmiSmartRawRecord rec = GetOrCreateWmiSmartRecord(wmiSmartByInstance, inst);
                        rec.VendorThresholds = obj["VendorSpecific"] as byte[];
                    }
                }
            }
            catch (ManagementException mex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictThresholds: " + mex.Message);
                if (mex.ErrorCode == ManagementStatus.AccessDenied) accessDenied = true;
            }
            catch (UnauthorizedAccessException uex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictThresholds.Unauth: " + uex.Message);
                accessDenied = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("QueryWmiSmartTables.PredictThresholds: " + ex.Message);
            }
        }

        private static WmiSmartRawRecord GetOrCreateWmiSmartRecord(Dictionary<string, WmiSmartRawRecord> map, string instanceName)
        {
            WmiSmartRawRecord rec;
            if (!map.TryGetValue(instanceName, out rec))
            {
                rec = new WmiSmartRawRecord();
                rec.InstanceName = instanceName;
                map[instanceName] = rec;
            }
            return rec;
        }

        private static void ParseSmartAttributes(byte[] data, byte[] thresholdData, SmartDiskInfo info)
        {
            Dictionary<byte, int> thresholds = new Dictionary<byte, int>();
            if (thresholdData != null && thresholdData.Length >= 14)
            {
                for (int i = 0; i < 30; i++)
                {
                    int off = 2 + (i * 12);
                    if (off + 1 >= thresholdData.Length) break;
                    byte tid = thresholdData[off];
                    if (tid == 0) continue;
                    thresholds[tid] = (int)thresholdData[off + 1];
                }
            }

            for (int i = 0; i < 30; i++)
            {
                int off = 2 + (i * 12);
                if (off + 10 >= data.Length) break;

                byte id = data[off];
                if (id == 0) continue;

                int current = (int)data[off + 3];
                int worst = (int)data[off + 4];
                int threshold = 0;
                int th;
                if (thresholds.TryGetValue(id, out th))
                {
                    threshold = th;
                }

                long raw = 0;
                for (int b = 0; b < 6; b++)
                {
                    raw |= ((long)data[off + 5 + b]) << (8 * b);
                }

                StringBuilder hexSb = new StringBuilder(12);
                for (int b = 5; b >= 0; b--)
                {
                    hexSb.Append(data[off + 5 + b].ToString("X2", CultureInfo.InvariantCulture));
                }

                string status = EvaluateAttributeStatus(id, current, threshold, raw);

                SmartAttributeRow row = new SmartAttributeRow();
                row.IdHex = id.ToString("X2", CultureInfo.InvariantCulture);
                row.Name = GetSmartAttributeName(id);
                row.Current = current;
                row.Worst = worst;
                row.Threshold = threshold;
                row.RawValue = raw;
                row.RawHex = hexSb.ToString();
                row.Status = status;

                info.Attributes.Add(row);

                // Enrich missing telemetry fields with honest SMART attribute values
                if ((id == 0xC2 || id == 0xBE) && info.TemperatureC < 0)
                {
                    int tempByte = (int)(raw & 0xFFL);
                    if (tempByte > 0 && tempByte < 130)
                    {
                        info.TemperatureC = tempByte;
                    }
                    else if (id == 0xBE && current > 0 && current < 100)
                    {
                        int derivedTemp = 100 - current;
                        if (derivedTemp > 0 && derivedTemp < 130) info.TemperatureC = derivedTemp;
                    }
                }
                else if (id == 0x09 && info.PowerOnHours < 0)
                {
                    long hours = raw & 0xFFFFFFFFL;
                    if (hours >= 0 && hours <= int.MaxValue) info.PowerOnHours = (int)hours;
                }
                else if (id == 0x0C && info.PowerOnCount < 0)
                {
                    long count = raw & 0xFFFFFFFFL;
                    if (count >= 0 && count <= int.MaxValue) info.PowerOnCount = (int)count;
                }
                else if (id == 0x01 && info.ReadErrors < 0)
                {
                    info.ReadErrors = raw;
                }
            }

            if (info.Attributes.Count > 0)
            {
                info.HasRawSmart = true;
            }
        }

        private static string EvaluateAttributeStatus(byte id, int current, int threshold, long raw)
        {
            if (threshold > 0 && current <= threshold)
            {
                return "Crítico";
            }

            if (id == 0xC5 || id == 0xC6)
            {
                if (raw > 0) return "Crítico";
            }
            else if (id == 0x05)
            {
                if (raw > 10) return "Crítico";
                if (raw > 0) return "Alerta";
            }
            else if (id == 0xBB && raw > 0)
            {
                return "Alerta";
            }
            else if (id == 0xC7 && raw > 10)
            {
                return "Alerta";
            }

            if (threshold > 0 && current <= threshold + 10)
            {
                return "Alerta";
            }

            return "OK";
        }

        private static string GetSmartAttributeName(byte id)
        {
            switch (id)
            {
                case 0x01: return "Read Error Rate";
                case 0x05: return "Reallocated Sectors Count";
                case 0x09: return "Power-On Hours";
                case 0x0A: return "Spin Retry Count";
                case 0x0C: return "Power Cycle Count";
                case 0xAB: return "Program Fail Count";
                case 0xAC: return "Erase Fail Count";
                case 0xAD: return "Wear Leveling Count";
                case 0xAE: return "Unexpected Power Loss Count";
                case 0xB7: return "SATA Downshift Count";
                case 0xBB: return "Reported Uncorrectable Errors";
                case 0xBC: return "Command Timeout";
                case 0xBE: return "Airflow Temperature";
                case 0xC2: return "Temperature";
                case 0xC4: return "Reallocation Event Count";
                case 0xC5: return "Current Pending Sector Count";
                case 0xC6: return "Uncorrectable Sector Count";
                case 0xC7: return "UltraDMA CRC Error Count";
                case 0xE7: return "SSD Life Left";
                case 0xE9: return "Media Wearout Indicator";
                case 0xF1: return "Total Host Writes";
                case 0xF2: return "Total Host Reads";
                default: return string.Format(CultureInfo.InvariantCulture, "SMART Attribute 0x{0:X2}", id);
            }
        }

        private static void ComputeDiskHealthAndNote(
            SmartDiskInfo info,
            StoragePhysicalDiskRecord phys,
            string win32Status,
            bool hasReliability,
            bool hadAccessOrCounterIssue)
        {
            // 1. Honest HealthPercent calculation
            if (info.WearPercent >= 0)
            {
                info.HealthPercent = Math.Max(0, Math.Min(100, 100 - info.WearPercent));
            }
            else
            {
                SmartAttributeRow lifeAttr = info.Attributes.FirstOrDefault(a => a.IdHex == "E7")
                    ?? info.Attributes.FirstOrDefault(a => a.IdHex == "E9");
                if (lifeAttr != null && lifeAttr.Current >= 0)
                {
                    info.HealthPercent = Math.Max(0, Math.Min(100, lifeAttr.Current));
                }
            }

            // 2. Baseline status from Windows Storage / Win32_DiskDrive
            string status = "Indisponível";
            if (phys != null)
            {
                if (phys.HealthStatus == 0) status = "Saudável";
                else if (phys.HealthStatus == 1) status = "Alerta";
                else if (phys.HealthStatus == 2) status = "Crítico";
            }
            if (status == "Indisponível" && !string.IsNullOrEmpty(win32Status))
            {
                if (win32Status.Equals("OK", StringComparison.OrdinalIgnoreCase)) status = "Saudável";
                else if (win32Status.Equals("Pred Fail", StringComparison.OrdinalIgnoreCase)) status = "Crítico";
                else if (win32Status.Equals("Degraded", StringComparison.OrdinalIgnoreCase)) status = "Alerta";
            }

            // 3. Escalate based on PredictFailure or critical SMART attributes (05/C5/C6)
            bool hasCriticalAttr = false;
            bool hasWarningAttr = false;
            foreach (SmartAttributeRow attr in info.Attributes)
            {
                if (attr.IdHex == "C5" || attr.IdHex == "C6")
                {
                    if (attr.RawValue > 0) hasCriticalAttr = true;
                }
                else if (attr.IdHex == "05")
                {
                    if (attr.RawValue > 10) hasCriticalAttr = true;
                    else if (attr.RawValue > 0) hasWarningAttr = true;
                }

                if (attr.Status == "Crítico") hasCriticalAttr = true;
                else if (attr.Status == "Alerta") hasWarningAttr = true;
            }

            if (info.PredictFailure || hasCriticalAttr || status == "Crítico")
            {
                status = "Crítico";
            }
            else if (hasWarningAttr || status == "Alerta")
            {
                status = "Alerta";
            }
            else if (info.HealthPercent >= 0)
            {
                if (info.HealthPercent <= 10) status = "Crítico";
                else if (info.HealthPercent <= 30) status = "Alerta";
                else if (status == "Indisponível") status = "Saudável";
            }
            else if (info.HasRawSmart && status == "Indisponível")
            {
                status = "Saudável";
            }

            info.HealthStatus = status;

            // 4. Honest Note when raw SMART / ReliabilityCounter sensors are unavailable
            if (!info.HasRawSmart && (!hasReliability || (info.TemperatureC < 0 && info.PowerOnHours < 0 && info.WearPercent < 0)))
            {
                if (hadAccessOrCounterIssue || info.TemperatureC < 0)
                {
                    info.Note = "Execute como Administrador para leitura completa dos sensores S.M.A.R.T. (temperatura, horas e desgaste).";
                }
            }
        }

        private static StoragePhysicalDiskRecord FindPhysicalDiskRecord(
            int diskIndex,
            string serial,
            Dictionary<string, StoragePhysicalDiskRecord> byId,
            Dictionary<string, StoragePhysicalDiskRecord> bySerial)
        {
            StoragePhysicalDiskRecord rec;
            if (diskIndex >= 0 && byId.TryGetValue(diskIndex.ToString(CultureInfo.InvariantCulture), out rec))
            {
                return rec;
            }
            string normSerial = NormalizeSerial(serial);
            if (!string.IsNullOrEmpty(normSerial) && bySerial.TryGetValue(normSerial, out rec))
            {
                return rec;
            }
            return null;
        }

        private static StorageReliabilityRecord FindReliabilityRecord(
            int diskIndex,
            StoragePhysicalDiskRecord phys,
            Dictionary<string, StorageReliabilityRecord> reliabilityById)
        {
            StorageReliabilityRecord rec;
            if (phys != null && !string.IsNullOrEmpty(phys.DeviceId) && reliabilityById.TryGetValue(phys.DeviceId, out rec))
            {
                return rec;
            }
            if (diskIndex >= 0 && reliabilityById.TryGetValue(diskIndex.ToString(CultureInfo.InvariantCulture), out rec))
            {
                return rec;
            }
            return null;
        }

        private static WmiSmartRawRecord FindWmiSmartRecord(string pnpDeviceId, Dictionary<string, WmiSmartRawRecord> wmiMap)
        {
            if (string.IsNullOrEmpty(pnpDeviceId) || wmiMap.Count == 0) return null;

            string normPnp = pnpDeviceId.Trim().ToUpperInvariant();
            foreach (KeyValuePair<string, WmiSmartRawRecord> kvp in wmiMap)
            {
                string inst = kvp.Key.Trim().ToUpperInvariant();
                if (inst == normPnp || inst.StartsWith(normPnp + "_", StringComparison.Ordinal))
                {
                    return kvp.Value;
                }

                int lastUnderscore = inst.LastIndexOf('_');
                if (lastUnderscore > 0)
                {
                    string instBase = inst.Substring(0, lastUnderscore);
                    if (instBase == normPnp) return kvp.Value;
                }
            }
            return null;
        }

        private static string ResolveInterfaceType(
            StoragePhysicalDiskRecord phys,
            string win32Interface,
            string pnpId,
            string model)
        {
            if (phys != null && phys.BusType > 0)
            {
                switch (phys.BusType)
                {
                    case 17: return "NVMe";
                    case 11: return "SATA";
                    case 7: return "USB";
                    case 3: return "ATA";
                    case 8: return "RAID";
                    case 10: return "SAS";
                    case 12: return "SD";
                    case 13: return "MMC";
                    case 14:
                    case 15:
                    case 16: return "Virtual";
                }
            }

            if (ContainsIgnoreCase(pnpId, "NVME") || ContainsIgnoreCase(model, "NVME"))
                return "NVMe";
            if (ContainsIgnoreCase(win32Interface, "USB"))
                return "USB";
            if (ContainsIgnoreCase(win32Interface, "IDE") || ContainsIgnoreCase(win32Interface, "SCSI"))
                return "SATA";
            if (!string.IsNullOrEmpty(win32Interface))
                return win32Interface;

            return "Desconhecido";
        }

        private static string ResolveMediaType(
            StoragePhysicalDiskRecord phys,
            string interfaceType,
            string win32Media,
            string model)
        {
            if (phys != null)
            {
                if (phys.MediaType == 3) return "HDD";
                if (phys.MediaType == 4 || phys.MediaType == 5)
                {
                    return string.Equals(interfaceType, "NVMe", StringComparison.OrdinalIgnoreCase)
                        ? "NVMe SSD"
                        : "SATA SSD";
                }
            }

            if (string.Equals(interfaceType, "NVMe", StringComparison.OrdinalIgnoreCase))
                return "NVMe SSD";
            if (ContainsIgnoreCase(model, "SSD") || ContainsIgnoreCase(model, "SOLID STATE") || ContainsIgnoreCase(win32Media, "SSD"))
                return "SATA SSD";
            if (ContainsIgnoreCase(win32Media, "Fixed hard disk") || ContainsIgnoreCase(model, "HDD") || ContainsIgnoreCase(model, "WDC") || (!string.IsNullOrEmpty(model) && model.StartsWith("ST", StringComparison.OrdinalIgnoreCase)))
                return "HDD";

            return "SSD / Disco";
        }

        private static string ExtractWmiQuotedKey(string wmiPath)
        {
            if (string.IsNullOrEmpty(wmiPath)) return "";
            int eq = wmiPath.IndexOf('=');
            if (eq < 0 || eq + 1 >= wmiPath.Length) return "";
            string val = wmiPath.Substring(eq + 1).Trim();
            if (val.Length >= 2 && val[0] == '"' && val[val.Length - 1] == '"')
            {
                val = val.Substring(1, val.Length - 2);
            }
            return val.Replace(@"\\", @"\");
        }

        private static string ExtractDeviceIdFromPath(string wmiPath)
        {
            if (string.IsNullOrEmpty(wmiPath)) return "";
            string marker = "DeviceId=\"";
            int idx = wmiPath.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return "";
            int start = idx + marker.Length;
            int end = wmiPath.IndexOf('"', start);
            if (end <= start) return "";
            return wmiPath.Substring(start, end - start);
        }

        private static string NormalizeSerial(string serial)
        {
            if (string.IsNullOrEmpty(serial)) return "";
            return serial.Replace(" ", "").Replace("-", "").Replace("_", "").Trim().ToUpperInvariant();
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(value)) return false;
            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string SafeToString(object val)
        {
            return val == null ? "" : val.ToString().Trim();
        }

        private static int SafeToInt(object val, int fallback)
        {
            if (val == null) return fallback;
            try { return Convert.ToInt32(val, CultureInfo.InvariantCulture); }
            catch (Exception ex)
            {
                Debug.WriteLine("SafeToInt: " + ex.Message);
                return fallback;
            }
        }

        private static long SafeToLong(object val, long fallback)
        {
            if (val == null) return fallback;
            try { return Convert.ToInt64(val, CultureInfo.InvariantCulture); }
            catch (Exception ex)
            {
                Debug.WriteLine("SafeToLong: " + ex.Message);
                return fallback;
            }
        }

        private static bool SafeToBool(object val, bool fallback)
        {
            if (val == null) return fallback;
            try { return Convert.ToBoolean(val, CultureInfo.InvariantCulture); }
            catch (Exception ex)
            {
                Debug.WriteLine("SafeToBool: " + ex.Message);
                return fallback;
            }
        }
    }
}
