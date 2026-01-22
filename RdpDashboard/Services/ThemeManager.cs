using System.Globalization;
using System.Windows;
using System.Windows.Media;
using RdpDashboard.Models;

namespace RdpDashboard.Services;

public static class ThemeManager
{
    public static void Apply(AppSettings settings)
    {
        var resources = System.Windows.Application.Current.Resources;

        var isDark = settings.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase);
        var background = isDark ? "#1F1F1F" : "#F5F5F5";
        var foreground = isDark ? "#F0F0F0" : "#222222";
        var card = isDark ? "#2A2A2A" : "#FFFFFF";
        var border = isDark ? "#3A3A3A" : "#D0D0D0";

        resources["AppBackground"] = new SolidColorBrush(ParseColor(background));
        resources["AppForeground"] = new SolidColorBrush(ParseColor(foreground));
        resources["CardBackground"] = new SolidColorBrush(ParseColor(card));
        resources["CardBorder"] = new SolidColorBrush(ParseColor(border));
        resources["AccentBrush"] = new SolidColorBrush(ParseColor(settings.AccentColor));

        resources["AppFontFamily"] = new System.Windows.Media.FontFamily(settings.FontFamily);
        resources["AppFontSize"] = settings.FontSize;
    }

    private static System.Windows.Media.Color ParseColor(string hex)
    {
        hex = hex.Trim();
        if (!hex.StartsWith("#", StringComparison.Ordinal))
        {
            hex = "#" + hex;
        }

        if (hex.Length == 7)
        {
            try
            {
                return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex);
            }
            catch (FormatException)
            {
                return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2D6CDF");
            }
        }

        if (hex.Length == 9)
        {
            var a = byte.Parse(hex.Substring(1, 2), NumberStyles.HexNumber);
            var r = byte.Parse(hex.Substring(3, 2), NumberStyles.HexNumber);
            var g = byte.Parse(hex.Substring(5, 2), NumberStyles.HexNumber);
            var b = byte.Parse(hex.Substring(7, 2), NumberStyles.HexNumber);
            return System.Windows.Media.Color.FromArgb(a, r, g, b);
        }

        return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2D6CDF");
    }
}
