namespace InventoryService.Models
{
    public class Inventory
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int AvailableStock { get; set; }

        public int ReservedStock { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
