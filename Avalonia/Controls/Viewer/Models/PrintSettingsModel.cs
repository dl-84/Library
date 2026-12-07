namespace Controls.Viewer.Models;

internal class PrintSettingsModel
{
    public required int Copies { get; init; }

    public required int? FirstPage { get; init; }

    public required bool IsColor { get; init; }

    public required bool IsDuplex { get; init; }

    public required int? LastPage { get; init; }

    public required PrinterModel Printer { get; init; }
}
