using DataAccessLayer.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Security;

namespace Services.Implementations
{
    /// <summary>
    /// Nghiệp vụ nhập hàng: tạo phiếu nhập và cộng tồn kho tương ứng cho từng biến thể.
    /// </summary>
    public class ImportService : IImportService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserContext _currentUser;
        public ImportService(IUnitOfWork uow, ICurrentUserContext currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<ImportReceipt>> GetAllAsync() => await _uow.ImportReceipts.GetAllWithDetailsAsync();

        public async Task<ImportReceipt?> GetByIdAsync(int id) => await _uow.ImportReceipts.GetByIdWithDetailsAsync(id);

        public async Task<ServiceResult<int>> CreateImportAsync(CreateImportDto dto)
        {
            if (!_currentUser.IsManagerOrAbove)
                return ServiceResult<int>.Fail("Bạn không có quyền tạo phiếu nhập hàng.");

            if (dto.Items is null || !dto.Items.Any())
                return ServiceResult<int>.Fail("Phiếu nhập phải có ít nhất 1 sản phẩm.");

            decimal total = 0;
            var receipt = new ImportReceipt
            {
                SupplierId = dto.SupplierId,
                UserId = dto.UserId,
                Note = dto.Note,
                ImportDate = DateTime.Now
            };

            foreach (var item in dto.Items)
            {
                var variant = await _uow.ProductVariants.GetByIdAsync(item.VariantId);
                if (variant is null)
                    return ServiceResult<int>.Fail($"Không tìm thấy biến thể sản phẩm (Id={item.VariantId}).");

                variant.Quantity += item.Quantity;
                _uow.ProductVariants.Update(variant);

                total += item.UnitPrice * item.Quantity;

                receipt.ImportDetails.Add(new ImportDetail
                {
                    VariantId = item.VariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            receipt.TotalAmount = total;

            await _uow.ImportReceipts.AddAsync(receipt);
            await _uow.SaveChangesAsync();

            return ServiceResult<int>.Ok(receipt.ImportId, "Tạo phiếu nhập thành công, đã cập nhật tồn kho.");
        }
    }
}