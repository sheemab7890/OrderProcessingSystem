namespace InventoryService.DTOs.Request
{
    public class AddStockRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
