using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<ServiceResult> CreateAsync(Category category);
        Task<ServiceResult> UpdateAsync(Category category);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
