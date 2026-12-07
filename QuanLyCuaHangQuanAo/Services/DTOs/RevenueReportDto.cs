namespace Services.DTOs
{
    public class RevenueReportRow
    {
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }

        /// <summary>Chiều cao cột (px) đã quy đổi theo giá trị lớn nhất, dùng để vẽ biểu đồ cột đơn giản trên UI.</summary>
        public double BarHeight { get; set; } = 4;
    }

    public class MonthlyRevenueRow
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }

        /// <summary>Nhãn hiển thị dạng "Th01/2026" cho trục ngang của biểu đồ.</summary>
        public string Label => $"Th{Month:00}/{Year}";

        /// <summary>Chiều cao cột (px) đã quy đổi theo giá trị lớn nhất, dùng để vẽ biểu đồ cột đơn giản trên UI.</summary>
        public double BarHeight { get; set; } = 4;
    }

    public class TopProductRow
    {
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class InventoryReportRow
    {
        public string ProductName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}