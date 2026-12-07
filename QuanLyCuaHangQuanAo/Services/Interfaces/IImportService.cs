using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    /// <summary>
    /// Nghiệp vụ nhập hàng từ nhà cung cấp: tạo phiếu nhập, cộng tồn kho.
    /// </summary>
    public interface IImportService
    {
        Task<IEnumerable<ImportReceipt>> GetAllAsync();
        Task<ImportReceipt?> GetByIdAsync(int id);
        Task<ServiceResult<int>> CreateImportAsync(CreateImportDto dto);
    }
}
