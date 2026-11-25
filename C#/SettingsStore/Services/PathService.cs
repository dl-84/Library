using System;
using System.IO;

namespace SettingsStore.Services;

public static class PathService
{
    private const string SettingsFileName = "settings.json";

    private static readonly string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    public static string AppDataBase => Path.Combine(appDataPath, AppName);

    public static string AppName { get; } = AppDomain.CurrentDomain.FriendlyName;

    public static string SettingsFile => Path.Combine(AppDataBase, SettingsFileName);
}
