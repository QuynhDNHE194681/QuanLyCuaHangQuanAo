using DataAccessLayer;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class ImportRepository : GenericRepository<ImportReceipt>, IImportRepository
    {
        public ImportRepository(ClothingStoreContext context) : base(context) { }

        public async Task<IEnumerable<ImportReceipt>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(i => i.Supplier)
                .Include(i => i.User)
                .Include(i => i.ImportDetails).ThenInclude(d => d.Variant).ThenInclude(v => v.Product)
                .OrderByDescending(i => i.ImportDate)
                .ToListAsync();
        }

        public async Task<ImportReceipt?> GetByIdWithDetailsAsync(int importId)
        {
            return await _dbSet
                .Include(i => i.Supplier)
                .Include(i => i.User)
                .Include(i => i.ImportDetails).ThenInclude(d => d.Variant).ThenInclude(v => v.Product)
                .FirstOrDefaultAsync(i => i.ImportId == importId);
        }
    }
}
