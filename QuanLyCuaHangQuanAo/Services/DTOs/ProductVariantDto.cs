namespace Services.DTOs
{
    public class ProductVariantDto
    {
        public int VariantId { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string? Barcode { get; set; }
    }
}
