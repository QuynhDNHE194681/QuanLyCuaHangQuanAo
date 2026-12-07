namespace DataAccessLayer.Entities
{
    public class ImportReceipt
    {
        public int ImportId { get; set; }
        public int SupplierId { get; set; }
        public int UserId { get; set; }
        public DateTime ImportDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }

        public Supplier Supplier { get; set; } = null!;
        public User User { get; set; } = null!;
        public ICollection<ImportDetail> ImportDetails { get; set; } = new List<ImportDetail>();
    }
}
