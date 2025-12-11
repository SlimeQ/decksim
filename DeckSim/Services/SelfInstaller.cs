using System.Diagnostics;
using System.IO;
using System.Threading;

namespace DeckSim.Services;

public static class SelfInstaller
{
    public static bool TryHandleSelfReplace(string[] args)
    {
        var flagIndex = Array.IndexOf(args, "--self-replace");
        if (flagIndex < 0 || flagIndex + 1 >= args.Length)
        {
            return false;
        }

        var targetPath = args[flagIndex + 1];
        ReplaceAndLaunch(targetPath);
        return true;
    }

    private static void ReplaceAndLaunch(string targetPath)
    {
        var sourceExe = Environment.ProcessPath
                        ?? throw new InvalidOperationException("Unable to locate running executable.");

        for (var i = 0; i < 10; i++)
        {
            try
            {
                File.Copy(sourceExe, targetPath, overwrite: true);
                break;
            }
            catch (IOException)
            {
                Thread.Sleep(300);
            }
        }

        var psi = new ProcessStartInfo
        {
            FileName = targetPath,
            UseShellExecute = true
        };
        Process.Start(psi);
        Environment.Exit(0);
    }
}
