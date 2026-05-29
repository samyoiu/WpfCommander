using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using WpfCommander.Models;
using WpfCommander.Services;

namespace WpfCommander.ViewModels
{
    public class PanelViewModel : ViewModelBase
    {
        private readonly FileManagerService _service;
        private bool _suppressDriveChange;

        private string? _selectedDrive;
        private string _currentPath = string.Empty;
        private ObservableCollection<string> _drives = new();
        private ObservableCollection<FileSystemItem> _items = new();
        private FileSystemItem? _selectedItem;
        private bool _isActive;

        public PanelViewModel(FileManagerService service)
        {
            _service = service;
            LoadDrives();

            var firstReady = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady);
            if (firstReady != null)
            {
                LoadPath(firstReady.RootDirectory.FullName);
            }
            else if (Drives.Count > 0)
            {
                LoadPath(Drives[0]);
            }
        }

        public ObservableCollection<string> Drives
        {
            get => _drives;
            set { _drives = value; OnPropertyChanged(); }
        }

        public string? SelectedDrive
        {
            get => _selectedDrive;
            set
            {
                if (_selectedDrive == value)
                    return;

                _selectedDrive = value;
                OnPropertyChanged();

                if (!_suppressDriveChange && !string.IsNullOrWhiteSpace(value))
                    LoadPath(value);
            }
        }

        public string CurrentPath
        {
            get => _currentPath;
            set { _currentPath = value; OnPropertyChanged(); }
        }

        public ObservableCollection<FileSystemItem> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(); }
        }

        public FileSystemItem? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public void LoadDrives()
        {
            Drives = _service.GetLogicalDrives();
        }

        public void LoadPath(string path)
        {
            try
            {
                _suppressDriveChange = true;
                CurrentPath = path;
                Items = _service.GetDirectoryItems(path);
                SelectedDrive = Path.GetPathRoot(path);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Отказано в доступе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                Items = new ObservableCollection<FileSystemItem>();
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                Items = new ObservableCollection<FileSystemItem>();
            }
            finally
            {
                _suppressDriveChange = false;
            }
        }

        public void Refresh()
        {
            if (!string.IsNullOrWhiteSpace(CurrentPath))
                LoadPath(CurrentPath);
        }

        public void OpenSelectedItem()
        {
            if (SelectedItem == null)
                return;

            if (SelectedItem.IsParentItem)
            {
                if (!string.IsNullOrWhiteSpace(SelectedItem.FullPath))
                    LoadPath(SelectedItem.FullPath);

                return;
            }

            if (SelectedItem.IsDirectory)
            {
                LoadPath(SelectedItem.FullPath);
            }
        }
    }
}