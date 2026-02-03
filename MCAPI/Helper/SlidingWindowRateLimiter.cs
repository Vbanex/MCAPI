using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace MCAPI.Helper
{
    public class SlidingWindowRateLimiter
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly int _limit;           // max requests
        private readonly TimeSpan _window;     // window size

        public SlidingWindowRateLimiter(RequestDelegate next, IMemoryCache cache, int limit = 10, int windowSeconds = 60)
        {
            _next = next;
            _cache = cache;
            _limit = limit;
            _window = TimeSpan.FromSeconds(windowSeconds);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var key = GetClientKey(context);

            var now = DateTime.UtcNow;

            var timestamps = _cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _window;
                return new List<DateTime>();
            });

            // Remove expired timestamps
            timestamps.RemoveAll(t => t <= now - _window);

            if (timestamps.Count >= _limit)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = (_window - (now - timestamps.First())).TotalSeconds.ToString("F0");
                await context.Response.WriteAsync("Too many requests. Try again later.");
                return;
            }

            // Add current timestamp
            timestamps.Add(now);
            _cache.Set(key, timestamps, now.Add(_window));

            await _next(context);
        }

        private string GetClientKey(HttpContext context)
        {
            // Can use IP or user id if authenticated
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                return $"RateLimit_{userId}";
            }

            return $"RateLimit_{context.Connection.RemoteIpAddress}";
        }
    }
}
