using System.Net;
using System.Text.Json;

namespace DroneFleetOps.Middleware
{
    /// <summary>
    /// Global exception handling middleware.
    /// Catches all unhandled exceptions and returns:
    /// - A user-friendly error page for MVC requests (text/html)
    /// - A JSON error response for API requests (application/json)
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Check if this is an API request
            bool isApiRequest = context.Request.Path.StartsWithSegments("/api") ||
                                context.Request.Headers["Accept"].ToString().Contains("application/json");

            if (isApiRequest)
            {
                context.Response.ContentType = "application/json";
                var result = JsonSerializer.Serialize(new
                {
                    error = "An unexpected error occurred",
                    message = exception.Message,
                    timestamp = DateTime.UtcNow
                });
                await context.Response.WriteAsync(result);
            }
            else
            {
                context.Response.ContentType = "text/html";
                await context.Response.WriteAsync(@"
                    <!DOCTYPE html>
                    <html><head><title>Error - Drone Fleet Ops</title>
                    <style>
                        body { font-family: 'Inter', sans-serif; background: #0a0e17; color: #e2e8f0; 
                               display: flex; align-items: center; justify-content: center; height: 100vh; margin: 0; }
                        .error-box { text-align: center; padding: 3rem; background: rgba(255,255,255,0.05); 
                                     border-radius: 16px; border: 1px solid rgba(255,255,255,0.1); }
                        h1 { color: #f87171; font-size: 2rem; }
                        p { color: #94a3b8; }
                        a { color: #60a5fa; text-decoration: none; }
                    </style></head>
                    <body><div class='error-box'>
                        <h1>⚠️ Something went wrong</h1>
                        <p>An unexpected error occurred. Please try again or contact support.</p>
                        <a href='/'>← Return to Dashboard</a>
                    </div></body></html>");
            }
        }
    }
}
