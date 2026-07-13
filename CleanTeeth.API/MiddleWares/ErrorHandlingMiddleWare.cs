using CleanTeeth.Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace CleanTeeth.API.MiddleWares
{
    public class ErrorHandlingMiddleWare(RequestDelegate next)
    {
        private readonly RequestDelegate next = next;

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleException(httpContext, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception exception)
        {
            (HttpStatusCode statusCode, string result) = exception switch
            {
                CustomValidationException customValidationException =>
                  (HttpStatusCode.BadRequest, JsonSerializer.Serialize(customValidationException.ValidationErrors)),
                BusinessException businessException =>
                  (HttpStatusCode.BadRequest, JsonSerializer.Serialize(new { businessException.Message })),
                NotFoundException _ =>
                  (HttpStatusCode.NotFound, JsonSerializer.Serialize(new { Message = "Resource not found" })),
                ValidationException validationException =>
                 (HttpStatusCode.BadRequest, JsonSerializer.Serialize(new { validationException.Errors })),
                _ =>
                  (HttpStatusCode.InternalServerError, JsonSerializer.Serialize(new { Message = "Internal server error" })),

            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            await context.Response.WriteAsync(result);
        }
    }
}
