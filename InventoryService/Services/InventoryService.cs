using InventoryService.DTOs.Request;
using InventoryService.DTOs.Response;
using InventoryService.Interfaces.Repositories;
using InventoryService.Interfaces.Services;
using InventoryService.Models;
using Shared.Common.Exceptions;

namespace InventoryService.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(CreateInventoryRequest request)
        {
            var inventory = await _repository.GetByProductIdAsync(request.ProductId);

            if (inventory != null)
                throw new BadRequestException("Inventory already exists.");

            inventory = new Inventory
            {
                ProductId = request.ProductId,
                AvailableStock = request.Stock,
                ReservedStock = 0
            };

            await _repository.AddAsync(inventory);

            await _repository.SaveChangesAsync();
        }

        public async Task AddStockAsync(AddStockRequest request)
        {
            var inventory = await _repository.GetByProductIdAsync(request.ProductId);

            if (inventory == null)
                throw new NotFoundException("Inventory not found.");

            inventory.AvailableStock += request.Quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            _repository.Update(inventory);

            await _repository.SaveChangesAsync();
        }

        public async Task<InventoryResponse> GetByProductIdAsync(int productId)
        {
            var inventory = await _repository.GetByProductIdAsync(productId);

            if (inventory == null)
                throw new NotFoundException("Inventory not found.");

            return new InventoryResponse
            {
                ProductId = inventory.ProductId,
                AvailableStock = inventory.AvailableStock,
                ReservedStock = inventory.ReservedStock
            };
        }

        public async Task<ReserveStockResponse> ReserveStockAsync(ReserveStockRequest request)
        {
            var inventory = await _repository.GetByProductIdAsync(request.ProductId);

            if (inventory == null)
                throw new NotFoundException("Inventory not found.");

            if (inventory.AvailableStock < request.Quantity)
            {
                return new ReserveStockResponse
                {
                    Success = false,
                    Message = "Insufficient stock.",
                    AvailableStock = inventory.AvailableStock
                };
            }

            inventory.AvailableStock -= request.Quantity;
            inventory.ReservedStock += request.Quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            _repository.Update(inventory);

            await _repository.SaveChangesAsync();

            return new ReserveStockResponse
            {
                Success = true,
                Message = "Stock reserved successfully.",
                AvailableStock = inventory.AvailableStock
            };
        }

        public async Task ReleaseStockAsync(ReleaseStockRequest request)
        {
            var inventory = await _repository.GetByProductIdAsync(request.ProductId);

            if (inventory == null)
                throw new NotFoundException("Inventory not found.");

            inventory.ReservedStock -= request.Quantity;
            inventory.AvailableStock += request.Quantity;
            inventory.LastUpdated = DateTime.UtcNow;

            _repository.Update(inventory);

            await _repository.SaveChangesAsync();
        }
    }
}
