using InventoryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Data
{

    // AppDbContext represents the database session
    // It manages database connections and entity mapping

    public class AppDbContext : DbContext
    {
        // Constructor receives database options from Program.cs
        // Options include connection string and provider (SQL Server)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // Represents AdminUsers table in database
        public DbSet<AdminUser> AdminUsers { get; set; }

        // Represents Products table in database
        public DbSet<Product> Products { get; set; }

        // Represents Purchases (Purchase header) table
        public DbSet<Purchase> Purchases { get; set; }

        // Represents PurchaseDetails (Purchase items) table
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
    }
}
