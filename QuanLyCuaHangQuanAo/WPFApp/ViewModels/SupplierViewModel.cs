using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    public class SupplierViewModel : ViewModelBase
    {
        private readonly ISupplierService _supplierService;

        public ObservableCollection<Supplier> Suppliers { get; } = new();

        private Supplier? _selectedSupplier;
        public Supplier? SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                SetProperty(ref _selectedSupplier, value);
                if (value is not null)
                {
                    SupplierName = value.SupplierName;
                    Phone = value.Phone ?? string.Empty;
                    Email = value.Email ?? string.Empty;
                    Address = value.Address ?? string.Empty;
                    IsActive = value.IsActive;
                    IsEditing = true;
                }
            }
        }

        private string _searchKeyword = string.Empty;
        public string SearchKeyword { get => _searchKeyword; set => SetProperty(ref _searchKeyword, value); }

        private string _supplierName = string.Empty;
        public string SupplierName { get => _supplierName; set => SetProperty(ref _supplierName, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        private string _email = string.Empty;
        public string Email { get => _email; set => SetProperty(ref _email, value); }

        private string _address = string.Empty;
        public string Address { get => _address; set => SetProperty(ref _address, value); }

        private bool _isActive = true;
        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public bool CanEdit => AppPermissions.CanManageCatalog;

        public ICommand SearchCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand CancelCommand { get; }

        public SupplierViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            SaveCommand = new AsyncRelayCommand(UpdateExistingSupplierAsync, () => SelectedSupplier is not null && CanEdit);
            AddNewCommand = new AsyncRelayCommand(CreateNewSupplierAsync, () => CanEdit);
            CancelCommand = new RelayCommand(ClearForm);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedSupplier is not null && CanEdit);

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await _supplierService.GetAllAsync();
            Suppliers.Clear();
            foreach (var s in list) Suppliers.Add(s);
        }

        private async Task SearchAsync()
        {
            var list = await _supplierService.GetAllAsync();
            var filtered = string.IsNullOrWhiteSpace(SearchKeyword)
                ? list
                : list.Where(s => s.SupplierName.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase)
                                || (s.Phone ?? "").Contains(SearchKeyword));

            Suppliers.Clear();
            foreach (var s in filtered) Suppliers.Add(s);
        }

        private async Task UpdateExistingSupplierAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền chỉnh sửa nhà cung cấp."; return; }

            if (SelectedSupplier is null)
            {
                StatusMessage = "Chưa chọn nhà cung cấp để sửa. Vui lòng chọn 1 dòng trong danh sách.";
                MessageBox.Show(StatusMessage, "Không thể lưu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(SupplierName))
            {
                StatusMessage = "Vui lòng nhập tên nhà cung cấp.";
                return;
            }

            var supplier = new Supplier
            {
                SupplierId = SelectedSupplier.SupplierId,
                SupplierName = SupplierName,
                Phone = Phone,
                Email = Email,
                Address = Address,
                IsActive = IsActive
            };

            var result = await _supplierService.UpdateAsync(supplier);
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

        private async Task CreateNewSupplierAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền thêm nhà cung cấp."; return; }

            if (string.IsNullOrWhiteSpace(SupplierName))
            {
                StatusMessage = "Vui lòng nhập tên nhà cung cấp.";
                return;
            }

            var supplier = new Supplier
            {
                SupplierName = SupplierName,
                Phone = Phone,
                Email = Email,
                Address = Address,
                IsActive = IsActive
            };

            var result = await _supplierService.CreateAsync(supplier);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể thêm mới", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        private async Task DeleteAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền xóa nhà cung cấp."; return; }
            if (SelectedSupplier is null) return;
            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá nhà cung cấp '{SelectedSupplier.SupplierName}'?",
                "Xác nhận xoá", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _supplierService.DeleteAsync(SelectedSupplier.SupplierId);
            StatusMessage = result.Message;
            if (result.Success)
            {
                ClearForm();
                await LoadAsync();
            }
        }

        private void ClearForm()
        {
            SelectedSupplier = null;
            SupplierName = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            IsActive = true;
            IsEditing = false;
            StatusMessage = string.Empty;
        }
    }
}