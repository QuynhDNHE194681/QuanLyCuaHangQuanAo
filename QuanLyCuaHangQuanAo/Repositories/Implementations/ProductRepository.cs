using DataAccessLayer;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ClothingStoreContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Variants)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdWithDetailsAsync(int productId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId, bool? isActive)
        {
            var query = _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Variants)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(p => p.ProductName.Contains(keyword) || p.ProductCode.Contains(keyword));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            return await query.OrderBy(p => p.ProductName).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold)
        {
            // "Sắp hết hàng" phải xét theo TỪNG biến thể (size/màu), không phải tổng dồn
            // toàn bộ sản phẩm, vì mỗi biến thể là 1 đơn vị tồn kho độc lập.
            return await _dbSet
                .Include(p => p.Variants)
                .Where(p => p.IsActive
                            && p.Variants.Any(v => v.Quantity <= threshold))
                .ToListAsync();
        }
    }
}