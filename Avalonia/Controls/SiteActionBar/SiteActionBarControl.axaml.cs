using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;

namespace Controls.SiteActionBar;

/// <inheritdoc/>
public partial class SiteActionBarControl : UserControl
{
    public static readonly StyledProperty<string?> AddTextProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(AddText));

    public static readonly StyledProperty<string?> DeleteTextProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(DeleteText));

    public static readonly StyledProperty<string?> EditTextProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(EditText));

    public static readonly StyledProperty<bool> IsActionEnabledProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsActionEnabled));

    public static readonly StyledProperty<bool> IsAddVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsAddVisible), true);

    public static readonly StyledProperty<bool> IsDeleteEnabledProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsDeleteEnabled), true);

    public static readonly StyledProperty<bool> IsDeleteVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsDeleteVisible), true);

    public static readonly StyledProperty<bool> IsEditEnabledProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsEditEnabled), true);

    public static readonly StyledProperty<bool> IsEditVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsEditVisible), true);

    public static readonly IValueConverter IsNotEmptyConverter = new FuncValueConverter<string?, bool>(value =>
        !string.IsNullOrEmpty(value)
    );

    public static readonly StyledProperty<bool> IsSecondaryActionEnabledProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsSecondaryActionEnabled));

    public static readonly StyledProperty<bool> IsSecondaryActionVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsSecondaryActionVisible));

    public static readonly StyledProperty<string?> RefreshTooltipProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(RefreshTooltip));

    public static readonly StyledProperty<string?> SearchPlaceholderProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(SearchPlaceholder));

    public static readonly StyledProperty<string?> SearchTextProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(SearchText), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<Geometry?> SecondaryActionIconProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        Geometry?
    >(nameof(SecondaryActionIcon));

    public static readonly StyledProperty<string?> SecondaryActionTextProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(SecondaryActionText));

    private static readonly Animation RefreshSpin = new()
    {
        Children =
        {
            new KeyFrame { Cue = new Cue(0), Setters = { new Setter(RotateTransform.AngleProperty, 0d) } },
            new KeyFrame { Cue = new Cue(1), Setters = { new Setter(RotateTransform.AngleProperty, 360d) } },
        },
        Duration = TimeSpan.FromMilliseconds(600),
    };

    public SiteActionBarControl()
    {
        InitializeComponent();
    }

    public event EventHandler? AddRequested;

    public event EventHandler? DeleteRequested;

    public event EventHandler? EditRequested;

    public event EventHandler<RefreshStartedEventArgs>? RefreshRequested;

    public event EventHandler? SecondaryActionRequested;

    public string? AddText
    {
        get => GetValue(AddTextProperty);
        set => SetValue(AddTextProperty, value);
    }

    public string? DeleteText
    {
        get => GetValue(DeleteTextProperty);
        set => SetValue(DeleteTextProperty, value);
    }

    public string? EditText
    {
        get => GetValue(EditTextProperty);
        set => SetValue(EditTextProperty, value);
    }

    public bool IsActionEnabled
    {
        get => GetValue(IsActionEnabledProperty);
        set => SetValue(IsActionEnabledProperty, value);
    }

    public bool IsAddVisible
    {
        get => GetValue(IsAddVisibleProperty);
        set => SetValue(IsAddVisibleProperty, value);
    }

    public bool IsDeleteEnabled
    {
        get => GetValue(IsDeleteEnabledProperty);
        set => SetValue(IsDeleteEnabledProperty, value);
    }

    public bool IsDeleteVisible
    {
        get => GetValue(IsDeleteVisibleProperty);
        set => SetValue(IsDeleteVisibleProperty, value);
    }

    public bool IsEditEnabled
    {
        get => GetValue(IsEditEnabledProperty);
        set => SetValue(IsEditEnabledProperty, value);
    }

    public bool IsEditVisible
    {
        get => GetValue(IsEditVisibleProperty);
        set => SetValue(IsEditVisibleProperty, value);
    }

    public bool IsSecondaryActionEnabled
    {
        get => GetValue(IsSecondaryActionEnabledProperty);
        set => SetValue(IsSecondaryActionEnabledProperty, value);
    }

    public bool IsSecondaryActionVisible
    {
        get => GetValue(IsSecondaryActionVisibleProperty);
        set => SetValue(IsSecondaryActionVisibleProperty, value);
    }

    public string? RefreshTooltip
    {
        get => GetValue(RefreshTooltipProperty);
        set => SetValue(RefreshTooltipProperty, value);
    }

    public string? SearchPlaceholder
    {
        get => GetValue(SearchPlaceholderProperty);
        set => SetValue(SearchPlaceholderProperty, value);
    }

    public string? SearchText
    {
        get => GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    public Geometry? SecondaryActionIcon
    {
        get => GetValue(SecondaryActionIconProperty);
        set => SetValue(SecondaryActionIconProperty, value);
    }

    public string? SecondaryActionText
    {
        get => GetValue(SecondaryActionTextProperty);
        set => SetValue(SecondaryActionTextProperty, value);
    }

    private void OnAddButtonClick(object? sender, RoutedEventArgs e)
    {
        AddRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnClearSearchIconPressed(object? sender, PointerPressedEventArgs e)
    {
        SearchText = null;
    }

    private void OnDeleteButtonClick(object? sender, RoutedEventArgs e)
    {
        DeleteRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnEditButtonClick(object? sender, RoutedEventArgs e)
    {
        EditRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnRefreshButtonClick(object? sender, RoutedEventArgs e)
    {
        _ = RefreshAsync();
    }

    private void OnSecondaryActionButtonClick(object? sender, RoutedEventArgs e)
    {
        SecondaryActionRequested?.Invoke(this, EventArgs.Empty);
    }

    private async Task RefreshAsync()
    {
        RefreshButton.IsEnabled = false;

        try
        {
            RefreshStartedEventArgs arguments = new();
            RefreshRequested?.Invoke(this, arguments);

            await RefreshSpin.RunAsync(RefreshIcon);

            while (!arguments.Loading.IsCompleted)
            {
                await RefreshSpin.RunAsync(RefreshIcon);
            }
        }
        finally
        {
            RefreshButton.IsEnabled = true;
        }
    }
}
