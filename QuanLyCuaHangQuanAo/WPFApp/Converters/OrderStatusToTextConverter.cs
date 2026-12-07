using System.Globalization;
using System.Windows.Data;

namespace WPFApp.Converters
{
    /// <summary>Chuyển mã trạng thái đơn hàng (ChoXuLy/HoanThanh/DaHuy) sang chữ có dấu để hiển thị.</summary>
    public class OrderStatusToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value as string switch
            {
                "ChoXuLy" => "Chờ xử lý",
                "HoanThanh" => "Hoàn thành",
                "DaHuy" => "Đã huỷ",
                _ => value?.ToString() ?? string.Empty
            };

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}