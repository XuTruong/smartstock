using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using SmartStockWebAPI.Common.Exceptions;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.Common.Constants;

namespace SmartStockWebAPI.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception has occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            int statusCode = 500;
            string message = SystemMessages.INTERNAL_ERROR;
            object errors = null;

            if (exception is BaseCustomException customException)
            {
                statusCode = customException.StatusCode;
                message = customException.Message;
            }
            else if (exception is BusinessObjects.Exceptions.BusinessException bizEx)
            {
                statusCode = bizEx.StatusCode;
                message = bizEx.Message;
            }
            else if (exception is InvalidOperationException invEx)
            {
                statusCode = 409;
                message = invEx.Message;
            }
            else
            {
                // Optionally extract more info for 500 errors
                message = exception.Message; 
            }

            context.Response.StatusCode = statusCode;

            var response = ApiResponse<object>.Fail(statusCode, message, errors);
            
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}
