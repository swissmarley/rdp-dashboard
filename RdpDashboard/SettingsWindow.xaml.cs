using System.Linq;
using System.Windows;
using System.Windows.Media;
using RdpDashboard.Models;
using RdpDashboard.Services;

namespace RdpDashboard;

public partial class SettingsWindow : Window
{
    public AppSettings Settings { get; private set; }

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        Settings = new AppSettings
        {
            AppsFolder = settings.AppsFolder,
            Theme = settings.Theme,
            AccentColor = settings.AccentColor,
            FontFamily = settings.FontFamily,
            FontSize = settings.FontSize
        };

        AppsFolderTextBox.Text = Settings.AppsFolder;
        AccentColorTextBox.Text = Settings.AccentColor;
        ThemeCombo.SelectedIndex = Settings.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

        FontCombo.ItemsSource = Fonts.SystemFontFamilies.Select(f => f.Source).OrderBy(f => f).ToList();
        FontCombo.SelectedItem = Settings.FontFamily;

        FontSizeSlider.Value = Settings.FontSize;
        FontSizeValue.Text = Settings.FontSize.ToString("F0");
        FontSizeSlider.ValueChanged += (_, _) =>
        {
            FontSizeValue.Text = FontSizeSlider.Value.ToString("F0");
        };
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select the folder that contains your RemoteApp .rdp files",
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            AppsFolderTextBox.Text = dialog.SelectedPath;
        }
    }

    private void AccentPreset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button button)
        {
            AccentColorTextBox.Text = button.Content?.ToString() ?? AccentColorTextBox.Text;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        Settings.AppsFolder = AppsFolderTextBox.Text.Trim();
        Settings.Theme = (ThemeCombo.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Light";
        Settings.AccentColor = AccentColorTextBox.Text.Trim();
        Settings.FontFamily = FontCombo.SelectedItem?.ToString() ?? Settings.FontFamily;
        Settings.FontSize = FontSizeSlider.Value;

        ThemeManager.Apply(Settings);

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
