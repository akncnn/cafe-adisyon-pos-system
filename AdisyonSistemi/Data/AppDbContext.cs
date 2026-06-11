using AdisyonSistemi.Entities; // Entity'leri görmek için
using Microsoft.EntityFrameworkCore; // EF Core için

namespace AdisyonSistemi.Data
{
    // DbContext sınıfından miras alıyoruz
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Veritabanındaki tablolarımız
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
    }
}