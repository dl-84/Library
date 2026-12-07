using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Controls.Viewer.Models;

namespace Controls.Viewer.Services.Print;

internal interface IPrinterService
{
    Task<IReadOnlyList<PrinterModel>> GetPrintersAsync();

    Task PrintAsync(
        byte[] document,
        string extension,
        Func<Task<IReadOnlyList<byte[]>>> createImagesAsync,
        PrintSettingsModel settings
    );
}
