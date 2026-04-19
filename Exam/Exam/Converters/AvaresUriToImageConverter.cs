using System.Globalization;
using System.IO;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Exam.Converters;

/// <summary>Путь к локальному файлу или avares:// URI → Bitmap для Image.Source.</summary>
public sealed class AvaresUriToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string uriText || string.IsNullOrWhiteSpace(uriText))
            return null;

        try
        {
            if (uriText.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
            {
                var uri = new Uri(uriText, UriKind.Absolute);
                return new Bitmap(AssetLoader.Open(uri));
            }

            if (File.Exists(uriText))
                return new Bitmap(uriText);
        }
        catch
        {
            return null;
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
