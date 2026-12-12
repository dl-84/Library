namespace Controls.TimeInput.Utils;

internal static class Constants
{
    public const string ErrorClass = "error";

    public const string HourFormat = $"{Hour}{Hour}";

    public const string MinuteFormat = $"{Minute}{Minute}";

    public const string PlaceholderText = "--";

    public const char TimeSeparator = ':';

    public static readonly string DisplayFormat = $"{HourFormat}{TimeSeparator}{MinuteFormat}";

    public static readonly string InputFormat = $"{Hour}{TimeSeparator}{MinuteFormat}";

    private const string Hour = "H";

    private const string Minute = "m";
}
