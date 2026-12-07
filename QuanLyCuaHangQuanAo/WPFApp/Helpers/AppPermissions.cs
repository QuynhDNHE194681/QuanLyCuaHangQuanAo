namespace WPFApp.Helpers
{
    /// <summary>
    /// Ma trận phân quyền theo vai trò: Admin > Quản lý > Nhân viên.
    /// </summary>
    public static class AppPermissions
    {
        public static bool IsAdmin => CurrentSession.CurrentUser?.Role == "Admin";
        public static bool IsQuanLy => CurrentSession.CurrentUser?.Role == "QuanLy";
        public static bool IsNhanVien => CurrentSession.CurrentUser?.Role == "NhanVien";
        public static bool IsManagerOrAbove => IsAdmin || IsQuanLy;

        /// <summary>Tổng quan, doanh thu tổng hợp</summary>
        public static bool CanViewDashboard => IsManagerOrAbove;

        /// <summary>Thêm/sửa/xóa sản phẩm, danh mục, nhà cung cấp</summary>
        public static bool CanManageCatalog => IsManagerOrAbove;

        /// <summary>Nhập hàng từ nhà cung cấp</summary>
        public static bool CanImport => IsManagerOrAbove;

        /// <summary>Báo cáo thống kê, doanh thu</summary>
        public static bool CanViewReports => IsManagerOrAbove;

        /// <summary>Quản lý tài khoản hệ thống</summary>
        public static bool CanManageUsers => IsAdmin;

        /// <summary>Sửa trạng thái hoá đơn (Chờ xử lý / Hoàn thành / Đã huỷ)</summary>
        public static bool CanEditOrderStatus => IsAdmin || IsQuanLy || IsNhanVien;
    }
}