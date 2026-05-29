using System.Windows;

namespace WpfCommander.Views
{
    public partial class CreateFolderWindow : Window
    {
        public string FolderName { get; private set; } = string.Empty;

        public CreateFolderWindow(string defaultValue)
        {
            InitializeComponent();
            NameBox.Text = defaultValue;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            NameBox.Focus();
            NameBox.SelectAll();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            FolderName = NameBox.Text;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}