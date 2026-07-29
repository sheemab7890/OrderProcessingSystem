using InventoryService.Models;

namespace InventoryService.Interfaces.Repositories
{
    public interface IInventoryRepository
    {
        Task<Inventory?> GetByProductIdAsync(int productId);

        Task AddAsync(Inventory inventory);

        void Update(Inventory inventory);

        Task SaveChangesAsync();

        // Atomic stock reservation
        Task<int> ReserveStockAtomicAsync(
            int productId,
            int quantity);
    }
}
