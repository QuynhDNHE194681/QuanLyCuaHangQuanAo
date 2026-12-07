using System.Windows;
using System.Windows.Media;
using DataAccessLayer.Entities;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.Views
{
    /// <summary>
    /// Cửa sổ xem chi tiết 1 hoá đơn: danh sách sản phẩm đã mua, khách hàng, nhân viên bán, tổng tiền,
    /// và (nếu là Quản lý trở lên) cho phép đổi trạng thái hoá đơn.
    /// Mở lên khi người dùng nhấp đúp vào 1 hoá đơn trong danh sách "Hoá đơn theo ngày" (OrderView).
    /// </summary>
    public partial class OrderDetailWindow : Window
    {
        private readonly IOrderService _orderService;
        private readonly int _orderId;
        private readonly OrderDetailViewData _data;

        /// <summary>True nếu trạng thái hoá đơn đã được đổi thành công trong lúc mở cửa sổ này
        /// -> báo cho OrderView biết cần tải lại danh sách/thống kê.</summary>
        public bool StatusChanged { get; private set; }

        public OrderDetailWindow(Order order)
        {
            InitializeComponent();
            _orderService = (IOrderService)ServiceLocator.Provider.GetService(typeof(IOrderService))!;
            _orderId = order.OrderId;
            _data = new OrderDetailViewData(order);
            DataContext = _data;
        }

        private async void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is not StatusOption option) return;

            if (option.Value == _data.CurrentStatusValue)
            {
                MessageBox.Show("Hoá đơn đang ở trạng thái này rồi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Đổi trạng thái hoá đơn #{_orderId} thành \"{option.Display}\"?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _orderService.UpdateStatusAsync(_orderId, option.Value);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể cập nhật", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StatusChanged = true;
            MessageBox.Show(result.Message, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }

    /// <summary>Một lựa chọn trạng thái hiển thị trong ComboBox (giá trị lưu CSDL + tên hiển thị tiếng Việt).</summary>
    public class StatusOption
    {
        public string Value { get; }
        public string Display { get; }
        public StatusOption(string value, string display) { Value = value; Display = display; }
    }

    /// <summary>
    /// Bọc lại entity Order để tính sẵn Thành tiền từng dòng, Tạm tính và Tổng thanh toán cuối cùng
    /// (Order.TotalAmount được lưu là tổng tiền TRƯỚC giảm giá, xem OrderService.CreateOrderAsync).
    /// </summary>
    public class OrderDetailViewData
    {
        public int OrderId { get; }
        public DateTime OrderDate { get; }
        public string CurrentStatusValue { get; }
        public string Status { get; }
        public Brush StatusBrush { get; }
        public Customer? Customer { get; }
        public User User { get; }
        public decimal SubTotal { get; }
        public decimal DiscountAmount { get; }
        public decimal TotalAmount { get; }
        public List<OrderLineViewData> OrderDetails { get; }

        public bool CanEditStatus => AppPermissions.CanEditOrderStatus;
        public List<StatusOption> StatusOptions { get; } = new()
        {
            new StatusOption("ChoXuLy", "Chờ xử lý"),
            new StatusOption("HoanThanh", "Hoàn thành"),
            new StatusOption("DaHuy", "Đã huỷ")
        };
        public StatusOption SelectedStatusOption { get; set; }

        public OrderDetailViewData(Order order)
        {
            OrderId = order.OrderId;
            OrderDate = order.OrderDate;
            CurrentStatusValue = order.Status;
            Status = StatusDisplay(order.Status);
            StatusBrush = StatusColor(order.Status);
            Customer = order.Customer;
            User = order.User;
            DiscountAmount = order.DiscountAmount;

            OrderDetails = order.OrderDetails.Select(d => new OrderLineViewData(d)).ToList();
            SubTotal = OrderDetails.Sum(d => d.LineTotal);
            TotalAmount = Math.Max(0, SubTotal - DiscountAmount);

            SelectedStatusOption = StatusOptions.First(o => o.Value == order.Status);
        }

        private static string StatusDisplay(string status) => status switch
        {
            "HoanThanh" => "Hoàn thành",
            "ChoXuLy" => "Chờ xử lý",
            "DaHuy" => "Đã huỷ",
            _ => status
        };

        private static Brush StatusColor(string status) => status switch
        {
            "DaHuy" => new SolidColorBrush(Color.FromRgb(0xc4, 0x1e, 0x3a)),   // đỏ - trùng DangerBrush
            "ChoXuLy" => new SolidColorBrush(Color.FromRgb(0xd4, 0xaf, 0x37)), // vàng - trùng AccentBrush
            _ => new SolidColorBrush(Color.FromRgb(0x6b, 0x8e, 0x23))         // xanh - trùng SuccessBrush
        };
    }

    /// <summary>Một dòng sản phẩm trong hoá đơn, kèm Thành tiền tính sẵn (Đơn giá x Số lượng).</summary>
    public class OrderLineViewData
    {
        public ProductVariant Variant { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public decimal LineTotal => UnitPrice * Quantity;

        public OrderLineViewData(OrderDetail detail)
        {
            Variant = detail.Variant;
            Quantity = detail.Quantity;
            UnitPrice = detail.UnitPrice;
        }
    }
}