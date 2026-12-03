using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace MouseLabAvaloniaDesktop.Converters;

public class DecimalToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int number ? (decimal)number : value is decimal dec ? dec : 0m;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal dec ? (int)dec : value is int number ? number : null;
}

public class DecimalToDoubleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is double number ? (decimal)number : value is decimal dec ? dec : 0m;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal dec ? (double)dec : value is double number ? number : null;
}
