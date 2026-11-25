using System;
using System.IO;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace Controls.Icons;

public class Icons : Styles
{
    public const string LicenseType = "ISC";

    public const string LucideVersion = "1.77.0";

    public Icons(IServiceProvider? serviceProvider = null)
    {
        AvaloniaXamlLoader.Load(serviceProvider, this);
    }

    public static string LicenseContent { get; } = ReadLicenseContent();

    private static string ReadLicenseContent()
    {
        using (Stream stream = typeof(Icons).Assembly.GetManifestResourceStream("Icons.LICENSE")!)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
