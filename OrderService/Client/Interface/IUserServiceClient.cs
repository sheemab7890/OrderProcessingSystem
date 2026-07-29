using Shared.Contracts.DTOs;

namespace OrderService.Client.Interface
{

    public interface IUserServiceClient
    {
        Task<UserDto> GetUserAsync(int userId);
    }
}
