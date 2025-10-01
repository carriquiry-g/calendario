using GastonCalendarApi.Models;
using System.Text.Json;

namespace GastonCalendarApi.Services;

public class GoogleCalendarService
{
    private readonly ILogger<GoogleCalendarService> _logger;
    private readonly HttpClient _httpClient;

    public GoogleCalendarService(ILogger<GoogleCalendarService> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("GoogleCalendar");
    }

    public async Task<(List<CalendarEvent> Events, bool IsAvailable)> GetTodayEventsAsync()
    {
        try
        {
            var replIdentity = Environment.GetEnvironmentVariable("REPL_IDENTITY_KEY");
            var userId = Environment.GetEnvironmentVariable("REPLIT_USERID");
            var connectionId = "conn_google-calendar_01K6G02V2DAKNJ6ER20Z91S7N6";
            
            var now = DateTime.Now;
            var startOfDay = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Local);
            var endOfDay = startOfDay.AddDays(1);

            var url = $"https://connectors.replit.com/v0/{connectionId}/proxy/calendar/v3/calendars/primary/events" +
                     $"?timeMin={startOfDay:yyyy-MM-ddTHH:mm:sszzz}&timeMax={endOfDay:yyyy-MM-ddTHH:mm:sszzz}" +
                     $"&singleEvents=true&orderBy=startTime";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Replit-User-Id", userId);
            request.Headers.Add("Authorization", $"Bearer {replIdentity}");

            var response = await _httpClient.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Google Calendar API returned {response.StatusCode}. Calendar may not be properly configured.");
                return (new List<CalendarEvent>(), false);
            }

            var content = await response.Content.ReadAsStringAsync();
            var calendarResponse = JsonSerializer.Deserialize<GoogleCalendarResponse>(content);
            
            var events = calendarResponse?.Items?.Select(e => new CalendarEvent
            {
                Id = e.Id,
                Summary = e.Summary,
                Start = ParseDateTime(e.Start),
                End = ParseDateTime(e.End),
                EventType = DetermineEventType(e.Summary)
            }).ToList() ?? new List<CalendarEvent>();
            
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
