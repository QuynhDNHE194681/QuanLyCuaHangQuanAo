using DataAccessLayer.Entities;

namespace Repositories.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<IEnumerable<Order>> GetAllWithDetailsAsync();
        Task<Order?> GetByIdWithDetailsAsync(int orderId);
        Task<IEnumerable<Order>> SearchAsync(DateTime? from, DateTime? to, string? keyword);
        Task<decimal> GetRevenueAsync(DateTime from, DateTime to);
    }
}
