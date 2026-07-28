using ProductService.Models;

namespace ProductService.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task AddAsync(Product product);

        Task Update(Product product);

        Task Delete(Product product);
    }
}
