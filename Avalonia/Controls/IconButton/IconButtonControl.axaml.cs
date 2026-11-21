using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Controls.IconButton;

/// <inheritdoc/>
public partial class IconButtonControl : Button
{
    public static readonly StyledProperty<Geometry?> IconProperty = AvaloniaProperty.Register<
        IconButtonControl,
        Geometry?
    >(nameof(Icon));

    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<IconButtonControl, string?>(
        nameof(Text)
    );

    public IconButtonControl()
    {
        InitializeComponent();
    }

    public Geometry? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(Button);
}
