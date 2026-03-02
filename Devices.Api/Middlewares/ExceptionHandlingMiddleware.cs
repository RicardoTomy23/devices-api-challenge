using Devices.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace Devices.Api.Middlewares
{
    // Global middleware to catch and handle exceptions across the request pipeline
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next; // Next middleware/controller in the pipeline
        }

        // Intercepts incoming requests and handles specific exceptions
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Forward request down the pipeline
            }
            catch (DomainException ex)
            {
                // Domain-specific errors: return 400 Bad Request
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (ConflictException ex)
            {
                // Business conflicts: return 409 Conflict
                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (KeyNotFoundException ex)
            {
                // Resource not found: return 404 Not Found
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (Exception)
            {
                // Unexpected errors: return 500 Internal Server Error
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = "An unexpected error occurred." });
                await context.Response.WriteAsync(response);
            }
        }
    }
}
