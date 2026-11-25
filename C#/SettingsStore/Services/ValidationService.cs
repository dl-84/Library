using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using SettingsStore.Types;

namespace SettingsStore.Services;

public static class ValidationService
{
    public static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        PropertyNameCaseInsensitive = true,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    public static SettingsValidationResult<TSettings> Run<TSettings>(string content)
        where TSettings : class, new()
    {
        TSettings? settings;

        try
        {
            settings = JsonSerializer.Deserialize<TSettings>(content, JsonSerializerOptions);
        }
        catch (JsonException exception)
        {
            return new List<SettingsError> { BuildJsonError(typeof(TSettings), content, exception) };
        }

        if (settings is null)
        {
            return new List<SettingsError> { new(null, "Settings: null") };
        }

        List<SettingsError> errors = [];
        ValidateAnnotations(settings, string.Empty, typeof(TSettings).Assembly, errors);

        if (errors.Count > 0)
        {
            return errors;
        }

        return settings;
    }

    private static SettingsError BuildJsonError(System.Type settingsType, string content, JsonException exception)
    {
        string? path = exception.Path?.TrimStart('$', '.');
        string message = exception.Message.Split(" Path: ")[0];

        if (string.IsNullOrEmpty(path))
        {
            return new SettingsError(null, $"Settings: {message}");
        }

        string? value = FindValue(content, path);
        System.Type? propertyType = FindPropertyType(settingsType, path);

        if (propertyType is { IsEnum: true } && value is not null)
        {
            string allowed = string.Join(", ", Enum.GetNames(propertyType));
            return new SettingsError(path, $"{path}: InvalidValue ('{value}') — Valid: {allowed}", value);
        }

        return new SettingsError(path, value is null ? $"{path}: {message}" : $"{path}: {message} ('{value}')", value);
    }

    private static System.Type? FindPropertyType(System.Type type, string path)
    {
        System.Type? current = type;

        foreach (string name in path.Split('.'))
        {
            current = current
                ?.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                ?.PropertyType;
        }

        return current;
    }

    private static string? FindValue(string content, string path)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(content);
            JsonElement element = document.RootElement;

            foreach (string name in path.Split('.'))
            {
                JsonProperty? property = element
                    .EnumerateObject()
                    .Cast<JsonProperty?>()
                    .FirstOrDefault(candidate =>
                        string.Equals(candidate!.Value.Name, name, StringComparison.OrdinalIgnoreCase)
                    );

                if (property is null)
                {
                    return null;
                }

                element = property.Value.Value;
            }

            return element.ValueKind is JsonValueKind.Object or JsonValueKind.Array ? null : element.ToString();
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    private static void ValidateAnnotations(
        object instance,
        string path,
        Assembly modelAssembly,
        List<SettingsError> errors
    )
    {
        List<ValidationResult> results = [];
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);

        foreach (ValidationResult result in results)
        {
            string propertyPath = path + result.MemberNames.FirstOrDefault();
            errors.Add(new SettingsError(propertyPath, $"{propertyPath}: {result.ErrorMessage}"));
        }

        foreach (PropertyInfo property in instance.GetType().GetProperties())
        {
            if (
                property.PropertyType.IsClass
                && property.PropertyType.Assembly == modelAssembly
                && property.GetValue(instance) is { } nested
            )
            {
                ValidateAnnotations(nested, $"{path}{property.Name}.", modelAssembly, errors);
            }
        }
    }
}
