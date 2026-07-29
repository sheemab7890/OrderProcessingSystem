using OrderService.Client.Interface;
using Shared.Common.Exceptions;
using Shared.Contracts.DTOs;
using Shared.Contracts.Service;

namespace OrderService.Client
{
    public class UserServiceClient : IUserServiceClient
    {
        private readonly HttpClient _httpClient;

        public UserServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserDto> GetUserAsync(int userId)
        {
            var response = await _httpClient.GetFromJsonAsync<ServiceResponse<UserDto>>
            (
                $"api/users/{userId}"
            );

            if (response == null || !response.Success || response.Data == null)
                throw new BadRequestException("Unable to fetch user.");

            return response.Data;
        }
    }
}
