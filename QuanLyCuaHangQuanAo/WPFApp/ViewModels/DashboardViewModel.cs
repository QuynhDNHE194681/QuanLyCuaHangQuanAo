using System.Collections.ObjectModel;
using System.Windows.Input;
using Services.DTOs;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IReportService _reportService;

        /// <summary>Phát sinh khi người dùng bấm vào thẻ "Sản phẩm sắp hết hàng" để mở màn hình thống kê chi tiết.</summary>
        public event Action? RequestViewLowStock;
        public ICommand ViewLowStockCommand { get; }

        /// <summary>Doanh thu 6 tháng gần nhất, dùng để vẽ biểu đồ cột trên Tổng quan.</summary>
        public ObservableCollection<MonthlyRevenueRow> MonthlyRevenue { get; } = new();

        private decimal _todayRevenue;
        public decimal TodayRevenue { get => _todayRevenue; set => SetProperty(ref _todayRevenue, value); }

        private decimal _monthRevenue;
        public decimal MonthRevenue { get => _monthRevenue; set => SetProperty(ref _monthRevenue, value); }

        private int _todayOrderCount;
        public int TodayOrderCount { get => _todayOrderCount; set => SetProperty(ref _todayOrderCount, value); }

        private int _totalProducts;
        public int TotalProducts { get => _totalProducts; set => SetProperty(ref _totalProducts, value); }

        private int _lowStockCount;
        public int LowStockCount { get => _lowStockCount; set => SetProperty(ref _lowStockCount, value); }

        public string WelcomeMessage => $"Xin chào, {CurrentSession.CurrentUser?.FullName}!";

        public DashboardViewModel(IOrderService orderService, IProductService productService, IReportService reportService)
        {
            _orderService = orderService;
            _productService = productService;
            _reportService = reportService;
            ViewLowStockCommand = new RelayCommand(() => RequestViewLowStock?.Invoke());
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            TodayRevenue = await _reportService.GetTotalRevenueAsync(today, today);
            MonthRevenue = await _reportService.GetTotalRevenueAsync(monthStart, today);

            var todayOrders = await _orderService.SearchAsync(today, today, null);
            TodayOrderCount = todayOrders.Count();

            var products = await _productService.GetAllAsync();
            TotalProducts = products.Count();

            var lowStock = await _productService.GetLowStockAsync(5);
            LowStockCount = lowStock.Count();

            var monthly = (await _reportService.GetRevenueByMonthAsync(12)).ToList();
            var max = monthly.Any() ? monthly.Max(m => m.Revenue) : 0;

            MonthlyRevenue.Clear();
            foreach (var m in monthly)
            {
                m.BarHeight = max > 0 ? (double)(m.Revenue / max) * 150 : 4;
                if (m.BarHeight < 4) m.BarHeight = 4;
                MonthlyRevenue.Add(m);
            }
        }
    }
}