using System.Diagnostics;

namespace ArchiveService.Services;

public static class CommandRunner
{
    // runs a program such as ffprobe and returns what it printed
    public static async Task<string> RunAsync(string command, string[] arguments)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo(command, arguments) { RedirectStandardOutput = true };

        using Process process = Process.Start(startInfo)!;
        string output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();
        return output;
    }
}
