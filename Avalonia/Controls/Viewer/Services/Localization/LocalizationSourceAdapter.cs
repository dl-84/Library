using System;
using System.ComponentModel;

namespace Controls.Viewer.Services.Localization;

internal class LocalizationSourceAdapter : INotifyPropertyChanged
{
    public LocalizationSourceAdapter(string key)
    {
        Value = key;
        LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Value => LocalizationService.Instance[field];

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
    }
}
