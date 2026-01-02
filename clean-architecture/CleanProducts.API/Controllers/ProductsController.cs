using CleanProducts.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanProducts.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(ProductService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var products = await service.GetAllProducts();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, decimal price)
        {
            await service.CreateProduct(name, price);
            return CreatedAtAction(nameof(Get), null);
        }
    }
}
