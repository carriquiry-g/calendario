namespace GastonCalendarApi.Models;

public class CalendarEvent
{
    public string? Id { get; set; }
    public string? Summary { get; set; }
    public DateTime? Start { get; set; }
    public DateTime? End { get; set; }
    public string? EventType { get; set; }
}
