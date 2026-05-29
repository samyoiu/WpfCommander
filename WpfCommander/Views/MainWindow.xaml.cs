using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfCommander.Services;
using WpfCommander.ViewModels;

namespace WpfCommander.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(new DialogService());
        }

        private void Panel_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            ActivatePanel(sender);
        }

        private void Panel_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            ActivatePanel(sender);
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid &&
                grid.DataContext is PanelViewModel panel)
            {
                panel.OpenSelectedItem();
            }
        }

        private void ActivatePanel(object sender)
        {
            if (sender is FrameworkElement fe &&
                fe.DataContext is PanelViewModel panel &&
                DataContext is MainWindowViewModel vm)
            {
                vm.SetActivePanel(panel);
            }
        }
    }
}