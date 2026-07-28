using UserService.Models;

namespace UserService.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(long id);

        Task<User?> GetByEmailAsync(string email);

        Task<bool> ExistsAsync(string email);

        Task AddAsync(User user);

        Task UpdateAsync(User user);

        Task DeleteAsync(User user);
    }
}
