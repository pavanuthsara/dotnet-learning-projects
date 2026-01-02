using CleanProducts.Application.Interfaces;
using CleanProducts.Domain.Entities;

namespace CleanProducts.Application.Services
{
    public class ProductService(IProductRepository repository)
    {
        public async Task<List<Product>> GetAllProducts()
        {
            return await repository.GetAllAsync();
        }

        public async Task CreateProduct(string name, decimal price)
        {
            var product = new Product { Name = name, Price = price };
            await repository.AddAsync(product);
        }
    }
}
