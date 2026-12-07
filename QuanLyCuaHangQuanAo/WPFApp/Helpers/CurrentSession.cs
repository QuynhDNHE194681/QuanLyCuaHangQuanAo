using DataAccessLayer.Entities;

namespace WPFApp.Helpers
{
    /// <summary>
    /// Lưu thông tin người dùng đang đăng nhập trong phiên làm việc hiện tại (Singleton đơn giản).
    /// </summary>
    public static class CurrentSession
    {
        public static User? CurrentUser { get; set; }
        public static bool IsAdmin => AppPermissions.IsAdmin;
    }
}
