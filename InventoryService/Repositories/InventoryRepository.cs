using InventoryService.Data;
using InventoryService.Interfaces.Repositories;
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Repositories
{
    public class InventoryRepository : IInventoryRepository

    {
        private readonly InventoryDbContext _context;

        public InventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Inventory inventory)
        {
            await _context.Inventories.AddAsync(inventory);
        }

        public async Task<Inventory?> GetByProductIdAsync(int productId)
        {
            return await _context.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(Inventory inventory)
        {
            _context.Inventories.Update(inventory);
        }

        public async Task<int> ReserveStockAtomicAsync(int productId, int quantity)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync($@"
        UPDATE Inventories
        SET
            AvailableStock = AvailableStock - {quantity},
            ReservedStock = ReservedStock + {quantity},
            LastUpdated = {DateTime.UtcNow}
        WHERE ProductId = {productId}
        AND AvailableStock >= {quantity}");
        }
    }
}
