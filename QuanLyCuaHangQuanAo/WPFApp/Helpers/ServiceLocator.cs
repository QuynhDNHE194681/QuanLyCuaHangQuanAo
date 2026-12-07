namespace WPFApp.Helpers
{
    /// <summary>
    /// Cung cấp truy cập tới IServiceProvider toàn cục (được khởi tạo tại App.xaml.cs)
    /// để các Window có thể resolve ViewModel/Service qua Dependency Injection.
    /// </summary>
    public static class ServiceLocator
    {
        public static IServiceProvider Provider { get; set; } = null!;
    }
}
