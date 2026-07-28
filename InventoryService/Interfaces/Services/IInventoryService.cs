using InventoryService.DTOs.Request;
using InventoryService.DTOs.Response;

namespace InventoryService.Interfaces.Services
{
    public interface IInventoryService
    {
        Task CreateAsync(CreateInventoryRequest request);

        Task AddStockAsync(AddStockRequest request);

        Task<InventoryResponse> GetByProductIdAsync(int productId);

        Task<ReserveStockResponse> ReserveStockAsync(ReserveStockRequest request);

        Task ReleaseStockAsync(ReleaseStockRequest request);
    }
}
