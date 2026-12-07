using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class CustomerView : UserControl
    {
        public CustomerView()
        {
            InitializeComponent();
        }

        public CustomerView(CustomerViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
