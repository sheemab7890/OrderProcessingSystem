using OrderService.Models;

namespace OrderService.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);

        Task<Order?> GetByIdAsync(int id);

        Task<List<Order>> GetByUserIdAsync(int userId);

        Task SaveChangesAsync();
    }
}
