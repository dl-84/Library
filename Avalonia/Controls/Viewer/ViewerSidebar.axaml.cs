using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Controls.Viewer;

/// <inheritdoc/>
internal partial class ViewerSidebar : UserControl
{
    public static readonly StyledProperty<bool> HasDocumentProperty = AvaloniaProperty.Register<ViewerSidebar, bool>(
        nameof(HasDocument)
    );

    public ViewerSidebar()
    {
        InitializeComponent();
        LayoutRoot.DataContext = this;
    }

    public event EventHandler? FitHeightRequested;

    public event EventHandler? FitWidthRequested;

    public event EventHandler? PrintRequested;

    public event EventHandler? SaveRequested;

    public event EventHandler? ZoomInRequested;

    public event EventHandler? ZoomOutRequested;

    public bool HasDocument
    {
        get => GetValue(HasDocumentProperty);
        set => SetValue(HasDocumentProperty, value);
    }

    private void OnFitHeightClicked(object? sender, RoutedEventArgs e)
    {
        FitHeightRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnFitWidthClicked(object? sender, RoutedEventArgs e)
    {
        FitWidthRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnPrintClicked(object? sender, RoutedEventArgs e)
    {
        PrintRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnSaveClicked(object? sender, RoutedEventArgs e)
    {
        SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnZoomInClicked(object? sender, RoutedEventArgs e)
    {
        ZoomInRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnZoomOutClicked(object? sender, RoutedEventArgs e)
    {
        ZoomOutRequested?.Invoke(this, EventArgs.Empty);
    }
}
