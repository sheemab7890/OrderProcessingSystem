using MassTransit;
using OrderService.Client.Interface;
using OrderService.DTOs.Request;
using OrderService.DTOs.Response;
using OrderService.Interfaces.Repositories;
using OrderService.Interfaces.Services;
using OrderService.Models;
using Shared.Common.Exceptions;
using Shared.Contracts.DTOs;
using Shared.Contracts.Events;

namespace OrderService.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IUserServiceClient _userClient;
        private readonly IProductServiceClient _productClient;
        private readonly IInventoryServiceClient _inventoryClient;
        private readonly IPublishEndpoint _publishEndpoint;

        public OrderService(
            IOrderRepository repository,
            IUserServiceClient userClient,
            IProductServiceClient productClient,
            IInventoryServiceClient inventoryClient,
            IPublishEndpoint publishEndpoint)
        {
            _repository = repository;
            _userClient = userClient;
            _productClient = productClient;
            _inventoryClient = inventoryClient;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<OrderResponse> PlaceOrderAsync(
           int userId,
           PlaceOrderRequest request)
        {
            // Stores all successfully reserved items.
            // Used to release stock if anything fails later.
            var reservedItems = new List<ReserveStockRequest>();

            try
            {
                // Get user details from User Service.
                var user = await _userClient.GetUserAsync(userId);

                // Create a new order.
                var order = new Order
                {
                    UserId = userId
                };

                decimal total = 0;

                // Used while publishing OrderCreatedEvent.
                var orderedItems = new List<OrderedItemEvent>();

                // Process each item in the order.
                foreach (var item in request.Items)
                {
                    // Get product details from Product Service.
                    var product =
                        await _productClient.GetProductAsync(item.ProductId);

                    // Reserve stock in Inventory Service.
                    var reserve =
                        await _inventoryClient.ReserveStockAsync(
                            new ReserveStockRequest
                            {
                                ProductId = item.ProductId,
                                Quantity = item.Quantity
                            });

                    // Stop if stock reservation fails.
                    if (!reserve.Success)
                        throw new BadRequestException(reserve.Message);

                    // Save reserved item so it can be released if needed.
                    reservedItems.Add(new ReserveStockRequest
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    });

                    // Add item to the order.
                    order.Items.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });

                    // Add item for OrderCreatedEvent.
                    orderedItems.Add(new OrderedItemEvent(
                        product.Id,
                        product.Name,
                        item.Quantity,
                        product.Price));

                    // Calculate total order amount.
                    total += product.Price * item.Quantity;
                }

                // Set the final order amount.
                order.TotalAmount = total;

                // Save order in the database.
                await _repository.AddAsync(order);
                await _repository.SaveChangesAsync();

                // Publish event so other services can process the order.
                await _publishEndpoint.Publish(
                    new OrderCreatedEvent(
                        order.Id,
                        user.Id,
                        user.Name,
                        user.Email,
                        order.TotalAmount,
                        orderedItems,
                        order.CreatedAt));

                // Return order details to the client.
                return new OrderResponse
                {
                    OrderId = order.Id,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    Items = order.Items.Select(x => new OrderItemResponse
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice
                    }).ToList()
                };
            }
            catch
            {
                // Something failed after reserving stock.
                // Release all previously reserved items.
                foreach (var item in reservedItems)
                {
                    await _inventoryClient.ReleaseStockAsync(
                        new ReleaseStockRequest
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity
                        });
                }

                // Rethrow the original exception.
                throw;
            }
        }

        public async Task<List<OrderResponse>> GetMyOrdersAsync(int userId)
        {
            var orders = await _repository.GetByUserIdAsync(userId);

            return orders.Select(order => new OrderResponse
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(item => new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            }).ToList();
        }
    }
}
