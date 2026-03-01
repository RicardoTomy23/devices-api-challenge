using Devices.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace Devices.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // chama próximo middleware / controller
            }
            catch (DomainException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest; // 400
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (ConflictException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Conflict; // 409
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (KeyNotFoundException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound; // 404
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await context.Response.WriteAsync(response);
            }
            catch (Exception)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500
                context.Response.ContentType = "application/json";

                var response = JsonSerializer.Serialize(new { message = "An unexpected error occurred." });
                await context.Response.WriteAsync(response);
            }
        }
    }
}
