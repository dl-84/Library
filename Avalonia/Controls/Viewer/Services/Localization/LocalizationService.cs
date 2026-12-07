using System;
using System.Globalization;
using Controls.Viewer.Resources.Lang;

namespace Controls.Viewer.Services.Localization;

internal class LocalizationService
{
    private CultureInfo _currentCulture = CultureInfo.CurrentUICulture;

    public event EventHandler? LanguageChanged;

    public static LocalizationService Instance { get; } = new();

    public string this[string key] => Messages.ResourceManager.GetString(key, _currentCulture) ?? key;

    public void SetLanguage(CultureInfo culture)
    {
        _currentCulture = culture;
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
}
