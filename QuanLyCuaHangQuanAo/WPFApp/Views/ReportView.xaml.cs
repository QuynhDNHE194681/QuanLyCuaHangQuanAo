using System.Windows.Controls;
using WPFApp.ViewModels;

namespace WPFApp.Views
{
    public partial class ReportView : UserControl
    {
        public ReportView()
        {
            InitializeComponent();
        }

        public ReportView(ReportViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
