using System.Windows;
using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class UserManagementView : UserControl
    {
        public UserManagementView()
        {
            InitializeComponent();
        }

        public UserManagementView(UserManagementViewModel viewModel) : this()
        {
            DataContext = viewModel;
            viewModel.FormCleared += () => PasswordBox.Password = string.Empty;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is UserManagementViewModel vm)
            {
                vm.Password = PasswordBox.Password;
            }
        }
    }
}