using ECommerce.Products.DTOs;
using ECommerce.Products.Models;

namespace ECommerce.Products.Services
{
    public interface IProductService
    {
        Task<Product> CreateProduct(ProductCreateDto dto);
        Task<IEnumerable<Product>> GetProducts();
        Task<Product?> GetProduct(int id);
        Task<Product?> UpdateProduct(int id, ProductUpdateDto dto);
        Task<bool> DeleteProduct(int id);
    }
}
