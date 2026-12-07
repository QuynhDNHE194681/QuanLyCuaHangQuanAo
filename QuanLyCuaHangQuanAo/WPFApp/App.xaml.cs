using System.IO;
using System.Windows;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Implementations;
using Services.Interfaces;
using Services.Security;
using WPFApp.Helpers;
using WPFApp.ViewModels;
using WPFApp.Views;

namespace WPFApp
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Bắt mọi lỗi không lường trước xảy ra trên luồng giao diện (UI thread).
            // Nếu không có handler này, một lỗi bất kỳ (VD null reference khi mở 1 cửa sổ mới)
            // sẽ khiến toàn bộ ứng dụng tự đóng ngay lập tức mà không rõ lý do.
            DispatcherUnhandledException += (s, ex) =>
            {
                MessageBox.Show($"Đã xảy ra lỗi ngoài dự kiến:\n{ex.Exception.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;
            };

            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var services = new ServiceCollection();
                ConfigureServices(services, configuration);

                Services = services.BuildServiceProvider();
                ServiceLocator.Provider = Services;

                var homeWindow = Services.GetRequiredService<HomeView>();
                Current.MainWindow = homeWindow;
                homeWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi động: {ex.Message}\n\n{ex.InnerException?.Message}", "Error");
                this.Shutdown();
            }
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // ---------- DataAccessLayer ----------
            services.AddDbContext<ClothingStoreContext>(options =>
                options.UseSqlServer(connectionString), ServiceLifetime.Scoped);

            // ---------- Repositories ----------
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ---------- Bảo mật: ngữ cảnh người dùng hiện tại (dùng chung, Singleton) ----------
            // Được set khi đăng nhập / clear khi đăng xuất (xem LoginViewModel, MainViewModel).
            // Cho phép tầng Service tự kiểm tra quyền, không chỉ dựa vào việc ẩn nút ở giao diện.
            services.AddSingleton<ICurrentUserContext, CurrentUserContext>();

            // ---------- Services ----------
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IImportService, ImportService>();
            services.AddScoped<IReportService, ReportService>();

            // ---------- ViewModels ----------
            services.AddTransient<LoginViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<LowStockViewModel>();
            services.AddTransient<ProductViewModel>();
            services.AddTransient<CategoryViewModel>();
            services.AddTransient<SupplierViewModel>();
            services.AddTransient<CustomerViewModel>();
            services.AddTransient<OrderViewModel>();
            services.AddTransient<ImportViewModel>();
            services.AddTransient<ReportViewModel>();
            services.AddTransient<UserManagementViewModel>();

            // ---------- Views (Window) ----------
            services.AddTransient<HomeView>();
            services.AddTransient<LoginView>();
            services.AddTransient<MainView>();
        }
    }
}