using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Controls.ContentDialog.Utils;

namespace Controls.ContentDialog;

/// <inheritdoc/>
public partial class ContentDialog : Window
{
    public static readonly StyledProperty<string?> CopiedToolTipProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(CopiedToolTip));

    public static readonly StyledProperty<string?> CopyTextProperty = AvaloniaProperty.Register<ContentDialog, string?>(
        nameof(CopyText)
    );

    public static readonly StyledProperty<string?> CopyToolTipProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(CopyToolTip));

    public static readonly StyledProperty<object?> DialogContentProperty = AvaloniaProperty.Register<
        ContentDialog,
        object?
    >(nameof(DialogContent));

    public static readonly StyledProperty<string?> DialogTitleProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(DialogTitle));

    public static readonly StyledProperty<string?> ErrorTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(ErrorText));

    public static readonly StyledProperty<bool> IsDangerProperty = AvaloniaProperty.Register<ContentDialog, bool>(
        nameof(IsDanger)
    );

    public static readonly StyledProperty<bool> IsSecondaryEnabledProperty = AvaloniaProperty.Register<
        ContentDialog,
        bool
    >(nameof(IsSecondaryEnabled), true);

    public static readonly StyledProperty<bool> IsSubmitEnabledProperty = AvaloniaProperty.Register<
        ContentDialog,
        bool
    >(nameof(IsSubmitEnabled), true);

    public static readonly StyledProperty<Geometry?> SecondaryIconProperty = AvaloniaProperty.Register<
        ContentDialog,
        Geometry?
    >(nameof(SecondaryIcon));

    public static readonly StyledProperty<string?> SecondaryTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(SecondaryText));

    public static readonly StyledProperty<Geometry?> SubmitIconProperty = AvaloniaProperty.Register<
        ContentDialog,
        Geometry?
    >(nameof(SubmitIcon));

    public static readonly StyledProperty<string?> SubmitTextProperty = AvaloniaProperty.Register<
        ContentDialog,
        string?
    >(nameof(SubmitText));

    private bool _isSubmitting;

    public ContentDialog()
    {
        InitializeComponent();
        DataContext = this;
    }

    public event EventHandler? SecondaryRequested;

    public string? CopiedToolTip
    {
        get => GetValue(CopiedToolTipProperty);
        set => SetValue(CopiedToolTipProperty, value);
    }

    public string? CopyText
    {
        get => GetValue(CopyTextProperty);
        set => SetValue(CopyTextProperty, value);
    }

    public string? CopyToolTip
    {
        get => GetValue(CopyToolTipProperty);
        set => SetValue(CopyToolTipProperty, value);
    }

    public object? DialogContent
    {
        get => GetValue(DialogContentProperty);
        set => SetValue(DialogContentProperty, value);
    }

    public string? DialogTitle
    {
        get => GetValue(DialogTitleProperty);
        set => SetValue(DialogTitleProperty, value);
    }

    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    public bool IsSecondaryEnabled
    {
        get => GetValue(IsSecondaryEnabledProperty);
        set => SetValue(IsSecondaryEnabledProperty, value);
    }

    public bool IsSubmitEnabled
    {
        get => GetValue(IsSubmitEnabledProperty);
        set => SetValue(IsSubmitEnabledProperty, value);
    }

    public Geometry? SecondaryIcon
    {
        get => GetValue(SecondaryIconProperty);
        set => SetValue(SecondaryIconProperty, value);
    }

    public string? SecondaryText
    {
        get => GetValue(SecondaryTextProperty);
        set => SetValue(SecondaryTextProperty, value);
    }

    public Geometry? SubmitIcon
    {
        get => GetValue(SubmitIconProperty);
        set => SetValue(SubmitIconProperty, value);
    }

    public string? SubmitText
    {
        get => GetValue(SubmitTextProperty);
        set => SetValue(SubmitTextProperty, value);
    }

    public Func<Task<string?>>? SubmitAction { get; set; }

    public Func<bool>? SubmitValidator { get; set; }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    private void OnCancelClicked(object? sender, PointerPressedEventArgs e)
    {
        Close();
    }

    private void OnCopyClicked(object? sender, PointerPressedEventArgs e)
    {
        _ = CopyToClipboardAsync();
    }

    private void OnSecondaryClicked(object? sender, RoutedEventArgs e)
    {
        SecondaryRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnSubmitClicked(object? sender, RoutedEventArgs e)
    {
        _ = ExecuteSubmitAsync();
    }

    private void ShowCopiedIcon()
    {
        CopyIcon.Bind(Path.DataProperty, new DynamicResourceExtension(Constants.CopiedIconKey));
        CopyIcon.Bind(Shape.StrokeProperty, new DynamicResourceExtension(Constants.CopiedIconStrokeKey));
        CopyIcon.Height = double.NaN;
        CopyIcon.Margin = new Thickness((Constants.CopyIconSize - Constants.CopiedIconSize) / 2);
        CopyIcon.VerticalAlignment = VerticalAlignment.Center;
        CopyIcon.Width = Constants.CopiedIconSize;
        ToolTip.SetTip(CopyButton, CopiedToolTip);
    }

    private void ShowCopyIcon()
    {
        CopyIcon.Bind(Path.DataProperty, new DynamicResourceExtension(Constants.CopyIconKey));
        CopyIcon.ClearValue(Shape.StrokeProperty);
        CopyIcon.Height = Constants.CopyIconSize;
        CopyIcon.Margin = new Thickness(0);
        CopyIcon.ClearValue(Layoutable.VerticalAlignmentProperty);
        CopyIcon.Width = Constants.CopyIconSize;
        ToolTip.SetIsOpen(CopyButton, false);
        ToolTip.SetTip(CopyButton, CopyToolTip);
    }

    private async Task CopyToClipboardAsync()
    {
        if (CopyText is null || Clipboard is null)
        {
            return;
        }

        await Clipboard.SetTextAsync(CopyText);

        ShowCopiedIcon();
        await Task.Delay(Constants.CopiedToolTipDelayMilliseconds);
        ToolTip.SetIsOpen(CopyButton, true);
        await Task.Delay(Constants.CopiedIconDurationMilliseconds - Constants.CopiedToolTipDelayMilliseconds);
        ShowCopyIcon();
    }

    private async Task ExecuteSubmitAsync()
    {
        if (_isSubmitting || SubmitValidator?.Invoke() == false)
        {
            return;
        }

        if (SubmitAction is not null)
        {
            _isSubmitting = true;
            ErrorText = null;

            try
            {
                string? error = await SubmitAction();

                if (error is not null)
                {
                    ErrorText = error;
                    return;
                }
            }
            finally
            {
                _isSubmitting = false;
            }
        }

        Close(true);
    }
}
