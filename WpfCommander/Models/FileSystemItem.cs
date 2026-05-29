using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfCommander.Models
{
    public class FileSystemItem : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _type = string.Empty;
        private long? _size;
        private DateTime _dateModified;
        private string _fullPath = string.Empty;
        private bool _isDirectory;
        private bool _isParentItem;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        public long? Size
        {
            get => _size;
            set { _size = value; OnPropertyChanged(); OnPropertyChanged(nameof(SizeText)); }
        }

        public DateTime DateModified
        {
            get => _dateModified;
            set { _dateModified = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateText)); }
        }

        public string FullPath
        {
            get => _fullPath;
            set { _fullPath = value; OnPropertyChanged(); }
        }

        public bool IsDirectory
        {
            get => _isDirectory;
            set { _isDirectory = value; OnPropertyChanged(); }
        }

        public bool IsParentItem
        {
            get => _isParentItem;
            set { _isParentItem = value; OnPropertyChanged(); }
        }

        public string SizeText => IsParentItem || IsDirectory
            ? "-"
            : Size.HasValue
                ? $"{Size.Value:N0} байт"
                : "-";

        public string DateText => IsParentItem
            ? "-"
            : DateModified.ToString("dd.MM.yyyy HH:mm");

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}