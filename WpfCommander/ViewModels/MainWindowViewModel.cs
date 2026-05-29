using System.Windows;
using WpfCommander.Models;
using WpfCommander.Services;

namespace WpfCommander.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly FileManagerService _service = new();
        private readonly IDialogService _dialogService;

        public PanelViewModel LeftPanel { get; }
        public PanelViewModel RightPanel { get; }

        private PanelViewModel _activePanel;

        public PanelViewModel ActivePanel
        {
            get => _activePanel;
            set
            {
                if (_activePanel == value)
                    return;

                if (_activePanel != null)
                    _activePanel.IsActive = false;

                _activePanel = value;
                if (_activePanel != null)
                    _activePanel.IsActive = true;

                OnPropertyChanged();
            }
        }

        public RelayCommand CopyCommand { get; }
        public RelayCommand MoveCommand { get; }
        public RelayCommand NewFolderCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public MainWindowViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            LeftPanel = new PanelViewModel(_service);
            RightPanel = new PanelViewModel(_service);

            ActivePanel = LeftPanel;

            CopyCommand = new RelayCommand(CopySelected);
            MoveCommand = new RelayCommand(MoveSelected);
            NewFolderCommand = new RelayCommand(CreateFolder);
            DeleteCommand = new RelayCommand(DeleteSelected);
        }

        public void SetActivePanel(PanelViewModel panel)
        {
            ActivePanel = panel;
        }

        private PanelViewModel GetPassivePanel()
        {
            return ActivePanel == LeftPanel ? RightPanel : LeftPanel;
        }

        private FileSystemItem? GetSelectedItem()
        {
            if (ActivePanel?.SelectedItem == null)
                return null;

            if (ActivePanel.SelectedItem.IsParentItem)
                return null;

            return ActivePanel.SelectedItem;
        }

        private void CopySelected()
        {
            try
            {
                var item = GetSelectedItem();
                if (item == null)
                    return;

                _service.CopyItem(item, GetPassivePanel().CurrentPath);
                LeftPanel.Refresh();
                RightPanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Отказано в доступе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void MoveSelected()
        {
            try
            {
                var item = GetSelectedItem();
                if (item == null)
                    return;

                _service.MoveItem(item, GetPassivePanel().CurrentPath);
                LeftPanel.Refresh();
                RightPanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Отказано в доступе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CreateFolder()
        {
            try
            {
                if (ActivePanel == null)
                    return;

                var folderName = _dialogService.ShowFolderNameDialog("Новая папка", "Новая папка");
                if (string.IsNullOrWhiteSpace(folderName))
                    return;

                _service.CreateFolder(ActivePanel.CurrentPath, folderName);
                ActivePanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Отказано в доступе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteSelected()
        {
            try
            {
                var item = GetSelectedItem();
                if (item == null)
                    return;

                var result = MessageBox.Show(
                    $"Удалить \"{item.Name}\"?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                _service.DeleteItem(item);
                LeftPanel.Refresh();
                RightPanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Отказано в доступе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}