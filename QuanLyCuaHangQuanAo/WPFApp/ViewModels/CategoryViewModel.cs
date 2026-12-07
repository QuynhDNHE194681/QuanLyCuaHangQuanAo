using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DataAccessLayer.Entities;
using Services.Interfaces;
using WPFApp.Helpers;

namespace WPFApp.ViewModels
{
    /// <summary>
    /// Quản lý Danh mục sản phẩm: Thêm / Sửa / Xoá / Tìm kiếm (rubric 2.1 - Thêm/Sửa/Xoá, Option Tìm kiếm).
    /// </summary>
    public class CategoryViewModel : ViewModelBase
    {
        private readonly ICategoryService _categoryService;

        public ObservableCollection<Category> Categories { get; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                SetProperty(ref _selectedCategory, value);
                if (value is not null)
                {
                    CategoryName = value.CategoryName;
                    Description = value.Description ?? string.Empty;
                    IsActive = value.IsActive;
                    IsEditing = true;
                }
            }
        }

        private string _searchKeyword = string.Empty;
        public string SearchKeyword
        {
            get => _searchKeyword;
            set => SetProperty(ref _searchKeyword, value);
        }

        private string _categoryName = string.Empty;
        public string CategoryName { get => _categoryName; set => SetProperty(ref _categoryName, value); }

        private string _description = string.Empty;
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        private bool _isActive = true;
        public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public bool CanEdit => AppPermissions.CanManageCatalog;

        public ICommand LoadCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand CancelCommand { get; }

        public CategoryViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
            LoadCommand = new AsyncRelayCommand(LoadAsync);
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            SaveCommand = new AsyncRelayCommand(UpdateExistingCategoryAsync, () => SelectedCategory is not null && CanEdit);
            AddNewCommand = new AsyncRelayCommand(CreateNewCategoryAsync, () => CanEdit);
            CancelCommand = new RelayCommand(ClearForm);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedCategory is not null && CanEdit);

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await _categoryService.GetAllAsync();
            Categories.Clear();
            foreach (var c in list) Categories.Add(c);
        }

        private async Task SearchAsync()
        {
            var list = await _categoryService.GetAllAsync();
            var filtered = string.IsNullOrWhiteSpace(SearchKeyword)
                ? list
                : list.Where(c => c.CategoryName.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase));

            Categories.Clear();
            foreach (var c in filtered) Categories.Add(c);
        }

        private async Task UpdateExistingCategoryAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền chỉnh sửa danh mục."; return; }

            if (SelectedCategory is null)
            {
                StatusMessage = "Chưa chọn danh mục để sửa. Vui lòng chọn 1 dòng trong danh sách.";
                MessageBox.Show(StatusMessage, "Không thể lưu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                StatusMessage = "Vui lòng nhập tên danh mục.";
                return;
            }

            var category = new Category
            {
                CategoryId = SelectedCategory.CategoryId,
                CategoryName = CategoryName,
                Description = Description,
                IsActive = IsActive
            };

            var result = await _categoryService.UpdateAsync(category);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể sửa", MessageBoxButton.OK, MessageBoxImage.Warning);
                await LoadAsync();
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        private async Task CreateNewCategoryAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền thêm danh mục."; return; }

            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                StatusMessage = "Vui lòng nhập tên danh mục.";
                return;
            }

            var category = new Category
            {
                CategoryName = CategoryName,
                Description = Description,
                IsActive = IsActive
            };

            var result = await _categoryService.CreateAsync(category);
            StatusMessage = result.Message;

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Không thể thêm mới", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ClearForm();
            await LoadAsync();
        }

        private async Task DeleteAsync()
        {
            if (!CanEdit) { StatusMessage = "Bạn không có quyền xóa danh mục."; return; }
            if (SelectedCategory is null) return;

            var confirm = MessageBox.Show($"Bạn có chắc muốn xoá danh mục '{SelectedCategory.CategoryName}'?",
                "Xác nhận xoá", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var result = await _categoryService.DeleteAsync(SelectedCategory.CategoryId);
            StatusMessage = result.Message;
            if (result.Success)
            {
                ClearForm();
                await LoadAsync();
            }
        }

        private void ClearForm()
        {
            SelectedCategory = null;
            CategoryName = string.Empty;
            Description = string.Empty;
            IsActive = true;
            IsEditing = false;
            StatusMessage = string.Empty;
        }
    }
}