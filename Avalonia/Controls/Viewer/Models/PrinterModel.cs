namespace Controls.Viewer.Models;

internal class PrinterModel
{
    public required string? ColorValue { get; init; }

    public required string DisplayName { get; set; }

    public required string? GrayValue { get; init; }

    public required bool IsColorDefault { get; init; }

    public required bool IsDefault { get; init; }

    public required bool IsDuplexDefault { get; init; }

    public required string QueueName { get; init; }

    public required bool SupportsDuplex { get; init; }
}
