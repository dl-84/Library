using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Controls.Viewer.Models;
using Controls.Viewer.Resources.Lang;
using Controls.Viewer.Services.Files;
using Controls.Viewer.Services.Localization;
using Controls.Viewer.Services.Print;

namespace Controls.Viewer;

/// <inheritdoc/>
public partial class Viewer : Window
{
    public static readonly StyledProperty<CultureInfo?> CultureProperty = AvaloniaProperty.Register<
        Viewer,
        CultureInfo?
    >(nameof(Culture));

    public static readonly StyledProperty<byte[]?> DocumentProperty = AvaloniaProperty.Register<Viewer, byte[]?>(
        nameof(Document)
    );

    public static readonly StyledProperty<IReadOnlyList<byte[]>?> ImagesProperty = AvaloniaProperty.Register<
        Viewer,
        IReadOnlyList<byte[]>?
    >(nameof(Images));

    public static readonly StyledProperty<Func<Task<IReadOnlyList<byte[]>>>?> PrintImagesProviderProperty =
        AvaloniaProperty.Register<Viewer, Func<Task<IReadOnlyList<byte[]>>>?>(nameof(PrintImagesProvider));

    public static readonly StyledProperty<string?> SubjectProperty = AvaloniaProperty.Register<Viewer, string?>(
        nameof(Subject)
    );

    private const string DocumentExtension = ".pdf";

    private const double HeightRatio = 0.9;

    private const double MaximumHeight = 1080;

    private List<Bitmap> _bitmaps = [];

    public Viewer()
    {
        InitializeComponent();
        UpdateTitle();
        Sidebar.FitHeightRequested += (_, _) => PagesContent.FitHeight();
        Sidebar.FitWidthRequested += (_, _) => PagesContent.FitWidth();
        Sidebar.PrintRequested += (_, _) => _ = RunAsync(PrintAsync);
        Sidebar.SaveRequested += (_, _) => _ = RunAsync(SaveAsync);
        Sidebar.ZoomInRequested += (_, _) => PagesContent.ZoomIn();
        Sidebar.ZoomOutRequested += (_, _) => PagesContent.ZoomOut();
    }

    public event EventHandler<Exception>? OperationFailed;

    public CultureInfo? Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    public byte[]? Document
    {
        get => GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    public IReadOnlyList<byte[]>? Images
    {
        get => GetValue(ImagesProperty);
        set => SetValue(ImagesProperty, value);
    }

    public Func<Task<IReadOnlyList<byte[]>>>? PrintImagesProvider
    {
        get => GetValue(PrintImagesProviderProperty);
        set => SetValue(PrintImagesProviderProperty, value);
    }

    public string? Subject
    {
        get => GetValue(SubjectProperty);
        set => SetValue(SubjectProperty, value);
    }

    public void ShowOnScreenOf(TopLevel reference)
    {
        if (reference.Screens?.ScreenFromVisual(reference) is { } screen)
        {
            Height = Math.Min(MaximumHeight, screen.WorkingArea.Height / screen.Scaling * HeightRatio);
            double contentWidth = PagesContent.GetWidthForHeight(Height - TitleBar.Height);

            if (contentWidth > 0)
            {
                Width = Math.Min(Sidebar.Width + contentWidth, screen.WorkingArea.Width / screen.Scaling);
                MinWidth = Width;
            }
        }

        Show();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        DisposeBitmaps(_bitmaps);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == CultureProperty)
        {
            LocalizationService.Instance.SetLanguage(Culture ?? CultureInfo.CurrentUICulture);
            TitleBar.ShowMaximized(WindowState == WindowState.Maximized);
            UpdateTitle();
        }

        if (change.Property == DocumentProperty)
        {
            Sidebar.HasDocument = Document is not null;
        }

        if (change.Property == ImagesProperty)
        {
            ShowImages();
        }

        if (change.Property == SubjectProperty)
        {
            UpdateTitle();
        }

        if (change.Property == WindowStateProperty)
        {
            UpdateWindowState();
        }
    }

    private static IPrinterService CreatePrinterService()
    {
        if (OperatingSystem.IsWindows())
        {
            return new PrinterServiceWindows();
        }

        if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
        {
            return new PrinterServiceUnix();
        }

        throw new PlatformNotSupportedException();
    }

    private static void DisposeBitmaps(List<Bitmap> bitmaps)
    {
        foreach (Bitmap bitmap in bitmaps)
        {
            bitmap.Dispose();
        }
    }

    private void OnResizeGripPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { Tag: WindowEdge edge } && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginResizeDrag(edge, e);
        }
    }

    private async Task PrintAsync(byte[] document)
    {
        IPrinterService printerService = CreatePrinterService();

        DialogOverlay.IsVisible = true;

        try
        {
            ViewerPrintDialog dialog = new(_bitmaps.Count);
            TaskCompletionSource<PrintSettingsModel?> chosen = new();
            dialog.Closed += (_, _) => chosen.TrySetResult(null);
            dialog.PrintRequested += (_, settings) => chosen.TrySetResult(settings);
            _ = dialog.ShowDialog(this);

            try
            {
                Task<IReadOnlyList<PrinterModel>> getPrintersTask = printerService.GetPrintersAsync();

                if (await Task.WhenAny(getPrintersTask, chosen.Task) == chosen.Task)
                {
                    return;
                }

                IReadOnlyList<PrinterModel> printers = await getPrintersTask;

                if (printers.Count == 0)
                {
                    throw new InvalidOperationException(LocalizationService.Instance[nameof(Messages.NoPrinter)]);
                }

                dialog.ShowPrinters(printers);
            }
            catch
            {
                dialog.Close();
                throw;
            }

            if (await chosen.Task is { } settings)
            {
                try
                {
                    await printerService.PrintAsync(
                        document,
                        DocumentExtension,
                        PrintImagesProvider ?? (() => Task.FromResult(Images ?? [])),
                        settings
                    );
                }
                finally
                {
                    dialog.Close();
                }

                Close();
            }
        }
        finally
        {
            DialogOverlay.IsVisible = false;
        }
    }

    private async Task RunAsync(Func<byte[], Task> operation)
    {
        if (Document is not { } document)
        {
            return;
        }

        try
        {
            await operation(document);
        }
        catch (Exception exception)
        {
            OperationFailed?.Invoke(this, exception);
        }
    }

    private async Task SaveAsync(byte[] document)
    {
        await FileService.SaveAsync(this, document, Title, DocumentExtension);
    }

    private void ShowImages()
    {
        List<Bitmap> previousBitmaps = _bitmaps;
        _bitmaps = [.. (Images ?? []).Select(image => new Bitmap(new MemoryStream(image)))];
        PagesContent.Images = _bitmaps;
        DisposeBitmaps(previousBitmaps);
    }

    private void UpdateTitle()
    {
        Title = $"{LocalizationService.Instance[nameof(Messages.Title)]} {Subject}".TrimEnd();
    }

    private void UpdateWindowState()
    {
        bool isMaximized = WindowState == WindowState.Maximized;
        ResizeGrips.IsVisible = !isMaximized;
        TitleBar.ShowMaximized(isMaximized);
        FrameBorder.CornerRadius = isMaximized
            ? new CornerRadius(0)
            : (CornerRadius)this.FindResource("CornerRadiusMedium")!;
    }
}
