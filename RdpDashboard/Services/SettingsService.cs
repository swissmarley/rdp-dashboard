using System.IO;
using System.Text.Json;
using RdpDashboard.Models;

namespace RdpDashboard.Services;

public class SettingsService
{
    private readonly string _settingsPath;
    private readonly string _settingsRoot;
    public string SettingsRoot => _settingsRoot;
    public bool IsPortable { get; }

    public SettingsService()
    {
        var baseDir = AppContext.BaseDirectory;
        var portablePath = Path.Combine(baseDir, "settings.json");
        if (File.Exists(portablePath))
        {
            _settingsRoot = baseDir;
            _settingsPath = portablePath;
            IsPortable = true;
            return;
        }

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var folder = Path.Combine(appData, "RdpDashboard");
        Directory.CreateDirectory(folder);
        _settingsRoot = folder;
        _settingsPath = Path.Combine(folder, "settings.json");
    }

    public AppSettings Load()
    {
        if (!File.Exists(_settingsPath))
        {
            return new AppSettings();
        }

        var json = File.ReadAllText(_settingsPath);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_settingsPath, json);
    }

    public string GetSettingsPath() => _settingsPath;

    public string ResolvePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        return Path.IsPathRooted(path) ? path : Path.GetFullPath(Path.Combine(_settingsRoot, path));
    }
}
