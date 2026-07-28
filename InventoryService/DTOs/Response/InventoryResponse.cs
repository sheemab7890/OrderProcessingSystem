namespace InventoryService.DTOs.Response
{
    public class InventoryResponse
    {
        public int ProductId { get; set; }

        public int AvailableStock { get; set; }

        public int ReservedStock { get; set; }
    }
}
