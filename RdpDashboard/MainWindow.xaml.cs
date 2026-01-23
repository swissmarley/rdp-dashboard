using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using RdpDashboard.Models;
using RdpDashboard.Services;

namespace RdpDashboard;

public partial class MainWindow : Window
{
    private readonly SettingsService _settingsService = new();
    private readonly IconService _iconService;
    private readonly ExportService _exportService;
    private readonly ObservableCollection<AppEntry> _apps = new();
    private AppSettings _settings = new();
    private ImageSource? _defaultIcon;
    public bool IsAdminMode { get; }

    public MainWindow()
    {
        IsAdminMode = !_settingsService.IsPortable;
        InitializeComponent();
        DataContext = this;
        _iconService = new IconService(_settingsService);
        _exportService = new ExportService(_settingsService, _iconService);
        LoadSettings();
        AppsList.ItemsSource = _apps;
        RefreshApps();
    }

    private void LoadSettings()
    {
        _settings = _settingsService.Load();
        _settings.IconOverrides ??= new Dictionary<string, string>();
        ThemeManager.Apply(_settings);
        _defaultIcon = CreateDefaultIcon();
    }

    private void RefreshApps()
    {
        _apps.Clear();

        var appsFolder = _settingsService.ResolvePath(_settings.AppsFolder);
        if (string.IsNullOrWhiteSpace(appsFolder) || !Directory.Exists(appsFolder))
        {
            UpdateEmptyState();
            return;
        }

        foreach (var file in Directory.GetFiles(appsFolder, "*.rdp", SearchOption.TopDirectoryOnly))
        {
            var name = Path.GetFileNameWithoutExtension(file);
            var fileKey = Path.GetFileName(file);
            var icon = LoadAppIcon(file, fileKey);
            _apps.Add(new AppEntry { Name = name, FilePath = file, FileKey = fileKey, Icon = icon });
        }

        UpdateEmptyState();
    }

    private void UpdateEmptyState()
    {
        AppsCount.Text = _apps.Count == 1 ? "1 app" : $"{_apps.Count} apps";
        EmptyState.Visibility = _apps.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private ImageSource LoadAppIcon(string rdpPath, string fileKey)
    {
        var customIconPath = _iconService.GetCustomIconPath(_settings, fileKey);
        if (!string.IsNullOrWhiteSpace(customIconPath))
        {
            return LoadBitmap(customIconPath);
        }

        var folder = Path.GetDirectoryName(rdpPath) ?? string.Empty;
        var baseName = Path.GetFileNameWithoutExtension(rdpPath);
        var iconPath = new[] { ".png", ".ico", ".jpg", ".jpeg" }
            .Select(ext => Path.Combine(folder, baseName + ext))
            .FirstOrDefault(File.Exists);

        if (!string.IsNullOrWhiteSpace(iconPath))
        {
            return LoadBitmap(iconPath);
        }

        return _defaultIcon ?? CreateDefaultIcon();
    }

    private static ImageSource LoadBitmap(string path)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(path, UriKind.Absolute);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    private static ImageSource CreateDefaultIcon()
    {
        using var icon = System.Drawing.SystemIcons.Application;
        var source = Imaging.CreateBitmapSourceFromHIcon(
            icon.Handle,
            Int32Rect.Empty,
            BitmapSizeOptions.FromEmptyOptions());
        source.Freeze();
        return source;
    }

    private void AppsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (AppsList.SelectedItem is not AppEntry app)
        {
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = app.FilePath,
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(this, $"Failed to launch: {ex.Message}", "Launch Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshApps();
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var app in _apps)
        {
            app.IsSelected = true;
        }
        AppsList.Items.Refresh();
    }

    private void ClearSelection_Click(object sender, RoutedEventArgs e)
    {
        foreach (var app in _apps)
        {
            app.IsSelected = false;
        }
        AppsList.SelectedItem = null;
        AppsList.Items.Refresh();
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            _settingsService.Save(_settings);
            ThemeManager.Apply(_settings);
            RefreshApps();
        }
    }

    private void SetIcon_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not AppEntry app)
        {
            return;
        }

        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Image Files (*.png;*.ico;*.jpg;*.jpeg)|*.png;*.ico;*.jpg;*.jpeg",
            Title = "Select an icon image"
        };

        if (dialog.ShowDialog(this) == true)
        {
            _iconService.SetCustomIcon(_settings, app.FileKey, dialog.FileName);
            _settingsService.Save(_settings);
            RefreshApps();
        }
    }

    private void ClearIcon_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not AppEntry app)
        {
            return;
        }

        _iconService.ClearCustomIcon(_settings, app.FileKey);
        _settingsService.Save(_settings);
        RefreshApps();
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedApps = _apps.Where(app => app.IsSelected).ToList();
        if (selectedApps.Count == 0)
        {
            System.Windows.MessageBox.Show(this, "Select at least one app to export.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Zip Files (*.zip)|*.zip",
            FileName = "RdpDashboardPackage.zip",
            Title = "Export Dashboard Package"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            _exportService.ExportToZip(_settings, selectedApps, dialog.FileName);
            System.Windows.MessageBox.Show(this, "Export complete.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(this, $"Export failed: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
