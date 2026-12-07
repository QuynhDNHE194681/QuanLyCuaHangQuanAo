using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(int id);
        Task<ServiceResult> CreateAsync(Supplier supplier);
        Task<ServiceResult> UpdateAsync(Supplier supplier);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
