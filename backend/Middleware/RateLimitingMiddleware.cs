using System.Collections.Concurrent;
using System.Net;
using GastonCalendarApi.Models;
using Microsoft.Extensions.Options;

namespace GastonCalendarApi.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SecurityConfig _securityConfig;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private static readonly ConcurrentDictionary<string, ClientRequestInfo> _clients = new();

    public RateLimitingMiddleware(
        RequestDelegate next,
        IOptions<SecurityConfig> securityConfig,
        ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _securityConfig = securityConfig.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = GetClientIdentifier(context);

        if (!IsRequestAllowed(clientId))
        {
            _logger.LogWarning("Rate limit exceeded for client: {ClientId}", clientId);
            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
            return;
        }

        await _next(context);
    }

    private string GetClientIdentifier(HttpContext context)
    {
        // Use X-Forwarded-For header if present (for reverse proxies like Vercel)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        // Fallback to direct IP
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    private bool IsRequestAllowed(string clientId)
    {
        var now = DateTime.UtcNow;
        var clientInfo = _clients.GetOrAdd(clientId, _ => new ClientRequestInfo());

        lock (clientInfo)
        {
            // Clean old requests (older than 1 hour)
            clientInfo.RequestTimes.RemoveAll(time => now.Subtract(time).TotalHours > 1);

            // Check hourly limit
            if (clientInfo.RequestTimes.Count >= _securityConfig.RateLimit.RequestsPerHour)
            {
                return false;
            }

            // Check per-minute limit
            var requestsInLastMinute = clientInfo.RequestTimes
                .Count(time => now.Subtract(time).TotalMinutes <= 1);

            if (requestsInLastMinute >= _securityConfig.RateLimit.RequestsPerMinute)
            {
                return false;
            }

            // Add current request
            clientInfo.RequestTimes.Add(now);
            return true;
        }
    }
}

public class ClientRequestInfo
{
    public List<DateTime> RequestTimes { get; } = new();
}
