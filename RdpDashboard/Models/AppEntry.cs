using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace RdpDashboard.Models;

public class AppEntry : INotifyPropertyChanged
{
    public string Name { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public string FileKey { get; init; } = string.Empty;
    private ImageSource? _icon;
    private bool _isSelected;

    public ImageSource? Icon
    {
        get => _icon;
        set
        {
            if (Equals(value, _icon))
            {
                return;
            }
            _icon = value;
            OnPropertyChanged();
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (value == _isSelected)
            {
                return;
            }
            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
