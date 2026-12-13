using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Media;

namespace Controls.SiteActionBar;

/// <inheritdoc/>
public partial class SiteActionBarControl : UserControl
{
    public static readonly StyledProperty<string?> AddTooltipProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(AddTooltip));

    public static readonly StyledProperty<bool> AreActionsVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(AreActionsVisible), true);

    public static readonly StyledProperty<string?> DeleteTooltipProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(DeleteTooltip));

    public static readonly StyledProperty<string?> EditTooltipProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(EditTooltip));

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

    public static readonly StyledProperty<bool> IsRefreshVisibleProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        bool
    >(nameof(IsRefreshVisible));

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

    public static readonly StyledProperty<string?> SecondaryActionTooltipProperty = AvaloniaProperty.Register<
        SiteActionBarControl,
        string?
    >(nameof(SecondaryActionTooltip));

    public SiteActionBarControl()
    {
        InitializeComponent();
    }

    public event EventHandler? AddRequested;

    public event EventHandler? DeleteRequested;

    public event EventHandler? EditRequested;

    public event EventHandler? RefreshRequested;

    public event EventHandler? SecondaryActionRequested;

    public string? AddTooltip
    {
        get => GetValue(AddTooltipProperty);
        set => SetValue(AddTooltipProperty, value);
    }

    public bool AreActionsVisible
    {
        get => GetValue(AreActionsVisibleProperty);
        set => SetValue(AreActionsVisibleProperty, value);
    }

    public string? DeleteTooltip
    {
        get => GetValue(DeleteTooltipProperty);
        set => SetValue(DeleteTooltipProperty, value);
    }

    public string? EditTooltip
    {
        get => GetValue(EditTooltipProperty);
        set => SetValue(EditTooltipProperty, value);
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

    public bool IsRefreshVisible
    {
        get => GetValue(IsRefreshVisibleProperty);
        set => SetValue(IsRefreshVisibleProperty, value);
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

    public string? SecondaryActionTooltip
    {
        get => GetValue(SecondaryActionTooltipProperty);
        set => SetValue(SecondaryActionTooltipProperty, value);
    }

    private void OnAddIconPressed(object? sender, PointerPressedEventArgs e)
    {
        AddRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnClearSearchIconPressed(object? sender, PointerPressedEventArgs e)
    {
        SearchText = null;
    }

    private void OnDeleteIconPressed(object? sender, PointerPressedEventArgs e)
    {
        DeleteRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnEditIconPressed(object? sender, PointerPressedEventArgs e)
    {
        EditRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnRefreshIconPressed(object? sender, PointerPressedEventArgs e)
    {
        RefreshRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnSecondaryActionIconPressed(object? sender, PointerPressedEventArgs e)
    {
        SecondaryActionRequested?.Invoke(this, EventArgs.Empty);
    }
}
