using DataAccessLayer.Entities;

namespace Repositories.Interfaces
{
    public interface IImportRepository : IGenericRepository<ImportReceipt>
    {
        Task<IEnumerable<ImportReceipt>> GetAllWithDetailsAsync();
        Task<ImportReceipt?> GetByIdWithDetailsAsync(int importId);
    }
}
