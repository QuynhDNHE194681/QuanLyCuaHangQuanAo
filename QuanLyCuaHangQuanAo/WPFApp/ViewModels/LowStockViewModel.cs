using System.Collections.ObjectModel;
using System.Windows.Input;
using Services.DTOs;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// Thống kê chi tiết các biến thể (size/màu) đang sắp hết hàng, mở ra khi bấm vào
    /// thẻ "Sản phẩm sắp hết hàng" trên Tổng quan.
    /// </summary>
    public class LowStockViewModel : ViewModelBase
    {
        private readonly IProductService _productService;

        public ObservableCollection<LowStockVariantDto> Items { get; } = new();

        private int _threshold = 5;
        public int Threshold { get => _threshold; set => SetProperty(ref _threshold, value); }

        private bool _isLoading;
        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }

        public int TotalLowStockVariants => Items.Count;
        public int TotalAffectedProducts => Items.Select(i => i.ProductId).Distinct().Count();
        public bool HasNoItems => !IsLoading && Items.Count == 0;

        public ICommand RefreshCommand { get; }

        public LowStockViewModel(IProductService productService)
        {
            _productService = productService;
            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                var list = await _productService.GetLowStockVariantsAsync(Threshold);
                Items.Clear();
                foreach (var item in list) Items.Add(item);
                OnPropertyChanged(nameof(TotalLowStockVariants));
                OnPropertyChanged(nameof(TotalAffectedProducts));
            }
            finally
            {
                IsLoading = false;
                OnPropertyChanged(nameof(HasNoItems));
            }
        }
    }
}