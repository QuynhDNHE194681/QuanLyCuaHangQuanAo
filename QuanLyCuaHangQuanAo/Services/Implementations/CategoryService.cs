using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;
        public CategoryService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() => await _uow.Categories.GetAllAsync();

        public async Task<Category?> GetByIdAsync(int id) => await _uow.Categories.GetByIdAsync(id);

        public async Task<ServiceResult> CreateAsync(Category category)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền thêm danh mục.");

            if (string.IsNullOrWhiteSpace(category.CategoryName))
                return ServiceResult.Fail("Tên danh mục không được để trống.");

            await _uow.Categories.AddAsync(category);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Thêm danh mục thành công.");
        }

        public async Task<ServiceResult> UpdateAsync(Category category)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền sửa danh mục.");

            var existing = await _uow.Categories.GetByIdAsync(category.CategoryId);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy danh mục.");

            existing.CategoryName = category.CategoryName;
            existing.Description = category.Description;
            existing.IsActive = category.IsActive;

            _uow.Categories.Update(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Cập nhật danh mục thành công.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền xoá danh mục.");

            var existing = await _uow.Categories.GetByIdAsync(id);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy danh mục.");

            var productsInCategory = await _uow.Products.FindAsync(p => p.CategoryId == id);
            if (productsInCategory.Any())
                return ServiceResult.Fail("Không thể xoá vì danh mục đang chứa sản phẩm. Hãy vô hiệu hoá thay vì xoá.");

            _uow.Categories.Remove(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Xoá danh mục thành công.");
        }
    }
}