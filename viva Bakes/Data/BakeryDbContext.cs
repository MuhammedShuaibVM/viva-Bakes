using Microsoft.EntityFrameworkCore;
using viva_Bakes.Models;

namespace viva_Bakes.Data
{
    public class BakeryDbContext : DbContext
    {
        public BakeryDbContext(DbContextOptions<BakeryDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<AboutDetails> AboutDetails => Set<AboutDetails>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasKey(c => c.Id);
            modelBuilder.Entity<Product>().HasKey(p => p.Id);

            modelBuilder.Entity<AboutDetails>().HasKey(a => a.Id);
            modelBuilder.Entity<AboutDetails>().Property(a => a.Id).HasMaxLength(32);

            modelBuilder.Entity<Order>().HasKey(o => o.Id);
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>().HasKey(i => i.Id);
            modelBuilder.Entity<OrderItem>().Property(i => i.Id).ValueGeneratedOnAdd();
        }
    }
}
