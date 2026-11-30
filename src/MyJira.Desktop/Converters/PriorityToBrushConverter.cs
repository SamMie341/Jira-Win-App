using MyJira.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace MyJira.Desktop.Converters;

public class PriorityToBrushConverter : IValueConverter
{
    private static readonly Brush CriticalBg = CreateBrush(0xFF, 0xEB, 0xE6);
    private static readonly Brush CriticalFg = CreateBrush(0xBF, 0x26, 0x00);
    private static readonly Brush HighBg = CreateBrush(0xFF, 0xF0, 0xB3);
    private static readonly Brush HighFg = CreateBrush(0xB6, 0x5C, 0x00);
    private static readonly Brush MediumBg = CreateBrush(0xDE, 0xEB, 0xFF);
    private static readonly Brush MediumFg = CreateBrush(0x00, 0x52, 0xCC);
    private static readonly Brush LowBg = CreateBrush(0xE3, 0xFC, 0xEF);
    private static readonly Brush LowFg = CreateBrush(0x00, 0x66, 0x44);

    public object Convert(object value, Type targetType, object parameter, CultureInfo
         culture)
    {
        var isBackground = string.Equals(parameter as string, "Background", StringComparison.OrdinalIgnoreCase);

        if (value is not IssuePriority priority)
            return isBackground ? MediumBg : MediumFg;
        return (priority, isBackground) switch
        {
            (IssuePriority.Critical, true) => CriticalBg,
            (IssuePriority.Critical, false) => CriticalFg,
            (IssuePriority.High, true) => HighBg,
            (IssuePriority.High, false) => HighFg,
            (IssuePriority.Medium, true) => MediumBg,
            (IssuePriority.Medium, false) => MediumFg,
            (IssuePriority.Low, true) => LowBg,
            (IssuePriority.Low, false) => LowFg,
            _ => isBackground ? MediumBg : MediumFg
        };
    }


    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
private static Brush CreateBrush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }
}
