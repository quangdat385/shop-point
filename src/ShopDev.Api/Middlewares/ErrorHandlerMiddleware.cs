using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ShopDev.Api.DTOs;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;
using ShopDev.Application.Exceptions;
using ShopDev.Application.Shared;
using System.Collections.Generic;

namespace ShopDev.Api.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppValidationException ex)
            {
                await HandleExceptionAsync(context, ex, (int)ex.Code,ex.Status, ex.Message, ex.Errors);
            }
            catch (UnauthorizedAccessException ex)
            {
                await HandleExceptionAsync(context, ex,(int)AppErrorCode.UNAUTHENTICATED, 401, ex.Message, ex.StackTrace);
            }
            catch (SecurityTokenExpiredException ex)
            {
                await HandleExceptionAsync(context, ex,(int)AppErrorCode.TOKEN_EXPIRED,401, "Token has expired.", ex.StackTrace);
            }
            catch (SecurityTokenInvalidSignatureException ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.TOKEN_INVALID,401, "Invalid token signature.", ex.StackTrace);
            }
            catch (SecurityTokenException ex)
            {
                await HandleExceptionAsync(context, ex,(int)AppErrorCode.UNAUTHENTICATED, 401, "Invalid token.", ex.StackTrace);
            }
            catch (KeyNotFoundException ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.NOT_FOUND,404, ex.Message, ex.StackTrace);
            }
            catch (ArgumentException ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.BAD_REQUEST, 400, ex.Message, ex.StackTrace);
            }
            catch (InvalidOperationException ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.BAD_REQUEST, 400, ex.Message, ex.StackTrace);
            }
            catch (HttpRequestException ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.EXTERNAL_SERVICE_ERROR, 502, "External service error", ex.StackTrace);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, (int)AppErrorCode.INTERNAL_SERVER_ERROR, 500, "An unexpected error occurred.", ex.StackTrace);
            }
        }

        private async Task HandleExceptionAsync<T>(
            HttpContext context,
            Exception exception,
            int statusCode,
            int status,
            string message,
            T? errors = default)
        {
            // ✅ CHECK nếu response đã bắt đầu
            if (context.Response.HasStarted)
            {
                _logger.LogWarning(
                    "Cannot write error response. Response already started. Exception: {ExceptionType} - {Message}",
                    exception.GetType().Name,
                    exception.Message);
                return;
            }

            _logger.LogError(exception, "{ExceptionType} occurred: {Message}",
                exception.GetType().Name, message);

            // ✅ Clear response nếu có thể
            try
            {
                context.Response.Clear();
            }
            catch
            {
                // Ignore if Clear fails
            }

            // Xác định AppErrorCode
            var errorCode = exception switch
            {
                AppValidationException ave => ave.Code,
                UnauthorizedAccessException => AppErrorCode.UNAUTHORIZED_ACCESS,
                SecurityTokenExpiredException => AppErrorCode.TOKEN_EXPIRED,
                SecurityTokenException => AppErrorCode.UNAUTHENTICATED,
                KeyNotFoundException => AppErrorCode.NOT_FOUND,
                ArgumentException => AppErrorCode.BAD_REQUEST,
                HttpRequestException => AppErrorCode.EXTERNAL_SERVICE_ERROR,
                _ => AppErrorCode.INTERNAL_SERVER_ERROR
            };

            var errorResponse = new ErrorResponse<T>(
                errors: errors,
                message: message,
                statusCode: (int)errorCode,
                logger: _logger
            );

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            await context.Response.WriteAsync(json);
        }
    }
}
