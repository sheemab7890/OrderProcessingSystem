using Shared.Contracts.DTOs;

namespace OrderService.Client.Interface
{
    public interface IInventoryServiceClient
    {
        Task<ReserveStockResponse> ReserveStockAsync(ReserveStockRequest request);

        Task ReleaseStockAsync(ReleaseStockRequest request);
    }
}
