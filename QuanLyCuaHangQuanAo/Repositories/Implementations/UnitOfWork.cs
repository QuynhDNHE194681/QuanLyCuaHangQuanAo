using DataAccessLayer;
using DataAccessLayer.Entities;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    /// <summary>
    /// Triển khai IUnitOfWork - quản lý 1 DbContext dùng chung cho toàn bộ repository
    /// trong 1 lượt xử lý nghiệp vụ, đảm bảo tính toàn vẹn transaction khi SaveChangesAsync.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClothingStoreContext _context;

        private IGenericRepository<User>? _users;
        private IGenericRepository<Category>? _categories;
        private IGenericRepository<Supplier>? _suppliers;
        private IGenericRepository<Customer>? _customers;
        private IProductRepository? _products;
        private IGenericRepository<ProductVariant>? _productVariants;
        private IOrderRepository? _orders;
        private IGenericRepository<OrderDetail>? _orderDetails;
        private IImportRepository? _importReceipts;
        private IGenericRepository<ImportDetail>? _importDetails;

        public UnitOfWork(ClothingStoreContext context)
        {
            _context = context;
        }

        public IGenericRepository<User> Users => _users ??= new GenericRepository<User>(_context);
        public IGenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(_context);
        public IGenericRepository<Supplier> Suppliers => _suppliers ??= new GenericRepository<Supplier>(_context);
        public IGenericRepository<Customer> Customers => _customers ??= new GenericRepository<Customer>(_context);
        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IGenericRepository<ProductVariant> ProductVariants => _productVariants ??= new GenericRepository<ProductVariant>(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IGenericRepository<OrderDetail> OrderDetails => _orderDetails ??= new GenericRepository<OrderDetail>(_context);
        public IImportRepository ImportReceipts => _importReceipts ??= new ImportRepository(_context);
        public IGenericRepository<ImportDetail> ImportDetails => _importDetails ??= new GenericRepository<ImportDetail>(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
