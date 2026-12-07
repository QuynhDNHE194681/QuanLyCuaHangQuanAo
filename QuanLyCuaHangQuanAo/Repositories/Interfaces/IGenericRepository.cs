using System.Linq.Expressions;

namespace Repositories.Interfaces
{
    /// <summary>
    /// Interface chung cho mọi Repository (Interface Segregation + Dependency Inversion).
    /// Tầng Services chỉ phụ thuộc vào interface này, không phụ thuộc EF Core cụ thể.
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(object id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
        IQueryable<T> Query();
    }
}
