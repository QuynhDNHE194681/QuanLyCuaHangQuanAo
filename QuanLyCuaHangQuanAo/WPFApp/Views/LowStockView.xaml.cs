using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class LowStockView : UserControl
    {
        public LowStockView()
        {
            InitializeComponent();
        }

        public LowStockView(LowStockViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}