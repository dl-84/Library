using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Controls.Viewer.Services.Files;

internal static class FileService
{
    private const string TemporaryFilePrefix = "Viewer_";

    private static readonly TimeSpan TemporaryFileLifetime = TimeSpan.FromHours(1);

    public static void DeleteOldTemporaryFiles()
    {
        foreach (string path in Directory.EnumerateFiles(Path.GetTempPath(), $"{TemporaryFilePrefix}*"))
        {
            if (File.GetLastWriteTimeUtc(path) > DateTime.UtcNow - TemporaryFileLifetime)
            {
                continue;
            }

            try
            {
                DeleteTemporaryFile(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

    public static void DeleteTemporaryFile(string path)
    {
        File.Delete(path);
    }

    public static async Task SaveAsync(TopLevel topLevel, byte[] document, string? fileName, string extension)
    {
        fileName = string.Join("_", (fileName ?? string.Empty).Split(Path.GetInvalidFileNameChars()));

        FilePickerSaveOptions options = new()
        {
            SuggestedFileName = fileName,
            DefaultExtension = extension.TrimStart('.'),
            FileTypeChoices =
            [
                new FilePickerFileType(extension.TrimStart('.').ToUpperInvariant()) { Patterns = [$"*{extension}"] },
            ],
        };

        IStorageFile? file = await topLevel.StorageProvider.SaveFilePickerAsync(options);

        if (file is null)
        {
            return;
        }

        await using (Stream stream = await file.OpenWriteAsync())
        {
            stream.SetLength(0);
            await stream.WriteAsync(document);
        }
    }

    public static async Task<string> WriteTemporaryFileAsync(byte[] document, string extension)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{TemporaryFilePrefix}{Guid.NewGuid():N}{extension}");
        await File.WriteAllBytesAsync(path, document);

        return path;
    }
}
