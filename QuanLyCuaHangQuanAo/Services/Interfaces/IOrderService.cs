using DataAccessLayer.Entities;
using Services.DTOs;

namespace Services.Interfaces
{
    /// <summary>
    /// Nghiệp vụ bán hàng: tạo hoá đơn, trừ tồn kho, huỷ hoá đơn (hoàn kho), tìm kiếm hoá đơn.
    /// </summary>
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> SearchAsync(DateTime? from, DateTime? to, string? keyword);
        Task<ServiceResult<int>> CreateOrderAsync(CreateOrderDto dto);
        Task<ServiceResult> CancelOrderAsync(int orderId);
        Task<ServiceResult> UpdateStatusAsync(int orderId, string newStatus);
    }
}