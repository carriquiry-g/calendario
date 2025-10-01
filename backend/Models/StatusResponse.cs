namespace GastonCalendarApi.Models;

public class StatusResponse
{
    public string? Status { get; set; }
    public string? Message { get; set; }
    public string? WorkSchedule { get; set; }
    public string? ColorIndicator { get; set; }
    public bool CalendarAvailable { get; set; } = true;
}
