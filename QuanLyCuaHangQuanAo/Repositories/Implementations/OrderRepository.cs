using DataAccessLayer;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(ClothingStoreContext context) : base(context) { }

        public async Task<IEnumerable<Order>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails).ThenInclude(d => d.Variant).ThenInclude(v => v.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdWithDetailsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails).ThenInclude(d => d.Variant).ThenInclude(v => v.Product)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<IEnumerable<Order>> SearchAsync(DateTime? from, DateTime? to, string? keyword)
        {
            var query = _dbSet
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails).ThenInclude(d => d.Variant).ThenInclude(v => v.Product)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(o => o.OrderDate >= from.Value.Date);
            if (to.HasValue)
                query = query.Where(o => o.OrderDate < to.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(o => o.Customer != null && o.Customer.FullName.Contains(keyword));

            return await query.OrderByDescending(o => o.OrderDate).ToListAsync();
        }

        public async Task<decimal> GetRevenueAsync(DateTime from, DateTime to)
        {
            return await _dbSet
                .Where(o => o.OrderDate >= from.Date && o.OrderDate < to.Date.AddDays(1) && o.Status == "HoanThanh")
                .SumAsync(o => o.TotalAmount - o.DiscountAmount);
        }
    }
}
