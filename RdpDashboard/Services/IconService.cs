using System.IO;
using System.Security.Cryptography;
using System.Text;
using RdpDashboard.Models;

namespace RdpDashboard.Services;

public class IconService
{
    private readonly SettingsService _settingsService;

    public IconService(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public string GetIconsFolder()
    {
        var folder = Path.Combine(_settingsService.SettingsRoot, "icons");
        Directory.CreateDirectory(folder);
        return folder;
    }

    public string? ResolveIconPath(string? storedPath)
    {
        if (string.IsNullOrWhiteSpace(storedPath))
        {
            return null;
        }

        return Path.IsPathRooted(storedPath)
            ? storedPath
            : Path.GetFullPath(Path.Combine(_settingsService.SettingsRoot, storedPath));
    }

    public string? GetCustomIconPath(AppSettings settings, string fileKey)
    {
        if (!settings.IconOverrides.TryGetValue(fileKey, out var storedPath))
        {
            return null;
        }

        var resolved = ResolveIconPath(storedPath);
        return resolved != null && File.Exists(resolved) ? resolved : null;
    }

    public void SetCustomIcon(AppSettings settings, string fileKey, string sourcePath)
    {
        var iconsFolder = GetIconsFolder();
        var safeName = Sanitize(Path.GetFileNameWithoutExtension(fileKey));
        var extension = Path.GetExtension(sourcePath);
        var hash = BuildHash(fileKey, sourcePath);
        var fileName = $"{safeName}-{hash}{extension}";
        var destination = Path.Combine(iconsFolder, fileName);
        File.Copy(sourcePath, destination, true);
        settings.IconOverrides[fileKey] = Path.Combine("icons", fileName);
    }

    public void ClearCustomIcon(AppSettings settings, string fileKey)
    {
        if (settings.IconOverrides.Remove(fileKey))
        {
            return;
        }
    }

    private static string BuildHash(string fileKey, string sourcePath)
    {
        var info = new FileInfo(sourcePath);
        var seed = $"{fileKey}|{info.Length}|{info.LastWriteTimeUtc.Ticks}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
        return Convert.ToHexString(bytes)[..8].ToLowerInvariant();
    }

    private static string Sanitize(string input)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            builder.Append(invalid.Contains(ch) ? '-' : ch);
        }
        return builder.ToString();
    }
}
