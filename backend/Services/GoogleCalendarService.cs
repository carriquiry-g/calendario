using GastonCalendarApi.Models;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace GastonCalendarApi.Services;

public class GoogleCalendarService
{
    private readonly ILogger<GoogleCalendarService> _logger;
    private readonly HttpClient _httpClient;
    private readonly CacheService _cacheService;
    private readonly GoogleCalendarConfig _config;

    public GoogleCalendarService(
        ILogger<GoogleCalendarService> logger,
        IHttpClientFactory httpClientFactory,
        CacheService cacheService,
        IOptions<GoogleCalendarConfig> config)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("GoogleCalendar");
        _cacheService = cacheService;
        _config = config.Value;
    }

    public async Task<(List<CalendarEvent> Events, bool IsAvailable)> GetTodayEventsAsync()
    {
        try
        {
            // Validate configuration
            if (string.IsNullOrEmpty(_config.ApiKey) || string.IsNullOrEmpty(_config.CalendarId))
            {
                _logger.LogWarning("Google Calendar API key or Calendar ID is not configured.");
                return (new List<CalendarEvent>(), false);
            }

            // Check cache first
            var cacheKey = $"events_{DateTime.Now:yyyy-MM-dd}";
            var cachedEvents = _cacheService.Get<List<CalendarEvent>>(cacheKey);
            if (cachedEvents != null)
            {
                _logger.LogDebug("Retrieved events from cache");
                return (cachedEvents, true);
            }

            var now = DateTime.Now;
            var startOfDay = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Local);
            var endOfDay = startOfDay.AddDays(1);

            // Use Google Calendar API directly with read-only access
            var url = $"https://www.googleapis.com/calendar/v3/calendars/{Uri.EscapeDataString(_config.CalendarId)}/events" +
                     $"?key={_config.ApiKey}" +
                     $"&timeMin={startOfDay:yyyy-MM-ddTHH:mm:sszzz}" +
                     $"&timeMax={endOfDay:yyyy-MM-ddTHH:mm:sszzz}" +
                     $"&singleEvents=true" +
                     $"&orderBy=startTime" +
                     $"&fields=items(id,summary,start,end)"; // Minimize data fetched for privacy

            var request = new HttpRequestMessage(HttpMethod.Get, url);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Google Calendar API returned {StatusCode}: {Error}",
                    response.StatusCode, errorContent);
                return (new List<CalendarEvent>(), false);
            }

            var content = await response.Content.ReadAsStringAsync();
            var calendarResponse = JsonSerializer.Deserialize<GoogleCalendarResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var events = calendarResponse?.Items?.Select(e => new CalendarEvent
            {
                Id = SanitizeId(e.Id), // Sanitize for privacy
                Summary = SanitizeSummary(e.Summary), // Keep only necessary info
                Start = ParseDateTime(e.Start),
                End = ParseDateTime(e.End),
                EventType = DetermineEventType(e.Summary)
            }).ToList() ?? new List<CalendarEvent>();

            // Cache the results
            _cacheService.Set(cacheKey, events);

            _logger.LogInformation("Retrieved {Count} events for today", events.Count);
            return (events, true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching calendar events");
            return (new List<CalendarEvent>(), false);
        }
    }

    private DateTime? ParseDateTime(GoogleEventTime? eventTime)
    {
        if (eventTime == null) return null;

        if (!string.IsNullOrEmpty(eventTime.DateTime))
        {
            if (DateTime.TryParse(eventTime.DateTime, out var dateTime))
                return dateTime;
        }

        if (!string.IsNullOrEmpty(eventTime.Date))
        {
            if (DateTime.TryParse(eventTime.Date, out var date))
                return date;
        }

        return null;
    }

    private string SanitizeId(string? id)
    {
        // Generate a non-reversible hash for privacy
        if (string.IsNullOrEmpty(id))
            return "unknown";

        return $"event_{Math.Abs(id.GetHashCode()):x}";
    }

    private string SanitizeSummary(string? summary)
    {
        // Keep only the event type determination info, nothing personal
        if (string.IsNullOrWhiteSpace(summary))
            return "Evento";

        // Only return generic type indicators
        var lowerSummary = summary.ToLower();
        if (lowerSummary.Contains("trabajo") || lowerSummary.Contains("work") || lowerSummary.Contains("office"))
            return "Trabajo";

        if (lowerSummary.Contains("estudio") || lowerSummary.Contains("universidad") || lowerSummary.Contains("clase") ||
            lowerSummary.Contains("study") || lowerSummary.Contains("university") || lowerSummary.Contains("class"))
            return "Estudio";

        return "Evento";
    }

    private string DetermineEventType(string? summary)
    {
        if (string.IsNullOrWhiteSpace(summary))
            return "Otro";

        var lowerSummary = summary.ToLower();

        if (lowerSummary.Contains("trabajo") || lowerSummary.Contains("work") || lowerSummary.Contains("office"))
            return "Trabajo";

        if (lowerSummary.Contains("estudio") || lowerSummary.Contains("universidad") || lowerSummary.Contains("clase") ||
            lowerSummary.Contains("study") || lowerSummary.Contains("university") || lowerSummary.Contains("class"))
            return "Estudio";

        return "Otro";
    }
}

public class GoogleCalendarResponse
{
    public List<GoogleEvent>? Items { get; set; }
}

public class GoogleEvent
{
    public string? Id { get; set; }
    public string? Summary { get; set; }
    public GoogleEventTime? Start { get; set; }
    public GoogleEventTime? End { get; set; }
}

public class GoogleEventTime
{
    public string? DateTime { get; set; }
    public string? Date { get; set; }
}
