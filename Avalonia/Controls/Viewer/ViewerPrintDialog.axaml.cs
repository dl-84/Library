using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Controls.Viewer.Models;

namespace Controls.Viewer;

/// <inheritdoc/>
internal partial class ViewerPrintDialog : Window
{
    private const int MaximumPage = 99;

    public ViewerPrintDialog(IReadOnlyList<PrinterModel> printers, int pageCount)
    {
        InitializeComponent();

        int lastPage = pageCount > 0 ? Math.Min(pageCount, MaximumPage) : MaximumPage;
        FirstPageInput.Maximum = lastPage;
        LastPageInput.Maximum = lastPage;
        FirstPageInput.Value = 1;
        LastPageInput.Value = pageCount > 0 ? lastPage : 1;

        PrinterComboBox.ItemsSource = printers;
        PrinterComboBox.SelectedItem = printers.FirstOrDefault(printer => printer.IsDefault) ?? printers[0];
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape)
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

        ColorSwitch.IsChecked = printer.IsColorDefault;
        ColorSwitch.IsEnabled = printer.ColorValue is not null && printer.GrayValue is not null;
        ColorUnsupportedText.IsVisible = printer.ColorValue is null;
        DuplexSwitch.IsChecked = printer is { SupportsDuplex: true, IsDuplexDefault: true };
        DuplexSwitch.IsEnabled = printer.SupportsDuplex;
        DuplexUnsupportedText.IsVisible = !printer.SupportsDuplex;
    }

    private void OnPrintClicked(object? sender, RoutedEventArgs e)
    {
        if (PrinterComboBox.SelectedItem is not PrinterModel printer)
        {
            return;
        }

        bool isRange = PageRangeRadioButton.IsChecked == true;

        Close(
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
