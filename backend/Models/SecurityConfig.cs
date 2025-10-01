namespace GastonCalendarApi.Models;

public class SecurityConfig
{
    public RateLimitConfig RateLimit { get; set; } = new();
    public int CacheExpiryMinutes { get; set; } = 5;
}

public class RateLimitConfig
{
    public int RequestsPerMinute { get; set; } = 60;
    public int RequestsPerHour { get; set; } = 1000;
}
