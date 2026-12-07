namespace Services.DTOs
{
    /// <summary>
    /// DTO dùng để tạo/sửa sản phẩm cùng danh sách biến thể (size, màu, tồn kho) trong 1 lượt.
    /// </summary>
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int? SupplierId { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal SalePrice { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public List<ProductVariantDto> Variants { get; set; } = new();
    }
}