using System.Windows;

namespace WPFApp.Views
{
    /// <summary>
    /// Trang giới thiệu (Homeland) hiển thị đầu tiên khi khởi động ứng dụng,
    /// trước khi người dùng vào màn hình Đăng nhập.
    /// </summary>
    public partial class HomeView : Window
    {
        public HomeView()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            var loginView = Helpers.ServiceLocator.Provider.GetService(typeof(LoginView)) as LoginView;
            loginView?.Show();
            Close();
        }
    }
}