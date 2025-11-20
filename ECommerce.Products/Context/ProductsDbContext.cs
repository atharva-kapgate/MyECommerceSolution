using ECommerce.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Products.Context
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions<ProductsDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
