using System.Windows;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class MainView : Window
    {
        private readonly MainViewModel _viewModel;

        public MainView(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
            _viewModel.LogoutSucceeded += OnLogoutSucceeded;
        }

        private void OnLogoutSucceeded()
        {
            var loginView = Helpers.ServiceLocator.Provider.GetService(typeof(LoginView)) as LoginView;
            loginView?.Show();
            Close();
        }
    }
}
