using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SettingsStore;
using SettingsStore.Services;
using SettingsStore.Types;

namespace SettingsStore;

public class SettingsStore<TSettings> : ISettingsStore<TSettings>
    where TSettings : class, new()
{
    public event Action<TSettings>? Saved;

    public TSettings Current { get; private set; } = new();

    public void DeleteFile()
    {
        if (File.Exists(PathService.SettingsFile))
        {
            File.Delete(PathService.SettingsFile);
        }

        Current = new TSettings();
    }

    public void DeleteFolder()
    {
        if (Directory.Exists(PathService.AppDataBase))
        {
            Directory.Delete(PathService.AppDataBase, true);
        }

        Current = new TSettings();
    }

    public List<SettingsError> Load(out string content)
    {
        if (!File.Exists(PathService.SettingsFile))
        {
            Save();
        }

        content = string.Empty;

        switch (ReadRaw())
        {
            case SettingsError error:
                return [error];
            case string value:
                content = value;
                break;
        }

        switch (ValidationService.Run<TSettings>(content))
        {
            case List<SettingsError> errors:
                return errors;
            case TSettings settings:
                Current = settings;
                break;
        }

        return [];
    }

    public SettingsReadResult ReadRaw()
    {
        try
        {
            return File.ReadAllText(PathService.SettingsFile);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new SettingsError("ExceptionOnReadContent", exception.Message);
        }
    }

    public void Save()
    {
        SaveRaw(JsonSerializer.Serialize(Current, ValidationService.JsonSerializerOptions));
        Saved?.Invoke(Current);
    }

    public void SaveRaw(string content)
    {
        if (!Directory.Exists(PathService.AppDataBase))
        {
            Directory.CreateDirectory(PathService.AppDataBase);
        }

        File.WriteAllText(PathService.SettingsFile, content);
    }
}
