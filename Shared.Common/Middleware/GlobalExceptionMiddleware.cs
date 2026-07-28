using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Common.Exceptions;
using Shared.Contracts.Common;
using System.Net;
using System.Text.Json;

namespace Shared.Common.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception occurred while processing {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            ApiResponse<object> response;

            switch (ex)
            {
                case ValidationException validationException:

                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                    response = ApiResponse<object>.FailureResponse(
                        validationException.Message,
                        validationException.Errors);

                    break;

                case NotFoundException:

                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;

                    response = ApiResponse<object>.FailureResponse(ex.Message);

                    break;

                case UnauthorizedException:

                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

                    response = ApiResponse<object>.FailureResponse(ex.Message);

                    break;

                case BadRequestException:

                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                    response = ApiResponse<object>.FailureResponse(ex.Message);

                    break;

                default:

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    response = ApiResponse<object>.FailureResponse(
                        "An unexpected error occurred.");

                    break;
            }

            // Configure JSON serialization settings.
            var options = new JsonSerializerOptions
            {
                // Convert C# property names (Success, Message) to camelCase (success, message).
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Convert the ApiResponse object into a JSON string.
            var json = JsonSerializer.Serialize(response, options);

            // Send the JSON response to the client.
            await context.Response.WriteAsync(json);
        }
    }
}
