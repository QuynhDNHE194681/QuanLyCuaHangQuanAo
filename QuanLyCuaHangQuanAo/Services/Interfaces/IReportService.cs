using Services.DTOs;

namespace Services.Interfaces
{
    /// <summary>
    /// Nghiệp vụ báo cáo thống kê: doanh thu theo ngày, top sản phẩm bán chạy, tồn kho.
    /// </summary>
    public interface IReportService
    {
        Task<IEnumerable<RevenueReportRow>> GetRevenueByDateAsync(DateTime from, DateTime to);
        /// <summary>Doanh thu gộp theo từng tháng, tính từ "monthsBack" tháng trước cho đến tháng hiện tại.</summary>
        Task<IEnumerable<MonthlyRevenueRow>> GetRevenueByMonthAsync(int monthsBack = 6);
        Task<IEnumerable<TopProductRow>> GetTopProductsAsync(DateTime from, DateTime to, int top = 10);
        Task<IEnumerable<InventoryReportRow>> GetInventoryReportAsync();
        Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to);
    }
}