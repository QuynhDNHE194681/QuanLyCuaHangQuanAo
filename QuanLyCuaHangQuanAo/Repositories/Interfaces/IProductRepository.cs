using DataAccessLayer.Entities;

namespace Repositories.Interfaces
{
    /// <summary>
    /// Mở rộng thêm nghiệp vụ riêng cho Product (Include Category/Supplier/Variants, tìm kiếm...).
    /// </summary>
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithDetailsAsync();
        Task<Product?> GetByIdWithDetailsAsync(int productId);
        Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId, bool? isActive);
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold);
    }
}
