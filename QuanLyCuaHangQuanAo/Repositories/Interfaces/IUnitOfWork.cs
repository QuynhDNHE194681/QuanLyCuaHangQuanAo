using DataAccessLayer.Entities;

namespace Repositories.Interfaces
{
    /// <summary>
    /// Unit of Work - gom nhiều Repository dùng chung 1 DbContext / 1 transaction.
    /// Services chỉ cần biết interface này (Dependency Inversion Principle).
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Supplier> Suppliers { get; }
        IGenericRepository<Customer> Customers { get; }
        IProductRepository Products { get; }
        IGenericRepository<ProductVariant> ProductVariants { get; }
        IOrderRepository Orders { get; }
        IGenericRepository<OrderDetail> OrderDetails { get; }
        IImportRepository ImportReceipts { get; }
        IGenericRepository<ImportDetail> ImportDetails { get; }

        Task<int> SaveChangesAsync();
    }
}
