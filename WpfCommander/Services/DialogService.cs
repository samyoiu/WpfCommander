using System.Windows;
using WpfCommander.Views;

namespace WpfCommander.Services
{
    public class DialogService : IDialogService
    {
        public string? ShowFolderNameDialog(string title, string defaultValue)
        {
            var window = new CreateFolderWindow(defaultValue)
            {
                Title = title,
                Owner = Application.Current.MainWindow
            };

            return window.ShowDialog() == true ? window.FolderName : null;
        }
    }
}