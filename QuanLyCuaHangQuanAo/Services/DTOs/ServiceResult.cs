namespace Services.DTOs
{
    /// <summary>
    /// Kết quả trả về chuẩn hoá cho mọi thao tác nghiệp vụ (thành công/thất bại + thông điệp),
    /// giúp ViewModel ở WPFApp không cần bắt exception để hiển thị lỗi cho người dùng.
    /// </summary>
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ServiceResult Ok(string message = "Thành công") => new() { Success = true, Message = message };
        public static ServiceResult Fail(string message) => new() { Success = false, Message = message };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T data, string message = "Thành công") => new() { Success = true, Message = message, Data = data };
        public static new ServiceResult<T> Fail(string message) => new() { Success = false, Message = message };
    }
}
