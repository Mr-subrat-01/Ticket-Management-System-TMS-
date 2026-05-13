using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System.Net;
using System.Threading.Tasks;

namespace TMS.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {

            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                var isAjax = httpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
                if (isAjax)
                {
                    await HandleExceptionAsync(httpContext, ex);
                }
                else
                {
                    throw;
                }
            }
        }
        private static async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {

            httpContext.Response.ContentType = "application/json";
            var statusCode = StatusCodes.Status500InternalServerError;
            string message = "Something went wrong. Please try again later.";

            if (ex is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2601:
                    case 2627:// Duplicate unique constraint
                        statusCode = StatusCodes.Status400BadRequest;
                        message = "A record with this name already exists.";
                        break;
                    case 547: // Foreign key violation
                        statusCode = StatusCodes.Status400BadRequest;
                        message = "Cannot delete this record because it is referenced by another record.";
                        break;
                    default:
                        statusCode = StatusCodes.Status500InternalServerError;
                        message = "Something went wrong. Please try again later.";
                        break;
                }
            }
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsJsonAsync(new { success = false, message });
        }
    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
