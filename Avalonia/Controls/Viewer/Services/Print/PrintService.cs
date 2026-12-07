using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Controls.Viewer.Services.Files;

namespace Controls.Viewer.Services.Print;

internal static class PrintService
{
    public static async Task PrintAsync(byte[] document, string extension)
    {
        FileService.DeleteOldTemporaryFiles();
        string path = await FileService.WriteTemporaryFileAsync(document, extension);

        if (OperatingSystem.IsWindows())
        {
            PrintOnWindows(path);
            return;
        }

        try
        {
            await PrintWithLpAsync(path);
        }
        finally
        {
            FileService.DeleteTemporaryFile(path);
        }
    }

    private static void PrintOnWindows(string path)
    {
        try
        {
            Process.Start(
                new ProcessStartInfo(path)
                {
                    CreateNoWindow = true,
                    UseShellExecute = true,
                    Verb = "print",
                }
            );
        }
        catch (Win32Exception)
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

            throw new NotSupportedException(
                "The default application for this file type cannot print. The file was opened instead."
            );
        }
    }

    private static async Task PrintWithLpAsync(string path)
    {
        ProcessStartInfo startInfo = new("lp") { RedirectStandardError = true, UseShellExecute = false };
        startInfo.ArgumentList.Add(path);

        using (Process process = Process.Start(startInfo) ?? throw new InvalidOperationException("lp did not start."))
        {
            string error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(error.Trim());
            }
        }
    }
}
