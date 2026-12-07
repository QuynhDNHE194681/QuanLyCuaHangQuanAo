using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    /// <summary>
    /// Nghiệp vụ báo cáo: doanh thu theo ngày, top sản phẩm bán chạy, tồn kho hiện tại.
    /// Dữ liệu được tổng hợp (aggregate) ở tầng Service, giữ Repository thuần về truy vấn dữ liệu.
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _uow;
        public ReportService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<RevenueReportRow>> GetRevenueByDateAsync(DateTime from, DateTime to)
        {
            var orders = await _uow.Orders.SearchAsync(from, to, null);
            var completed = orders.Where(o => o.Status == "HoanThanh");

            return completed
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueReportRow
                {
                    Date = g.Key,
                    OrderCount = g.Count(),
                    Revenue = g.Sum(o => o.TotalAmount - o.DiscountAmount)
                })
                .OrderBy(r => r.Date)
                .ToList();
        }

        public async Task<IEnumerable<MonthlyRevenueRow>> GetRevenueByMonthAsync(int monthsBack = 6)
        {
            var today = DateTime.Today;
            // Mốc đầu tháng, lùi lại (monthsBack - 1) tháng để đủ số tháng cần thống kê (tính cả tháng hiện tại).
            var from = new DateTime(today.Year, today.Month, 1).AddMonths(-(monthsBack - 1));
            var to = today;

            var orders = await _uow.Orders.SearchAsync(from, to, null);
            var completed = orders.Where(o => o.Status == "HoanThanh");

            var grouped = completed
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .ToDictionary(g => (g.Key.Year, g.Key.Month), g => g.Sum(o => o.TotalAmount - o.DiscountAmount));

            // Đảm bảo đủ tất cả các tháng trong khoảng, kể cả tháng không có đơn hàng nào (doanh thu = 0).
            var result = new List<MonthlyRevenueRow>();
            for (var month = from; month <= to; month = month.AddMonths(1))
            {
                grouped.TryGetValue((month.Year, month.Month), out var revenue);
                result.Add(new MonthlyRevenueRow { Year = month.Year, Month = month.Month, Revenue = revenue });
            }

            return result;
        }

        public async Task<IEnumerable<TopProductRow>> GetTopProductsAsync(DateTime from, DateTime to, int top = 10)
        {
            var orders = await _uow.Orders.SearchAsync(from, to, null);
            var completed = orders.Where(o => o.Status == "HoanThanh");

            var allDetails = completed.SelectMany(o => o.OrderDetails);

            return allDetails
                .GroupBy(d => d.Variant.Product.ProductName)
                .Select(g => new TopProductRow
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(d => d.Quantity),
                    Revenue = g.Sum(d => d.Quantity * d.UnitPrice)
                })
                .OrderByDescending(r => r.QuantitySold)
                .Take(top)
                .ToList();
        }

        public async Task<IEnumerable<InventoryReportRow>> GetInventoryReportAsync()
        {
            var products = await _uow.Products.GetAllWithDetailsAsync();

            return products
                .SelectMany(p => p.Variants.Select(v => new InventoryReportRow
                {
                    ProductName = p.ProductName,
                    Size = v.Size,
                    Color = v.Color,
                    Quantity = v.Quantity
                }))
                .OrderBy(r => r.ProductName)
                .ToList();
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to)
            => await _uow.Orders.GetRevenueAsync(from, to);
    }
}