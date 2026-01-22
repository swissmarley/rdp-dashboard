using System.Windows.Media;

namespace RdpDashboard.Models;

public class AppEntry
{
    public string Name { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public string FileKey { get; init; } = string.Empty;
    public ImageSource? Icon { get; init; }
    public bool IsSelected { get; set; }
}
