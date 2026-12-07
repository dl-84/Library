using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Controls.Viewer.Models;

namespace Controls.Viewer.Services.Print;

[SupportedOSPlatform("windows")]
internal sealed class PrinterServiceWindows : IPrinterService
{
    public Task<IReadOnlyList<PrinterModel>> GetPrintersAsync()
    {
        return Task.Run<IReadOnlyList<PrinterModel>>(() =>
        {
            string defaultPrinterName = new PrinterSettings().PrinterName;

            return
            [
                .. PrinterSettings
                    .InstalledPrinters.Cast<string>()
                    .Select(name => CreatePrinter(name, name == defaultPrinterName)),
            ];
        });
    }

    public async Task PrintAsync(
        byte[] document,
        string extension,
        Func<Task<IReadOnlyList<byte[]>>> createImagesAsync,
        PrintSettingsModel settings
    )
    {
        IReadOnlyList<byte[]> images = await createImagesAsync();

        await Task.Run(() => Print(images, settings));
    }

    private static PrinterModel CreatePrinter(string name, bool isDefault)
    {
        PrinterSettings printer = new() { PrinterName = name };
        bool supportsColor = printer.SupportsColor;
        bool supportsDuplex = printer.CanDuplex;

        return new PrinterModel
        {
            ColorValue = supportsColor ? "Color" : null,
            DisplayName = name,
            GrayValue = "Gray",
            IsColorDefault = supportsColor && printer.DefaultPageSettings.Color,
            IsDefault = isDefault,
            IsDuplexDefault = supportsDuplex && printer.Duplex is Duplex.Horizontal or Duplex.Vertical,
            QueueName = name,
            SupportsDuplex = supportsDuplex,
        };
    }

    private static void DrawPage(PrintPageEventArgs page, byte[] bytes)
    {
        using (MemoryStream stream = new(bytes))
        using (Image image = Image.FromStream(stream))
        {
            float scale = Math.Min(
                (float)page.PageBounds.Width / image.Width,
                (float)page.PageBounds.Height / image.Height
            );
            float width = image.Width * scale;
            float height = image.Height * scale;

            page.Graphics!.TranslateTransform(-page.PageSettings.HardMarginX, -page.PageSettings.HardMarginY);
            page.Graphics.DrawImage(
                image,
                (page.PageBounds.Width - width) / 2,
                (page.PageBounds.Height - height) / 2,
                width,
                height
            );
        }
    }

    private static void Print(IReadOnlyList<byte[]> images, PrintSettingsModel settings)
    {
        int pageNumber = settings.FirstPage ?? 1;
        int lastPage = Math.Min(settings.LastPage ?? images.Count, images.Count);

        if (pageNumber > lastPage)
        {
            return;
        }

        using (PrintDocument document = new())
        {
            document.PrintController = new StandardPrintController();
            document.PrinterSettings.PrinterName = settings.Printer.QueueName;
            document.PrinterSettings.Collate = true;
            document.PrinterSettings.Copies = (short)settings.Copies;

            if (settings.Printer.SupportsDuplex)
            {
                document.PrinterSettings.Duplex = settings.IsDuplex ? Duplex.Vertical : Duplex.Simplex;
            }

            document.DefaultPageSettings.Color = settings.IsColor;
            document.PrintPage += (_, page) =>
            {
                DrawPage(page, images[pageNumber - 1]);
                pageNumber++;
                page.HasMorePages = pageNumber <= lastPage;
            };
            document.Print();
        }
    }
}
