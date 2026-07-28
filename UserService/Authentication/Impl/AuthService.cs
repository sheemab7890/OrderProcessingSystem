using Shared.Common.Exceptions;
using UserService.DTOs.Request;
using UserService.DTOs.Response;
using UserService.Interfaces.Repository;
using UserService.Models;

namespace UserService.Authentication.Impl
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        private readonly IPasswordService _passwordService;

        private readonly IJwtService _jwtService;

        public AuthService(

            IUserRepository userRepository,

            IPasswordService passwordService,

            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<ProfileResponse> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.ExistsAsync(request.Email))
                throw new BadRequestException("Email already exists."); // Check if the user exist already 

            var newUser = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = _passwordService.HashPassword(request.Password),
                Role = "Customer"
            };  // Create new User 

           await _userRepository.AddAsync(newUser);  // Saves in DB

            return new ProfileResponse
            {
                Id = newUser.Id,
                Name = newUser.Name,
                Email = newUser.Email,
                Role = newUser.Role

            };  // Return response 
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email); // Get the current user 

            if (user == null)
                throw new UnauthorizedException("Invalid email or password.");

            var valid = _passwordService.VerifyPassword(request.Password, user.PasswordHash); // Check if the password is correct or not

            if (!valid)
                throw new UnauthorizedException("Invalid email or password.");

            var token = _jwtService.GenerateToken(user);  // Generate token

            return new LoginResponse
            {
                Token = token,

                Expiration = DateTime.UtcNow.AddHours(1),
            };


        }
        public async Task<ProfileResponse> GetCurrentUserAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("User not found.");

            return new ProfileResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

    }
}
