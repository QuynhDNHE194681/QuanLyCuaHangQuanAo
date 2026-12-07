using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.DTOs;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// Dòng giỏ hàng hiển thị trên giao diện bán hàng (POS).
    /// </summary>
    public class CartLine : ViewModelBase
    {
        public int VariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set { SetProperty(ref _quantity, value); OnPropertyChanged(nameof(LineTotal)); }
        }

        public decimal LineTotal => UnitPrice * Quantity;
    }

    /// <summary>
    /// ViewModel màn hình Bán hàng (POS): tìm sản phẩm, chọn biến thể, thêm vào giỏ, chọn khách hàng,
    /// áp dụng giảm giá, thanh toán (trừ tồn kho tự động qua OrderService), và huỷ hoá đơn (hoàn kho).
    /// </summary>
    public class OrderViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;

        public ObservableCollection<Product> SearchResults { get; } = new();
        public ObservableCollection<ProductVariant> AvailableVariants { get; } = new();
        public ObservableCollection<CartLine> Cart { get; } = new();
        public ObservableCollection<Customer> Customers { get; } = new();
        public ObservableCollection<Order> RecentOrders { get; } = new();

        private DateTime _selectedDate = DateTime.Today;
        /// <summary>Ngày đang xem thống kê hoá đơn (mặc định hôm nay).</summary>
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                SetProperty(ref _selectedDate, value);
                _ = ReloadOrdersAsync();
            }
        }

        /// <summary>Tổng số hoá đơn hợp lệ (không tính hoá đơn đã huỷ) trong ngày đang chọn.</summary>
        public int OrderCount => RecentOrders.Count(o => o.Status != "DaHuy");

        /// <summary>Tổng doanh thu (đã trừ giảm giá, không tính hoá đơn đã huỷ) trong ngày đang chọn.</summary>
        public decimal TotalRevenue => RecentOrders.Where(o => o.Status != "DaHuy").Sum(o => o.TotalAmount - o.DiscountAmount);

        private Order? _selectedOrder;
        /// <summary>Hoá đơn đang được chọn trong danh sách "Hoá đơn hôm nay".</summary>
        public Order? SelectedOrder { get => _selectedOrder; set => SetProperty(ref _selectedOrder, value); }

        private string _searchKeyword = string.Empty;
        public string SearchKeyword { get => _searchKeyword; set => SetProperty(ref _searchKeyword, value); }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                AvailableVariants.Clear();
                if (value is not null)
                    foreach (var v in value.Variants.Where(v => v.Quantity > 0)) AvailableVariants.Add(v);
            }
        }

        private ProductVariant? _selectedVariant;
        public ProductVariant? SelectedVariant { get => _selectedVariant; set => SetProperty(ref _selectedVariant, value); }

        private int _quantityToAdd = 1;
        public int QuantityToAdd { get => _quantityToAdd; set => SetProperty(ref _quantityToAdd, value); }

        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer { get => _selectedCustomer; set => SetProperty(ref _selectedCustomer, value); }

        private decimal _discountAmount;
        public decimal DiscountAmount
        {
            get => _discountAmount;
            set { SetProperty(ref _discountAmount, value); OnPropertyChanged(nameof(GrandTotal)); }
        }

        public decimal SubTotal => Cart.Sum(c => c.LineTotal);
        public decimal GrandTotal => Math.Max(0, SubTotal - DiscountAmount);

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand SearchProductCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand CheckoutCommand { get; }

        public OrderViewModel(IOrderService orderService, IProductService productService, ICustomerService customerService)
        {
            _orderService = orderService;
            _productService = productService;
            _customerService = customerService;

            SearchProductCommand = new AsyncRelayCommand(SearchProductAsync);
            AddToCartCommand = new RelayCommand(AddToCart);
            RemoveFromCartCommand = new RelayCommand<CartLine>(RemoveFromCart);
            CheckoutCommand = new AsyncRelayCommand(CheckoutAsync);

            _ = InitAsync();
        }

        private async Task InitAsync()
        {
            var customers = await _customerService.GetAllAsync();
            Customers.Clear();
            foreach (var c in customers) Customers.Add(c);

            await SearchProductAsync();
            await ReloadOrdersAsync();
        }

        /// <summary>Tải lại danh sách hoá đơn theo ngày đang chọn (SelectedDate) + cập nhật thống kê.
        /// Public để OrderView gọi lại sau khi sửa trạng thái ở cửa sổ chi tiết.</summary>
        public async Task ReloadOrdersAsync()
        {
            var orders = await _orderService.SearchAsync(SelectedDate, SelectedDate, null);
            RecentOrders.Clear();
            foreach (var o in orders) RecentOrders.Add(o);
            OnPropertyChanged(nameof(OrderCount));
            OnPropertyChanged(nameof(TotalRevenue));
        }

        private async Task SearchProductAsync()
        {
            var list = await _productService.SearchAsync(SearchKeyword, null, true);
            SearchResults.Clear();
            foreach (var p in list) SearchResults.Add(p);
        }

        private void AddToCart()
        {
            if (SelectedProduct is null || SelectedVariant is null)
            {
                StatusMessage = "Vui lòng chọn sản phẩm và biến thể (size/màu).";
                return;
            }

            if (QuantityToAdd <= 0)
            {
                StatusMessage = "Số lượng phải lớn hơn 0.";
                return;
            }

            if (QuantityToAdd > SelectedVariant.Quantity)
            {
                StatusMessage = $"Chỉ còn {SelectedVariant.Quantity} sản phẩm trong kho.";
                return;
            }

            var existingLine = Cart.FirstOrDefault(c => c.VariantId == SelectedVariant.VariantId);
            if (existingLine is not null)
            {
                existingLine.Quantity += QuantityToAdd;
            }
            else
            {
                Cart.Add(new CartLine
                {
                    VariantId = SelectedVariant.VariantId,
                    ProductName = SelectedProduct.ProductName,
                    Size = SelectedVariant.Size,
                    Color = SelectedVariant.Color,
                    UnitPrice = SelectedProduct.SalePrice,
                    Quantity = QuantityToAdd
                });
            }

            StatusMessage = string.Empty;
            QuantityToAdd = 1;
            OnPropertyChanged(nameof(SubTotal));
            OnPropertyChanged(nameof(GrandTotal));
        }

        private void RemoveFromCart(CartLine? line)
        {
            if (line is null) return;
            Cart.Remove(line);
            OnPropertyChanged(nameof(SubTotal));
            OnPropertyChanged(nameof(GrandTotal));
        }

        private async Task CheckoutAsync()
        {
            if (!Cart.Any())
            {
                StatusMessage = "Giỏ hàng đang trống.";
                return;
            }

            var dto = new CreateOrderDto
            {
                CustomerId = SelectedCustomer?.CustomerId,
                UserId = CurrentSession.CurrentUser!.UserId,
                DiscountAmount = DiscountAmount,
                Items = Cart.Select(c => new OrderItemDto
                {
                    VariantId = c.VariantId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            var result = await _orderService.CreateOrderAsync(dto);
            StatusMessage = result.Message;

            if (result.Success)
            {
                Cart.Clear();
                DiscountAmount = 0;
                SelectedCustomer = null;
                OnPropertyChanged(nameof(SubTotal));
                OnPropertyChanged(nameof(GrandTotal));
                await SearchProductAsync(); // cập nhật lại tồn kho hiển thị
                await ReloadOrdersAsync();
                MessageBox.Show($"Thanh toán thành công! Mã hoá đơn: {result.Data}", "Thành công",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

    }
}