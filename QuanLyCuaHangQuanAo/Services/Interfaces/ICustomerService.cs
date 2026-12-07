using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<IEnumerable<Customer>> SearchAsync(string keyword);
        Task<Customer?> GetByIdAsync(int id);
        Task<ServiceResult> CreateAsync(Customer customer);
        Task<ServiceResult> UpdateAsync(Customer customer);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
