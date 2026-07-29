namespace OrderService.DTOs.Request
{
    public class PlaceOrderRequest
    {
        public List<OrderItemRequest> Items { get; set; } = new();
    }

}
