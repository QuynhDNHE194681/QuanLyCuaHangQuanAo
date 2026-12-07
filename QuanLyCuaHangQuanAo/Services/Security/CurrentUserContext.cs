namespace Services.Security
{
    /// <summary>
    /// Lưu trạng thái người dùng hiện tại trong bộ nhớ tiến trình (đăng ký Singleton trong DI).
    /// Vì ứng dụng WPF chỉ có 1 người dùng đăng nhập tại 1 thời điểm trên mỗi máy, Singleton là phù hợp.
    /// </summary>
    public class CurrentUserContext : ICurrentUserContext
    {
        public int? UserId { get; private set; }
        public string? Username { get; private set; }
        public string? Role { get; private set; }

        public bool IsAuthenticated => UserId is not null;
        public bool IsAdmin => Role == "Admin";
        public bool IsQuanLy => Role == "QuanLy";
        public bool IsManagerOrAbove => IsAdmin || IsQuanLy;

        public void SetUser(int userId, string username, string role)
        {
            UserId = userId;
            Username = username;
            Role = role;
        }

        public void Clear()
        {
            UserId = null;
            Username = null;
            Role = null;
        }
    }
}
