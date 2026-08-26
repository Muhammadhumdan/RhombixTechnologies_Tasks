using Microsoft.EntityFrameworkCore;      // gives us access to "DbContext" and "DbSet"
using RhombixInventoryApp.Models;          // gives us access to our Category, Product, etc. classes

namespace RhombixInventoryApp.Data
{
    // ": DbContext" means: this class INHERITS from EF Core's built-in DbContext class.
    // That's what gives it all the database powers (saving, querying, etc.)
    public class AppDbContext : DbContext
    {
        // This constructor just passes configuration (like connection string) up to the base DbContext class.
        // You don't call this yourself — ASP.NET Core calls it automatically when the app starts.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Each line below tells EF Core: "create a table for this model."
        // DbSet<Category> Categories  →  becomes a table named "Categories" in SQL Server
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Sale> Sales { get; set; }
    }
}
