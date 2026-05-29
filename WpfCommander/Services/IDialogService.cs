namespace WpfCommander.Services
{
    public interface IDialogService
    {
        string? ShowFolderNameDialog(string title, string defaultValue);
    }
}