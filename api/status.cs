using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api;

public class StatusFunction
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            // Get configuration from environment
            var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY");
            var calendarId = Environment.GetEnvironmentVariable("GOOGLE_CALENDAR_ID");

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(calendarId))
            {
                return new JsonResult(new
                {
                    status = "calendario_no_disponible",
                    message = "No se puede conectar al calendario de Gaston en este momento.",
                    workSchedule = "",
                    colorIndicator = "gray",
                    calendarAvailable = false
                });
            }

            var events = await GetTodayEventsAsync(apiKey, calendarId);
            var response = GenerateStatusResponse(events);

            return new JsonResult(response);
        }
        catch (Exception)
        {
            return new JsonResult(new
            {
                status = "error",
                message = "Error interno del servidor.",
                workSchedule = "",
                colorIndicator = "gray",
                calendarAvailable = false
            });
        }
    }

    private async Task<List<CalendarEvent>> GetTodayEventsAsync(string apiKey, string calendarId)
    {
        using var client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(10);

        var now = DateTime.Now;
        var startOfDay = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Local);
        var endOfDay = startOfDay.AddDays(1);

        var url = $"https://www.googleapis.com/calendar/v3/calendars/{Uri.EscapeDataString(calendarId)}/events" +
                 $"?key={apiKey}" +
                 $"&timeMin={startOfDay:yyyy-MM-ddTHH:mm:sszzz}" +
                 $"&timeMax={endOfDay:yyyy-MM-ddTHH:mm:sszzz}" +
                 $"&singleEvents=true" +
                 $"&orderBy=startTime" +
                 $"&fields=items(id,summary,start,end)";

        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return new List<CalendarEvent>();
        }

        var content = await response.Content.ReadAsStringAsync();
        var calendarResponse = JsonSerializer.Deserialize<GoogleCalendarResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return calendarResponse?.Items?.Select(e => new CalendarEvent
        {
            Id = $"event_{Math.Abs((e.Id ?? "").GetHashCode()):x}",
            Summary = DetermineSummary(e.Summary),
            Start = ParseDateTime(e.Start),
            End = ParseDateTime(e.End),
            EventType = DetermineEventType(e.Summary)
        }).ToList() ?? new List<CalendarEvent>();
    }

    private object GenerateStatusResponse(List<CalendarEvent> events)
    {
        var now = DateTime.Now;

        var trabajoEvent = events.FirstOrDefault(e => e.EventType == "Trabajo");
        var estudioEvent = events.FirstOrDefault(e => e.EventType == "Estudio");

        var currentTrabajoEvent = events.FirstOrDefault(e =>
            e.EventType == "Trabajo" &&
            e.Start <= now &&
            e.End >= now);

        var currentEstudioEvent = events.FirstOrDefault(e =>
            e.EventType == "Estudio" &&
            e.Start <= now &&
            e.End >= now);

        if (currentTrabajoEvent != null)
        {
            return new
            {
                status = "trabajando",
                message = "Gaston debería estar trabajando ahora mismo.",
                workSchedule = $"Horario de trabajo hoy: {currentTrabajoEvent.Start:HH:mm} - {currentTrabajoEvent.End:HH:mm}",
                colorIndicator = "green",
                calendarAvailable = true
            };
        }

        if (currentEstudioEvent != null)
        {
            var workScheduleMessage = trabajoEvent != null
                ? $"Horario de trabajo hoy: {trabajoEvent.Start:HH:mm} - {trabajoEvent.End:HH:mm}"
                : "";

            return new
            {
                status = "estudiando",
                message = "Gaston no está trabajando ahora mismo, pero debería estar en la universidad.",
                workSchedule = workScheduleMessage,
                colorIndicator = "yellow",
                calendarAvailable = true
            };
        }

        if (trabajoEvent != null)
        {
            return new
            {
                status = "libre",
                message = "Gaston no está trabajando ahora mismo.",
                workSchedule = $"Horario de trabajo hoy: {trabajoEvent.Start:HH:mm} - {trabajoEvent.End:HH:mm}",
                colorIndicator = "gray",
                calendarAvailable = true
            };
        }

        return new
        {
            status = "libre",
            message = "Gaston no trabaja hoy.",
            workSchedule = "",
            colorIndicator = "gray",
            calendarAvailable = true
        };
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

    private string DetermineSummary(string? summary)
    {
        if (string.IsNullOrWhiteSpace(summary))
            return "Evento";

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

public class CalendarEvent
{
    public string? Id { get; set; }
    public string? Summary { get; set; }
    public DateTime? Start { get; set; }
    public DateTime? End { get; set; }
    public string? EventType { get; set; }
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
