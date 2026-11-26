using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using LunarHubApp;

namespace LunarHubTests
{
    public class SmokeTest
    {
        private static int failures = 0;

        private static void AssertTrue(bool condition, string message)
        {
            if (!condition)
            {
                Console.Error.WriteLine("[FAIL] " + message);
                failures++;
            }
            else
            {
                Console.WriteLine("[PASS] " + message);
            }
        }

        public static int Main(string[] args)
        {
            string baseDir = (args != null && args.Length > 0 && !string.IsNullOrEmpty(args[0]))
                ? args[0]
                : AppDomain.CurrentDomain.BaseDirectory;

            string exePath = Path.Combine(baseDir, "NTweaks.exe");
            string icoPath = Path.Combine(baseDir, "NTweaks.ico");

            // (a) Verify build artifacts exist
            AssertTrue(File.Exists(exePath), "NTweaks.exe exists at " + exePath);
            AssertTrue(File.Exists(icoPath), "NTweaks.ico exists at " + icoPath);

            // (b) Verify HardwareSnapshot & TweakDefinition invariants
            HardwareSnapshot snap = new HardwareSnapshot();
            AssertTrue(snap.CpuCores == 8 && snap.GpuVramGB == 8, "HardwareSnapshot default metrics initialized");

            snap.SystemManufacturer = "ASUS";
            snap.SystemModel = "ROG Strix";
            AssertTrue(snap.GetCleanModel() == "ASUS ROG Strix", "HardwareSnapshot.GetCleanModel() formats valid OEM model");

            snap.SystemManufacturer = "To Be Filled By O.E.M.";
            snap.BoardName = "B550M";
            AssertTrue(snap.GetCleanModel() == "B550M", "HardwareSnapshot.GetCleanModel() falls back to BoardName on OEM placeholder");

            snap.OsCaption = "Microsoft Windows 11 Pro";
            snap.OsDisplayVersion = "23H2";
            snap.OsBuild = "22631";
            string winLabel = snap.GetWindowsLabel();
            AssertTrue(winLabel.IndexOf("Windows 11 Pro", StringComparison.Ordinal) >= 0 && winLabel.IndexOf("22631", StringComparison.Ordinal) >= 0,
                "HardwareSnapshot.GetWindowsLabel() includes OS and build");

            TweakDefinition tweak = new TweakDefinition("test_id", "Sistema", "Test Tweak", "Test Description", true, false);
            AssertTrue(tweak.Id == "test_id" && tweak.InStandard && !tweak.InAdvanced,
                "TweakDefinition constructor populates fields");

            // (c) Launch NTweaks.exe and verify it stays alive >= 2 seconds without WPF XAML crash
            if (File.Exists(exePath))
            {
                Process proc = null;
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(exePath);
                    psi.WorkingDirectory = baseDir;
                    proc = Process.Start(psi);
                    Thread.Sleep(2000);
                    bool alive = (proc != null && !proc.HasExited);
                    Console.WriteLine("ALIVE=" + alive);
                    AssertTrue(alive, "NTweaks.exe stayed alive for >= 2 seconds");
                }
                catch (Exception ex)
                {
                    AssertTrue(false, "Failed to launch NTweaks.exe: " + ex.Message);
                }
                finally
                {
                    if (proc != null && !proc.HasExited)
                    {
                        try
                        {
                            proc.Kill();
                            proc.WaitForExit(3000);
                        }
                        catch { }
                    }
                    if (proc != null)
                    {
                        proc.Dispose();
                    }
                }
            }

            if (failures > 0)
            {
                Console.Error.WriteLine("SmokeTest finished with " + failures + " failure(s).");
                return 1;
            }

            Console.WriteLine("SmokeTest passed.");
            return 0;
        }
    }
}
