using Microsoft.EntityFrameworkCore;

namespace ShopBags.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tables
        public DbSet<Product> Products => Set<Product>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // --- AppUser: unique Username & Email
            b.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();
            b.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();

            // --- Product
            b.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // --- Order (có thể gắn với User, nullable)
            b.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // --- OrderItem
            b.Entity<OrderItem>()
                .HasOne(i => i.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<OrderItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<OrderItem>()
                .Property(i => i.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
