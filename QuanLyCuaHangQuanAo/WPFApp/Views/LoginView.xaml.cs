using System.Windows;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class LoginView : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginView(LoginViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
            _viewModel.LoginSucceeded += OnLoginSucceeded;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }

        private void OnLoginSucceeded()
        {
            var mainView = Helpers.ServiceLocator.Provider.GetService(typeof(MainView)) as MainView;
            mainView?.Show();
            Close();
        }
    }
}
