using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace MouseLabAvaloniaDesktop.Converters;

public class DecimalToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal number ? (int)number : 0;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int number ? (decimal)number : null;
}

public class DecimalToDoubleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal number ? (double)number : 0d;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is double number ? (decimal)number : null;
}
