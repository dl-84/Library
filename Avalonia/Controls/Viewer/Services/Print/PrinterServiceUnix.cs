using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Controls.Viewer.Models;
using Controls.Viewer.Services.Files;

namespace Controls.Viewer.Services.Print;

[SupportedOSPlatform("linux")]
[SupportedOSPlatform("macos")]
internal sealed class PrinterServiceUnix : IPrinterService
{
    public async Task<IReadOnlyList<PrinterModel>> GetPrintersAsync()
    {
        string[] queueNames = (await RunCommandAsync("lpstat", ["-e"])).Split(
            '\n',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );
        string defaultQueueName = (await RunCommandAsync("lpstat", ["-d"])).Split(':')[^1].Trim();

        PrinterModel[] printers = await Task.WhenAll(
            queueNames.Select(async queueName =>
                CreatePrinter(
                    queueName,
                    queueName == defaultQueueName,
                    await RunCommandAsync("lpoptions", ["-p", queueName]),
                    await RunCommandAsync("lpoptions", ["-p", queueName, "-l"])
                )
            )
        );

        List<PrinterModel> duplicates =
        [
            .. printers
                .GroupBy(printer => printer.DisplayName)
                .Where(group => group.Count() > 1)
                .SelectMany(group => group),
        ];

        foreach (PrinterModel printer in duplicates)
        {
            printer.DisplayName = $"{printer.DisplayName} ({printer.QueueName})";
        }

        return printers;
    }

    public async Task PrintAsync(
        byte[] document,
        string extension,
        Func<Task<IReadOnlyList<byte[]>>> createImagesAsync,
        PrintSettingsModel settings
    )
    {
        FileService.DeleteOldTemporaryFiles();
        string path = await FileService.WriteTemporaryFileAsync(document, extension);

        try
        {
            await RunCommandAsync("lp", CreateArguments(path, settings));
        }
        finally
        {
            FileService.DeleteTemporaryFile(path);
        }
    }

    private static List<string> CreateArguments(string path, PrintSettingsModel settings)
    {
        List<string> arguments =
        [
            "-d",
            settings.Printer.QueueName,
            "-n",
            settings.Copies.ToString(),
            "-o",
            "collate=true",
        ];

        if (settings is { FirstPage: { } firstPage, LastPage: { } lastPage })
        {
            arguments.AddRange(["-P", $"{firstPage}-{lastPage}"]);
        }

        if (settings.Printer is { ColorValue: { } colorValue, GrayValue: { } grayValue })
        {
            arguments.AddRange(["-o", $"ColorModel={(settings.IsColor ? colorValue : grayValue)}"]);
        }

        if (settings.Printer.SupportsDuplex)
        {
            arguments.AddRange(["-o", $"Duplex={(settings.IsDuplex ? "DuplexNoTumble" : "None")}"]);
        }

        arguments.Add(path);

        return arguments;
    }

    private static PrinterModel CreatePrinter(string queueName, bool isDefault, string options, string choices)
    {
        Match info = Regex.Match(options, @"printer-info=(?:'(?<name>[^']*)'|(?<name>\S+))");
        (string[] colorModels, string? defaultColorModel) = ReadChoices(choices, "ColorModel");
        (string[] duplexModes, string? defaultDuplexMode) = ReadChoices(choices, "Duplex");

        bool isColorDefault = defaultColorModel is not null && !IsGray(defaultColorModel);
        string? colorValue = isColorDefault ? defaultColorModel : colorModels.FirstOrDefault(value => !IsGray(value));
        string? grayValue = colorModels.Contains("Gray") ? "Gray" : colorModels.FirstOrDefault(IsGray);

        return new PrinterModel
        {
            ColorValue = colorValue,
            DisplayName = info.Success && info.Groups["name"].Value.Length > 0 ? info.Groups["name"].Value : queueName,
            GrayValue = grayValue,
            IsColorDefault = isColorDefault,
            IsDefault = isDefault,
            IsDuplexDefault = defaultDuplexMode is not null && defaultDuplexMode != "None",
            QueueName = queueName,
            SupportsDuplex = duplexModes.Contains("DuplexNoTumble"),
        };

        bool IsGray(string value) => value.Contains("Gray", StringComparison.OrdinalIgnoreCase);
    }

    private static (string[] Values, string? DefaultValue) ReadChoices(string choices, string key)
    {
        Match line = Regex.Match(choices, $@"^{key}/[^:]*:(?<values>.*)$", RegexOptions.Multiline);

        string[] values = line.Groups["values"]
            .Value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return (
            [.. values.Select(value => value.TrimStart('*'))],
            values.FirstOrDefault(value => value.StartsWith('*'))?.TrimStart('*')
        );
    }

    private static async Task<string> RunCommandAsync(string command, IEnumerable<string> arguments)
    {
        ProcessStartInfo startInfo = new(command)
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using (
            Process process = Process.Start(startInfo)
                ?? throw new InvalidOperationException($"{command} did not start.")
        )
        {
            Task<string> output = process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(error.Trim());
            }

            return await output;
        }
    }
}
