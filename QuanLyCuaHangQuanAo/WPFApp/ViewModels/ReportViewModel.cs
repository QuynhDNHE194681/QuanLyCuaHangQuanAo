using System.Collections.ObjectModel;
using System.Windows.Input;
using Services.DTOs;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// ViewModel màn hình Báo cáo thống kê: doanh thu theo ngày (biểu đồ), top sản phẩm bán chạy,
    /// báo cáo tồn kho hiện tại. Đáp ứng tiêu chí "Nhanh chóng tạo các báo cáo đa dạng".
    /// </summary>
    public class ReportViewModel : ViewModelBase
    {
        private readonly IReportService _reportService;

        public ObservableCollection<RevenueReportRow> RevenueRows { get; } = new();
        public ObservableCollection<TopProductRow> TopProducts { get; } = new();
        public ObservableCollection<InventoryReportRow> InventoryRows { get; } = new();

        private DateTime _fromDate = DateTime.Today.AddDays(-6);
        public DateTime FromDate { get => _fromDate; set => SetProperty(ref _fromDate, value); }

        private DateTime _toDate = DateTime.Today;
        public DateTime ToDate { get => _toDate; set => SetProperty(ref _toDate, value); }

        private decimal _totalRevenue;
        public decimal TotalRevenue { get => _totalRevenue; set => SetProperty(ref _totalRevenue, value); }

        public ICommand GenerateReportCommand { get; }
        public ICommand LoadInventoryCommand { get; }

        public ReportViewModel(IReportService reportService)
        {
            _reportService = reportService;
            GenerateReportCommand = new AsyncRelayCommand(GenerateReportAsync);
            LoadInventoryCommand = new AsyncRelayCommand(LoadInventoryAsync);

            _ = GenerateReportAsync();
            _ = LoadInventoryAsync();
        }

        private async Task GenerateReportAsync()
        {
            var revenue = (await _reportService.GetRevenueByDateAsync(FromDate, ToDate)).ToList();
            var max = revenue.Any() ? revenue.Max(r => r.Revenue) : 0;

            RevenueRows.Clear();
            foreach (var r in revenue)
            {
                r.BarHeight = max > 0 ? (double)(r.Revenue / max) * 150 : 4;
                if (r.BarHeight < 4) r.BarHeight = 4;
                RevenueRows.Add(r);
            }

            var top = await _reportService.GetTopProductsAsync(FromDate, ToDate, 10);
            TopProducts.Clear();
            foreach (var t in top) TopProducts.Add(t);

            TotalRevenue = await _reportService.GetTotalRevenueAsync(FromDate, ToDate);
        }

        private async Task LoadInventoryAsync()
        {
            var inventory = await _reportService.GetInventoryReportAsync();
            InventoryRows.Clear();
            foreach (var i in inventory) InventoryRows.Add(i);
        }
    }
}
