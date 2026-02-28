using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace PhoneService.Converters
{
    public class ReadyForPickupBackgroundConverter : IValueConverter
    {
        private static readonly IBrush ReadyBg = new SolidColorBrush(Color.Parse("#3322C55E")); // мягкий зелёный ~20%

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var s = value?.ToString();
            return string.Equals(s, "Готов к выдаче", StringComparison.OrdinalIgnoreCase)
                ? ReadyBg
                : Brushes.Transparent;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public class ReadyForPickupBorderConverter : IValueConverter
    {
        private static readonly IBrush ReadyBorder = new SolidColorBrush(Color.Parse("#5522C55E")); // чуть заметнее

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var s = value?.ToString();
            return string.Equals(s, "Готов к выдаче", StringComparison.OrdinalIgnoreCase)
                ? ReadyBorder
                : Brushes.Transparent;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}