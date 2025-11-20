using ECommerce.Products.Context;
using ECommerce.Products.DTOs;
using ECommerce.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Products.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductsDbContext _context;
        public ProductService(ProductsDbContext context) => _context = context;

        public async Task<Product> CreateProduct(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<IEnumerable<Product>> GetProducts() =>
            await _context.Products.ToListAsync();

        public async Task<Product?> GetProduct(int id) =>
            await _context.Products.FindAsync(id);

        public async Task<Product?> UpdateProduct(int id, ProductUpdateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
