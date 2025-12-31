using AlSohba.Application.Common;
using AlSohba.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace AlSohba.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppException ex)
            {
                await WriteError(context, ex.StatusCode, ex.Message, ex.Errors);
            }
            catch (Exception)
            {
                await WriteError(context, (int)HttpStatusCode.InternalServerError, "Server error");
            }
        }

        private static async Task WriteError(HttpContext context, int statusCode, string message, List<string>? errors = null)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = BaseResponse<object>.Fail(message, errors);
            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
