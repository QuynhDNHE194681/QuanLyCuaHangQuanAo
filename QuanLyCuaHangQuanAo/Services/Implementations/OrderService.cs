using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    /// <summary>
    /// Nghiệp vụ bán hàng (POS): kiểm tra tồn kho, trừ kho khi bán, hoàn kho khi huỷ hoá đơn.
    /// Toàn bộ thao tác nằm trong 1 UnitOfWork -> đảm bảo tính toàn vẹn dữ liệu (transaction).
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;

        /// <summary>
        /// Tỉ lệ tích điểm thành viên: cứ bao nhiêu VNĐ (sau khi trừ chiết khấu) thì được 1 điểm.
        /// Có thể chỉnh lại theo chính sách thực tế của cửa hàng.
        /// </summary>
        private const decimal VndPerPoint = 100_000m;

        public OrderService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Tính số điểm thành viên được cộng dựa trên giá trị thực thanh toán của hoá đơn.
        /// </summary>
        private static int CalculatePoints(decimal netAmount)
        {
            if (netAmount <= 0) return 0;
            return (int)(netAmount / VndPerPoint);
        }

        /// <summary>
        /// Cộng (delta > 0) hoặc trừ (delta < 0) điểm thành viên cho khách hàng của hoá đơn,
        /// không cho điểm âm xuống dưới 0.
        /// </summary>
        private async Task AdjustCustomerPointsAsync(int? customerId, int delta)
        {
            if (customerId is null || delta == 0) return;

            var customer = await _uow.Customers.GetByIdAsync(customerId.Value);
            if (customer is null) return;

            customer.MemberPoint = Math.Max(0, customer.MemberPoint + delta);
            _uow.Customers.Update(customer);
        }

        public async Task<IEnumerable<Order>> GetAllAsync() => await _uow.Orders.GetAllWithDetailsAsync();

        public async Task<Order?> GetByIdAsync(int id) => await _uow.Orders.GetByIdWithDetailsAsync(id);

        public async Task<IEnumerable<Order>> SearchAsync(DateTime? from, DateTime? to, string? keyword)
            => await _uow.Orders.SearchAsync(from, to, keyword);

        public async Task<ServiceResult<int>> CreateOrderAsync(CreateOrderDto dto)
        {
            if (dto.Items is null || !dto.Items.Any())
                return ServiceResult<int>.Fail("Hoá đơn phải có ít nhất 1 sản phẩm.");

            // Kiểm tra và trừ tồn kho cho từng biến thể sản phẩm
            decimal total = 0;
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                UserId = dto.UserId,
                DiscountAmount = dto.DiscountAmount,
                Status = "ChoXuLy",
                OrderDate = DateTime.Now
            };

            foreach (var item in dto.Items)
            {
                var variant = await _uow.ProductVariants.GetByIdAsync(item.VariantId);
                if (variant is null)
                    return ServiceResult<int>.Fail($"Không tìm thấy biến thể sản phẩm (Id={item.VariantId}).");

                if (variant.Quantity < item.Quantity)
                    return ServiceResult<int>.Fail($"Sản phẩm không đủ tồn kho (còn {variant.Quantity}, yêu cầu {item.Quantity}).");

                variant.Quantity -= item.Quantity;
                _uow.ProductVariants.Update(variant);

                var lineTotal = item.UnitPrice * item.Quantity;
                total += lineTotal;

                order.OrderDetails.Add(new OrderDetail
                {
                    VariantId = item.VariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            order.TotalAmount = total;

            await _uow.Orders.AddAsync(order);
            await _uow.SaveChangesAsync();

            return ServiceResult<int>.Ok(order.OrderId, "Tạo hoá đơn thành công.");
        }

        public async Task<ServiceResult> CancelOrderAsync(int orderId)
        {
            if (!_currentUser.IsAuthenticated)
                return ServiceResult.Fail("Bạn không có quyền huỷ hoá đơn.");

            var order = await _uow.Orders.GetByIdWithDetailsAsync(orderId);
            if (order is null) return ServiceResult.Fail("Không tìm thấy hoá đơn.");
            if (order.Status == "DaHuy") return ServiceResult.Fail("Hoá đơn đã được huỷ trước đó.");

            return await UpdateStatusAsync(orderId, "DaHuy");
        }

        /// <summary>
        /// Đổi trạng thái hoá đơn (VD: Chờ xử lý -> Hoàn thành, hoặc chuyển sang/rời khỏi Đã huỷ).
        /// Tự động hoàn kho khi chuyển SANG "DaHuy", và trừ lại kho khi chuyển RỜI KHỎI "DaHuy"
        /// (kiểm tra đủ tồn kho trước khi trừ, tránh bán âm).
        /// </summary>
        public async Task<ServiceResult> UpdateStatusAsync(int orderId, string newStatus)
        {
            if (!_currentUser.IsAuthenticated)
                return ServiceResult.Fail("Bạn không có quyền đổi trạng thái hoá đơn.");

            var validStatuses = new[] { "ChoXuLy", "HoanThanh", "DaHuy" };
            if (!validStatuses.Contains(newStatus))
                return ServiceResult.Fail("Trạng thái không hợp lệ.");

            var order = await _uow.Orders.GetByIdWithDetailsAsync(orderId);
            if (order is null) return ServiceResult.Fail("Không tìm thấy hoá đơn.");

            if (order.Status == newStatus)
                return ServiceResult.Ok("Trạng thái không thay đổi.");

            var oldStatus = order.Status;

            if (newStatus == "DaHuy")
            {
                // Chuyển sang Đã huỷ -> hoàn kho
                foreach (var detail in order.OrderDetails)
                {
                    var variant = await _uow.ProductVariants.GetByIdAsync(detail.VariantId);
                    if (variant is not null)
                    {
                        variant.Quantity += detail.Quantity;
                        _uow.ProductVariants.Update(variant);
                    }
                }
            }
            else if (order.Status == "DaHuy")
            {
                // Khôi phục từ Đã huỷ sang trạng thái khác -> phải trừ kho lại, kiểm tra đủ tồn kho trước
                foreach (var detail in order.OrderDetails)
                {
                    var variant = await _uow.ProductVariants.GetByIdAsync(detail.VariantId);
                    if (variant is null || variant.Quantity < detail.Quantity)
                        return ServiceResult.Fail(
                            $"Không thể khôi phục: sản phẩm trong hoá đơn không còn đủ tồn kho (cần {detail.Quantity}).");
                }
                foreach (var detail in order.OrderDetails)
                {
                    var variant = await _uow.ProductVariants.GetByIdAsync(detail.VariantId);
                    variant!.Quantity -= detail.Quantity;
                    _uow.ProductVariants.Update(variant);
                }
            }

            // Tích/hoàn điểm thành viên cho khách hàng dựa trên trạng thái hoá đơn:
            // - Khi hoá đơn HOÀN THÀNH -> cộng điểm theo giá trị thực thanh toán.
            // - Khi hoá đơn đã HOÀN THÀNH bị HUỶ -> trừ lại đúng số điểm đã cộng trước đó.
            var netAmount = order.TotalAmount - order.DiscountAmount;
            var points = CalculatePoints(netAmount);

            if (newStatus == "HoanThanh")
            {
                await AdjustCustomerPointsAsync(order.CustomerId, points);
            }
            else if (oldStatus == "HoanThanh" && newStatus == "DaHuy")
            {
                await AdjustCustomerPointsAsync(order.CustomerId, -points);
            }

            order.Status = newStatus;
            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ServiceResult.Ok("Cập nhật trạng thái hoá đơn thành công.");
        }
    }
}