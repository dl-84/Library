using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Controls.SelectDialog;

/// <inheritdoc/>
public partial class SelectDialog : Window
{
    public static readonly StyledProperty<string?> DialogTitleProperty = AvaloniaProperty.Register<
        SelectDialog,
        string?
    >(nameof(DialogTitle));

    public static readonly StyledProperty<string?> HintProperty = AvaloniaProperty.Register<SelectDialog, string?>(
        nameof(Hint)
    );

    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<SelectDialog, string?>(
        nameof(Label)
    );

    public static readonly StyledProperty<IEnumerable?> OptionsProperty = AvaloniaProperty.Register<
        SelectDialog,
        IEnumerable?
    >(nameof(Options));

    public static readonly StyledProperty<object?> SelectedItemProperty = AvaloniaProperty.Register<
        SelectDialog,
        object?
    >(nameof(SelectedItem), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<Geometry?> SubmitIconProperty = AvaloniaProperty.Register<
        SelectDialog,
        Geometry?
    >(nameof(SubmitIcon));

    public static readonly StyledProperty<string?> SubmitTextProperty = AvaloniaProperty.Register<
        SelectDialog,
        string?
    >(nameof(SubmitText));

    public SelectDialog()
    {
        InitializeComponent();
        DataContext = this;
    }

    public string? DialogTitle
    {
        get => GetValue(DialogTitleProperty);
        set => SetValue(DialogTitleProperty, value);
    }

    public string? Hint
    {
        get => GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public IEnumerable? Options
    {
        get => GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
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
        Close(false);
    }

    private void OnSubmitClicked(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }
}
