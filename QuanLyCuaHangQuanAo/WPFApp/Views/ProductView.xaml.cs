using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class ProductView : UserControl
    {
        public ProductView()
        {
            InitializeComponent();
        }

        public ProductView(ProductViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
