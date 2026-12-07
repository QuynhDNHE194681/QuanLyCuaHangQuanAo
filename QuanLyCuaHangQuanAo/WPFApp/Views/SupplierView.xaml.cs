using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class SupplierView : UserControl
    {
        public SupplierView()
        {
            InitializeComponent();
        }

        public SupplierView(SupplierViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
