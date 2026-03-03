using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace FunnyMic.Cross.Converters;

public class LevelColorConverter : IValueConverter
{
    public static readonly LevelColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is float level)
        {
            if (level < 0.5)
                return new SolidColorBrush(Color.FromRgb(34, 211, 238)); // Cyan
            else if (level < 0.8)
                return new SolidColorBrush(Color.FromRgb(251, 146, 60)); // Orange
            else
                return new SolidColorBrush(Color.FromRgb(248, 113, 113)); // Red
        }
        return new SolidColorBrush(Colors.Green);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}