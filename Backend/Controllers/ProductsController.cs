using Microsoft.AspNetCore.Mvc;
using ecommerce_backend.Data;

namespace ecommerce_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts(string? search, string? category, decimal? minPrice, decimal? maxPrice)
        {
            var products = MockData.Products.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(category))
                products = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

            if (minPrice.HasValue)
                products = products.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                products = products.Where(p => p.Price <= maxPrice.Value);

            return Ok(new { products = products.ToList() });
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet("{id}/related")]
        public IActionResult GetRelated(int id)
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var related = MockData.Products
                .Where(p => p.Category == product.Category && p.Id != id)
                .Take(4)
                .ToList();

            return Ok(related);
        }
    }
}
