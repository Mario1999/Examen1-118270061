// Views/Converters/Base64ToImageConverter.cs
using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Examen1_118270061.Helpers;

namespace Examen1_118270061.Views.Converters
{
    public class Base64ToImageConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return ImageBase64Helper.Base64ToImageSource(value as string);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }
}
