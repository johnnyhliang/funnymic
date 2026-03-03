using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace FunnyMic.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isActive = value is bool b && b;
        return isActive
            ? new SolidColorBrush(Color.FromRgb(34, 197, 94))   // green-500
            : new SolidColorBrush(Color.FromRgb(63, 63, 70));   // zinc-700
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class LevelToWidthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is float level)
        {
            double maxWidth = 400;
            if (parameter is string s && double.TryParse(s, out double mw))
                maxWidth = mw;
            return level * maxWidth;
        }
        return 0.0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class LevelToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is float level)
        {
            if (level > 0.9f)
                return new SolidColorBrush(Color.FromRgb(239, 68, 68));   // red-500
            if (level > 0.6f)
                return new SolidColorBrush(Color.FromRgb(234, 179, 8));   // yellow-500
            return new SolidColorBrush(Color.FromRgb(34, 197, 94));       // green-500
        }
        return new SolidColorBrush(Color.FromRgb(34, 197, 94));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
