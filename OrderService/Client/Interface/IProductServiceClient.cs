using Shared.Contracts.DTOs;

namespace OrderService.Client.Interface
{
    public interface IProductServiceClient
    {
        Task<ProductDto> GetProductAsync(int productId);
    }
}
