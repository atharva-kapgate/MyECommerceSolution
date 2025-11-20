using Microsoft.AspNetCore.Mvc;
using ECommerce.Products.DTOs;
using ECommerce.Products.Models;
using ECommerce.Products.Services;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Products.Controllers
{
    [ApiController]
    [Route("products")]
    [Authorize]

    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService) => _productService = productService;

        // CREATE
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(ProductCreateDto dto)
        {
            var product = await _productService.CreateProduct(dto);
            return Ok(product);
        }

        // READ ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _productService.GetProduct(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> UpdateProduct(int id, ProductUpdateDto dto)
        {
            var product = await _productService.UpdateProduct(id, dto);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var success = await _productService.DeleteProduct(id);
            if (!success) return NotFound();
            return Ok("Product deleted");
        }
    }
}
