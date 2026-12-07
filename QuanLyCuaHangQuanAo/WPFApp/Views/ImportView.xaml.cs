using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class ImportView : UserControl
    {
        public ImportView()
        {
            InitializeComponent();
        }

        public ImportView(ImportViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
