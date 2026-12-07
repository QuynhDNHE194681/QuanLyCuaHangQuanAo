using System.Windows;
using System.Windows.Controls;
using DataAccessLayer.Entities;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class OrderView : UserControl
    {
        public OrderView()
        {
            InitializeComponent();
        }

        public OrderView(OrderViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        private void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { Tag: Order order }) return;
            OpenOrderDetail(order);
        }

        private void OpenOrderDetail(Order order)
        {
            try
            {
                var detailWindow = new OrderDetailWindow(order)
                {
                    Owner = Window.GetWindow(this)
                };
                detailWindow.ShowDialog();

                if (detailWindow.StatusChanged && DataContext is OrderViewModel vm)
                    _ = vm.ReloadOrdersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở chi tiết hoá đơn: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}