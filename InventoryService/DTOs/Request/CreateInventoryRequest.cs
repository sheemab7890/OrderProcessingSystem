namespace InventoryService.DTOs.Request
{
    public class CreateInventoryRequest
    {
        public int ProductId { get; set; }

        public int Stock { get; set; }
    }
}
