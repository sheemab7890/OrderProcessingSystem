using Microsoft.AspNetCore.Builder;
using Shared.Common.Middleware;

namespace Shared.Common.Extensions
{
    public static class MiddlewareExtension
    {
        // Register the GlobalExceptionMiddleware in the request pipeline.
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
        {
            // Add the custom exception middleware.
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // Return the app instance to allow method chaining.
            return app;
        }
    }
}
