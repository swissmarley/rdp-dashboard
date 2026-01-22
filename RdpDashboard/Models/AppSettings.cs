namespace RdpDashboard.Models;

public class AppSettings
{
    public string AppsFolder { get; set; } = string.Empty;
    public string Theme { get; set; } = "Light";
    public string AccentColor { get; set; } = "#2D6CDF";
    public string FontFamily { get; set; } = "Segoe UI";
    public double FontSize { get; set; } = 13;
    public Dictionary<string, string> IconOverrides { get; set; } = new();
}
