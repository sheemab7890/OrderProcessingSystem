using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Models;

namespace UserService.Authentication.Impl
{
    public class JwtService : IJwtService
    {
            // Read JWT settings from appsettings.json
            private readonly IConfiguration _configuration;

            public JwtService(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public string GenerateToken(User user)
            {
                // Convert secret key to bytes
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

                // Basic user information stored inside JWT
                var claims = new List<Claim>
        {
          //new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
         // new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),   // User Id
            new(ClaimTypes.Email, user.Email),         // Email
            new(ClaimTypes.Name, user.Name),           // Name
            new(ClaimTypes.Role, user.Role)            // Role
        };

                // Create JWT token
                var token = new JwtSecurityToken(

                    issuer: _configuration["Jwt:Issuer"],      // Who created the token

                    audience: _configuration["Jwt:Audience"],  // Who can use the token

                    claims: claims,                            // User data

                    expires: DateTime.UtcNow.AddMinutes(
                        Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"])), // Expiry time

                    signingCredentials:
                        new SigningCredentials(
                            new SymmetricSecurityKey(key),      // Secret key
                            SecurityAlgorithms.HmacSha256)      // Signing algorithm
                );

                // Convert JWT object to string
                return new JwtSecurityTokenHandler().WriteToken(token);
            }

            // Get logged-in user's Id from JWT
            public long GetUserId(ClaimsPrincipal principal)
            {

            var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(id))
                    throw new UnauthorizedAccessException("User ID claim not found.");

                return long.Parse(id);
            }


            // Get logged-in user's Email from JWT
            public string GetEmail(ClaimsPrincipal principal)
            {
            return principal.FindFirstValue(ClaimTypes.Email)
              ?? throw new UnauthorizedAccessException("Email claim not found.");
        }
     }
}

