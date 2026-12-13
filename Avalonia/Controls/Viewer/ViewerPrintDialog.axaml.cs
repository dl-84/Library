using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Controls.Viewer.Models;
using Controls.Viewer.Resources.Lang;
using Controls.Viewer.Services.Localization;
using Controls.Viewer.Utils;

namespace Controls.Viewer;

/// <inheritdoc/>
internal partial class ViewerPrintDialog : Window
{
    private bool _isBusy;

    public ViewerPrintDialog(int pageCount)
    {
        InitializeComponent();

        int lastPage = pageCount > 0 ? Math.Min(pageCount, Constants.MaximumPage) : Constants.MaximumPage;
        FirstPageInput.Maximum = lastPage;
        LastPageInput.Maximum = lastPage;
        FirstPageInput.Value = 1;
        LastPageInput.Value = pageCount > 0 ? lastPage : 1;

        if (pageCount > 0)
        {
            string key = pageCount == 1 ? nameof(Messages.PagesDescriptionSingle) : nameof(Messages.PagesDescription);
            PagesDescriptionText.Text = string.Format(LocalizationService.Instance[key], pageCount);
        }
    }

    public event EventHandler<PrintSettingsModel>? PrintRequested;

    public void ShowPrinters(IReadOnlyList<PrinterModel> printers)
    {
        PrinterComboBox.ItemsSource = printers;
        PrinterComboBox.SelectedItem = printers.FirstOrDefault(printer => printer.IsDefault) ?? printers[0];
        Form.IsEnabled = true;
        LoadingBar.IsVisible = false;
        PrintButton.IsEnabled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape && !_isBusy)
        {
            Close();
        }
    }

    private void OnCloseClicked(object? sender, PointerPressedEventArgs e)
    {
        Close();
    }

    private void OnFirstPageChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        FirstPageInput.Value ??= 1;

        if (LastPageInput.Value < FirstPageInput.Value)
        {
            LastPageInput.Value = FirstPageInput.Value;
        }
    }

    private void OnLastPageChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        LastPageInput.Value ??= LastPageInput.Maximum;

        if (FirstPageInput.Value > LastPageInput.Value)
        {
            FirstPageInput.Value = LastPageInput.Value;
        }
    }

    private void OnPageRangeChanged(object? sender, RoutedEventArgs e)
    {
        bool isRange = PageRangeRadioButton.IsChecked == true;
        FirstPageInput.IsEnabled = isRange;
        LastPageInput.IsEnabled = isRange;
    }

    private void OnPrinterChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (PrinterComboBox.SelectedItem is not PrinterModel printer)
        {
            return;
        }

        bool canChooseColor = printer.ColorValue is not null && printer.GrayValue is not null;

        DefaultPrinterText.Opacity = printer.IsDefault ? 1 : 0;
        ColorSwitch.IsChecked = printer.IsColorDefault;
        ColorSwitch.IsEnabled = canChooseColor;
        ColorDescriptionText.IsVisible = canChooseColor;
        ColorUnavailableText.IsVisible = !canChooseColor;
        DuplexSwitch.IsChecked = false;
        DuplexSwitch.IsEnabled = printer.SupportsDuplex;
        DuplexDescriptionText.IsVisible = printer.SupportsDuplex;
        DuplexUnavailableText.IsVisible = !printer.SupportsDuplex;
    }

    private void OnPrintClicked(object? sender, RoutedEventArgs e)
    {
        if (PrinterComboBox.SelectedItem is not PrinterModel printer)
        {
            return;
        }

        bool isRange = PageRangeRadioButton.IsChecked == true;

        _isBusy = true;
        CloseButton.IsEnabled = false;
        Form.IsEnabled = false;
        LoadingBar.IsVisible = true;
        PrintButton.IsEnabled = false;
        PrintInfoText.IsVisible = true;

        PrintRequested?.Invoke(
            this,
            new PrintSettingsModel
            {
                Copies = (int)(CopiesInput.Value ?? 1),
                FirstPage = isRange ? (int?)FirstPageInput.Value : null,
                IsColor = ColorSwitch.IsChecked == true,
                IsDuplex = DuplexSwitch.IsChecked == true,
                LastPage = isRange ? (int?)LastPageInput.Value : null,
                Printer = printer,
            }
        );
    }
}
