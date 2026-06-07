using APBD_1.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Status> Statuses { get; set; } = null!;
        public DbSet<ProductOrder> ProductOrders { get; set; } = null!;


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>().HasKey(c => c.ID);
            modelBuilder.Entity<Order>().HasKey(o => o.ID);
            modelBuilder.Entity<Product>().HasKey(p => p.ID);
            modelBuilder.Entity<Status>().HasKey(s => s.ID);
            modelBuilder.Entity<ProductOrder>()
                .HasKey(po => new { po.ProductID, po.OrderID });
        }
    }
}
