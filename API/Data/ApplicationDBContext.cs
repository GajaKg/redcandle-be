using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace API.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(
            DbContextOptions<ApplicationDBContext> options
        ) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Production> Productions { get; set; }
        public DbSet<Stock> Stocks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            BuildOrderProductRelation(modelBuilder);
            BuildOneCustomerManyOrdersRelation(modelBuilder);
            BuildOneProductOneStockRelation(modelBuilder);
            BuildOneProductManyProductionsRelation(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private static void BuildOrderProductRelation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Product)
                .WithMany(op => op.OrderProducts)
                .HasForeignKey(op => op.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Order)
                .WithMany(op => op.OrderProducts)
                .HasForeignKey(op => op.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private static void BuildOneCustomerManyOrdersRelation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        private static void BuildOneProductOneStockRelation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Product)
                .WithOne(p => p.Stock)
                .HasForeignKey<Stock>(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // This guarantees that a product cannot have multiple stock records
            // even under concurrent requests.
            modelBuilder.Entity<Stock>()
                .HasIndex(s => s.ProductId)
                .IsUnique();
        }

        private static void BuildOneProductManyProductionsRelation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Production>()
                .HasOne(p => p.Product)
                .WithMany(p => p.Productions)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}