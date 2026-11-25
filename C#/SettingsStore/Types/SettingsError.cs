namespace SettingsStore.Types;

public record SettingsError(string? PropertyName, string Message, string? Value = null);
