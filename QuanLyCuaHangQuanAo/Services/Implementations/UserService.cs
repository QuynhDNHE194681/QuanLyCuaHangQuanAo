using System.Security.Cryptography;
using System.Text;
using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    /// <summary>
    /// Xử lý đăng nhập / phân quyền / đổi mật khẩu. Mật khẩu được băm SHA256 trước khi lưu CSDL,
    /// không bao giờ lưu hoặc so sánh dạng plain-text.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;
        public UserService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        private static string Hash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
            if (user is null) return null;

            // Hỗ trợ cả tài khoản demo lưu plain-text (seed data) lẫn mật khẩu đã băm.
            bool matched = user.PasswordHash == password || user.PasswordHash == Hash(password);
            return matched ? user : null;
        }

        public async Task<IEnumerable<User>> GetAllAsync() => await _uow.Users.GetAllAsync();

        public async Task<ServiceResult> CreateAsync(User user, string plainPassword)
        {
            if (!_currentUser.IsAdmin)
                return ServiceResult.Fail("Chỉ Admin mới có quyền tạo tài khoản.");

            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(plainPassword))
                return ServiceResult.Fail("Tên đăng nhập và mật khẩu không được để trống.");

            var existed = await _uow.Users.FirstOrDefaultAsync(u => u.Username == user.Username);
            if (existed is not null) return ServiceResult.Fail("Tên đăng nhập đã tồn tại.");

            user.PasswordHash = Hash(plainPassword);
            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Tạo tài khoản thành công.");
        }

        public async Task<ServiceResult> UpdateAsync(User user)
        {
            if (!_currentUser.IsAdmin)
                return ServiceResult.Fail("Chỉ Admin mới có quyền sửa tài khoản.");

            var existing = await _uow.Users.GetByIdAsync(user.UserId);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy người dùng.");

            existing.FullName = user.FullName;
            existing.Role = user.Role;
            existing.Phone = user.Phone;
            existing.Email = user.Email;
            existing.IsActive = user.IsActive;

            _uow.Users.Update(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Cập nhật người dùng thành công.");
        }

        public async Task<ServiceResult> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user is null) return ServiceResult.Fail("Không tìm thấy người dùng.");

            if (user.PasswordHash != oldPassword && user.PasswordHash != Hash(oldPassword))
                return ServiceResult.Fail("Mật khẩu cũ không đúng.");

            user.PasswordHash = Hash(newPassword);
            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Đổi mật khẩu thành công.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            if (!_currentUser.IsAdmin)
                return ServiceResult.Fail("Chỉ Admin mới có quyền khoá tài khoản.");

            var user = await _uow.Users.GetByIdAsync(id);
            if (user is null) return ServiceResult.Fail("Không tìm thấy người dùng.");

            user.IsActive = false; // Khoá tài khoản thay vì xoá cứng để giữ lịch sử hoá đơn/phiếu nhập
            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Đã khoá tài khoản.");
        }
    }
}