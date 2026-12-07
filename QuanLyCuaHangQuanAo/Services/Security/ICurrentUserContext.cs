namespace Services.Security
{
    /// <summary>
    /// Đại diện cho người dùng đang đăng nhập ở tầng Service.
    /// Được cập nhật bởi lớp UI (WPFApp) ngay sau khi đăng nhập/đăng xuất thành công,
    /// nhưng việc KIỂM TRA quyền lại diễn ra ở tầng Service — không phụ thuộc vào UI.
    /// Nhờ vậy, dù giao diện có lỡ hiển thị sai (bug) hay bị can thiệp, dữ liệu vẫn được bảo vệ.
    /// </summary>
    public interface ICurrentUserContext
    {
        int? UserId { get; }
        string? Username { get; }
        string? Role { get; }

        bool IsAuthenticated { get; }
        bool IsAdmin { get; }
        bool IsQuanLy { get; }
        bool IsManagerOrAbove { get; }

        void SetUser(int userId, string username, string role);
        void Clear();
    }
}