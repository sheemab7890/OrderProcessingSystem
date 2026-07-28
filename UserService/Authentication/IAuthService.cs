using UserService.DTOs.Request;
using UserService.DTOs.Response;

namespace UserService.Authentication
{
    public interface IAuthService
    {
        Task<ProfileResponse> RegisterAsync(RegisterRequest request);

        Task<LoginResponse> LoginAsync(LoginRequest request);

        Task<ProfileResponse> GetCurrentUserAsync(long id);
    }
}
