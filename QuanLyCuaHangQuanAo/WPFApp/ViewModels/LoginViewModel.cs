using System.Windows.Input;
using Services.Interfaces;
using Services.Security;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IUserService _userService;
        private readonly ICurrentUserContext _currentUserContext;

        public event Action? LoginSucceeded;

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password { get; set; } = string.Empty;

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ICommand LoginCommand { get; }

        public LoginViewModel(IUserService userService, ICurrentUserContext currentUserContext)
        {
            _userService = userService;
            _currentUserContext = currentUserContext;
            LoginCommand = new AsyncRelayCommand(LoginAsync);
        }

        private async Task LoginAsync()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            var user = await _userService.AuthenticateAsync(Username, Password);
            if (user is null)
            {
                ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
                return;
            }

            CurrentSession.CurrentUser = user;
            _currentUserContext.SetUser(user.UserId, user.Username, user.Role);
            LoginSucceeded?.Invoke();
        }
    }
}