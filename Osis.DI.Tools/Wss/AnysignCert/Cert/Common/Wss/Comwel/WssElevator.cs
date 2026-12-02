using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel
{
    class WssElevator
    {
        public static void Elevate()
        {
            if (!IsAnysignInstalled())
                throw new Exception("anysign4pc launcher service not exist. please reinstall anysign4pc");

            string filePath = GetAnySign4PCLauncherDir() + "\\AnySign4PC.exe";

            if (!IsAnysign4PCProcessRunning())
            {
                StartAnysign4PCProcess(filePath, "port=10530;port_s=10531;no_shut=1");
            }
            else if (IsCurrentProcessElevated() != IsElevatedProcess("AnySign4PC.exe"))
            {
                CloseAnysign4PCProcess();
                StartAnysign4PCProcess(filePath, "port=10530;port_s=10531;no_shut=1");
            }
        }

        public static bool IsCurrentProcessElevated()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        public static bool IsElevatedProcess(string processName)
        {
            var process = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(processName)).FirstOrDefault();
            if (process == null) return false;

            IntPtr hProcess = NativeMethods.OpenProcess(0x1000, false, process.Id);
            if (!NativeMethods.OpenProcessToken(hProcess, 8, out IntPtr hToken)) return false;

            NativeMethods.TOKEN_ELEVATION elevation = new NativeMethods.TOKEN_ELEVATION();
            int size = Marshal.SizeOf(elevation);
            NativeMethods.GetTokenInformation(hToken, 20, ref elevation, size, out int retLen);

            NativeMethods.CloseHandle(hProcess);
            NativeMethods.CloseHandle(hToken);

            return elevation.TokenIsElevated != 0;
        }

        public static void CloseAnysign4PCProcess()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "taskkill",
                    Arguments = "/IM AnySign4PC.exe /F",
                    UseShellExecute = false,
                    CreateNoWindow = true
                })?.WaitForExit();
            }
            catch (Exception ex)
            {
                throw new Exception("AnySign4PC 프로세스 종료 중 오류 발생: " + ex.Message, ex);
            }
        }

        public static bool IsAnysign4PCProcessRunning()
        {
            return Process.GetProcessesByName("AnySign4PC").Any();
        }

        public static void StartAnysign4PCProcess(string filePath, string arguments)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("파일이 존재하지 않습니다: " + filePath);

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c start \"\" \"{filePath}\" {arguments}",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex)
            {
                throw new Exception("AnySign4PC 실행 중 오류 발생: " + ex.Message, ex);
            }
        }

        public static bool IsAnysignInstalled()
        {
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\AnySign4PC"))
            {
                return key != null;
            }
        }

        public static string GetAnySign4PCLauncherDir()
        {
            string defaultPath = @"C:\\Program Files (x86)\\SoftForum\\XecureWeb\\AnySign\\dll";
            if (Directory.Exists(defaultPath))
            {
                return defaultPath;
            }

            try
            {
                Process process = new Process();
                process.StartInfo.FileName = "sc";
                process.StartInfo.Arguments = "qc \"AnySign4PC Launcher\"";
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                foreach (var line in output.Split('\n'))
                {
                    if (line.Trim().StartsWith("BINARY_PATH_NAME", StringComparison.OrdinalIgnoreCase))
                    {
                        string path = line.Split(new[] { ':' }, 2)[1].Trim().Trim('"');
                        if (File.Exists(path))
                        {
                            return Path.GetDirectoryName(path);
                        }
                    }
                }
            }
            catch
            {
                // fallback 무시
            }

            throw new Exception("AnySign4PC Launcher 경로 검색 실패");
        }

        private static class NativeMethods
        {
            [DllImport("advapi32", SetLastError = true)]
            public static extern bool OpenProcessToken(IntPtr ProcessHandle, int DesiredAccess, out IntPtr TokenHandle);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

            [DllImport("advapi32.dll", SetLastError = true)]
            public static extern bool GetTokenInformation(IntPtr TokenHandle, int TokenInformationClass, ref TOKEN_ELEVATION TokenInformation, int TokenInformationLength, out int ReturnLength);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool CloseHandle(IntPtr hObject);

            [StructLayout(LayoutKind.Sequential)]
            public struct TOKEN_ELEVATION
            {
                public int TokenIsElevated;
            }
        }
    }
}
