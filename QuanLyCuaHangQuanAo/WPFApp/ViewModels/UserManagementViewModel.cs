using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// Quản lý tài khoản người dùng hệ thống (chỉ Admin truy cập): Thêm/Sửa/Khoá tài khoản, phân quyền.
    /// </summary>
    public class UserManagementViewModel : ViewModelBase
    {
        private readonly IUserService _userService;

        public ObservableCollection<User> Users { get; } = new();
        public string[] Roles { get; } = { "Admin", "QuanLy", "NhanVien" };

        private User? _selectedUser;
        public User? SelectedUser
        {
            get => _selectedUser;
            set
            {
                SetProperty(ref _selectedUser, value);
                if (value is not null)
                {
                    Username = value.Username;
                    FullName = value.FullName;
                    Role = value.Role;
                    Phone = value.Phone ?? string.Empty;
                    Email = value.Email ?? string.Empty;
                    IsActive = value.IsActive;
                    IsEditing = true;
                }
            }
        }

        private string _username = string.Empty;
        public string Username { get => _username; set => SetProperty(ref _username, value); }

        private string _fullName = string.Empty;
        public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }

        private string _role = "NhanVien";
        public string Role { get => _role; set => SetProperty(ref _role, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        private string _email = string.Empty;
        public string Email { get => _email; set => SetProperty(ref _email, value); }

        private bool _isActive = true;
        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        public string Password { get; set; } = string.Empty;

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set { SetProperty(ref _isEditing, value); OnPropertyChanged(nameof(IsNotEditing)); } }
        public bool IsNotEditing => !IsEditing;

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand CancelCommand { get; }

        public UserManagementViewModel(IUserService userService)
        {
            _userService = userService;
            // "Lưu": chỉ dùng để cập nhật tài khoản đang chọn -> chỉ bấm được khi đã chọn 1 tài khoản có sẵn.
            SaveCommand = new AsyncRelayCommand(UpdateExistingAccountAsync, () => SelectedUser is not null && AppPermissions.CanManageUsers);
            // "Thêm mới": lưu ngay tài khoản mới từ dữ liệu đang nhập trên form.
            AddNewCommand = new AsyncRelayCommand(CreateNewAccountAsync, () => AppPermissions.CanManageUsers);
            // "Huỷ": thoát chế độ sửa, làm trống form để nhập tài khoản mới (mở lại ô Tên đăng nhập).
            CancelCommand = new RelayCommand(ClearForm, () => AppPermissions.CanManageUsers);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedUser is not null && AppPermissions.CanManageUsers);

            if (AppPermissions.CanManageUsers)
                _ = LoadAsync();
            else
                StatusMessage = "Chỉ Quản trị viên mới được truy cập module này.";
        }

        private async Task LoadAsync()
        {
            var list = await _userService.GetAllAsync();
            Users.Clear();
            foreach (var u in list) Users.Add(u);
        }

        /// <summary>
        /// Sửa: chỉ được phép khi có 1 tài khoản đang chọn và tài khoản đó vẫn còn tồn tại trong CSDL.
        /// Nếu không còn tồn tại (đã bị xoá/khoá bởi phiên khác) thì phải thông báo rõ cho người dùng.
        /// </summary>
        private async Task UpdateExistingAccountAsync()
        {
            if (SelectedUser is null)
            {
                StatusMessage = "Chưa chọn tài khoản để sửa. Vui lòng chọn 1 dòng trong danh sách.";
                MessageBox.Show(StatusMessage, "Không thể lưu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                StatusMessage = "Vui lòng nhập họ tên.";
                return;
            }

            var user = new User
            {
                UserId = SelectedUser.UserId,
                FullName = FullName,
                Role = Role,
                Phone = Phone,
                Email = Email,
                IsActive = IsActive
            };

            var result = await _userService.UpdateAsync(user);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                // Ví dụ: tài khoản đã bị xoá/khoá trong lúc đang sửa -> báo rõ và đồng bộ lại danh sách
                MessageBox.Show(result.Message, "Không thể sửa", MessageBoxButton.OK, MessageBoxImage.Warning);
                await LoadAsync();
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        /// <summary>
        /// Thêm mới: luôn tạo một tài khoản hoàn toàn mới (không liên quan tới tài khoản đang chọn, nếu có).
        /// Nếu tên đăng nhập đã tồn tại, service sẽ từ chối và ở đây phải thông báo rõ cho người dùng.
        /// </summary>
        private async Task CreateNewAccountAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(FullName))
            {
                StatusMessage = "Vui lòng nhập đầy đủ tên đăng nhập và họ tên.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "Vui lòng nhập mật khẩu cho tài khoản mới.";
                return;
            }

            var user = new User
            {
                Username = Username,
                FullName = FullName,
                Role = Role,
                Phone = Phone,
                Email = Email,
                IsActive = IsActive
            };

            var result = await _userService.CreateAsync(user, Password);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                // Ví dụ: trùng tên đăng nhập -> báo rõ, không âm thầm bỏ qua
                MessageBox.Show(result.Message, "Không thể thêm mới", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        private async Task DeleteAsync()
        {
            if (SelectedUser is null) return;
            var confirm = MessageBox.Show($"Khoá tài khoản '{SelectedUser.Username}'?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _userService.DeleteAsync(SelectedUser.UserId);
            StatusMessage = result.Message;
            if (result.Success) { ClearForm(); await LoadAsync(); }
        }

        private void ClearForm()
        {
            SelectedUser = null;
            Username = string.Empty;
            FullName = string.Empty;
            Role = "NhanVien";
            Phone = string.Empty;
            Email = string.Empty;
            IsActive = true;
            Password = string.Empty;
            IsEditing = false;
            StatusMessage = string.Empty;
            FormCleared?.Invoke();
        }

        /// <summary>Báo cho View biết cần xoá nội dung PasswordBox (không thể bind trực tiếp vì lý do bảo mật).</summary>
        public event Action? FormCleared;
    }
}