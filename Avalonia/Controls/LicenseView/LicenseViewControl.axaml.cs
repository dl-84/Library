using System;
using System.Collections.Generic;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Controls.LicenseView.Models;

namespace Controls.LicenseView;

/// <inheritdoc/>
public partial class LicenseViewControl : UserControl
{
    public static readonly StyledProperty<string?> ApplicationHeaderProperty = AvaloniaProperty.Register<
        LicenseViewControl,
        string?
    >(nameof(ApplicationHeader));

    public static readonly StyledProperty<IEnumerable<PackageModel>?> ApplicationItemsProperty =
        AvaloniaProperty.Register<LicenseViewControl, IEnumerable<PackageModel>?>(nameof(ApplicationItems));

    public static readonly StyledProperty<string?> ThirdPartyHeaderProperty = AvaloniaProperty.Register<
        LicenseViewControl,
        string?
    >(nameof(ThirdPartyHeader));

    public static readonly StyledProperty<IEnumerable<PackageModel>?> ThirdPartyItemsProperty =
        AvaloniaProperty.Register<LicenseViewControl, IEnumerable<PackageModel>?>(nameof(ThirdPartyItems));

    public LicenseViewControl()
    {
        InitializeComponent();
    }

    public event EventHandler<string>? LicenseContentRequested;

    public string? ApplicationHeader
    {
        get => GetValue(ApplicationHeaderProperty);
        set => SetValue(ApplicationHeaderProperty, value);
    }

    public IEnumerable<PackageModel>? ApplicationItems
    {
        get => GetValue(ApplicationItemsProperty);
        set => SetValue(ApplicationItemsProperty, value);
    }

    public string? ThirdPartyHeader
    {
        get => GetValue(ThirdPartyHeaderProperty);
        set => SetValue(ThirdPartyHeaderProperty, value);
    }

    public IEnumerable<PackageModel>? ThirdPartyItems
    {
        get => GetValue(ThirdPartyItemsProperty);
        set => SetValue(ThirdPartyItemsProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ApplicationHeaderProperty)
        {
            ApplicationHeaderText.Text = ApplicationHeader;
        }
        else if (change.Property == ApplicationItemsProperty)
        {
            ApplicationRowsControl.ItemsSource = ApplicationItems;
        }
        else if (change.Property == ThirdPartyHeaderProperty)
        {
            ThirdPartyHeaderText.Text = ThirdPartyHeader;
        }
        else if (change.Property == ThirdPartyItemsProperty)
        {
            ThirdPartyRowsControl.ItemsSource = ThirdPartyItems;
        }
    }

    private void OnPointerLinkClicked(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control control)
        {
            return;
        }

        if (control.Tag is string url)
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            return;
        }

        if (control.DataContext is PackageModel { LicenseContent: { } content })
        {
            LicenseContentRequested?.Invoke(this, content);
        }
    }
}
