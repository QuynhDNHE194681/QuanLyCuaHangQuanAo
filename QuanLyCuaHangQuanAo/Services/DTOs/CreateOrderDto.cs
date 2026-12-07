namespace Services.DTOs
{
    public class CreateOrderDto
    {
        public int? CustomerId { get; set; }
        public int UserId { get; set; }
        public decimal DiscountAmount { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
