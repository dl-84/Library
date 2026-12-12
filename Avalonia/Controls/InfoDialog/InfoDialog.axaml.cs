using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Controls.InfoDialog.Enum;

namespace Controls.InfoDialog;

/// <inheritdoc/>
public partial class InfoDialog : Window
{
    public static readonly StyledProperty<string?> CloseTextProperty = AvaloniaProperty.Register<InfoDialog, string?>(
        nameof(CloseText)
    );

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

    private async Task CopyToClipboardAsync()
    {
        if (Message is not null && Clipboard is not null)
        {
            await Clipboard.SetTextAsync(Message);
        }
    }

    private void UpdateIcon()
    {
        string iconKey = IconType switch
        {
            IconType.Info => "InfoOutlineIcon",
            IconType.Error => "ErrorOutlineIcon",
            _ => "WarningOutlineIcon",
        };
        string brushKey = IconType switch
        {
            IconType.Warning => "WarningBrush",
            IconType.Error => "ErrorBrush",
            _ => "InteractiveBrush",
        };

        IconImage.Bind(Path.DataProperty, IconImage.GetResourceObservable(iconKey));
        IconImage.Bind(Shape.StrokeProperty, IconImage.GetResourceObservable(brushKey));
    }
}
