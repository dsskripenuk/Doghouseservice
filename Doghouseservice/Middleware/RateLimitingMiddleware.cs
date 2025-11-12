using System.Collections.Concurrent;

namespace Doghouseservice.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly int _maxRequestsPerSecond;
        private static readonly ConcurrentQueue<DateTime> _requests = new();

        public RateLimitingMiddleware(RequestDelegate next, int maxRequestsPerSecond)
        {
            _next = next;
            _maxRequestsPerSecond = maxRequestsPerSecond;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var now = DateTime.UtcNow;

            _requests.Enqueue(now);
            while (_requests.TryPeek(out var time) && (now - time).TotalSeconds > 1)
                _requests.TryDequeue(out _);

            if (_requests.Count > _maxRequestsPerSecond)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Too many requests. Try again later.");
                return;
            }

            await _next(context);
        }
    }

    public static class RateLimitingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder builder, int maxRequestsPerSecond)
        {
            return builder.UseMiddleware<RateLimitingMiddleware>(maxRequestsPerSecond);
        }
    }
}
