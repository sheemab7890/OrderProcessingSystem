using ProductService.DTOs.Request;
using ProductService.DTOs.Response;

namespace ProductService.Interfaces.Services
{
    public interface IProductService
    {
        Task<List<ProductResponse>> GetAllAsync();

        Task<ProductResponse> GetByIdAsync(int id);

        Task CreateAsync(CreateProductRequest request);

        Task UpdateAsync(int id, UpdateProductRequest request);

        Task DeleteAsync(int id);
    }
}
