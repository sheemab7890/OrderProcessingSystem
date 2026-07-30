using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs.Request;
using OrderService.DTOs.Response;
using OrderService.Interfaces.Services;
using Shared.Common.Services;
using Shared.Contracts.Common;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly ICurrentUserService _currentUser;

        public OrdersController(IOrderService service, ICurrentUserService currentUser)
        {
            _service = service;
            _currentUser = currentUser;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(
            PlaceOrderRequest request)
        {
            var userId = _currentUser.UserId;

            var result =
                await _service.PlaceOrderAsync(userId, request);

            return Ok(
                ApiResponse<OrderResponse>.SuccessResponse(
                    result,
                    "Order placed successfully."));
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = _currentUser.UserId;

            var result =
                await _service.GetMyOrdersAsync(userId);

            return Ok(
                ApiResponse<List<OrderResponse>>
                    .SuccessResponse(
                        result,
                        "Orders fetched successfully."));
        }
    }
}
