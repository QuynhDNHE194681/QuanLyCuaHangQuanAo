namespace Services.DTOs
{
    /// <summary>
    /// Dòng dữ liệu hiển thị thống kê "Sản phẩm sắp hết hàng": mỗi dòng là 1 biến thể
    /// (size/màu) có tồn kho <= ngưỡng cảnh báo, kèm thông tin sản phẩm cha để dễ tra cứu.
    /// </summary>
    public class LowStockVariantDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int VariantId { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}