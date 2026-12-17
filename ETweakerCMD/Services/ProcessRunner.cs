using System.Diagnostics;

namespace ETweakerCMD.Services;

public static class ProcessRunner
{
    public static void RunHidden(string fileName, string arguments, int timeoutMs = 10000)
    {
        if (!OperatingSystem.IsWindows()) return;
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var process = Process.Start(psi);
            process?.WaitForExit(timeoutMs);
        }
        catch
        {
            // Здесь можно подключить логирование ошибок
        }
    }

    public static string RunAndReadOutput(string fileName, string arguments, int timeoutMs = 8000)
    {
        if (!OperatingSystem.IsWindows()) return string.Empty;
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };
            using var process = Process.Start(psi);
            if (process is null) return string.Empty;

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(timeoutMs);
            return output;
        }
        catch
        {
            return string.Empty;
        }
    }
}