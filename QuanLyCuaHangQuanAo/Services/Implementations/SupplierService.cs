using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;
        public SupplierService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync() => await _uow.Suppliers.GetAllAsync();

        public async Task<Supplier?> GetByIdAsync(int id) => await _uow.Suppliers.GetByIdAsync(id);

        public async Task<ServiceResult> CreateAsync(Supplier supplier)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền thêm nhà cung cấp.");

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
                return ServiceResult.Fail("Tên nhà cung cấp không được để trống.");

            await _uow.Suppliers.AddAsync(supplier);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Thêm nhà cung cấp thành công.");
        }

        public async Task<ServiceResult> UpdateAsync(Supplier supplier)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền sửa nhà cung cấp.");

            var existing = await _uow.Suppliers.GetByIdAsync(supplier.SupplierId);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy nhà cung cấp.");

            existing.SupplierName = supplier.SupplierName;
            existing.Phone = supplier.Phone;
            existing.Email = supplier.Email;
            existing.Address = supplier.Address;
            existing.IsActive = supplier.IsActive;

            _uow.Suppliers.Update(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Cập nhật nhà cung cấp thành công.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền xoá nhà cung cấp.");

            var existing = await _uow.Suppliers.GetByIdAsync(id);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy nhà cung cấp.");

            var productsFromSupplier = await _uow.Products.FindAsync(p => p.SupplierId == id);
            if (productsFromSupplier.Any())
                return ServiceResult.Fail("Không thể xoá vì nhà cung cấp đang liên kết sản phẩm.");

            _uow.Suppliers.Remove(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Xoá nhà cung cấp thành công.");
        }
    }
}