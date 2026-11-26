using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        // ==========================================
        // NATIVE KERNEL & PSAPI IMPORTS FOR REAL AUDITING
        // ==========================================
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtQueryTimerResolution(out uint MinimumResolution, out uint MaximumResolution, out uint CurrentResolution);

        [DllImport("psapi.dll")]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        private double GetLiveKernelTimerResolutionMs()
        {
            try
            {
                uint min, max, cur;
                if (NtQueryTimerResolution(out min, out max, out cur) == 0 && cur > 0)
                {
                    return Math.Round(cur / 10000.0, 2);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetLiveKernelTimerResolutionMs: " + ex.Message);
            }
            return -1;
        }

        private long GetLivePingToCloudflareMs()
        {
            try
            {
                using (Ping p = new Ping())
                {
                    PingReply rep = p.Send("1.1.1.1", 900);
                    if (rep != null && rep.Status == IPStatus.Success)
                        return Math.Max(1, rep.RoundtripTime);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetLivePingToCloudflareMs: " + ex.Message);
            }
            return -1;
        }

        private static string SanitizeCmdArg(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            StringBuilder sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '&' || c == '|' || c == ';' || c == '>' || c == '<' ||
                    c == '^' || c == '%' || c == '\r' || c == '\n' || c == '"')
                {
                    continue;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static int RunHiddenCmdExitCode(string file, string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(file, args)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return -1;
                    if (!p.WaitForExit(timeoutMs))
                    {
                        try { p.Kill(); }
                        catch (Exception kex) { Debug.WriteLine("RunHiddenCmdExitCode.Kill: " + kex.Message); }
                        Debug.WriteLine("RunHiddenCmdExitCode timeout (" + timeoutMs + "ms): " + file + " " + args);
                        return -1;
                    }
                    return p.ExitCode;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RunHiddenCmdExitCode(" + file + "): " + ex.Message);
                return -1;
            }
        }

        private static int RunHiddenCmdExitCode(string command, int timeoutMs)
        {
            return RunHiddenCmdExitCode("cmd.exe", "/c " + command, timeoutMs);
        }

        private static void RunHiddenCmd(string file, string args)
        {
            RunHiddenCmdExitCode(file, args, 30000);
        }

        private static void RunHiddenCmd(string command)
        {
            RunHiddenCmdExitCode("cmd.exe", "/c " + command, 30000);
        }
    }
}
