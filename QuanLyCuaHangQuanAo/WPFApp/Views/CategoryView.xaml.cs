using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class CategoryView : UserControl
    {
        public CategoryView()
        {
            InitializeComponent();
        }

        public CategoryView(CategoryViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}