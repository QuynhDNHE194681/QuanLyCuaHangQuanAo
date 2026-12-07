using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// DbContext trung tâm của ứng dụng - đại diện Unit of Work mức EF Core.
    /// Toàn bộ mapping Entity <-> Bảng CSDL SQL Server được cấu hình tại đây (Fluent API)
    /// thay vì Data Annotation để tách biệt Entity thuần khỏi chi tiết hạ tầng (SOLID - SRP).
    /// </summary>
    public class ClothingStoreContext : DbContext
    {
        public ClothingStoreContext(DbContextOptions<ClothingStoreContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<ImportReceipt> ImportReceipts => Set<ImportReceipt>();
        public DbSet<ImportDetail> ImportDetails => Set<ImportDetail>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- Users ----------
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasKey(x => x.UserId);
                e.Property(x => x.Username).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Username).IsUnique();
                e.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Role).HasMaxLength(20);
            });

            // ---------- Categories ----------
            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("Categories");
                e.HasKey(x => x.CategoryId);
                e.Property(x => x.CategoryName).HasMaxLength(100).IsRequired();
            });

            // ---------- Suppliers ----------
            modelBuilder.Entity<Supplier>(e =>
            {
                e.ToTable("Suppliers");
                e.HasKey(x => x.SupplierId);
                e.Property(x => x.SupplierName).HasMaxLength(150).IsRequired();
            });

            // ---------- Customers ----------
            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("Customers");
                e.HasKey(x => x.CustomerId);
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            });

            // ---------- Products ----------
            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("Products");
                e.HasKey(x => x.ProductId);
                e.Property(x => x.ProductCode).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.ProductCode).IsUnique();
                e.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
                e.Property(x => x.ImportPrice).HasColumnType("decimal(18,0)");
                e.Property(x => x.SalePrice).HasColumnType("decimal(18,0)");

                e.HasOne(x => x.Category)
                 .WithMany(c => c.Products)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Supplier)
                 .WithMany(s => s.Products)
                 .HasForeignKey(x => x.SupplierId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- ProductVariants ----------
            modelBuilder.Entity<ProductVariant>(e =>
            {
                e.ToTable("ProductVariants");
                e.HasKey(x => x.VariantId);
                e.Property(x => x.Size).HasMaxLength(10).IsRequired();
                e.Property(x => x.Color).HasMaxLength(30).IsRequired();
                e.HasIndex(x => new { x.ProductId, x.Size, x.Color }).IsUnique();

                e.HasOne(x => x.Product)
                 .WithMany(p => p.Variants)
                 .HasForeignKey(x => x.ProductId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- ImportReceipts ----------
            modelBuilder.Entity<ImportReceipt>(e =>
            {
                e.ToTable("ImportReceipts");
                e.HasKey(x => x.ImportId);
                e.Property(x => x.TotalAmount).HasColumnType("decimal(18,0)");

                e.HasOne(x => x.Supplier)
                 .WithMany(s => s.ImportReceipts)
                 .HasForeignKey(x => x.SupplierId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.User)
                 .WithMany(u => u.ImportReceipts)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- ImportDetails ----------
            modelBuilder.Entity<ImportDetail>(e =>
            {
                e.ToTable("ImportDetails");
                e.HasKey(x => x.ImportDetailId);
                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,0)");

                e.HasOne(x => x.ImportReceipt)
                 .WithMany(r => r.ImportDetails)
                 .HasForeignKey(x => x.ImportId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Variant)
                 .WithMany(v => v.ImportDetails)
                 .HasForeignKey(x => x.VariantId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Orders ----------
            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.OrderId);
                e.Property(x => x.TotalAmount).HasColumnType("decimal(18,0)");
                e.Property(x => x.DiscountAmount).HasColumnType("decimal(18,0)");
                e.Property(x => x.Status).HasMaxLength(20);

                e.HasOne(x => x.Customer)
                 .WithMany(c => c.Orders)
                 .HasForeignKey(x => x.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.User)
                 .WithMany(u => u.Orders)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- OrderDetails ----------
            modelBuilder.Entity<OrderDetail>(e =>
            {
                e.ToTable("OrderDetails");
                e.HasKey(x => x.OrderDetailId);
                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,0)");

                e.HasOne(x => x.Order)
                 .WithMany(o => o.OrderDetails)
                 .HasForeignKey(x => x.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Variant)
                 .WithMany(v => v.OrderDetails)
                 .HasForeignKey(x => x.VariantId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }

    /// <summary>
    /// Factory tiện dụng để tạo DbContext bằng connection string cấu hình sẵn.
    /// Dùng cho các nơi không tiêm DI trực tiếp (ví dụ design-time migrations).
    /// </summary>
    public class ClothingStoreContextFactory
    {
        public static ClothingStoreContext Create(string connectionString)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ClothingStoreContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new ClothingStoreContext(optionsBuilder.Options);
        }
    }
}
