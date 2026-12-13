using System.Text.Json.Serialization;

namespace Controls.LicenseView.Models;

public class PackageModel
{
    public string Copyright { get; init; } = string.Empty;

    public bool HasLicenseLink => LicenseUrl is not null || LicenseContent is not null;

    public bool HasPackageUrl => PackageUrl is not null;

    [JsonIgnore]
    public string? LicenseContent { get; init; }

    public required string LicenseType { get; set; }

    public string? LicenseUrl { get; init; }

    [JsonPropertyName("PackageName")]
    public required string Name { get; init; }

    public string? PackageUrl { get; init; }

    [JsonPropertyName("PackageVersion")]
    public required string Version { get; init; }
}
