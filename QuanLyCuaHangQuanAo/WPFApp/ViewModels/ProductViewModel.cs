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
    /// Quản lý sản phẩm: Thêm/Sửa/Xoá sản phẩm cùng danh sách biến thể (size/màu/tồn kho),
    /// tìm kiếm theo tên/mã/danh mục/trạng thái (rubric 2.1, 2.4 - Option Tìm kiếm nâng cao).
    /// </summary>
    public class ProductViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();
        public ObservableCollection<Supplier> Suppliers { get; } = new();
        public ObservableCollection<ProductVariantDto> Variants { get; } = new();

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                if (value is not null) LoadIntoForm(value);
            }
        }

        // ---------- Bộ lọc tìm kiếm ----------
        private string _searchKeyword = string.Empty;
        public string SearchKeyword { get => _searchKeyword; set => SetProperty(ref _searchKeyword, value); }

        private Category? _filterCategory;
        public Category? FilterCategory { get => _filterCategory; set => SetProperty(ref _filterCategory, value); }

        // ---------- Form nhập liệu ----------
        private int _productId;
        private string _productCode = string.Empty;
        public string ProductCode { get => _productCode; set => SetProperty(ref _productCode, value); }

        private string _productName = string.Empty;
        public string ProductName { get => _productName; set => SetProperty(ref _productName, value); }

        private Category? _selectedCategoryForm;
        public Category? SelectedCategoryForm { get => _selectedCategoryForm; set => SetProperty(ref _selectedCategoryForm, value); }

        private Supplier? _selectedSupplierForm;
        public Supplier? SelectedSupplierForm { get => _selectedSupplierForm; set => SetProperty(ref _selectedSupplierForm, value); }

        private decimal _importPrice;
        public decimal ImportPrice { get => _importPrice; set => SetProperty(ref _importPrice, value); }

        private decimal _salePrice;
        public decimal SalePrice { get => _salePrice; set => SetProperty(ref _salePrice, value); }

        private string _description = string.Empty;
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        private bool _isActive = true;
        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        // ---------- Nhập biến thể mới ----------
        private string _newSize = string.Empty;
        public string NewSize { get => _newSize; set => SetProperty(ref _newSize, value); }

        private string _newColor = string.Empty;
        public string NewColor { get => _newColor; set => SetProperty(ref _newColor, value); }

        private int _newQuantity;
        public int NewQuantity { get => _newQuantity; set => SetProperty(ref _newQuantity, value); }

        public bool CanEdit => AppPermissions.CanManageCatalog;

        public ICommand SearchCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddVariantCommand { get; }
        public ICommand RemoveVariantCommand { get; }

        public ProductViewModel(IProductService productService, ICategoryService categoryService, ISupplierService supplierService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            // "Lưu": chỉ cập nhật sản phẩm đang chọn -> chỉ bấm được khi đã chọn 1 sản phẩm có sẵn.
            SaveCommand = new AsyncRelayCommand(UpdateExistingProductAsync, () => SelectedProduct is not null && CanEdit);
            // "Thêm mới": lưu ngay sản phẩm mới từ dữ liệu đang nhập trên form.
            AddNewCommand = new AsyncRelayCommand(CreateNewProductAsync, () => CanEdit);
            // "Huỷ": thoát chế độ sửa, làm trống form.
            CancelCommand = new RelayCommand(ClearForm);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedProduct is not null && CanEdit);
            AddVariantCommand = new RelayCommand(AddVariant);
            RemoveVariantCommand = new RelayCommand<ProductVariantDto>(RemoveVariant);

            _ = InitAsync();
        }

        private async Task InitAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            Categories.Clear();
            foreach (var c in categories) Categories.Add(c);

            var suppliers = await _supplierService.GetAllAsync();
            Suppliers.Clear();
            foreach (var s in suppliers) Suppliers.Add(s);

            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await _productService.GetAllAsync();
            Products.Clear();
            foreach (var p in list) Products.Add(p);
        }

        private async Task SearchAsync()
        {
            var list = await _productService.SearchAsync(SearchKeyword, FilterCategory?.CategoryId, null);
            Products.Clear();
            foreach (var p in list) Products.Add(p);
        }

        private void LoadIntoForm(Product product)
        {
            _productId = product.ProductId;
            ProductCode = product.ProductCode;
            ProductName = product.ProductName;
            SelectedCategoryForm = Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            SelectedSupplierForm = Suppliers.FirstOrDefault(s => s.SupplierId == product.SupplierId);
            ImportPrice = product.ImportPrice;
            SalePrice = product.SalePrice;
            Description = product.Description ?? string.Empty;
            IsActive = product.IsActive;
            IsEditing = true;

            Variants.Clear();
            foreach (var v in product.Variants)
            {
                Variants.Add(new ProductVariantDto
                {
                    VariantId = v.VariantId,
                    Size = v.Size,
                    Color = v.Color,
                    Quantity = v.Quantity,
                    Barcode = v.Barcode
                });
            }
        }

        private void AddVariant()
        {
            if (string.IsNullOrWhiteSpace(NewSize) || string.IsNullOrWhiteSpace(NewColor))
            {
                StatusMessage = "Vui lòng nhập Size và Màu cho biến thể.";
                return;
            }

            Variants.Add(new ProductVariantDto { Size = NewSize, Color = NewColor, Quantity = NewQuantity });
            NewSize = string.Empty;
            NewColor = string.Empty;
            NewQuantity = 0;
        }

        private void RemoveVariant(ProductVariantDto? variant)
        {
            if (variant is not null) Variants.Remove(variant);
        }

        /// <summary>
        /// Sửa: chỉ áp dụng cho sản phẩm đang chọn và còn tồn tại trong CSDL.
        /// </summary>
        private async Task UpdateExistingProductAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền chỉnh sửa sản phẩm."; return; }

            if (SelectedProduct is null)
            {
                StatusMessage = "Chưa chọn sản phẩm để sửa. Vui lòng chọn 1 dòng trong danh sách.";
                MessageBox.Show(StatusMessage, "Không thể lưu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm()) return;

            var dto = BuildDto(_productId);
            var result = await _productService.UpdateAsync(dto);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể sửa", MessageBoxButton.OK, MessageBoxImage.Warning);
                await LoadAsync();
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        /// <summary>
        /// Thêm mới: luôn tạo một sản phẩm hoàn toàn mới, không liên quan tới sản phẩm đang chọn (nếu có).
        /// </summary>
        private async Task CreateNewProductAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền thêm sản phẩm."; return; }

            if (!ValidateForm()) return;

            var dto = BuildDto(0);
            var result = await _productService.CreateAsync(dto);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể thêm mới", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(ProductCode) || string.IsNullOrWhiteSpace(ProductName))
            {
                StatusMessage = "Vui lòng nhập đầy đủ Mã và Tên sản phẩm.";
                return false;
            }

            if (SelectedCategoryForm is null)
            {
                StatusMessage = "Vui lòng chọn danh mục.";
                return false;
            }

            return true;
        }

        private ProductDto BuildDto(int productId) => new()
        {
            ProductId = productId,
            ProductCode = ProductCode,
            ProductName = ProductName,
            CategoryId = SelectedCategoryForm!.CategoryId,
            SupplierId = SelectedSupplierForm?.SupplierId,
            ImportPrice = ImportPrice,
            SalePrice = SalePrice,
            Description = Description,
            IsActive = IsActive,
            Variants = Variants.ToList()
        };

        private async Task DeleteAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền xóa sản phẩm."; return; }
            if (SelectedProduct is null) return;
            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá sản phẩm '{SelectedProduct.ProductName}'?",
                "Xác nhận xoá", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _productService.DeleteAsync(SelectedProduct.ProductId);
            StatusMessage = result.Message;
            if (result.Success)
            {
                ClearForm();
                await LoadAsync();
            }
        }

        private void ClearForm()
        {
            SelectedProduct = null;
            _productId = 0;
            ProductCode = string.Empty;
            ProductName = string.Empty;
            SelectedCategoryForm = null;
            SelectedSupplierForm = null;
            ImportPrice = 0;
            SalePrice = 0;
            Description = string.Empty;
            IsActive = true;
            IsEditing = false;
            StatusMessage = string.Empty;
            Variants.Clear();
        }
    }
}