using System;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using Controls.Viewer.Services.Localization;

namespace Controls.Viewer.Extensions;

public class LocalizationExtension(string key) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new Binding(nameof(LocalizationSourceAdapter.Value))
        {
            Source = new LocalizationSourceAdapter(key),
            Mode = BindingMode.OneWay,
        };
    }
}
