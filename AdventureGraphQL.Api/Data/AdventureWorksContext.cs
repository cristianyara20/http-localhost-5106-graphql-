using AdventureGraphQL.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureGraphQL.Api.Data
{
    /// <summary>
    /// Contexto EF Core generado para AdventureWorks (Database-First).
    /// Contiene únicamente las tablas seleccionadas en la guía.
    /// </summary>
    public class AdventureWorksContext : DbContext
    {
        public AdventureWorksContext(DbContextOptions<AdventureWorksContext> options)
            : base(options) { }

        // ── Production ──────────────────────────────────────────
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductCategory> ProductCategories { get; set; } = null!;
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; } = null!;

        // ── Sales ───────────────────────────────────────────────
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; } = null!;
        public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── Esquemas de tabla ───────────────────────────────
            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("Product", "Production");
                e.HasKey(p => p.ProductId);
            });

            modelBuilder.Entity<ProductCategory>(e =>
            {
                e.ToTable("ProductCategory", "Production");
                e.HasKey(c => c.ProductCategoryID);
            });

            modelBuilder.Entity<ProductSubcategory>(e =>
            {
                e.ToTable("ProductSubcategory", "Production");
                e.HasKey(s => s.ProductSubcategoryID);
                e.HasOne(s => s.ProductCategory)
                 .WithMany(c => c.ProductSubcategories)
                 .HasForeignKey(s => s.ProductCategoryID);
            });

            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("Customer", "Sales");
                e.HasKey(c => c.CustomerID);
            });

            modelBuilder.Entity<SalesOrderHeader>(e =>
            {
                e.ToTable("SalesOrderHeader", "Sales");
                e.HasKey(o => o.SalesOrderID);
                e.HasOne(o => o.Customer)
                 .WithMany(c => c.SalesOrderHeaders)
                 .HasForeignKey(o => o.CustomerID);
            });

            modelBuilder.Entity<SalesOrderDetail>(e =>
            {
                e.ToTable("SalesOrderDetail", "Sales");
                e.HasKey(d => new { d.SalesOrderID, d.SalesOrderDetailID });
                e.HasOne(d => d.SalesOrderHeader)
                 .WithMany(o => o.SalesOrderDetails)
                 .HasForeignKey(d => d.SalesOrderID);
                e.HasOne(d => d.Product)
                 .WithMany(p => p.SalesOrderDetails)
                 .HasForeignKey(d => d.ProductID);
            });
        }
    }
}
