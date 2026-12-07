using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    /// <summary>
    /// Quản lý sản phẩm cùng các biến thể (size/màu/tồn kho).
    /// Áp dụng Single Responsibility: Service chỉ lo nghiệp vụ, không biết chi tiết EF Core.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;
        public ProductService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<Product>> GetAllAsync() => await _uow.Products.GetAllWithDetailsAsync();

        public async Task<Product?> GetByIdAsync(int id) => await _uow.Products.GetByIdWithDetailsAsync(id);

        public async Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId, bool? isActive)
            => await _uow.Products.SearchAsync(keyword, categoryId, isActive);

        public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 5)
            => await _uow.Products.GetLowStockAsync(threshold);

        public async Task<IEnumerable<LowStockVariantDto>> GetLowStockVariantsAsync(int threshold = 5)
        {
            var products = await _uow.Products.GetLowStockAsync(threshold);

            // GetLowStockAsync trả về cả sản phẩm (cùng toàn bộ biến thể của nó) khi CÓ ÍT NHẤT
            // 1 biến thể sắp hết hàng -> ở đây lọc lại để chỉ liệt kê đúng những biến thể đó.
            return products
                .SelectMany(p => p.Variants
                    .Where(v => v.Quantity <= threshold)
                    .Select(v => new LowStockVariantDto
                    {
                        ProductId = p.ProductId,
                        ProductCode = p.ProductCode,
                        ProductName = p.ProductName,
                        CategoryName = p.Category?.CategoryName ?? string.Empty,
                        VariantId = v.VariantId,
                        Size = v.Size,
                        Color = v.Color,
                        Quantity = v.Quantity
                    }))
                .OrderBy(x => x.Quantity)
                .ThenBy(x => x.ProductName)
                .ToList();
        }

        public async Task<ServiceResult> CreateAsync(ProductDto dto)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền thêm sản phẩm.");

            var validation = Validate(dto);
            if (!validation.Success) return validation;

            var existedCode = await _uow.Products.FirstOrDefaultAsync(p => p.ProductCode == dto.ProductCode);
            if (existedCode is not null) return ServiceResult.Fail("Mã sản phẩm đã tồn tại.");

            var product = new Product
            {
                ProductCode = dto.ProductCode,
                ProductName = dto.ProductName,
                CategoryId = dto.CategoryId,
                SupplierId = dto.SupplierId,
                ImportPrice = dto.ImportPrice,
                SalePrice = dto.SalePrice,
                Description = dto.Description,
                IsActive = dto.IsActive,
                Variants = dto.Variants.Select(v => new ProductVariant
                {
                    Size = v.Size,
                    Color = v.Color,
                    Quantity = v.Quantity,
                    Barcode = v.Barcode
                }).ToList()
            };

            await _uow.Products.AddAsync(product);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Thêm sản phẩm thành công.");
        }

        public async Task<ServiceResult> UpdateAsync(ProductDto dto)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền sửa sản phẩm.");

            var validation = Validate(dto);
            if (!validation.Success) return validation;

            var existing = await _uow.Products.GetByIdWithDetailsAsync(dto.ProductId);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy sản phẩm.");

            var duplicateCode = await _uow.Products.FirstOrDefaultAsync(p => p.ProductCode == dto.ProductCode && p.ProductId != dto.ProductId);
            if (duplicateCode is not null) return ServiceResult.Fail("Mã sản phẩm đã tồn tại ở sản phẩm khác.");

            existing.ProductCode = dto.ProductCode;
            existing.ProductName = dto.ProductName;
            existing.CategoryId = dto.CategoryId;
            existing.SupplierId = dto.SupplierId;
            existing.ImportPrice = dto.ImportPrice;
            existing.SalePrice = dto.SalePrice;
            existing.Description = dto.Description;
            existing.IsActive = dto.IsActive;

            // Đồng bộ danh sách biến thể: xoá biến thể không còn, cập nhật biến thể có sẵn, thêm biến thể mới
            var incomingIds = dto.Variants.Where(v => v.VariantId > 0).Select(v => v.VariantId).ToHashSet();
            var toRemove = existing.Variants.Where(v => !incomingIds.Contains(v.VariantId)).ToList();
            if (toRemove.Any()) _uow.ProductVariants.RemoveRange(toRemove);

            foreach (var vDto in dto.Variants)
            {
                if (vDto.VariantId > 0)
                {
                    var variant = existing.Variants.FirstOrDefault(v => v.VariantId == vDto.VariantId);
                    if (variant is not null)
                    {
                        variant.Size = vDto.Size;
                        variant.Color = vDto.Color;
                        variant.Quantity = vDto.Quantity;
                        variant.Barcode = vDto.Barcode;
                    }
                }
                else
                {
                    existing.Variants.Add(new ProductVariant
                    {
                        Size = vDto.Size,
                        Color = vDto.Color,
                        Quantity = vDto.Quantity,
                        Barcode = vDto.Barcode
                    });
                }
            }

            _uow.Products.Update(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Cập nhật sản phẩm thành công.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult.Fail("Bạn không có quyền xoá sản phẩm.");

            var existing = await _uow.Products.GetByIdWithDetailsAsync(id);
            if (existing is null) return ServiceResult.Fail("Không tìm thấy sản phẩm.");

            var variantIds = existing.Variants.Select(v => v.VariantId).ToList();
            var hasOrderDetail = await _uow.OrderDetails.FindAsync(d => variantIds.Contains(d.VariantId));
            if (hasOrderDetail.Any())
                return ServiceResult.Fail("Không thể xoá vì sản phẩm đã phát sinh giao dịch bán hàng. Hãy vô hiệu hoá sản phẩm.");

            _uow.Products.Remove(existing);
            await _uow.SaveChangesAsync();
            return ServiceResult.Ok("Xoá sản phẩm thành công.");
        }

        private static ServiceResult Validate(ProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ProductCode)) return ServiceResult.Fail("Mã sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(dto.ProductName)) return ServiceResult.Fail("Tên sản phẩm không được để trống.");
            if (dto.SalePrice <= 0) return ServiceResult.Fail("Giá bán phải lớn hơn 0.");
            if (dto.SalePrice < dto.ImportPrice) return ServiceResult.Fail("Giá bán không được nhỏ hơn giá nhập.");
            if (!dto.Variants.Any()) return ServiceResult.Fail("Sản phẩm phải có ít nhất 1 biến thể (size/màu).");
            if (dto.Variants.Any(v => v.Quantity < 0)) return ServiceResult.Fail("Số lượng tồn kho không được âm.");
            return ServiceResult.Ok();
        }
    }
}