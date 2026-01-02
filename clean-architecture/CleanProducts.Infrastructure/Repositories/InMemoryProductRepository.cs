using CleanProducts.Application.Interfaces;
using CleanProducts.Domain.Entities;

namespace CleanProducts.Infrastructure.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private static readonly List<Product> _products = [];

        public Task<List<Product>> GetAllAsync()
        { 
            return Task.FromResult(_products);
        }

        public Task AddAsync(Product product)
        {
            _products.Add(product);
            return Task.CompletedTask;
        }
    }
}
