using CleanProducts.Domain.Entities;

namespace CleanProducts.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task AddAsync(Product product);
    }
}
