using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    /// <summary>
    /// Nghiệp vụ quản lý sản phẩm: CRUD + tìm kiếm + cảnh báo tồn kho thấp.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId, bool? isActive);
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 5);
        /// <summary>Danh sách chi tiết từng biến thể (size/màu) đang sắp hết hàng, dùng cho màn hình thống kê.</summary>
        Task<IEnumerable<LowStockVariantDto>> GetLowStockVariantsAsync(int threshold = 5);
        Task<ServiceResult> CreateAsync(ProductDto dto);
        Task<ServiceResult> UpdateAsync(ProductDto dto);
        Task<ServiceResult> DeleteAsync(int id);
    }
}