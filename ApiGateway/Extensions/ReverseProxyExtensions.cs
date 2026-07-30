using ApiGateway.Middleware;

namespace ApiGateway.Extensions
{
    public static class ReverseProxyExtensions
    {
        public static IApplicationBuilder UseUserHeaders(
            this IApplicationBuilder app)
        {
            return app.UseMiddleware<UserHeaderMiddleware>();
        }
    }
}
