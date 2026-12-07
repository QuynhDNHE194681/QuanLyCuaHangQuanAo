using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.DTOs;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    public class ImportCartLine : ViewModelBase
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
    /// ViewModel màn hình Nhập hàng: chọn nhà cung cấp, chọn sản phẩm/biến thể, nhập số lượng + đơn giá nhập,
    /// tạo phiếu nhập -> ImportService tự động cộng tồn kho tương ứng.
    /// </summary>
    public class ImportViewModel : ViewModelBase
    {
        private readonly IImportService _importService;
        private readonly IProductService _productService;
        private readonly ISupplierService _supplierService;

        public ObservableCollection<Supplier> Suppliers { get; } = new();
        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<ProductVariant> Variants { get; } = new();
        public ObservableCollection<ImportCartLine> Cart { get; } = new();
        public ObservableCollection<ImportReceipt> RecentImports { get; } = new();

        private Supplier? _selectedSupplier;
        public Supplier? SelectedSupplier { get => _selectedSupplier; set => SetProperty(ref _selectedSupplier, value); }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                Variants.Clear();
                if (value is not null) foreach (var v in value.Variants) Variants.Add(v);
            }
        }

        private ProductVariant? _selectedVariant;
        public ProductVariant? SelectedVariant { get => _selectedVariant; set => SetProperty(ref _selectedVariant, value); }

        private int _quantity = 1;
        public int Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }

        private decimal _unitPrice;
        public decimal UnitPrice { get => _unitPrice; set => SetProperty(ref _unitPrice, value); }

        private string _note = string.Empty;
        public string Note { get => _note; set => SetProperty(ref _note, value); }

        public decimal TotalAmount => Cart.Sum(c => c.LineTotal);

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand SubmitImportCommand { get; }

        public ImportViewModel(IImportService importService, IProductService productService, ISupplierService supplierService)
        {
            _importService = importService;
            _productService = productService;
            _supplierService = supplierService;

            AddToCartCommand = new RelayCommand(AddToCart);
            RemoveFromCartCommand = new RelayCommand<ImportCartLine>(RemoveFromCart);
            SubmitImportCommand = new AsyncRelayCommand(SubmitAsync);

            _ = InitAsync();
        }

        private async Task InitAsync()
        {
            var suppliers = await _supplierService.GetAllAsync();
            Suppliers.Clear();
            foreach (var s in suppliers) Suppliers.Add(s);

            var products = await _productService.GetAllAsync();
            Products.Clear();
            foreach (var p in products) Products.Add(p);

            await LoadRecentImportsAsync();
        }

        private async Task LoadRecentImportsAsync()
        {
            var list = await _importService.GetAllAsync();
            RecentImports.Clear();
            foreach (var i in list.Take(15)) RecentImports.Add(i);
        }

        private void AddToCart()
        {
            if (SelectedProduct is null || SelectedVariant is null)
            {
                StatusMessage = "Vui lòng chọn sản phẩm và biến thể.";
                return;
            }
            if (Quantity <= 0 || UnitPrice <= 0)
            {
                StatusMessage = "Số lượng và đơn giá nhập phải lớn hơn 0.";
                return;
            }

            Cart.Add(new ImportCartLine
            {
                VariantId = SelectedVariant.VariantId,
                ProductName = SelectedProduct.ProductName,
                Size = SelectedVariant.Size,
                Color = SelectedVariant.Color,
                UnitPrice = UnitPrice,
                Quantity = Quantity
            });

            StatusMessage = string.Empty;
            Quantity = 1;
            UnitPrice = 0;
            OnPropertyChanged(nameof(TotalAmount));
        }

        private void RemoveFromCart(ImportCartLine? line)
        {
            if (line is null) return;
            Cart.Remove(line);
            OnPropertyChanged(nameof(TotalAmount));
        }

        private async Task SubmitAsync()
        {
            if (SelectedSupplier is null)
            {
                StatusMessage = "Vui lòng chọn nhà cung cấp.";
                return;
            }
            if (!Cart.Any())
            {
                StatusMessage = "Phiếu nhập cần ít nhất 1 sản phẩm.";
                return;
            }

            var dto = new CreateImportDto
            {
                SupplierId = SelectedSupplier.SupplierId,
                UserId = CurrentSession.CurrentUser!.UserId,
                Note = Note,
                Items = Cart.Select(c => new ImportItemDto
                {
                    VariantId = c.VariantId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            var result = await _importService.CreateImportAsync(dto);
            StatusMessage = result.Message;

            if (result.Success)
            {
                Cart.Clear();
                Note = string.Empty;
                OnPropertyChanged(nameof(TotalAmount));
                await LoadRecentImportsAsync();
                MessageBox.Show($"Tạo phiếu nhập thành công! Mã phiếu: {result.Data}", "Thành công",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
