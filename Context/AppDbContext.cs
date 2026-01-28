using Faskart.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Faskart.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Shop> Shops { get; set; }

        public DbSet<ProductShop> ProductsShops { get; set; }
    }
}
