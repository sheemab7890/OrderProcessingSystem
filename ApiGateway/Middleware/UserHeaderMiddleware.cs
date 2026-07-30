using System.Security.Claims;

namespace ApiGateway.Middleware
{
    public class UserHeaderMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserHeaderMiddleware> _logger;

        public UserHeaderMiddleware(
            RequestDelegate next,
            ILogger<UserHeaderMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                if (context.User.Identity?.IsAuthenticated == true)
                {
                    _logger.LogInformation("Authenticated request received.");

                    var userId = context.User
                        .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    var role = context.User
                        .FindFirst(ClaimTypes.Role)?.Value;

                    if (!string.IsNullOrWhiteSpace(userId))
                    {
                        context.Request.Headers["X-User-Id"] = userId;

                        _logger.LogInformation(
                            "Added X-User-Id header: {UserId}",
                            userId);
                    }

                    if (!string.IsNullOrWhiteSpace(role))
                    {
                        context.Request.Headers["X-Role"] = role;

                        _logger.LogInformation(
                            "Added X-Role header: {Role}",
                            role);
                    }
                }
                else
                {
                    _logger.LogInformation("Anonymous request received.");
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while processing UserHeaderMiddleware.");

                throw;
            }
        }
    }
}
