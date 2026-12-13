using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Controls.InfoDialog.Enum;
using Controls.InfoDialog.Utils;

namespace Controls.InfoDialog;

/// <inheritdoc/>
public partial class InfoDialog : Window
{
    public static readonly StyledProperty<string?> CloseTextProperty = AvaloniaProperty.Register<InfoDialog, string?>(
        nameof(CloseText)
    );

    public static readonly StyledProperty<string?> CopiedToolTipProperty = AvaloniaProperty.Register<
        InfoDialog,
        string?
    >(nameof(CopiedToolTip));

    public static readonly StyledProperty<string?> CopyToolTipProperty = AvaloniaProperty.Register<InfoDialog, string?>(
        nameof(CopyToolTip)
    );

    public static readonly StyledProperty<string?> DialogTitleProperty = AvaloniaProperty.Register<InfoDialog, string?>(
        nameof(DialogTitle)
    );

    public static readonly StyledProperty<IconType> IconTypeProperty = AvaloniaProperty.Register<InfoDialog, IconType>(
        nameof(IconType)
    );

    public static readonly StyledProperty<string?> MessageProperty = AvaloniaProperty.Register<InfoDialog, string?>(
        nameof(Message)
    );

    public InfoDialog()
    {
        InitializeComponent();
        DataContext = this;
        UpdateIcon();
    }

    public string? CloseText
    {
        get => GetValue(CloseTextProperty);
        set => SetValue(CloseTextProperty, value);
    }

    public string? CopiedToolTip
    {
        get => GetValue(CopiedToolTipProperty);
        set => SetValue(CopiedToolTipProperty, value);
    }

    public string? CopyToolTip
    {
        get => GetValue(CopyToolTipProperty);
        set => SetValue(CopyToolTipProperty, value);
    }

    public string? DialogTitle
    {
        get => GetValue(DialogTitleProperty);
        set => SetValue(DialogTitleProperty, value);
    }

    public IconType IconType
    {
        get => GetValue(IconTypeProperty);
        set => SetValue(IconTypeProperty, value);
    }

    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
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

        if (change.Property == IconTypeProperty)
        {
            UpdateIcon();
        }

        if (change.Property == IconTypeProperty || change.Property == MessageProperty)
        {
            CopyButton.IsVisible = IconType != IconType.Info && !string.IsNullOrEmpty(Message);
        }
    }

    private async Task CopyToClipboardAsync()
    {
        if (Message is null || Clipboard is null)
        {
            return;
        }

        await Clipboard.SetTextAsync(Message);

        ShowCopiedIcon();
        await Task.Delay(Constants.CopiedToolTipDelayMilliseconds);
        ToolTip.SetIsOpen(CopyButton, true);
        await Task.Delay(Constants.CopiedIconDurationMilliseconds - Constants.CopiedToolTipDelayMilliseconds);
        ShowCopyIcon();
    }

    private void OnCloseButtonClicked(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnCloseClicked(object? sender, PointerPressedEventArgs e)
    {
        Close();
    }

    private void OnCopyClicked(object? sender, PointerPressedEventArgs e)
    {
        _ = CopyToClipboardAsync();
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

    private void UpdateIcon()
    {
        string iconKey = IconType switch
        {
            IconType.Info => Constants.InfoIconKey,
            IconType.Error => Constants.ErrorIconKey,
            _ => Constants.WarningIconKey,
        };
        string brushKey = IconType switch
        {
            IconType.Warning => Constants.WarningBrushKey,
            IconType.Error => Constants.ErrorBrushKey,
            _ => Constants.InfoBrushKey,
        };

        IconImage.Bind(Path.DataProperty, IconImage.GetResourceObservable(iconKey));
        IconImage.Bind(Shape.StrokeProperty, IconImage.GetResourceObservable(brushKey));
    }
}
