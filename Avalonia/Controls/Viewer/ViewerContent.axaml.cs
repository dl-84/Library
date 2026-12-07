using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Controls.Viewer;

/// <inheritdoc/>
internal partial class ViewerContent : UserControl
{
    public static readonly StyledProperty<IEnumerable<IImage>?> ImagesProperty = AvaloniaProperty.Register<
        ViewerContent,
        IEnumerable<IImage>?
    >(nameof(Images));

    public static readonly StyledProperty<double> PageWidthProperty = AvaloniaProperty.Register<ViewerContent, double>(
        nameof(PageWidth)
    );

    public static readonly StyledProperty<double> ZoomProperty = AvaloniaProperty.Register<ViewerContent, double>(
        nameof(Zoom),
        1,
        coerce: (_, value) => Math.Clamp(value, MinimumZoom, MaximumZoom)
    );

    private const double MaximumZoom = 4;

    private const double MinimumZoom = 0.25;

    private const double PageMargin = 24;

    private const double PageMarginBottom = 24;

    private const double ZoomStep = 0.25;

    private Point? _dragStart;

    private Vector _dragStartOffset;

    private bool _isFittingHeight = true;

    public ViewerContent()
    {
        InitializeComponent();
        PagesScrollViewer.DataContext = this;
        PagesScrollViewer.SizeChanged += (_, _) =>
        {
            UpdatePageWidth();

            if (_isFittingHeight)
            {
                ApplyFitHeight();
            }
        };
        PagesScrollViewer.Cursor = new Cursor(StandardCursorType.Hand);
        PagesScrollViewer.PointerPressed += OnPagesPointerPressed;
        PagesScrollViewer.PointerMoved += OnPagesPointerMoved;
        PagesScrollViewer.PointerReleased += OnPagesPointerReleased;
        AddHandler(PointerWheelChangedEvent, OnPointerWheelChanged, RoutingStrategies.Tunnel);
    }

    public IEnumerable<IImage>? Images
    {
        get => GetValue(ImagesProperty);
        set => SetValue(ImagesProperty, value);
    }

    public double PageWidth
    {
        get => GetValue(PageWidthProperty);
        private set => SetValue(PageWidthProperty, value);
    }

    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public void FitHeight()
    {
        _isFittingHeight = true;
        ApplyFitHeight();
    }

    public void FitWidth()
    {
        _isFittingHeight = false;
        Zoom = 1;
    }

    public double GetWidthForHeight(double height)
    {
        if (Images?.FirstOrDefault() is not { } firstPage || firstPage.Size.Height <= 0)
        {
            return 0;
        }

        return ((height - PageMarginBottom) * firstPage.Size.Width / firstPage.Size.Height) + (2 * PageMargin);
    }

    public void ZoomIn()
    {
        ZoomBy(ZoomStep);
    }

    public void ZoomOut()
    {
        ZoomBy(-ZoomStep);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ImagesProperty)
        {
            FitHeight();
        }

        if (change.Property == ZoomProperty)
        {
            UpdatePageWidth();
        }
    }

    private void ApplyFitHeight()
    {
        if (Images?.FirstOrDefault() is not { } firstPage || firstPage.Size.Width <= 0)
        {
            return;
        }

        double pageHeightPerZoom = GetAvailableWidth() * firstPage.Size.Height / firstPage.Size.Width;
        Zoom = (PagesScrollViewer.Bounds.Height - PageMarginBottom) / pageHeightPerZoom;
    }

    private double GetAvailableWidth()
    {
        return Math.Max(0, PagesScrollViewer.Bounds.Width - (2 * PageMargin));
    }

    private void OnPagesPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_dragStart is not { } start)
        {
            return;
        }

        Point position = e.GetPosition(PagesScrollViewer);
        PagesScrollViewer.Offset = new Vector(
            _dragStartOffset.X - (position.X - start.X),
            _dragStartOffset.Y - (position.Y - start.Y)
        );
    }

    private void OnPagesPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(PagesScrollViewer).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _dragStart = e.GetPosition(PagesScrollViewer);
        _dragStartOffset = PagesScrollViewer.Offset;
        e.Pointer.Capture(PagesScrollViewer);
    }

    private void OnPagesPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _dragStart = null;
        e.Pointer.Capture(null);
    }

    private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control) && !e.KeyModifiers.HasFlag(KeyModifiers.Meta))
        {
            return;
        }

        ZoomBy(e.Delta.Y > 0 ? ZoomStep : -ZoomStep);
        e.Handled = true;
    }

    private void UpdatePageWidth()
    {
        PageWidth = GetAvailableWidth() * Zoom;
    }

    private void ZoomBy(double step)
    {
        _isFittingHeight = false;
        Zoom += step;
    }
}
