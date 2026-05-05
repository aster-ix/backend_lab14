using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace backend_lab14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> Products = new()
        {
            new Product(1, "Product 1", 76000, "Electronics"),
            new Product(2, "Product 2", 12, "Electronics"),
            new Product(3, "Product 3", 9393, "Furniture"),
            new Product(4, "Product 4", 723, "Furniture"),
        };

        // GET /api/products
        // open policy
        [HttpGet]
        [EnableCors("OpenPolicy")]
        public IActionResult GetAll()
        {
            return Ok(Products);
        }

        // GET /api/products/{id}
        // strict policy
        [HttpGet("{id}")]
        [EnableCors("StrictPolicy")]
        public IActionResult GetById(int id) {
            var product = Products.FirstOrDefault(p => p.Id == id);

            if (product == null) {
                return NotFound(new { message = "товар не найден" });
            }

            return Ok(product);
        }

        // POST /api/products
        // отключенный cors
        [HttpPost]
        [DisableCors]
        public IActionResult Create([FromBody] Product product) {
            var newProduct = product with { Id = Products.Count + 1 };
            
            Products.Add(newProduct);

            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);

        }

    }
}

public record Product(int Id, string Name, decimal Price, string Category);
