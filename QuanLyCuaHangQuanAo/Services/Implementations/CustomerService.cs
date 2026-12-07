using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _uow;
        public CustomerService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<Customer>> GetAllAsync() => await _uow.Customers.GetAllAsync();

        public async Task<IEnumerable<Customer>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return await _uow.Customers.GetAllAsync();
            return await _uow.Customers.FindAsync(c =>
                c.FullName.Contains(keyword) || (c.Phone != null && c.Phone.Contains(keyword)));
        }

        public async Task<Customer?> GetByIdAsync(int id) => await _uow.Customers.GetByIdAsync(id);

        public async Task<ServiceResult> CreateAsync(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.FullName))
                return ServiceResult.Fail("Tên khách hàng không được để trống.");

            await _uow.Customers.AddAsync(customer);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Thêm khách hàng thành công.");
        }

        public async Task<ServiceResult> UpdateAsync(Customer customer)
        {
            var existing = await _uow.Customers.GetByIdAsync(customer.CustomerId);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy khách hàng.");

            existing.FullName = customer.FullName;
            existing.Phone = customer.Phone;
            existing.Email = customer.Email;
            existing.Address = customer.Address;

            _uow.Customers.Update(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Cập nhật khách hàng thành công.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var existing = await _uow.Customers.GetByIdAsync(id);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy khách hàng.");

            var hasOrders = await _uow.Orders.FindAsync(o => o.CustomerId == id);
            if (hasOrders.Any())
                return ServiceResult.Fail("Không thể xoá vì khách hàng đã có hoá đơn.");

            _uow.Customers.Remove(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Xoá khách hàng thành công.");
        }
    }
}
