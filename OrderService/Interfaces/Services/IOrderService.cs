using OrderService.DTOs.Request;
using OrderService.DTOs.Response;

namespace OrderService.Interfaces.Services
{
    public interface IOrderService
    {
        Task<OrderResponse> PlaceOrderAsync(
            int userId,
            PlaceOrderRequest request);

        Task<List<OrderResponse>> GetMyOrdersAsync(int userId);
    }
}
