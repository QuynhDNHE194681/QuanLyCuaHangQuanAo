namespace Services.DTOs
{
    public class CreateImportDto
    {
        public int SupplierId { get; set; }
        public int UserId { get; set; }
        public string? Note { get; set; }
        public List<ImportItemDto> Items { get; set; } = new();
    }
}
