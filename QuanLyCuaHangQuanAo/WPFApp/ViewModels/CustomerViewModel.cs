using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    public class CustomerViewModel : ViewModelBase
    {
        private readonly ICustomerService _customerService;

        public ObservableCollection<Customer> Customers { get; } = new();

        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                SetProperty(ref _selectedCustomer, value);
                if (value is not null)
                {
                    FullName = value.FullName;
                    Phone = value.Phone ?? string.Empty;
                    Email = value.Email ?? string.Empty;
                    Address = value.Address ?? string.Empty;
                    IsEditing = true;
                }
            }
        }

        private string _searchKeyword = string.Empty;
        public string SearchKeyword { get => _searchKeyword; set => SetProperty(ref _searchKeyword, value); }

        private string _fullName = string.Empty;
        public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        private string _email = string.Empty;
        public string Email { get => _email; set => SetProperty(ref _email, value); }

        private string _address = string.Empty;
        public string Address { get => _address; set => SetProperty(ref _address, value); }

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand SearchCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand CancelCommand { get; }

        public CustomerViewModel(ICustomerService customerService)
        {
            _customerService = customerService;
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            SaveCommand = new AsyncRelayCommand(UpdateExistingCustomerAsync, () => SelectedCustomer is not null);
            AddNewCommand = new AsyncRelayCommand(CreateNewCustomerAsync);
            CancelCommand = new RelayCommand(ClearForm);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedCustomer is not null);

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await _customerService.GetAllAsync();
            Customers.Clear();
            foreach (var c in list) Customers.Add(c);
        }

        private async Task SearchAsync()
        {
            var list = await _customerService.SearchAsync(SearchKeyword);
            Customers.Clear();
            foreach (var c in list) Customers.Add(c);
        }

        private async Task UpdateExistingCustomerAsync()
        {
            if (SelectedCustomer is null)
            {
                StatusMessage = "Chưa chọn khách hàng để sửa. Vui lòng chọn 1 dòng trong danh sách.";
                MessageBox.Show(StatusMessage, "Không thể lưu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                StatusMessage = "Vui lòng nhập tên khách hàng.";
                return;
            }

            var customer = new Customer
            {
                CustomerId = SelectedCustomer.CustomerId,
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                Address = Address
            };

            var result = await _customerService.UpdateAsync(customer);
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

        private async Task CreateNewCustomerAsync()
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                StatusMessage = "Vui lòng nhập tên khách hàng.";
                return;
            }

            var customer = new Customer
            {
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                Address = Address
            };

            var result = await _customerService.CreateAsync(customer);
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
            if (SelectedCustomer is null) return;
            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá khách hàng '{SelectedCustomer.FullName}'?",
                "Xác nhận xoá", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _customerService.DeleteAsync(SelectedCustomer.CustomerId);
            StatusMessage = result.Message;
            if (result.Success)
            {
                ClearForm();
                await LoadAsync();
            }
        }

        private void ClearForm()
        {
            SelectedCustomer = null;
            FullName = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            IsEditing = false;
            StatusMessage = string.Empty;
        }
    }
}