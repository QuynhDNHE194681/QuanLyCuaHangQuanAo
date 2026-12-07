namespace DataAccessLayer.Entities
{
    public class ImportDetail
    {
        public int ImportDetailId { get; set; }
        public int ImportId { get; set; }
        public int VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public ImportReceipt ImportReceipt { get; set; } = null!;
        public ProductVariant Variant { get; set; } = null!;
    }
}
