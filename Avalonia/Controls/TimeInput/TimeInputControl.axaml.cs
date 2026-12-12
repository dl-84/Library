using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Controls.TimeInput.Utils;

namespace Controls.TimeInput;

/// <inheritdoc/>
public partial class TimeInputControl : UserControl
{
    public static readonly StyledProperty<bool> IsRequiredProperty = AvaloniaProperty.Register<TimeInputControl, bool>(
        nameof(IsRequired)
    );

    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<TimeInputControl, string?>(
        nameof(Label)
    );

    public static readonly StyledProperty<TimeOnly?> TimeProperty = AvaloniaProperty.Register<
        TimeInputControl,
        TimeOnly?
    >(nameof(Time), defaultBindingMode: BindingMode.TwoWay);

    private bool _isUpdatingFromText;

    public TimeInputControl()
    {
        InitializeComponent();
        InputTextBox.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        InputTextBox.LostFocus += OnInputLostFocus;
        InputTextBox.TextChanged += OnInputTextChanged;
    }

    public bool IsRequired
    {
        get => GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public TimeOnly? Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public void FocusInput()
    {
        InputTextBox.Focus(NavigationMethod.Tab);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != TimeProperty)
        {
            return;
        }

        HourText.Text = Time?.ToString(Constants.HourFormat, CultureInfo.InvariantCulture) ?? Constants.PlaceholderText;

        MinuteText.Text = Time?.ToString(Constants.MinuteFormat, CultureInfo.InvariantCulture)
            ?? Constants.PlaceholderText;

        if (!_isUpdatingFromText)
        {
            InputTextBox.Text = Time?.ToString(Constants.DisplayFormat, CultureInfo.InvariantCulture);
        }
    }

    private static void OnTextInput(object? sender, TextInputEventArgs e)
    {
        if (
            e.Text is not null
            && e.Text.Any(character => !char.IsAsciiDigit(character) && character != Constants.TimeSeparator)
        )
        {
            e.Handled = true;
        }
    }

    private void OnClockButtonClicked(object? sender, RoutedEventArgs e)
    {
        if (!TimePopup.IsOpen)
        {
            Time ??= TimeOnly.FromDateTime(DateTime.Now);
        }

        TimePopup.IsOpen = !TimePopup.IsOpen;
    }

    private void OnHourDownPressed(object? sender, PointerPressedEventArgs e)
    {
        ShiftTime(-1, 0);
    }

    private void OnHourUpPressed(object? sender, PointerPressedEventArgs e)
    {
        ShiftTime(1, 0);
    }

    private void OnInputLostFocus(object? sender, RoutedEventArgs e)
    {
        InputTextBox.Text = Time?.ToString(Constants.DisplayFormat, CultureInfo.InvariantCulture);
    }

    private void OnInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        bool isParsed = TimeOnly.TryParseExact(
            InputTextBox.Text,
            Constants.InputFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly parsedTime
        );

        _isUpdatingFromText = true;
        Time = isParsed ? parsedTime : null;
        _isUpdatingFromText = false;

        InputTextBox.Classes.Set(Constants.ErrorClass, !string.IsNullOrEmpty(InputTextBox.Text) && !isParsed);
    }

    private void OnMinuteDownPressed(object? sender, PointerPressedEventArgs e)
    {
        ShiftTime(0, -1);
    }

    private void OnMinuteUpPressed(object? sender, PointerPressedEventArgs e)
    {
        ShiftTime(0, 1);
    }

    private void ShiftTime(int hourStep, int minuteStep)
    {
        TimeOnly current = Time ?? TimeOnly.FromDateTime(DateTime.Now);

        Time = new TimeOnly((current.Hour + hourStep + 24) % 24, (current.Minute + minuteStep + 60) % 60);
    }
}
