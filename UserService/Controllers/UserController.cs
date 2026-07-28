using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Common;
using UserService.Authentication;
using UserService.DTOs.Request;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {

        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;

        public UserController(IAuthService authService, IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            return Ok(ApiResponse<object>.SuccessResponse(result, "User Registered Successfully."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Login Successful."));
        }


        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            // To access the current request
            //var user = HttpContext.User;  if we want the user in controller 

           // var id = User.FindFirstValue(ClaimTypes.NameIdentifier); 

            // Read User Id from JWT
            long id = _jwtService.GetUserId(User);

            var profile = await _authService.GetCurrentUserAsync(id);

            return Ok(ApiResponse<object>.SuccessResponse(profile, ""));
        }
    }
}
