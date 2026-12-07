using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using Services.Security;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// ViewModel của Shell chính: điều hướng giữa các module (Dashboard, Sản phẩm, Đơn hàng...).
    /// CurrentView được bind vào ContentControl trong MainView.xaml, DataTemplate sẽ tự chọn
    /// UserControl tương ứng theo kiểu ViewModel (mẫu Navigation trong MVVM thuần).
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IServiceProvider _provider;

        public event Action? LogoutSucceeded;

        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private string _currentModuleName = "Tổng quan";
        public string CurrentModuleName
        {
            get => _currentModuleName;
            set => SetProperty(ref _currentModuleName, value);
        }

        public string CurrentUserDisplay => $"{CurrentSession.CurrentUser?.FullName} ({RoleDisplay(CurrentSession.CurrentUser?.Role)})";
        public bool IsAdmin => AppPermissions.IsAdmin;

        // Hiển thị menu theo phân quyền
        public bool ShowDashboard => AppPermissions.CanViewDashboard;
        public bool ShowImport => AppPermissions.CanImport;
        public bool ShowReports => AppPermissions.CanViewReports;
        public bool ShowUserManagement => AppPermissions.CanManageUsers;

        public ICommand NavigateDashboardCommand { get; }
        public ICommand NavigateProductCommand { get; }
        public ICommand NavigateCategoryCommand { get; }
        public ICommand NavigateSupplierCommand { get; }
        public ICommand NavigateCustomerCommand { get; }
        public ICommand NavigateOrderCommand { get; }
        public ICommand NavigateImportCommand { get; }
        public ICommand NavigateReportCommand { get; }
        public ICommand NavigateUserManagementCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(IServiceProvider provider)
        {
            _provider = provider;

            NavigateDashboardCommand = new RelayCommand(() => Navigate<DashboardViewModel>("Tổng quan"), () => AppPermissions.CanViewDashboard);
            NavigateProductCommand = new RelayCommand(() => Navigate<ProductViewModel>("Quản lý sản phẩm"));
            NavigateCategoryCommand = new RelayCommand(() => Navigate<CategoryViewModel>("Quản lý danh mục"));
            NavigateSupplierCommand = new RelayCommand(() => Navigate<SupplierViewModel>("Quản lý nhà cung cấp"));
            NavigateCustomerCommand = new RelayCommand(() => Navigate<CustomerViewModel>("Quản lý khách hàng"));
            NavigateOrderCommand = new RelayCommand(() => Navigate<OrderViewModel>("Bán hàng"));
            NavigateImportCommand = new RelayCommand(() => Navigate<ImportViewModel>("Nhập hàng"), () => AppPermissions.CanImport);
            NavigateReportCommand = new RelayCommand(() => Navigate<ReportViewModel>("Báo cáo thống kê"), () => AppPermissions.CanViewReports);
            NavigateUserManagementCommand = new RelayCommand(() => Navigate<UserManagementViewModel>("Quản lý tài khoản"), () => AppPermissions.CanManageUsers);
            LogoutCommand = new RelayCommand(Logout);

            // Nhân viên vào thẳng màn hình bán hàng; quản lý/admin vào tổng quan
            if (AppPermissions.CanViewDashboard)
                Navigate<DashboardViewModel>("Tổng quan");
            else
                Navigate<OrderViewModel>("Bán hàng");
        }

        private void Navigate<TViewModel>(string moduleName) where TViewModel : class
        {
            if (!CanAccess<TViewModel>())
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CurrentView = _provider.GetService(typeof(TViewModel));
            CurrentModuleName = moduleName;

            // Cho phép Dashboard yêu cầu điều hướng sang màn hình thống kê tồn kho thấp
            // khi người dùng bấm vào thẻ "Sản phẩm sắp hết hàng".
            if (CurrentView is DashboardViewModel dashboardViewModel)
                dashboardViewModel.RequestViewLowStock += () => Navigate<LowStockViewModel>("Sản phẩm sắp hết hàng");
        }

        private static bool CanAccess<TViewModel>() where TViewModel : class
        {
            if (typeof(TViewModel) == typeof(DashboardViewModel)) return AppPermissions.CanViewDashboard;
            if (typeof(TViewModel) == typeof(ImportViewModel)) return AppPermissions.CanImport;
            if (typeof(TViewModel) == typeof(ReportViewModel)) return AppPermissions.CanViewReports;
            if (typeof(TViewModel) == typeof(UserManagementViewModel)) return AppPermissions.CanManageUsers;
            return true;
        }

        private void Logout()
        {
            CurrentSession.CurrentUser = null;
            _provider.GetRequiredService<ICurrentUserContext>().Clear();
            LogoutSucceeded?.Invoke();
        }

        private static string RoleDisplay(string? role) => role switch
        {
            "Admin" => "Quản trị viên",
            "QuanLy" => "Quản lý",
            _ => "Nhân viên"
        };
    }
}