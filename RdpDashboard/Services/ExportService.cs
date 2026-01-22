using System.IO;
using System.IO.Compression;
using System.Text.Json;
using RdpDashboard.Models;

namespace RdpDashboard.Services;

public class ExportService
{
    private readonly SettingsService _settingsService;
    private readonly IconService _iconService;

    public ExportService(SettingsService settingsService, IconService iconService)
    {
        _settingsService = settingsService;
        _iconService = iconService;
    }

    public void ExportToZip(AppSettings settings, IEnumerable<AppEntry> selectedApps, string zipPath)
    {
        var apps = selectedApps.ToList();
        if (apps.Count == 0)
        {
            throw new InvalidOperationException("No apps selected for export.");
        }

        settings.IconOverrides ??= new Dictionary<string, string>();

        var tempRoot = Path.Combine(Path.GetTempPath(), $"RdpDashboardExport_{Guid.NewGuid():N}");
        var packageRoot = Path.Combine(tempRoot, "RdpDashboard");
        Directory.CreateDirectory(packageRoot);

        CopyDirectory(AppContext.BaseDirectory, packageRoot);

        var appsFolder = Path.Combine(packageRoot, "apps");
        var iconsFolder = Path.Combine(packageRoot, "icons");
        Directory.CreateDirectory(appsFolder);
        Directory.CreateDirectory(iconsFolder);

        var exportSettings = new AppSettings
        {
            AppsFolder = "apps",
            Theme = settings.Theme,
            AccentColor = settings.AccentColor,
            FontFamily = settings.FontFamily,
            FontSize = settings.FontSize,
            IconOverrides = new Dictionary<string, string>()
        };

        var nameUsage = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var app in apps)
        {
            var originalName = Path.GetFileName(app.FilePath);
            var destName = EnsureUniqueName(originalName, nameUsage);
            var destPath = Path.Combine(appsFolder, destName);
            File.Copy(app.FilePath, destPath, true);

            var sourceFolder = Path.GetDirectoryName(app.FilePath) ?? string.Empty;
            var sourceBase = Path.GetFileNameWithoutExtension(app.FilePath);
            var destBase = Path.GetFileNameWithoutExtension(destName);
            foreach (var ext in new[] { ".png", ".ico", ".jpg", ".jpeg" })
            {
                var sourceIcon = Path.Combine(sourceFolder, sourceBase + ext);
                if (File.Exists(sourceIcon))
                {
                    var destIcon = Path.Combine(appsFolder, destBase + ext);
                    File.Copy(sourceIcon, destIcon, true);
                }
            }

            if (settings.IconOverrides.TryGetValue(app.FileKey, out var storedIcon))
            {
                var iconPath = _iconService.ResolveIconPath(storedIcon);
                if (!string.IsNullOrWhiteSpace(iconPath) && File.Exists(iconPath))
                {
                    var iconExt = Path.GetExtension(iconPath);
                    var iconName = Path.GetFileNameWithoutExtension(destName) + iconExt;
                    var iconDestPath = Path.Combine(iconsFolder, iconName);
                    File.Copy(iconPath, iconDestPath, true);
                    exportSettings.IconOverrides[destName] = Path.Combine("icons", iconName);
                }
            }
        }

        var settingsPath = Path.Combine(packageRoot, "settings.json");
        var json = JsonSerializer.Serialize(exportSettings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(settingsPath, json);

        if (File.Exists(zipPath))
        {
            File.Delete(zipPath);
        }
        ZipFile.CreateFromDirectory(packageRoot, zipPath, CompressionLevel.Optimal, false);

        try
        {
            Directory.Delete(tempRoot, true);
        }
        catch (IOException)
        {
        }
    }

    private static string EnsureUniqueName(string fileName, Dictionary<string, int> usage)
    {
        if (!usage.TryGetValue(fileName, out var count))
        {
            usage[fileName] = 1;
            return fileName;
        }

        var name = Path.GetFileNameWithoutExtension(fileName);
        var ext = Path.GetExtension(fileName);
        count++;
        usage[fileName] = count;
        return $"{name}-{count}{ext}";
    }

    private static void CopyDirectory(string sourceDir, string targetDir)
    {
        foreach (var directory in Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(sourceDir, directory);
            Directory.CreateDirectory(Path.Combine(targetDir, relative));
        }

        foreach (var file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(sourceDir, file);
            var target = Path.Combine(targetDir, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target) ?? targetDir);
            File.Copy(file, target, true);
        }
    }
}
