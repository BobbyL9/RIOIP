using Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class RetailContext : DbContext
    {
        public RetailContext(DbContextOptions<RetailContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Store> Stores { get; set; } = null!;
        public DbSet<Inventory> Inventories { get; set; } = null!;
        public DbSet<RestockRequest> RestockRequests { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inventory>()
                .HasIndex(i => new { i.StoreId, i.ProductId })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}