namespace InventoryService.DTOs.Request
{
    public class ReleaseStockRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
