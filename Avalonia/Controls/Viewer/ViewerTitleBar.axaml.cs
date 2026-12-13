using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Controls.Viewer.Resources.Lang;
using Controls.Viewer.Services.Localization;
using Controls.Viewer.Utils;

namespace Controls.Viewer;

/// <inheritdoc/>
internal partial class ViewerTitleBar : UserControl
{
    public static readonly StyledProperty<string?> MaximizeToolTipProperty = AvaloniaProperty.Register<
        ViewerTitleBar,
        string?
    >(nameof(MaximizeToolTip));

    public ViewerTitleBar()
    {
        InitializeComponent();
        LayoutRoot.DataContext = this;
        LayoutRoot.PointerPressed += OnPointerPressedOnBar;
        ShowMaximized(false);
    }

    public string? MaximizeToolTip
    {
        get => GetValue(MaximizeToolTipProperty);
        private set => SetValue(MaximizeToolTipProperty, value);
    }

    private Window? Window => TopLevel.GetTopLevel(this) as Window;

    public void ShowMaximized(bool isMaximized)
    {
        MaximizeToolTip = LocalizationService.Instance[
            isMaximized ? nameof(Messages.Restore) : nameof(Messages.Maximize)
        ];
        MaximizeIcon.Bind(
            Avalonia.Controls.Shapes.Path.DataProperty,
            this.GetResourceObservable(isMaximized ? Constants.RestoreIconKey : Constants.MaximizeIconKey)
        );
    }

    private void OnCloseClicked(object? sender, RoutedEventArgs e)
    {
        Window?.Close();
    }

    private void OnMaximizeClicked(object? sender, RoutedEventArgs e)
    {
        ToggleMaximized();
    }

    private void OnMinimizeClicked(object? sender, RoutedEventArgs e)
    {
        if (Window is { } window)
        {
            window.WindowState = WindowState.Minimized;
        }
    }

    private void OnPointerPressedOnBar(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(LayoutRoot).Properties.IsLeftButtonPressed)
        {
            return;
        }

        if (e.ClickCount == 2)
        {
            ToggleMaximized();
            return;
        }

        Window?.BeginMoveDrag(e);
    }

    private void ToggleMaximized()
    {
        if (Window is { } window)
        {
            window.WindowState =
                window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }
    }
}
