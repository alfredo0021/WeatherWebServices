using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Events;
using System.Xml.Serialization;

namespace WebApplication1.Utils
{
    public class ApiResponse : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public ApiResponse(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            
            // Initialize logger
            _logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File(
                    "logs/error_log.txt",
                    rollingInterval: RollingInterval.Day,
                    restrictedToMinimumLevel: LogEventLevel.Error
                )
                .CreateLogger();

            // Get configuration from services
            _configuration = httpContextAccessor.HttpContext?.RequestServices.GetService<IConfiguration>()
                ?? throw new InvalidOperationException("Configuration service not found");
        }

        public class SuccessResponse<T>
        {
            public int StatusCode { get; set; }
            public string? Message { get; set; }
            public T? Data { get; set; }
        }

        public class ErrorResponse
        {
            public int StatusCode { get; set; }
            public required string Error { get; set; }
            public string? Details { get; set; }
        }

        [NonAction]
        public ObjectResult Success<T>(
            int statusCode,
            string? message = null,
            T? data = default(T)
        )
        {
            try
            {
                var ipAddress = GetClientIpAddress();
                
                var response = new SuccessResponse<T>
                {
                    StatusCode = statusCode,
                    Message = message ?? "Success",
                    Data = data
                };

                _logger.Information(
                    "Success response sent - StatusCode: {StatusCode}, Message: {Message}, ClientIP: {ClientIP}",
                    statusCode,
                    message ?? "Success",
                    ipAddress
                );

                return StatusCode(statusCode, response);
            }
            catch (Exception e)
            {
                _logger.Error(e, "Error while creating success response");
                return Error(500, e, true);
            }
        }

        [NonAction]
        public ObjectResult Error(int statusCode, Exception e, bool saveLog = false)
        {
            try
            {
                var response = new ErrorResponse
                { 
                    StatusCode = statusCode, 
                    Error = e.Message,
                    Details = e.StackTrace
                };

                if (saveLog)
                {
                    LogErrorDetails(e);
                }

                _logger.Error(
                    "Error response sent - StatusCode: {StatusCode}, Error: {Error}",
                    statusCode,
                    e.Message
                );

                return new ObjectResult(response) { StatusCode = statusCode };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while creating error response");
                return new ObjectResult(new ErrorResponse 
                { 
                    StatusCode = 500, 
                    Error = "Internal server error while creating error response" 
                }) { StatusCode = 500 };
            }
        }

        private string GetClientIpAddress()
        {
            try
            {
                var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
                return ipAddress == "::1" ? "127.0.0.1" : (ipAddress ?? "Unknown IP Address");
            }
            catch (Exception e)
            {
                _logger.Warning(e, "Could not determine client IP address");
                return "Unknown IP Address";
            }
        }

        private void LogErrorDetails(Exception e)
        {
            try
            {
                _logger.Error(
                    "Exception details: Type={Type}, Message={Message}, StackTrace={StackTrace}, Source={Source}",
                    e.GetType().FullName,
                    e.Message,
                    e.StackTrace ?? "No stack trace",
                    e.Source ?? "No source"
                );

                var request = _httpContextAccessor.HttpContext?.Request;
                if (request != null)
                {
                    string fullUrl = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
                    _logger.Error("Request URL: {Url}", fullUrl);
                }
            }
            catch (Exception logEx)
            {
                _logger.Error(logEx, "Failed to log error details");
            }
        }
    }

    public class ApiException : Exception
    {
        public int StatusCode { get; }

        public ApiException(string message, int statusCode = 500) : base(message)
        {
            StatusCode = statusCode;
        }

        public ApiException(string message, int statusCode, Exception innerException) 
            : base(message, innerException)
        {
            StatusCode = statusCode;
        }
    }
}
