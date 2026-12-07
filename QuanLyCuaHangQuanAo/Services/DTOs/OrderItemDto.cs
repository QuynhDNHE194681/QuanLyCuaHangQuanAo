namespace Services.DTOs
{
    public class OrderItemDto
    {
        public int VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
