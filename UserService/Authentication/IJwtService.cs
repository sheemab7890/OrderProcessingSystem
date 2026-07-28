using System.Security.Claims;
using UserService.Models;

namespace UserService.Authentication
{
    public interface IJwtService
    {
        string GenerateToken(User user);

        long GetUserId(ClaimsPrincipal principal);

        string GetEmail(ClaimsPrincipal principal);
    }
}
