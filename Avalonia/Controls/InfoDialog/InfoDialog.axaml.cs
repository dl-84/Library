using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Controls.InfoDialog.Enum;

namespace Controls.InfoDialog;

public partial class InfoDialog : Window
{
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
    }

    private static IBrush? GetThemeBrush(string key)
    {
        if (Application.Current is null)
        {
            return null;
        }

        Application.Current.TryGetResource(key, Application.Current.ActualThemeVariant, out object? resource);
        return resource as IBrush;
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
        string iconKey = IconType == IconType.Info ? "InfoOutlineIcon" : "WarningOutlineIcon";
        string brushKey = IconType switch
        {
            IconType.Warning => "WarningBrush",
            IconType.Error => "ErrorBrush",
            _ => "InteractiveBrush",
        };

        IconImage.Data = this.TryFindResource(iconKey, out object? resource) ? resource as Geometry : null;
        IconImage.Stroke = GetThemeBrush(brushKey);
    }
}
