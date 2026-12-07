using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<IEnumerable<User>> GetAllAsync();
        Task<ServiceResult> CreateAsync(User user, string plainPassword);
        Task<ServiceResult> UpdateAsync(User user);
        Task<ServiceResult> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
